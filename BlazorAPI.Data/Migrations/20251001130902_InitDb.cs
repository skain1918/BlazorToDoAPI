using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Missions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(140)", maxLength: 140, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Deadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Missions", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Missions",
                columns: new[] { "Id", "Deadline", "Description", "IsCompleted", "Title" },
                values: new object[,]
                {
                    { 1, null, null, false, "Naučit se Blazor" },
                    { 2, null, null, false, "Naučit se EF Core" },
                    { 3, null, null, false, "Uvařit oběd" },
                    { 4, null, null, true, "Naučit se C#" },
                    { 5, new DateTime(2025, 10, 25, 0, 0, 0, 0, DateTimeKind.Local), null, false, "Naučit se SQL" },
                    { 6, new DateTime(2025, 9, 17, 0, 0, 0, 0, DateTimeKind.Local), null, true, "Naučit se HTML a CSS" },
                    { 7, new DateTime(2025, 9, 29, 0, 0, 0, 0, DateTimeKind.Local), null, true, "Naučit se TypeScript" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Missions");
        }
    }
}
