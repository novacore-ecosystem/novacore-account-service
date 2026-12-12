using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.Accounts.Persistence.Engine;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Persistence;

namespace NovaCore.Accounts.Persistence.Contexts.Users.Users.Write;

public sealed class UserWriteService(AccountsDbContext dbContext) : IUserWriteService, IPersistenceService
{
    public async Task AddAsync(
        User user,
        CancellationToken ct = default)
    {
        await dbContext.Users.AddAsync(user, ct);
    }

    public async Task UpdateAsync(
        Guid id,
        Action<User> change,
        CancellationToken ct = default)
    {
        var user = await dbContext.Users
            .Include(x => x.Profile)
            .Include(x => x.Contacts)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(User), id);

        change(user);

        await dbContext.SaveChangesAsync(ct);
    }
}
