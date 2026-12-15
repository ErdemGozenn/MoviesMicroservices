using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Movies.APP.Domain;
using Movies.Core.Domain;
using Movies.Core.Models;
using Movies.Core.Services;

namespace Movies.APP.Features.Directors;

public class DirectorUpdateRequest : Record, IRequest<CommandResponse>
{
    [Required, StringLength(50)]
    public string FirstName { get; set; }

    [Required, StringLength(50)]
    public string LastName { get; set; }

    public bool IsRetired { get; set; }
}

public class DirectorUpdateHandler : DbService<Director>,
    IRequestHandler<DirectorUpdateRequest, CommandResponse>
{
    public DirectorUpdateHandler(DbContext db) : base(db)
    {
    }

    public async Task<CommandResponse> Handle(
        DirectorUpdateRequest request,
        CancellationToken cancellationToken)
    {
        if (await DbQuery().AnyAsync(d => d.Id != request.Id &&
            d.FirstName == request.FirstName.Trim() &&
            d.LastName == request.LastName.Trim(), cancellationToken))
            return Error("Director with the same full name exists!");

        var directorEntity = await DbSingleAsync(request.Id, cancellationToken);

        if (directorEntity is null)
            return Error("Director not found!");

        directorEntity.FirstName = request.FirstName.Trim();
        directorEntity.LastName = request.LastName.Trim();
        directorEntity.IsRetired = request.IsRetired;

        await DbUpdateAsync(directorEntity, cancellationToken);

        return Success(directorEntity.Id, "Director updated successfully.");
    }
}