using Debts.Api.Contracts;
using Debts.Application.DTOs;
using Debts.Domain.Entities;
using Debts.Infrastructure.EF;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Debts.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class CountriesController(DebtsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CountryDto>>> GetAll(CancellationToken ct)
    {
        var list = await db.Countries
            .OrderBy(c => c.Name)
            .Select(c => new CountryDto(c.CountryId, c.Name))
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CountryDto>> GetById(int id, CancellationToken ct)
    {
        var c = await db.Countries.FindAsync(new object[] { id }, ct);
        if (c is null) return NotFound(new MessageResponse("Country not found."));

        return Ok(new CountryDto(c.CountryId, c.Name));
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CountryCreateUpdateDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new ErrorResponse(new[] { "Name is required." }));

        var entity = new Country { Name = dto.Name.Trim() };
        db.Countries.Add(entity);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = entity.CountryId },
            new CountryDto(entity.CountryId, entity.Name));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] CountryCreateUpdateDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new ErrorResponse(new[] { "Name is required." }));

        var entity = await db.Countries.FindAsync(new object[] { id }, ct);
        if (entity is null) return NotFound(new MessageResponse("Country not found."));

        entity.Name = dto.Name.Trim();
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await db.Countries.FindAsync(new object[] { id }, ct);
        if (entity is null) return NotFound(new MessageResponse("Country not found."));

        db.Countries.Remove(entity);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
