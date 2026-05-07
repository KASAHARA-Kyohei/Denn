using System.ComponentModel.DataAnnotations;

namespace Denn.Models;

public class Article
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    [MaxLength(16)]
    public string Emoji { get; set; } = "📝";

    [MaxLength(256)]
    public string? AuthorAccount { get; set; }

    [Required]
    public string BodyMarkdown { get; set; } = string.Empty;

    public ArticleStatus Status { get; set; } = ArticleStatus.Draft;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? PublishedAt { get; set; }

    public ICollection<ArticleTag> ArticleTags { get; set; } = new List<ArticleTag>();

    public ICollection<ArticleLike> ArticleLikes { get; set; } = new List<ArticleLike>();
}
