using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EducationalInnovations.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FirstName = table.Column<string>(type: "text", nullable: false),
                    LastName = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    PasswordSalt = table.Column<string>(type: "text", nullable: false),
                    RefreshToken = table.Column<string>(type: "text", nullable: true),
                    TokenExpiryTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Role = table.Column<int>(type: "integer", nullable: false),
                    IsVerified = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Articles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Summary = table.Column<string>(type: "text", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    AuthorId = table.Column<int>(type: "integer", nullable: false),
                    Category = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ViewCount = table.Column<int>(type: "integer", nullable: false),
                    LikeCount = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Articles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Articles_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    OrganizerId = table.Column<int>(type: "integer", nullable: false),
                    IsOnline = table.Column<bool>(type: "boolean", nullable: false),
                    RegistrationLink = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Events_Users_OrganizerId",
                        column: x => x.OrganizerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArticleTags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ArticleId = table.Column<int>(type: "integer", nullable: false),
                    TagId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleTags", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArticleTags_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArticleTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Content = table.Column<string>(type: "text", nullable: false),
                    ArticleId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ParentCommentId = table.Column<int>(type: "integer", nullable: true),
                    IsApproved = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_Articles_ArticleId",
                        column: x => x.ArticleId,
                        principalTable: "Articles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_Comments_ParentCommentId",
                        column: x => x.ParentCommentId,
                        principalTable: "Comments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Comments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Innovatsiyalar haqida", "Innovation" },
                    { 2, "Texnologiyalar", "Technology" },
                    { 3, "Ta'lim mavzulari", "Education" },
                    { 4, "Sun'iy intellekt", "AI" },
                    { 5, "ML mavzulari", "Machine Learning" },
                    { 6, "Psixologiya", "Psychology" },
                    { 7, "Motivatsiya", "Motivation" },
                    { 8, "Tadqiqotlar", "Research" },
                    { 9, "Fan yangiliklari", "Science" },
                    { 10, "Turmush tarzi", "Lifestyle" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FirstName", "IsVerified", "LastName", "PasswordHash", "PasswordSalt", "PhoneNumber", "RefreshToken", "Role", "TokenExpiryTime" },
                values: new object[] { 1, "Admin@gmail.com", "Adminjon", false, "Adminov", "oLSi4ZP9LmBgKLgsZFlhzAaIiZNWx2+WDXnePVHdADk=", "9f7d6dc5-34b4-4b66-a65e-0dc2fc17c0db", "+999999999", null, 0, null });

            migrationBuilder.InsertData(
                table: "Articles",
                columns: new[] { "Id", "AuthorId", "Category", "Content", "CreatedAt", "ImageUrl", "LikeCount", "PublishedAt", "Status", "Summary", "Title", "UpdatedAt", "ViewCount" },
                values: new object[,]
                {
                    { 1, 1, 0, "To'liq kontent", new DateTime(2025, 11, 17, 7, 41, 58, 740, DateTimeKind.Utc).AddTicks(3368), null, 0, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "AI asosida ta'limdagi o'zgarishlar", "AI ta'lim sohasida yangiliklar", null, 0 },
                    { 2, 1, 2, "To'liq matn", new DateTime(2025, 11, 17, 7, 41, 58, 740, DateTimeKind.Utc).AddTicks(3376), null, 0, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Oddiy tushuntirish", "Machine Learning nima?", null, 0 },
                    { 3, 1, 3, "Matn", new DateTime(2025, 11, 17, 7, 41, 58, 740, DateTimeKind.Utc).AddTicks(3379), null, 0, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Motivatsiya qanday ishlaydi", "Motivatsiya psixologiyasi", null, 0 },
                    { 4, 1, 1, "Matn", new DateTime(2025, 11, 17, 7, 41, 58, 740, DateTimeKind.Utc).AddTicks(3380), null, 0, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Ta'limdagi zamonaviy usullar", "Innovatsion ta'lim yondashuvlari", null, 0 },
                    { 5, 1, 4, "Matn", new DateTime(2025, 11, 17, 7, 41, 58, 740, DateTimeKind.Utc).AddTicks(3382), null, 0, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "O'qish va hayot balansi", "Lifestyle va samarali o'qish", null, 0 },
                    { 6, 1, 2, "Matn", new DateTime(2025, 11, 17, 7, 41, 58, 740, DateTimeKind.Utc).AddTicks(3383), null, 0, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "2025 ilmiy yangiliklari", "Fan olamidagi yangiliklar", null, 0 },
                    { 7, 1, 3, "Matn", new DateTime(2025, 11, 17, 7, 41, 58, 740, DateTimeKind.Utc).AddTicks(3385), null, 0, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Qisqa tushuncha", "AI va Machine Learning farqi", null, 0 },
                    { 8, 1, 2, "Matn", new DateTime(2025, 11, 17, 7, 41, 58, 740, DateTimeKind.Utc).AddTicks(3387), null, 0, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Ta'lim va texnologiya", "Texnologiyaning ta'limga ta'siri", null, 0 },
                    { 9, 1, 4, "Matn", new DateTime(2025, 11, 17, 7, 41, 58, 740, DateTimeKind.Utc).AddTicks(3388), null, 0, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "AI yordamida dars berish", "O'qituvchilar uchun AI qo'llanmalar", null, 0 },
                    { 10, 1, 3, "Matn", new DateTime(2025, 11, 17, 7, 41, 58, 740, DateTimeKind.Utc).AddTicks(3390), null, 0, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "2025 yil uchun topilmalar", "Yangi ilmiy tadqiqotlar", null, 0 }
                });

            migrationBuilder.InsertData(
                table: "ArticleTags",
                columns: new[] { "Id", "ArticleId", "TagId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 4 },
                    { 3, 1, 3 },
                    { 4, 2, 5 },
                    { 5, 2, 9 },
                    { 6, 3, 6 },
                    { 7, 3, 7 },
                    { 8, 4, 1 },
                    { 9, 4, 3 },
                    { 10, 5, 10 },
                    { 11, 5, 7 },
                    { 12, 6, 9 },
                    { 13, 6, 8 },
                    { 14, 7, 4 },
                    { 15, 7, 5 },
                    { 16, 8, 2 },
                    { 17, 8, 3 },
                    { 18, 9, 4 },
                    { 19, 9, 1 },
                    { 20, 10, 8 },
                    { 21, 10, 9 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articles_AuthorId",
                table: "Articles",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleTags_ArticleId",
                table: "ArticleTags",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleTags_TagId",
                table: "ArticleTags",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ArticleId",
                table: "Comments",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ParentCommentId",
                table: "Comments",
                column: "ParentCommentId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId",
                table: "Comments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_OrganizerId",
                table: "Events",
                column: "OrganizerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArticleTags");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "Articles");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
