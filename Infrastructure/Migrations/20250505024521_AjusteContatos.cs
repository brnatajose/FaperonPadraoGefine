using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AjusteContatos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contatos_Sindicato",
                table: "Contato");

            migrationBuilder.DropIndex(
                name: "IX_Contato_EntidadeId_TipoEntidade",
                table: "Contato");

            migrationBuilder.AddColumn<Guid>(
                name: "AssociadoId",
                table: "Contato",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ContatoId",
                table: "Contato",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "FornecedorId",
                table: "Contato",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "IntegranteId",
                table: "Contato",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SindicatoId",
                table: "Contato",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contato_AssociadoId",
                table: "Contato",
                column: "AssociadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Contato_ContatoId",
                table: "Contato",
                column: "ContatoId");

            migrationBuilder.CreateIndex(
                name: "IX_Contato_FornecedorId",
                table: "Contato",
                column: "FornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_Contato_IntegranteId",
                table: "Contato",
                column: "IntegranteId");

            migrationBuilder.CreateIndex(
                name: "IX_Contato_SindicatoId",
                table: "Contato",
                column: "SindicatoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contato_Associado_AssociadoId",
                table: "Contato",
                column: "AssociadoId",
                principalTable: "Associado",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Contato_Contato_ContatoId",
                table: "Contato",
                column: "ContatoId",
                principalTable: "Contato",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contato_Fornecedor_FornecedorId",
                table: "Contato",
                column: "FornecedorId",
                principalTable: "Fornecedor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Contato_Integrante_IntegranteId",
                table: "Contato",
                column: "IntegranteId",
                principalTable: "Integrante",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Contato_Sindicato_SindicatoId",
                table: "Contato",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contato_Associado_AssociadoId",
                table: "Contato");

            migrationBuilder.DropForeignKey(
                name: "FK_Contato_Contato_ContatoId",
                table: "Contato");

            migrationBuilder.DropForeignKey(
                name: "FK_Contato_Fornecedor_FornecedorId",
                table: "Contato");

            migrationBuilder.DropForeignKey(
                name: "FK_Contato_Integrante_IntegranteId",
                table: "Contato");

            migrationBuilder.DropForeignKey(
                name: "FK_Contato_Sindicato_SindicatoId",
                table: "Contato");

            migrationBuilder.DropIndex(
                name: "IX_Contato_AssociadoId",
                table: "Contato");

            migrationBuilder.DropIndex(
                name: "IX_Contato_ContatoId",
                table: "Contato");

            migrationBuilder.DropIndex(
                name: "IX_Contato_FornecedorId",
                table: "Contato");

            migrationBuilder.DropIndex(
                name: "IX_Contato_IntegranteId",
                table: "Contato");

            migrationBuilder.DropIndex(
                name: "IX_Contato_SindicatoId",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "AssociadoId",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "ContatoId",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "FornecedorId",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "IntegranteId",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "SindicatoId",
                table: "Contato");

            migrationBuilder.CreateIndex(
                name: "IX_Contato_EntidadeId_TipoEntidade",
                table: "Contato",
                columns: new[] { "EntidadeId", "TipoEntidade" });

            migrationBuilder.AddForeignKey(
                name: "FK_Contatos_Sindicato",
                table: "Contato",
                column: "EntidadeId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
