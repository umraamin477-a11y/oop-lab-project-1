using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FintechEducation.Web.Migrations;

/// <inheritdoc />
public partial class _20261219192854_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Alumni",
            columns: table => new
            {
                AlumniId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<int>(type: "INTEGER", nullable: false),
                StudentProfileId = table.Column<int>(type: "INTEGER", nullable: false),
                FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Degree = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                GraduationYear = table.Column<int>(type: "INTEGER", nullable: false),
                MarkedAsAlumniOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                TotalDonated = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Alumni", x => x.AlumniId);
            });

        migrationBuilder.CreateTable(
            name: "AlumniInvitations",
            columns: table => new
            {
                InvitationId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AlumniId = table.Column<int>(type: "INTEGER", nullable: false),
                Token = table.Column<string>(type: "TEXT", nullable: false),
                SentDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                ExpiryDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                RespondedDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AlumniInvitations", x => x.InvitationId);
                table.ForeignKey(
                    name: "FK_AlumniInvitations_Alumni_AlumniId",
                    column: x => x.AlumniId,
                    principalTable: "Alumni",
                    principalColumn: "AlumniId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AlumniInvitations_AlumniId",
            table: "AlumniInvitations",
            column: "AlumniId");

        migrationBuilder.CreateIndex(
            name: "IX_AlumniInvitations_Token",
            table: "AlumniInvitations",
            column: "Token",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AlumniInvitations");

        migrationBuilder.DropTable(
            name: "Alumni");
    }
}
