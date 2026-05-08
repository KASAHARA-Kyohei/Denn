namespace Denn.Services;

public sealed class ArticleImageStorage : IArticleImageStorage
{
    public const long MaxBytes = 12 * 1024 * 1024;

    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ArticleImageStorage> _logger;

    public ArticleImageStorage(IWebHostEnvironment environment, ILogger<ArticleImageStorage> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<string?> SaveUploadedImageAsync(
        Stream content,
        string contentType,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var ext = NormalizeExtension(contentType, fileName);
        if (ext is null)
            return null;

        var uploads = Path.Combine(_environment.WebRootPath, "uploads", "article-images");
        try
        {
            Directory.CreateDirectory(uploads);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not create upload directory.");
            return null;
        }

        var storedName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(uploads, storedName);

        try
        {
            await using var fs = File.Create(fullPath);
            var buffer = new byte[81920];
            long total = 0;
            int read;
            while ((read = await content.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken)) > 0)
            {
                total += read;
                if (total > MaxBytes)
                {
                    await fs.DisposeAsync();
                    File.Delete(fullPath);
                    return null;
                }

                await fs.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
            }

            if (total == 0)
            {
                await fs.DisposeAsync();
                File.Delete(fullPath);
                return null;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to save article image.");
            try
            {
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch
            {
                /* ignore */
            }

            return null;
        }

        return $"/uploads/article-images/{storedName}";
    }

    private static string? NormalizeExtension(string contentType, string fileName)
    {
        var ext = ContentTypeToExtension(contentType);
        if (string.IsNullOrEmpty(ext))
        {
            var fromName = Path.GetExtension(fileName);
            if (!string.IsNullOrEmpty(fromName))
                ext = fromName.ToLowerInvariant();
        }

        if (string.IsNullOrEmpty(ext) || ext.Length > 6)
            return null;

        ext = ext.ToLowerInvariant();
        if (ext == ".jpeg")
            ext = ".jpg";

        return ext is ".jpg" or ".png" or ".gif" or ".webp" ? ext : null;
    }

    private static string? ContentTypeToExtension(string contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
            return null;

        var semi = contentType.IndexOf(';');
        var ct = semi >= 0 ? contentType[..semi].Trim() : contentType.Trim();

        return ct.ToLowerInvariant() switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/gif" => ".gif",
            "image/webp" => ".webp",
            _ => null
        };
    }
}
