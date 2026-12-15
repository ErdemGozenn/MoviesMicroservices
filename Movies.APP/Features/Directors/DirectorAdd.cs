using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.Core.Domain;
using Movies.Core.Models;
using Movies.Core.Services;

namespace Movies.APP.Features.Directors;

public class DirectorAddRequest : Record, IRequest<CommandResponse>
{
    [Required(ErrorMessage = "{0} is required!")]
    [StringLength(50, ErrorMessage = "{0} must be maximum {1} characters!")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "{0} is required!")]
    [StringLength(50, ErrorMessage = "{0} must be maximum {1} characters!")]
    public string LastName { get; set; }

    public bool IsRetired { get; set; }
}

public class DirectorAddHandler : DbService<Director>,
    IRequestHandler<DirectorAddRequest, CommandResponse>
{
    public DirectorAddHandler(DbContext db) : base(db)
    {
    }

    public async Task<CommandResponse> Handle(
        DirectorAddRequest request,
        CancellationToken cancellationToken)
    {
        if (await DbQuery().AnyAsync(d =>
            d.FirstName == request.FirstName.Trim() &&
            d.LastName == request.LastName.Trim(), cancellationToken))
            return Error("Director with the same full name exists!");

        var directorEntity = new Director
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            IsRetired = request.IsRetired
        };

        await DbAddAsync(directorEntity, cancellationToken);

        return Success(directorEntity.Id, "Director created successfully.");
    }
}