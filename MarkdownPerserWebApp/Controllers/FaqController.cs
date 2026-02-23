using MarkdownPerserWebApp.Data;
using MarkdownPerserWebApp.Models;
using MarkdownPerserWebApp.Models.ViewModels;
using MarkdownPerserWebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MarkdownPerserWebApp.Controllers {
    public class FaqController : Controller {
        private readonly ApplicationDbContext _db;
        private readonly IFaqSearchService _searchService;
        private readonly IMarkdownService _markdownService;
        private readonly UserManager<ApplicationUser> _userManager;

        public FaqController(
            ApplicationDbContext db,
            IFaqSearchService searchService,
            IMarkdownService markdownService,
            UserManager<ApplicationUser> userManager) {
            _db = db;
            _searchService = searchService;
            _markdownService = markdownService;
            _userManager = userManager;
        }

        // GET: /Faq
        public async Task<IActionResult> Index(string? keyword, int? categoryId, string? tagName, int page = 1) {
            var pageSize = 10;
            var (results, totalCount) = await _searchService.SearchAsync(keyword, categoryId, tagName, page, pageSize);

            var vm = new FaqSearchViewModel {
                Keyword = keyword,
                CategoryId = categoryId,
                TagName = tagName,
                Results = results,
                Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync(),
                Tags = await _db.Tags.OrderBy(t => t.Name).ToListAsync(),
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                PageSize = pageSize
            };

            return View(vm);
        }

        // GET: /Faq/Details/5
        public async Task<IActionResult> Details(int id) {
            var question = await _db.FaqQuestions
                .Include(q => q.Category)
                .Include(q => q.Author)
                .Include(q => q.Tags)
                .Include(q => q.Answers)
                    .ThenInclude(a => a.Author)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null) return NotFound();

            var vm = new FaqQuestionDetailViewModel {
                Question = question,
                ContentHtml = _markdownService.ToHtml(question.ContentMarkdown),
                Answers = question.Answers
                    .OrderByDescending(a => a.IsBestAnswer)
                    .ThenByDescending(a => a.CreatedAt)
                    .Select(a => new FaqAnswerDisplayViewModel {
                        Answer = a,
                        ContentHtml = _markdownService.ToHtml(a.ContentMarkdown)
                    }).ToList(),
                NewAnswer = new FaqAnswerCreateViewModel { QuestionId = id }
            };

            return View(vm);
        }

        // GET: /Faq/Create
        [Authorize]
        public async Task<IActionResult> Create() {
            await PopulateCategoriesAsync();
            return View(new FaqQuestionCreateViewModel());
        }

        // POST: /Faq/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(FaqQuestionCreateViewModel model) {
            if (!ModelState.IsValid) {
                await PopulateCategoriesAsync();
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var question = new FaqQuestion {
                Title = model.Title,
                ContentMarkdown = model.ContentMarkdown,
                CategoryId = model.CategoryId,
                AuthorId = user.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // タグ処理
            if (!string.IsNullOrWhiteSpace(model.TagsInput)) {
                var tagNames = model.TagsInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (var tagName in tagNames) {
                    var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Name == tagName)
                        ?? new Tag { Name = tagName };
                    question.Tags.Add(tag);
                }
            }

            _db.FaqQuestions.Add(question);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = question.Id });
        }

        // GET: /Faq/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int id) {
            var question = await _db.FaqQuestions
                .Include(q => q.Tags)
                .FirstOrDefaultAsync(q => q.Id == id);
            if (question == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            // 投稿者本人か管理者のみ編集可
            if (question.AuthorId != user.Id && !User.IsInRole("Admin"))
                return Forbid();

            await PopulateCategoriesAsync();
            var vm = new FaqQuestionCreateViewModel {
                Title = question.Title,
                ContentMarkdown = question.ContentMarkdown,
                CategoryId = question.CategoryId,
                TagsInput = string.Join(", ", question.Tags.Select(t => t.Name))
            };

            return View(vm);
        }

        // POST: /Faq/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, FaqQuestionCreateViewModel model) {
            if (!ModelState.IsValid) {
                await PopulateCategoriesAsync();
                return View(model);
            }

            var question = await _db.FaqQuestions
                .Include(q => q.Tags)
                .FirstOrDefaultAsync(q => q.Id == id);
            if (question == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();
            if (question.AuthorId != user.Id && !User.IsInRole("Admin"))
                return Forbid();

            question.Title = model.Title;
            question.ContentMarkdown = model.ContentMarkdown;
            question.CategoryId = model.CategoryId;
            question.UpdatedAt = DateTime.UtcNow;

            // タグ更新
            question.Tags.Clear();
            if (!string.IsNullOrWhiteSpace(model.TagsInput)) {
                var tagNames = model.TagsInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (var tagName in tagNames) {
                    var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Name == tagName)
                        ?? new Tag { Name = tagName };
                    question.Tags.Add(tag);
                }
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: /Faq/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id) {
            var question = await _db.FaqQuestions.FindAsync(id);
            if (question == null) return NotFound();

            _db.FaqQuestions.Remove(question);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ---- カテゴリ管理 (Admin) ----

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageCategories() {
            var categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
            return View(categories);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCategory(string name) {
            if (!string.IsNullOrWhiteSpace(name)) {
                _db.Categories.Add(new Category { Name = name.Trim() });
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageCategories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCategory(int id) {
            var category = await _db.Categories.FindAsync(id);
            if (category != null) {
                _db.Categories.Remove(category);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageCategories));
        }

        private async Task PopulateCategoriesAsync() {
            ViewBag.Categories = new SelectList(
                await _db.Categories.OrderBy(c => c.Name).ToListAsync(),
                "Id", "Name");
        }
    }
}
