using Microsoft.EntityFrameworkCore;
using MulakatTestAPI.Models;

namespace MulakatTestAPI.Data;

// ef core kullanmak icin gereken ana sinif
// c# kodlariyla veritabani (postgre cart curt) arasindaki kopruyu bu kuruyor
public class AppDbContext : DbContext
{
    // program.cs'de verdigimiz baglanti ayarlarini (sifre ip falan) 
    // alip ef core'un icine gonderdigimiz yer burasi
    // bu olmazsa uygulama veritabanina baglanamaz
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // asil olay burda donuyor
    // veritabanindaki tabloyu c# tarafinda 'Sorular' listesi gibi kullanmami sagliyor
    // yani yarin obur gun db.Sorular.ToList() falan diyip butun veriyi rahatca cekicem
    public DbSet<SoruModel> Sorular { get; set; }
}