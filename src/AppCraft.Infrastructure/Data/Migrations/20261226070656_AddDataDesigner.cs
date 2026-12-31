using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppCraft.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDataDesigner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "app_tables",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    project_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_app_tables", x => x.id);
                    table.ForeignKey(
                        name: "fk_app_tables_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "app_fields",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    table_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    is_required = table.Column<bool>(type: "boolean", nullable: false),
                    is_unique = table.Column<bool>(type: "boolean", nullable: false),
                    max_length = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_app_fields", x => x.id);
                    table.ForeignKey(
                        name: "fk_app_fields_app_tables_table_id",
                        column: x => x.table_id,
                        principalTable: "app_tables",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "app_links",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_table_id = table.Column<Guid>(type: "uuid", nullable: false),
                    to_table_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_app_links", x => x.id);
                    table.ForeignKey(
                        name: "fk_app_links_app_tables_from_table_id",
                        column: x => x.from_table_id,
                        principalTable: "app_tables",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_app_links_app_tables_to_table_id",
                        column: x => x.to_table_id,
                        principalTable: "app_tables",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_app_fields_table_id_name",
                table: "app_fields",
                columns: new[] { "table_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_app_links_from_table_id",
                table: "app_links",
                column: "from_table_id");

            migrationBuilder.CreateIndex(
                name: "ix_app_links_to_table_id",
                table: "app_links",
                column: "to_table_id");

            migrationBuilder.CreateIndex(
                name: "ix_app_tables_project_id_name",
                table: "app_tables",
                columns: new[] { "project_id", "name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "app_fields");

            migrationBuilder.DropTable(
                name: "app_links");

            migrationBuilder.DropTable(
                name: "app_tables");
        }
    }
}
