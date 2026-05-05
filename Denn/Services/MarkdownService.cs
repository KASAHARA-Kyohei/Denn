using Markdig;

namespace Denn.Services;

public class MarkdownService
{
    private readonly MarkdownPipeline pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .Build();

    public string ToHtml(string markdown)
    {
        return Markdown.ToHtml(markdown ?? string.Empty, pipeline);
    }
}
