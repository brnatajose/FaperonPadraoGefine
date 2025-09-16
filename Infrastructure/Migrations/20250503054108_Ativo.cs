using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Ativo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Transacao",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Transacao",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Transacao",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Sindicato",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Sindicato",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Sindicato",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "PropriedadeRural",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "PropriedadeRural",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "PropriedadeRural",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "ProdutosCultivados",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "ProdutosCultivados",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "ProdutosCultivados",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Produto",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Produto",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Produto",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Integrante",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Integrante",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Integrante",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Fornecedor",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Fornecedor",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Fornecedor",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Evento",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Evento",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Evento",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "Evento",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Endereco",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Endereco",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Endereco",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Documento",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Documento",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Documento",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Dependente",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Dependente",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Dependente",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Contato",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Contato",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Contato",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "ContasBancarias",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "ContasBancarias",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "ContasBancarias",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Colaborador",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Colaborador",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Colaborador",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Chapa",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Chapa",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Chapa",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "CentrosCusto",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "CentrosCusto",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "CentrosCusto",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "CategoriaArquivos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "CategoriaArquivos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "CategoriaArquivos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Associado",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                table: "Associado",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                table: "Associado",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                schema: "docs",
                table: "Arquivo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataAtualizacao",
                schema: "docs",
                table: "Arquivo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DataCriacao",
                schema: "docs",
                table: "Arquivo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Transacao");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Transacao");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Transacao");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Sindicato");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Sindicato");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Sindicato");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "PropriedadeRural");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "PropriedadeRural");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "PropriedadeRural");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "ProdutosCultivados");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "ProdutosCultivados");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "ProdutosCultivados");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Produto");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Produto");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Produto");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Integrante");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Integrante");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Integrante");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Fornecedor");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Fornecedor");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Fornecedor");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Evento");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Evento");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Evento");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Evento");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Endereco");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Endereco");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Endereco");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Documento");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Documento");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Documento");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Dependente");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Dependente");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Dependente");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Contato");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "ContasBancarias");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "ContasBancarias");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "ContasBancarias");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Colaborador");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Colaborador");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Colaborador");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Chapa");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Chapa");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Chapa");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "CentrosCusto");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "CentrosCusto");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "CentrosCusto");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "CategoriaArquivos");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "CategoriaArquivos");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "CategoriaArquivos");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Associado");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                table: "Associado");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                table: "Associado");

            migrationBuilder.DropColumn(
                name: "Ativo",
                schema: "docs",
                table: "Arquivo");

            migrationBuilder.DropColumn(
                name: "DataAtualizacao",
                schema: "docs",
                table: "Arquivo");

            migrationBuilder.DropColumn(
                name: "DataCriacao",
                schema: "docs",
                table: "Arquivo");
        }
    }
}
