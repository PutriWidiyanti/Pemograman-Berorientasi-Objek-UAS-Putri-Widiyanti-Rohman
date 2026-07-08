using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonitoringSampahSmartCity.Migrations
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
                name: "Petugas",
                columns: table => new
                {
                    PetugasId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    NamaPetugas = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AreaKerja = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<int>(type: "int", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<int>(type: "int", nullable: false),
                    UpdatedTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DeletedAt = table.Column<int>(type: "int", nullable: false),
                    DeletedTime = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Petugas", x => x.PetugasId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TempatSampah",
                columns: table => new
                {
                    TempatSampahId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Nama = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Lokasi = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Kapasitas = table.Column<int>(type: "int", nullable: false),
                    VolumeSaatIni = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<int>(type: "int", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<int>(type: "int", nullable: false),
                    UpdatedTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DeletedAt = table.Column<int>(type: "int", nullable: false),
                    DeletedTime = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TempatSampah", x => x.TempatSampahId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RiwayatPengangkutan",
                columns: table => new
                {
                    RiwayatPengankutanId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    TanggalAngkut = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    TempatSampahId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    PetugasId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    CreatedAt = table.Column<int>(type: "int", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<int>(type: "int", nullable: false),
                    UpdatedTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DeletedAt = table.Column<int>(type: "int", nullable: false),
                    DeletedTime = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiwayatPengangkutan", x => x.RiwayatPengankutanId);
                    table.ForeignKey(
                        name: "FK_RiwayatPengangkutan_Petugas_PetugasId",
                        column: x => x.PetugasId,
                        principalTable: "Petugas",
                        principalColumn: "PetugasId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RiwayatPengangkutan_TempatSampah_TempatSampahId",
                        column: x => x.TempatSampahId,
                        principalTable: "TempatSampah",
                        principalColumn: "TempatSampahId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_RiwayatPengangkutan_PetugasId",
                table: "RiwayatPengangkutan",
                column: "PetugasId");

            migrationBuilder.CreateIndex(
                name: "IX_RiwayatPengangkutan_TempatSampahId",
                table: "RiwayatPengangkutan",
                column: "TempatSampahId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RiwayatPengangkutan");

            migrationBuilder.DropTable(
                name: "Petugas");

            migrationBuilder.DropTable(
                name: "TempatSampah");
        }
    }
}
