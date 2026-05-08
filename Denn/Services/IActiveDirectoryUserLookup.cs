namespace Denn.Services;

public interface IActiveDirectoryUserLookup
{
    /// <summary>
    /// Resolves LDAP attributes for a Windows-authenticated user (e.g. <c>DMC\0058650</c> or UPN).
    /// Results are cached in memory for a short period.
    /// </summary>
    Task<AdUserProfile> GetProfileAsync(string? windowsLogonName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns LDAP display name when available; otherwise the account string. Empty account yields "不明ユーザー".
    /// </summary>
    Task<string> GetDisplayNameOrAccountAsync(string? account, CancellationToken cancellationToken = default);
}
