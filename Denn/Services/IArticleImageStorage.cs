namespace Denn.Services;

public interface IArticleImageStorage
{
    /// <summary>
    /// Saves an uploaded image under wwwroot/uploads/article-images and returns a site-root-relative URL, or null if invalid.
    /// </summary>
    Task<string?> SaveUploadedImageAsync(Stream content, string contentType, string fileName, CancellationToken cancellationToken = default);
}
