using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternKnowledgePortal.Migrations
{
    /// <inheritdoc />
    public partial class InitialSupabaseMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "intern_knowledge_portal");

            migrationBuilder.CreateTable(
                name: "Categories",
                schema: "intern_knowledge_portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                schema: "intern_knowledge_portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "intern_knowledge_portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Alias = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Articles",
                schema: "intern_knowledge_portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Articles_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Documents",
                schema: "intern_knowledge_portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FileSizeBytes = table.Column<int>(type: "integer", nullable: false),
                    FileData = table.Column<byte[]>(type: "bytea", nullable: false),
                    UploadDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UploaderId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Documents_Users_UploaderId",
                        column: x => x.UploaderId,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArticlesCategoriesRelation",
                schema: "intern_knowledge_portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdArticle = table.Column<Guid>(type: "uuid", nullable: false),
                    IdCategory = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticlesCategoriesRelation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticlesCategoriesRelation_Articles_IdArticle",
                        column: x => x.IdArticle,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArticlesCategoriesRelation_Categories_IdCategory",
                        column: x => x.IdCategory,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArticlesTagsRelation",
                schema: "intern_knowledge_portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdArticle = table.Column<Guid>(type: "uuid", nullable: false),
                    IdTag = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticlesTagsRelation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticlesTagsRelation_Articles_IdArticle",
                        column: x => x.IdArticle,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArticlesTagsRelation_Tags_IdTag",
                        column: x => x.IdTag,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsersArticlesRelation",
                schema: "intern_knowledge_portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdUser = table.Column<Guid>(type: "uuid", nullable: false),
                    IdArticle = table.Column<Guid>(type: "uuid", nullable: false),
                    IsFavorite = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersArticlesRelation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsersArticlesRelation_Articles_IdArticle",
                        column: x => x.IdArticle,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UsersArticlesRelation_Users_IdUser",
                        column: x => x.IdUser,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DocumentsCategoriesRelation",
                schema: "intern_knowledge_portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdDocument = table.Column<Guid>(type: "uuid", nullable: false),
                    IdCategory = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentsCategoriesRelation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentsCategoriesRelation_Categories_IdCategory",
                        column: x => x.IdCategory,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DocumentsCategoriesRelation_Documents_IdDocument",
                        column: x => x.IdDocument,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DocumentsTagsRelation",
                schema: "intern_knowledge_portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdDocument = table.Column<Guid>(type: "uuid", nullable: false),
                    IdTag = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentsTagsRelation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentsTagsRelation_Documents_IdDocument",
                        column: x => x.IdDocument,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DocumentsTagsRelation_Tags_IdTag",
                        column: x => x.IdTag,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsersDocumentsRelation",
                schema: "intern_knowledge_portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdUser = table.Column<Guid>(type: "uuid", nullable: false),
                    IdDocument = table.Column<Guid>(type: "uuid", nullable: false),
                    IsFavorite = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersDocumentsRelation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsersDocumentsRelation_Documents_IdDocument",
                        column: x => x.IdDocument,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Documents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UsersDocumentsRelation_Users_IdUser",
                        column: x => x.IdUser,
                        principalSchema: "intern_knowledge_portal",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_AuthorId",
                schema: "intern_knowledge_portal",
                table: "Articles",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Articles_Title",
                schema: "intern_knowledge_portal",
                table: "Articles",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ArticlesCategoriesRelation_IdArticle",
                schema: "intern_knowledge_portal",
                table: "ArticlesCategoriesRelation",
                column: "IdArticle");

            migrationBuilder.CreateIndex(
                name: "IX_ArticlesCategoriesRelation_IdCategory",
                schema: "intern_knowledge_portal",
                table: "ArticlesCategoriesRelation",
                column: "IdCategory");

            migrationBuilder.CreateIndex(
                name: "IX_ArticlesTagsRelation_IdArticle",
                schema: "intern_knowledge_portal",
                table: "ArticlesTagsRelation",
                column: "IdArticle");

            migrationBuilder.CreateIndex(
                name: "IX_ArticlesTagsRelation_IdTag",
                schema: "intern_knowledge_portal",
                table: "ArticlesTagsRelation",
                column: "IdTag");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                schema: "intern_knowledge_portal",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Documents_Title",
                schema: "intern_knowledge_portal",
                table: "Documents",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Documents_UploaderId",
                schema: "intern_knowledge_portal",
                table: "Documents",
                column: "UploaderId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentsCategoriesRelation_IdCategory",
                schema: "intern_knowledge_portal",
                table: "DocumentsCategoriesRelation",
                column: "IdCategory");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentsCategoriesRelation_IdDocument",
                schema: "intern_knowledge_portal",
                table: "DocumentsCategoriesRelation",
                column: "IdDocument");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentsTagsRelation_IdDocument",
                schema: "intern_knowledge_portal",
                table: "DocumentsTagsRelation",
                column: "IdDocument");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentsTagsRelation_IdTag",
                schema: "intern_knowledge_portal",
                table: "DocumentsTagsRelation",
                column: "IdTag");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_Name",
                schema: "intern_knowledge_portal",
                table: "Tags",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Alias",
                schema: "intern_knowledge_portal",
                table: "Users",
                column: "Alias",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                schema: "intern_knowledge_portal",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_PasswordHash",
                schema: "intern_knowledge_portal",
                table: "Users",
                column: "PasswordHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsersArticlesRelation_IdArticle",
                schema: "intern_knowledge_portal",
                table: "UsersArticlesRelation",
                column: "IdArticle");

            migrationBuilder.CreateIndex(
                name: "IX_UsersArticlesRelation_IdUser",
                schema: "intern_knowledge_portal",
                table: "UsersArticlesRelation",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_UsersDocumentsRelation_IdDocument",
                schema: "intern_knowledge_portal",
                table: "UsersDocumentsRelation",
                column: "IdDocument");

            migrationBuilder.CreateIndex(
                name: "IX_UsersDocumentsRelation_IdUser",
                schema: "intern_knowledge_portal",
                table: "UsersDocumentsRelation",
                column: "IdUser");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArticlesCategoriesRelation",
                schema: "intern_knowledge_portal");

            migrationBuilder.DropTable(
                name: "ArticlesTagsRelation",
                schema: "intern_knowledge_portal");

            migrationBuilder.DropTable(
                name: "DocumentsCategoriesRelation",
                schema: "intern_knowledge_portal");

            migrationBuilder.DropTable(
                name: "DocumentsTagsRelation",
                schema: "intern_knowledge_portal");

            migrationBuilder.DropTable(
                name: "UsersArticlesRelation",
                schema: "intern_knowledge_portal");

            migrationBuilder.DropTable(
                name: "UsersDocumentsRelation",
                schema: "intern_knowledge_portal");

            migrationBuilder.DropTable(
                name: "Categories",
                schema: "intern_knowledge_portal");

            migrationBuilder.DropTable(
                name: "Tags",
                schema: "intern_knowledge_portal");

            migrationBuilder.DropTable(
                name: "Articles",
                schema: "intern_knowledge_portal");

            migrationBuilder.DropTable(
                name: "Documents",
                schema: "intern_knowledge_portal");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "intern_knowledge_portal");
        }
    }
}
