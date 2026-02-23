using System.ComponentModel.DataAnnotations;

namespace MarkdownPerserWebApp.Models.ViewModels {
    /// <summary>FAQ質問の作成・編集用ViewModel</summary>
    public class FaqQuestionCreateViewModel {
        [Required(ErrorMessage = "タイトルは必須です。")]
        [MaxLength(200)]
        [Display(Name = "タイトル")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "質問内容は必須です。")]
        [Display(Name = "質問内容 (Markdown)")]
        public string ContentMarkdown { get; set; } = string.Empty;

        [Required(ErrorMessage = "カテゴリを選択してください。")]
        [Display(Name = "カテゴリ")]
        public int CategoryId { get; set; }

        [Display(Name = "タグ (カンマ区切り)")]
        public string TagsInput { get; set; } = string.Empty;
    }

    /// <summary>FAQ質問の詳細表示用ViewModel</summary>
    public class FaqQuestionDetailViewModel {
        public FaqQuestion Question { get; set; } = null!;
        public string ContentHtml { get; set; } = string.Empty;
        public List<FaqAnswerDisplayViewModel> Answers { get; set; } = new();
        public FaqAnswerCreateViewModel NewAnswer { get; set; } = new();
    }

    /// <summary>FAQ回答の表示用ViewModel</summary>
    public class FaqAnswerDisplayViewModel {
        public FaqAnswer Answer { get; set; } = null!;
        public string ContentHtml { get; set; } = string.Empty;
    }

    /// <summary>FAQ回答の作成用ViewModel</summary>
    public class FaqAnswerCreateViewModel {
        [Required(ErrorMessage = "回答内容は必須です。")]
        [Display(Name = "回答内容 (Markdown)")]
        public string ContentMarkdown { get; set; } = string.Empty;

        public int QuestionId { get; set; }
    }

    /// <summary>FAQ一覧・検索用ViewModel</summary>
    public class FaqSearchViewModel {
        [Display(Name = "キーワード")]
        public string? Keyword { get; set; }

        [Display(Name = "カテゴリ")]
        public int? CategoryId { get; set; }

        [Display(Name = "タグ")]
        public string? TagName { get; set; }

        public List<FaqQuestion> Results { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();

        // ページング
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 10;
    }

    /// <summary>ログインViewModel</summary>
    public class LoginViewModel {
        [Required(ErrorMessage = "メールアドレスは必須です。")]
        [EmailAddress(ErrorMessage = "有効なメールアドレスを入力してください。")]
        [Display(Name = "メールアドレス")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "パスワードは必須です。")]
        [DataType(DataType.Password)]
        [Display(Name = "パスワード")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "ログイン状態を保持")]
        public bool RememberMe { get; set; }
    }

    /// <summary>ユーザー登録ViewModel</summary>
    public class RegisterViewModel {
        [Required(ErrorMessage = "表示名は必須です。")]
        [MaxLength(50)]
        [Display(Name = "表示名")]
        public string DisplayName { get; set; } = string.Empty;

        [Required(ErrorMessage = "メールアドレスは必須です。")]
        [EmailAddress(ErrorMessage = "有効なメールアドレスを入力してください。")]
        [Display(Name = "メールアドレス")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "パスワードは必須です。")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "パスワードは6文字以上必要です。")]
        [Display(Name = "パスワード")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "確認パスワードは必須です。")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "パスワードが一致しません。")]
        [Display(Name = "パスワード (確認)")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
