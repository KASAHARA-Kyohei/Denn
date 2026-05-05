using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Denn.Data;
using Microsoft.EntityFrameworkCore;

namespace Denn.Services;

public class SlugService
{
    public async Task<string> CreateUniqueSlugAsync(AppDbContext dbContext, string title, int? articleId = null)
    {
        var baseSlug = CreateSlug(title);
        var slug = baseSlug;
        var suffix = 2;

        while (await dbContext.Articles.AnyAsync(article => article.Slug == slug && article.Id != articleId))
        {
            slug = $"{baseSlug}-{suffix}";
            suffix++;
        }

        return slug;
    }

    private static string CreateSlug(string title)
    {
        var normalized = title.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();

        foreach (var character in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(character);

            if (category == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            builder.Append(char.IsLetterOrDigit(character) ? character : '-');
        }

        var slug = Regex.Replace(builder.ToString(), "-{2,}", "-").Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? $"article-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}" : slug[..Math.Min(slug.Length, 200)];
    }
}
