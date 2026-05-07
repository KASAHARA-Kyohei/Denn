using System.ComponentModel.DataAnnotations;

namespace Denn.Models;

public class ArticleLike
{
    public int Id { get; set; }

    public int ArticleId { get; set; }

    public Article Article { get; set; } = null!;

    [Required]
    [MaxLength(256)]
    public string UserAccount { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
