namespace NovaCore.Accounts.Application.Common.Validation;

/// <summary>
/// Shared validation rules for phone numbers
/// </summary>
public static class PhoneNumberRules
{
    private const string _pattern = @"^\+?[0-9]{8,15}$";

    /// <summary>
    /// Requires digits only, optionally led by a plus sign; null passes
    /// </summary>
    /// <param name="rule">Rule builder</param>
    /// <typeparam name="T">Validated type</typeparam>
    /// <returns>The same builder</returns>
    public static IRuleBuilderOptions<T, string?> IsPhoneNumber<T>(
        this IRuleBuilder<T, string?> rule)
        => rule
            .Matches(_pattern)
            .WithMessage("Phone number must be 8 to 15 digits, optionally starting with +.");
}
