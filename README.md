# PerFac

İşyerinde personel, izin ve evrak takibi için Windows Forms (.NET 8) ve DevExpress ile yazılmış masaüstü uygulaması. Veriler MySQL 8'de durur.

## PDF çıktısı

Admin; Raporlar, Personeller ve Denetim kaydı ekranlarındaki "PDF'e aktar" düğmesiyle ekrandaki kayıtları PDF olarak kaydeder. PDF beyaz zeminlidir; başlık, oluşturma tarihi, sayfa numarası ve varsa grafik içerir.

## Kurulum paketi oluşturma

Gerekenler: .NET SDK (8 veya üstü), DevExpress NuGet paketleri ve [Inno Setup](https://jrsoftware.org/isinfo.php).

```powershell
winget install JRSoftware.InnoSetup
powershell -ExecutionPolicy Bypass -File kurulum\yayinla.ps1 -Setup
```

Sonuç `kurulum\cikti\PerFac-Setup-1.0.exe` dosyasıdır ve repoya eklenmez. MySQL pakete dahil değildir: kurulumdan önce MySQL 8, boş bir veritabanı ve ona yetkili bir kullanıcı hazır olmalıdır. Bağlantı bilgilerini kurulum sırasında siz girersiniz; tabloları program ilk açılışta oluşturur.
