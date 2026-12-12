using NovaCore.Accounts.Persistence.Engine;

namespace NovaCore.Accounts.Persistence.Contexts.Auth.Accounts.Repositories;

public sealed class DeviceRepo(AccountsDbContext context)
    : AccountsBaseRepository<Device>(context), IDeviceRepository
{
}
