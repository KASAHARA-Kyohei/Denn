namespace Denn.Security;

/// <summary>
/// LDAP の displayName などを載せるクレーム種別（標準の <see cref="System.Security.Claims.ClaimTypes"/> に DisplayName 定数がないため）。
/// </summary>
public static class IdentityClaimTypes
{
    public const string DisplayName = "http://schemas.microsoft.com/identity/claims/displayname";
}
