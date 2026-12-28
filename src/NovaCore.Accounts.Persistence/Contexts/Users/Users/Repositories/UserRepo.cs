using NovaCore.Accounts.Application.Abstractions.Persistence.Users;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.Accounts.Persistence.Contexts.Users.Users.Repositories;

public sealed class UserRepo(AccountsDbContext context)
    : AccountsBaseRepository<User>(context), IUserRepository
{
    public async Task UpdateWithDetailsAsync(
        Guid id,
        Action<User> change,
        CancellationToken ct = default)
    {
        var user = await _dbContext.Users
            .Include(x => x.Avatar)
            .Include(x => x.Profile)
            .Include(x => x.Contacts)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct)
            ?? throw new NotFoundException(nameof(User), id);
        change(user);
    }
}
