using System;

namespace Debts.Domain.Entities;

public class Movie
{
    public int MovieId { get; set; }
    public string Title { get; set; } = null!;
    public string Review { get; set; } = null!;

    // 🔹 NUEVO: URL de portada
    public string CoverImageUrl { get; set; } = null!;

    // 🔹 NUEVO: código de tráiler YouTube
    public string TrailerCode { get; set; } = null!;

    public int GenreId { get; set; }
    public Genre Genre { get; set; } = null!;

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;

    public int DirectorId { get; set; }
    public Director Director { get; set; } = null!;

    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
}
