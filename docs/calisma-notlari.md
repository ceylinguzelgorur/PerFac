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

## Adım 5: izin onayı ve evrak

Admin bekleyen izin taleplerini onaylıyor ya da gerekçe yazarak reddediyor. Personel evrak yüklüyor, açıyor, indiriyor ve siliyor. Hastalık izni artık rapor dosyasıyla birlikte gönderiliyor. Dosyalar veritabanında değil, ayarlarda belirtilen klasörde duruyor.

### Sınıflar ve OOP kavramları

| Sınıf | Görevi | OOP kavramı |
| --- | --- | --- |
| `LeaveRequest` (eklenen `AttachReport`) | Raporu talebe bağlar; `Approve` raporsuz hastalık iznini geri çevirir | Kapsülleme ve çok biçimlilik (`RequiresDocument`) |
| `Document` (eklenen `IsLinkedToApprovedLeave`) | "Onaylı bir izne bağlı mıyım?" sorusunu cevaplar | Kapsülleme |
| `IDocumentStorage` | Dosya saklama sözleşmesi: `Save`, `Read`, `Delete` | Arayüz |
| `FileSystemDocumentStorage` | Dosyaları klasörde GUID adıyla saklar | Arayüzü uygulama |
| `DocumentStorageExtensions` | "Dosyayı sakla, kayıt olmazsa geri sil" adımı | Arayüz üzerinde çalışan genişletme metodu |
| `DocumentFile` | Dosyanın adı ve içeriği; tür ve boyutu kendi kontrol eder | Kapsülleme: geçersiz nesne yaratılamaz |
| `FileErrors` | Dosya hatalarını anlaşılır mesaja çevirir | Generic metot, istisna yönetimi |
| `IDocumentRepository`, `DocumentRepository` | Evrak sorguları ve silme | Arayüz kalıtımı, `Repository<Document>`'ten kalıtım |
| `IDocumentService`, `DocumentService` | Evrak kuralları (E1-E5) ve yetki (İZ10) | Arayüz, constructor injection |
| `EmployeeGuard` | "Çağıran aktif bir personel mi?" kontrolü | Statik yardımcı; iki servis ortak kullanır |
| `LeaveListControl` | İzin tablolarının ortak sütunları ve renkleri | Ara soyut sınıf |
| `MyLeavesControl`, `LeaveApprovalsControl` | Personelin ve Admin'in izin ekranı | Kalıtım |
| `DocumentListControl` | Evrak tablolarının ortak sütunları, Aç ve İndir | Ara soyut sınıf |
| `MyDocumentsControl`, `DocumentsControl` | Personelin ve Admin'in evrak ekranı | Kalıtım, `LoadRecords` için `override` |
| `RejectLeaveForm`, `DocumentUploadForm` | Ret ve yükleme pencereleri | Kalıtım (`EditForm`), `SaveRecord` için `override` |
| `DocumentFiles` | Dosya seçme, açma ve indirme pencereleri | Statik yardımcı sınıf |

### Önemli metotlar adım adım

**`LeaveService.Approve` ve `Reject` (onay akışı)**

İkisi de ortak `Decide` metodunu çağırır; yalnızca verilecek karar farklıdır. Karar, parametre olarak giden küçük bir fonksiyondur (`Action<LeaveRequest, Admin>`).

1. `AdminGuard.EnsureAdmin` çağıranı veritabanından yeniden okur. Aktif bir Admin değilse işlem durur.
2. Talep, raporuyla birlikte ve güncel haliyle okunur. Personel bu arada iptal etmiş olabilir.
3. `request.Approve(admin)` ya da `request.Reject(admin, comment)` çağrılır. Talebin bekleyen olduğunu (İZ8), gerekçenin yazıldığını (İZ9) ve hastalık izninde raporun durduğunu (İZ7) `LeaveRequest` kendisi kontrol eder.
4. Durum, karar tarihi ve kararı veren Admin kaydedilir.
5. Ekran listeyi yeniler; talep bekleyenlerden çıkar. "Bekleyen izin" kartı, Ana sayfa her açıldığında yeniden sayılır.

Bu metotta kota ile ilgili satır yoktur. Kalan hak taleplerin durumundan hesaplandığı için ayrıca düşülmez.

**`LeaveService.Create` (hastalık izni kısmı)**

1. Tarih, çakışma ve kota kuralları Adım 4'teki gibi kontrol edilir.
2. `request.RequiresDocument` sorulur. Yıllık izin `false` döner ve hemen kaydedilir; hastalık izni `true` döner.
3. `AddWithReport` dosya seçilmemişse hata verir (İZ7).
4. `DocumentFile.ReadFrom` türü ve boyutu kontrol eder.
5. Dosya klasöre yazılır, `AttachReport` ile talebe bağlanır. Talep ve rapor kaydı veritabanına aynı anda yazılır.
6. Veritabanı hata verirse az önce yazılan dosya geri silinir.

**`DocumentService.Upload` (evrak yükleme)**

1. Çağıranın aktif bir personel olduğu kontrol edilir.
2. `DocumentFile.ReadFrom` dosyayı okur. Uzantı PDF, JPG veya PNG olmalı, boyut 10 MB'ı geçmemelidir (E2). Dosyanın ilk baytlarına da bakılır; adı `.pdf` yapılmış bir program böyle yakalanır.
3. Aynı türde eski evrak aranır. Rapor bunun dışındadır (E3).
4. `FileSystemDocumentStorage.Save` yeni bir GUID üretir ve dosyayı bu adla yazar (E4).
5. Yeni kayıt eklenir, eski kayıt silinir. İkisi tek veritabanı işleminde olur.
6. En son eski dosya diskten silinir.

**`DocumentService.Delete` (E5)**

1. Evrak bulunur. Başkasınınsa "bulunamadı" denir (İZ10).
2. `IsLinkedToApprovedLeave` true ise silme reddedilir.
3. Önce veritabanı kaydı, sonra dosya silinir. Tersi olsaydı ve veritabanı hata verseydi, dosyası olmayan bir kayıt kalırdı.

**`FileSystemDocumentStorage.GetPath` (yol güvenliği)**

Yalnızca GUID biçimindeki adları kabul eder. Veritabanına `..\..\gizli.pdf` gibi bir ad yazılmış olsa bile klasörün dışındaki dosyaya ulaşılamaz.

### Bilmen gereken kararlar

- **Yıllık izin günleri talep açılınca ayrılır, onayda ikinci kez düşmez.** İZ6 "kalan = 14 − (onaylı ve bekleyen günler)" der. Onayda kalan sayı değişmez; ret ve iptalde günler geri gelir. Böylece personel 14 günlük iki ayrı talebi aynı anda bekletemez.
- **Dosya sınırı 10 MB'dır** (E2).
- **Bekleyen talebe bağlı rapor silinebilir.** E5 yalnızca onaylı izni korur. Raporu silinen talep onaylanamaz; Admin reddeder ya da personel iptal edip yeniden açar.
- "Eksik evraklar" yazısında Rapor yer almaz, çünkü yalnızca hastalıkta gerekir.
- "Aç" düğmesi asıl dosyayı değil geçici bir kopyayı açar. Kopyalar oturum kapanınca silinir; o sırada açık olan dosya sonraki sefere kalır.
- Klasör `appsettings.json` içindeki `Storage:Path` ayarıdır. Boşsa `%AppData%\PerFac\Evraklar` kullanılır. Program iki bilgisayarda kullanılacaksa ikisi de aynı ortak klasörü göstermelidir.
- Evrak tablosu Adım 1'de hazırdı; bu adımda yeni migration yoktur.

### Karşılaşılan hata (raporda kullanılabilir)

Aynı tür evrak ikinci kez yüklenince eski dosya siliniyor ama eski kayıt listede kalıyordu. Silinecek kayıt `AsNoTracking` ile okunmuştu, EF Core ise aynı kaydın başka bir kopyasını zaten takip ediyordu; silme işareti bu yüzden etkisiz kaldı. Çözüm, silmeyi EF Core'un takip ettiği kayıt üzerinden yapmaktı (`DocumentRepository.AddAndRemoveOld`).

### Sunumda sorulabilecek sorular

**1. Dosyaları neden veritabanına koymadınız?**
Büyük dosyalar veritabanını ve yedeklerini şişirir. Biz dosyayı klasörde, adını ve sahibini veritabanında tutuyoruz.

**2. `IDocumentStorage` arayüzü ne işe yarıyor?**
Servis yalnızca `Save`, `Read` ve `Delete` metotlarını bilir, dosyanın nerede durduğunu bilmez. Yarın dosyaları buluta taşımak istersek yeni bir sınıf yazıp `Program.cs`'te tek satır değiştiririz.

**3. Onaylama sırasında kapsülleme ve çok biçimlilik nerede?**
`Status` dışarıdan atanamaz; servis `Approve` metodunu çağırır ve sınıf kendi kurallarını kontrol eder. Bu kapsüllemedir. `Approve` içindeki `RequiresDocument` sorusuna yıllık izin `false`, hastalık izni `true` der. Bu da çok biçimliliktir.

**4. Biri adı `../../` ile başlayan bir dosya yüklese ne olur?**
Bir şey olmaz. Kullanıcının verdiği ad yalnızca ekranda göstermek için saklanır. Diskteki adı program GUID olarak üretir.

**5. Personel başkasının evrakını görebilir mi?**
Hayır. Listede yalnızca kendi evrakları vardır. Ekran atlansa bile `DocumentService` evrakın sahibini kontrol eder ve "Evrak bulunamadı" der.

## Adım 6: yapay zekâ asistanı

Admin, "İzin onayları" ekranında bekleyen bir talebi seçip "AI özeti" düğmesine basıyor. Altta "Yapay zekâ önerisi" başlıklı panelde 2-3 cümlelik bir değerlendirme çıkıyor. Asistan yalnızca öneri yazar; onay ve ret düğmelerine Admin basar.

### Sınıflar ve OOP kavramları

| Sınıf | Görevi | OOP kavramı |
| --- | --- | --- |
| `IAiAssistant` | Asistan sözleşmesi; tek metodu `SummarizeAsync` | Arayüz |
| `GeminiAssistant` | Google Gemini'ye bağlanır, hataları kısa nedenlere çevirir | Arayüzü uygulama, kapsülleme (anahtar `private` alanda) |
| `RuleBasedAssistant` | İnternetsiz yedek; kalan gün ve çakışma sayısından hazır cümle kurar | Aynı arayüzün ikinci uygulaması: çok biçimlilik |
| `FallbackAiAssistant` | Önce asıl asistanı dener, olmazsa yedeğe geçer | Dekoratör: hem `IAiAssistant`'tır hem içinde iki `IAiAssistant` taşır |
| `LeaveFacts` | Asistana verilen bilgiler; ad ve e-posta alanı yoktur | `record`, değişmez nesne |
| `AiSummary` | Cevap metni ve varsa "yedek cevapladı" notu | `record` |
| `PersonalDataMask` | Açıklama metnindeki kişisel bilgileri `[gizlendi]` yapar | Statik yardımcı sınıf |
| `ILeaveSummaryService`, `LeaveSummaryService` | Yetkiyi kontrol eder, bilgileri toplar, asistanı çağırır | Arayüz, constructor injection |
| `AiServiceException` | "Servis cevap veremedi" hatası | Özel istisna, kalıtım |
| `AiSummaryPanel` | Öneriyi gösteren panel | Kalıtım (`GroupControl`) |
| `LeaveBalance.Calculate` | Kalan hak hesabı; artık iki servis ortak kullanır | Statik metot |

### Önemli metotlar adım adım

**`LeaveSummaryService.SummarizeAsync`**

1. `AdminGuard.EnsureAdmin` çağıranın aktif bir Admin olduğunu kontrol eder.
2. Talep veritabanından yeniden okunur. Artık beklemiyorsa işlem durur.
3. Kalan hak ve aynı departmanda o tarihlerde izinli olan kişi sayısı hesaplanır.
4. Hastalık izninde açıklama hiç alınmaz. Yıllık izinde açıklama `PersonalDataMask`'ten geçer.
5. `LeaveFacts` nesnesi asistana verilir. Servis, cevabı Gemini'nin mi yedeğin mi verdiğini bilmez.

**`FallbackAiAssistant.SummarizeAsync`**

1. Asıl asistanı (`GeminiAssistant`) çağırır. Cevap gelirse olduğu gibi döner.
2. `AiServiceException` gelirse yedeği (`RuleBasedAssistant`) çağırır.
3. Yedeğin cevabına nedeniyle birlikte "Yapay zekâ servisi şu an kullanılamıyor (...), yedek asistan cevapladı." notunu ekler.

**`GeminiAssistant.SummarizeAsync`**

1. Anahtar ya da model adı boşsa internete hiç çıkmadan hata fırlatır; böylece yedek hemen cevap verir.
2. 15 saniyelik süre başlatır.
3. İzin bilgilerini JSON olarak gönderir. Anahtar adrese değil, istek başlığına yazılır.
4. Cevaptaki metni alır. Cevap boş ya da yarım kaldıysa hata sayar.
5. Ağ, süre, kota, geçersiz anahtar ve bozuk cevap hatalarını `AiServiceException`'a çevirir. Mesaja anahtar ya da sunucunun ham cevabı yazılmaz.

**`LeaveApprovalsControl.SummarizeSelected`**

1. Panelde "Öneri hazırlanıyor..." yazar ve "AI özeti" düğmesi kapanır.
2. `await` cevabı beklerken ekran donmaz; Admin listeyi kullanmaya devam eder.
3. Bu sırada başka talep seçilirse ya da ekran kapanırsa istek iptal edilir. Böylece bir talebin önerisi başka talebin altında görünmez.

### Bilmen gereken kararlar

- **Kalan hak, seçili talep düşülmüş haldedir.** Bekleyen talep de haktan sayılır (İZ6).
- **Anahtar boşsa da `Program.cs` aynı nesneleri kurar.** Yedeğe geçme kararı yalnızca `FallbackAiAssistant` içindedir.
- **Maskeleme her şeyi yakalayamaz.** E-posta, 9 ve daha fazla haneli sayılar, talep sahibinin adı ve kullanıcı adı gizlenir. Açıklamada başka birinin adı ya da sağlık bilgisi geçerse tanınmaz; paneldeki uyarı bu yüzden vardır.
- **Modele, açıklamadaki talimatlara uymaması söylenir.** Personel "bunu onayla" yazsa bile model bunu yalnızca bilgi saymalıdır. Bu kesin bir koruma değildir; asıl koruma, asistanın onaylama yetkisinin olmamasıdır.
- Model adı `appsettings.json` içindeki `Gemini:Model` ayarıdır. Model kapatılırsa kod değişmez, yalnızca ayar değişir.
- Bu adımda yeni tablo ya da migration yoktur.

### Sunumda sorulabilecek sorular

**1. Çok biçimlilik yapay zekâ tarafında nerede?**
`GeminiAssistant`, `RuleBasedAssistant` ve `FallbackAiAssistant` aynı `IAiAssistant` arayüzünü uygular. Servis `_assistant.SummarizeAsync(...)` der; hangi sınıfın çalıştığını bilmez.

**2. Dekoratör nedir, neden kullandınız?**
Bir nesneyi aynı arayüzle sarıp ona yeni davranış eklemektir. `FallbackAiAssistant` Gemini'yi sarar ve "olmazsa yedeğe geç" davranışını ekler. Böylece `GeminiAssistant` yedeği, ekran da hata türlerini bilmek zorunda kalmaz.

**3. Yapay zekâ izni kendisi onaylayabilir mi?**
Hayır. `IAiAssistant` yalnızca metin döndürür; onaylayan ya da reddeden bir metodu yoktur. Karar `LeaveService` üzerinden, Admin düğmeye basınca verilir.

**4. İnternet yoksa ne olur?**
`GeminiAssistant` bağlantı hatasını `AiServiceException`'a çevirir, `FallbackAiAssistant` bunu yakalar ve yedek asistan cevap verir. Panelde yedeğin cevapladığı yazar.

**5. `async` ve `await` ne işe yarıyor?**
Cevap birkaç saniye sürebilir. `await` beklerken ekranı çalıştıran iş parçacığını serbest bırakır; pencere donmaz.

### Rapor için paragraf: yapay zekâ kullanımı

> Uygulamada yapay zekâ, yöneticinin bekleyen izin taleplerini değerlendirmesine yardım eden bir öneri asistanı olarak kullanılmıştır. Yönetici "AI özeti" düğmesine bastığında Google Gemini servisi 2-3 cümlelik Türkçe bir değerlendirme üretir; onay ve ret kararı her zaman yöneticiye aittir. Servise yalnızca izin türü, tarihler, gün sayısı, kalan izin hakkı, aynı departmanda o tarihlerde izinli kişi sayısı ve yıllık izinlerde personelin açıklaması gönderilir. Personelin ad, soyad, kullanıcı adı, e-posta ve şifre alanları gönderilmez; açıklama metninde geçen talep sahibine ait ad, e-posta ve uzun numaralar gizlenir, hastalık izinlerinde açıklama hiç gönderilmez. API anahtarı tanımlı değilse, internet yoksa ya da servis 15 saniye içinde cevap vermezse, aynı arayüzü uygulayan kural tabanlı yedek asistan devreye girer ve bu durum ekranda belirtilir. API anahtarı ayar dosyasında tutulur ve GitHub deposuna eklenmez.

## Adım 7 - bilinen sorunlar

Hata taraması geçici bir test veritabanında yapıldı; gerçek `perfac` veritabanına dokunulmadı. Aşağıdakiler bulundu ama düzeltilmedi.

| Sorun | Ne oluyor | Durum |
| --- | --- | --- |
| Yavaş açılış | Giriş ekranı yaklaşık 12-13,5 saniyede geliyor | Süre MySQL'i beklemekle geçmiyor. Ölçümler, zamanın çoğunun .NET'in DevExpress ve EF Core kodunu açılışta derlemesine (JIT) gittiğini gösteriyor. En büyük parçalar: EF modeli yaklaşık 3 sn, tema yaklaşık 4 sn, giriş formu yaklaşık 3 sn. Migration ve başlangıç verisi kontrolü toplam yaklaşık 1-1,5 sn |
| MySQL kapalıyken bekleme | Ekran, hata mesajından önce yaklaşık 3 saniye donuyor | Program çökmüyor (H2); bağlantı denemesi arayüzle aynı iş parçacığında yapılıyor |
| MySQL kapalıyken onaylı işlemler | "Pasife al" gibi bir işlemde aynı hata iki kez çıkabilir: biri işlemden, biri listenin yenilenmesinden | Kod okunarak bulundu, ekranda denenmedi |
| Çok ileri tarihli izin | 9999 gibi bir yıl için izin talebi kabul ediliyor | Üst sınır yeni bir iş kuralı gerektirir; `mimari.md`'de böyle bir kural yok |
| Bitiş tarihi kendiliğinden ilerlemiyor | Başlangıç bitişten sonraya alınınca gün sayısı 0 görünüyor | Hatalı talep kaydedilmiyor; "Gönder"e basınca uyarı çıkıyor (İZ1) |
| Türkçe harfli e-posta | `çağrı@ornek.com` geçerli sayılıyor | Çoğu e-posta servisi böyle adres vermez; kural eklenmedi |
| Profilim ekranı | Yalnızca başlık vardı | "Görünüm" adımında yapıldı |
| DevExpress deneme sürümü | Test programında "About DevExpress" penceresi açıldı; tam derlemede DX1000 uyarısı çıkıyor | Kod hatası değil, lisans durumu. Deneme süresinin sunum gününü kapsadığı kontrol edilmeli |

**Taramada denenmeyenler:** gerçek Gemini anahtarıyla AI özeti (yalnızca yedek asistan denendi), "Çıkış yap" ve pencereyi kapatma akışı, programın MySQL kapalıyken ya da `appsettings.json` olmadan ilk açılışı, evrakı dış programda açma ve indirme. Sağ tık menüsünün Türkçe yazıları eklendi ama ekranda kontrol edilmedi.

## Görünüm

Bu adımda iş kuralları ve veritabanı şeması değişmedi. Ekranların görünüşü yenilendi, ana sayfa panosu ile "Profilim" ekranı yapıldı. Servislere yalnızca üç salt okunur sorgu eklendi.

### Hangi ekranda hangi DevExpress kontrolü var, neden

| Ekran | Kontrol | Neden |
| --- | --- | --- |
| Bütün program | WXI teması + `SvgPalette` (`AppTheme`) | Renkler tek sınıfta durur; renk değişince bütün ekranlar değişir |
| Giriş | `LayoutControl` + `BrandPanel` (kendi çizimimiz) | Solda form, sağda indigo geçişli tanıtım alanı. Resim dosyası yok |
| Pano ve kişi kartı | `CardPanel` (kendi sınıfımız) | Yuvarlak köşeli ve gölgeli beyaz kart |
| Ana pencere | `AccordionControl`, `HamburgerMenu` görünümü | Koyu kenar menü. Menü simge şeridine daralır. Hangi rolün hangi ekranı gördüğü eskisi gibi `OpenScreen`'de denetlenir |
| Ana sayfa | `TileControl` | Sayı kartları; karta basınca ilgili ekran açılır |
| Ana sayfa (Admin) | `ChartControl`, halka grafik | Kimin ne kadar yıllık izni kaldığını gösterir. Dilimde ad ve gün yazar |
| Ana sayfa ve Profilim (Personel) | `ProgressBarControl` (`LeaveUsageCard`) | Tek kişinin izin kullanımı için grafik gerekmez |
| Listeler | `GridControl` + `GridStyle` + `Badge` | Durum, yuvarlak köşeli renkli bir rozette yazar; renge ek olarak yazıyla da okunur. `GridFormatRule` hücrenin tamamını boyadığı için bırakıldı |
| Personeller | `GridView` gruplaması | Departmana göre açılır kapanır gruplar; başlıkta departman adı ve kişi sayısı. Satırda kalan izin rozeti ve "Kartı Gör" düğmesi |
| Listeler | `SearchControl` | Arama kutusu önceden vardı, korundu |
| Listeler | `RepositoryItemMemoEdit` + `RowAutoHeight` | Uzun adlar kesilmez, alt satıra geçer |
| Formlar (personel, departman, izin, red, evrak, şifre) | `LayoutControl` (`EditForm`) | Ad ve kutular kendiliğinden hizalanır; zorunlu alanın adında kırmızı `*` vardır |
| Formlar ve giriş | `DXValidationProvider` (`FormRules`) | Hatalı alanın yanına simge koyar. Simgeyi içeride `DXErrorProvider` ile çizer, bu yüzden ayrıca eklenmedi |
| Profilim ve "Kartı Gör" penceresi | `PersonCardView` (`PersonCard`, `LeaveUsageCard`, `LeaveHistoryCard`) | İki yerde aynı bileşen: solda bilgiler, üstte kalan izin, sağda izin geçmişi tablosu. Salt okunur |

### Yetki nerede denetleniyor

| Metot | Kim çağırabilir | Ne döner |
| --- | --- | --- |
| `LeaveService.GetAllBalances` | Yalnızca Admin (`AdminGuard`) | Aktif personelin kalan yıllık izni |
| `ProfileService.GetOwn` | Yalnızca personel (`EmployeeGuard`) | Çağıranın kendi kaydı. Metot başka bir Id almaz, yani başkasının kaydı istenemez |
| `ProfileService.GetForAdmin` | Yalnızca Admin (`AdminGuard`) | Seçilen personelin kartı ve bütün izin geçmişi. "Kartı Gör" bunu çağırır |

### Palet

Bütün renkler `AppTheme`'dedir. Zemindeki, menüdeki ve rozetlerdeki yazıların karşıtlığı en az 4,5:1 olacak şekilde ölçüldü.

| Yer | Renk |
| --- | --- |
| Vurgu (düğme, başlık, seçili menü) | `#4F46E5` |
| Kenar menü | `#1E1B4B` |
| Zemin / kart / ana yazı | `#F5F5FB` / beyaz / `#1F2937` |
| Bekliyor / Onaylandı / Reddedildi | `#F5B83D` / `#34B27B` / `#E5646E`; üstlerinde koyu yazı |

### "Kartı Gör" adım adım

1. `GridView.RowCellClick` tıklanan hücreyi bildirir; düğme sütunuysa `UsersControl.ShowCard` çalışır.
2. `ShowCard`, `ProfileService.GetForAdmin`'i çağırır. Servis önce çağıranın Admin olduğuna bakar, değilse `BusinessRuleException` fırlatır.
3. Servis kişiyi, departman adını, kalan izni ve izin geçmişini `EmployeeProfile` içinde döner.
4. `PersonCardForm` bu bilgiyi `PersonCardView`'a verir. Pencerede kayıt değiştiren düğme yoktur.

### Formlarda hata nasıl gösteriliyor

1. "Kaydet"e basılınca `FormRules.Validate` bütün alanlara bakar.
2. Hatalı alanların yanında simge çıkar. İlk hatanın metni düğmelerin üstünde yazar ve imleç o alana gider.
3. Kullanıcı alanı düzeltince `Recheck` simgeyi siler ve varsa sıradaki hatayı yazar. Yalnızca hatalı görünen alanlara bakar; boş alanlar yazarken kızarmaz.
4. Form kurallarını geçen kayıt servise gider. Servisin hatası ("bu kullanıcı adı zaten kullanılıyor" gibi) eskisi gibi mesaj kutusunda çıkar.

Kuralların kendisi değişmedi, yalnızca gösterimi değişti. `ChangePasswordForm` aynı pencere düzenini tekrar yazıyordu; artık o da `EditForm`'dan türüyor.

### Bilmen gereken kararlar

- **Grafikte en çok 8 dilim var.** Daha kalabalıksa ilk 7 kişi ve "Diğer (n kişi)" gösterilir; çok dilimde renkler ayırt edilemez. Renkler, renk körlüğü için hazırlanmış bir denetim betiğiyle seçildi.
- **İzni 0 gün kalan kişi dilim olamaz.** Bu kişiler grafiğin altında "İzin hakkı kalmayanlar" satırında yazar.
- **Pencerenin en küçük boyu 900x560 oldu** (önceden 800x500). Daha küçük pencerede pano sığmıyor.
- **`DevExpress.Win.Charts` paketi eklendi.** Grafik için gerekli; sürümü diğer DevExpress paketiyle aynı.

- **Admin hesaplarında "Kartı Gör" yok.** Yıllık izin hakkı yalnızca personelde bulunur. Pasif personelin kartı açılır ama listede kalan izin rozeti çıkmaz.
- **Üstteki özet rozeti listeyi sayar.** Admin ve pasif hesaplar da sayıya girer; departman filtresi değişince sayı da değişir, arama değiştirmez.

### Karşılaşılan sorunlar

| Sorun | Neden | Çözüm |
| --- | --- | --- |
| Menünün üst şeridi beyaz kaldı | Şerit rengini temadan alıyor, `BackColor`'ı dinlemiyor | `Header.Paint` olayında üstüne koyu zemin ve simge çizildi |
| Grup başlığı seçiliyken düğmeler gruptaki ilk kişiye uygulanabilirdi | `GetFocusedRow` grup satırında da kayıt verebiliyor | `SelectedRecord` grup satırında null döner, düğmeler kapanır |
| Gizli "Kullanıcı adı" sütununda arama sonuç vermedi | DevExpress yalnızca görünür sütunlarda arar | Sütun görünür bırakıldı |
| Düğme kenarları siyah çıktı | Paletin boş renkleri de kopyalanıyordu | Boş renkler atlandı |
| Grafik paketi eklenince proje derlenmedi | Paket WPF'i de açıyor; `System.IO` ve `System.Net.Http` artık kendiliğinden eklenmiyor | İkisi `PerFac.csproj`'a `Using` olarak yazıldı |
| Kartlar ilk anda görünmedi | `TileControl` açılış animasyonu | Animasyon kapatıldı |
| Küçük pencerede kaydırma çubuğu çıkmadı | `AutoScrollMinSize` ekran ölçeğine göre büyümüyor (%125) | `LogicalToDeviceUnits` kullanıldı |
| "Personel ekle" penceresinde "Vazgeç" kesildi | Yeni yazı tipi daha yüksek | Pencere uzatıldı |

Bilinen küçük eksik: pencere en dar hâldeyken çok uzun bir adın grafikteki gün sayısı kesilebilir. Fare dilimin üstüne gelince tam yazı görünür.

### Kullanılan yapay zekâ araçları

- **dx-winforms skill'leri:** `accordion`, `charts`, `data-grid`, `layout`, `editors`.
- **dxdocs MCP sunucusu:** tema renkleri, `TileControl` ve halka grafik belgeleri. Özel palet (`SvgPalette`) için arama sonuç vermedi; bu kısım çalıştırılıp denenerek doğrulandı.
- **dataviz skill'i:** grafik renklerinin denetimi.

### Nasıl denendi

Denemeler geçici bir MySQL veritabanında, başlangıç kullanıcılarıyla yapıldı; gerçek `perfac` veritabanına dokunulmadı. Ekran görüntüleri bir yardımcı programla alındı. Yetki retleri, karta basınca ekran açılması ve onay akışı aynı programla denendi. Formların boş ve hatalı hâlleri, şifre değiştirme ve giriş de böyle denendi. `PerFac.exe` bu veritabanıyla giriş ekranına kadar açıldı.

**Denenmeyenler:** giriş formuna elle yazarak girmek, farenin üstüne gelince çıkan renkler, gerçek Gemini cevabı, %125 dışındaki ekran ölçekleri. "Kartı Gör" tıklaması programın içinden gönderilen fare iletisiyle denendi, gerçek fareyle denenmedi.

## Adım 7b: şifre sıfırlama, denetim kaydı ve raporlar

Bu adımda bir yeni tablo (`AuditLogs`) eklendi; eski dört tablo değişmedi. Üç yenilik de yalnızca Admin'e açıktır ve yetki serviste denetlenir.

### Şifre sıfırlamada ne vardı, ne eklendi

| Zaten vardı | Bu adımda eklendi |
| --- | --- |
| "Geçici şifre ver" düğmesi ve yalnızca Admin'in çağırabildiği `UserService.ResetPassword` | Şifre artık rastgele üretiliyor. Önceden herkese `appsettings.json`'daki aynı şifre veriliyordu |
| BCrypt özeti ve `MustChangePassword` bayrağı | Şifre Admin'e bir kez gösteriliyor (`TemporaryPasswordForm`). Önceden ekranda hiç görünmüyordu |
| İlk girişte zorunlu şifre değiştirme (G1) | Giriş ekranında "Şifremi unuttum" bilgisi |

Yeni personel eklenirken verilen ilk şifre değişmedi; hâlâ `Seed:TemporaryPassword` ayarından gelir.

### Sınıflar ve OOP kavramları

| Sınıf | Görevi | OOP kavramı |
| --- | --- | --- |
| `TemporaryPassword` | 12 karakterlik rastgele şifre üretir; G2 kuralına uyar | Statik yardımcı sınıf |
| `TemporaryPasswordForm` | Şifreyi bir kez gösterir | Kalıtım: `AppForm` |
| `AuditLog` | Kim, ne zaman, hangi işlemi, kime yaptı | Kapsülleme: bütün `set`'ler `private`, değiştiren metot yok |
| `IAuditRepository` | Yalnızca `Add` ve `Search` | Arayüz: `IRepository<T>`'den türemez, çünkü kayıt güncellenmemeli |
| `AuditRepository` | Sorguyu yazar, eklemeyi hazır alır | Kalıtım ve generic: `Repository<AuditLog>` |
| `IAuditService`, `AuditService` | Kaydı yazar, Admin'e listeler | Arayüz, constructor injection |
| `AuditLogControl` | Filtreli, salt okunur liste | Kalıtım ve generic: `RecordListControl<AuditLog>` |
| `IReportService`, `ReportService` | Üç rapor | Arayüz; `ILeaveService`'i yeniden kullanır |
| `DepartmentUsage`, `MonthlyUsage`, `EmployeeUsage` | Rapor satırları | Değişmez `record`; kalan gün ve ortalama hesaplanan özelliktir |
| `ReportsControl`, `BarChart` | Grafik, tablo ve Excel düğmesi | Ortak grafik ayarı tek yerde |

### Denetim kaydı nasıl yazılıyor

1. Servis işini eskisi gibi yapar: yetki, kurallar, veritabanına kayıt.
2. İşlem başarılıysa `_audit.Record(...)` çağrılır. Hata veren işlem kayda geçmez.
3. `AuditService` işlemi yapanı, türünü, kime yapıldığını ve kısa bir açıklamayı `AuditLogs` tablosuna ekler.

Kaydedilen işlemler: izin onayı ve reddi, evrak yükleme (hastalık izniyle gelen rapor dahil) ve silme, personel ekleme ve pasife alma, şifre sıfırlama. Personel bilgisi düzenleme, yeniden aktifleştirme, izin iptali ve departman işlemleri kaydedilmez.

**Kayda hiç yazılmayanlar:** parola, geçici şifre, API anahtarı, izin açıklaması, red gerekçesi, izin türü ve evrakın dosya adı. Son dördü sağlık bilgisi içerebilir.

### Raporlar

| Rapor | Veri nereden geliyor |
| --- | --- |
| Departman izin kullanımı | `LeaveService.GetAllBalances` → `LeaveBalance.Calculate`; sonuç departmana göre toplanır |
| Aylık izin dağılımı | `LeaveRepository.GetMonthlyTotals`: MySQL'de `JOIN` ve `GROUP BY` |
| En çok ve en az izin kullananlar | Yine `LeaveBalance`; her grupta en çok 5 kişi |

Üç rapor da aktif personelin **onaylı ve bekleyen** izinlerini sayar. Böylece sayılar İZ6'daki kalan izin hesabıyla aynı çıkar.

### Kararlar

- **Denetim kaydı yazılamazsa asıl işlem geri alınmaz.** Kayıt, işlem tamamlandıktan sonra yazılır. Hata gösterilseydi kullanıcı işlemin olmadığını sanırdı; şifre sıfırlamada yeni şifre hiç görülemezdi. Bedeli: veritabanı tam o anda kapanırsa o işlemin kaydı eksik kalır.
- **`AuditLogs.UserId`, `Users` tablosuna bağlıdır.** Kullanıcılar silinmediği için bağlantı hiç kopmaz. `Target` ise metindir; kişinin adı sonradan değişse de kayıtta o günkü adı durur.
- **Ay değişimine denk gelen izin başladığı aya yazılır.** 30 Ocak - 3 Şubat izninin bütün günleri Ocak'ta görünür; ekranda da yazar.
- **"En çok" grubu listenin yarısını geçmez.** Az personelde aynı kişi iki grupta birden çıkmasın diye.
- **Excel yetkisi ayrıca denetlenir.** Düğmeye basılınca `ReportService.EnsureCanExport` yetkiyi yeniden sorar.

### Migration ve gerçek veritabanı

`Program.cs` açılışta `Database.Migrate()` çağırır. Yani bu sürüm **bir kez açılınca** `AddAuditLog` migration'ı bağlı olduğu veritabanına kendiliğinden uygulanır. İlk açılıştan önce `perfac` veritabanının yedeği alınmalıdır.

### Sunumda sorulabilecek sorular

**1. Admin, personelin şifresini görebiliyor mu?**
Hayır. Veritabanında yalnızca BCrypt özeti var ve özetten şifreye dönülmez. Admin yalnızca yeni üretilen geçici şifreyi bir kez görür; personel ilk girişte onu değiştirmek zorundadır.

**2. Neden `Random` değil `RandomNumberGenerator`?**
`Random`'ın ürettiği sayılar tahmin edilebilir. `RandomNumberGenerator` işletim sisteminin güvenli rastgele kaynağını kullanır.

**3. Denetim kaydı neden değiştirilemiyor?**
`AuditLog`'un `set`'leri `private`, `IAuditRepository`'de de güncelleme ve silme metodu yok. Programın hiçbir ekranı kaydı değiştiremez. Veritabanına doğrudan bağlanan biri değiştirebilir; buna karşı ayrı bir önlem yok.

**4. Kaydı neden form değil servis yazıyor?**
Aynı servisi başka bir ekran çağırsa da kayıt yazılsın diye. Yetki kontrolünün serviste olmasıyla aynı neden.

**5. `JOIN` ve `GROUP BY` nerede?**
`LeaveRepository.GetMonthlyTotals` içinde. LINQ sorgusunu EF Core SQL'e çevirir; toplama MySQL'de yapılır, programa yalnızca sonuç satırları gelir.

**6. Raporlar kalan izni yeniden mi hesaplıyor?**
Hayır. Pano, personel listesi ve raporlar aynı `LeaveBalance.Calculate` metodunu kullanır. Kural değişirse tek yer değişir.

### Nasıl denendi

Ayrı bir portta açılan geçici MySQL sunucusunda denendi; gerçek `perfac` veritabanına bağlanılmadı. Önce eski şema ve başlangıç verisi kuruldu, sonra yeni migration uygulandı: eski dört tablonun şeması ve verisi aynı kaldı. Bir yardımcı program servisleri çağırdı (yetki retleri, 11 denetim kaydı, gizli bilgi araması, filtreler, rapor sayılarının SQL ile karşılaştırılması), ekran görüntülerini aldı ve üç Excel dosyasını üretti.

**Denenmeyenler:** düğmelere gerçek fareyle basmak, "Şifremi unuttum" mesaj kutusu, dosya kaydetme penceresi, Excel'de açma, grafikte fareyle çıkan bilgi.

**Bilinen durum:** DevExpress deneme sürümü, Excel dosyasına kendi "For evaluation purposes only" satırlarını ekliyor. Kod hatası değil; lisans kaydedilince kalkması beklenir.

**Kullanılan araçlar:** dx-winforms `charts` ve `data-grid` skill'leri; dxdocs MCP ile Excel dışa aktarma, sütun grafiği ve bağlantı etiketi belgeleri.

## Adım 8 - Görünüm

- **Renkler:** zemin `#0F1115`, vurgu turuncu `#FF7A1A`, yazı `#C9CED8`. Hepsi `AppTheme` içinde; yukarıdaki "Görünüm" bölümünde anlatılan eski renklerin yerine geçti. Skin: WXI, koyu palet (Darkness).
- **Cam etkisi taklittir:** `Backdrop` ışık lekeli resmi bir kez üretir, `CardPanel` üstüne yarı saydam koyu dolgu sürer. Tablolar okunsun diye düz koyu bırakıldı.
- **Giriş arka planı sabit resimdir:** `Resources/giris_background.jpg` programa gömülüdür. Önce baloncuk animasyonu, sonra video denendi; eski bilgisayarda kastığı için ikisi de kaldırıldı.
- **Ekran geçişi hızı:** cam arka plan her geçişte onlarca kez çizilir. `Graphics.DrawImage` yavaş kaldığı için `Backdrop` resmi `BitBlt` ile kopyalar; `MainForm.ShowControl` da ara çizimleri durdurur. Tam ekranda ana sayfa 1,8 saniyeden 0,6-0,8 saniyeye, Departmanlar 0,67 saniyeden 0,2 saniyeye indi.
- **Giriş kutusundaki imleç** de biraz işlemci kullanır; bu DevExpress'in kendi solma efektidir, denenen ayarlarla kapanmadı.
- **"Yaklaşan izinler" (admin):** servisler değişmesin diye her aktif personelin kartı ayrı ayrı okunur. Personel sayısı çok artarsa tek sorguluk bir servis metodu gerekir.
- **Atlananlar:** personelin kart/tile görünümü, Kanban ve açılış ekranı (splash); isteğe bağlıydı, öncelik altı ekrandaydı.

## Adım 9: şifre talebi

Önceden "Şifremi unuttum" yalnızca "yöneticinize başvurun" diyordu; Admin'in programdan haberi olmuyordu.

### Akış

1. Personel giriş ekranında "Şifremi unuttum"a basar, kullanıcı adını yazıp talep gönderir.
2. Admin ana sayfada "Şifre talebi" kutusunu, Personeller'de kişinin satırında "Şifre istiyor" rozetini görür. Bekleyen talep yoksa ikisi de görünmez.
3. Admin kişinin gerçekten o olduğunu doğrular, "Geçici şifre ver"e basar ve şifreyi kişiye iletir.
4. Talep kapanır; kişi ilk girişte yeni şifre belirler (G1).

### Veritabanı

`AddPasswordRequest` migration'ı `Users` tablosuna boş bırakılabilen tek bir sütun ekler: `PasswordRequestedAt`. Program açılırken kendiliğinden uygulanır, eski kayıtlar değişmez. Kişi başına en fazla bir bekleyen talep olduğu için ayrı tablo gerekmedi.

### Olası sorular

- **Neden kayıtsız kullanıcı adında da aynı mesaj çıkıyor?** Giriş yapmamış biri, deneyerek kimlerin kayıtlı olduğunu öğrenmesin (G3 ile aynı düşünce).
- **Başkası benim adıma talep açarsa?** Şifre değişmez, eski şifre çalışmaya devam eder; talep yalnızca Admin'e haber verir. Onay penceresi Admin'e kimliği doğrulamasını hatırlatır.
- **Talep ne zaman kapanır?** Geçici şifre verilince, kişi giriş yapınca, şifresini değiştirince ya da pasife alınınca. Bu kural `User` sınıfının içindedir (kapsülleme: `PasswordRequestedAt` dışarıdan yazılamaz).
- **Tek Admin şifresini unutursa?** Talep açabilir ama onu görecek başka Admin yoktur. Bu yüzden ikinci bir Admin hesabı önerilir.

**Bilinen sınır:** Admin'in ekranı kendiliğinden yenilenmez; yeni talep, ana sayfa ya da Personeller yeniden açılınca görünür.

## Adım 10: PDF çıktısı ve kurulum paketi

### PDF çıktısı

Raporlar, Personeller ve Denetim kaydı ekranlarında "PDF'e aktar" düğmesi var.

| Parça | Görevi |
| --- | --- |
| `PdfExport.Save` | Dosya yerini sorar, PDF'i yazar, "Dosyayı aç" seçeneği sunar; bütün ekranlar bunu kullanır |
| `PdfExport.PrepareView` | Tablonun yalnızca baskıda geçerli renkleri (DevExpress `AppearancePrint`) |
| `BarChart.CreateForPrint` | Ekrandaki grafiğin beyaz kâğıda göre renklendirilmiş kopyası |
| `RecordListControl.AddPdfButton` | Liste ekranlarının ortak PDF düğmesi (kalıtım) |

- **Belge nasıl kuruluyor?** DevExpress `CompositeLink` üç parçayı alt alta koyar: başlık, grafik (varsa) ve tablo. Alt bilgide sayfa numarası yazar.
- **Yetki yine serviste.** Raporlar `ReportService.EnsureCanExport`'u çağırır. Liste ekranları PDF'ten önce listeyi servisten yeniden okur; servis Admin değilse reddeder.
- **Ekranda ne varsa o çıkar.** Filtre ve arama PDF'e de uygulanır; arama varsa başlığın altında yazar. Resim, "Kartı Gör" ve "Şifre talebi" sütunları PDF'e girmez.
- **Türkçe harfler:** Segoe UI yazı tipi PDF'in içine gömülür, bu yüzden her bilgisayarda aynı görünür.
- **Dosya başka programda açıksa** tek bir mesaj çıkar. PDF önce bellekte hazırlandığı için yarım dosya kalmaz.

**Karşılaşılan sorun (raporda kullanılabilir):** Denetim kaydının ilk PDF'inde satırlar koyu çıktı. Satır rengini veren `RowStyle` olayı baskıda da çalışıyordu. Olay artık `GridControl.IsPrinting` doğruyken renk vermiyor.

### Kurulum paketi nasıl üretilir

1. Inno Setup bir kez kurulur: `winget install JRSoftware.InnoSetup`
2. Proje klasöründe: `powershell -ExecutionPolicy Bypass -File kurulum\yayinla.ps1 -Setup`
3. Sonuç: `kurulum\cikti\PerFac-Setup-1.0.exe`. Klasör `.gitignore`'dadır, repoya girmez.

`-Setup` yazılmazsa yalnızca yayın klasörü (`kurulum\cikti\uygulama`) üretilir. Yayın .NET 8'i de içerir; hedef bilgisayara .NET kurmak gerekmez. Yayın klasöründe `appsettings` dosyası bulunursa betik durur.

### Kurulum ne yapıyor

- MySQL sunucusu, port, veritabanı adı, kullanıcı ve parolayı sorar; `appsettings.json`'u o anda üretir. Parola pakette ve repoda yoktur.
- **Geçici şifre** de sorulur: veritabanı boşsa ilk `admin` hesabı bununla oluşur (G1), sonradan eklenen personel de ilk kez bununla girer.
- Gemini anahtarı boş bırakılabilir; o zaman kural tabanlı asistan çalışır.
- Kullanıcının kendi klasörüne kurulur (`%LOCALAPPDATA%\Programs\PerFac`). Yönetici izni gerekmez ve bilgisayardaki diğer standart kullanıcılar parolanın yazıldığı dosyayı okuyamaz.
- Üstüne yeniden kurulurken eski ayarlar korunabilir ya da yeniden girilebilir.
- Kaldırınca program ve `appsettings.json` silinir. Veritabanına ve `%APPDATA%\PerFac\Evraklar` klasöründeki evraklara dokunulmaz.

- Sessiz kurulum: `PerFac-Setup-1.0.exe /VERYSILENT /SUPPRESSMSGBOXES /AYARLAR="C:\yol\ayarlar.ini"`. Parola komut satırında ve kurulum günlüğünde görünmesin diye dosyadan okunur; dosyanın biçimi `PerFac.iss` içinde yazar. Dosyada parola durduğu için kurulumdan sonra silinmelidir.

### Nasıl denendi

Ayrı portta açılan geçici bir MySQL sunucusunda, sahte değerlerle denendi; gerçek `perfac` veritabanına bağlanılmadı.

- **PDF:** üç rapor, 44 kişilik Personel listesi ve 41 satırlık Denetim kaydı üretildi; Türkçe harflere, sayfa numarasına ve gömülü yazı tipine bakıldı. Dosya başka programda açıkken çıkan mesaj denendi.
- **Kurulum:** sessiz ve pencereli kurulum, boş ve hatalı alan uyarıları, üstüne kurulum ve kaldırma denendi. İçinde `;`, tırnak, `\` ve Türkçe harf olan bir parolayla program veritabanına bağlandı. Kaldırınca klasör ve kısayollar silindi.
- **Denenmeyenler:** "Dosyayı aç" düğmesi, PDF'i kâğıda basmak ve setup'ı .NET kurulu olmayan başka bir bilgisayarda çalıştırmak.

### Bilinen sınırlar

- **MySQL pakette yok.** MySQL 8, veritabanı ve kullanıcısı önceden hazır olmalı. Tabloları program ilk açılışta kendisi kurar.
- **DevExpress deneme sürümüyle derlendi.** Program açılırken DevExpress'in tanıtım penceresi çıkabilir. Derleme uyarısı (DX1000) deneme sürümünün yeniden dağıtılamayacağını söyler; paket ders teslimi dışında paylaşılmadan önce lisans gerekir.
- **Setup dosyası imzasızdır.** Windows SmartScreen "bilinmeyen yayımcı" uyarısı gösterebilir.
- Parola `appsettings.json` içinde düz metin durur; dosyayı yalnızca kuran kullanıcı ve yöneticiler okuyabilir.
- PDF'te grafik vektör çizimdir; grafiğin içindeki yazı aranamaz, aynı sayılar tabloda aranabilir.

## İleride eklenebilecekler

Bunlar bilerek bu sürümün dışında bırakıldı; raporun "gelecek çalışmalar" bölümünde kullanılabilir.

- **Geçici şifreyi e-postayla iletmek:** şu an Admin şifreyi yüz yüze ya da telefonla iletir. Küçük işyerinde bu yeterlidir ve kimlik kontrolü aynı görüşmede yapılır. Personel farklı şehirlerdeyse ya da sayısı çok artarsa e-posta mantıklı olur. Gerekenler: `User` sınıfına e-posta alanı ve migration, gönderen bir hesap (şifresi repoya yazılmaz) ve internet. Program içi mesaj çözüm değildir, çünkü giriş yapamayan kişi mesajı göremez.
- **Geçici şifreyi SMS ile iletmek:** telefon alanı (`Phone`) var ama boş bırakılabiliyor. Ücretli bir SMS hizmeti gerekir.
- **Yeni talebin ekrana kendiliğinden düşmesi:** ana sayfa belli aralıklarla yenilenebilir. Şu an Admin talebi sayfayı yeniden açınca görür.
- **"Yaklaşan izinler" için tek sorgu:** şu an her aktif personelin kartı ayrı okunur; personel sayısı çok artarsa tek sorguluk bir servis metodu gerekir.
