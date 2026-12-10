using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SeraTakip.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkOlusturma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BakimTurleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    VarsayilanTekrarGun = table.Column<int>(type: "INTEGER", nullable: false),
                    RenkKodu = table.Column<string>(type: "TEXT", maxLength: 7, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BakimTurleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BitkiTurleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Kategori = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    MinSicaklik = table.Column<double>(type: "REAL", nullable: false),
                    MaxSicaklik = table.Column<double>(type: "REAL", nullable: false),
                    MinNem = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxNem = table.Column<int>(type: "INTEGER", nullable: false),
                    SulamaAraligiGun = table.Column<int>(type: "INTEGER", nullable: false),
                    HasatSuresiGun = table.Column<int>(type: "INTEGER", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BitkiTurleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Malzemeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Tur = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Birim = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    StokMiktari = table.Column<double>(type: "REAL", nullable: false),
                    KritikStokSeviyesi = table.Column<double>(type: "REAL", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Malzemeler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Personeller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AdSoyad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Gorev = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Telefon = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Aktif = table.Column<bool>(type: "INTEGER", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personeller", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Seralar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Konum = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    AlanM2 = table.Column<double>(type: "REAL", nullable: false),
                    Tip = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Aktif = table.Column<bool>(type: "INTEGER", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seralar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ekimler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SeraId = table.Column<int>(type: "INTEGER", nullable: false),
                    BitkiTuruId = table.Column<int>(type: "INTEGER", nullable: false),
                    EkimTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FideSayisi = table.Column<int>(type: "INTEGER", nullable: false),
                    TahminiHasatTarihi = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Durum = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Notlar = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ekimler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ekimler_BitkiTurleri_BitkiTuruId",
                        column: x => x.BitkiTuruId,
                        principalTable: "BitkiTurleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ekimler_Seralar_SeraId",
                        column: x => x.SeraId,
                        principalTable: "Seralar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrtamOlcumleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SeraId = table.Column<int>(type: "INTEGER", nullable: false),
                    OlcumZamani = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Sicaklik = table.Column<double>(type: "REAL", nullable: false),
                    Nem = table.Column<int>(type: "INTEGER", nullable: false),
                    ToprakNemi = table.Column<int>(type: "INTEGER", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrtamOlcumleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrtamOlcumleri_Seralar_SeraId",
                        column: x => x.SeraId,
                        principalTable: "Seralar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BakimKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EkimId = table.Column<int>(type: "INTEGER", nullable: false),
                    BakimTuruId = table.Column<int>(type: "INTEGER", nullable: false),
                    PersonelId = table.Column<int>(type: "INTEGER", nullable: true),
                    MalzemeId = table.Column<int>(type: "INTEGER", nullable: true),
                    KullanilanMiktar = table.Column<double>(type: "REAL", nullable: true),
                    PlanlananTarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    YapilmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Durum = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BakimKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_BakimTurleri_BakimTuruId",
                        column: x => x.BakimTuruId,
                        principalTable: "BakimTurleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_Ekimler_EkimId",
                        column: x => x.EkimId,
                        principalTable: "Ekimler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_Malzemeler_MalzemeId",
                        column: x => x.MalzemeId,
                        principalTable: "Malzemeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Hasatlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EkimId = table.Column<int>(type: "INTEGER", nullable: false),
                    HasatTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MiktarKg = table.Column<double>(type: "REAL", nullable: false),
                    Kalite = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Notlar = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hasatlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hasatlar_Ekimler_EkimId",
                        column: x => x.EkimId,
                        principalTable: "Ekimler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_BakimTuruId",
                table: "BakimKayitlari",
                column: "BakimTuruId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_Durum",
                table: "BakimKayitlari",
                column: "Durum");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_EkimId",
                table: "BakimKayitlari",
                column: "EkimId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_MalzemeId",
                table: "BakimKayitlari",
                column: "MalzemeId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_PersonelId",
                table: "BakimKayitlari",
                column: "PersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_PlanlananTarih",
                table: "BakimKayitlari",
                column: "PlanlananTarih");

            migrationBuilder.CreateIndex(
                name: "IX_BakimTurleri_Ad",
                table: "BakimTurleri",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BitkiTurleri_Ad",
                table: "BitkiTurleri",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ekimler_BitkiTuruId",
                table: "Ekimler",
                column: "BitkiTuruId");

            migrationBuilder.CreateIndex(
                name: "IX_Ekimler_EkimTarihi",
                table: "Ekimler",
                column: "EkimTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_Ekimler_SeraId",
                table: "Ekimler",
                column: "SeraId");

            migrationBuilder.CreateIndex(
                name: "IX_Hasatlar_EkimId",
                table: "Hasatlar",
                column: "EkimId");

            migrationBuilder.CreateIndex(
                name: "IX_Malzemeler_Ad",
                table: "Malzemeler",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrtamOlcumleri_SeraId_OlcumZamani",
                table: "OrtamOlcumleri",
                columns: new[] { "SeraId", "OlcumZamani" });

            migrationBuilder.CreateIndex(
                name: "IX_Seralar_Ad",
                table: "Seralar",
                column: "Ad",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BakimKayitlari");

            migrationBuilder.DropTable(
                name: "Hasatlar");

            migrationBuilder.DropTable(
                name: "OrtamOlcumleri");

            migrationBuilder.DropTable(
                name: "BakimTurleri");

            migrationBuilder.DropTable(
                name: "Malzemeler");

            migrationBuilder.DropTable(
                name: "Personeller");

            migrationBuilder.DropTable(
                name: "Ekimler");

            migrationBuilder.DropTable(
                name: "BitkiTurleri");

            migrationBuilder.DropTable(
                name: "Seralar");
        }
    }
}
