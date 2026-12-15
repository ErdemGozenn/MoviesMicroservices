using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.Core.Domain;
using Movies.Core.Models;
using Movies.Core.Services;

namespace Movies.APP.Features.Movies;

public class MovieUpdateRequest : Record, IRequest<CommandResponse>
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string Name { get; set; }

    public DateTime? ReleaseDate { get; set; }

    [Required]
    public decimal? TotalRevenue { get; set; }

    [Required]
    public int? DirectorId { get; set; }

    [Required]
    public List<int> GenreIds { get; set; }
}

public class MovieUpdateHandler : DbService<Movie>,
    IRequestHandler<MovieUpdateRequest, CommandResponse>
{
    public MovieUpdateHandler(DbContext db) : base(db)
    {
    }

    protected override IQueryable<Movie> DbQuery()
        => base.DbQuery().Include(m => m.MovieGenres);

    public async Task<CommandResponse> Handle(
        MovieUpdateRequest request,
        CancellationToken cancellationToken)
    {
        if (await DbQuery().AnyAsync(m => m.Id != request.Id &&
            m.Name == request.Name.Trim(), cancellationToken))
            return Error("Movie with the same name exists!");

        var movieEntity = await DbSingleAsync(request.Id, cancellationToken);

        if (movieEntity is null)
            return Error("Movie not found!");

        if (request.GenreIds is not null)
            DbRemove(movieEntity.MovieGenres);

        movieEntity.Name = request.Name.Trim();
        movieEntity.ReleaseDate = request.ReleaseDate;
        movieEntity.TotalRevenue = request.TotalRevenue ?? 0;
        movieEntity.DirectorId = request.DirectorId ?? 0;
        movieEntity.GenreIds = request.GenreIds;

        await DbUpdateAsync(movieEntity, cancellationToken);

        return Success(movieEntity.Id, "Movie updated successfully!");
    }
}