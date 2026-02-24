# 🚀 C# .NET Core & PostgreSQL: Sıfırdan API Geliştirme Rehberi

> Bu depo, Flutter veya web projeleri için C# .NET Core kullanarak sıfırdan bir backend (API) yazarken adım adım izlenmesi gereken yolu gösteren detaylı bir başucu rehberidir.

> Amacımız; veritabanı bağlantısı olan, dışarıdan gelen isteklere (CORS) açık ve temiz bir mimariye sahip API iskeletini ezberlemeden, buradaki adımları takip ederek dakikalar içinde ayağa kaldırmaktır.

---

## 🛠️ Adım 1: Sıfırdan Proje Oluşturma

> macOS terminalinizi açın ve projeyi oluşturmak istediğiniz dizine giderek şu komutları sırasıyla çalıştırın:

# 1. Proje klasörünü oluştur ve içine gir
```
mkdir YeniApiProjesi
cd YeniApiProjesi
```

# 2. İçinde gereksiz örnek dosyalar (WeatherForecast vb.) olmayan, tertemiz bir API projesi yarat
```
dotnet new web -n BenimApim
```

# 3. Proje klasörünün içine gir ve VS Code ile aç
```
cd BenimApim
code .
```

---

## 📦 Adım 2: Gerekli Veritabanı Paketlerinin Kurulumu

> Projemizin PostgreSQL veritabanı ile konuşabilmesi ve Entity Framework (EF Core) nimetlerinden faydalanabilmesi için VS Code terminalinde şu iki paketi kuruyoruz:

```
dotnet add package Microsoft.EntityFrameworkCore

dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```
---

## 🗂️ Adım 3: Klasör ve Dosya Yapısını Kurma

Projeyi VS Code'da açtıktan sonra, ana dizinde `Models` ve `Data` adında iki yeni klasör oluşturun. Dosyalarımızın görevleri şunlardır:

### 1. Model Sınıfı Oluşturma (Models/SoruModel.cs)
> Bu dosya, veritabanındaki tablomuzun C# dilindeki birebir karşılığıdır. Entity Framework bu şablona bakarak verileri okur.

```
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BenimApim.Models;

// Veritabanındaki gerçek tablonun adını ve şemasını belirtiyoruz

[Table("android_dataset_clean", Schema = "public")]
[Keyless]

// Tabloda bir ID (Primary Key) yoksa EF Core'un hata vermemesi için bunu ekliyoruz

public class SoruModel

{
    // Veritabanındaki sütun adları ile C# değişkenlerini eşleştiriyoruz
   
    [Column("Soru")]
    public string? Soru { get; set; }

    [Column("Cevap")]
    public string? Cevap { get; set; }
}
```

### 2. Veritabanı Köprüsünü Kurma (Data/AppDbContext.cs)
> C# kodlarımız ile PostgreSQL arasındaki iletişimi sağlayan ana köprü (Context) sınıfımızdır.

```
using Microsoft.EntityFrameworkCore;
using BenimApim.Models;

namespace BenimApim.Data;

public class AppDbContext : DbContext
{
    // Program.cs'den gelecek olan veritabanı
    ayarlarını (şifre vb.) içeri alır

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Veritabanındaki tabloyu, kod içinde bir liste gibi (db.Sorular) kullanmamızı sağlar

    public DbSet<SoruModel> Sorular { get; set; }
}
```

---

## 🔑 Adım 4: Veritabanı Şifresi ve Bağlantı Ayarları

Uygulamanın PostgreSQL'e bağlanabilmesi için `appsettings.json` dosyasını açıp `ConnectionStrings` bloğunu ekliyoruz. 

> **ÖNEMLİ:** Bu kodu GitHub'a gönderirken `Password=` kısmını silin veya sahte bir şifre yazın. Gerçek şifrenizi asla public paylaşmayın!

```
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },

  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=veritabani_adiniz;Username=postgres;Password=gizli_sifreniz;"
  }
}
```

---

## 🚧 Adım 5: Program.cs (Motoru Çalıştırma ve CORS İzinleri)

> **`Program.cs`** dosyası, tüm ayarların yapıldığı ana merkezdir. Flutter gibi dış kaynaklardan gelen isteklerin reddedilmemesi için CORS (Cross-Origin Resource Sharing) izinlerini vermeyi asla unutmuyoruz.

İçindeki her şeyi silip şu temel yapıyı yapıştırın:

```
using Microsoft.EntityFrameworkCore;
using BenimApim.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanını Sisteme Tanıtma
// appsettings.json içindeki 'DefaultConnection' şifresini alıp PostgreSQL'e bağlanır

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. CORS İzinlerini Ayarlama (Güvenlik engeline takılmamak için)

builder.Services.AddCors(options =>
{
    options.AddPolicy("HerkesGirebilir", policy =>
    {
        policy.AllowAnyOrigin()   // Her IP'den isteğe izin ver
              .AllowAnyMethod()   // GET, POST, PUT hepsine izin ver
              .AllowAnyHeader();  // Tüm veri tiplerine izin ver
    });
});

var app = builder.Build();

// 3. CORS İznini Aktif Etme (app.Run() komutundan önce yazılması ŞARTTIR)

app.UseCors("HerkesGirebilir");

// 4. Örnek Bir Endpoint (Dışarıya veri açtığımız adres)

app.MapGet("/api/sorular", async (AppDbContext db) =>
{
    // Veritabanındaki 'Sorular' tablosundaki tüm veriyi asenkron olarak çeker
    var tumVeriler = await db.Sorular.ToListAsync();
    return Results.Ok(tumVeriler); 
});

// Uygulamayı başlatır
app.Run();
```

---

## 🏃 Adım 6: Projeyi Çalıştırma ve Test Etme

Tüm dosyaları kaydettikten sonra terminali açın ve projeyi başlatın:

```
dotnet run
```

Uygulama bize `http://localhost:5000` (veya benzeri) bir adres verecektir. Tarayıcınızı açıp `http://localhost:5000/api/sorular` adresine gittiğinizde veritabanınızdaki bilgilerin JSON formatında döküldüğünü göreceksiniz.