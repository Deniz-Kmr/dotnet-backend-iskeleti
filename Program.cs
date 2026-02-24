using Microsoft.EntityFrameworkCore;
using MulakatTestAPI.Data;

// uygulamanin temelini burda atiyoruz her sey bu builder uzerinden donuyor
var builder = WebApplication.CreateBuilder(args);

// 1. veritabani baglantisi
// appsettings.json icindeki sifreyi url'yi falan bulup postgre'yi projeye bagladigimiz yer
// bu olmazsa zaten db ile iletisim kuramayiz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. cors izni 
// bu kısım flutter'dan veya baska tarayicidan api'ye istek atinca 
// guvenlik diyip engellemesin diye kapilari sonuna kadar aciyoruz
// simdilik 'HerkesGirebilir' yaptim ugrasmamak icin
builder.Services.AddCors(options =>
{
    options.AddPolicy("HerkesGirebilir", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// api dokumantasyonu (swagger tarzi seyler) icin lazim
builder.Services.AddOpenApi();

// ayarlari bitirdik binayi dikiyoruz
var app = builder.Build();

// sadece kendi pc'mizde (localde) gelistirirken dokumantasyon acik durucak
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// localde calisirken http'den https'e atip durmasin kafa karistirmasin diye kapattim bunu
// app.UseHttpsRedirection(); 

// 3. cors iznini aktif etme
// yukarda tanimladigimiz izni burda devreye sokuyoruz 
// app.run'dan once yazmak sart yoksa calismaz
app.UseCors("HerkesGirebilir");

// asil olay burasi disardan flutter ile falan bu adrese istek gelince calisacak kod
app.MapGet("/api/soru/rastgele", async (AppDbContext db) =>
{
    // db'den butun sorulari cekiyoruz. asenkron (await) yaptik ki cekerken uygulama donmasin
    var tumSorular = await db.Sorular.ToListAsync();
    
    // db bossa uygulama cokmesin diye ufak bi kontrol
    if (tumSorular.Count == 0) 
        return Results.NotFound("veritabaninda soru bulunamadi.");
    
    // c#in kendi fonksiyonuyla sorularin sayisi kadar aralikta rastgele bi sayi salladik
    var rastgeleIndex = Random.Shared.Next(tumSorular.Count);
    
    // o salladigimiz sayiya denk gelen soruyu listeden cektik
    var secilenSoru = tumSorular[rastgeleIndex];

    // 200 ok (basarili) koduyla beraber soruyu karsi tarafa (flutter'a) firlatiyoruz
    return Results.Ok(secilenSoru);
})
.WithName("GetRastgeleSoru");

// calistiriyoruz api ayaga kalkiyor
app.Run();