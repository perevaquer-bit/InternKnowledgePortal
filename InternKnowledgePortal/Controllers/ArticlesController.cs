using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Requests;
using Shared.DTOs.Responses;
using InternKnowledgePortal.Services;
using InternKnowledgePortal.Entities;

namespace InternKnowledgePortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ArticlesController : ControllerBase
    {
        private readonly Data.AppDbContext _db;

        public ArticlesController(Data.AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ArticleResponse>>> GetAll(
            [FromQuery] string? category = null,
            [FromQuery] string? tag = null,
            [FromQuery] bool showFavoritesOnly = false,
            [FromQuery] string? search = null)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? currentUserId = Guid.TryParse(userIdString, out var uid) ? uid : null;

            IQueryable<ArticleEntity> query = _db.Articles
                .Include(a => a.Author)
                .Include(a => a.ArticleCategories).ThenInclude(ac => ac.Category)
                .Include(a => a.ArticleTags).ThenInclude(at => at.Tag)
                .Include(a => a.UserArticles);

            // Filtering by Text search
            if (!string.IsNullOrWhiteSpace(search))
            {
                var cleanSearch = search.Trim().ToLower();
                query = query.Where(a => a.Title.ToLower().Contains(cleanSearch) || a.Content.ToLower().Contains(cleanSearch));
            }

            // Filtering by Category
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(a => a.ArticleCategories.Any(ac => ac.Category.Name.ToLower() == category.Trim().ToLower()));
            }

            // Filtering by Tag
            if (!string.IsNullOrWhiteSpace(tag))
            {
                query = query.Where(a => a.ArticleTags.Any(at => at.Tag.Name.ToLower() == tag.Trim().ToLower()));
            }

            // Filtering by Favorites (only if authenticated)
            if (showFavoritesOnly && currentUserId.HasValue)
            {
                query = query.Where(a => a.UserArticles.Any(ua => ua.IdUser == currentUserId.Value && ua.IsFavorite));
            }

            var articles = await query
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new ArticleResponse
                {
                    Id = a.Id,
                    Title = a.Title,
                    Content = a.Content,
                    CreatedAt = a.CreatedAt,
                    LastUpdated = a.LastUpdated,
                    AuthorAlias = a.Author.Alias,
                    AuthorId = a.AuthorId,
                    IsFavorite = currentUserId.HasValue && a.UserArticles.Any(ua => ua.IdUser == currentUserId.Value && ua.IsFavorite),
                    Categories = a.ArticleCategories.Select(ac => ac.Category.Name).ToList(),
                    Tags = a.ArticleTags.Select(at => at.Tag.Name).ToList()
                })
                .ToListAsync();

            return Ok(articles);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ArticleResponse>> GetById(Guid id)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? currentUserId = Guid.TryParse(userIdString, out var uid) ? uid : null;

            var article = await _db.Articles
                .Include(a => a.Author)
                .Include(a => a.ArticleCategories).ThenInclude(ac => ac.Category)
                .Include(a => a.ArticleTags).ThenInclude(at => at.Tag)
                .Include(a => a.UserArticles)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (article == null) return NotFound();

            return Ok(new ArticleResponse
            {
                Id = article.Id,
                Title = article.Title,
                Content = article.Content,
                CreatedAt = article.CreatedAt,
                LastUpdated = article.LastUpdated,
                AuthorAlias = article.Author.Alias,
                AuthorId = article.AuthorId,
                IsFavorite = currentUserId.HasValue && article.UserArticles.Any(ua => ua.IdUser == currentUserId.Value && ua.IsFavorite),
                Categories = article.ArticleCategories.Select(ac => ac.Category.Name).ToList(),
                Tags = article.ArticleTags.Select(at => at.Tag.Name).ToList()
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Contributor")]
        public async Task<ActionResult<ArticleResponse>> Create([FromBody] CreateArticleRequest request)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return Unauthorized();

            var article = new ArticleEntity
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Content = request.Content,
                CreatedAt = DateTime.UtcNow,
                LastUpdated = DateTime.UtcNow,
                AuthorId = userId,
                Author = user
            };

            _db.Articles.Add(article);

            // Handle Categories
            foreach (var catName in request.Categories)
            {
                var category = await _db.Categories.FirstOrDefaultAsync(c => c.Name.ToLower() == catName.Trim().ToLower());
                if (category == null)
                {
                    category = new CategoryEntity { Id = Guid.NewGuid(), Name = catName.Trim() };
                    _db.Categories.Add(category);
                }
                _db.ArticlesCategoriesRelations.Add(new ArticleCategoryEntity
                {
                    Id = Guid.NewGuid(),
                    Article = article,
                    Category = category
                });
            }

            // Handle Tags
            foreach (var tagName in request.Tags)
            {
                var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Name.ToLower() == tagName.Trim().ToLower());
                if (tag == null)
                {
                    tag = new TagEntity { Id = Guid.NewGuid(), Name = tagName.Trim() };
                    _db.Tags.Add(tag);
                }
                _db.ArticlesTagsRelations.Add(new ArticleTagEntity
                {
                    Id = Guid.NewGuid(),
                    Article = article,
                    Tag = tag
                });
            }

            await _db.SaveChangesAsync();

            return Ok(new ArticleResponse
            {
                Id = article.Id,
                Title = article.Title,
                Content = article.Content,
                CreatedAt = article.CreatedAt,
                LastUpdated = article.LastUpdated,
                AuthorAlias = user.Alias,
                AuthorId = userId,
                IsFavorite = false,
                Categories = request.Categories,
                Tags = request.Tags
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Contributor")]
        public async Task<ActionResult<ArticleResponse>> Update(Guid id, [FromBody] CreateArticleRequest request)
        {
            var article = await _db.Articles
                .Include(a => a.Author)
                .Include(a => a.ArticleCategories)
                .Include(a => a.ArticleTags)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (article == null) return NotFound();

            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (role != "Admin" && article.AuthorId != userId)
                return Forbid();

            article.Title = request.Title;
            article.Content = request.Content;
            article.LastUpdated = DateTime.UtcNow;

            // Clear and rewrite categories relations
            _db.ArticlesCategoriesRelations.RemoveRange(article.ArticleCategories);
            foreach (var catName in request.Categories)
            {
                var category = await _db.Categories.FirstOrDefaultAsync(c => c.Name.ToLower() == catName.Trim().ToLower());
                if (category == null)
                {
                    category = new CategoryEntity { Id = Guid.NewGuid(), Name = catName.Trim() };
                    _db.Categories.Add(category);
                }
                _db.ArticlesCategoriesRelations.Add(new ArticleCategoryEntity
                {
                    Id = Guid.NewGuid(),
                    Article = article,
                    Category = category
                });
            }

            // Clear and rewrite tags relations
            _db.ArticlesTagsRelations.RemoveRange(article.ArticleTags);
            foreach (var tagName in request.Tags)
            {
                var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Name.ToLower() == tagName.Trim().ToLower());
                if (tag == null)
                {
                    tag = new TagEntity { Id = Guid.NewGuid(), Name = tagName.Trim() };
                    _db.Tags.Add(tag);
                }
                _db.ArticlesTagsRelations.Add(new ArticleTagEntity
                {
                    Id = Guid.NewGuid(),
                    Article = article,
                    Tag = tag
                });
            }

            await _db.SaveChangesAsync();

            return Ok(new ArticleResponse
            {
                Id = article.Id,
                Title = article.Title,
                Content = article.Content,
                CreatedAt = article.CreatedAt,
                LastUpdated = article.LastUpdated,
                AuthorAlias = article.Author.Alias,
                AuthorId = article.AuthorId,
                IsFavorite = await _db.UsersArticlesRelations.AnyAsync(ua => ua.IdUser == userId && ua.IdArticle == id && ua.IsFavorite),
                Categories = request.Categories,
                Tags = request.Tags
            });
        }

        [HttpPost("{id}/favorite")]
        public async Task<IActionResult> ToggleFavorite(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            
            var articleExists = await _db.Articles.AnyAsync(a => a.Id == id);
            if (!articleExists) return NotFound(new { message = "Article not found." });

            var favoriteRelation = await _db.UsersArticlesRelations
                .FirstOrDefaultAsync(ua => ua.IdUser == userId && ua.IdArticle == id);

            bool isFavoriteNow;
            if (favoriteRelation == null)
            {
                favoriteRelation = new UserArticleEntity
                {
                    Id = Guid.NewGuid(),
                    IdUser = userId,
                    IdArticle = id,
                    IsFavorite = true
                };
                _db.UsersArticlesRelations.Add(favoriteRelation);
                isFavoriteNow = true;
            }
            else
            {
                favoriteRelation.IsFavorite = !favoriteRelation.IsFavorite;
                isFavoriteNow = favoriteRelation.IsFavorite;
            }

            await _db.SaveChangesAsync();
            return Ok(new { isFavorite = isFavoriteNow });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var article = await _db.Articles.FindAsync(id);
            if (article == null) return NotFound();

            _db.Articles.Remove(article);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
