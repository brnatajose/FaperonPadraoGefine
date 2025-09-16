using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixedFornecedorSindicatoRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Arquivo_CategoriaArquivos_CategoriaId",
                table: "Arquivo");

            migrationBuilder.DropForeignKey(
                name: "FK_Associado_Enderecos_EnderecoId",
                table: "Associado");

            migrationBuilder.DropForeignKey(
                name: "FK_Colaborador_Enderecos_EnderecoId",
                table: "Colaborador");

            migrationBuilder.DropForeignKey(
                name: "FK_Fornecedor_Enderecos_EnderecoId",
                table: "Fornecedor");

            migrationBuilder.DropForeignKey(
                name: "FK_PropriedadeRural_Enderecos_EnderecoId",
                table: "PropriedadeRural");

            migrationBuilder.DropForeignKey(
                name: "FK_Sindicato_Enderecos_EnderecoId",
                table: "Sindicato");

            migrationBuilder.DropTable(
                name: "EventoAssociado");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Enderecos",
                table: "Enderecos");

            migrationBuilder.EnsureSchema(
                name: "docs");

            migrationBuilder.RenameTable(
                name: "Arquivo",
                newName: "Arquivo",
                newSchema: "docs");

            migrationBuilder.RenameTable(
                name: "Enderecos",
                newName: "Endereco");

            migrationBuilder.AddColumn<Guid>(
                name: "SindicatoId",
                table: "Produto",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "IpAddress",
                table: "LoginAttempts",
                type: "nvarchar(45)",
                maxLength: 45,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataCadastro",
                table: "Fornecedor",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "SindicatoId",
                table: "Fornecedor",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "SindicatoId",
                table: "CentrosCusto",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "CategoriaArquivos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                comment: "Nome da categoria de arquivo",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "CategoriaArquivos",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                comment: "Descrição detalhada da categoria",
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SindicatoId",
                table: "CategoriaArquivos",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                schema: "docs",
                table: "Arquivo",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                comment: "Nome original do arquivo",
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataEnvio",
                schema: "docs",
                table: "Arquivo",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                comment: "Data e hora UTC do upload",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "CaminhoArquivo",
                schema: "docs",
                table: "Arquivo",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                comment: "Caminho físico ou lógico do arquivo no armazenamento",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CadastradoPor",
                schema: "docs",
                table: "Arquivo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                comment: "Usuário que realizou o upload",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<Guid>(
                name: "SindicatoId",
                schema: "docs",
                table: "Arquivo",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Numero",
                table: "Endereco",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Logradouro",
                table: "Endereco",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Complemento",
                table: "Endereco",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cidade",
                table: "Endereco",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Cep",
                table: "Endereco",
                type: "nchar(10)",
                fixedLength: true,
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Bairro",
                table: "Endereco",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Endereco",
                table: "Endereco",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Produto_Nome",
                table: "Produto",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_Produto_SindicatoId",
                table: "Produto",
                column: "SindicatoId");

            migrationBuilder.CreateIndex(
                name: "IX_LoginAttempts_AttemptTime",
                table: "LoginAttempts",
                column: "AttemptTime");

            migrationBuilder.CreateIndex(
                name: "IX_LoginAttempts_IpAddress",
                table: "LoginAttempts",
                column: "IpAddress");

            migrationBuilder.CreateIndex(
                name: "IX_Fornecedor_SindicatoId",
                table: "Fornecedor",
                column: "SindicatoId");

            migrationBuilder.CreateIndex(
                name: "IX_CentrosCusto_SindicatoId",
                table: "CentrosCusto",
                column: "SindicatoId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaArquivo_Nome",
                table: "CategoriaArquivos",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaArquivos_SindicatoId",
                table: "CategoriaArquivos",
                column: "SindicatoId");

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

            migrationBuilder.CreateIndex(
                name: "IX_Endereco_Bairro",
                table: "Endereco",
                column: "Bairro");

            migrationBuilder.CreateIndex(
                name: "IX_Endereco_Cep",
                table: "Endereco",
                column: "Cep");

            migrationBuilder.CreateIndex(
                name: "IX_Endereco_Cidade",
                table: "Endereco",
                column: "Cidade");

            migrationBuilder.AddForeignKey(
                name: "FK_Arquivo_Categoria",
                schema: "docs",
                table: "Arquivo",
                column: "CategoriaId",
                principalTable: "CategoriaArquivos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Arquivo_Sindicato",
                schema: "docs",
                table: "Arquivo",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Associado_Endereco_EnderecoId",
                table: "Associado",
                column: "EnderecoId",
                principalTable: "Endereco",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CategoriaArquivos_Sindicato_SindicatoId",
                table: "CategoriaArquivos",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CentrosCusto_Sindicato_SindicatoId",
                table: "CentrosCusto",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Colaborador_Endereco_EnderecoId",
                table: "Colaborador",
                column: "EnderecoId",
                principalTable: "Endereco",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Fornecedor_Endereco_EnderecoId",
                table: "Fornecedor",
                column: "EnderecoId",
                principalTable: "Endereco",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Fornecedor_Sindicato",
                table: "Fornecedor",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Produto_Sindicato_SindicatoId",
                table: "Produto",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PropriedadeRural_Endereco_EnderecoId",
                table: "PropriedadeRural",
                column: "EnderecoId",
                principalTable: "Endereco",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sindicato_Endereco_EnderecoId",
                table: "Sindicato",
                column: "EnderecoId",
                principalTable: "Endereco",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Arquivo_Categoria",
                schema: "docs",
                table: "Arquivo");

            migrationBuilder.DropForeignKey(
                name: "FK_Arquivo_Sindicato",
                schema: "docs",
                table: "Arquivo");

            migrationBuilder.DropForeignKey(
                name: "FK_Associado_Endereco_EnderecoId",
                table: "Associado");

            migrationBuilder.DropForeignKey(
                name: "FK_CategoriaArquivos_Sindicato_SindicatoId",
                table: "CategoriaArquivos");

            migrationBuilder.DropForeignKey(
                name: "FK_CentrosCusto_Sindicato_SindicatoId",
                table: "CentrosCusto");

            migrationBuilder.DropForeignKey(
                name: "FK_Colaborador_Endereco_EnderecoId",
                table: "Colaborador");

            migrationBuilder.DropForeignKey(
                name: "FK_Fornecedor_Endereco_EnderecoId",
                table: "Fornecedor");

            migrationBuilder.DropForeignKey(
                name: "FK_Fornecedor_Sindicato",
                table: "Fornecedor");

            migrationBuilder.DropForeignKey(
                name: "FK_Produto_Sindicato_SindicatoId",
                table: "Produto");

            migrationBuilder.DropForeignKey(
                name: "FK_PropriedadeRural_Endereco_EnderecoId",
                table: "PropriedadeRural");

            migrationBuilder.DropForeignKey(
                name: "FK_Sindicato_Endereco_EnderecoId",
                table: "Sindicato");

            migrationBuilder.DropIndex(
                name: "IX_Produto_Nome",
                table: "Produto");

            migrationBuilder.DropIndex(
                name: "IX_Produto_SindicatoId",
                table: "Produto");

            migrationBuilder.DropIndex(
                name: "IX_LoginAttempts_AttemptTime",
                table: "LoginAttempts");

            migrationBuilder.DropIndex(
                name: "IX_LoginAttempts_IpAddress",
                table: "LoginAttempts");

            migrationBuilder.DropIndex(
                name: "IX_Fornecedor_SindicatoId",
                table: "Fornecedor");

            migrationBuilder.DropIndex(
                name: "IX_CentrosCusto_SindicatoId",
                table: "CentrosCusto");

            migrationBuilder.DropIndex(
                name: "IX_CategoriaArquivo_Nome",
                table: "CategoriaArquivos");

            migrationBuilder.DropIndex(
                name: "IX_CategoriaArquivos_SindicatoId",
                table: "CategoriaArquivos");

            migrationBuilder.DropIndex(
                name: "IX_Arquivo_DataEnvio",
                schema: "docs",
                table: "Arquivo");

            migrationBuilder.DropIndex(
                name: "IX_Arquivo_Nome",
                schema: "docs",
                table: "Arquivo");

            migrationBuilder.DropIndex(
                name: "IX_Arquivo_SindicatoId",
                schema: "docs",
                table: "Arquivo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Endereco",
                table: "Endereco");

            migrationBuilder.DropIndex(
                name: "IX_Endereco_Bairro",
                table: "Endereco");

            migrationBuilder.DropIndex(
                name: "IX_Endereco_Cep",
                table: "Endereco");

            migrationBuilder.DropIndex(
                name: "IX_Endereco_Cidade",
                table: "Endereco");

            migrationBuilder.DropColumn(
                name: "SindicatoId",
                table: "Produto");

            migrationBuilder.DropColumn(
                name: "SindicatoId",
                table: "Fornecedor");

            migrationBuilder.DropColumn(
                name: "SindicatoId",
                table: "CentrosCusto");

            migrationBuilder.DropColumn(
                name: "SindicatoId",
                table: "CategoriaArquivos");

            migrationBuilder.DropColumn(
                name: "SindicatoId",
                schema: "docs",
                table: "Arquivo");

            migrationBuilder.RenameTable(
                name: "Arquivo",
                schema: "docs",
                newName: "Arquivo");

            migrationBuilder.RenameTable(
                name: "Endereco",
                newName: "Enderecos");

            migrationBuilder.AlterColumn<string>(
                name: "IpAddress",
                table: "LoginAttempts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(45)",
                oldMaxLength: 45);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataCadastro",
                table: "Fornecedor",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "CategoriaArquivos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldComment: "Nome da categoria de arquivo");

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "CategoriaArquivos",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true,
                oldComment: "Descrição detalhada da categoria");

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Arquivo",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldComment: "Nome original do arquivo");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataEnvio",
                table: "Arquivo",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETUTCDATE()",
                oldComment: "Data e hora UTC do upload");

            migrationBuilder.AlterColumn<string>(
                name: "CaminhoArquivo",
                table: "Arquivo",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldComment: "Caminho físico ou lógico do arquivo no armazenamento");

            migrationBuilder.AlterColumn<string>(
                name: "CadastradoPor",
                table: "Arquivo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldComment: "Usuário que realizou o upload");

            migrationBuilder.AlterColumn<string>(
                name: "Numero",
                table: "Enderecos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Logradouro",
                table: "Enderecos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Complemento",
                table: "Enderecos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cidade",
                table: "Enderecos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Cep",
                table: "Enderecos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nchar(10)",
                oldFixedLength: true,
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "Bairro",
                table: "Enderecos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Enderecos",
                table: "Enderecos",
                column: "Id");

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
                name: "IX_EventoAssociado_EventoCodigoEvento",
                table: "EventoAssociado",
                column: "EventoCodigoEvento");

            migrationBuilder.AddForeignKey(
                name: "FK_Arquivo_CategoriaArquivos_CategoriaId",
                table: "Arquivo",
                column: "CategoriaId",
                principalTable: "CategoriaArquivos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Associado_Enderecos_EnderecoId",
                table: "Associado",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Colaborador_Enderecos_EnderecoId",
                table: "Colaborador",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Fornecedor_Enderecos_EnderecoId",
                table: "Fornecedor",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PropriedadeRural_Enderecos_EnderecoId",
                table: "PropriedadeRural",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sindicato_Enderecos_EnderecoId",
                table: "Sindicato",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
