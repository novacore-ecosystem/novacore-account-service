using NovaCore.Accounts.Application.Features.Users.DTOs;
using NovaCore.Accounts.Domain.Users.Enums;

namespace NovaCore.Accounts.Persistence.Contexts.Users.Users.Mapping;

internal static class UserMappings
{
    /// <summary>
    /// Detail of a user loaded with profile, avatar and contacts
    /// </summary>
    /// <param name="user">User entity</param>
    /// <returns>The detail</returns>
    public static UserDetailDto ToDetail(this User user)
    {
        var profile = user.Profile;
        var phone = user.Contacts
            .Where(x => x.ContactType == ContactType.Phone)
            .OrderByDescending(x => x.IsPrimary)
            .FirstOrDefault()?.Value;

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
            profile?.CountryCode,
            phone,
            user.IsProfileCompleted,
            user.Avatar?.MediaId);
    }
}
