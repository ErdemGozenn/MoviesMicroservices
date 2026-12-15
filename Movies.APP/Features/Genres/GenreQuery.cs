using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.APP.Features.Movies;
using Movies.Core.Domain;
using Movies.Core.Services;

namespace Movies.APP.Features.Genres;

public class GenreQueryRequest
    : Record, IRequest<IQueryable<GenreQueryResponse>>
{
}

public class GenreQueryResponse : Record
{
    public string Name { get; set; }

    public int MovieCountR { get; set; }
    public string MovieNamesR { get; set; }
    public List<MovieQueryResponse> MoviesR { get; set; }
}

public class GenreQueryHandler : DbService<Genre>,
    IRequestHandler<GenreQueryRequest, IQueryable<GenreQueryResponse>>
{
    public GenreQueryHandler(DbContext db) : base(db)
    {
    }

    protected override IQueryable<Genre> DbQuery()
    {
        return base.DbQuery()
            .Include(g => g.MovieGenres)
            .ThenInclude(mg => mg.Movie)
            .OrderBy(g => g.Name);
    }

    public Task<IQueryable<GenreQueryResponse>> Handle(
        GenreQueryRequest request,
        CancellationToken cancellationToken)
    {
        var query = DbQuery().Select(g => new GenreQueryResponse
        {
            Id = g.Id,
            Name = g.Name,
            MovieCountR = g.MovieGenres.Count,
            MovieNamesR = string.Join(", ", g.MovieGenres
                .OrderBy(mg => mg.Movie.Name)
                .Select(mg => mg.Movie.Name)),
            MoviesR = g.MovieGenres
                .OrderBy(mg => mg.Movie.Name)
                .Select(mg => new MovieQueryResponse
                {
                    Id = mg.Movie.Id,
                    Name = mg.Movie.Name,
                    ReleaseDate = mg.Movie.ReleaseDate,
                    ReleaseDateR = mg.Movie.ReleaseDate.HasValue
                        ? mg.Movie.ReleaseDate.Value.ToShortDateString()
                        : string.Empty,
                    TotalRevenue = mg.Movie.TotalRevenue,
                    TotalRevenueR = mg.Movie.TotalRevenue.ToString("C2"),
                    DirectorId = mg.Movie.DirectorId
                }).ToList()
        });

        return Task.FromResult(query);
    }
}