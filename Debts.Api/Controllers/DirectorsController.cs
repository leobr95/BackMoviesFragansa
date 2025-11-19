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
public class DirectorsController(DebtsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DirectorDto>>> GetAll(CancellationToken ct)
    {
        var list = await db.Directors
            .Include(d => d.Country)
            .OrderBy(d => d.LastName)
            .ThenBy(d => d.FirstName)
            .Select(d => new DirectorDto(
                d.DirectorId,
                d.FirstName,
                d.LastName,
                d.CountryId,
                d.Country.Name))
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DirectorDto>> GetById(int id, CancellationToken ct)
    {
        var d = await db.Directors
            .Include(x => x.Country)
            .FirstOrDefaultAsync(x => x.DirectorId == id, ct);

        if (d is null) return NotFound(new MessageResponse("Director not found."));

        return Ok(new DirectorDto(
            d.DirectorId,
            d.FirstName,
            d.LastName,
            d.CountryId,
            d.Country.Name));
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] DirectorCreateUpdateDto dto, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.FirstName)) errors.Add("FirstName is required.");
        if (string.IsNullOrWhiteSpace(dto.LastName)) errors.Add("LastName is required.");

        var countryExists = await db.Countries.AnyAsync(c => c.CountryId == dto.CountryId, ct);
        if (!countryExists) errors.Add("Country not found.");

        if (errors.Count > 0) return BadRequest(new ErrorResponse(errors.ToArray()));

        var entity = new Director
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            CountryId = dto.CountryId
        };

        db.Directors.Add(entity);
        await db.SaveChangesAsync(ct);

        var result = await db.Directors.Include(d => d.Country)
            .FirstAsync(d => d.DirectorId == entity.DirectorId, ct);

        return CreatedAtAction(nameof(GetById), new { id = result.DirectorId },
            new DirectorDto(
                result.DirectorId,
                result.FirstName,
                result.LastName,
                result.CountryId,
                result.Country.Name));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] DirectorCreateUpdateDto dto, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.FirstName)) errors.Add("FirstName is required.");
        if (string.IsNullOrWhiteSpace(dto.LastName)) errors.Add("LastName is required.");

        var countryExists = await db.Countries.AnyAsync(c => c.CountryId == dto.CountryId, ct);
        if (!countryExists) errors.Add("Country not found.");

        if (errors.Count > 0) return BadRequest(new ErrorResponse(errors.ToArray()));

        var entity = await db.Directors.FindAsync(new object[] { id }, ct);
        if (entity is null) return NotFound(new MessageResponse("Director not found."));

        entity.FirstName = dto.FirstName.Trim();
        entity.LastName = dto.LastName.Trim();
        entity.CountryId = dto.CountryId;

        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await db.Directors.FindAsync(new object[] { id }, ct);
        if (entity is null) return NotFound(new MessageResponse("Director not found."));

        db.Directors.Remove(entity);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
