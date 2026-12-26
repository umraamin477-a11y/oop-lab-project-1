using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FintechEducation.Web.Migrations;

/// <inheritdoc />
public partial class _20261220013338_AddDonations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsDonor",
            table: "Alumni",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.CreateTable(
            name: "Donations",
            columns: table => new
            {
                DonationId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AlumniId = table.Column<int>(type: "INTEGER", nullable: false),
                Amount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Scholarship = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                PayItForward = table.Column<bool>(type: "INTEGER", nullable: false),
                DonatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                PreviousHash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Hash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false)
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
            });

        migrationBuilder.CreateIndex(
            name: "IX_Donations_AlumniId",
            table: "Donations",
            column: "AlumniId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Donations");

        migrationBuilder.DropColumn(
            name: "IsDonor",
            table: "Alumni");
    }
}
