using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManagerAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    IsCompleted = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    Priority = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false, defaultValue: "Medium"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "CreatedAt", "Description", "Priority", "Title", "UpdatedAt" },
                values: new object[] { 1, new DateTime(2026, 1, 19, 19, 41, 35, 54, DateTimeKind.Utc).AddTicks(7763), "Configurar la solución con Azure Functions", "High", "Configurar proyecto .NET", null });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "CreatedAt", "Description", "IsCompleted", "Priority", "Title", "UpdatedAt" },
                values: new object[] { 2, new DateTime(2026, 1, 20, 19, 41, 35, 54, DateTimeKind.Utc).AddTicks(7774), "Crear operaciones CRUD con Entity Framework", true, "High", "Implementar CRUD básico", null });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "CreatedAt", "Description", "Priority", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 1, 21, 14, 41, 35, 54, DateTimeKind.Utc).AddTicks(7778), "Implementar validaciones en los endpoints", "Medium", "Agregar validaciones", null },
                    { 4, new DateTime(2026, 1, 21, 17, 41, 35, 54, DateTimeKind.Utc).AddTicks(7781), "Crear documentación de los endpoints", "Low", "Documentar API", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_CreatedAt",
                table: "Tasks",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_IsCompleted",
                table: "Tasks",
                column: "IsCompleted");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_Priority",
                table: "Tasks",
                column: "Priority");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tasks");
        }
    }
}
