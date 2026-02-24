using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MulakatTestAPI.Models;

// veritabanindaki asil tablonun adini ve semasini buraya ekledim
// yoksa ef core tabloyu bulamaz
[Table("android_dataset_clean", Schema = "public")]

// tabloda id falan (primary key) olmadigi icin ef core'a diyorum ki 
// bosuna id arama direkt veriyi cek
[Keyless]
public class SoruModel
{
    // postgre icin buyuk kucuk harf olayı burası
    // o yuzden db'deki sutun adi neyse birebir buraya yazdim ki direk eslessin
    [Column("Soru")]
    public string? Soru { get; set; }

    [Column("Cevap")]
    public string? Cevap { get; set; }

    [Column("Kategori")]
    public string? Kategori { get; set; }
}