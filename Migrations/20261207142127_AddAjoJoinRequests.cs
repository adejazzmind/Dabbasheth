using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Dabbasheth.Migrations
{
    /// <inheritdoc />
    public partial class AddAjoJoinRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ajojoinrequests",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    thriftgroupid = table.Column<int>(type: "integer", nullable: false),
                    useremail = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    requestedat = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    decidedat = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    decidedby = table.Column<string>(type: "text", nullable: true),
                    decisionnote = table.Column<string>(type: "text", nullable: true),
                    assignedpayoutorder = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ajojoinrequests", x => x.id);
                    table.ForeignKey(
                        name: "fk_ajojoinrequests_thriftgroups_thriftgroupid",
                        column: x => x.thriftgroupid,
                        principalTable: "thriftgroups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_ajojoinrequests_thriftgroupid",
                table: "ajojoinrequests",
                column: "thriftgroupid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ajojoinrequests");
        }
    }
}
