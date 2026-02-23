using Microsoft.AspNetCore.Identity;

namespace MarkdownPerserWebApp.Models {
    /// <summary>
    /// アプリケーション固有のユーザー情報を拡張する Identity ユーザー
    /// </summary>
    public class ApplicationUser : IdentityUser {
        /// <summary>表示名</summary>
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>登録日時</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
