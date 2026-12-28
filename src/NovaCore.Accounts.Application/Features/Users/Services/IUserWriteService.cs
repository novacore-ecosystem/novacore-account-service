using NovaCore.Accounts.Domain.Users;
using NovaCore.Accounts.Domain.Users.Enums;
using NovaCore.Accounts.Domain.Users.ValueObjects;
using NovaCore.BuildingBlock.Domain.ValueObjects;

using NovaCore.Accounts.Application.Abstractions.Persistence.Users;

namespace NovaCore.Accounts.Application.Features.Users.Services;

public interface IUserWriteService
{
    /// <summary>
    /// Stages a new user; the caller commits
    /// </summary>
    /// <param name="user">User to add</param>
    Task AddAsync(
        User user,
        CancellationToken ct = default);

    /// <summary>
    /// Changes the sign-in name and keeps the shown name
    /// </summary>
    /// <param name="id">User id</param>
    /// <param name="username">New sign-in name</param>
    Task RenameAsync(
        Guid id,
        string username,
        CancellationToken ct = default);

    /// <summary>
    /// Updates the basic details; a value left null keeps the current one
    /// </summary>
    /// <param name="id">User id</param>
    /// <param name="displayName">New shown name</param>
    /// <param name="phoneNumber">New primary phone number</param>
    Task UpdateBasicInfoAsync(
        Guid id,
        string? displayName,
        string? phoneNumber,
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the personal details and the shown name
    /// </summary>
    /// <param name="id">User id</param>
    /// <param name="displayName">Shown name</param>
    /// <param name="name">Name of the person</param>
    /// <param name="birthday">Date of birth</param>
    /// <param name="gender">Gender</param>
    /// <param name="biography">Short self description</param>
    /// <param name="occupation">Job title</param>
    /// <param name="company">Employer</param>
    /// <param name="website">Personal website</param>
    /// <param name="language">Preferred language</param>
    /// <param name="timeZone">Time zone id</param>
    /// <param name="countryCode">Country code</param>
    Task UpdateProfileAsync(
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
        CancellationToken ct = default);

    /// <summary>
    /// Replaces the picture
    /// </summary>
    /// <param name="id">User id</param>
    /// <param name="mediaId">Media of the picture</param>
    /// <param name="thumbnailMediaId">Media of the small version</param>
    Task SetAvatarAsync(
        Guid id,
        Guid mediaId,
        Guid? thumbnailMediaId,
        CancellationToken ct = default);

    /// <summary>
    /// Removes the picture
    /// </summary>
    /// <param name="id">User id</param>
    Task RemoveAvatarAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Marks the user as removed
    /// </summary>
    /// <param name="id">User id</param>
    Task MarkDeletedAsync(
        Guid id,
        CancellationToken ct = default);
}
