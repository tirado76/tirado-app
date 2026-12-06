using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TiradoApp.WebApi.Migrations;

/// <inheritdoc />
public partial class _20261206025942_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Roles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValue: new Guid("11111111-1111-1111-1111-111111111111")),
                IsTwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                TwoFactorCode = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                TwoFactorExpiry = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
                table.ForeignKey(
                    name: "FK_Users_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "Roles",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { new Guid("11111111-1111-1111-1111-111111111111"), "User" },
                { new Guid("33333333-3333-3333-3333-333333333333"), "Admin" }
            });

        migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "Id", "Email", "IsTwoFactorEnabled", "PasswordHash", "RoleId", "TwoFactorCode", "TwoFactorExpiry" },
            values: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), "richie@tiradointeractive.com", true, "$2a$11$rBn0i8q/7kG5H1/m0L9f.eN0xW3uQ7z8p6K5j4H3g2F1d0S9a8B7C", new Guid("11111111-1111-1111-1111-111111111111"), null, null });

        migrationBuilder.CreateIndex(
            name: "IX_Roles_Name",
            table: "Roles",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_RoleId",
            table: "Users",
            column: "RoleId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Roles");
    }
}
