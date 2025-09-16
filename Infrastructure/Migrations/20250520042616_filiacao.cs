using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class filiacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Arquivo",
                schema: "docs");

            migrationBuilder.AddColumn<Guid>(
                name: "CategoriaArquivoId",
                table: "Documento",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "QuaisCapacitacoes",
                table: "Associado",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "NumeroFiliacao",
                table: "Associado",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<Guid>(
                name: "SindicatoId",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Documento_CategoriaArquivoId",
                table: "Documento",
                column: "CategoriaArquivoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Documento_CategoriaArquivos_CategoriaArquivoId",
                table: "Documento",
                column: "CategoriaArquivoId",
                principalTable: "CategoriaArquivos",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documento_CategoriaArquivos_CategoriaArquivoId",
                table: "Documento");

            migrationBuilder.DropIndex(
                name: "IX_Documento_CategoriaArquivoId",
                table: "Documento");

            migrationBuilder.DropColumn(
                name: "CategoriaArquivoId",
                table: "Documento");

            migrationBuilder.EnsureSchema(
                name: "docs");

            migrationBuilder.AlterColumn<string>(
                name: "QuaisCapacitacoes",
                table: "Associado",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "NumeroFiliacao",
                table: "Associado",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<Guid>(
                name: "SindicatoId",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateTable(
                name: "Arquivo",
                schema: "docs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoriaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SindicatoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CadastradoPor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "Usuário que realizou o upload"),
                    CaminhoArquivo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "Caminho físico ou lógico do arquivo no armazenamento"),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataEnvio = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Data e hora UTC do upload"),
                    Nome = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false, comment: "Nome original do arquivo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Arquivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Arquivo_Categoria",
                        column: x => x.CategoriaId,
                        principalTable: "CategoriaArquivos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Arquivo_Sindicato",
                        column: x => x.SindicatoId,
                        principalTable: "Sindicato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Arquivo_CategoriaId",
                schema: "docs",
                table: "Arquivo",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Arquivo_DataEnvio",
                schema: "docs",
                table: "Arquivo",
                column: "DataEnvio");

            migrationBuilder.CreateIndex(
                name: "IX_Arquivo_Nome",
                schema: "docs",
                table: "Arquivo",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_Arquivo_SindicatoId",
                schema: "docs",
                table: "Arquivo",
                column: "SindicatoId");
        }
    }
}
