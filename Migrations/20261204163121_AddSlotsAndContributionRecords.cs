using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Dabbasheth.Migrations
{
    /// <inheritdoc />
    public partial class AddSlotsAndContributionRecords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "slots",
                table: "thriftplans",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "contributionrecords",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    thriftplanid = table.Column<int>(type: "integer", nullable: false),
                    periodlabel = table.Column<string>(type: "text", nullable: false),
                    amountpaid = table.Column<decimal>(type: "numeric", nullable: false),
                    paiddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ispaid = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contributionrecords", x => x.id);
                    table.ForeignKey(
                        name: "fk_contributionrecords_thriftplans_thriftplanid",
                        column: x => x.thriftplanid,
                        principalTable: "thriftplans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_contributionrecords_thriftplanid",
                table: "contributionrecords",
                column: "thriftplanid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "contributionrecords");

            migrationBuilder.DropColumn(
                name: "slots",
                table: "thriftplans");
        }
    }
}
