using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.Core.Domain;
using Movies.Core.Models;
using Movies.Core.Services;

namespace Movies.APP.Features.Movies;

public class MovieRemoveRequest : Record, IRequest<CommandResponse>
{
}

public class MovieRemoveHandler : DbService<Movie>,
    IRequestHandler<MovieRemoveRequest, CommandResponse>
{
    public MovieRemoveHandler(DbContext db) : base(db)
    {
    }

    protected override IQueryable<Movie> DbQuery()
    {
        return base.DbQuery().Include(m => m.MovieGenres);
    }

    public async Task<CommandResponse> Handle(
        MovieRemoveRequest request,
        CancellationToken cancellationToken)
    {
        var movieEntity = await DbSingleAsync(request.Id, cancellationToken);

        if (movieEntity is null)
            return Error("Movie not found!");

        DbRemove(movieEntity.MovieGenres);

        await DbRemoveAsync(movieEntity, cancellationToken);

        return Success(movieEntity.Id, "Movie deleted successfully.");
    }
}