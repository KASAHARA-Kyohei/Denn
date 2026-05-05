using System.ComponentModel.DataAnnotations;
using Denn.Models;

namespace Denn.Components.Pages.Articles;

public class EditArticleModel
{
    [Required(ErrorMessage = "タイトルを入力してください。")]
    [MaxLength(200, ErrorMessage = "タイトルは200文字以内で入力してください。")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "絵文字を入力してください。")]
    [MaxLength(16, ErrorMessage = "絵文字は16文字以内で入力してください。")]
    public string Emoji { get; set; } = "📝";

    [Required(ErrorMessage = "本文を入力してください。")]
    public string BodyMarkdown { get; set; } = string.Empty;

    public ArticleStatus Status { get; set; } = ArticleStatus.Draft;

    [MaxLength(500, ErrorMessage = "タグは合計500文字以内で入力してください。")]
    public string TagsText { get; set; } = string.Empty;
}
