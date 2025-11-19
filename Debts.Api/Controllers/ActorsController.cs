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
public class ActorsController(DebtsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ActorDto>>> GetAll(CancellationToken ct)
    {
        var list = await db.Actors
            .Include(a => a.Country)
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .Select(a => new ActorDto(
                a.ActorId,
                a.FirstName,
                a.LastName,
                a.CountryId,
                a.Country.Name))
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActorDto>> GetById(int id, CancellationToken ct)
    {
        var a = await db.Actors
            .Include(x => x.Country)
            .FirstOrDefaultAsync(x => x.ActorId == id, ct);

        if (a is null) return NotFound(new MessageResponse("Actor not found."));

        return Ok(new ActorDto(
            a.ActorId,
            a.FirstName,
            a.LastName,
            a.CountryId,
            a.Country.Name));
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ActorCreateUpdateDto dto, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.FirstName)) errors.Add("FirstName is required.");
        if (string.IsNullOrWhiteSpace(dto.LastName)) errors.Add("LastName is required.");

        var countryExists = await db.Countries.AnyAsync(c => c.CountryId == dto.CountryId, ct);
        if (!countryExists) errors.Add("Country not found.");

        if (errors.Count > 0) return BadRequest(new ErrorResponse(errors.ToArray()));

        var entity = new Actor
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            CountryId = dto.CountryId
        };

        db.Actors.Add(entity);
        await db.SaveChangesAsync(ct);

        var result = await db.Actors.Include(a => a.Country)
            .FirstAsync(a => a.ActorId == entity.ActorId, ct);

        return CreatedAtAction(nameof(GetById), new { id = result.ActorId },
            new ActorDto(
                result.ActorId,
                result.FirstName,
                result.LastName,
                result.CountryId,
                result.Country.Name));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ActorCreateUpdateDto dto, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.FirstName)) errors.Add("FirstName is required.");
        if (string.IsNullOrWhiteSpace(dto.LastName)) errors.Add("LastName is required.");

        var countryExists = await db.Countries.AnyAsync(c => c.CountryId == dto.CountryId, ct);
        if (!countryExists) errors.Add("Country not found.");

        if (errors.Count > 0) return BadRequest(new ErrorResponse(errors.ToArray()));

        var entity = await db.Actors.FindAsync(new object[] { id }, ct);
        if (entity is null) return NotFound(new MessageResponse("Actor not found."));

        entity.FirstName = dto.FirstName.Trim();
        entity.LastName = dto.LastName.Trim();
        entity.CountryId = dto.CountryId;

        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await db.Actors.FindAsync(new object[] { id }, ct);
        if (entity is null) return NotFound(new MessageResponse("Actor not found."));

        db.Actors.Remove(entity);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
