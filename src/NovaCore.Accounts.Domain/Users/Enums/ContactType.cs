namespace NovaCore.Accounts.Domain.Users.Enums;

/// <summary>
/// Channel of a contact.
/// </summary>
public enum ContactType : short
{
    /// <summary>Email.</summary>
    Email = 1,
    /// <summary>Phone.</summary>
    Phone = 2,
    /// <summary>Telegram.</summary>
    Telegram = 3,
    /// <summary>WhatsApp.</summary>
    WhatsApp = 4,
    /// <summary>WeChat.</summary>
    WeChat = 5,
    /// <summary>Line.</summary>
    Line = 6,
    /// <summary>Anything else.</summary>
    Other = 7,
}
