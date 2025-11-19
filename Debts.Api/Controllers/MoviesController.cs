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
public class MoviesController(DebtsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MovieDto>>> GetAll(CancellationToken ct)
    {
        var list = await db.Movies
            .Include(m => m.Genre)
            .Include(m => m.Country)
            .Include(m => m.Director)
            .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
            .OrderBy(m => m.Title)
            .Select(m => new MovieDto(
                m.MovieId,
                m.Title,
                m.Review,
                m.GenreId,
                m.Genre.Name,
                m.CountryId,
                m.Country.Name,
                m.DirectorId,
                m.Director.FirstName + " " + m.Director.LastName,
                m.MovieActors.Select(ma => ma.ActorId).ToList(),
                m.MovieActors.Select(ma => ma.Actor.FirstName + " " + ma.Actor.LastName).ToList(),
                m.CoverImageUrl,
                m.TrailerCode
            ))
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MovieDto>> GetById(int id, CancellationToken ct)
    {
        var m = await db.Movies
            .Include(m => m.Genre)
            .Include(m => m.Country)
            .Include(m => m.Director)
            .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
            .FirstOrDefaultAsync(m => m.MovieId == id, ct);

        if (m is null) return NotFound(new MessageResponse("Movie not found."));

        var dto = new MovieDto(
            m.MovieId,
            m.Title,
            m.Review,
            m.GenreId,
            m.Genre.Name,
            m.CountryId,
            m.Country.Name,
            m.DirectorId,
            m.Director.FirstName + " " + m.Director.LastName,
            m.MovieActors.Select(ma => ma.ActorId).ToList(),
            m.MovieActors.Select(ma => ma.Actor.FirstName + " " + ma.Actor.LastName).ToList(),
             m.CoverImageUrl,
            m.TrailerCode
        );

        return Ok(dto);
    }

[HttpPost]
public async Task<ActionResult> Create([FromBody] MovieCreateUpdateDto dto, CancellationToken ct)
{
    var errors = await ValidateMovie(dto, ct);
    if (errors.Count > 0) return BadRequest(new ErrorResponse(errors.ToArray()));

    var movie = new Movie
    {
        Title = dto.Title.Trim(),
        Review = dto.Review.Trim(),
        CoverImageUrl = dto.CoverImageUrl.Trim(),
        TrailerCode = dto.TrailerCode.Trim(),
        GenreId = dto.GenreId,
        CountryId = dto.CountryId,
        DirectorId = dto.DirectorId
    };

    foreach (var actorId in dto.ActorIds.Distinct())
    {
        movie.MovieActors.Add(new MovieActor { ActorId = actorId });
    }

    db.Movies.Add(movie);
    await db.SaveChangesAsync(ct);

    return CreatedAtAction(nameof(GetById), new { id = movie.MovieId }, new { id = movie.MovieId });
}


    [HttpPut("{id:int}")]
public async Task<ActionResult> Update(int id, [FromBody] MovieCreateUpdateDto dto, CancellationToken ct)
{
    var movie = await db.Movies
        .Include(m => m.MovieActors)
        .FirstOrDefaultAsync(m => m.MovieId == id, ct);

    if (movie is null) return NotFound(new MessageResponse("Movie not found."));

    var errors = await ValidateMovie(dto, ct);
    if (errors.Count > 0) return BadRequest(new ErrorResponse(errors.ToArray()));

    movie.Title = dto.Title.Trim();
    movie.Review = dto.Review.Trim();
    movie.CoverImageUrl = dto.CoverImageUrl.Trim();
    movie.TrailerCode = dto.TrailerCode.Trim();
    movie.GenreId = dto.GenreId;
    movie.CountryId = dto.CountryId;
    movie.DirectorId = dto.DirectorId;

    movie.MovieActors.Clear();
    foreach (var actorId in dto.ActorIds.Distinct())
    {
        movie.MovieActors.Add(new MovieActor { MovieId = id, ActorId = actorId });
    }

    await db.SaveChangesAsync(ct);
    return NoContent();
}


    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var movie = await db.Movies
            .Include(m => m.MovieActors)
            .FirstOrDefaultAsync(m => m.MovieId == id, ct);

        if (movie is null) return NotFound(new MessageResponse("Movie not found."));

        db.MovieActors.RemoveRange(movie.MovieActors);
        db.Movies.Remove(movie);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<List<string>> ValidateMovie(MovieCreateUpdateDto dto, CancellationToken ct)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.Title))
            errors.Add("Title is required.");
        if (string.IsNullOrWhiteSpace(dto.Review))
            errors.Add("Review is required.");
        if (!dto.ActorIds.Any())
            errors.Add("At least one actor is required.");

        if (!await db.Genres.AnyAsync(g => g.GenreId == dto.GenreId, ct))
            errors.Add("Genre not found.");

        if (!await db.Countries.AnyAsync(c => c.CountryId == dto.CountryId, ct))
            errors.Add("Country not found.");

        if (!await db.Directors.AnyAsync(d => d.DirectorId == dto.DirectorId, ct))
            errors.Add("Director not found.");

        var invalidActors = dto.ActorIds
            .Distinct()
            .Where(id => !db.Actors.Any(a => a.ActorId == id))
            .ToList();

        if (invalidActors.Any())
            errors.Add("One or more actors not found.");

        return errors;
    }
}
