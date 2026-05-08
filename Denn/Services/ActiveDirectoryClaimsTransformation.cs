using System.Security.Claims;
using Denn.Security;
using Microsoft.AspNetCore.Authentication;

namespace Denn.Services;

/// <summary>
/// Enriches the Windows-authenticated principal with LDAP attributes (e.g. display name, mail).
/// </summary>
public sealed class ActiveDirectoryClaimsTransformation : IClaimsTransformation
{
    private readonly IActiveDirectoryUserLookup _lookup;

    public ActiveDirectoryClaimsTransformation(IActiveDirectoryUserLookup lookup)
    {
        _lookup = lookup;
    }

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not { IsAuthenticated: true })
            return principal;

        if (principal.Identity is not ClaimsIdentity existingIdentity)
            return principal;

        if (existingIdentity.HasClaim(static c => c.Type == IdentityClaimTypes.DisplayName))
            return principal;

        var profile = await _lookup.GetProfileAsync(existingIdentity.Name).ConfigureAwait(false);
        if (string.IsNullOrEmpty(profile.DisplayName) && string.IsNullOrEmpty(profile.Email))
            return principal;

        var claims = new List<Claim>(existingIdentity.Claims);
        if (!string.IsNullOrEmpty(profile.DisplayName))
            claims.Add(new Claim(IdentityClaimTypes.DisplayName, profile.DisplayName));
        if (!string.IsNullOrEmpty(profile.Email))
            claims.Add(new Claim(ClaimTypes.Email, profile.Email));

        var newIdentity = new ClaimsIdentity(
            claims,
            existingIdentity.AuthenticationType,
            existingIdentity.NameClaimType,
            existingIdentity.RoleClaimType);

        return new ClaimsPrincipal(newIdentity);
    }
}
