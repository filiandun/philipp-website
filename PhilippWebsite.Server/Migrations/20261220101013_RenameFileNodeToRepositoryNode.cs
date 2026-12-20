using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhilippWebsite.Server.Migrations
{
    /// <inheritdoc />
    public partial class RenameFileNodeToRepositoryNode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "FileNodes",
                newName: "RepositoryNodes");

            migrationBuilder.RenameIndex(
                name: "IX_FileNodes_ParentId",
                table: "RepositoryNodes",
                newName: "IX_RepositoryNodes_ParentId");

            migrationBuilder.RenameIndex(
                name: "IX_FileNodes_RepositoryId",
                table: "RepositoryNodes",
                newName: "IX_RepositoryNodes_RepositoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_RepositoryNodes_ParentId",
                table: "RepositoryNodes",
                newName: "IX_FileNodes_ParentId");

            migrationBuilder.RenameIndex(
                name: "IX_RepositoryNodes_RepositoryId",
                table: "RepositoryNodes",
                newName: "IX_FileNodes_RepositoryId");

            migrationBuilder.RenameTable(
                name: "RepositoryNodes",
                newName: "FileNodes");
        }
    }
}
