using Markdig;

namespace MarkdownPerserWebApp.Services {
    /// <summary>Markdown→HTML変換サービス</summary>
    public interface IMarkdownService {
        string ToHtml(string markdown);
    }

    public class MarkdownService : IMarkdownService {
        private readonly MarkdownPipeline _pipeline;

        public MarkdownService() {
            _pipeline = new MarkdownPipelineBuilder()
                .UseAdvancedExtensions()  // テーブル、タスクリスト、絵文字等を有効化
                .Build();
        }

        public string ToHtml(string markdown) {
            if (string.IsNullOrWhiteSpace(markdown))
                return string.Empty;
            return Markdown.ToHtml(markdown, _pipeline);
        }
    }
}
