using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class dtcadastro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transacao_Evento_EventoCodigoEvento",
                table: "Transacao");

            migrationBuilder.DropIndex(
                name: "IX_Transacao_EventoCodigoEvento",
                table: "Transacao");

            migrationBuilder.DropColumn(
                name: "EventoCodigoEvento",
                table: "Transacao");

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCadastro",
                table: "Fornecedor",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "TipoEvento",
                table: "Evento",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Responsavel",
                table: "Evento",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Observacoes",
                table: "Evento",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "NomeEvento",
                table: "Evento",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "LocalRealizacao",
                table: "Evento",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Complemento",
                table: "Enderecos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "Documento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Assunto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Destinatario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Responsavel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventoAssociado",
                columns: table => new
                {
                    AssociadosCodigoTransacao = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventoCodigoEvento = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventoAssociado", x => new { x.AssociadosCodigoTransacao, x.EventoCodigoEvento });
                    table.ForeignKey(
                        name: "FK_EventoAssociado_Evento_EventoCodigoEvento",
                        column: x => x.EventoCodigoEvento,
                        principalTable: "Evento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventoAssociado_Transacao_AssociadosCodigoTransacao",
                        column: x => x.AssociadosCodigoTransacao,
                        principalTable: "Transacao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Evento_DataFim",
                table: "Evento",
                column: "DataFim");

            migrationBuilder.CreateIndex(
                name: "IX_Evento_DataInicio",
                table: "Evento",
                column: "DataInicio");

            migrationBuilder.CreateIndex(
                name: "IX_Evento_NomeEvento",
                table: "Evento",
                column: "NomeEvento");

            migrationBuilder.CreateIndex(
                name: "IX_Evento_TipoEvento",
                table: "Evento",
                column: "TipoEvento");

            migrationBuilder.CreateIndex(
                name: "IX_Documento_Data",
                table: "Documento",
                column: "Data");

            migrationBuilder.CreateIndex(
                name: "IX_Documento_Destinatario",
                table: "Documento",
                column: "Destinatario");

            migrationBuilder.CreateIndex(
                name: "IX_Documento_Numero",
                table: "Documento",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Documento_Tipo",
                table: "Documento",
                column: "Tipo");

            migrationBuilder.CreateIndex(
                name: "IX_EventoAssociado_EventoCodigoEvento",
                table: "EventoAssociado",
                column: "EventoCodigoEvento");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Documento");

            migrationBuilder.DropTable(
                name: "EventoAssociado");

            migrationBuilder.DropIndex(
                name: "IX_Evento_DataFim",
                table: "Evento");

            migrationBuilder.DropIndex(
                name: "IX_Evento_DataInicio",
                table: "Evento");

            migrationBuilder.DropIndex(
                name: "IX_Evento_NomeEvento",
                table: "Evento");

            migrationBuilder.DropIndex(
                name: "IX_Evento_TipoEvento",
                table: "Evento");

            migrationBuilder.DropColumn(
                name: "DataCadastro",
                table: "Fornecedor");

            migrationBuilder.AddColumn<Guid>(
                name: "EventoCodigoEvento",
                table: "Transacao",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TipoEvento",
                table: "Evento",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Responsavel",
                table: "Evento",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Observacoes",
                table: "Evento",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "NomeEvento",
                table: "Evento",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "LocalRealizacao",
                table: "Evento",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Complemento",
                table: "Enderecos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transacao_EventoCodigoEvento",
                table: "Transacao",
                column: "EventoCodigoEvento");

            migrationBuilder.AddForeignKey(
                name: "FK_Transacao_Evento_EventoCodigoEvento",
                table: "Transacao",
                column: "EventoCodigoEvento",
                principalTable: "Evento",
                principalColumn: "Id");
        }
    }
}
