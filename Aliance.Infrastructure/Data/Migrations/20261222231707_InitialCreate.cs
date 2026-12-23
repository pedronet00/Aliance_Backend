using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aliance.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cargos_eclesiasticos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    nome = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ordem = table.Column<int>(type: "int", nullable: false),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cargos_eclesiasticos", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ebd_periodos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    titulo = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    revista = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tema = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    fim = table.Column<DateOnly>(type: "date", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ebd_periodos", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "emails_enviados",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    categoria = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    para = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    assunto = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    referencia_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    sucesso = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    provedor_id = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    erro = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    enviado_em = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_emails_enviados", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "igrejas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nome_curto = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cnpj = table.Column<string>(type: "varchar(18)", maxLength: 18, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    telefone = table.Column<string>(type: "varchar(11)", maxLength: 11, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_logradouro = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_numero = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_complemento = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_bairro = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_cidade = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_estado = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_cep = table.Column<string>(type: "varchar(9)", maxLength: 9, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    logo_url = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ativa = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_igrejas", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "musicas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    titulo = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    artista = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tom_original = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    bpm = table.Column<int>(type: "int", nullable: true),
                    link_video = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    link_audio = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    link_cifra = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    letra = table.Column<string>(type: "text", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cifra = table.Column<string>(type: "text", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tags = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ativa = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_musicas", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    normalized_name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    concurrency_stamp = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_roles", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tipos_culto",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    nome = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cor = table.Column<string>(type: "varchar(7)", maxLength: 7, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tipos_culto", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    nome = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    congregacao_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    membro_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ultimo_acesso = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    user_name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    normalized_user_name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    normalized_email = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email_confirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    password_hash = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    security_stamp = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    concurrency_stamp = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    phone_number = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    phone_number_confirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    two_factor_enabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    lockout_end = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    lockout_enabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    access_failed_count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ebd_licoes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    periodo_ebd_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    numero = table.Column<int>(type: "int", nullable: false),
                    titulo = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data = table.Column<DateOnly>(type: "date", nullable: true),
                    texto_aureo = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ebd_licoes", x => x.id);
                    table.ForeignKey(
                        name: "fk_ebd_licoes_periodos_ebd_periodo_ebd_id",
                        column: x => x.periodo_ebd_id,
                        principalTable: "ebd_periodos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "role_claims",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    role_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    claim_type = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    claim_value = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_role_claims", x => x.id);
                    table.ForeignKey(
                        name: "fk_role_claims_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    user_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    token_hash = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    criado_em = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    expira_em = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    revogado_em = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    igreja_selecionada_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refresh_tokens", x => x.id);
                    table.ForeignKey(
                        name: "fk_refresh_tokens_asp_net_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "user_claims",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    user_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    claim_type = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    claim_value = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_claims", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_claims_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "user_logins",
                columns: table => new
                {
                    login_provider = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    provider_key = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    provider_display_name = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    user_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_logins", x => new { x.login_provider, x.provider_key });
                    table.ForeignKey(
                        name: "fk_user_logins_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    role_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
                    table.ForeignKey(
                        name: "fk_user_roles_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_user_roles_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "user_tokens",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    login_provider = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    value = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_tokens", x => new { x.user_id, x.login_provider, x.name });
                    table.ForeignKey(
                        name: "fk_user_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "congregacoes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    nome = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    eh_sede = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    endereco_logradouro = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_numero = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_complemento = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_bairro = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_cidade = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_estado = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_cep = table.Column<string>(type: "varchar(9)", maxLength: 9, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    telefone = table.Column<string>(type: "varchar(11)", maxLength: 11, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_fundacao = table.Column<DateOnly>(type: "date", nullable: true),
                    dirigente_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    ativa = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_congregacoes", x => x.id);
                    table.ForeignKey(
                        name: "fk_congregacoes_igrejas_igreja_id",
                        column: x => x.igreja_id,
                        principalTable: "igrejas",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "locais",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    congregacao_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    nome = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tipo = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    capacidade = table.Column<int>(type: "int", nullable: true),
                    endereco_logradouro = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_numero = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_complemento = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_bairro = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_cidade = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_estado = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_cep = table.Column<string>(type: "varchar(9)", maxLength: 9, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    observacoes = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_locais", x => x.id);
                    table.ForeignKey(
                        name: "fk_locais_congregacoes_congregacao_id",
                        column: x => x.congregacao_id,
                        principalTable: "congregacoes",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "membros",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    congregacao_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    sexo = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_nascimento = table.Column<DateOnly>(type: "date", nullable: true),
                    estado_civil = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cpf = table.Column<string>(type: "varchar(14)", maxLength: 14, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    rg = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    telefone = table.Column<string>(type: "varchar(11)", maxLength: 11, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_logradouro = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_numero = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_complemento = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_bairro = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_cidade = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_estado = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    endereco_cep = table.Column<string>(type: "varchar(9)", maxLength: 9, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    profissao = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    naturalidade = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    observacoes = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    situacao = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_conversao = table.Column<DateOnly>(type: "date", nullable: true),
                    data_batismo = table.Column<DateOnly>(type: "date", nullable: true),
                    data_admissao = table.Column<DateOnly>(type: "date", nullable: true),
                    forma_admissao = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    igreja_origem = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cargo_eclesiastico_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    dizimista = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    valor_referencia_dizimo = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_membros", x => x.id);
                    table.ForeignKey(
                        name: "fk_membros_cargos_eclesiasticos_cargo_eclesiastico_id",
                        column: x => x.cargo_eclesiastico_id,
                        principalTable: "cargos_eclesiasticos",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_membros_congregacoes_congregacao_id",
                        column: x => x.congregacao_id,
                        principalTable: "congregacoes",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ministerios",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    congregacao_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    descricao = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    eh_louvor = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ministerios", x => x.id);
                    table.ForeignKey(
                        name: "fk_ministerios_congregacoes_congregacao_id",
                        column: x => x.congregacao_id,
                        principalTable: "congregacoes",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ebd_classes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    congregacao_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    idade_minima = table.Column<int>(type: "int", nullable: true),
                    idade_maxima = table.Column<int>(type: "int", nullable: true),
                    local_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    ativa = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ebd_classes", x => x.id);
                    table.ForeignKey(
                        name: "fk_ebd_classes_congregacoes_congregacao_id",
                        column: x => x.congregacao_id,
                        principalTable: "congregacoes",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_ebd_classes_locais_local_id",
                        column: x => x.local_id,
                        principalTable: "locais",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "programacoes_culto",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    congregacao_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    tipo_culto_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    local_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    dia_semana = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    hora_inicio = table.Column<TimeOnly>(type: "time(6)", nullable: false),
                    duracao_minutos = table.Column<int>(type: "int", nullable: false),
                    titulo = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ativa = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_programacoes_culto", x => x.id);
                    table.ForeignKey(
                        name: "fk_programacoes_culto_congregacoes_congregacao_id",
                        column: x => x.congregacao_id,
                        principalTable: "congregacoes",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_programacoes_culto_locais_local_id",
                        column: x => x.local_id,
                        principalTable: "locais",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_programacoes_culto_tipos_culto_tipo_culto_id",
                        column: x => x.tipo_culto_id,
                        principalTable: "tipos_culto",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "indisponibilidades",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    membro_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    fim = table.Column<DateOnly>(type: "date", nullable: false),
                    motivo = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_indisponibilidades", x => x.id);
                    table.ForeignKey(
                        name: "fk_indisponibilidades_membros_membro_id",
                        column: x => x.membro_id,
                        principalTable: "membros",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "membros_historico",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    membro_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    tipo = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data = table.Column<DateOnly>(type: "date", nullable: false),
                    descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_membros_historico", x => x.id);
                    table.ForeignKey(
                        name: "fk_membros_historico_membros_membro_id",
                        column: x => x.membro_id,
                        principalTable: "membros",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "vinculos_familiares",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    membro_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    parente_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    parentesco = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vinculos_familiares", x => x.id);
                    table.ForeignKey(
                        name: "fk_vinculos_familiares_membros_membro_id",
                        column: x => x.membro_id,
                        principalTable: "membros",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_vinculos_familiares_membros_parente_id",
                        column: x => x.parente_id,
                        principalTable: "membros",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ministerios_funcoes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ministerio_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    nome = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ativa = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ministerios_funcoes", x => x.id);
                    table.ForeignKey(
                        name: "fk_ministerios_funcoes_ministerios_ministerio_id",
                        column: x => x.ministerio_id,
                        principalTable: "ministerios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ministerios_integrantes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ministerio_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    membro_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    eh_lider = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_entrada = table.Column<DateOnly>(type: "date", nullable: false),
                    data_saida = table.Column<DateOnly>(type: "date", nullable: true),
                    ativo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ministerios_integrantes", x => x.id);
                    table.ForeignKey(
                        name: "fk_ministerios_integrantes_membros_membro_id",
                        column: x => x.membro_id,
                        principalTable: "membros",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_ministerios_integrantes_ministerios_ministerio_id",
                        column: x => x.ministerio_id,
                        principalTable: "ministerios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ebd_aulas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    classe_ebd_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    data = table.Column<DateOnly>(type: "date", nullable: false),
                    licao_ebd_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    professor_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    visitantes = table.Column<int>(type: "int", nullable: false),
                    oferta = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    observacoes = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ebd_aulas", x => x.id);
                    table.ForeignKey(
                        name: "fk_ebd_aulas_classes_ebd_classe_ebd_id",
                        column: x => x.classe_ebd_id,
                        principalTable: "ebd_classes",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_ebd_aulas_licoes_ebd_licao_ebd_id",
                        column: x => x.licao_ebd_id,
                        principalTable: "ebd_licoes",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_ebd_aulas_membros_professor_id",
                        column: x => x.professor_id,
                        principalTable: "membros",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ebd_classes_professores",
                columns: table => new
                {
                    classe_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    membro_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ebd_classes_professores", x => new { x.classe_id, x.membro_id });
                    table.ForeignKey(
                        name: "fk_ebd_classes_professores_ebd_classes_classe_id",
                        column: x => x.classe_id,
                        principalTable: "ebd_classes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_ebd_classes_professores_membros_membro_id",
                        column: x => x.membro_id,
                        principalTable: "membros",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ebd_matriculas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    classe_ebd_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    membro_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    data_matricula = table.Column<DateOnly>(type: "date", nullable: false),
                    data_saida = table.Column<DateOnly>(type: "date", nullable: true),
                    ativa = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ebd_matriculas", x => x.id);
                    table.ForeignKey(
                        name: "fk_ebd_matriculas_ebd_classes_classe_ebd_id",
                        column: x => x.classe_ebd_id,
                        principalTable: "ebd_classes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_ebd_matriculas_membros_membro_id",
                        column: x => x.membro_id,
                        principalTable: "membros",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cultos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    congregacao_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    tipo_culto_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    local_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    programacao_culto_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    titulo = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tema = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    texto_base = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    inicio = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    fim = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    pregador_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    pregador_convidado = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    dirigente_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    status = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    motivo_cancelamento = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    publico_adultos = table.Column<int>(type: "int", nullable: true),
                    publico_criancas = table.Column<int>(type: "int", nullable: true),
                    decisoes = table.Column<int>(type: "int", nullable: true),
                    observacoes = table.Column<string>(type: "varchar(4000)", maxLength: 4000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cultos", x => x.id);
                    table.ForeignKey(
                        name: "fk_cultos_congregacoes_congregacao_id",
                        column: x => x.congregacao_id,
                        principalTable: "congregacoes",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_cultos_locais_local_id",
                        column: x => x.local_id,
                        principalTable: "locais",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_cultos_membros_dirigente_id",
                        column: x => x.dirigente_id,
                        principalTable: "membros",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_cultos_membros_pregador_id",
                        column: x => x.pregador_id,
                        principalTable: "membros",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_cultos_programacoes_culto_programacao_culto_id",
                        column: x => x.programacao_culto_id,
                        principalTable: "programacoes_culto",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_cultos_tipos_culto_tipo_culto_id",
                        column: x => x.tipo_culto_id,
                        principalTable: "tipos_culto",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ministerios_integrantes_funcoes",
                columns: table => new
                {
                    funcao_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    integrante_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ministerios_integrantes_funcoes", x => new { x.funcao_id, x.integrante_id });
                    table.ForeignKey(
                        name: "fk_ministerios_integrantes_funcoes_ministerios_funcoes_funcao_id",
                        column: x => x.funcao_id,
                        principalTable: "ministerios_funcoes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_ministerios_integrantes_funcoes_ministerios_integrantes_inte",
                        column: x => x.integrante_id,
                        principalTable: "ministerios_integrantes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ebd_presencas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    aula_ebd_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    membro_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    presente = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    trouxe_biblia = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    trouxe_revista = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ebd_presencas", x => x.id);
                    table.ForeignKey(
                        name: "fk_ebd_presencas_ebd_aulas_aula_ebd_id",
                        column: x => x.aula_ebd_id,
                        principalTable: "ebd_aulas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_ebd_presencas_membros_membro_id",
                        column: x => x.membro_id,
                        principalTable: "membros",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "contribuicoes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    numero = table.Column<int>(type: "int", nullable: false),
                    congregacao_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    membro_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    nome_contribuinte = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tipo = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    valor = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    data = table.Column<DateOnly>(type: "date", nullable: false),
                    competencia = table.Column<DateOnly>(type: "date", nullable: true),
                    forma_pagamento = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    culto_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    descricao = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    estornada_em = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    motivo_estorno = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contribuicoes", x => x.id);
                    table.ForeignKey(
                        name: "fk_contribuicoes_congregacoes_congregacao_id",
                        column: x => x.congregacao_id,
                        principalTable: "congregacoes",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_contribuicoes_cultos_culto_id",
                        column: x => x.culto_id,
                        principalTable: "cultos",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_contribuicoes_membros_membro_id",
                        column: x => x.membro_id,
                        principalTable: "membros",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cultos_musicas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    culto_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    musica_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ordem = table.Column<int>(type: "int", nullable: false),
                    tom = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ministrante_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    observacao = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cultos_musicas", x => x.id);
                    table.ForeignKey(
                        name: "fk_cultos_musicas_cultos_culto_id",
                        column: x => x.culto_id,
                        principalTable: "cultos",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_cultos_musicas_membros_ministrante_id",
                        column: x => x.ministrante_id,
                        principalTable: "membros",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_cultos_musicas_musicas_musica_id",
                        column: x => x.musica_id,
                        principalTable: "musicas",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cultos_visitantes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    culto_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    telefone = table.Column<string>(type: "varchar(11)", maxLength: 11, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    como_conheceu = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    observacao = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    membro_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cultos_visitantes", x => x.id);
                    table.ForeignKey(
                        name: "fk_cultos_visitantes_cultos_culto_id",
                        column: x => x.culto_id,
                        principalTable: "cultos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cultos_visitantes_membros_membro_id",
                        column: x => x.membro_id,
                        principalTable: "membros",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "escalas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ministerio_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    culto_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    inicio = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    titulo = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    observacoes = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    publicada_em = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_escalas", x => x.id);
                    table.ForeignKey(
                        name: "fk_escalas_cultos_culto_id",
                        column: x => x.culto_id,
                        principalTable: "cultos",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_escalas_ministerios_ministerio_id",
                        column: x => x.ministerio_id,
                        principalTable: "ministerios",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "escalas_itens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    escala_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    membro_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    funcao_ministerio_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    confirmacao = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    respondido_em = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    motivo_recusa = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    token = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    notificado_em = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    lembrete_enviado_em = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    data_criacao = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    data_alteracao = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    id_usuario_criacao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    id_usuario_alteracao = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    igreja_id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_escalas_itens", x => x.id);
                    table.ForeignKey(
                        name: "fk_escalas_itens_escalas_escala_id",
                        column: x => x.escala_id,
                        principalTable: "escalas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_escalas_itens_funcoes_ministerio_funcao_ministerio_id",
                        column: x => x.funcao_ministerio_id,
                        principalTable: "ministerios_funcoes",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_escalas_itens_membros_membro_id",
                        column: x => x.membro_id,
                        principalTable: "membros",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_cargos_eclesiasticos_igreja_id",
                table: "cargos_eclesiasticos",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_cargos_eclesiasticos_igreja_id_nome",
                table: "cargos_eclesiasticos",
                columns: new[] { "igreja_id", "nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_congregacoes_dirigente_id",
                table: "congregacoes",
                column: "dirigente_id");

            migrationBuilder.CreateIndex(
                name: "ix_congregacoes_igreja_id",
                table: "congregacoes",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_congregacoes_igreja_id_nome",
                table: "congregacoes",
                columns: new[] { "igreja_id", "nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_contribuicoes_congregacao_id",
                table: "contribuicoes",
                column: "congregacao_id");

            migrationBuilder.CreateIndex(
                name: "ix_contribuicoes_culto_id",
                table: "contribuicoes",
                column: "culto_id");

            migrationBuilder.CreateIndex(
                name: "ix_contribuicoes_igreja_id",
                table: "contribuicoes",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_contribuicoes_igreja_id_data",
                table: "contribuicoes",
                columns: new[] { "igreja_id", "data" });

            migrationBuilder.CreateIndex(
                name: "ix_contribuicoes_igreja_id_numero",
                table: "contribuicoes",
                columns: new[] { "igreja_id", "numero" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_contribuicoes_membro_id_competencia",
                table: "contribuicoes",
                columns: new[] { "membro_id", "competencia" });

            migrationBuilder.CreateIndex(
                name: "ix_cultos_congregacao_id",
                table: "cultos",
                column: "congregacao_id");

            migrationBuilder.CreateIndex(
                name: "ix_cultos_dirigente_id",
                table: "cultos",
                column: "dirigente_id");

            migrationBuilder.CreateIndex(
                name: "ix_cultos_igreja_id",
                table: "cultos",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_cultos_igreja_id_inicio",
                table: "cultos",
                columns: new[] { "igreja_id", "inicio" });

            migrationBuilder.CreateIndex(
                name: "ix_cultos_local_id_inicio",
                table: "cultos",
                columns: new[] { "local_id", "inicio" });

            migrationBuilder.CreateIndex(
                name: "ix_cultos_pregador_id",
                table: "cultos",
                column: "pregador_id");

            migrationBuilder.CreateIndex(
                name: "ix_cultos_programacao_culto_id_inicio",
                table: "cultos",
                columns: new[] { "programacao_culto_id", "inicio" });

            migrationBuilder.CreateIndex(
                name: "ix_cultos_tipo_culto_id",
                table: "cultos",
                column: "tipo_culto_id");

            migrationBuilder.CreateIndex(
                name: "ix_cultos_musicas_culto_id_ordem",
                table: "cultos_musicas",
                columns: new[] { "culto_id", "ordem" });

            migrationBuilder.CreateIndex(
                name: "ix_cultos_musicas_igreja_id",
                table: "cultos_musicas",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_cultos_musicas_ministrante_id",
                table: "cultos_musicas",
                column: "ministrante_id");

            migrationBuilder.CreateIndex(
                name: "ix_cultos_musicas_musica_id",
                table: "cultos_musicas",
                column: "musica_id");

            migrationBuilder.CreateIndex(
                name: "ix_cultos_visitantes_culto_id",
                table: "cultos_visitantes",
                column: "culto_id");

            migrationBuilder.CreateIndex(
                name: "ix_cultos_visitantes_igreja_id",
                table: "cultos_visitantes",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_cultos_visitantes_membro_id",
                table: "cultos_visitantes",
                column: "membro_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_aulas_classe_ebd_id_data",
                table: "ebd_aulas",
                columns: new[] { "classe_ebd_id", "data" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ebd_aulas_igreja_id",
                table: "ebd_aulas",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_aulas_licao_ebd_id",
                table: "ebd_aulas",
                column: "licao_ebd_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_aulas_professor_id",
                table: "ebd_aulas",
                column: "professor_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_classes_congregacao_id_nome",
                table: "ebd_classes",
                columns: new[] { "congregacao_id", "nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ebd_classes_igreja_id",
                table: "ebd_classes",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_classes_local_id",
                table: "ebd_classes",
                column: "local_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_classes_professores_membro_id",
                table: "ebd_classes_professores",
                column: "membro_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_licoes_igreja_id",
                table: "ebd_licoes",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_licoes_periodo_ebd_id_numero",
                table: "ebd_licoes",
                columns: new[] { "periodo_ebd_id", "numero" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ebd_matriculas_classe_ebd_id_membro_id",
                table: "ebd_matriculas",
                columns: new[] { "classe_ebd_id", "membro_id" });

            migrationBuilder.CreateIndex(
                name: "ix_ebd_matriculas_igreja_id",
                table: "ebd_matriculas",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_matriculas_membro_id",
                table: "ebd_matriculas",
                column: "membro_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_periodos_igreja_id",
                table: "ebd_periodos",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_presencas_aula_ebd_id_membro_id",
                table: "ebd_presencas",
                columns: new[] { "aula_ebd_id", "membro_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ebd_presencas_igreja_id",
                table: "ebd_presencas",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_ebd_presencas_membro_id",
                table: "ebd_presencas",
                column: "membro_id");

            migrationBuilder.CreateIndex(
                name: "ix_emails_enviados_categoria_referencia_id",
                table: "emails_enviados",
                columns: new[] { "categoria", "referencia_id" });

            migrationBuilder.CreateIndex(
                name: "ix_emails_enviados_igreja_id_enviado_em",
                table: "emails_enviados",
                columns: new[] { "igreja_id", "enviado_em" });

            migrationBuilder.CreateIndex(
                name: "ix_escalas_culto_id",
                table: "escalas",
                column: "culto_id");

            migrationBuilder.CreateIndex(
                name: "ix_escalas_igreja_id",
                table: "escalas",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_escalas_igreja_id_inicio",
                table: "escalas",
                columns: new[] { "igreja_id", "inicio" });

            migrationBuilder.CreateIndex(
                name: "ix_escalas_ministerio_id_culto_id",
                table: "escalas",
                columns: new[] { "ministerio_id", "culto_id" });

            migrationBuilder.CreateIndex(
                name: "ix_escalas_itens_escala_id",
                table: "escalas_itens",
                column: "escala_id");

            migrationBuilder.CreateIndex(
                name: "ix_escalas_itens_funcao_ministerio_id",
                table: "escalas_itens",
                column: "funcao_ministerio_id");

            migrationBuilder.CreateIndex(
                name: "ix_escalas_itens_igreja_id",
                table: "escalas_itens",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_escalas_itens_membro_id_escala_id",
                table: "escalas_itens",
                columns: new[] { "membro_id", "escala_id" });

            migrationBuilder.CreateIndex(
                name: "ix_escalas_itens_token",
                table: "escalas_itens",
                column: "token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_igrejas_cnpj",
                table: "igrejas",
                column: "cnpj",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_indisponibilidades_igreja_id",
                table: "indisponibilidades",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_indisponibilidades_membro_id_inicio_fim",
                table: "indisponibilidades",
                columns: new[] { "membro_id", "inicio", "fim" });

            migrationBuilder.CreateIndex(
                name: "ix_locais_congregacao_id_nome",
                table: "locais",
                columns: new[] { "congregacao_id", "nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_locais_igreja_id",
                table: "locais",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_membros_cargo_eclesiastico_id",
                table: "membros",
                column: "cargo_eclesiastico_id");

            migrationBuilder.CreateIndex(
                name: "ix_membros_congregacao_id",
                table: "membros",
                column: "congregacao_id");

            migrationBuilder.CreateIndex(
                name: "ix_membros_data_nascimento",
                table: "membros",
                column: "data_nascimento");

            migrationBuilder.CreateIndex(
                name: "ix_membros_igreja_id",
                table: "membros",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_membros_igreja_id_cpf",
                table: "membros",
                columns: new[] { "igreja_id", "cpf" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_membros_igreja_id_nome",
                table: "membros",
                columns: new[] { "igreja_id", "nome" });

            migrationBuilder.CreateIndex(
                name: "ix_membros_igreja_id_status_situacao",
                table: "membros",
                columns: new[] { "igreja_id", "status", "situacao" });

            migrationBuilder.CreateIndex(
                name: "ix_membros_historico_igreja_id",
                table: "membros_historico",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_membros_historico_membro_id_data",
                table: "membros_historico",
                columns: new[] { "membro_id", "data" });

            migrationBuilder.CreateIndex(
                name: "ix_ministerios_congregacao_id",
                table: "ministerios",
                column: "congregacao_id");

            migrationBuilder.CreateIndex(
                name: "ix_ministerios_igreja_id",
                table: "ministerios",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_ministerios_funcoes_igreja_id",
                table: "ministerios_funcoes",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_ministerios_funcoes_ministerio_id",
                table: "ministerios_funcoes",
                column: "ministerio_id");

            migrationBuilder.CreateIndex(
                name: "ix_ministerios_integrantes_igreja_id",
                table: "ministerios_integrantes",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_ministerios_integrantes_membro_id",
                table: "ministerios_integrantes",
                column: "membro_id");

            migrationBuilder.CreateIndex(
                name: "ix_ministerios_integrantes_ministerio_id_membro_id",
                table: "ministerios_integrantes",
                columns: new[] { "ministerio_id", "membro_id" });

            migrationBuilder.CreateIndex(
                name: "ix_ministerios_integrantes_funcoes_integrante_id",
                table: "ministerios_integrantes_funcoes",
                column: "integrante_id");

            migrationBuilder.CreateIndex(
                name: "ix_musicas_igreja_id",
                table: "musicas",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_musicas_igreja_id_titulo",
                table: "musicas",
                columns: new[] { "igreja_id", "titulo" });

            migrationBuilder.CreateIndex(
                name: "ix_programacoes_culto_congregacao_id",
                table: "programacoes_culto",
                column: "congregacao_id");

            migrationBuilder.CreateIndex(
                name: "ix_programacoes_culto_igreja_id",
                table: "programacoes_culto",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_programacoes_culto_local_id",
                table: "programacoes_culto",
                column: "local_id");

            migrationBuilder.CreateIndex(
                name: "ix_programacoes_culto_tipo_culto_id",
                table: "programacoes_culto",
                column: "tipo_culto_id");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_token_hash",
                table: "refresh_tokens",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_user_id",
                table: "refresh_tokens",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_role_claims_role_id",
                table: "role_claims",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "roles",
                column: "normalized_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tipos_culto_igreja_id",
                table: "tipos_culto",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_tipos_culto_igreja_id_nome",
                table: "tipos_culto",
                columns: new[] { "igreja_id", "nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_claims_user_id",
                table: "user_claims",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_logins_user_id",
                table: "user_logins",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_role_id",
                table: "user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "users",
                column: "normalized_email");

            migrationBuilder.CreateIndex(
                name: "ix_users_igreja_id",
                table: "users",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_membro_id",
                table: "users",
                column: "membro_id");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "users",
                column: "normalized_user_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_vinculos_familiares_igreja_id",
                table: "vinculos_familiares",
                column: "igreja_id");

            migrationBuilder.CreateIndex(
                name: "ix_vinculos_familiares_membro_id_parente_id",
                table: "vinculos_familiares",
                columns: new[] { "membro_id", "parente_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_vinculos_familiares_parente_id",
                table: "vinculos_familiares",
                column: "parente_id");

            migrationBuilder.AddForeignKey(
                name: "fk_congregacoes_membros_dirigente_id",
                table: "congregacoes",
                column: "dirigente_id",
                principalTable: "membros",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_congregacoes_igrejas_igreja_id",
                table: "congregacoes");

            migrationBuilder.DropForeignKey(
                name: "fk_congregacoes_membros_dirigente_id",
                table: "congregacoes");

            migrationBuilder.DropTable(
                name: "contribuicoes");

            migrationBuilder.DropTable(
                name: "cultos_musicas");

            migrationBuilder.DropTable(
                name: "cultos_visitantes");

            migrationBuilder.DropTable(
                name: "ebd_classes_professores");

            migrationBuilder.DropTable(
                name: "ebd_matriculas");

            migrationBuilder.DropTable(
                name: "ebd_presencas");

            migrationBuilder.DropTable(
                name: "emails_enviados");

            migrationBuilder.DropTable(
                name: "escalas_itens");

            migrationBuilder.DropTable(
                name: "indisponibilidades");

            migrationBuilder.DropTable(
                name: "membros_historico");

            migrationBuilder.DropTable(
                name: "ministerios_integrantes_funcoes");

            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropTable(
                name: "role_claims");

            migrationBuilder.DropTable(
                name: "user_claims");

            migrationBuilder.DropTable(
                name: "user_logins");

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.DropTable(
                name: "user_tokens");

            migrationBuilder.DropTable(
                name: "vinculos_familiares");

            migrationBuilder.DropTable(
                name: "musicas");

            migrationBuilder.DropTable(
                name: "ebd_aulas");

            migrationBuilder.DropTable(
                name: "escalas");

            migrationBuilder.DropTable(
                name: "ministerios_funcoes");

            migrationBuilder.DropTable(
                name: "ministerios_integrantes");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "ebd_classes");

            migrationBuilder.DropTable(
                name: "ebd_licoes");

            migrationBuilder.DropTable(
                name: "cultos");

            migrationBuilder.DropTable(
                name: "ministerios");

            migrationBuilder.DropTable(
                name: "ebd_periodos");

            migrationBuilder.DropTable(
                name: "programacoes_culto");

            migrationBuilder.DropTable(
                name: "locais");

            migrationBuilder.DropTable(
                name: "tipos_culto");

            migrationBuilder.DropTable(
                name: "igrejas");

            migrationBuilder.DropTable(
                name: "membros");

            migrationBuilder.DropTable(
                name: "cargos_eclesiasticos");

            migrationBuilder.DropTable(
                name: "congregacoes");
        }
    }
}
