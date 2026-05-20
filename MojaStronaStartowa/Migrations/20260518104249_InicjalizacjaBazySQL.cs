using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MojaStronaStartowa.Migrations
{
    /// <inheritdoc />
    public partial class InicjalizacjaBazySQL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Banki",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazwaStrony = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdresStrony = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banki", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Codzienne",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazwaStrony = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdresStrony = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Codzienne", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dom",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazwaStrony = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdresStrony = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dom", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dron",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazwaStrony = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdresStrony = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dron", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Nauka",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazwaStrony = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdresStrony = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nauka", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Praca",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazwaStrony = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdresStrony = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Praca", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rozrywka",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazwaStrony = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdresStrony = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rozrywka", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Zakupy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazwaStrony = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdresStrony = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zakupy", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Banki");

            migrationBuilder.DropTable(
                name: "Codzienne");

            migrationBuilder.DropTable(
                name: "Dom");

            migrationBuilder.DropTable(
                name: "Dron");

            migrationBuilder.DropTable(
                name: "Nauka");

            migrationBuilder.DropTable(
                name: "Praca");

            migrationBuilder.DropTable(
                name: "Rozrywka");

            migrationBuilder.DropTable(
                name: "Zakupy");
        }
    }
}
