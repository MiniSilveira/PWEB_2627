using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyHotels.Gestao.Migrations
{
    /// <inheritdoc />
    public partial class FavoritosReservas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TaxaIva",
                table: "Produtos",
                type: "int",
                nullable: false,
                defaultValue: 6);

            migrationBuilder.CreateTable(
                name: "Favoritos",
                columns: table => new
                {
                    UtilizadorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ProdutoId = table.Column<int>(type: "int", nullable: false),
                    DataAdicao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favoritos", x => new { x.UtilizadorId, x.ProdutoId });
                    table.ForeignKey(
                        name: "FK_Favoritos_AspNetUsers_UtilizadorId",
                        column: x => x.UtilizadorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favoritos_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReservaItens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UtilizadorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ProdutoId = table.Column<int>(type: "int", nullable: false),
                    CheckIn = table.Column<DateOnly>(type: "date", nullable: false),
                    CheckOut = table.Column<DateOnly>(type: "date", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    DataAdicao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservaItens", x => x.Id);
                    table.CheckConstraint("CK_ReservaItens_Datas", "[CheckOut] > [CheckIn]");
                    table.CheckConstraint("CK_ReservaItens_Quantidade", "[Quantidade] > 0");
                    table.ForeignKey(
                        name: "FK_ReservaItens_AspNetUsers_UtilizadorId",
                        column: x => x.UtilizadorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReservaItens_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reservas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UtilizadorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NomeCliente = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NifFaturacao = table.Column<long>(type: "bigint", nullable: true),
                    MoradaFaturacaoId = table.Column<int>(type: "int", nullable: true),
                    TotalSemIva = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TotalIva = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DataPagamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReferenciaPagamento = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DataDecisao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MotivoRejeicao = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DataEnvioDocumentos = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservas", x => x.Id);
                    table.CheckConstraint("CK_Reservas_Total", "[Total] >= 0");
                    table.ForeignKey(
                        name: "FK_Reservas_AspNetUsers_UtilizadorId",
                        column: x => x.UtilizadorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservas_Moradas_MoradaFaturacaoId",
                        column: x => x.MoradaFaturacaoId,
                        principalTable: "Moradas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LinhasReserva",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservaId = table.Column<int>(type: "int", nullable: false),
                    ProdutoId = table.Column<int>(type: "int", nullable: false),
                    NomeAlojamento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DetalheAlojamento = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RegimeNome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CheckIn = table.Column<DateOnly>(type: "date", nullable: false),
                    CheckOut = table.Column<DateOnly>(type: "date", nullable: false),
                    Noites = table.Column<int>(type: "int", nullable: false),
                    PrecoNoite = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TaxaIva = table.Column<int>(type: "int", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    TotalLinha = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinhasReserva", x => x.Id);
                    table.CheckConstraint("CK_LinhasReserva_Datas", "[CheckOut] > [CheckIn]");
                    table.CheckConstraint("CK_LinhasReserva_Quantidade", "[Quantidade] > 0");
                    table.ForeignKey(
                        name: "FK_LinhasReserva_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LinhasReserva_Reservas_ReservaId",
                        column: x => x.ReservaId,
                        principalTable: "Reservas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Produtos_TaxaIva",
                table: "Produtos",
                sql: "[TaxaIva] IN (6, 13, 23)");

            migrationBuilder.CreateIndex(
                name: "IX_Favoritos_ProdutoId",
                table: "Favoritos",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_LinhasReserva_ProdutoId",
                table: "LinhasReserva",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_LinhasReserva_ReservaId",
                table: "LinhasReserva",
                column: "ReservaId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservaItens_ProdutoId",
                table: "ReservaItens",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservaItens_UtilizadorId_ProdutoId",
                table: "ReservaItens",
                columns: new[] { "UtilizadorId", "ProdutoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_MoradaFaturacaoId",
                table: "Reservas",
                column: "MoradaFaturacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_Numero",
                table: "Reservas",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_UtilizadorId",
                table: "Reservas",
                column: "UtilizadorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Favoritos");

            migrationBuilder.DropTable(
                name: "LinhasReserva");

            migrationBuilder.DropTable(
                name: "ReservaItens");

            migrationBuilder.DropTable(
                name: "Reservas");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Produtos_TaxaIva",
                table: "Produtos");

            migrationBuilder.DropColumn(
                name: "TaxaIva",
                table: "Produtos");
        }
    }
}
