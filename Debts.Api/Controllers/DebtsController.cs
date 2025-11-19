using System.Security.Claims;
using CsvHelper;
using CsvHelper.Configuration;
using Debts.Api.Contracts;
using Debts.Api.Swagger.Examples;
using Debts.Application.DTOs;
using Debts.Application.Interfaces;
using Debts.Domain.Entities;
using Debts.Infrastructure.Cache;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;

namespace Debts.Api.Controllers;

/// <summary>
/// Endpoints para gestionar deudas del usuario (seguras por JWT).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")] 
public class DebtsController(IDebtService svc, IDistributedCache cache, CsvConfiguration csvCfg) : ControllerBase
{
    private static string KeyList(Guid u, DebtStatus? s) => $"list:{u}:{s?.ToString() ?? "all"}";
    private static string KeySummary(Guid u) => $"summary:{u}";

    private Guid? CurrentUserId()
    {
        var sub = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(sub, out var id) ? id : null;
    }

    /// <summary>Lista las deudas de un usuario con filtro opcional por estado.</summary>
    [HttpGet("user/{userId:guid}")]
    [SwaggerOperation(Summary = "Listar deudas por usuario", Description = "Devuelve las deudas del usuario. Requiere que el `sub` del token coincida con `{userId}`.", Tags = new[] { "Debts" })]
    [ProducesResponseType(typeof(IReadOnlyList<DebtDto>), 200)]
    [SwaggerResponseExample(200, typeof(DebtListExample))]
    [ProducesResponseType(typeof(MessageResponse), 403)]
    public async Task<ActionResult<IReadOnlyList<DebtDto>>> GetByUser(
        Guid userId,
        [FromQuery] DebtStatus? status,
        CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null || me.Value != userId) return Forbid();

        var key = KeyList(userId, status);
        var cached = await cache.GetAsync<IReadOnlyList<DebtDto>>(key, ct);
        if (cached is not null) return Ok(cached);

        var list = await svc.GetByUserAsync(userId, status, ct);
        await cache.SetAsync(key, list, TimeSpan.FromMinutes(2), ct);
        return Ok(list);
    }

    /// <summary>Obtiene una deuda por Id.</summary>
    [HttpGet("{id:long}")]
    [SwaggerOperation(Summary = "Obtener deuda por Id", Tags = new[] { "Debts" })]
    [ProducesResponseType(typeof(DebtDto), 200)]
    [SwaggerResponseExample(200, typeof(DebtDtoExample))]
    [ProducesResponseType(typeof(MessageResponse), 404)]
    [SwaggerResponseExample(404, typeof(NotFoundMessageExample))]
    [ProducesResponseType(typeof(MessageResponse), 403)]
    public async Task<ActionResult<DebtDto>> GetById(long id, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var d = await svc.GetByIdAsync(id, ct);
        if (d is null) return NotFound(new MessageResponse("Debt not found."));
        if (d.UserId != me.Value) return Forbid();
        return Ok(d);
    }

    /// <summary>Crea una deuda para el usuario autenticado.</summary>
    [HttpPost]
    [SwaggerOperation(Summary = "Crear deuda", Tags = new[] { "Debts" })]
    [ProducesResponseType(typeof(object), 201)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [SwaggerRequestExample(typeof(DebtCreateDto), typeof(DebtCreateExample))]
    [SwaggerResponseExample(400, typeof(ErrorResponseExample))]
    public async Task<ActionResult> Create([FromBody] DebtCreateDto dto, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();
        if (dto.UserId != me.Value) return Forbid();

        var (ok, id, errors) = await svc.CreateAsync(dto, ct);
        if (!ok) return BadRequest(new ErrorResponse(errors));

        await cache.RemoveAsync(KeyList(dto.UserId, null), ct);
        await cache.RemoveAsync(KeyList(dto.UserId, DebtStatus.Pending), ct);
        await cache.RemoveAsync(KeySummary(dto.UserId), ct);

        return CreatedAtAction(nameof(GetById), new { id = id!.Value }, new { id });
    }

    /// <summary>Actualiza una deuda (no permitido si está Paid).</summary>
    [HttpPut("{id:long}")]
    [SwaggerOperation(Summary = "Actualizar deuda", Tags = new[] { "Debts" })]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(MessageResponse), 404)]
    [ProducesResponseType(typeof(MessageResponse), 403)]
    [SwaggerRequestExample(typeof(DebtUpdateDto), typeof(DebtUpdateExample))]
    [SwaggerResponseExample(400, typeof(ErrorResponseExample))]
    public async Task<ActionResult> Update(long id, [FromBody] DebtUpdateDto dto, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var current = await svc.GetByIdAsync(id, ct);
        if (current is null) return NotFound(new MessageResponse("Debt not found."));
        if (current.UserId != me.Value) return Forbid();

        var (ok, errors) = await svc.UpdateAsync(id, dto, ct);
        if (!ok) return BadRequest(new ErrorResponse(errors));

        await cache.RemoveAsync(KeyList(current.UserId, null), ct);
        await cache.RemoveAsync(KeyList(current.UserId, current.Status), ct);
        await cache.RemoveAsync(KeySummary(current.UserId), ct);

        return NoContent();
    }

    /// <summary>Elimina una deuda.</summary>
    [HttpDelete("{id:long}")]
    [SwaggerOperation(Summary = "Eliminar deuda", Tags = new[] { "Debts" })]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(MessageResponse), 404)]
    [ProducesResponseType(typeof(MessageResponse), 403)]
    public async Task<ActionResult> Delete(long id, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var current = await svc.GetByIdAsync(id, ct);
        if (current is null) return NotFound(new MessageResponse("Debt not found."));
        if (current.UserId != me.Value) return Forbid();

        var ok = await svc.DeleteAsync(id, ct);
        if (!ok) return BadRequest(new MessageResponse("Delete failed."));

        await cache.RemoveAsync(KeyList(current.UserId, null), ct);
        await cache.RemoveAsync(KeyList(current.UserId, current.Status), ct);
        await cache.RemoveAsync(KeySummary(current.UserId), ct);

        return NoContent();
    }

    /// <summary>Marca una deuda como pagada (Paid).</summary>
    [HttpPost("{id:long}/pay")]
    [SwaggerOperation(Summary = "Marcar deuda como pagada", Tags = new[] { "Debts" })]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(MessageResponse), 404)]
    [ProducesResponseType(typeof(MessageResponse), 403)]
    [ProducesResponseType(typeof(MessageResponse), 400)]
    public async Task<ActionResult> MarkPaid(long id, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null) return Unauthorized();

        var current = await svc.GetByIdAsync(id, ct);
        if (current is null) return NotFound(new MessageResponse("Debt not found."));
        if (current.UserId != me.Value) return Forbid();

        var ok = await svc.MarkPaidAsync(id, ct);
        if (!ok) return BadRequest(new MessageResponse("Operation failed."));

        await cache.RemoveAsync(KeyList(current.UserId, null), ct);
        await cache.RemoveAsync(KeyList(current.UserId, DebtStatus.Pending), ct);
        await cache.RemoveAsync(KeyList(current.UserId, DebtStatus.Paid), ct);
        await cache.RemoveAsync(KeySummary(current.UserId), ct);

        return NoContent();
    }

    /// <summary>Devuelve agregados: total pagado y saldo pendiente.</summary>
    [HttpGet("summary/{userId:guid}")]
    [SwaggerOperation(Summary = "Resumen por usuario", Tags = new[] { "Debts" })]
    [ProducesResponseType(typeof(DebtsSummaryDto), 200)]
    [SwaggerResponseExample(200, typeof(DebtsSummaryExample))]
    [ProducesResponseType(typeof(MessageResponse), 403)]
    public async Task<ActionResult<DebtsSummaryDto>> GetSummary(Guid userId, CancellationToken ct)
    {
        var me = CurrentUserId();
        if (me is null || me.Value != userId) return Forbid();

        var key = KeySummary(userId);
        var cached = await cache.GetAsync<DebtsSummaryDto>(key, ct);
        if (cached is not null) return Ok(cached);

        var s = await svc.GetSummaryAsync(userId, ct);
        await cache.SetAsync(key, s, TimeSpan.FromMinutes(2), ct);
        return Ok(s);
    }

    /// <summary>
/// Exporta todas las deudas del usuario. Por defecto devuelve JSON;
/// si `format=csv`, retorna un archivo CSV (download).
/// </summary>
[HttpGet("export/{userId:guid}")]
[SwaggerOperation(Summary = "Exportar deudas", Tags = new[] { "Debts" })]
[ProducesResponseType(typeof(IReadOnlyList<DebtDto>), 200)]
public async Task<IActionResult> Export(
    Guid userId,
    [FromQuery] string format = "csv",
    [FromQuery] DebtStatus? status = null,
    CancellationToken ct = default)
{
    var me = CurrentUserId();
    if (me is null || me.Value != userId) return Forbid();

    var items = await svc.GetByUserAsync(userId, status, ct);

    if (!string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase))
        return Ok(items); // doc JSON

    // runtime CSV (no lo documentamos como text/csv para evitar examples problemáticos)
    Response.ContentType = "text/csv";
    Response.Headers.ContentDisposition = $"attachment; filename=debts_{userId}.csv";

    await using var writer = new StreamWriter(Response.Body);
    await using var csv = new CsvWriter(writer, csvCfg);
    await csv.WriteRecordsAsync(items, ct);
    await writer.FlushAsync();
    return new EmptyResult();
}
}
