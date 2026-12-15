using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.APP.Features.Movies;
using Movies.Core.Domain;
using Movies.Core.Services;

namespace Movies.APP.Features.Directors;

public class DirectorQueryRequest
    : Record, IRequest<IQueryable<DirectorQueryResponse>>
{
}

public class DirectorQueryResponse : Record
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public bool IsRetired { get; set; }

    public string FullNameR { get; set; }
    public string IsRetiredR { get; set; }
    public int MovieCountR { get; set; }
    public string MovieNamesR { get; set; }
    public List<MovieQueryResponse> MoviesR { get; set; }
}

public class DirectorQueryHandler : DbService<Director>,
    IRequestHandler<DirectorQueryRequest, IQueryable<DirectorQueryResponse>>
{
    public DirectorQueryHandler(DbContext db) : base(db)
    {
    }

    protected override IQueryable<Director> DbQuery()
    {
        return base.DbQuery()
            .Include(d => d.Movies)
            .OrderBy(d => d.FirstName)
            .ThenBy(d => d.LastName);
    }

    public Task<IQueryable<DirectorQueryResponse>> Handle(
        DirectorQueryRequest request,
        CancellationToken cancellationToken)
    {
        var query = DbQuery().Select(d => new DirectorQueryResponse
        {
            Id = d.Id,
            FirstName = d.FirstName,
            LastName = d.LastName,
            IsRetired = d.IsRetired,
            FullNameR = d.FirstName + " " + d.LastName,
            IsRetiredR = d.IsRetired ? "Yes" : "No",
            MovieCountR = d.Movies.Count,
            MovieNamesR = string.Join(", ", d.Movies
                .OrderBy(m => m.Name)
                .Select(m => m.Name)),
            MoviesR = d.Movies
                .OrderBy(m => m.Name)
                .Select(m => new MovieQueryResponse
                {
                    Id = m.Id,
                    Name = m.Name,
                    ReleaseDate = m.ReleaseDate,
                    ReleaseDateR = m.ReleaseDate.HasValue
                        ? m.ReleaseDate.Value.ToShortDateString()
                        : string.Empty,
                    TotalRevenue = m.TotalRevenue,
                    TotalRevenueR = m.TotalRevenue.ToString("C2"),
                    DirectorId = m.DirectorId
                }).ToList()
        });

        return Task.FromResult(query);
    }
}