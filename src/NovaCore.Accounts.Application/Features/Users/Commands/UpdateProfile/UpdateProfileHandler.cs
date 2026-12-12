using NovaCore.Accounts.Application.Abstractions.Caching;
using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Domain.Users.ValueObjects;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.Application.Features.Users.Commands.UpdateProfile;

public sealed class UpdateProfileHandler(
    ICurrentUserService currentUser,
    IUserWriteService userWriteService,
    IAccountSnapshotCache snapshotCache) : ICommandHandler<UpdateProfileCommand>
{
    public async Task Handle(
        UpdateProfileCommand request,
        CancellationToken ct = default)
    {
        var id = currentUser.GetUserId() ?? throw new UnauthorizedException();
        var name = PersonalName.Create(
            request.FirstName,
            request.MiddleName,
            request.LastName);
        var language = string.IsNullOrWhiteSpace(request.Language) ? null : LanguageCode.Create(request.Language);

        await userWriteService.UpdateAsync(
            id,
            user =>
            {
                user.Rename(user.Username, name.FullName);
                user.UpdateProfile(
                    name,
                    request.Birthday,
                    request.Gender,
                    request.Biography ?? string.Empty,
                    request.Occupation,
                    request.Company,
                    request.Website,
                    language,
                    request.TimeZone,
                    request.CountryCode);
            },
            ct);
        await snapshotCache.InvalidateAsync(id, ct);
    }
}
