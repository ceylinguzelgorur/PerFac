# Çalışma notları

## Adım 3: departman ve personel yönetimi

Admin departman ve personel ekleyebiliyor, düzenleyebiliyor, pasife alıp yeniden aktifleştirebiliyor. Hiçbir kayıt veritabanından silinmiyor; yalnızca `IsActive` değeri değişiyor (yumuşak silme).

### Sınıflar ve OOP kavramları

| Sınıf | Görevi | OOP kavramı |
| --- | --- | --- |
| `IUserRepository`, `IDepartmentRepository` | Genel depo işlemlerine özel sorguları ekler (`IsUsernameTaken`, `HasActiveUsers` gibi) | Arayüz kalıtımı: ikisi de `IRepository<T>`'den türer |
| `UserRepository`, `DepartmentRepository` | Özel sorguları yazar; Add, GetById, GetAll ve Update'i hazır alır | Kalıtım ve generic: `UserRepository : Repository<User>` |
| `IUserService`, `IDepartmentService` | Formların tanıdığı sözleşme | Arayüz |
| `UserService`, `DepartmentService` | İş kuralları (P1-P3), doğrulama (H1) ve yetki | Arayüzü uygulama, constructor injection |
| `AdminGuard` | "Çağıran kişi aktif bir Admin mi?" kontrolü | Statik yardımcı sınıf; aynı kod iki serviste tekrarlanmaz |
| `UserData` | Formdan servise giden personel bilgileri; şifre içermez | Değişmez veri taşıyan `record` |
| `RecordListControl<T>` | Arama, tablo ve düğmeler; iki liste ekranının ortak kısmı | Soyut sınıf ve generic |
| `DepartmentsControl`, `UsersControl` | Listeye kendi sütunlarını ve servis çağrılarını verir | Kalıtım ve çok biçimlilik (`override`) |
| `EditForm` | Kaydet/Vazgeç düğmeleri ve alan uyarıları; ekle/düzenle pencerelerinin ortak kısmı | Soyut sınıf |
| `DepartmentForm`, `UserForm` | Kendi alanlarını ekler, `SaveRecord`'u yazar | Kalıtım ve çok biçimlilik |

Kapsülleme Adım 1'deki modellerden geliyor: `IsActive`, `PasswordHash` ve `MustChangePassword` dışarıdan atanamaz (`private set`). Servis bunları yalnızca `Activate`, `Deactivate` ve `SetTemporaryPassword` metotlarıyla değiştirir.

### Önemli metotlar adım adım

**`UserService.Create` (yeni personel)**

1. `AdminGuard.EnsureAdmin` çağıranın aktif bir Admin olduğunu kontrol eder.
2. `Validate` boşlukları temizler; zorunlu alanları, uzunlukları, e-posta, telefon ve tarih biçimini kontrol eder.
3. Aynı metot kullanıcı adının ve e-postanın başka kayıtta olup olmadığına bakar (P1).
4. Seçilen departmanın aktif olduğu kontrol edilir.
5. `appsettings.json` içindeki geçici şifre BCrypt ile özetlenir. Şifrenin kendisi kaydedilmez ve ekranda gösterilmez.
6. Seçilen role göre `Admin` veya `Employee` nesnesi yaratılır. Kurucu metot `SetTemporaryPassword`'ü çağırdığı için `MustChangePassword` true olur.
7. Kayıt `_users.Add` ile veritabanına yazılır.

**`UserService.Update` (düzenleme)**

Önce bütün kontroller yapılır, sonra alanlar atanır. Sıra önemlidir: kontrol ortada hata verseydi nesne yarısı değişmiş halde bellekte kalırdı. Rol bu metotta değişmez, çünkü rol nesnenin türüdür (`Admin` ya da `Employee`).

**`DepartmentService.Deactivate` (P3)**

1. Yetki kontrol edilir ve departman bulunur.
2. `HasActiveUsers` departmanda aktif personel olup olmadığını sorar.
3. Varsa `BusinessRuleException` fırlatılır, departman değişmez.
4. Yoksa `Deactivate` çağrılır ve kayıt güncellenir.

`UserService.Activate` aynı kuralı tersten korur: departmanı pasif olan kişi aktifleştirilemez. Yoksa pasif departmanda aktif personel oluşurdu.

**`RecordListControl<T>` içinde "Pasife al" düğmesi**

1. Seçili kayıt alınır ve alt sınıfın `IsActive` metoduna sorulur.
2. Kullanıcıdan onay istenir.
3. `Deactivate(record)` çağrılır. Ekran personel ekranıysa `UserService`, departman ekranıysa `DepartmentService` çalışır. Üst sınıf hangisi olduğunu bilmez.
4. Hata olursa `Ui.TryRun` mesajı gösterir; program çökmez. Liste yeniden okunur.

**`Repository<T>.GetById` ve `Update` (bu adımda değişti)**

`GetById` artık kaydı veritabanından tazeler. `Update` yalnızca değişen sütunları yazar. Önceden bütün sütunlar yazılıyordu: personel başka bilgisayarda şifresini değiştirmişse, Admin'in düzenlemesi eski şifreyi geri yazabilirdi.

### Mimari belgede yazmayan, eklenen kontroller

- Admin kendi hesabını pasife alamaz. Böylece sistemde hep en az bir aktif Admin kalır.
- Admin kendisine geçici şifre veremez; "Şifre değiştir" düğmesini kullanır.
- Kullanıcı adında yalnızca İngilizce harf, rakam, nokta, tire ve alt çizgi kullanılır.
- İşe giriş tarihi 1950'den önce veya bugünden sonra olamaz. Telefon isteğe bağlıdır.

### Sunumda sorulabilecek sorular

**1. Personeli neden silmiyorsunuz?**
Silersek geçmiş izin kayıtları sahipsiz kalır. Bunun yerine `IsActive` değerini false yapıyoruz. Pasif kişi giriş yapamaz ama kayıtları durur; gerekirse yeniden aktifleştirilir.

**2. Yetki kontrolü neden formda değil serviste?**
Formda yalnızca düğmeyi gizlemiş oluruz; başka bir ekran aynı servisi çağırırsa kontrol atlanır. Serviste olunca çağrı nereden gelirse gelsin kural çalışır.

**3. Bu adımda çok biçimlilik nerede?**
`RecordListControl<T>` içinde. "Pasife al" düğmesi soyut `Deactivate` metodunu çağırır. Personel ekranında personel, departman ekranında departman pasife alınır. Düğmenin kodu bir kez yazılmıştır.

**4. Soyut sınıf ile arayüz arasındaki fark ne, neden ikisini de kullandınız?**
Arayüz yalnızca ne yapılacağını söyler: `IUserService` gibi. Soyut sınıf ortak kodu da taşır: `EditForm` düğmeleri ve uyarıları hazır verir, alt sınıf yalnızca `SaveRecord`'u yazar.

**5. Aynı kullanıcı adı iki kez eklenirse ne olur?**
Servis önce veritabanına sorar ve anlaşılır bir mesaj verir. İki bilgisayar aynı anda kaydederse son güvence veritabanındaki benzersiz indekstir; ikinci kayıt reddedilir. Yani kural iki yerde korunur.
