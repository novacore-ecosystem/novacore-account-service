using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Users.Users.Read;

public sealed class UserReadService(AccountsDbContext dbContext) : IUserReadService, IPersistenceService
{
    public async Task<UserDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(x => x.Profile)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

        if (user is null) return null;

        var profile = user.Profile;

        return new UserDetailDto(
            user.Id,
            user.Username,
            user.DisplayName,
            user.Status,
            user.UserType,
            profile?.PersonalName.FirstName,
            profile?.PersonalName.MiddleName,
            profile?.PersonalName.LastName,
            profile?.Birthday,
            profile?.Gender,
            profile?.Biography,
            profile?.Occupation,
            profile?.Company,
            profile?.Website,
            profile?.Language?.Value,
            profile?.TimeZone,
            profile?.CountryCode);
    }
}
