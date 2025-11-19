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
public class GenresController(DebtsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GenreDto>>> GetAll(CancellationToken ct)
    {
        var list = await db.Genres
            .OrderBy(g => g.Name)
            .Select(g => new GenreDto(g.GenreId, g.Name))
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GenreDto>> GetById(int id, CancellationToken ct)
    {
        var g = await db.Genres.FindAsync(new object[] { id }, ct);
        if (g is null) return NotFound(new MessageResponse("Genre not found."));

        return Ok(new GenreDto(g.GenreId, g.Name));
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] GenreCreateUpdateDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new ErrorResponse(new[] { "Name is required." }));

        var entity = new Genre { Name = dto.Name.Trim() };
        db.Genres.Add(entity);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = entity.GenreId },
            new GenreDto(entity.GenreId, entity.Name));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] GenreCreateUpdateDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new ErrorResponse(new[] { "Name is required." }));

        var entity = await db.Genres.FindAsync(new object[] { id }, ct);
        if (entity is null) return NotFound(new MessageResponse("Genre not found."));

        entity.Name = dto.Name.Trim();
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await db.Genres.FindAsync(new object[] { id }, ct);
        if (entity is null) return NotFound(new MessageResponse("Genre not found."));

        db.Genres.Remove(entity);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
