using MarkdownPerserWebApp.Data;
using MarkdownPerserWebApp.Models;
using MarkdownPerserWebApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MarkdownPerserWebApp.Controllers {
    public class AnswerController : Controller {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public AnswerController(ApplicationDbContext db, UserManager<ApplicationUser> userManager) {
            _db = db;
            _userManager = userManager;
        }

        // POST: /Answer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(FaqAnswerCreateViewModel model) {
            if (!ModelState.IsValid) {
                return RedirectToAction("Details", "Faq", new { id = model.QuestionId });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var question = await _db.FaqQuestions.FindAsync(model.QuestionId);
            if (question == null) return NotFound();

            var answer = new FaqAnswer {
                ContentMarkdown = model.ContentMarkdown,
                QuestionId = model.QuestionId,
                AuthorId = user.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.FaqAnswers.Add(answer);
            await _db.SaveChangesAsync();

            return RedirectToAction("Details", "Faq", new { id = model.QuestionId });
        }

        // POST: /Answer/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id) {
            var answer = await _db.FaqAnswers.FindAsync(id);
            if (answer == null) return NotFound();

            var questionId = answer.QuestionId;
            _db.FaqAnswers.Remove(answer);
            await _db.SaveChangesAsync();

            return RedirectToAction("Details", "Faq", new { id = questionId });
        }

        // POST: /Answer/SetBestAnswer/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetBestAnswer(int id) {
            var answer = await _db.FaqAnswers.FindAsync(id);
            if (answer == null) return NotFound();

            // 同じ質問の他の回答のベストアンサーフラグをリセット
            var otherAnswers = await _db.FaqAnswers
                .Where(a => a.QuestionId == answer.QuestionId && a.Id != id)
                .ToListAsync();

            foreach (var other in otherAnswers) {
                other.IsBestAnswer = false;
            }

            answer.IsBestAnswer = !answer.IsBestAnswer; // トグル
            await _db.SaveChangesAsync();

            return RedirectToAction("Details", "Faq", new { id = answer.QuestionId });
        }

        // GET: /Answer/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int id) {
            var answer = await _db.FaqAnswers.FindAsync(id);
            if (answer == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();
            if (answer.AuthorId != user.Id && !User.IsInRole("Admin"))
                return Forbid();

            var vm = new FaqAnswerCreateViewModel {
                ContentMarkdown = answer.ContentMarkdown,
                QuestionId = answer.QuestionId
            };

            return View(vm);
        }

        // POST: /Answer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, FaqAnswerCreateViewModel model) {
            if (!ModelState.IsValid) return View(model);

            var answer = await _db.FaqAnswers.FindAsync(id);
            if (answer == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();
            if (answer.AuthorId != user.Id && !User.IsInRole("Admin"))
                return Forbid();

            answer.ContentMarkdown = model.ContentMarkdown;
            answer.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return RedirectToAction("Details", "Faq", new { id = answer.QuestionId });
        }
    }
}
