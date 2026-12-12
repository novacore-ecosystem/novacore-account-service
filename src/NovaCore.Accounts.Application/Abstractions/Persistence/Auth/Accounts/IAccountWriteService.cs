using NovaCore.Accounts.Domain.Auth.Accounts;
using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Accounts.Application.Abstractions.Persistence.Auth.Accounts;

public interface IAccountWriteService
{
    /// <summary>
    /// Stages a new account; the caller commits.
    /// </summary>
    /// <param name="account">Account to add</param>
    Task AddAsync(
        Account account,
        CancellationToken ct = default);

    /// <summary>
    /// Changes the sign-in name.
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="username">New sign-in name</param>
    Task ChangeUsernameAsync(
        Guid id,
        string username,
        CancellationToken ct = default);

    /// <summary>
    /// Lets an account that waited for approval sign in.
    /// </summary>
    /// <param name="id">Account id</param>
    Task ApproveAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Marks the account as removed.
    /// </summary>
    /// <param name="id">Account id</param>
    Task MarkDeletedAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Stores a new email confirmation code.
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="codeHash">Hash of the code</param>
    /// <param name="expiresAt">End of validity of the code</param>
    /// <param name="now">Current moment</param>
    Task IssueEmailVerificationAsync(
        Guid id,
        string codeHash,
        DateTime expiresAt,
        DateTime now,
        CancellationToken ct = default);

    /// <summary>
    /// Starts a change of the address and stores the code sent to the new one.
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="newEmail">New address</param>
    /// <param name="codeHash">Hash of the code</param>
    /// <param name="expiresAt">End of validity of the code</param>
    /// <param name="now">Current moment</param>
    Task RequestEmailChangeAsync(
        Guid id,
        Email newEmail,
        string codeHash,
        DateTime expiresAt,
        DateTime now,
        CancellationToken ct = default);

    /// <summary>
    /// Checks a code and applies the pending address when it matches.
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="codeHash">Hash of the code entered</param>
    /// <param name="maxFailures">Wrong codes allowed per sent code</param>
    /// <param name="now">Current moment</param>
    /// <returns>True when the address changed</returns>
    Task<bool> ConfirmEmailChangeAsync(
        Guid id,
        string codeHash,
        int maxFailures,
        DateTime now,
        CancellationToken ct = default);

    /// <summary>
    /// Checks an email confirmation code and confirms the email when it matches.
    /// </summary>
    /// <param name="id">Account id</param>
    /// <param name="codeHash">Hash of the code entered</param>
    /// <param name="maxFailures">Wrong codes allowed per sent code</param>
    /// <param name="now">Current moment</param>
    /// <returns>True when the email became confirmed</returns>
    Task<bool> ConfirmEmailAsync(
        Guid id,
        string codeHash,
        int maxFailures,
        DateTime now,
        CancellationToken ct = default);
}
