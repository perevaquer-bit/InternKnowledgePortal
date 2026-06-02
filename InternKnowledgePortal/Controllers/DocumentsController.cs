using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Responses;
using InternKnowledgePortal.Services;
using InternKnowledgePortal.Entities;

namespace InternKnowledgePortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DocumentsController : ControllerBase
    {
        private readonly Data.AppDbContext _db;

        public DocumentsController(Data.AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<DocumentResponse>>> GetAll(
            [FromQuery] string? category = null,
            [FromQuery] string? tag = null,
            [FromQuery] bool showFavoritesOnly = false,
            [FromQuery] string? search = null)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? currentUserId = Guid.TryParse(userIdString, out var uid) ? uid : null;

            IQueryable<DocumentEntity> query = _db.Documents
                .Include(d => d.Uploader)
                .Include(d => d.DocumentCategories).ThenInclude(dc => dc.Category)
                .Include(d => d.DocumentTags).ThenInclude(dt => dt.Tag)
                .Include(d => d.UserDocuments);

            // Filtering by Search Text (title)
            if (!string.IsNullOrWhiteSpace(search))
            {
                var cleanSearch = search.Trim().ToLower();
                query = query.Where(d => d.Title.ToLower().Contains(cleanSearch));
            }

            // Filtering by Category
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(d => d.DocumentCategories.Any(dc => dc.Category.Name.ToLower() == category.Trim().ToLower()));
            }

            // Filtering by Tag
            if (!string.IsNullOrWhiteSpace(tag))
            {
                query = query.Where(d => d.DocumentTags.Any(dt => dt.Tag.Name.ToLower() == tag.Trim().ToLower()));
            }

            // Filtering by Favorites
            if (showFavoritesOnly && currentUserId.HasValue)
            {
                query = query.Where(d => d.UserDocuments.Any(ud => ud.IdUser == currentUserId.Value && ud.IsFavorite));
            }

            var docs = await query
                .OrderByDescending(d => d.UploadDate)
                .Select(d => new DocumentResponse
                {
                    Id = d.Id,
                    Title = d.Title,
                    ContentType = d.ContentType,
                    FileSizeBytes = d.FileSizeBytes,
                    UploadDate = d.UploadDate,
                    UploaderAlias = d.Uploader.Alias,
                    IsFavorite = currentUserId.HasValue && d.UserDocuments.Any(ud => ud.IdUser == currentUserId.Value && ud.IsFavorite),
                    Categories = d.DocumentCategories.Select(dc => dc.Category.Name).ToList(),
                    Tags = d.DocumentTags.Select(dt => dt.Tag.Name).ToList()
                })
                .ToListAsync();

            return Ok(docs);
        }

        /// <summary>
        /// Serves the PDF binary — used as iframe src.
        /// </summary>
        [HttpGet("{id}/file")]
        [AllowAnonymous]
        public async Task<IActionResult> GetFile(Guid id)
        {
            var doc = await _db.Documents.FindAsync(id);
            if (doc == null) return NotFound();

            Response.Headers.Append("Content-Disposition", "inline");
            return File(doc.FileData, doc.ContentType);
        }

        /// <summary>
        /// Downloads the PDF binary — sets attachment Content-Disposition.
        /// </summary>
        [HttpGet("{id}/download")]
        [AllowAnonymous]
        public async Task<IActionResult> DownloadFile(Guid id)
        {
            var doc = await _db.Documents.FindAsync(id);
            if (doc == null) return NotFound();

            var filename = doc.Title;
            if (!filename.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                filename += ".pdf";
            }

            return File(doc.FileData, doc.ContentType, filename);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Contributor")]
        [RequestSizeLimit(20 * 1024 * 1024)] // 20 MB
        public async Task<ActionResult<DocumentResponse>> Upload(
            IFormFile file,
            [FromForm] string title,
            [FromForm] string? categories = null,
            [FromForm] string? tags = null)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No file provided." });

            if (file.Length > 20 * 1024 * 1024)
                return BadRequest(new { message = "File exceeds 20 MB limit." });

            if (file.ContentType != "application/pdf")
                return BadRequest(new { message = "Only PDF files are allowed." });

            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return Unauthorized();

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            var doc = new DocumentEntity
            {
                Id = Guid.NewGuid(),
                Title = string.IsNullOrWhiteSpace(title) ? file.FileName : title,
                ContentType = file.ContentType,
                FileSizeBytes = (int)file.Length,
                FileData = ms.ToArray(),
                UploadDate = DateTime.UtcNow,
                UploaderId = userId,
                Uploader = user
            };

            _db.Documents.Add(doc);

            // Handle Categories
            var categoryList = string.IsNullOrWhiteSpace(categories) 
                ? new List<string>() 
                : categories.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(c => c.Trim()).ToList();

            foreach (var catName in categoryList)
            {
                var category = await _db.Categories.FirstOrDefaultAsync(c => c.Name.ToLower() == catName.ToLower());
                if (category == null)
                {
                    category = new CategoryEntity { Id = Guid.NewGuid(), Name = catName };
                    _db.Categories.Add(category);
                }
                _db.DocumentsCategoriesRelations.Add(new DocumentCategoryEntity
                {
                    Id = Guid.NewGuid(),
                    Document = doc,
                    Category = category
                });
            }

            // Handle Tags
            var tagList = string.IsNullOrWhiteSpace(tags) 
                ? new List<string>() 
                : tags.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList();

            foreach (var tagName in tagList)
            {
                var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Name.ToLower() == tagName.ToLower());
                if (tag == null)
                {
                    tag = new TagEntity { Id = Guid.NewGuid(), Name = tagName };
                    _db.Tags.Add(tag);
                }
                _db.DocumentsTagsRelations.Add(new DocumentTagEntity
                {
                    Id = Guid.NewGuid(),
                    Document = doc,
                    Tag = tag
                });
            }

            await _db.SaveChangesAsync();

            return Ok(new DocumentResponse
            {
                Id = doc.Id,
                Title = doc.Title,
                ContentType = doc.ContentType,
                FileSizeBytes = doc.FileSizeBytes,
                UploadDate = doc.UploadDate,
                UploaderAlias = user.Alias,
                IsFavorite = false,
                Categories = categoryList,
                Tags = tagList
            });
        }

        [HttpPost("{id}/favorite")]
        public async Task<IActionResult> ToggleFavorite(Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            
            var docExists = await _db.Documents.AnyAsync(d => d.Id == id);
            if (!docExists) return NotFound(new { message = "Document not found." });

            var favoriteRelation = await _db.UsersDocumentsRelations
                .FirstOrDefaultAsync(ud => ud.IdUser == userId && ud.IdDocument == id);

            bool isFavoriteNow;
            if (favoriteRelation == null)
            {
                favoriteRelation = new UserDocumentEntity
                {
                    Id = Guid.NewGuid(),
                    IdUser = userId,
                    IdDocument = id,
                    IsFavorite = true
                };
                _db.UsersDocumentsRelations.Add(favoriteRelation);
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
            var doc = await _db.Documents.FindAsync(id);
            if (doc == null) return NotFound();

            _db.Documents.Remove(doc);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
