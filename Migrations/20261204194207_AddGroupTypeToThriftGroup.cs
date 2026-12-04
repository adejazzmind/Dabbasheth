using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dabbasheth.Migrations
{
    /// <inheritdoc />
    public partial class AddGroupTypeToThriftGroup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "grouptype",
                table: "thriftgroups",
                type: "text",
                nullable: false,
                defaultValue: "Ajo");

            migrationBuilder.Sql(
                "UPDATE thriftgroups SET grouptype = 'Savings' WHERE groupname = 'December Food Savings 2026';");
            migrationBuilder.Sql(
                "UPDATE thriftgroups SET grouptype = 'SlotShare' WHERE groupname = 'December Cow-Sharing 2026';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "grouptype",
                table: "thriftgroups");
        }
    }
}