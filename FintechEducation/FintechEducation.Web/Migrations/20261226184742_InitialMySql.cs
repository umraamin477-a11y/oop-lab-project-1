using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FintechEducation.Web.Migrations;

/// <inheritdoc />
public partial class _20261226184742_InitialMySql : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Alumni",
            columns: table => new
            {
                AlumniId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                UserId = table.Column<int>(type: "int", nullable: false),
                StudentProfileId = table.Column<int>(type: "int", nullable: false),
                FullName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Degree = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                GraduationYear = table.Column<int>(type: "int", nullable: false),
                MarkedAsAlumniOn = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                IsDonor = table.Column<bool>(type: "tinyint(1)", nullable: false),
                TotalDonated = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Alumni", x => x.AlumniId);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "AlumniInvitations",
            columns: table => new
            {
                InvitationId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                AlumniId = table.Column<int>(type: "int", nullable: false),
                Token = table.Column<string>(type: "varchar(255)", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SentDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                ExpiryDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                RespondedDate = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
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
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Donations",
            columns: table => new
            {
                DonationId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                AlumniId = table.Column<int>(type: "int", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Scholarship = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                PayItForward = table.Column<bool>(type: "tinyint(1)", nullable: false),
                DonatedOn = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                PreviousHash = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Hash = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Donations", x => x.DonationId);
                table.ForeignKey(
                    name: "FK_Donations_Alumni_AlumniId",
                    column: x => x.AlumniId,
                    principalTable: "Alumni",
                    principalColumn: "AlumniId",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_AlumniInvitations_AlumniId",
            table: "AlumniInvitations",
            column: "AlumniId");

        migrationBuilder.CreateIndex(
            name: "IX_AlumniInvitations_Token",
            table: "AlumniInvitations",
            column: "Token",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Donations_AlumniId",
            table: "Donations",
            column: "AlumniId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AlumniInvitations");

        migrationBuilder.DropTable(
            name: "Donations");

        migrationBuilder.DropTable(
            name: "Alumni");
    }
}
