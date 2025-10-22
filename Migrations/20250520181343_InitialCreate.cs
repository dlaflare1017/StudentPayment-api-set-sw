using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentPaymentApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PriceLists",
                columns: table => new
                {
                    SpecialtyCode = table.Column<string>(type: "TEXT", nullable: false),
                    SpecialtyName = table.Column<string>(type: "TEXT", nullable: false),
                    AnnualFee = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceLists", x => x.SpecialtyCode);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", nullable: false),
                    AdmissionYear = table.Column<int>(type: "INTEGER", nullable: false),
                    SpecialtyCode = table.Column<string>(type: "TEXT", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_PriceLists_SpecialtyCode",
                        column: x => x.SpecialtyCode,
                        principalTable: "PriceLists",
                        principalColumn: "SpecialtyCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_SpecialtyCode",
                table: "Students",
                column: "SpecialtyCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "PriceLists");
        }
    }
}
