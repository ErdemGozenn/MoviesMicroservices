using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.Core.Domain;
using Movies.Core.Models;
using Movies.Core.Services;

namespace Movies.APP.Features.Genres;

public class GenreRemoveRequest : Record, IRequest<CommandResponse>
{
}

public class GenreRemoveHandler : DbService<Genre>,
    IRequestHandler<GenreRemoveRequest, CommandResponse>
{
    public GenreRemoveHandler(DbContext db) : base(db)
    {
    }

    protected override IQueryable<Genre> DbQuery()
    {
        return base.DbQuery().Include(g => g.MovieGenres);
    }

    public async Task<CommandResponse> Handle(
        GenreRemoveRequest request,
        CancellationToken cancellationToken)
    {
        var genreEntity = await DbSingleAsync(request.Id, cancellationToken);

        if (genreEntity is null)
            return Error("Genre not found!");

        DbRemove(genreEntity.MovieGenres);

        await DbRemoveAsync(genreEntity, cancellationToken);

        return Success(genreEntity.Id, $"{genreEntity.Name} genre deleted successfully.");
    }
}