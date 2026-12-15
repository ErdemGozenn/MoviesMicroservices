using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.Core.Domain;
using Movies.Core.Models;
using Movies.Core.Services;

namespace Movies.APP.Features.Movies;

public class MovieAddRequest : Record, IRequest<CommandResponse>
{
    [Required(ErrorMessage = "{0} is required!")]
    [StringLength(100, MinimumLength = 1,
        ErrorMessage = "{0} must be minimum {2} maximum {1} characters!")]
    public string Name { get; set; }

    public DateTime? ReleaseDate { get; set; }

    [Required(ErrorMessage = "{0} is required!")]
    public decimal? TotalRevenue { get; set; }

    [Required(ErrorMessage = "{0} is required!")]
    public int? DirectorId { get; set; }

    [Required(ErrorMessage = "At least one genre is required!")]
    public List<int> GenreIds { get; set; }
}

public class MovieAddHandler : DbService<Movie>,
    IRequestHandler<MovieAddRequest, CommandResponse>
{
    public MovieAddHandler(DbContext db) : base(db)
    {
    }

    public async Task<CommandResponse> Handle(
        MovieAddRequest request,
        CancellationToken cancellationToken)
    {
        if (await DbQuery().AnyAsync(m =>
            m.Name == request.Name.Trim(), cancellationToken))
            return Error("Movie with the same name exists!");

        var movieEntity = new Movie
        {
            Name = request.Name.Trim(),
            ReleaseDate = request.ReleaseDate,
            TotalRevenue = request.TotalRevenue ?? 0,
            DirectorId = request.DirectorId ?? 0,
            GenreIds = request.GenreIds
        };

        await DbAddAsync(movieEntity, cancellationToken);

        return Success(movieEntity.Id, "Movie created successfully.");
    }
}