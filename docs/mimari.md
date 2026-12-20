# PerFac Mimari Dokümanı v2 (OOP Dönem Projesi)

Aralık 2026

## Özet ve kararlar

PerFac, bir işyerinde personel, izin ve evrak bilgilerini tutan bir Windows Forms masaüstü uygulamasıdır. Hocanın föyü (Visual Studio + DevExpress + GitHub + yapay zekâ zorunlu) geldiği için önceki WPF planı bırakıldı; sunum 21 Aralık 2026 Pazartesi; iç hedef: kodu 19 Aralık'ta bitirmek.

| Konu | Karar | Neden |
| --- | --- | --- |
| Arayüz | Windows Forms + DevExpress | Föy 2.1 ve 2.2 zorunlu kılıyor; düz WinForms kontrolleri tek başına yetmez |
| Dil ve IDE | C#, Visual Studio 2022 (föy 2026 önerir, 2022 de uygun) | Föy 2.1 |
| Veritabanı | MySQL + Entity Framework Core | Föy MySQL'e izin veriyor, EF Core öneriyor; SQLite kullanılmıyor |
| Roller | Admin ve Personel | kısa sürede bitebilmesi için |
| Kayıt | Kendi kendine kayıt yok; kullanıcıyı admin ekler | Güvenlik kuralı ve iş yükü azalır |
| Kapsam | Genel bir işyeri programı; tek kurulumda tek işyeri | Çoklu şirket desteği gereksiz |
| Yapay zekâ | İzin talebi değerlendirme asistanı (küçük) | Föy 2.5 |
| Sürüm kontrolü | GitHub, her adımda ayrı commit | Föy 2.4; 10 puan |
| Geliştirme | Kodu Claude Code yazar, sen her adımı çalıştırıp test eder ve anlarsın | Raporda yapay zekâ kullanımını belirtmen gerekiyor |

Föyde bir çelişki var: 2.5 yapay zekâyı zorunlu diyor, puan tablosu ise +10 bonus olarak veriyor. Bu plan onu yapar; zaman daralırsa feda edilecek ilk parça odur. Aynı konuyu en fazla 3 öğrenci seçebiliyor; konu seçildi ve sınıf listesine yazıldı.

## Kapsam

Uygulama iki rol için personel kaydı, izin akışı ve evrak yükleme sağlar; diğer her şey bu sürümün dışındadır.

| Yapılacak | Yapılmayacak |
| --- | --- |
| Kullanıcı adı ve şifreyle giriş, şifre değiştirme | Kendi kendine kayıt ("Kayıt ol" düğmesi yok) |
| Admin: personel ekle, güncelle, pasife al | Amir, İK, Müdür rolleri |
| Admin: departman ekle ve güncelle | Acil çıkış, vardiya, arka plan servisi |
| Personel: yıllık ve hastalık izni talebi, iptal | Resmi tatillerin izin gününden düşülmesi |
| Admin: izin onayla ve gerekçeyle reddet | Yetki devri, bildirim, toplantı linki |
| Personel: evrak yükleme (yerel klasöre kopyalama) | Google Drive, belge tarama, puantaj Excel'i |
| Admin: evrakları ve eksik evrakları görme | Mobil uygulama, web arayüzü |
| İzin talebi için yapay zekâ özeti | Sohbet botu, SQL üreten yapay zekâ |
| (Vakit kalırsa) izin listesini Excel/PDF'e aktarma | Çok dilli arayüz, çok kiracılı yapı |

Gerçek hayatla bilinçli farklar: yıllık izin hakkı herkes için sabit 14 gündür ve resmi tatiller hesaba katılmaz. Raporda bunu "basitleştirme" diye belirt.

## Teknoloji yığını ve kurulum

Her araç föyde geçen bir gereksinime karşılık geliyor; kurulum adımları en altta.

| Alan | Seçim | Not |
| --- | --- | --- |
| Dil, IDE | C#, Visual Studio 2022 (föy 2026 önerir, 2022 de uygun) | Windows Forms App (.NET 8) |
| Arayüz | DevExpress WinForms | Unified Installer veya NuGet; GridControl, LayoutControl, DateEdit, LookUpEdit, DXValidationProvider |
| Veritabanı | MySQL 8 | Yerel kurulum (XAMPP veya MySQL Installer) |
| ORM | Entity Framework Core + Pomelo.EntityFrameworkCore.MySql | İki paketin ana sürümü aynı olsun (örn. ikisi de 8.x) |
| Şifreleme | BCrypt.Net-Next | Şifre düz metin saklanmaz |
| Yapay zekâ | HttpClient ile bulut API (Gemini veya Claude) | Model adı ayar dosyasından okunur; anahtar repoya girmez |
| Ayarlar | appsettings.json | .gitignore'da; repoda yalnızca appsettings.example.json |
| Sürüm kontrolü | Git + GitHub | README zorunlu |

EF Core ile Pomelo uyumsuzluğu çıkarsa yedek plan SQL Server LocalDB'dir; veri erişimi tek katmanda olduğu için geçiş küçük bir iştir. Bunu önceden karara bağlamak için Adım 1'de ilk migration'ı çalıştırıp kontrol et.

**Kurulum sırası**

1. Visual Studio 2022'ye .NET masaüstü geliştirme yükünü ekle
2. DevExpress deneme sürümünü şimdi kur: 30 günlük süre bitince filigran çıkar, teslim bu sürenin içinde kalır; paketleri NuGet'e yerel klasörden ekle (Program Files\\DevExpress 26.1\\Components\\System\\Components\\Packages)
3. MySQL'i kur, `perfac` adında boş bir veritabanı ve perfac\_app adında ayrı bir kullanıcı oluştur ve yalnızca bu veritabanına yetki ver (uygulamada root kullanma)
4. GitHub'da repo aç, hocayı ekle veya repoyu herkese açık yap
5. Claude'un Code sekmesinde yerel (Local) oturumu proje klasöründe başlat; her adım için ayrı branch aç, çalışınca main'e birleştir

## Veritabanı tasarımı

Veritabanında dört tablo var ve hepsi birbirine bağlı; föy "birden fazla ilişkili tablo" istiyor. Kalıtım sınıfları (Admin/Personel, Yıllık/Hastalık) EF Core'un tek tablo kalıtımıyla (ayrıştırıcı sütun) saklanır.

| Tablo | Ana alanlar | Not |
| --- | --- | --- |
| Departments | Id, Name (benzersiz), IsActive | İçinde aktif personel varsa pasife alınamaz |
| Users | Id, Username (benzersiz), PasswordHash, FirstName, LastName, Email (benzersiz), Phone, Role, DepartmentId, HireDate, IsActive, MustChangePassword, PasswordRequestedAt, AnnualLeaveDays | Role ayrıştırıcı: Admin veya Employee; AnnualLeaveDays yalnızca personelde dolu (varsayılan 14) |
| LeaveRequests | Id, EmployeeId, LeaveKind, StartDate, EndDate, DayCount, Status, Reason, AdminComment, CreatedAt, DecidedAt, DecidedByAdminId | LeaveKind ayrıştırıcı: Annual veya Sick; Status: Pending, Approved, Rejected, Cancelled |
| Documents | Id, EmployeeId, DocumentType, FileName, StoredPath, UploadedAt, LeaveRequestId (boş olabilir) | Dosya veritabanında değil, diskte; yalnızca yolu saklanır |

**İlişkiler**

- Bir departmanda çok kullanıcı olur (Departments 1 → N Users)
- Bir personelin çok izin talebi olur (Users 1 → N LeaveRequests)
- Bir personelin çok evrakı olur (Users 1 → N Documents)
- Bir hastalık izni talebinin en fazla bir rapor evrakı olur (LeaveRequests 1 → 0..1 Documents)
- Karar veren admin kaydı Users'a ikinci kez bağlanır (LeaveRequests.DecidedByAdminId)

**Silme politikası:** personel ve departman silinmez, pasife alınır; geçmiş izin kayıtları kaybolmaz.

**Kalan izin hakkı tabloda tutulmaz.** Her seferinde hesaplanır: hak eksi o yılın onaylı ve bekleyen yıllık izin günleri. Böylece çift düşüm hatası olmaz.

**Başlangıç verisi (seed):** 2 departman, 1 admin, 3 personel, birkaç izin talebi. Sunumda boş ekranla başlamamak için. Seed kullanıcıları migration'a değil kodla (DbSeeder) eklenir ve şifreleri appsettings.json'daki geçici şifreden gelir; repo herkese açık olduğu için hiçbir şifre ya da hash repoda yazılı kalmaz.

ER şemasını rapor için Claude Code'a Mermaid olarak ürettir; raporda şekil olarak kullan. Sınıf diyagramını (UML) da aynı şekilde Mermaid olarak ürettir; raporun 5. başlığında kullan.

## Sınıf yapısı ve OOP

Föyde istenen altı OOP kavramının hepsi projede görünür bir yerde kullanılır; raporun 5. başlığı ve sunumdaki teknik anlatım bu tablodan yazılır.

| Kavram | Projede nerede | Sunumda kurabileceğin cümle |
| --- | --- | --- |
| Sınıf ve nesne | Department, User, LeaveRequest, Document | Her tablo bir sınıftır; satır bir nesnedir |
| Kalıtım | Soyut User → Admin, Employee; soyut LeaveRequest → AnnualLeave, SickLeave | Ortak alanlar üst sınıfta, farklı davranışlar alt sınıfta |
| Çok biçimlilik | LeaveRequest'te soyut RequiresDocument ve DeductsFromQuota; yıllıkta false ve true, hastalıkta true ve false | Servis izin türünü bilmeden aynı metodu çağırır, doğru kural çalışır |
| Kapsülleme | Status'un set'i private; yalnızca Approve, Reject, Cancel değiştirir. Şifre yalnızca PasswordHash olarak durur; Email, tarih ve ad alanları property içinde doğrulanır | Onaylı bir talep dışarıdan tekrar onaylanamaz, sınıf kendini korur |
| Arayüzler | IRepository\<T>, IUserService, ILeaveService, IDocumentStorage, IAiAssistant | Arayüz sözleşmedir; gerçek ve sahte sınıf aynı sözleşmeyi uygular |
| Soyut sınıf | User ve LeaveRequest | Doğrudan örneklenemez, yalnızca özel türler yaratılır |
| Generic | Repository\<T> (Add, GetById, GetAll, Update) | Tek sınıf tüm tablolar için çalışır |
| Koleksiyonlar | List\<LeaveRequest>, Dictionary\<string,int> (departman bazlı izin sayısı özeti) | Hesaplamalar bellekte koleksiyonlarla yapılır |
| İstisna yönetimi | Özel BusinessRuleException; servis kural ihlalinde fırlatır, form try/catch ile yakalayıp mesaj gösterir | Hata kullanıcıya anlamlı mesajla, program çökmeden döner |
| Polimorfik AI | IAiAssistant → GeminiAssistant (ağ) ve RuleBasedAssistant (ağsız yedek) | Anahtar yoksa program yedek sınıfla çalışır |

**Katmanlar:** Forms (arayüz) yalnızca Services'i çağırır; Services yalnızca Repositories'i kullanır; DbContext'e yalnızca Repositories dokunur. Bağımlılıklar Program.cs'te elle (constructor injection) bağlanır; bu öğrenmesi kolay ve yeterlidir.

Sunumda en sık çok biçimlilik ve kapsülleme sorulur; Claude Code'a "bu iki örneği satır satır açıkla" dedirt.

## İş kuralları

Her kural bir numara taşır; Claude Code testleri ve sen demo senaryosunu bu numaralara göre yazıp denersiniz.

| No | Kural |
| --- | --- |
| G1 | İlk açılışta veritabanında kullanıcı yoksa program `admin` hesabını geçici şifreyle oluşturur; ilk girişte şifre değiştirmek zorunludur |
| G2 | Yeni şifre en az 8 karakter, büyük harf, küçük harf ve rakam içerir |
| G3 | Pasif kullanıcı giriş yapamaz; hata mesajı "kullanıcı adı veya şifre hatalı" der, hangisinin yanlış olduğunu söylemez |
| G4 | Çıkış yap düğmesi oturumu kapatır ve giriş formuna döner |
| G5 | Şifresini unutan kişi giriş ekranından talep açar; talep Admin'in ana sayfasında ve Personeller listesinde görünür. Kullanıcı adı kayıtlı olmasa da aynı mesaj gösterilir |
| P1 | Kullanıcı adı ve e-posta benzersizdir; boş ya da geçersiz e-posta kabul edilmez |
| P2 | Personel silinmez, pasife alınır; şifresini unutursa admin geçici şifre verir |
| P3 | İçinde aktif personel olan departman pasife alınamaz |
| İZ1 | Bitiş tarihi başlangıçtan önce olamaz |
| İZ2 | Yıllık izin geçmiş tarihe istenemez; hastalık izni geçmişe istenebilir |
| İZ3 | İzin tek bir takım yılı içinde kalmalı; yıl sonunu aşan izin iki ayrı talepte girilir |
| İZ4 | Gün sayısı pazar günleri hariç takvim günleridir |
| İZ5 | Aynı günlere denk gelen ikinci aktif talep (bekleyen veya onaylı) açılamaz |
| İZ6 | Yıllık izin hakkı 14 gün; kalan = 14 − (o yılın onaylı ve bekleyen yıllık günleri); kalandan fazlası istenemez |
| İZ7 | Hastalık izni rapor evrakı yüklenmeden gönderilemez ve yıllık haktan düşmez |
| İZ8 | Yalnızca bekleyen talep onaylanır, reddedilir veya personel tarafından iptal edilir |
| İZ9 | Red için gerekçe yazmak zorunludur |
| İZ10 | Personel yalnızca kendi taleplerini ve evraklarını görür |
| E1 | Evrak türleri: Kimlik, İkametgah, Diploma, Rapor |
| E2 | Yalnızca PDF, JPG, PNG ve en fazla 10 MB kabul edilir |
| E3 | Aynı tür (rapor hariç) tekrar yüklenirse eskisinin yerine geçer |
| E4 | Dosya adı rastgele yeniden adlandırılır; kullanıcının verdiği ad yol olarak kullanılmaz |
| H1 | Her form boş ve hatalı alanları uyarı ile belirtir |
| H2 | MySQL kapalıysa program çökmez, bağlantı hatası mesajı gösterir |

Yetki kontrolü form düzeyinde değil serviste yapılır: servis metodları çağrıyı yapan kullanıcının rolünü ve kimliğini alır. Bu hem güvenlik hem OOP açısından doğru yerdir. Föyün CRUD şartı (ekle, listele, güncelle, sil) şöyle karşılanır: personel ve departmanda "silme" pasife almadır (P2, P3; raporda yumuşak silme diye açıkla), evrak ise gerçekten silinir (E5): personel kendi evrakını silebilir, onaylı bir izne bağlı rapor silinemez.

## Ekranlar ve yapay zekâ özelliği

Aynı ana pencere iki role göre farklı menü gösterir; her ekran bir UserControl'dür ve soldaki DevExpress AccordionControl ile açılır. Her listede DevExpress GridControl, her giriş formunda LayoutControl ve DXValidationProvider kullanılır; kullanıcıya mesajlar XtraMessageBox ile verilir. Tüm ekranlar tek bir DevExpress temasını (skin) kullanır; arayüz puanı tutarlı görünüme bakar.

| Rol | Ekran | İçerik |
| --- | --- | --- |
| Herkes | Giriş | Kullanıcı adı, şifre, hata mesajı |
| Herkes | Şifre değiştir | Eski, yeni, tekrar |
| Admin | Personel | Grid + Ekle, Düzenle, Pasife al; departman filtresi |
| Admin | Departmanlar | Grid + Ekle, Düzenle, Pasife al |
| Admin | İzin onayları | Bekleyen talepler grid'i, Onayla, Reddet (gerekçe kutusu), "AI özeti" düğmesi |
| Admin | Evraklar | Personel seçilir; yüklenenler ve eksik türler gösterilir; dosyayı aç |
| Personel | Profilim | Kendi bilgileri (salt okunur), kalan izin kutusu |
| Personel | İzinlerim | Kendi talepleri grid'i, Yeni talep, İptal |
| Personel | Evraklarım | Tür seç, dosya seç, yükle; durum rozeti |

Adım 7'de Admin İzin onayları ekranına "Excel'e aktar" eklenir; DevExpress grid bunu tek satırla yapar ve föyde opsiyonel raporlama olarak geçer.

**Yapay zekâ: İzin talebi değerlendirme asistanı**

Admin bir bekleyen talebi seçip "AI özeti"ne bastığında IAiAssistant çağrılır ve 2-3 cümlelik Türkçe bir değerlendirme döner. Karar admindedir; asistan yalnızca öneri verir.

- Modele giden veri: izin türü, tarihler, gün sayısı, personelin kalan hakkı, aynı departmanda o tarihlerde onaylı izinli sayısı ve gerekçe metni. Ad, soyad ve e-posta gönderilmez
- Dikkat: gerekçe serbest metindir ve sağlık bilgisi içerebilir; arayüzde "gerekçe yapay zekâ servisine gönderilir" uyarısı gösterilir ve hastalık izinlerinde gerekçe gönderilmez
- GeminiAssistant HttpClient kullanır; 15 saniye zaman aşımı, hata veya ağ yokluğunda RuleBasedAssistant devreye girer (kalan gün, çakışma sayısına göre hazır cümle üretir)
- Model adı ve anahtar appsettings.json'dan okunur; model adı koda gömülmez, çünkü eski modeller kapatılıyor. Kullanılacak güncel model adını geliştirme günü API belgesinden kontrol et
- Sunumda: anahtarlı ve anahtarsız (yedek) iki halini de göster

## Klasör yapısı ve katmanlar

Tek bir Windows Forms projesi, dört klasörlü katmanlı yapı. Okun yönü bağımlılığı gösterir: Forms → Services → Repositories → DbContext. Tersi yapılmaz.

```text
PerFac/
├── Models/            # User, Admin, Employee, Department, LeaveRequest, AnnualLeave, SickLeave, Document, enum'lar
├── Data/              # PerFacDbContext, Migrations, Seed, Repositories/ (IRepository<T>, Repository<T>)
├── Services/          # AuthService, UserService, DepartmentService, LeaveService, DocumentService, Ai/ (IAiAssistant, GeminiAssistant, RuleBasedAssistant)
├── Exceptions/        # BusinessRuleException
├── Forms/             # LoginForm, MainForm, Controls/ (UserControl ekranları)
├── Program.cs         # Bağımlılıkları elle kurar, giriş formunu açar
├── appsettings.example.json   # Repoda; gerçek appsettings.json repoda yok
├── .gitignore
├── README.md
└── CLAUDE.md          # Claude Code'a proje kuralları (aşağıda)
```

**CLAUDE.md içeriği:** Claude Code her oturumda bu dosyayı okur, böylece her adımda kuralları yeniden yazmak gerekmez. İçine şunlar yazılır:

1. Proje: PerFac, Windows Forms + DevExpress, C#, EF Core + MySQL, SQLite yok, Access yok
2. Bu dokümanın İş kuralları ve Klasör yapısı bölümleri aynen
3. Katman kuralı: Forms DbContext'e dokunmaz; yetki ve kurallar Services'te
4. Şifre, API anahtarı ve bağlantı dizesi koda ve repoya yazılmaz
5. Kapsam dışı özellik eklenmez; eğer gerekli görülürse önce sor
6. Her adım sonunda: proje derlenir, çalıştırılır, anlamlı bir commit atılır

## Takvim ve Claude Code adımları

Kodlamayı 19 Aralık Cumartesi akşamına kadar bitir; rapor ve sunum toplam 20 puandır ve son güne bırakılmamalı. Süre çok kısa (sunum 21 Aralık), bu yüzden yetişmezse kesme sırası: önce Excel aktarımı, sonra evrak ekranı sadeleştirmesi, sonra yapay zekâ (yedek sınıfı bırak, ağ çağrısını at). Giriş, personel yönetimi ve izin akışı asla kesilmez.

| Tarih | Hedef | Bitti sayılır |
| --- | --- | --- |
| 16 Çar (bugün) | Kurulumlar, perfac\_app kullanıcısı, mimari.md, Adım 1 | Migration çalışıyor, seed veriler tabloda |
| 17 Per | Adım 2 ve 3: giriş, ana pencere, departman ve personel | G1-G4 ve P1-P3 denendi |
| 18 Cum | Adım 4: izin talebi (personel) | İZ1-İZ7, İZ10 denendi |
| 19 Cmt | Adım 5 ve 6: izin onayı, evrak, yapay zekâ (önce yedek sınıf) | İZ8, İZ9, E1-E5 denendi; AI özeti çalışıyor; kodlama biter |
| 20 Paz | Adım 7, test, README, ekran görüntüleri, rapor ve sunum prova | Demo senaryosu hatasız; rapor hazır |
| 21 Pzt | Sunum | Sabah son commit push edilmiş |

**Her Claude Code komutunun başına ekle:** "CLAUDE.md'yi ve docs/mimari.md'nin ilgili bölümlerini oku. Kapsam dışına çıkma. Bitirince derle, çalıştır, ne yaptığını öğrenciye anlatan kısa bir özet yaz ve anlamlı bir commit at."

**Adım 1: Temel ve veritabanı.** "Windows Forms (.NET 8) çözümü PerFac'ı oluştur; klasörleri dokümandaki gibi aç. Models'e soyut User ve Admin, Employee; soyut LeaveRequest ve AnnualLeave, SickLeave; Department ve Document sınıflarını yaz. Kapsülleme kurallarını ekle: Status private set, Approve/Reject/Cancel metodları. PerFacDbContext'i tek tablo kalıtımıyla (Role ve LeaveKind ayrıştırıcı) yaz, ilk migration'ı oluştur, seed verisini kodla (DbSeeder) ekle (2 departman, 1 admin, 3 personel, birkaç izin; şifreler appsettings.json'daki geçici şifreden gelsin, repoda yazılı olmasın). Bağlantı dizesi appsettings.json'dan gelsin; appsettings.example.json ve .gitignore oluştur."

**Adım 2: Giriş ve ana pencere.** "IRepository\<T> ve Repository\<T>, AuthService (BCrypt, G1-G4), BusinessRuleException ve Program.cs'te elle bağımlılık kurulumunu yaz. DevExpress ile LoginForm, Şifre değiştir formu ve rolüne göre AccordionControl menüsü olan MainForm yap. MySQL kapalıyken program çökmesin (H2)."

**Adım 3: Departman ve personel.** "DepartmentService ve UserService yaz (P1-P3). Admin için GridControl'lü Departmanlar ve Personel ekranlarını ve DXValidationProvider'lı ekle/düzenle formlarını yap. Yetki kontrolü serviste olsun."

**Adım 4: İzin talebi.** "LeaveService'te izin oluşturma, iptal ve kalan hak hesabını yaz (İZ1-İZ7, İZ10); RequiresDocument ve DeductsFromQuota çok biçimli kullanılsın. Personel için Profilim ve İzinlerim ekranlarını yap; kalan izin kutusu göstersin."

**Adım 5: Onay ve evrak.** "Admin İzin onayları ekranı ve LeaveService onay/red (İZ8, İZ9) yaz. DocumentService ve IDocumentStorage'ı yerel klasöre kopyalayacak şekilde yaz (E1-E4). Personel Evraklarım ve Admin Evraklar ekranlarını yap; hastalık izninde rapor yükleme zorunlu olsun. Personel kendi evrakını silebilsin (E5: onaylı izne bağlı rapor hariç)."

**Adım 6: Yapay zekâ.** "IAiAssistant, GeminiAssistant (HttpClient, zaman aşımı 15 sn, model ve anahtar ayardan) ve RuleBasedAssistant yaz. Dokümandaki 'Yapay zekâ' bölümüne göre ad ve e-posta göndermeden özet üret; onay ekranına 'AI özeti' düğmesi ekle."

**Adım 7: Temizlik.** "Tüm formlarda boş/hatalı alan uyarılarını (H1) ve hata mesajlarını gözden geçir, kullanılmayan kodu sil, izin onayları gridine Excel'e aktar düğmesi ekle, README'yi (tanıtım, kurulum, çalıştırma, teknolojiler, yapay zekâ kullanım notu) yaz."

Her adımın sonunda uygulamayı kendin açıp tablodaki kuralları elle dene; çalışmayan bir adımın üzerine yenisini ekleme. Adım sonunda Claude Code'a "bu adımdaki sınıfları bana öğret" de; sunumda kodun ne yaptığını sen anlatacaksın.

## Teslim kontrol listesi

Puanların çoğu kodun dışında toplanır: GitHub, rapor ve sunum birlikte 30 puandır. Aşağıdaki tablo föynün puan tablosunu bu dokümandaki karşılıklarına bağlar.

| Puan | Kriter | Bu projede karşılığı |
| --- | --- | --- |
| 25 | İşlevsellik | İş kuralları tablosundaki tüm kurallar elle denenmiş; demo akışı hatasız |
| 20 | OOP ve kod kalitesi | Sınıf yapısı tablosu; katman kuralına uyum |
| 15 | Veritabanı | Dört tablo, ilişkiler, seed, migration |
| 10 | DevExpress arayüz | GridControl, LayoutControl, validation, tutarlı düzen |
| 10 | GitHub | Her adımda commit, README |
| 10 | Rapor | Aşağıdaki 8 başlık |
| 10 | Sunum ve demo | Demo senaryosu + OOP anlatımı |
| +10 | Yapay zekâ | İzin değerlendirme asistanı |

**GitHub**

- [ ] Commit'ler küçük ve anlamlı ("Adım 4: izin talebi servisi ve kuralları"); tek seferde yükleme yok
- [ ] README: proje tanıtımı, kurulum (MySQL, DevExpress, appsettings), çalıştırma, teknolojiler, yapay zekâ kullanım notu
- [ ] appsettings.json, API anahtarı, şifre, yerel yükleme klasörü repoda yok; ilk push'tan önce .gitignore kontrol edilmiş
- [ ] Hoca repoya erişebiliyor

**Rapor (föydeki sıra)**

- [ ] 1 Kapak: ad-soyad, numara, proje adı
- [ ] 2 Özet ve amaç
- [ ] 3 Teknolojiler: Visual Studio, DevExpress, MySQL, yapay zekâ
- [ ] 4 Veritabanı tasarımı ve ER şeması
- [ ] 5 Sınıf yapısı ve UML; OOP kavramlarının nerede kullanıldığı (Sınıf yapısı tablosundan)
- [ ] 6 Ekran görüntüleri
- [ ] 7 Karşılaşılan zorluklar ve çözümler (gerçekten yaşadığın sorunları yaz)
- [ ] 8 Sonuç, GitHub bağlantısı, kaynaklar
- [ ] Yapay zekâ beyanı: kodu Claude Code ile geliştirdiğini ve uygulama içindeki yapay zekâ özelliğini açıkça yaz (föy bunu bekliyor)

**Sunum ve demo senaryosu (yaklaşık 7 dakika)**

1. Admin girer, yeni personel ekler
2. Personel girer, yıllık izin ister; kalan günün düştüğünü gösterir
3. Kalandan fazla izin isteyince uyarı çıkar
4. Hastalık izni rapor olmadan gönderilmez; raporla gönderilir
5. Admin AI özeti ile talebe bakar, onaylar; başka talebi gerekçeyle reddeder
6. Mimari: katmanlar, kalıtım, çok biçimlilik ve kapsülleme örnekleri kodda gösterilir

Sunumun sorunsuz çalışması için MySQL'in sunum bilgisayarında kurulu ve veritabanının dolu olduğunu bir gün önce kontrol et; yedek olarak ekran kaydı al.
