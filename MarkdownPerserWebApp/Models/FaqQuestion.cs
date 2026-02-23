using System.ComponentModel.DataAnnotations;

namespace MarkdownPerserWebApp.Models {
    /// <summary>FAQ質問</summary>
    public class FaqQuestion {
        public int Id { get; set; }

        [Required(ErrorMessage = "タイトルは必須です。")]
        [MaxLength(200)]
        [Display(Name = "タイトル")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "質問内容は必須です。")]
        [Display(Name = "質問内容 (Markdown)")]
        public string ContentMarkdown { get; set; } = string.Empty;

        /// <summary>カテゴリID</summary>
        [Display(Name = "カテゴリ")]
        public int CategoryId { get; set; }

        /// <summary>投稿者ID</summary>
        public string AuthorId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Category Category { get; set; } = null!;
        public ApplicationUser Author { get; set; } = null!;
        public ICollection<FaqAnswer> Answers { get; set; } = new List<FaqAnswer>();
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    }
}
