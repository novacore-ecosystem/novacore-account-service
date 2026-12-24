namespace NovaCore.Accounts.Application.Common;

public static class SystemRoles
{
    /// <summary>Code of the role every registered account receives by default</summary>
    public const string User = "user";
    /// <summary>Code of the role of ecosystem administrators who support the root account</summary>
    public const string SystemAdmin = "system_admin";

    /// <summary>Code of the role of platform operators with control-plane permissions only</summary>
    public const string Operator = "operator";
}
