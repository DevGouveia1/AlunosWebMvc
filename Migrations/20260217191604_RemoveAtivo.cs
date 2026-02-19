using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MvcAluno.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAtivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Aluno");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Aluno",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
