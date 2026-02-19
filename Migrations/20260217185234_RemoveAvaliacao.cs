using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MvcAluno.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAvaliacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Avaliacao",
                table: "Aluno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Avaliacao",
                table: "Aluno",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
