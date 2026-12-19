namespace NovaCore.Accounts.Domain.Users;

/// <summary>
/// Interface and locale preferences of a user
/// </summary>
public sealed class UserSetting : BaseEntity, IAuditable
{
    /// <summary>User the settings belong to</summary>
    public Guid UserId { get; private set; }
    /// <summary>Colour theme</summary>
    public ThemeMode Theme { get; private set; } = ThemeMode.System;
    /// <summary>Interface language</summary>
    public LanguageCode? Language { get; private set; }
    /// <summary>Currency code</summary>
    public string? Currency { get; private set; }
    /// <summary>Time zone id</summary>
    public string? TimeZone { get; private set; }
    /// <summary>Date pattern</summary>
    public string? DateFormat { get; private set; }
    /// <summary>Clock style</summary>
    public TimeFormat TimeFormat { get; private set; } = TimeFormat.TwentyFourHours;
    /// <summary>First day of the week</summary>
    public WeekDay FirstDayOfWeek { get; private set; } = WeekDay.Monday;
    /// <summary>Saved dashboard layout</summary>
    public string? DashboardLayout { get; private set; }
    /// <summary>Whether the sidebar starts collapsed</summary>
    public bool SidebarCollapsed { get; private set; }
    /// <summary>Rows per page in lists</summary>
    public int ItemsPerPage { get; private set; } = 20;

    private UserSetting()
    {
    }

    /// <summary>
    /// Creates settings with defaults
    /// </summary>
    /// <param name="userId">User id</param>
    /// <returns>The settings</returns>
    internal static UserSetting Create(
        Guid userId) => new()
        {
            UserId = userId,
        };

    /// <summary>
    /// Replaces every preference
    /// </summary>
    /// <param name="theme">Colour theme</param>
    /// <param name="language">Interface language</param>
    /// <param name="currency">Currency code</param>
    /// <param name="timeZone">Time zone id</param>
    /// <param name="dateFormat">Date pattern</param>
    /// <param name="timeFormat">Clock style</param>
    /// <param name="firstDayOfWeek">First day of the week</param>
    /// <param name="dashboardLayout">Saved dashboard layout</param>
    /// <param name="sidebarCollapsed">Sidebar starts collapsed</param>
    /// <param name="itemsPerPage">Rows per page</param>
    internal void Update(
        ThemeMode theme,
        LanguageCode? language,
        string? currency,
        string? timeZone,
        string? dateFormat,
        TimeFormat timeFormat,
        WeekDay firstDayOfWeek,
        string? dashboardLayout,
        bool sidebarCollapsed,
        int itemsPerPage)
    {
        if (itemsPerPage <= 0)
            throw ExceptionFactory.InvalidRange("Items per page must be greater than zero.");

        Theme = theme;
        Language = language;
        Currency = currency;
        TimeZone = timeZone;
        DateFormat = dateFormat;
        TimeFormat = timeFormat;
        FirstDayOfWeek = firstDayOfWeek;
        DashboardLayout = dashboardLayout;
        SidebarCollapsed = sidebarCollapsed;
        ItemsPerPage = itemsPerPage;
    }
}
