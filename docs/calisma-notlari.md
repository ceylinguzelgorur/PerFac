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

## Adım 4: izin talebi ve görünüm cilası

Personel kendi izin taleplerini listeliyor, yeni talep açıyor ve bekleyen talebini iptal ediyor. Kalan yıllık izin her seferinde hesaplanıyor. Programın rengi, simgeleri ve açılış ekranı da yenilendi.

### Sınıflar ve OOP kavramları

| Sınıf | Görevi | OOP kavramı |
| --- | --- | --- |
| `LeaveRequest` | Bütün izin türlerinin ortak alanları ve durum geçişleri | Soyut sınıf ve kapsülleme (`Status` için `private set`) |
| `AnnualLeave`, `SickLeave` | `RequiresDocument`, `DeductsFromQuota` ve `AllowsPastDates` sorularına kendi cevabını verir | Kalıtım ve çok biçimlilik (`override`) |
| `ILeaveRepository`, `LeaveRepository` | Bir personelin taleplerini okur, bekleyenleri sayar | Arayüz kalıtımı; `Repository<LeaveRequest>`'ten kalıtım (generic) |
| `ILeaveService`, `LeaveService` | İzin kuralları ve yetki | Arayüz, constructor injection |
| `LeaveBalance` | Bir yılın toplam, kullanılan ve kalan günü | Değişmez veri taşıyan `record` |
| `RecordListControl<T>` | Arama, tablo, düğme çubuğu; bütün listelerin ortak kısmı | Soyut sınıf ve generic |
| `ManagedListControl<T>` | Ekle / Düzenle / Pasife al düğmeleri; yalnızca Admin listeleri | Ara soyut sınıf (çok seviyeli kalıtım) |
| `MyLeavesControl` | "İzinlerim" ekranı | Kalıtım (`RecordListControl<LeaveRequest>`) |
| `LeaveRequestForm` | Yeni talep penceresi | Kalıtım (`EditForm`), `SaveRecord` için `override` |
| `WelcomeControl` | Karşılama paneli ve Admin'in sayı kartları | Servisleri arayüz üzerinden kullanır |
| `Ui`, `AppIcons` | Renkler ve simgeler tek yerde | Statik yardımcı sınıflar |

`RecordListControl<T>` bu adımda ikiye ayrıldı. İzin talebi düzenlenmez ve pasife alınmaz; bu yüzden o düğmeler `ManagedListControl<T>` sınıfına taşındı.

### Önemli metotlar adım adım

**`LeaveService.Create` (yeni talep)**

1. `FindEmployee` çağıranı veritabanından yeniden okur. Aktif bir `Employee` değilse (Admin dahil) işlem durur.
2. `CreateRequest` seçilen türe göre `AnnualLeave` veya `SickLeave` yaratır. Bitiş başlangıçtan önceyse sınıfın kendisi hata fırlatır (İZ1). Gün sayısı pazarlar hariç burada hesaplanır (İZ4).
3. `EnsureValidDates` geçmiş tarihi (İZ2), yıl sonunu aşan izni (İZ3) ve yalnızca pazardan oluşan izni reddeder.
4. `EnsureNoOverlap` bekleyen ve onaylı taleplerle ortak gün olup olmadığına bakar (İZ5).
5. `EnsureEnoughQuota` kalan hakkı kontrol eder (İZ6). Tür haktan düşmüyorsa bu kural geçilir.
6. `EnsureDocument` rapor isteyen türde rapor yoksa hata verir (İZ7).
7. Bütün kurallar geçildiyse kayıt `_leaveRequests.Add` ile yazılır.

**`LeaveService.Cancel` (iptal)**

1. Çağıran ve talep bulunur. Talep başkasınınsa "bulunamadı" denir (İZ10).
2. `request.Cancel()` çağrılır. Talep bekleyen değilse `LeaveRequest` kendisi hata fırlatır (İZ8).
3. Değişiklik kaydedilir. İptal edilen günler hesaba girmediği için kalan hak kendiliğinden geri gelir.

**`LeaveService.CalculateBalance` (kalan hak)**

O yılın talepleri içinden bekleyen veya onaylı olanlar (`IsOpen`) ve haktan düşenler (`DeductsFromQuota`) seçilir, günleri toplanır, 14'ten çıkarılır. Kalan hak veritabanında tutulmaz; tutulsaydı iptal veya redde onu da düzeltmeyi unutabilirdik.

**`LeaveRequest.OverlapsWith` (çakışma)**

İki aralık, her biri diğeri bitmeden başlıyorsa çakışır: `StartDate <= other.EndDate && other.StartDate <= EndDate`. Uç günler de dahildir; ayın 10'unda biten izinle 10'unda başlayan izin çakışır.

### Bilmen gereken kararlar

- **Hastalık izni bu adımda kaydedilemez.** İZ7 rapor evrakını zorunlu tutuyor, evrak yükleme ise Adım 5'te. Formda seçilebiliyor ama servis açıklayıcı bir mesajla reddediyor.
- Cumartesi izin gününden sayılır, yalnızca pazar sayılmaz (İZ4).
- `AllowsPastDates` mimari belgede yoktu. İZ2 türe göre değiştiği için aynı çok biçimli yöntemle eklendi; veritabanında sütunu yoktur.
- Yalnızca pazardan oluşan talep (0 gün) kabul edilmez; bu kontrol de eklendi.
- "Aktif personel" kartı Admin hesaplarını da sayar; Personel listesiyle aynı sayıyı gösterir.
- Simgeler `DevExpress.Images` paketinden gelir.

### Sunumda sorulabilecek sorular

**1. Çok biçimlilik izin tarafında nerede?**
`LeaveService` elindekinin yıllık mı hastalık izni mi olduğuna bakmaz, `request.DeductsFromQuota` diye sorar. Yıllık izin `true`, hastalık izni `false` döner. Yeni bir izin türü eklersek kural metotları değişmez; yeni alt sınıfı yazar, türler listesine ve nesneyi yaratan `switch`'e ekleriz.

**2. Onaylı bir talebin durumu neden dışarıdan değiştirilemiyor?**
`Status` özelliğinin set'i `private`. Yalnızca `Approve`, `Reject` ve `Cancel` değiştirebilir; üçü de önce talebin bekleyen olduğunu kontrol eder. Buna kapsülleme denir: nesne kendi kuralını kendisi korur.

**3. Kalan izin neden veritabanında tutulmuyor?**
Zaten taleplerden hesaplanabiliyor. Ayrıca tutsaydık iki bilgi birbirini tutmayabilirdi, örneğin iptal edilen izin geri eklenmeyebilirdi.

**4. Bir personel başkasının talebini iptal edebilir mi?**
Hayır. Ekranda zaten yalnızca kendi talepleri görünür. Ekran atlansa bile servis talebin sahibini kontrol eder ve "bulunamadı" der.

**5. Neden `RecordListControl` ile `ManagedListControl` ayrı?**
Her liste arama ve tablo ister, ama her liste "Pasife al" istemez. Ayırmasaydık izin ekranı kullanmadığı metotları boş yazmak zorunda kalırdı.
