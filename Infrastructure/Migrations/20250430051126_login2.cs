using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class login2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CategoriaArquivos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriaArquivos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CentrosCusto",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CentrosCusto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataProtectionKeys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FriendlyName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Xml = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataProtectionKeys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Enderecos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Logradouro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Complemento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bairro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cep = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cidade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enderecos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoginAttempts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AttemptTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Succeeded = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginAttempts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Produto",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    InformacaoAdicional = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Arquivo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CategoriaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataEnvio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CadastradoPor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CaminhoArquivo = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Arquivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Arquivo_CategoriaArquivos_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "CategoriaArquivos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Fornecedor",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Segmento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EnderecoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fornecedor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fornecedor_Enderecos_EnderecoId",
                        column: x => x.EnderecoId,
                        principalTable: "Enderecos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NomeCompleto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SindicatoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TipoUsuario = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LoginAudit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Success = table.Column<bool>(type: "bit", nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginAudit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoginAudit_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Associado",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroFiliacao = table.Column<int>(type: "int", nullable: false),
                    DataFiliação = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Foto = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Genero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Cpf = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: false),
                    Rg = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OrgaoExpedidor = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nacionalidade = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Naturalidade = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EstadoCivil = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NomeMae = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FiliacaoPaterna = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FiliacaoMaterna = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Profissao = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    JaParticipouCapacitacoes = table.Column<bool>(type: "bit", nullable: false),
                    QuaisCapacitacoes = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DesejaReceberEmail = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SindicatoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnderecoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Associado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Associado_Enderecos_EnderecoId",
                        column: x => x.EnderecoId,
                        principalTable: "Enderecos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Dependente",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RelacaoParental = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrabalhaNaPropriedade = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    AssociadoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dependente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dependente_Associado_AssociadoId",
                        column: x => x.AssociadoId,
                        principalTable: "Associado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PropriedadeRural",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomePropriedade = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    QuantidadeHectares = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Municipio = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ccir = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Matricula = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Comarca = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NumeroIncra = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PossuiFuncionarios = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    AssociadoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropriedadeRural", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropriedadeRural_Associado_AssociadoId",
                        column: x => x.AssociadoId,
                        principalTable: "Associado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProdutosCultivados",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropriedadeRuralId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProdutoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuantidadeDeHectares = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProdutosCultivados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProdutosCultivados_Produto_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProdutosCultivados_PropriedadeRural_PropriedadeRuralId",
                        column: x => x.PropriedadeRuralId,
                        principalTable: "PropriedadeRural",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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
                });

            migrationBuilder.CreateTable(
                name: "Chapa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomeChapa = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DataEleicao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataPosse = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InicioMandato = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FimMandato = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SindicatoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chapa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Integrante",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Cargo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CPF = table.Column<string>(type: "nchar(14)", fixedLength: true, maxLength: 14, nullable: false),
                    InscricaoEstadual = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ChapaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Integrante", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Integrante_Chapa_ChapaId",
                        column: x => x.ChapaId,
                        principalTable: "Chapa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sindicato",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CNPJ = table.Column<string>(type: "nvarchar(18)", maxLength: 18, nullable: false),
                    EnderecoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DataFundacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataFiliacaoFederacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataRegistroMTE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NumeroRegistroMTE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DataRegistroCartorio = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExtensaoBase = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ChapaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sindicato", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sindicato_Chapa_ChapaId",
                        column: x => x.ChapaId,
                        principalTable: "Chapa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sindicato_Enderecos_EnderecoId",
                        column: x => x.EnderecoId,
                        principalTable: "Enderecos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Colaboradore",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Foto = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Funcao = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DataAdmissao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CPF = table.Column<string>(type: "nchar(14)", fixedLength: true, maxLength: 14, nullable: false),
                    RG = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OrgaoEmissor = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Profissao = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Naturalidade = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EnderecoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SindicatoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Colaboradore", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Colaboradore_Enderecos_EnderecoId",
                        column: x => x.EnderecoId,
                        principalTable: "Enderecos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Colaboradore_Sindicato_SindicatoId",
                        column: x => x.SindicatoId,
                        principalTable: "Sindicato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContasBancarias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomeConta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TipoConta = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Banco = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Agencia = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    NumeroConta = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SindicatoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContasBancarias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContasBancarias_Sindicato_SindicatoId",
                        column: x => x.SindicatoId,
                        principalTable: "Sindicato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Contato",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Valor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IntegranteId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SindicatoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contato", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contato_Fornecedor_Id",
                        column: x => x.Id,
                        principalTable: "Fornecedor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Contato_Integrante_IntegranteId",
                        column: x => x.IntegranteId,
                        principalTable: "Integrante",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contato_Sindicato_SindicatoId",
                        column: x => x.SindicatoId,
                        principalTable: "Sindicato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Evento",
                columns: table => new
                {
                    CodigoEvento = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomeEvento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoEvento = table.Column<int>(type: "int", nullable: false),
                    DataInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataFim = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LocalRealizacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Responsavel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SindicatoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evento", x => x.CodigoEvento);
                    table.ForeignKey(
                        name: "FK_Evento_Sindicato_SindicatoId",
                        column: x => x.SindicatoId,
                        principalTable: "Sindicato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Transacao",
                columns: table => new
                {
                    CodigoTransacao = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroDocumento = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FormaPagamento = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DataPagamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CodigoSindicato = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ParteRelacionada = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CentroCustoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DestinoRecurso = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EventoCodigoEvento = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transacao", x => x.CodigoTransacao);
                    table.ForeignKey(
                        name: "FK_Transacao_CentrosCusto_CentroCustoId",
                        column: x => x.CentroCustoId,
                        principalTable: "CentrosCusto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transacao_Evento_EventoCodigoEvento",
                        column: x => x.EventoCodigoEvento,
                        principalTable: "Evento",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Transacao_Sindicato_CodigoSindicato",
                        column: x => x.CodigoSindicato,
                        principalTable: "Sindicato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Arquivo_CategoriaId",
                table: "Arquivo",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_NomeCompleto",
                table: "AspNetUsers",
                column: "NomeCompleto");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_SindicatoId",
                table: "AspNetUsers",
                column: "SindicatoId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TipoUsuario",
                table: "AspNetUsers",
                column: "TipoUsuario");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Associado_Cpf",
                table: "Associado",
                column: "Cpf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Associado_EnderecoId",
                table: "Associado",
                column: "EnderecoId");

            migrationBuilder.CreateIndex(
                name: "IX_Associado_Nome",
                table: "Associado",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_Associado_NumeroFiliacao",
                table: "Associado",
                column: "NumeroFiliacao",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Associado_Rg",
                table: "Associado",
                column: "Rg",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Associado_SindicatoId",
                table: "Associado",
                column: "SindicatoId");

            migrationBuilder.CreateIndex(
                name: "IX_AssociadoContato_ContatosId",
                table: "AssociadoContato",
                column: "ContatosId");

            migrationBuilder.CreateIndex(
                name: "IX_CentrosCusto_Nome",
                table: "CentrosCusto",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Chapa_DataEleicao",
                table: "Chapa",
                column: "DataEleicao");

            migrationBuilder.CreateIndex(
                name: "IX_Chapa_NomeChapa_SindicatoId",
                table: "Chapa",
                columns: new[] { "NomeChapa", "SindicatoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Chapa_SindicatoId",
                table: "Chapa",
                column: "SindicatoId");

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradore_CPF",
                table: "Colaboradore",
                column: "CPF",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradore_EnderecoId",
                table: "Colaboradore",
                column: "EnderecoId");

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradore_Funcao",
                table: "Colaboradore",
                column: "Funcao");

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradore_Nome",
                table: "Colaboradore",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradore_RG",
                table: "Colaboradore",
                column: "RG",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradore_SindicatoId",
                table: "Colaboradore",
                column: "SindicatoId");

            migrationBuilder.CreateIndex(
                name: "IX_ContasBancarias_Banco_Agencia_NumeroConta",
                table: "ContasBancarias",
                columns: new[] { "Banco", "Agencia", "NumeroConta" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContasBancarias_NomeConta",
                table: "ContasBancarias",
                column: "NomeConta");

            migrationBuilder.CreateIndex(
                name: "IX_ContasBancarias_SindicatoId",
                table: "ContasBancarias",
                column: "SindicatoId");

            migrationBuilder.CreateIndex(
                name: "IX_ContasBancarias_TipoConta",
                table: "ContasBancarias",
                column: "TipoConta");

            migrationBuilder.CreateIndex(
                name: "IX_Contato_IntegranteId",
                table: "Contato",
                column: "IntegranteId");

            migrationBuilder.CreateIndex(
                name: "IX_Contato_SindicatoId",
                table: "Contato",
                column: "SindicatoId");

            migrationBuilder.CreateIndex(
                name: "IX_Contato_Tipo",
                table: "Contato",
                column: "Tipo");

            migrationBuilder.CreateIndex(
                name: "IX_Contato_Valor",
                table: "Contato",
                column: "Valor");

            migrationBuilder.CreateIndex(
                name: "IX_Dependente_AssociadoId",
                table: "Dependente",
                column: "AssociadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Dependente_Nome",
                table: "Dependente",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_Dependente_RelacaoParental",
                table: "Dependente",
                column: "RelacaoParental");

            migrationBuilder.CreateIndex(
                name: "IX_Evento_SindicatoId",
                table: "Evento",
                column: "SindicatoId");

            migrationBuilder.CreateIndex(
                name: "IX_Fornecedor_EnderecoId",
                table: "Fornecedor",
                column: "EnderecoId");

            migrationBuilder.CreateIndex(
                name: "IX_Fornecedor_Nome",
                table: "Fornecedor",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_Fornecedor_Segmento",
                table: "Fornecedor",
                column: "Segmento");

            migrationBuilder.CreateIndex(
                name: "IX_Integrante_Cargo",
                table: "Integrante",
                column: "Cargo");

            migrationBuilder.CreateIndex(
                name: "IX_Integrante_ChapaId",
                table: "Integrante",
                column: "ChapaId");

            migrationBuilder.CreateIndex(
                name: "IX_Integrante_CPF",
                table: "Integrante",
                column: "CPF",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Integrante_Nome",
                table: "Integrante",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_LoginAudit_UserId",
                table: "LoginAudit",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProdutosCultivados_ProdutoId",
                table: "ProdutosCultivados",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_ProdutosCultivados_PropriedadeRuralId_ProdutoId",
                table: "ProdutosCultivados",
                columns: new[] { "PropriedadeRuralId", "ProdutoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PropriedadeRural_AssociadoId",
                table: "PropriedadeRural",
                column: "AssociadoId");

            migrationBuilder.CreateIndex(
                name: "IX_PropriedadeRural_Ccir",
                table: "PropriedadeRural",
                column: "Ccir");

            migrationBuilder.CreateIndex(
                name: "IX_PropriedadeRural_Municipio",
                table: "PropriedadeRural",
                column: "Municipio");

            migrationBuilder.CreateIndex(
                name: "IX_PropriedadeRural_NomePropriedade",
                table: "PropriedadeRural",
                column: "NomePropriedade");

            migrationBuilder.CreateIndex(
                name: "IX_PropriedadeRural_NumeroIncra",
                table: "PropriedadeRural",
                column: "NumeroIncra");

            migrationBuilder.CreateIndex(
                name: "IX_Sindicato_ChapaId",
                table: "Sindicato",
                column: "ChapaId");

            migrationBuilder.CreateIndex(
                name: "IX_Sindicato_DataFundacao",
                table: "Sindicato",
                column: "DataFundacao");

            migrationBuilder.CreateIndex(
                name: "IX_Sindicato_EnderecoId",
                table: "Sindicato",
                column: "EnderecoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sindicato_Nome",
                table: "Sindicato",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sindicato_NumeroRegistroMTE",
                table: "Sindicato",
                column: "NumeroRegistroMTE");

            migrationBuilder.CreateIndex(
                name: "IX_Transacao_CentroCustoId",
                table: "Transacao",
                column: "CentroCustoId");

            migrationBuilder.CreateIndex(
                name: "IX_Transacao_CodigoSindicato",
                table: "Transacao",
                column: "CodigoSindicato");

            migrationBuilder.CreateIndex(
                name: "IX_Transacao_DataPagamento",
                table: "Transacao",
                column: "DataPagamento");

            migrationBuilder.CreateIndex(
                name: "IX_Transacao_EventoCodigoEvento",
                table: "Transacao",
                column: "EventoCodigoEvento");

            migrationBuilder.CreateIndex(
                name: "IX_Transacao_NumeroDocumento",
                table: "Transacao",
                column: "NumeroDocumento");

            migrationBuilder.CreateIndex(
                name: "IX_Transacao_Tipo",
                table: "Transacao",
                column: "Tipo");

            migrationBuilder.CreateIndex(
                name: "IX_Transacao_Valor",
                table: "Transacao",
                column: "Valor");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Sindicato_SindicatoId",
                table: "AspNetUsers",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Associado_Sindicato_SindicatoId",
                table: "Associado",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssociadoContato_Contato_ContatosId",
                table: "AssociadoContato",
                column: "ContatosId",
                principalTable: "Contato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Chapa_Sindicato_SindicatoId",
                table: "Chapa",
                column: "SindicatoId",
                principalTable: "Sindicato",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Chapa_Sindicato_SindicatoId",
                table: "Chapa");

            migrationBuilder.DropTable(
                name: "Arquivo");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AssociadoContato");

            migrationBuilder.DropTable(
                name: "Colaboradore");

            migrationBuilder.DropTable(
                name: "ContasBancarias");

            migrationBuilder.DropTable(
                name: "DataProtectionKeys");

            migrationBuilder.DropTable(
                name: "Dependente");

            migrationBuilder.DropTable(
                name: "LoginAttempts");

            migrationBuilder.DropTable(
                name: "LoginAudit");

            migrationBuilder.DropTable(
                name: "ProdutosCultivados");

            migrationBuilder.DropTable(
                name: "Transacao");

            migrationBuilder.DropTable(
                name: "CategoriaArquivos");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Contato");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Produto");

            migrationBuilder.DropTable(
                name: "PropriedadeRural");

            migrationBuilder.DropTable(
                name: "CentrosCusto");

            migrationBuilder.DropTable(
                name: "Evento");

            migrationBuilder.DropTable(
                name: "Fornecedor");

            migrationBuilder.DropTable(
                name: "Integrante");

            migrationBuilder.DropTable(
                name: "Associado");

            migrationBuilder.DropTable(
                name: "Sindicato");

            migrationBuilder.DropTable(
                name: "Chapa");

            migrationBuilder.DropTable(
                name: "Enderecos");
        }
    }
}
