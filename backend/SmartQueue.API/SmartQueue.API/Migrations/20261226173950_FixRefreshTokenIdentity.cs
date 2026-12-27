using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartQueue.API.Migrations
{
    public partial class FixRefreshTokenIdentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            RequireEmptyTable(migrationBuilder);

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshTokens_AppUsers_Id",
                table: "RefreshTokens");

            RecreateIdColumn(migrationBuilder, true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_AppUsers_UserId",
                table: "RefreshTokens",
                column: "UserId",
                principalTable: "AppUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            RequireEmptyTable(migrationBuilder);

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshTokens_AppUsers_UserId",
                table: "RefreshTokens");

            migrationBuilder.DropIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens");

            RecreateIdColumn(migrationBuilder, false);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_AppUsers_Id",
                table: "RefreshTokens",
                column: "Id",
                principalTable: "AppUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        private static void RecreateIdColumn(
            MigrationBuilder migrationBuilder,
            bool identity)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_RefreshTokens",
                table: "RefreshTokens");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "RefreshTokens");

            var column = migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "RefreshTokens",
                type: "int",
                nullable: false);

            if (identity)
            {
                column.Annotation("SqlServer:Identity", "1, 1");
            }

            migrationBuilder.AddPrimaryKey(
                name: "PK_RefreshTokens",
                table: "RefreshTokens",
                column: "Id");
        }

        private static void RequireEmptyTable(
            MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM dbo.RefreshTokens)
                BEGIN
                    THROW 50001, 'RefreshTokens table must be empty.', 1;
                END;
                """);
        }
    }
}