using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class transacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transacao_CentrosCusto_CentroCustoId",
                table: "Transacao");

            migrationBuilder.DropTable(
                name: "CentrosCusto");

            migrationBuilder.RenameColumn(
                name: "CentroCustoId",
                table: "Transacao",
                newName: "ContaBancariaId");

            migrationBuilder.RenameIndex(
                name: "IX_Transacao_CentroCustoId",
                table: "Transacao",
                newName: "IX_Transacao_ContaBancariaId");

            migrationBuilder.RenameColumn(
                name: "NomeConta",
                table: "ContasBancarias",
                newName: "Descricao");

            migrationBuilder.RenameIndex(
                name: "IX_ContasBancarias_NomeConta",
                table: "ContasBancarias",
                newName: "IX_ContasBancarias_Descricao");

            migrationBuilder.AlterColumn<string>(
                name: "ParteRelacionada",
                table: "Transacao",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Observacoes",
                table: "Transacao",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "DestinoRecurso",
                table: "Transacao",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddForeignKey(
                name: "FK_Transacao_ContasBancarias_ContaBancariaId",
                table: "Transacao",
                column: "ContaBancariaId",
                principalTable: "ContasBancarias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transacao_ContasBancarias_ContaBancariaId",
                table: "Transacao");

            migrationBuilder.RenameColumn(
                name: "ContaBancariaId",
                table: "Transacao",
                newName: "CentroCustoId");

            migrationBuilder.RenameIndex(
                name: "IX_Transacao_ContaBancariaId",
                table: "Transacao",
                newName: "IX_Transacao_CentroCustoId");

            migrationBuilder.RenameColumn(
                name: "Descricao",
                table: "ContasBancarias",
                newName: "NomeConta");

            migrationBuilder.RenameIndex(
                name: "IX_ContasBancarias_Descricao",
                table: "ContasBancarias",
                newName: "IX_ContasBancarias_NomeConta");

            migrationBuilder.AlterColumn<string>(
                name: "ParteRelacionada",
                table: "Transacao",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Observacoes",
                table: "Transacao",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DestinoRecurso",
                table: "Transacao",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "CentrosCusto",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SindicatoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CentrosCusto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CentrosCusto_Sindicato_SindicatoId",
                        column: x => x.SindicatoId,
                        principalTable: "Sindicato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CentrosCusto_Nome",
                table: "CentrosCusto",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CentrosCusto_SindicatoId",
                table: "CentrosCusto",
                column: "SindicatoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transacao_CentrosCusto_CentroCustoId",
                table: "Transacao",
                column: "CentroCustoId",
                principalTable: "CentrosCusto",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
