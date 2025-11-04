using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GerenciamentoProd.Migrations
{
    /// <inheritdoc />
    public partial class RenomearColunaQntdEstoque : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "QuantidadeEstoque",
                table: "Produtos",
                newName: "QntdEstoque");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "QntdEstoque",
                table: "Produtos",
                newName: "QuantidadeEstoque");
        }
    }
}
