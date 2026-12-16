using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.Accounts.Domain.Users.ValueObjects;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Users.Users.Write;

public sealed class UserWriteService(
    AccountsDbContext dbContext) : IUserWriteService, IPersistenceService
{
    public async Task AddAsync(
        User user,
        CancellationToken ct = default)
    {
        await dbContext.Users.AddAsync(user, ct);
    }

    public async Task RenameAsync(
        Guid id,
        string username,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            user => user.Rename(username, user.DisplayName),
            ct);
    }

    public async Task UpdateBasicInfoAsync(
        Guid id,
        string? displayName,
        string? phoneNumber,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            user =>
            {
                if (displayName is not null)
                    user.ChangeDisplayName(displayName);

                if (!string.IsNullOrWhiteSpace(phoneNumber))
                    user.SetPrimaryValue(ContactType.Phone, phoneNumber.Trim());
            },
            ct);
    }

    public async Task UpdateProfileAsync(
        Guid id,
        string displayName,
        PersonalName name,
        DateOnly? birthday,
        Gender gender,
        string biography,
        string? occupation,
        string? company,
        string? website,
        LanguageCode? language,
        string? timeZone,
        string? countryCode,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            user =>
            {
                user.Rename(user.Username, displayName);
                user.UpdateProfile(
                    name,
                    birthday,
                    gender,
                    biography,
                    occupation,
                    company,
                    website,
                    language,
                    timeZone,
                    countryCode);
            },
            ct);
    }

    public async Task SetAvatarAsync(
        Guid id,
        Guid mediaId,
        Guid? thumbnailMediaId,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            user => user.SetAvatar(mediaId, thumbnailMediaId),
            ct);
    }

    public async Task RemoveAvatarAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            user => user.RemoveAvatar(),
            ct);
    }

    public async Task MarkDeletedAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await UpdateAsync(
            id,
            user => user.MarkDeleted(),
            ct);
    }

    /// <summary>
    /// Loads a user with its details, applies a change and saves
    /// </summary>
    /// <param name="id">User id</param>
    /// <param name="change">Change to apply</param>
    private async Task UpdateAsync(
        Guid id,
        Action<User> change,
        CancellationToken ct)
    {
        var user = await dbContext.Users
            .Include(x => x.Avatar)
            .Include(x => x.Profile)
            .Include(x => x.Contacts)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(User), id);
        change(user);

        await dbContext.SaveChangesAsync(ct);
    }
}
