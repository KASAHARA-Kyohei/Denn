using Denn.Models;
using Microsoft.EntityFrameworkCore;

namespace Denn.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<ArticleTag> ArticleTags => Set<ArticleTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Article>(entity =>
        {
            entity.Property(article => article.Title).HasMaxLength(200).IsRequired();
            entity.Property(article => article.Slug).HasMaxLength(250).IsRequired();
            entity.Property(article => article.Emoji).HasMaxLength(16).IsRequired();
            entity.Property(article => article.AuthorAccount).HasMaxLength(256);
            entity.Property(article => article.BodyMarkdown).IsRequired();
            entity.Property(article => article.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(article => article.Slug).IsUnique();
            entity.HasIndex(article => article.Status);
            entity.HasIndex(article => article.PublishedAt);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.Property(tag => tag.Name).HasMaxLength(50).IsRequired();
            entity.HasIndex(tag => tag.Name).IsUnique();
        });

        modelBuilder.Entity<ArticleTag>(entity =>
        {
            entity.HasKey(articleTag => new { articleTag.ArticleId, articleTag.TagId });
            entity.HasOne(articleTag => articleTag.Article)
                .WithMany(article => article.ArticleTags)
                .HasForeignKey(articleTag => articleTag.ArticleId);
            entity.HasOne(articleTag => articleTag.Tag)
                .WithMany(tag => tag.ArticleTags)
                .HasForeignKey(articleTag => articleTag.TagId);
        });
    }
}
