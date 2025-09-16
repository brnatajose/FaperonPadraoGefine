using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class produto2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProdutosCultivados_Produto_ProdutoId",
                table: "ProdutosCultivados");

            migrationBuilder.DropForeignKey(
                name: "FK_ProdutosCultivados_PropriedadeRural_PropriedadeRuralId",
                table: "ProdutosCultivados");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProdutosCultivados",
                table: "ProdutosCultivados");

            migrationBuilder.DropIndex(
                name: "IX_ProdutosCultivados_PropriedadeRuralId_ProdutoId",
                table: "ProdutosCultivados");

            migrationBuilder.RenameTable(
                name: "ProdutosCultivados",
                newName: "PropriedadeProduto");

            migrationBuilder.RenameIndex(
                name: "IX_ProdutosCultivados_ProdutoId",
                table: "PropriedadeProduto",
                newName: "IX_PropriedadeProduto_ProdutoId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PropriedadeProduto",
                table: "PropriedadeProduto",
                columns: new[] { "PropriedadeRuralId", "ProdutoId" });

            migrationBuilder.AddForeignKey(
                name: "FK_PropriedadeProduto_Produto_ProdutoId",
                table: "PropriedadeProduto",
                column: "ProdutoId",
                principalTable: "Produto",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PropriedadeProduto_PropriedadeRural_PropriedadeRuralId",
                table: "PropriedadeProduto",
                column: "PropriedadeRuralId",
                principalTable: "PropriedadeRural",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PropriedadeProduto_Produto_ProdutoId",
                table: "PropriedadeProduto");

            migrationBuilder.DropForeignKey(
                name: "FK_PropriedadeProduto_PropriedadeRural_PropriedadeRuralId",
                table: "PropriedadeProduto");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PropriedadeProduto",
                table: "PropriedadeProduto");

            migrationBuilder.RenameTable(
                name: "PropriedadeProduto",
                newName: "ProdutosCultivados");

            migrationBuilder.RenameIndex(
                name: "IX_PropriedadeProduto_ProdutoId",
                table: "ProdutosCultivados",
                newName: "IX_ProdutosCultivados_ProdutoId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProdutosCultivados",
                table: "ProdutosCultivados",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProdutosCultivados_PropriedadeRuralId_ProdutoId",
                table: "ProdutosCultivados",
                columns: new[] { "PropriedadeRuralId", "ProdutoId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ProdutosCultivados_Produto_ProdutoId",
                table: "ProdutosCultivados",
                column: "ProdutoId",
                principalTable: "Produto",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProdutosCultivados_PropriedadeRural_PropriedadeRuralId",
                table: "ProdutosCultivados",
                column: "PropriedadeRuralId",
                principalTable: "PropriedadeRural",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
