using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Endereco : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Colaboradore_Enderecos_EnderecoId",
                table: "Colaboradore");

            migrationBuilder.DropForeignKey(
                name: "FK_Colaboradore_Sindicato_SindicatoId",
                table: "Colaboradore");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Colaboradore",
                table: "Colaboradore");

            migrationBuilder.RenameTable(
                name: "Colaboradore",
                newName: "Colaborador");

            migrationBuilder.RenameIndex(
                name: "IX_Colaboradore_SindicatoId",
                table: "Colaborador",
                newName: "IX_Colaborador_SindicatoId");

            migrationBuilder.RenameIndex(
                name: "IX_Colaboradore_RG",
                table: "Colaborador",
                newName: "IX_Colaborador_RG");

            migrationBuilder.RenameIndex(
                name: "IX_Colaboradore_Nome",
                table: "Colaborador",
                newName: "IX_Colaborador_Nome");

            migrationBuilder.RenameIndex(
                name: "IX_Colaboradore_Funcao",
                table: "Colaborador",
                newName: "IX_Colaborador_Funcao");

            migrationBuilder.RenameIndex(
                name: "IX_Colaboradore_EnderecoId",
                table: "Colaborador",
                newName: "IX_Colaborador_EnderecoId");

            migrationBuilder.RenameIndex(
                name: "IX_Colaboradore_CPF",
                table: "Colaborador",
                newName: "IX_Colaborador_CPF");

            migrationBuilder.AddColumn<Guid>(
                name: "EnderecoId",
                table: "PropriedadeRural",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "SindicatoId",
                table: "Documento",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Colaborador",
                table: "Colaborador",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_PropriedadeRural_EnderecoId",
                table: "PropriedadeRural",
                column: "EnderecoId");

            migrationBuilder.CreateIndex(
                name: "IX_Documento_SindicatoId",
                table: "Documento",
                column: "SindicatoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Colaborador_Enderecos_EnderecoId",
                table: "Colaborador",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Colaborador_Sindicato_SindicatoId",
                table: "Colaborador",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Documento_Sindicato_SindicatoId",
                table: "Documento",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PropriedadeRural_Enderecos_EnderecoId",
                table: "PropriedadeRural",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Colaborador_Enderecos_EnderecoId",
                table: "Colaborador");

            migrationBuilder.DropForeignKey(
                name: "FK_Colaborador_Sindicato_SindicatoId",
                table: "Colaborador");

            migrationBuilder.DropForeignKey(
                name: "FK_Documento_Sindicato_SindicatoId",
                table: "Documento");

            migrationBuilder.DropForeignKey(
                name: "FK_PropriedadeRural_Enderecos_EnderecoId",
                table: "PropriedadeRural");

            migrationBuilder.DropIndex(
                name: "IX_PropriedadeRural_EnderecoId",
                table: "PropriedadeRural");

            migrationBuilder.DropIndex(
                name: "IX_Documento_SindicatoId",
                table: "Documento");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Colaborador",
                table: "Colaborador");

            migrationBuilder.DropColumn(
                name: "EnderecoId",
                table: "PropriedadeRural");

            migrationBuilder.DropColumn(
                name: "SindicatoId",
                table: "Documento");

            migrationBuilder.RenameTable(
                name: "Colaborador",
                newName: "Colaboradore");

            migrationBuilder.RenameIndex(
                name: "IX_Colaborador_SindicatoId",
                table: "Colaboradore",
                newName: "IX_Colaboradore_SindicatoId");

            migrationBuilder.RenameIndex(
                name: "IX_Colaborador_RG",
                table: "Colaboradore",
                newName: "IX_Colaboradore_RG");

            migrationBuilder.RenameIndex(
                name: "IX_Colaborador_Nome",
                table: "Colaboradore",
                newName: "IX_Colaboradore_Nome");

            migrationBuilder.RenameIndex(
                name: "IX_Colaborador_Funcao",
                table: "Colaboradore",
                newName: "IX_Colaboradore_Funcao");

            migrationBuilder.RenameIndex(
                name: "IX_Colaborador_EnderecoId",
                table: "Colaboradore",
                newName: "IX_Colaboradore_EnderecoId");

            migrationBuilder.RenameIndex(
                name: "IX_Colaborador_CPF",
                table: "Colaboradore",
                newName: "IX_Colaboradore_CPF");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Colaboradore",
                table: "Colaboradore",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Colaboradore_Enderecos_EnderecoId",
                table: "Colaboradore",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Colaboradore_Sindicato_SindicatoId",
                table: "Colaboradore",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
