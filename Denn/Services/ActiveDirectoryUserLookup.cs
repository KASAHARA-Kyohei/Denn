using System.DirectoryServices;
using System.Runtime.Versioning;
using System.Text;
using Microsoft.Extensions.Caching.Memory;

namespace Denn.Services;

[SupportedOSPlatform("windows")]
public sealed class ActiveDirectoryUserLookup : IActiveDirectoryUserLookup
{
    private readonly IConfiguration _configuration;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ActiveDirectoryUserLookup> _logger;

    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(15);

    public ActiveDirectoryUserLookup(
        IConfiguration configuration,
        IMemoryCache cache,
        ILogger<ActiveDirectoryUserLookup> logger)
    {
        _configuration = configuration;
        _cache = cache;
        _logger = logger;
    }

    public async Task<AdUserProfile> GetProfileAsync(string? windowsLogonName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(windowsLogonName))
            return new AdUserProfile(null, null);

        var enabled = _configuration.GetValue("Ldap:Enabled", true);
        if (!enabled)
            return new AdUserProfile(null, null);

        if (!TryGetLdapFilter(windowsLogonName, out var attribute, out var value))
            return new AdUserProfile(null, null);

        var cacheKey = $"ad:{attribute}:{value}";
        if (_cache.TryGetValue(cacheKey, out AdUserProfile? cached) && cached is not null)
            return cached;

        var profile = await Task.Run(() => Lookup(attribute, value), cancellationToken).ConfigureAwait(false);
        _cache.Set(cacheKey, profile, CacheDuration);
        return profile;
    }

    public async Task<string> GetDisplayNameOrAccountAsync(string? account, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(account))
            return "不明ユーザー";

        var profile = await GetProfileAsync(account, cancellationToken).ConfigureAwait(false);
        return string.IsNullOrWhiteSpace(profile.DisplayName) ? account : profile.DisplayName;
    }

    private static bool TryGetLdapFilter(string windowsLogonName, out string attribute, out string value)
    {
        var trimmed = windowsLogonName.Trim();
        var backslash = trimmed.IndexOf('\\');
        if (backslash >= 0 && backslash < trimmed.Length - 1)
        {
            attribute = "sAMAccountName";
            value = trimmed[(backslash + 1)..];
            return value.Length > 0;
        }

        if (trimmed.Contains('@', StringComparison.Ordinal))
        {
            attribute = "userPrincipalName";
            value = trimmed;
            return true;
        }

        attribute = "sAMAccountName";
        value = trimmed;
        return value.Length > 0;
    }

    private AdUserProfile Lookup(string attribute, string value)
    {
        try
        {
            using var searchRoot = OpenSearchRoot();
            using var searcher = new DirectorySearcher(searchRoot)
            {
                Filter = $"({attribute}={EscapeLdapFilter(value)})",
                SearchScope = SearchScope.Subtree
            };
            searcher.PropertiesToLoad.Add("displayName");
            searcher.PropertiesToLoad.Add("mail");

            var result = searcher.FindOne();
            if (result is null)
                return new AdUserProfile(null, null);

            var display = result.Properties["displayName"].Count > 0
                ? result.Properties["displayName"][0]?.ToString()
                : null;
            var mail = result.Properties["mail"].Count > 0
                ? result.Properties["mail"][0]?.ToString()
                : null;

            return new AdUserProfile(display, mail);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Active Directory lookup failed for {Attribute}.", attribute);
            return new AdUserProfile(null, null);
        }
    }

    private DirectoryEntry OpenSearchRoot()
    {
        var configuredRoot = _configuration["Ldap:SearchRoot"];
        if (!string.IsNullOrWhiteSpace(configuredRoot))
            return CreateDirectoryEntry(NormalizeLdapPath(configuredRoot));

        using var rootDse = CreateDirectoryEntry("LDAP://RootDSE");
        var defaultNc = rootDse.Properties["defaultNamingContext"][0]?.ToString();
        if (string.IsNullOrEmpty(defaultNc))
            throw new InvalidOperationException("Could not read defaultNamingContext from RootDSE.");

        return CreateDirectoryEntry($"LDAP://{defaultNc}");
    }

    private DirectoryEntry CreateDirectoryEntry(string path)
    {
        var user = _configuration["Ldap:BindUser"];
        var password = _configuration["Ldap:BindPassword"];
        if (!string.IsNullOrWhiteSpace(user) && !string.IsNullOrWhiteSpace(password))
            return new DirectoryEntry(path, user, password);

        return new DirectoryEntry(path);
    }

    private static string NormalizeLdapPath(string configured)
    {
        var t = configured.Trim();
        return t.StartsWith("LDAP://", StringComparison.OrdinalIgnoreCase) ? t : $"LDAP://{t}";
    }

    /// <summary> RFC 4515 filter escaping. </summary>
    private static string EscapeLdapFilter(string input)
    {
        var sb = new StringBuilder(input.Length + 8);
        foreach (var c in input)
        {
            switch (c)
            {
                case '\\':
                    sb.Append(@"\5c");
                    break;
                case '*':
                    sb.Append(@"\2a");
                    break;
                case '(':
                    sb.Append(@"\28");
                    break;
                case ')':
                    sb.Append(@"\29");
                    break;
                case '\0':
                    sb.Append(@"\00");
                    break;
                default:
                    sb.Append(c);
                    break;
            }
        }

        return sb.ToString();
    }
}
