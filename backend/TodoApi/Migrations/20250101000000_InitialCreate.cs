using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using TodoApi.Data;

#nullable disable

namespace TodoApi.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(AppDbContext))]
    [Migration("20250101000000_InitialCreate")]
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "todos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsDone = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_todos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_todos_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "Id", "CreatedAt", "DisplayName", "Email", "PasswordHash" },
                columnTypes: new[] { "uuid", "timestamp with time zone", "character varying(100)", "character varying(256)", "text" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2025, 1, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Demo User", "demo@example.com", "$2b$11$PAduYLXi0cP/fUOKVXnRyOCdi4m.14Pc/hcEQv//SlfV64YlHWd7e" });

            migrationBuilder.InsertData(
                table: "todos",
                columns: new[] { "Id", "CreatedAt", "IsDone", "Title", "UserId" },
                columnTypes: new[] { "uuid", "timestamp with time zone", "boolean", "character varying(200)", "uuid" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000001"), new DateTime(2025, 1, 1, 9, 1, 0, 0, DateTimeKind.Utc), false, "Tick this task to mark it as done", new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000002"), new DateTime(2025, 1, 1, 9, 2, 0, 0, DateTimeKind.Utc), false, "Add a task of your own", new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000003"), new DateTime(2025, 1, 1, 9, 3, 0, 0, DateTimeKind.Utc), false, "Try the Pending and Done filters", new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000004"), new DateTime(2025, 1, 1, 9, 4, 0, 0, DateTimeKind.Utc), false, "Remove a task you no longer need", new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("aaaaaaaa-0000-0000-0000-000000000005"), new DateTime(2025, 1, 1, 9, 5, 0, 0, DateTimeKind.Utc), true, "Sign in to the app", new Guid("11111111-1111-1111-1111-111111111111") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_todos_UserId",
                table: "todos",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_users_Email",
                table: "users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "todos");
            migrationBuilder.DropTable(name: "users");
        }
    }
}
