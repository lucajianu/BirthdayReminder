using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BirthdayReminder.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddReminderSentYear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReminderSentYear",
                table: "Friends",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReminderSentYear",
                table: "Friends");
        }
    }
}
