using System.ComponentModel.DataAnnotations;

namespace MarkdownPerserWebApp.Models {
    /// <summary>タグ</summary>
    public class Tag {
        public int Id { get; set; }

        [Required(ErrorMessage = "タグ名は必須です。")]
        [MaxLength(50)]
        [Display(Name = "タグ名")]
        public string Name { get; set; } = string.Empty;

        // Navigation (many-to-many)
        public ICollection<FaqQuestion> Questions { get; set; } = new List<FaqQuestion>();
    }
}
