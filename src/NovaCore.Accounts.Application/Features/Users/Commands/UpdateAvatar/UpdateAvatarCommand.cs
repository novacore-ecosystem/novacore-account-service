namespace NovaCore.Accounts.Application.Features.Users.Commands.UpdateAvatar;

public sealed record UpdateAvatarCommand(
    Guid MediaId,
    Guid? ThumbnailMediaId) : ICommand;
