using MarkdownPerserWebApp.Data;
using MarkdownPerserWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace MarkdownPerserWebApp.Services {
    /// <summary>FAQ検索サービス (LIKE検索、将来FTSに切替可能)</summary>
    public interface IFaqSearchService {
        Task<(List<FaqQuestion> Results, int TotalCount)> SearchAsync(
            string? keyword, int? categoryId, string? tagName,
            int page = 1, int pageSize = 10);
    }

    public class FaqSearchService : IFaqSearchService {
        private readonly ApplicationDbContext _db;

        public FaqSearchService(ApplicationDbContext db) {
            _db = db;
        }

        public async Task<(List<FaqQuestion> Results, int TotalCount)> SearchAsync(
            string? keyword, int? categoryId, string? tagName,
            int page = 1, int pageSize = 10) {

            var query = _db.FaqQuestions
                .Include(q => q.Category)
                .Include(q => q.Author)
                .Include(q => q.Tags)
                .Include(q => q.Answers)
                .AsQueryable();

            // キーワード検索 (LIKE)
            if (!string.IsNullOrWhiteSpace(keyword)) {
                var kw = keyword.Trim();
                query = query.Where(q =>
                    q.Title.Contains(kw) ||
                    q.ContentMarkdown.Contains(kw) ||
                    q.Answers.Any(a => a.ContentMarkdown.Contains(kw)));
            }

            // カテゴリフィルタ
            if (categoryId.HasValue && categoryId > 0) {
                query = query.Where(q => q.CategoryId == categoryId.Value);
            }

            // タグフィルタ
            if (!string.IsNullOrWhiteSpace(tagName)) {
                query = query.Where(q => q.Tags.Any(t => t.Name == tagName));
            }

            var totalCount = await query.CountAsync();

            var results = await query
                .OrderByDescending(q => q.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (results, totalCount);
        }
    }
}
