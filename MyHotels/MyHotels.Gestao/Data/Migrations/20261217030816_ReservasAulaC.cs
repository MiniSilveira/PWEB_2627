using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyHotels.Gestao.Migrations
{
    /// <inheritdoc />
    public partial class ReservasAulaC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_LinhasReserva_Quantidade",
                table: "LinhasReserva");

            migrationBuilder.RenameColumn(
                name: "Quantidade",
                table: "LinhasReserva",
                newName: "QuantidadePedida");

            migrationBuilder.AddColumn<string>(
                name: "EmailCliente",
                table: "Reservas",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReferenciaDocumentos",
                table: "Reservas",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TelemovelCliente",
                table: "Reservas",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuantidadeConfirmada",
                table: "LinhasReserva",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AcoesReserva",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservaId = table.Column<int>(type: "int", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstadoAnterior = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EstadoNovo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    UtilizadorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    NomeUtilizador = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Perfil = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcoesReserva", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AcoesReserva_Reservas_ReservaId",
                        column: x => x.ReservaId,
                        principalTable: "Reservas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_LinhasReserva_QuantidadeConfirmada",
                table: "LinhasReserva",
                sql: "[QuantidadeConfirmada] >= 0 AND [QuantidadeConfirmada] <= [QuantidadePedida]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_LinhasReserva_QuantidadePedida",
                table: "LinhasReserva",
                sql: "[QuantidadePedida] > 0");

            migrationBuilder.CreateIndex(
                name: "IX_AcoesReserva_ReservaId",
                table: "AcoesReserva",
                column: "ReservaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AcoesReserva");

            migrationBuilder.DropCheckConstraint(
                name: "CK_LinhasReserva_QuantidadeConfirmada",
                table: "LinhasReserva");

            migrationBuilder.DropCheckConstraint(
                name: "CK_LinhasReserva_QuantidadePedida",
                table: "LinhasReserva");

            migrationBuilder.DropColumn(
                name: "EmailCliente",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "ReferenciaDocumentos",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "TelemovelCliente",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "QuantidadeConfirmada",
                table: "LinhasReserva");

            migrationBuilder.RenameColumn(
                name: "QuantidadePedida",
                table: "LinhasReserva",
                newName: "Quantidade");

            migrationBuilder.AddCheckConstraint(
                name: "CK_LinhasReserva_Quantidade",
                table: "LinhasReserva",
                sql: "[Quantidade] > 0");
        }
    }
}
