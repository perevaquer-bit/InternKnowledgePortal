using InternKnowledgePortal.Entities;
using Microsoft.EntityFrameworkCore;

namespace InternKnowledgePortal.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){ }

        // Registram ses taules principals
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<DocumentEntity> Documents { get; set; }
        public DbSet<ArticleEntity> Articles { get; set; }
        public DbSet<CategoryEntity> Categories { get; set; }
        public DbSet<TagEntity> Tags { get; set; }

        // Registram ses taules de relacio
        public DbSet<DocumentCategoryEntity> DocumentsCategoriesRelations { get; set; }
        public DbSet<DocumentTagEntity> DocumentsTagsRelations { get; set; }
        public DbSet<ArticleCategoryEntity> ArticlesCategoriesRelations { get; set; }
        public DbSet<ArticleTagEntity> ArticlesTagsRelations { get; set; }
        public DbSet<UserDocumentEntity> UsersDocumentsRelations { get; set; }
        public DbSet<UserArticleEntity> UsersArticlesRelations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("intern_knowledge_portal");

            // Feim un mappeig exacte a les taules de PostgreSQL
            modelBuilder.Entity<UserEntity>().ToTable("Users");
            modelBuilder.Entity<DocumentEntity>().ToTable("Documents");
            modelBuilder.Entity<ArticleEntity>().ToTable("Articles");
            modelBuilder.Entity<CategoryEntity>().ToTable("Categories");
            modelBuilder.Entity<TagEntity>().ToTable("Tags");

            modelBuilder.Entity<DocumentCategoryEntity>().ToTable("DocumentsCategoriesRelation");
            modelBuilder.Entity<DocumentTagEntity>().ToTable("DocumentsTagsRelation");
            modelBuilder.Entity<ArticleCategoryEntity>().ToTable("ArticlesCategoriesRelation");
            modelBuilder.Entity<ArticleTagEntity>().ToTable("ArticlesTagsRelation");
            modelBuilder.Entity<UserDocumentEntity>().ToTable("UsersDocumentsRelation");
            modelBuilder.Entity<UserArticleEntity>().ToTable("UsersArticlesRelation");

            // Configure Author relationship
            modelBuilder.Entity<ArticleEntity>()
                .HasOne(a => a.Author)
                .WithMany(u => u.CreatedArticles)
                .HasForeignKey(a => a.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Uploader relationship
            modelBuilder.Entity<DocumentEntity>()
                .HasOne(d => d.Uploader)
                .WithMany(u => u.UploadedDocuments)
                .HasForeignKey(d => d.UploaderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuracions de PostgreSQL

            // Convertim l'Enum de rol de cada usuari a texte 
            modelBuilder.Entity<UserEntity>()
                .Property(u => u.Role)
                .HasConversion<string>();

        }
    }
}
