using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.Common;

public static class ContentCommandExtensions
{
    /// <summary>
    /// Copia los campos comunes del comando a la entidad y sincroniza sus géneros.
    /// La entidad debe venir con <see cref="Content.Genres"/> cargado.
    /// </summary>
    public static void ApplyTo(this IContentCommand command, Content entity)
    {
        entity.Title = command.Title;
        entity.OriginalTitle = command.OriginalTitle;
        entity.Synopsis = command.Synopsis;
        entity.ReleaseYear = command.ReleaseYear;
        entity.AgeRating = command.AgeRating;
        entity.OriginalLanguage = command.OriginalLanguage;
        entity.PosterUrl = command.PosterUrl;
        entity.BackdropUrl = command.BackdropUrl;
        entity.TrailerUrl = command.TrailerUrl;
        entity.CountryId = command.CountryId;

        var genreIds = command.GenreIds.Distinct().ToList();

        foreach (var removed in entity.Genres.Where(g => !genreIds.Contains(g.GenreId)).ToList())
        {
            entity.Genres.Remove(removed);
        }

        foreach (var added in genreIds.Where(id => entity.Genres.All(g => g.GenreId != id)))
        {
            entity.Genres.Add(new ContentGenre { GenreId = added });
        }
    }
}
