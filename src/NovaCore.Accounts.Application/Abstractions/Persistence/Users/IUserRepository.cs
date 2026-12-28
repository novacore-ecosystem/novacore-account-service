using NovaCore.Accounts.Domain.Users;
using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Users;

public interface IUserRepository : ICrudRepository<User, Guid>
{
    /// <summary>
    /// Changes a live user loaded with profile, avatar and contacts
    /// </summary>
    /// <param name="id">User id</param>
    /// <param name="change">Change to apply</param>
    Task UpdateWithDetailsAsync(
        Guid id,
        Action<User> change,
        CancellationToken ct = default);
}
