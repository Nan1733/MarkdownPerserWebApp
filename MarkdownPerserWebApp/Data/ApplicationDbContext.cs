using MarkdownPerserWebApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MarkdownPerserWebApp.Data {
    /// <summary>
    /// アプリケーションのデータベースコンテキスト
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser> {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<FaqQuestion> FaqQuestions => Set<FaqQuestion>();
        public DbSet<FaqAnswer> FaqAnswers => Set<FaqAnswer>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Tag> Tags => Set<Tag>();

        protected override void OnModelCreating(ModelBuilder builder) {
            base.OnModelCreating(builder);

            // FaqQuestion
            builder.Entity<FaqQuestion>(e => {
                e.HasIndex(q => q.Title);
                e.HasIndex(q => q.CreatedAt);

                e.HasOne(q => q.Category)
                    .WithMany(c => c.Questions)
                    .HasForeignKey(q => q.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(q => q.Author)
                    .WithMany()
                    .HasForeignKey(q => q.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Many-to-many with Tag (EF Core auto join table)
                e.HasMany(q => q.Tags)
                    .WithMany(t => t.Questions)
                    .UsingEntity(j => j.ToTable("FaqQuestionTag"));
            });

            // FaqAnswer
            builder.Entity<FaqAnswer>(e => {
                e.HasOne(a => a.Question)
                    .WithMany(q => q.Answers)
                    .HasForeignKey(a => a.QuestionId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(a => a.Author)
                    .WithMany()
                    .HasForeignKey(a => a.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Category: seed data
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "一般" },
                new Category { Id = 2, Name = "技術" },
                new Category { Id = 3, Name = "運用" }
            );
        }
    }
}
