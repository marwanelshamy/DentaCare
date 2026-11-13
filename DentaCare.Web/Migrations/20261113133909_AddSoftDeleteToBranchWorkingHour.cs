using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentaCare.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftDeleteToBranchWorkingHour : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAtUtc",
                table: "BranchWorkingHours",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "BranchWorkingHours",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAtUtc",
                table: "BranchWorkingHours");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "BranchWorkingHours");
        }
    }
}
