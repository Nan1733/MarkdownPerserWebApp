using System.ComponentModel.DataAnnotations;

namespace MarkdownPerserWebApp.Models {
    /// <summary>FAQカテゴリ</summary>
    public class Category {
        public int Id { get; set; }

        [Required(ErrorMessage = "カテゴリ名は必須です。")]
        [MaxLength(100)]
        [Display(Name = "カテゴリ名")]
        public string Name { get; set; } = string.Empty;

        // Navigation
        public ICollection<FaqQuestion> Questions { get; set; } = new List<FaqQuestion>();
    }
}
