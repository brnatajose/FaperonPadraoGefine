using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ContatoAlteracoesFo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contato_Fornecedor_Id",
                table: "Contato");

            migrationBuilder.DropForeignKey(
                name: "FK_Contato_Integrante_IntegranteId",
                table: "Contato");

            migrationBuilder.DropForeignKey(
                name: "FK_Contato_Sindicato_SindicatoId",
                table: "Contato");

            migrationBuilder.DropTable(
                name: "AssociadoContato");

            migrationBuilder.DropIndex(
                name: "IX_Contato_IntegranteId",
                table: "Contato");

            migrationBuilder.DropIndex(
                name: "IX_Contato_SindicatoId",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "IntegranteId",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "SindicatoId",
                table: "Contato");

            migrationBuilder.AlterColumn<string>(
                name: "InformacaoAdicional",
                table: "Produto",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<Guid>(
                name: "EntidadeId",
                table: "Contato",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "TipoEntidade",
                table: "Contato",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Contato_EntidadeId_TipoEntidade",
                table: "Contato",
                columns: new[] { "EntidadeId", "TipoEntidade" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Contato_EntidadeId_TipoEntidade",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "EntidadeId",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "TipoEntidade",
                table: "Contato");

            migrationBuilder.AlterColumn<string>(
                name: "InformacaoAdicional",
                table: "Produto",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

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

            migrationBuilder.CreateTable(
                name: "AssociadoContato",
                columns: table => new
                {
                    AssociadoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContatosId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssociadoContato", x => new { x.AssociadoId, x.ContatosId });
                    table.ForeignKey(
                        name: "FK_AssociadoContato_Associado_AssociadoId",
                        column: x => x.AssociadoId,
                        principalTable: "Associado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssociadoContato_Contato_ContatosId",
                        column: x => x.ContatosId,
                        principalTable: "Contato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Contato_IntegranteId",
                table: "Contato",
                column: "IntegranteId");

            migrationBuilder.CreateIndex(
                name: "IX_Contato_SindicatoId",
                table: "Contato",
                column: "SindicatoId");

            migrationBuilder.CreateIndex(
                name: "IX_AssociadoContato_ContatosId",
                table: "AssociadoContato",
                column: "ContatosId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contato_Fornecedor_Id",
                table: "Contato",
                column: "Id",
                principalTable: "Fornecedor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Contato_Integrante_IntegranteId",
                table: "Contato",
                column: "IntegranteId",
                principalTable: "Integrante",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contato_Sindicato_SindicatoId",
                table: "Contato",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
