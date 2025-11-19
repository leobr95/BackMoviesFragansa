// Application/DTOs/CatalogDtos.cs
namespace Debts.Application.DTOs;

// Countries
public record CountryDto(int Id, string Name);
public record CountryCreateUpdateDto(string Name);

// Genres
public record GenreDto(int Id, string Name);
public record GenreCreateUpdateDto(string Name);

// Directors
public record DirectorDto(int Id, string FirstName, string LastName, int CountryId, string CountryName);
public record DirectorCreateUpdateDto(string FirstName, string LastName, int CountryId);

// Actors
public record ActorDto(int Id, string FirstName, string LastName, int CountryId, string CountryName);
public record ActorCreateUpdateDto(string FirstName, string LastName, int CountryId);

// Movies



public record MovieDto(
    int Id,
    string Title,
    string Review,
    int GenreId,
    string GenreName,
    int CountryId,
    string CountryName,
    int DirectorId,
    string DirectorFullName,
    IReadOnlyList<int> ActorIds,
    IReadOnlyList<string> ActorFullNames,
    string CoverImageUrl,
    string TrailerCode
);

public record MovieCreateUpdateDto(
    string Title,
    string Review,
    int GenreId,
    int CountryId,
    int DirectorId,
    IReadOnlyList<int> ActorIds,
    string CoverImageUrl,
    string TrailerCode
);