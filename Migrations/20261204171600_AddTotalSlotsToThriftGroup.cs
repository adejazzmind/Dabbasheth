using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dabbasheth.Migrations
{
    /// <inheritdoc />
    public partial class AddTotalSlotsToThriftGroup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "totalslots",
                table: "thriftgroups",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("UPDATE thriftgroups SET totalslots = 30, categoryamount = 900000 WHERE groupname = 'December Cow-Sharing 2026';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "totalslots",
                table: "thriftgroups");
        }
    }
}
