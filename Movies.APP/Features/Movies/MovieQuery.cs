using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.APP.Features.Directors;
using Movies.APP.Features.Genres;
using CORE.Domain;
using CORE.Services;

namespace Movies.APP.Features.Movies;

public class MovieQueryRequest : Record, IRequest<IQueryable<MovieQueryResponse>>
{
}

public class MovieQueryResponse : Record
{
    public string Name { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public decimal TotalRevenue { get; set; }
    public int DirectorId { get; set; }
    public List<int> GenreIds { get; set; }

    public string ReleaseDateR { get; set; }
    public string TotalRevenueR { get; set; }
    public string DirectorFullNameR { get; set; }
    public DirectorQueryResponse DirectorR { get; set; }
    public string GenreNamesR { get; set; }
    public List<GenreQueryResponse> GenresR { get; set; }
}

public class MovieQueryHandler : DbService<Movie>,
    IRequestHandler<MovieQueryRequest, IQueryable<MovieQueryResponse>>
{
    public MovieQueryHandler(DbContext db) : base(db)
    {
    }

    protected override IQueryable<Movie> DbQuery()
    {
        return base.DbQuery()
            .Include(m => m.Director)
            .Include(m => m.MovieGenres)
            .ThenInclude(mg => mg.Genre)
            .OrderByDescending(m => m.ReleaseDate)
            .ThenBy(m => m.Name);
    }

    public Task<IQueryable<MovieQueryResponse>> Handle(
        MovieQueryRequest request,
        CancellationToken cancellationToken)
    {
        var query = DbQuery().Select(m => new MovieQueryResponse
        {
            Id = m.Id,
            Name = m.Name,
            ReleaseDate = m.ReleaseDate,
            TotalRevenue = m.TotalRevenue,
            DirectorId = m.DirectorId,
            GenreIds = m.MovieGenres.Select(mg => mg.GenreId).ToList(),
            ReleaseDateR = m.ReleaseDate.HasValue
                ? m.ReleaseDate.Value.ToShortDateString()
                : string.Empty,
            TotalRevenueR = m.TotalRevenue.ToString("C2"),
            DirectorFullNameR = m.Director.FirstName + " " + m.Director.LastName,
            DirectorR = new DirectorQueryResponse
            {
                Id = m.Director.Id,
                FirstName = m.Director.FirstName,
                LastName = m.Director.LastName,
                IsRetired = m.Director.IsRetired,
                FullNameR = m.Director.FirstName + " " + m.Director.LastName,
                IsRetiredR = m.Director.IsRetired ? "Yes" : "No"
            },
            GenreNamesR = string.Join(", ", m.MovieGenres
                .OrderBy(mg => mg.Genre.Name)
                .Select(mg => mg.Genre.Name)),
            GenresR = m.MovieGenres
                .OrderBy(mg => mg.Genre.Name)
                .Select(mg => new GenreQueryResponse
                {
                    Id = mg.Genre.Id,
                    Name = mg.Genre.Name
                }).ToList()
        });

        return Task.FromResult(query);
    }
}