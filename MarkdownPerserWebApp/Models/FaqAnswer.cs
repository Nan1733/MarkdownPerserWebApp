using System.ComponentModel.DataAnnotations;

namespace MarkdownPerserWebApp.Models {
    /// <summary>FAQ回答</summary>
    public class FaqAnswer {
        public int Id { get; set; }

        [Required(ErrorMessage = "回答内容は必須です。")]
        [Display(Name = "回答内容 (Markdown)")]
        public string ContentMarkdown { get; set; } = string.Empty;

        /// <summary>ベストアンサーフラグ</summary>
        public bool IsBestAnswer { get; set; }

        /// <summary>対象の質問ID</summary>
        public int QuestionId { get; set; }

        /// <summary>回答者ID</summary>
        public string AuthorId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public FaqQuestion Question { get; set; } = null!;
        public ApplicationUser Author { get; set; } = null!;
    }
}
