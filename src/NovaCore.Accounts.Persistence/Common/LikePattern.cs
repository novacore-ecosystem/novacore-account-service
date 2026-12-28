namespace NovaCore.Accounts.Persistence.Common;

internal static class LikePattern
{
    /// <summary>
    /// Escapes the characters that act as wildcards in a LIKE pattern
    /// </summary>
    /// <param name="text">Text to match literally</param>
    /// <returns>The escaped text</returns>
    public static string Escape(string text)
        => text
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
}
