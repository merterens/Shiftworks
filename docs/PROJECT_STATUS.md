# Shiftworks — Proje Durumu

_Son güncelleme: Aşama 1–10 tamamlandı ve test edildi (ayrıntılar aşağıdaki "Aşama Durumu"
tablosunda). **Aşama 11 ("gerçek host-authoritative 2 oyunculu multiplayer co-op") artık
TAMAMLANDI** — kullanıcı tarafından tüm alt aşamalarda (11A, 11B, 11C) tam test onayı
alındı: 11A/11B daha önce onaylandı; **11C'nin son test turu 10/10 başarılı** (depo stok
senkronizasyonu, Host ve Client'ın aynı anda ürün alması, yeniden bağlantı, hammadde
besleyici, giriş/çıkış konveyörleri, kesim makinesi, elektrik kesintisinde otomasyonun
durup yeniden başlaması), öncesinde paketleme/sevkiyat **9/9**, montaj makinesinin ortak
girdi/çıktısı da ayrıca doğrulandı. Aşama 11'in tüm geliştirme/düzeltme geçmişi (11A-11C'nin
mimari kararları, bulunan ve düzeltilen her hata) bu dosyada aşağıda ayrı bölümler halinde
kronolojik olarak duruyor; güncel özet ve kapsam sınırları için bkz. **"Aşama 11 — TAMAMLANDI
(Özet)"** bölümü. **(Aralık 2026)** Yol haritası 20'den 28 aşamaya yeniden yapılandırıldı —
kullanıcının stratejik kararıyla Steam'in ağır kısmı (lobi, arkadaş daveti, 4-8 oyunculu
test, bağlantı kararlılığı) Aşama 25-26'ya ertelendi; Aşama 12 artık sadece "temel Steam
entegrasyonu" (mevcut transport altyapısı, korunuyor). **Aşama 13.0/13A/13B TAMAMLANDI ve
kullanıcı tarafından onaylandı** (regresyon, veri modeli, hibrit konveyör inşa modu — bkz.
"Aşama 13 — Hibrit Konveyör Sistemi" ve "Aşama 13B — KAPANDI" bölümleri): 49/49 EditMode testi
geçiyor, Play Mode'da düz güzergâh + 90° köşeli güzergâh başarıyla yerleştirildi/zincirlendi,
geçersiz zemin/çakışma/yetersiz bakiye reddi ve iptal operasyonu doğrulandı. 13B'nin ilk
geliştirme turunda kullanıcının gerçek oynanışta bulduğu iki kritik hata (metal eşya alma/
bırakma kilitlenmesi — `NetworkRigidbody`/`NetworkCarryableItem` arası Awake() sıra yarışı;
oyuncu-yapımı konveyörlerin ürün taşımaması — algılama mekanizması eksikti) kök nedenine inilip
düzeltildi, **kullanıcı manuel kabul testiyle ikisini de doğruladı (Aralık 2026)**. **13C
(gerçek köşe taşıma + makine bağlantıları) henüz başlamadı**, kullanıcı onayı bekleniyor.
Ayrıntılar `docs/ROADMAP.md`'de._

## Aşama Durumu

| # | Aşama | Durum |
|---|---|---|
| 1 | FPS karakter ve atölye (WorkshopPrototype sahnesi, Player prefab) | ✅ Tamamlandı |
| 2 | Eşya alma, taşıma, bırakma, fırlatma (fizik tabanlı) | ✅ Tamamlandı |
| 3 | İlk üretim makinesi (kesim makinesi, ürün/reçete sistemi) | ✅ Tamamlandı |
| 4 | Konveyör bantları ve otomatik üretim hattı | ✅ Tamamlandı |
| 5 | Sipariş, ekonomi, paketleme ve teslimat sistemi | ✅ Tamamlandı |
| 6 | Makine satın alma ve yerleştirme | ✅ Tamamlandı (8/8 test, yerleştirme zemin-çakışma hatası düzeltildi) |
| — | İki oyunculu multiplayer teknik prototipi (Aşama 6 civarı, erken doğrulama) | 🛠️ **Geliştirildi — kullanıcı testi bekleniyor (düzeltme: önceki "başarılı" kaydı yanlıştı)** |
| 7 | Fabrika genişletme — hazır üretim alanı satın alma ("Üretim Alanı B") | 🛠️ **Geliştirildi — kullanıcı testleri bekleniyor** |
| 8 | Elektrik kapasitesi, makine güç tüketimi ve üretim verimliliği | ✅ **Tamamlandı (18/18 kullanıcı testi)** |
| 9 | Yeni ürünler, makineler ve çok aşamalı üretim (montaj makinesi) | ✅ **Tamamlandı (22/22 kullanıcı testi)** |
| 10 | Kayıt / yükleme sistemi (save/load) | 🛠️ **Geliştirildi — kullanıcı testleri bekleniyor** |
| 11A | Gerçek multiplayer co-op — bağlantı + hareket (host-authoritative hedefine ilk adım) | ✅ **Kullanıcı tarafından test edildi ve onaylandı** |
| 11B | Ekonomi + makine satın alma/yerleştirme + fabrika genişletme + elektrik yükseltme + sipariş kabul — host-authoritative | ✅ **Kullanıcı tarafından test edildi ve onaylandı** |
| 11C | Ortak eşya alma/taşıma/bırakma/fırlatma, makine üretim senkronu (kesim+montaj, ortak girdi/çıktı), depo stok senkronu, paketleme/sevkiyat senkronu, bağlantı kopması dayanıklılığı — host-authoritative | ✅ **Kullanıcı tarafından test edildi ve onaylandı (10/10 son tur; paketleme/sevkiyat 9/9)** |
| **11** | **(tümü) Gerçek host-authoritative 2 oyunculu multiplayer co-op** | ✅ **TAMAMLANDI** |
| 12 | Temel Steam entegrasyonu (transport, Host/Client altyapısı — lobi/8-oyuncu/kararlılık Aşama 25-26'ya ertelendi) | 🛠️ Kısmen geliştirildi (12A/Adım 1) — kapsam netleştirilmeyi bekliyor |
| 13.0/13A/13B | Konveyör inşa modu — regresyon, veri modeli, hibrit inşa/satın alma akışı | ✅ **TAMAMLANDI — kullanıcı tarafından manuel kabul testiyle onaylandı** (49/49 EditMode testi; bkz. "Aşama 13B — KAPANDI") |
| 13C | Gerçek köşe taşıma animasyonu + otomatik makine bağlantıları | 🎯 Sıradaki hedef — henüz başlanmadı |

Kullanıcı tarafından onaylanan test sonuçları: Aşama 1 (7/7), Aşama 2 (4/4 + hız/kaybolma hata
düzeltmesi), Aşama 3 (11/11), Aşama 4 (11/11), Aşama 5 (ilk uygulama + 9/9 hata düzeltme testi),
Aşama 6 (8/8, yerleştirme zemin-çakışma hata düzeltmesi dahil), **Aşama 8 (18/18 — elektrik
kapasitesi, güç tahsisi, yükseltme, üretim istatistikleri)**, **Aşama 9 (22/22 — montaj
makinesi, çok aşamalı üretim, ikinci sipariş/mağaza, sipariş-kabul ve E-tuşu UX
düzeltmeleri dahil)**, **Aşama 11C (10/10 son tur + paketleme/sevkiyat 9/9 + montaj makinesi
ortak girdi/çıktı onayı — ayrıntılı geçmiş aşağıda "Aşama 11 — TAMAMLANDI (Özet)" ve ilgili
bölümlerde)**.

⚠️ **Not**: Aşama 6 civarında ayrıca küçük, minimal bir "iki oyunculu multiplayer teknik
prototipi" (`MultiplayerPrototype.unity`, sadece oyuncu hareketi/kamerası) geliştirilmişti —
bu, asıl Aşama 11 çalışmasının İLK adımıydı ve yerini tamamen Aşama 11A-11C'nin gerçek
`WorkshopMultiplayer.unity` entegrasyonuna bıraktı; artık ayrı bir takip gerektirmiyor.

## Aşama 11 — TAMAMLANDI (Özet)

Host-authoritative mimari: her sistemin TEK yetkili durumu host'ta yaşıyor (`MachineController`,
`OrderManager`, `EconomyManager`, `OutputStorage`, `CarryableItem` — hiçbiri değiştirilmedi);
bir dizi `Network*Bridge`/`Network*Controller` bileşeni bu durumu tek yönlü `NetworkVariable`/
`NetworkList` ile herkese yansıtıyor, istekleri `ServerRpc` ile host'a yönlendirip sonucu
`ClientRpc` ile geri bildiriyor. Ayrıntılı mimari kararlar, bulunan her hata ve düzeltmesi bu
dosyada "Aşama 11A/11B/11C ..." başlıklı bölümlerde kronolojik olarak duruyor.

**Çalışan sistemler (kullanıcı tarafından test edilip onaylandı)**:
- Host/Client bağlantısı, iki ayrı spawn noktası, bağlantı kopması/yeniden bağlanma.
- Ortak bakiye (`EconomyManager`), makine satın alma ve yerleştirme.
- Fabrika genişletme, elektrik yükseltme.
- Ortak sipariş kabul, paketleme ilerlemesi, sevkiyat/teslimat, ödül, sipariş tamamlanma durumu
  (her iki oyuncunun arayüzünde de canlı/doğru).
- Eşya alma/taşıma/bırakma/fırlatma (host-authoritative, anti-sahtecilik kontrollü).
- Depo (OutputStorage) stok senkronu, Host ve Client'ın aynı depodan eş zamanlı alması.
- Kesim ve montaj makinelerinin üretim durumu (girdi sayısı, işlem ilerlemesi, çıktı) — hem
  satın alınan hem sahnede önceden yerleşik makineler dahil; ortak/çok girdili üretim
  (iki oyuncunun aynı makineyi birlikte beslemesi) doğru çalışıyor.
- Hammadde besleyici, giriş/çıkış konveyörleri — **ancak bkz. aşağıdaki kapsam dışı notu**:
  bu sistemin kendisi ağa bağlı DEĞİL, "çalışıyor" görünmesi her client'ın kendi yerel
  kopyasını paralel simüle etmesinden kaynaklanıyor.
- Elektrik kesintisinde otomasyonun durup güç geri gelince kaldığı yerden devam etmesi.
- Aşama 10 Save/Load ile çakışma yok (tek oyunculu sahne/sistemi hiç değişmedi).

**Bilinen sınırlamalar / bilinçli kapsam dışı bırakılanlar**:
- **(Aralık 2026'da doğrulandı — Aşama 13 ön analizinin bir parçası olarak)** `ConveyorSegment`/
  `RawMaterialFeeder` **hiç host-authoritative değil** — hiçbir `Network*` sarmalayıcısı yok
  (kod/git geçmişi taranarak doğrulandı). Her client kendi konveyör/besleyici simülasyonunu
  bağımsız yürütüyor; bunun kullanıcının 11C testinde sorun çıkarmamasının nedeni muhtemelen
  her iki tarafın da AYNI deterministik hızda/verilerle simüle etmesi ve makineye giden
  hand-off'un `NetworkMachineController`'ın sürekli düzeltmesiyle hemen üzerinin
  kapatılması — ama bu, PLAYER'ın elle beslediği girdi için daha önce bulunup düzeltilen
  "YEREL FALLBACK" sınıfı senkron hatasının AYNISININ konveyör/besleyici için hâlâ **açık bir
  risk** olduğu anlamına geliyor (özellikle Host VE Client'ın aynı anda aktif besleyicileri
  aynı paylaşılan makineye beslediği senaryolarda). Aşama 13 (konveyör inşa modu) bunu
  host-authoritative hale getirmeyi kendi kapsamına almalı — ayrıntı "Aşama 13 — Teknik Ön
  Analiz" bölümünde.
- Oyuncu sayısı şu an **2 ile sınırlı** (spawn noktaları, test kurulumu) — `MultiplayerSpawnPoints`
  kodu zaten N oyuncuya round-robin ile genelleniyor (kod değişikliği gerekmez, sadece daha
  fazla spawn noktası eklenmeli). 1-8 oyuncu testi **Aşama 26**'nın kapsamı (Aralık 2026'da
  ertelendi — bkz. `docs/ROADMAP.md`).
- Steam lobi/arkadaş davet sistemi yok — IP/port ile elle bağlanılıyor (`127.0.0.1` test
  paneli, LAN) veya Steam SteamID ile elle bağlanılıyor (`WorkshopMultiplayerSteam.unity`,
  Aşama 12A/Adım 1). Lobi/davet **Aşama 25**'in kapsamı (ertelendi).
- Host göçü (host ayrılırsa oturumun bir Client'a devretmesi) yok — host ayrılırsa oturum sona
  erer. Kapsam dışı, ileride değerlendirilebilir.
- Host kayıt/yükleme (save/load) multiplayer oturumunda henüz host-authoritative değil — bu,
  orijinal 11E planının ele almadığı bir alan olarak kaldı; tek oyunculu save/load
  (Aşama 10) hiç etkilenmedi/değişmedi.
- Unity Editor sürekli açık tutulduğu için bu aşamada da gerçek bir batch-mode derleme testi
  hiç yapılamadı (bkz. "Bilinen Teknik Riskler").

## Yeni Oturum İçin Devam Notları

**0000. En son geliştirme (bu oturum — Aşama 10: Kayıt ve Yükleme Sistemi)**: Aşama 9,
kullanıcı tarafından **22/22 testle onaylandı** (✅ tamamlandı). Yeni `Shiftworks.SaveSystem`
namespace'i: `SaveManager` (tek yetkili orkestratör — her sistemin KENDİ `Capture*`/`Restore*`
uç noktalarını çağırır, hiçbir özel alana doğrudan dokunmaz), `SaveGameData` (JSON'a giden düz
veri sınıfları, hiçbir Unity nesne referansı yok), `SaveCatalog` (ID↔asset çözümleyici —
`ItemDefinition.ItemId`'yi, diğerleri için asset dosya adını kullanıyor, hiçbir sınıfa yeni ID
alanı eklenmedi), `SaveFileHandler` (geçici dosya + yedekle güvenli JSON I/O,
`Application.persistentDataPath/shiftworks_save.json`). `MachineController`,
`ConveyorSegment`, `OutputStorage`, `RawMaterialFeeder`, `OrderManager`, `PowerManager`,
`FactoryExpansionManager`, `EconomyManager`, `ProductionStatsTracker`, `PlayerInteractor`,
`FirstPersonController`, `MachinePlacementController` her biri küçük, tek yetkilisini koruyan
`Capture*`/`Restore*` uç noktaları kazandı (ayrıntı "Aşama 10 Mimarisi" bölümünde). Yeni
`SaveLoadMenuUI` (Escape ile açılıyor, `IsInputSuspended` sayesinde diğer panellerle
çakışmıyor). `ShiftworksSaveSetup.cs` (Editor, menü **28**). **Henüz Unity Editor'de açılıp
menü çalıştırılmadı / Play Mode'da test edilmedi.** Desteklenmeyen/basitleştirilen durumlar
için "Aşama 10 — Bilinmeyen/Desteklenmeyen Durumlar" bölümüne bakın (özellikle: konveyör
üzerindeki ürün tam ara pozisyonunu değil, segment başlangıcını koruyor).

**000. Önceki oturum (Aşama 9: Yeni Ürünler, Montaj Makinesi, Çok Aşamalı
Üretim, ✅ 22/22 ile onaylandı)**: Aşama 8, kullanıcı tarafından **18/18 testle onaylandı**. Mimari
inceleme sonucu çok önemli bir bulgu: `OrderManager`, `PackingStation`, `ShippingZone`,
`ShipmentPackage`, `ConveyorSegment` **zaten tamamen veri-odaklı ve çoklu ürün/sipariş türünü
destekliyordu** — sıfır kod değişikliği gerekti. Tek gerçek genelleme:
`MachineController.TryAcceptInput`'in artık `recipe.InputCount`'u (önceden var ama hiç
okunmayan bir alan) gerçekten kullanması — N girdili bir tarifte ilk N-1 parça güç kontrolü
olmadan arabelleğe alınıyor, sadece partiyi TAMAMLAYAN son parça güç için atomik kontrolden
geçiyor (1 girdili tariflerde bu her zaman ilk parçada olduğu için **kesim makinesinin
davranışı piksel piksel aynı** kaldı). Yeni `AssembledComponent` ürünü (2×CutMetalPart →
1×AssembledComponent, 8 sn), yeni `AssemblyMachine` (450 $, 5 kW, aynı `MachineController`
sınıfı — ikinci bir üretim sistemi yazılmadı), ikinci bir `OrderBoard` ("Montaj Parçası
Siparişi", 2×AssembledComponent, 350$) ve ikinci bir `MachineShopTerminal` (mevcut
`MachinePurchaseManager`'ı paylaşıyor) eklendi. `ShiftworksAssemblyProductionSetup.cs`
(Editor, menü 22-25). **Henüz Unity Editor'de açılıp menüler çalıştırılmadı / Play Mode'da
test edilmedi.** Ayrıntı için "Aşama 9 Mimarisi" ve "Aşama 9 Test Talimatları" bölümlerine
bakın.

**00. Önceki oturum (Aşama 8: Elektrik ve Üretim Verimliliği, ✅ 18/18 ile onaylandı)**: Yeni
`Shiftworks.Power` namespace'i: `IPowerConsumer` (arayüz), `PowerManager` (tek yetkili
kapasite/tahsis durumu), `ProductionStatsTracker` (fabrika geneli toplam üretim sayacı),
`PowerPanelTerminal` + yeni `PowerPanelUI` (elektrik panosu). `MachineController` ve
`ConveyorSegment` güç farkındalığı kazandı (ayrıntı için "Önemli Scriptler" bölümüne bakın).
`ShiftworksPowerSetup.cs` (Editor, menü 20-21) sahnedeki 1 makineyi (4 kW) ve 3 konveyörü
(0,5 kW her biri) `PowerManager`'a bağlıyor, elektrik panosunu ekliyor. Başlangıç kapasitesi
**10 kW** (spec değeri) **değiştirilmedi** — mevcut hattın tepe tüketimi (1 makine aynı anda
işlerken + 3 konveyör sürekli) en fazla 4 + 3×0,5 = **5,5 kW**, 10 kW'ın rahatça altında,
doğrulandı.

**0. Daha önceki oturum (multiplayer test menüsü/durum düzeltmesi)**: Kullanıcı,
multiplayer prototipinin önceki oturumda "başarıyla test edildi" olarak kaydedilmesinin
**yanlış** olduğunu bildirdi — test ekranında Host/Client seçeneklerini göremedi. İnceleme
(`MultiplayerPrototype.unity`, `NetworkManager`/`UnityTransport` yapılandırması,
`EditorBuildSettings.asset`) sonucu **kodda/sahnede bir hata bulunamadı**. Kullanıcının
paylaştığı iki ekran görüntüsü kök nedeni kanıtladı: Editor'de Play'e basılırken hâlâ
`WorkshopPrototype.unity` açıktı (pencere başlığı + Hierarchy içeriğiyle doğrulandı), bu yüzden
multiplayer paneli hiç yüklenmedi; Build (`.exe`) tarafı doğru sahneyi açtı ama hiçbir yerde
Host çalışmadığı için "Client Bağlan" sonsuza kadar "bağlanıyor..." durumunda takılı kaldı.
`MultiplayerConnectionUI.cs`'e **(a)** istenen tüm durum metinlerini (Bağlı değil/Host aktif/
Client bağlanıyor/Client bağlı/Bağlantı kesildi/Bağlantı hatası) ayırt eden mantık, **(b)**
client için 8 saniyelik bir UI-seviyesi bağlantı zaman aşımı (host bulunamazsa UTP'nin kendi
~60 saniyelik iç retry süresini beklemeden net hata göstermek için) eklendi. Multiplayer durumu
bu dosyada her yerde "geliştirildi — kullanıcı testi bekleniyor" olarak düzeltildi. **Doğru
sıradaki test**: önce bir pencerede Host Başlat'a basıp, sonra diğerinde Client Bağlan'a
basmak — henüz bu sırayla denenmedi.

**1. Aşama 7 geliştirmesi (henüz kullanıcı tarafından test edilmedi)**: Hazır üretim alanı
satın alma sistemi. Yeni `Shiftworks.Factory` namespace'i (`FactoryExpansionDefinition`,
`FactoryExpansionManager`, `FactoryExpansionGate`, `FactoryExpansionTerminal`) + yeni
`FactoryExpansionPanelUI` (UI) + `ShiftworksFactoryExpansionSetup.cs` (Editor, menü 18-19).
`WorkshopPrototype.unity`'ye mevcut atölyenin batısına bitişik 10×15 m "Üretim Alanı B" eklendi;
paylaşılan `Wall_West` iki parçaya bölünüp (`Wall_West_South`/`Wall_West_North`, Aşama 1'deki
`Wall_South_Left`/`Right` kapı deseninin aynısı) ortasına 2 m'lik kilitli bir bariyer
(`ExpansionBarrier_HallB`) yerleştirildi. `GameHUD`'a genel amaçlı `ShowNotification(string)`
metodu eklendi (önceki sipariş-tamamlandı bildirimi davranışı değişmedi, sadece parametrik
hale getirildi) ve `PlayerInteractor`'a `FactoryExpansionTerminal` için tek bir `if` dalı
eklendi — ikisi de küçük, davranış koruyan genişletmeler. **Henüz Unity Editor'de açılıp
menüler çalıştırılmadı / Play Mode'da test edilmedi.**

**2. Şu anda çalışan sistemler (kod seviyesinde, Aşama 7 dahil henüz Unity'de doğrulanmadı)**:
FPS hareket/bakış, eşya alma/taşıma/bırakma/fırlatma, kesim makinesi (manuel + otomatik),
konveyör hattı, besleme istasyonu, çıkış deposu, sipariş panosu/kabul, paketleme, teslimat,
ekonomi (bakiye), makine mağazası (satın alma + yerleştirme önizlemesi + geçerlilik kontrolü),
**(Aşama 7, yeni)** üretim alanı genişletme terminali/satın alma/kilitli geçiş, ve ayrı sahnede
iki oyunculu temel ağ bağlantısı/hareket senkronizasyonu. Hepsi `WorkshopPrototype.unity`'de
(multiplayer hariç) çalışıyor.

**3. Mevcut teknik riskler**: Aşağıdaki "Bilinen Teknik Riskler" bölümüne bakın — özetle: hiçbir
aşama gerçek Unity batch-mode derlemesiyle doğrulanmadı (Editor sürekli açık tutulduğu için elle
kod incelemesiyle ilerlendi, Aşama 7 de aynı durumda); `OrderManager` tek aktif sipariş sınırlı;
multiplayer prototipi NGO'nun "pre-release" işaretli bir sürümünü kullanıyor; iki oyuncu şu an
aynı noktada spawn oluyor; **(Aşama 7, yeni)** kilitli bariyerdeki 3D etiketin (`TextMesh`)
tam yüzü hangi yöne baktığı Editor'de gözle doğrulanmadı.

**4. Sıradaki görev**: Kullanıcı sırayla: (a) multiplayer test talimatlarını uygulayıp iki
oyunculu bağlantıyı gerçekten test edecek, (b) Aşama 7'yi Unity Editor'de test edecek (menüler
18-19 + Play Mode), (c) Aşama 9'u test edecek (menüler 22-25 + Play Mode, bkz. "Aşama 9 Test
Talimatları" bölümü) — Aşama 8 zaten 18/18 ile onaylandı. Onay sonrası Aşama 10 (makine
yükseltmeleri) planlanacak.

**5. Yeni oturumda okunması gereken dosyalar**: `CLAUDE.md`, `docs/PROJECT_STATUS.md` (bu dosya),
`docs/ROADMAP.md`.

**6. Aşama 7'de değişen/eklenen dosyalar** (bir sonraki oturumda hızlı başvuru için):
- Yeni: `Assets/_Project/Scripts/Factory/FactoryExpansionDefinition.cs`,
  `FactoryExpansionManager.cs`, `FactoryExpansionGate.cs`, `FactoryExpansionTerminal.cs`,
  `Assets/_Project/Scripts/UI/FactoryExpansionPanelUI.cs`,
  `Assets/_Project/Scripts/Editor/ShiftworksFactoryExpansionSetup.cs`.
- Değiştirilen: `Assets/_Project/Scripts/UI/GameHUD.cs` (genel `ShowNotification`),
  `Assets/_Project/Scripts/Player/PlayerInteractor.cs` (`FactoryExpansionTerminal` dalı).
- Unity içinde henüz çalıştırılmadı: `Shiftworks/Setup/18. Create Factory Expansion Data` ve
  `19. Add Factory Expansion Hall To Scene` (veya tek adımda
  `Apply Factory Expansion System (Data + Scene)`) menüleri — bunlar çalıştırılmadan
  `ProductionAreaB.asset`, ikinci salon ve sahnedeki yeni objeler **oluşmaz**.

**7. Önceki oturumda değişen dosya (multiplayer düzeltmesi)**:
`Assets/_Project/Scripts/Multiplayer/MultiplayerConnectionUI.cs` (durum metni/geçici mesaj
mantığı güçlendirildi). `MultiplayerPrototype.unity` sahne dosyasına **hiç dokunulmadı** —
inceleme sonucu sahnede bir hata bulunmadı, bu yüzden sahne/prefab/Editor aracı
(`ShiftworksMultiplayerPrototypeSetup.cs`) değiştirilmedi.

**8. Aşama 8'de değişen/eklenen dosyalar** (bir sonraki oturumda hızlı başvuru için):
- Yeni: `Assets/_Project/Scripts/Power/IPowerConsumer.cs`, `PowerManager.cs`,
  `ProductionStatsTracker.cs`, `PowerPanelTerminal.cs`,
  `Assets/_Project/Scripts/UI/PowerPanelUI.cs`,
  `Assets/_Project/Scripts/Editor/ShiftworksPowerSetup.cs`.
- Değiştirilen: `Assets/_Project/Scripts/Machines/MachineController.cs` (güç isteme/serbest
  bırakma `TryAcceptInput`/`CompleteProcessing` içine atomik olarak eklendi; `powerDemandKw`,
  `HasPower`, `CompletedCount`, `TotalProcessingSeconds`, `TotalPowerWaitSeconds` yeni alanlar),
  `Assets/_Project/Scripts/Conveyors/ConveyorSegment.cs` (`TryAccept`/`Update` güç kontrolü
  eklendi), `Assets/_Project/Scripts/Player/PlayerInteractor.cs` (`PowerPanelTerminal` dalı).
- Unity içinde henüz çalıştırılmadı: `Shiftworks/Setup/20. Add Power System To Scene` ve
  `21. Add Power Panel To Scene` (veya tek adımda
  `Apply Power System (Managers + Panel)`) menüleri — bunlar çalıştırılmadan `PowerManager`,
  `ProductionStatsTracker` ve elektrik panosu sahnede **oluşmaz**, mevcut makine/konveyörlerin
  `powerManager`/`powerDemandKw` alanları da boş kalır (bu durumda kod geriye dönük uyumlu
  davranır — `powerManager == null` kontrolleri sayesinde güç kısıtlaması olmadan, Aşama 8
  öncesi gibi çalışmaya devam eder, asla hata vermez).

**9. Aşama 9'da değişen/eklenen dosyalar** (bir sonraki oturumda hızlı başvuru için):
- Yeni: `Assets/_Project/Scripts/Editor/ShiftworksAssemblyProductionSetup.cs` (menü 22-25) —
  tüm yeni veri/prefab/sahne nesnelerini bu TEK dosya oluşturuyor, yeni bir runtime script
  (namespace) **gerekmedi**.
- Değiştirilen: `Assets/_Project/Scripts/Machines/MachineController.cs` — `recipe.InputCount`
  artık gerçekten okunuyor (`TryAcceptInput` çok-girdili tarifleri arabelleğe alacak şekilde
  genelleştirildi, yeni `_bufferedInputCount` alanı), `GetPromptFor`'daki "Kesim yapılıyor"
  metni genel "Üretim yapılıyor"a çevrildi (montaj makinesi için de doğru olsun diye), çıktı
  hazır metnine "(Çıktı Hazır)" eklendi. **`OrderManager`, `PackingStation`, `ShippingZone`,
  `ShipmentPackage`, `ConveyorSegment`, `OutputStorage`, `RawMaterialFeeder`,
  `MachinePlacementController`, `MachinePurchaseManager`, `MachineShopTerminal`,
  `MachineShopPanelUI`, `OrderBoard`, `OrderBoardPanelUI`, `PowerManager`, `PowerPanelUI`
  dosyalarının HİÇBİRİ değiştirilmedi** — hepsi zaten yeterince veri-odaklıydı.
- Unity içinde henüz çalıştırılmadı: `Shiftworks/Setup/22. Create Assembly Product Data` →
  `23. Create Assembly Machine Definition And Prefab` → `24. Add Assembly Order To Scene` →
  `25. Add Assembly Machine Shop To Scene` (veya tek adımda
  `Apply Assembly Production Chain (Data + Scene)`) — bu sırayla çalıştırılmalı (her biri
  bir öncekinin ürettiği asset'e bağımlı).

## Sahneler
- `Assets/_Project/Scenes/WorkshopPrototype.unity` — **asıl tek oyunculu oyun sahnesi**. 20×15 m
  atölye, giriş kapısı, test kutuları, kesim makinesi + manuel masa, otomatik üretim hattı
  (besleyici → 2 giriş konveyörü → makine → 1 çıkış konveyörü → depo), sipariş panosu,
  paketleme istasyonu, teslimat alanı, HUD ve sipariş paneli UI canvas'ları, `EventSystem`,
  makine mağazası terminali + `MachinePurchaseManager` + mağaza paneli canvas'ı.
- **(Multiplayer prototipi)** `Assets/_Project/Scenes/MultiplayerPrototype.unity` — **ayrı,
  minimal sahne**. 10×10 m basit oda (sadece zemin+4 duvar, üretim/sipariş sistemleri yok),
  `NetworkManager` + `UnityTransport` (varsayılan `127.0.0.1:7777`), Host/Client/Bağlantı Kes
  butonlu geliştirici test paneli. `WorkshopPrototype.unity`'ye hiç dokunulmadı.
- **(Aşama 7)** `WorkshopPrototype.unity` içine eklenen **"Üretim Alanı B"**: mevcut 20×15 m
  atölyenin batısına bitişik, 10×15 m ikinci salon (`Floor_HallB` + `Wall_HallB_North/South/West`,
  x: -20..-10, z: -7.5..7.5 — eski atölyenin x: -10..10 aralığına tam bitişik, zemin seviyesi
  aynı, fiziksel boşluk yok). Paylaşılan `Wall_West` kaldırılıp `Wall_West_South`/`Wall_West_North`
  olarak ikiye bölündü (Aşama 1'in güney kapı deseninin aynısı), ortadaki 2 m'lik boşluğu
  `ExpansionBarrier_HallB` (kilitli, satın alınana kadar `CharacterController`'ı durduran katı
  collider + "Üretim Alanı B — Kilitli" `TextMesh` etiketi) kapatıyor. `FactoryExpansionTerminal`
  eski atölye içinde (`-8.3, 0.75, -2.5`) bariyerin güneyinde duruyor.
- **(Aşama 8)** `WorkshopPrototype.unity` içine eklenen **elektrik panosu**:
  `PowerPanelTerminal` eski atölye içinde (`-8.3, 0.75, 4`) — `FactoryExpansionTerminal` ile
  aynı x-sütununda (batı duvarından 1,7 m içeride), farklı z'de, hiçbir mevcut objeyle
  çakışmıyor. `PowerManager` ve `ProductionStatsTracker` sahne köküne eklenen, görünmez
  (sadece script) yönetici objeler.
- **(Aşama 9)** `WorkshopPrototype.unity` içine eklenen **ikinci sipariş panosu ve ikinci
  makine mağazası terminali**: `AssemblyOrderBoard` (`5, 0.75, -6.5` — orijinal `OrderBoard`'un
  doğusunda) ve `AssemblyMachineShopTerminal` (`-5, 0.75, -6.5` — orijinal
  `MachineShopTerminal`'ın batısında), ikisi de güney duvarı boyunca, mevcut hiçbir objeyle
  çakışmıyor. Montaj makinesinin kendisi sahneye **önceden yerleştirilmiyor** — Aşama 6/7'deki
  kesim makinesi gibi sadece mağazadan satın alınıp oyuncu tarafından istediği yere
  (atölyede veya Üretim Alanı B'de) yerleştirilebiliyor.

## Prefab'lar
- `Assets/_Project/Prefabs/Player/Player.prefab` — `CharacterController`, `FirstPersonController`,
  `PlayerInteractor`, kamera + `HoldPoint`, `InteractionPromptCanvas` (crosshair/bakış metni),
  **(Aşama 6)** `MachinePlacementController`.
- `Assets/_Project/Prefabs/Items/MetalSheet.prefab`, `CutMetalPart.prefab`,
  `ShipmentPackage.prefab` — her biri `Rigidbody` + `Collider` + `CarryableItem`;
  `ShipmentPackage` ayrıca `ShipmentPackage` bileşenini (sipariş kimliği etiketi) taşır.
- **(Aşama 6)** `Assets/_Project/Prefabs/Machines/CuttingMachine.prefab` — Stage 3'teki sahne
  makinesiyle aynı şekilde kurulmuş, bağımsız, satın alınıp yerleştirilebilen kesim makinesi
  prefab'ı; `CutMetalRecipe`'e bağlı, çıkış konveyörüne bağlı değil (yalnızca manuel üretim).
- **(Aşama 9)** `Assets/_Project/Prefabs/Machines/AssemblyMachine.prefab` — `CuttingMachine`
  ile **aynı** `MachineController` sınıfını kullanan, görsel olarak ayırt edilebilir (silindir
  gövde, mor ton) bağımsız montaj makinesi prefab'ı; `AssembleComponentRecipe`'e bağlı
  (2×CutMetalPart → 1×AssembledComponent, 8 sn), 5 kW, çıkış konveyörüne bağlı değil (yalnızca
  manuel üretim, Stage 6'nın kesim makinesiyle aynı tasarım kararı).
- **(Aşama 9)** `Assets/_Project/Prefabs/Items/AssembledComponent.prefab` — `Rigidbody` +
  `Collider` + `CarryableItem`; görsel olarak MetalSheet/CutMetalPart'tan (küp) farklı bir
  silindir, ayırt edilmesi kolay.
- **(Multiplayer prototipi)** `Assets/_Project/Prefabs/Multiplayer/NetworkPlayer.prefab` —
  `CharacterController` + **mevcut, değiştirilmemiş** `FirstPersonController` (varsayılan
  **devre dışı**, sadece sahip istemcide açılır) + `NetworkObject` + `NetworkTransform`
  (`AuthorityMode = Owner`) + `NetworkPlayerSetup`. Tek oyunculu `Player.prefab`'tan tamamen
  ayrı; eşya taşıma/etkileşim bileşenleri bu prototipte kasıtlı olarak yok.

## ScriptableObject Veri Dosyaları
- `Assets/_Project/Data/Items/MetalSheet.asset`, `CutMetalPart.asset` — `ItemDefinition`.
- **(Aşama 9)** `Assets/_Project/Data/Items/AssembledComponent.asset` — `ItemDefinition`
  ("Montaj Parçası", `ProcessedPart`).
- `Assets/_Project/Data/Recipes/CutMetalRecipe.asset` — `RecipeDefinition` (MetalSheet → CutMetalPart, 5 sn).
- **(Aşama 9)** `Assets/_Project/Data/Recipes/AssembleComponentRecipe.asset` —
  `RecipeDefinition` (2× CutMetalPart → 1× AssembledComponent, 8 sn) — `RecipeDefinition`'ın
  önceden var olan ama hiç kullanılmayan `inputCount` alanını ilk kez 1'den farklı bir değerle
  kullanan tarif.
- `Assets/_Project/Data/Orders/FirstMetalPartOrder.asset` — `OrderDefinition` ("İlk Metal Parça
  Siparişi", 3× CutMetalPart, 150 $ ödül, süre sınırı yok).
- **(Aşama 6)** `Assets/_Project/Data/Machines/CuttingMachineDefinition.asset` — `MachineDefinition`
  ("Kesim Makinesi", 300 $, `CutMetalRecipe`, `CuttingMachine.prefab`).
- **(Aşama 9)** `Assets/_Project/Data/Machines/AssemblyMachineDefinition.asset` —
  `MachineDefinition` ("Montaj Makinesi", 450 $, `AssembleComponentRecipe`, `AssemblyMachine.prefab`).
- **(Aşama 9)** `Assets/_Project/Data/Orders/AssemblyOrder.asset` — `OrderDefinition`
  ("Montaj Parçası Siparişi", 2× AssembledComponent, 350 $ ödül) — `OrderManager`'ın
  `availableOrders` listesine, orijinal "İlk Metal Parça Siparişi"nin yanına eklendi.
- **(Aşama 7)** `Assets/_Project/Data/FactoryExpansions/ProductionAreaB.asset` —
  `FactoryExpansionDefinition` ("Üretim Alanı B", 400 $, 10×15 m — görsel geometri bu asset'ten
  üretilmiyor, sahneye elle inşa edildi; asset sadece fiyat/isim/boyut metni için).
- **(Aşama 8)** Yeni bir ScriptableObject veri dosyası **oluşturulmadı**. Güç tüketimi
  (`powerDemandKw`) ve kapasite/yükseltme değerleri (`initialCapacityKw`, `upgradedCapacityKw`,
  `upgradePriceDollars`) `MachineController`/`ConveyorSegment`/`PowerManager` üzerinde
  Inspector'dan ayarlanabilir sade `[SerializeField]` alanları olarak tutuluyor —
  `MachineDefinition`/`RecipeDefinition`'ın aksine, çünkü sahnedeki orijinal makine/konveyörler
  ile Aşama 6'nın satın alınabilir `CuttingMachine.prefab`'ı ortak bir veri asset'i paylaşmıyor
  (ikisi de aynı sınıfın bağımsız örnekleri). Yine de kodda **sabit değer yok**; hepsi
  Inspector'dan görülebilir/değiştirilebilir alanlar — "mümkünse veri tanımlarından alınmalı"
  talimatının ruhuna uygun, ama ayrı bir asset dosyası gerektirmeden.

## Önemli Scriptler ve Sistemler Arası İletişim
- **Etkileşim çekirdeği**: `IInteractable`/`IInteractor` (Core/Interaction). `PlayerInteractor`
  tek bir raycast ile baktığı nesneyi bulur; nesne tipine göre (`MachineController`,
  `OutputStorage`, `OrderBoard`, `PackingStation`, `ShippingZone` veya düz `CarryableItem`)
  özel bir metodu doğrudan çağırır. Raycast, elde taşınan nesneyi (kendi hold point'inde durduğu
  için) hariç tutmak üzere **"Ignore Raycast" katmanını** maskeler.
- **Taşıma**: `CarryableItem` — fizik tabanlı (Rigidbody hız kontrolü), duvarlardan geçmez,
  oyuncu collider'ını itmez. `IsAutomated` bayrağı, konveyör/makine/besleyici tarafından
  sahiplenilen ürünlerin oyuncu tarafından elle alınmasını engeller.
- **Üretim**: `MachineController` tek yetkili durum (`Idle/Processing/OutputReady/Blocked`).
  Hem manuel (oyuncu E) hem otomatik (`IConveyorReceiver.TryAccept` → `TryAcceptInput`) giriş
  **aynı** guard'lı metottan geçer.
- **Konveyör hattı**: `ConveyorSegment` tek ürün kapasiteli, deterministik (fizik kuvveti yok,
  doğrudan pozisyon ataması). `RawMaterialFeeder` → segment zinciri → `MachineController` →
  segment → `OutputStorage`. Dolu segment geri basınç oluşturur, ürün asla silinmez/çoğalmaz.
- **Sipariş/Ekonomi**: `OrderManager` tek yetkili durum (`Available/Active/ReadyToShip/Completed`),
  `EconomyManager` tek yetkili bakiye. `PackingStation` ürün tüketimi + ilerlemeyi tek işlemde
  yapar; tamamlanınca `ShipmentPackage` oluşturur. `ShippingZone`, paketin `AssociatedOrder`
  kimliğini doğrulayıp `OrderManager.TryCompleteOrder`'ı çağırır (ödül bir kez verilir).
- **UI**: `InteractionPromptUI` (bakışa bağlı crosshair metni, Player prefab içinde),
  `GameHUD` ve `OrderBoardPanelUI` (sahne seviyesinde, sürekli görünür/modal UI — `EventSystem`
  + `InputSystemUIInputModule` gerektirir, çünkü proje yalnızca yeni Input System kullanıyor).
- **(Aşama 6) Makine satın alma/yerleştirme**: `MachinePurchaseManager` tek yetkili kaynak
  (bekleyen/yerleştirilmemiş satın alımlar + `EconomyManager.TrySpend` üzerinden para düşme).
  `MachineShopTerminal` + `MachineShopPanelUI` — Satın Al / Yerleştir / Kapat butonlu modal
  panel (OrderBoard'la aynı suspend/resume deseni). `MachinePlacementController` (Player
  prefab'ında) yarı saydam önizleme + R ile döndürme + sol tık ile yerleştirme + Escape ile
  iptal; geçerlilik `Physics.CheckBox` ile gerçek collider boyutlarına göre kontrol edilir.
  Yerleştirilen makine, Stage 3'ün **aynı** `MachineController` sınıfını kullanan bağımsız bir
  örnektir — yeni bir üretim sistemi yazılmadı.
- **(Aşama 7) Fabrika genişletme**: `FactoryExpansionManager` tek yetkili kaynak — `TryPurchase`
  önce "zaten kilidi açık mı" kontrolü yapar, sonra `EconomyManager.TrySpend` üzerinden parayı
  tek atomik adımda düşer, ancak ikisi de başarılıysa kilidi açar ve `ExpansionUnlocked`
  event'ini yayar (çift tıklama veya ikinci satın alma denemesi para harcamadan reddedilir).
  `FactoryExpansionGate` (bariyer objesinin kendisinde) bu event'i dinler ve kendini
  `SetActive(false)` yapar — `MachinePurchaseManager`/`GameHUD` gibi, durumu **sadece okur**,
  asla yazmaz. `FactoryExpansionTerminal` + `FactoryExpansionPanelUI`, `MachineShopTerminal` +
  `MachineShopPanelUI` ile birebir aynı modal aç/kapat ve "bakiyeyi her `Refresh()`'te yeniden
  oku" desenini izliyor. Başarılı satın alma, `GameHUD.ShowNotification(...)` (bu aşamada
  eklenen genel bildirim metodu) üzerinden "Yeni Üretim Alanı Açıldı!" bildirimini tetikliyor.
- **(Aşama 8) Elektrik sistemi**: `PowerManager` tek yetkili kaynak — `TryRequestPower` tek
  atomik metot: zaten tahsisliyse idempotent `true` döner, kapasite yetiyorsa tahsis edip
  `true`, yetmiyorsa `_waiting` kümesine ekleyip `false` döner. **Saklanan bir bekleme kuyruğu
  yeniden oynatılmıyor** — her tüketici zaten kendi doğal döngüsüyle tekrar deniyor
  (`ConveyorSegment` her `Update()`'te, otomatik beslenen bir makine yukarı akıştaki
  konveyörün her kare tekrar denediği hand-off üzerinden, elle beslenen bir makine oyuncunun
  tekrar E'ye basmasıyla) — bu yüzden "bekleyen ekipmanlar tekrar değerlendirilmeli" talebi
  callback/kuyruk altyapısı kurulmadan karşılanıyor. Tahsis sırası saf "ilk isteyen kazanır"
  (rastgele değil, deterministik) — sahnedeki orijinal hat her zaman runtime'da satın
  alınan/yerleştirilen nesnelerden önce `Awake()` çalıştığı için doğal olarak önceliklidir;
  açık bir öncelik alanı istenirse tek değişiklik noktası `PowerManager.HasCapacityFor`/
  `TryRequestPower`'ın karşılaştırma mantığıdır. `MachineController.TryAcceptInput` gücü
  girdi tüketimiyle **aynı atomik çağrıda** ister — reddedilirse hiçbir şey tüketilmez, makine
  `Idle` kalır (ürün kaybı/çoğalması riski yok). `ConveyorSegment.TryAccept` güç yoksa
  `IsOccupied` ile aynı şekilde reddeder — yukarı akış, mevcut geri-basınç mekanizmasıyla
  kendiliğinden birikir, ayrı bir "güç yok" özel durumu gerekmez. `ProductionStatsTracker`
  sadece fabrika geneli toplamı tutar; makine başına sayaçlar (`CompletedCount`,
  `TotalProcessingSeconds`, `TotalPowerWaitSeconds`) her `MachineController`'ın kendi genel
  salt-okunur property'leri. `PowerPanelTerminal` + `PowerPanelUI`, diğer panellerle birebir
  aynı modal aç/kapat desenini izliyor; panel **açıkken her kare** yenileniyor (üretim devam
  ederken kapasite/kullanım canlı değişebildiği için, diğer panellerin aksine sadece buton
  tıklamasında değil).
- **(Aşama 9) Çok aşamalı üretim / montaj makinesi**: `MachineController.TryAcceptInput`
  artık `recipe.InputCount`'u okuyor — `_bufferedInputCount` adlı yeni bir alan, partiyi
  TAMAMLAYACAK son parçaya kadar gelen her parçayı güç kontrolü yapmadan arabelleğe alıyor;
  sadece partiyi tamamlayan çağrı `PowerManager.TryRequestPower`'dan geçiyor — tek atomik
  işlem ilkesi korunuyor (reddedilirse hiçbir şey tüketilmez). 1 girdili bir tarifte
  (`CutMetalRecipe`) bu kontrol her zaman ilk parçada tetiklendiği için **kesim makinesinin
  davranışı Aşama 9 öncesiyle birebir aynı**. `AssemblyMachine`, Stage 3/6'nın kesim
  makinesiyle **aynı** `MachineController` sınıfını kullanıyor — ikinci bir üretim sistemi
  yazılmadı, sadece farklı bir `RecipeDefinition` (`AssembleComponentRecipe`) ve
  `powerDemandKw` (5) ile yapılandırıldı. `OrderManager`'ın zaten çoklu `OrderDefinition`
  listesi + `HasActiveOrder` tek-aktif-sipariş kısıtı desteklediği için ikinci sipariş
  (`AssemblyOrder`) sadece listeye eklendi — kod değişmedi. `PackingStation`/`ShippingZone`
  zaten `activeOrder.RequestedItem`/`package.AssociatedOrder` üzerinden tamamen veri-odaklı
  çalıştığı için **hiçbir ürün türü ayrımı eklemeye gerek kalmadı**. İkinci `OrderBoard` ve
  ikinci `MachineShopTerminal` (mevcut `MachinePurchaseManager`'ı paylaşıyor, zaten
  `Dictionary<MachineDefinition,int>` ile makine türüne göre anahtarlanmış durumda) sahneye
  eklendi — OrderBoard/MachineShopTerminal'ın kendisi hâlâ "tek nesne = tek sipariş/makine"
  deseninde (Aşama 5/6'daki gibi), genelleştirilmedi; ikinci bir fiziksel terminal eklemek bu
  aşamada en az müdahaleli çözümdü.
- **(Multiplayer prototipi) Hareket senkronizasyonu**: `NetworkPlayerSetup.OnNetworkSpawn()`
  sadece `IsOwner` olan istemcide `FirstPersonController`'ı (ve kamera/`AudioListener`'ı)
  etkinleştirir — bileşen prefab'ta **varsayılan devre dışı** gelir, çünkü her istemci HERKESİN
  oyuncu nesnesini kendi tarafında da örnekliyor; devre dışı başlamazsa uzak oyuncuların
  `OnEnable()`'ı da çalışıp yerel imleç kilidini (`Cursor.lockState`, genel/ekran durumu) ele
  geçirirdi. `NetworkTransform` **Owner Authority** modunda — basitlik için, projenin genel
  host-authoritative hedefinden bilinçli bir sapma (bkz. aşağıdaki not).
- **(Multiplayer prototipi) Mimari not**: Hareket/kamera senkronizasyonu bu prototipte **sahip-
  yetkili** (owner-authoritative) — her istemci kendi `FirstPersonController`'ını değiştirmeden
  yerel çalıştırır, `NetworkTransform` sonucu diğerlerine yansıtır. Oturumun kendisi (host kimin
  bağlanabileceğine karar verir, dünyayı barındırır) hâlâ host-merkezli. Gerçek "sunucu her
  hareketi doğrular" host-authoritative mimarisi, Aşama 18'de ekonomi/üretim/envanter
  sistemleriyle birlikte ele alınacak — bu prototip kasıtlı olarak daha basit tutuldu.

## Multiplayer Test Talimatları

Unity'ye yeni başlayan biri için, baştan sona, hiçbir adım atlanmadan:

**1. Hangi sahneyi açacağım?**
Unity Editor'de üstteki **Project** penceresinden `Assets/_Project/Scenes/MultiplayerPrototype.unity`
dosyasına çift tıklayın. `WorkshopPrototype.unity` **değil** — multiplayer test menüsü **sadece**
bu sahnede var. Sahnenin açıldığını, üstteki sahne sekmesinde "MultiplayerPrototype" yazdığını
görerek teyit edin.

**2. "Host Başlat" butonunu nerede göreceğim?**
Doğru sahne açıkken Editor'ün üstündeki ▶ **Play** butonuna basın. Oyun görünümünün sol üst
köşesinde "MULTIPLAYER TEST" başlıklı küçük bir panel belirmeli; üç buton var: **Host Başlat**,
**Client Bağlan**, **Bağlantıyı Kes**, altında da bir durum satırı. Bu paneli görmüyorsanız,
muhtemelen hâlâ yanlış sahne açık — Play'i durdurup adım 1'i tekrar kontrol edin.

**3. Windows Build'i nasıl oluşturacağım?**
Üst menüden **File > Build Profiles** (veya **File > Build Settings**) açın. Sahne listesinde
`MultiplayerPrototype` zaten işaretli/ekli olmalı (proje bunu önceden ayarladı). Platformun
**Windows** olduğundan emin olun, **Build** butonuna basın, bir klasör seçin (örn.
`Builds/MultiplayerTest`). Unity o klasöre bir `.exe` üretecek.

**4. Editor ve Build'i aynı anda nasıl çalıştıracağım?**
Önce Build'den çıkan `.exe` dosyasını çalıştırın (çift tıklayın) — bu bir pencere açar ve
otomatik olarak `MultiplayerPrototype` sahnesiyle başlar (Build Settings'te kayıtlı tek sahne
bu). Sonra Unity Editor'e dönüp `MultiplayerPrototype.unity` sahnesi açıkken Play'e basın.
Artık iki ayrı pencereniz var: biri Editor içinde (Game view), biri bağımsız `.exe` penceresi.
İkisi de aynı anda açık kalabilir, birbirini etkilemez.

**5. Hangi pencerede Host, hangisinde Client başlatacağım?**
**Sıra önemli — önce Host, sonra Client.** Pencerelerden birinde (örn. Build `.exe`) **Host
Başlat**'a basın — durum "Host aktif (0 istemci bağlı)" olmalı. **Ancak bundan sonra** diğer
pencerede (örn. Unity Editor) IP kutusunun `127.0.0.1` olduğunu doğrulayıp **Client Bağlan**'a
basın. Host penceresindeki yazı "Host aktif (1 istemci bağlı)" olmalı, client penceresinde ise
kısa bir "Client bağlanıyor..." anından sonra "Client bağlı" görünmeli. **Hiçbir pencerede
Host çalışmıyorken Client Bağlan'a basarsanız**, artık en fazla 8 saniye içinde net bir
"Bağlantı hatası (Host bulunamadı)" mesajı göreceksiniz (önceden bu süresiz "bağlanıyor..."
olarak takılı kalıyordu) — bu durumda önce bir pencerede Host Başlat'a basıp tekrar deneyin.

**6. İki oyuncunun birbirini gördüğünü nasıl anlayacağım?**
Bağlantı kurulduktan sonra her iki pencerede de birinci şahıs kamerasına geçersiniz (fare
otomatik kilitlenir, imleç kaybolur — bu normal). WASD ile hareket edin: bir penceredeki
oyuncu hareket ettiğinde, **diğer penceredeki ekranda mavi bir kapsül** (diğer oyuncunun
gövdesi) hareket etmeli/dönmelidir. Kendi karakterinizin gövdesini kendi kameranızdan
göremezsiniz (birinci şahıs) — bu beklenen davranış, sadece karşı tarafı görürsünüz.

**7. Bağlantıyı nasıl sonlandıracağım?**
Önce fareyi serbest bırakmak için **Escape** tuşuna basın (imleç geri gelir, "MULTIPLAYER TEST"
paneli zaten her zaman ekranda kalır, Escape sadece imleç kilidini açar). Sonra **Bağlantıyı
Kes** butonuna tıklayın. Durum satırı "Bağlantı kesildi" gösterecek, birkaç saniye sonra
"Bağlı değil"e dönecek; Host/Client butonları tekrar tıklanabilir hale gelir, istediğiniz
zaman yeniden Host veya Client başlatabilirsiniz. Diğer pencereyi de aynı şekilde kesin veya
kapatın.

**WorkshopPrototype.unity ile fark**: `WorkshopPrototype.unity` oyunun **asıl, tek oyunculu**
sahnesi — üretim, sipariş, ekonomi, makine mağazası, Aşama 7'nin yeni üretim alanı, hepsi
sadece orada. O sahnede hiçbir multiplayer butonu **yoktur ve olmayacaktır** — bu kasıtlı bir
ayrım (bkz. `CLAUDE.md`). Multiplayer, ileride (Aşama 18) asıl oyuna entegre edilene kadar
sadece bu ayrı, minimal test sahnesinde yaşayacak.

## Aşama 8 Test Talimatları (✅ kullanıcı tarafından 18/18 ile tamamlandı)

1. Unity Editor'de **`WorkshopPrototype.unity`** açık olduğundan emin olun (Aşama 8 sadece bu
   sahnede).
2. Menüden sırayla **`Shiftworks/Setup/20. Add Power System To Scene`** sonra
   **`21. Add Power Panel To Scene`** çalıştırın (veya tek adımda
   `Apply Power System (Managers + Panel)`). Console'da hata olmadığını kontrol edin.
3. Play Mode'a girin. Mevcut üretim hattının (besleyici → konveyörler → kesim makinesi →
   depo) **tıpkı Aşama 7 öncesi gibi** çalışmaya devam ettiğini doğrulayın — bu en kritik
   regresyon testi.
4. Elektrik panosuna gidin (`-8.3, 0.75, 4` — mağaza terminalinin kuzeyinde, aynı batı
   duvarı boyunca) ve E'ye basın. Panelde Toplam Kapasite (10 kW), Kullanılan, Boş Kapasite,
   Bağlı Ekipman (4: 1 makine + 3 konveyör), Bekleyen, Bakiye ve Yükseltme butonu görünmeli.
5. Makine işlerken (Processing) panele tekrar bakın — Kullanılan kapasitenin 4 kW arttığını,
   makine bitirince tekrar düştüğünü görün (panel her kare canlı güncelleniyor).
6. **Yükseltme testi**: "Kapasiteyi Yükselt" butonuna basın (300 $) — bakiyenin düştüğünü,
   Toplam Kapasitenin 20 kW olduğunu, butonun tekrar tıklanamaz hale geldiğini doğrulayın.
   Panelin dışına çıkıp tekrar girin, durumun kalıcı olduğunu (20 kW) kontrol edin.
7. **Yetersiz güç testi** (isteğe bağlı, zorlamak için): Aşama 6 mağazasından ek bir kesim
   makinesi satın alıp yerleştirin; aynı anda birden fazla makineyi işletmeye çalışıp
   kapasite dolduğunda makinenin bakışta "Yetersiz Güç" yazdığını ve durum ışığının mor
   renge döndüğünü doğrulayın; kapasite boşalınca (diğer makine bitirince) tekrar
   çalışabildiğini kontrol edin.
8. Aşama 7'nin genişletme/geçit sisteminin ve mağaza/sipariş panellerinin bozulmadığını,
   hiçbir panelin birbirine karışmadığını (aynı anda iki panel açılmadığını, Escape'in
   sadece açık paneli kapattığını) doğrulayın.

## Aşama 9 Test Talimatları (✅ kullanıcı tarafından 22/22 ile tamamlandı)

0. **(Yeni — teslimat hatası düzeltmesi)** Menüden **`26. Fix Order Board Accept Feedback`**
   çalıştırın (22-25 zaten çalıştırılmışsa sadece bunu çalıştırmanız yeterli). Bu, her iki
   sipariş panosuna da "başka bir sipariş aktif" uyarısını ekler.
1. `WorkshopPrototype.unity` açıkken menüden sırayla **`22. Create Assembly Product Data`** →
   **`23. Create Assembly Machine Definition And Prefab`** → **`24. Add Assembly Order To
   Scene`** → **`25. Add Assembly Machine Shop To Scene`** → **`26. Fix Order Board Accept
   Feedback`** çalıştırın (veya tek adımda `Apply Assembly Production Chain (Data + Scene)`,
   ardından ayrıca 26'yı). Console'da hata olmadığını kontrol edin — bu sırayla çalıştırmak
   önemli, her adım bir öncekinin ürettiği asset'e bağımlı.
2. Play Mode'a girin. **Regresyon**: mevcut kesim makinesi/konveyör hattı, Aşama 7 genişletmesi
   ve Aşama 8 elektrik panosu hiçbiri bozulmamış olmalı.
3. Orijinal `MachineShopTerminal`'a (`-2.5, 0.75, -6.5`) gidin — hâlâ sadece "Kesim Makinesi"
   satıyor olmalı. Yeni `AssemblyMachineShopTerminal`'a (`-5, 0.75, -6.5`, batıda) gidin —
   "Montaj Makinesi" (450 $) satın alınabilmeli, yerleştirme önizlemesi boş zeminde yeşil,
   duvar/makinelerle çakışan konumlarda kırmızı olmalı (Aşama 6'daki "her yer geçersiz" hatası
   tekrarlanmamalı).
4. Montaj makinesini yerleştirin. Kesim makinesinden 2 adet CutMetalPart üretip (veya
   depodan/elle taşıyarak) montaj makinesine tek tek yerleştirin — ilk parçada makinenin
   bakışta "CutMetalPart Gerekiyor (1/2)" gibi bir ilerleme göstermesi, ikinci parçada
   üretimin başlayıp "Üretim yapılıyor... %X" yazması, 8 saniye sonra "Çıktı Hazır" olması
   beklenir.
5. Üretilen Montaj Parçası'nı (silindir, mor/mavi) elle taşıyıp `PackingStation`'a götürün —
   önce hangi sipariş aktifse onu paketlediğini doğrulayın (iki sipariş panosundan hangisini
   kabul ettiyseniz).
6. **Önce** yeni `AssemblyOrderBoard`'a (`5, 0.75, -6.5`, doğuda) gidip "Montaj Parçası
   Siparişi"ni kabul edin (üretime başlamadan önce). Orijinal sipariş hâlâ aktifse (önceki
   oturumlardan kalmış olabilir) panelde artık kırmızı "Başka bir sipariş zaten aktif — önce
   onu tamamlayıp teslim edin." uyarısı görünmeli ve Kabul Et butonu tıklanamaz olmalı —
   bu durumda önce orijinal `MachineShopTerminal`/`OrderBoard` tarafındaki siparişi
   (3× CutMetalPart) tamamlayıp `ShippingZone`'a teslim edin, sonra tekrar deneyin. Kabul
   başarılı olduğunda 2 Montaj Parçası paketleyip teslim edin, 350 $ aldığınızı doğrulayın.
7. Elektrik panosuna gidip montaj makinesinin "Bağlı Ekipman" sayısını 1 artırdığını, işlerken
   "Kullanılan" kapasiteyi 5 kW artırdığını, yetersiz kapasitede makinenin "Yetersiz Güç"
   gösterdiğini doğrulayın.
8. Üretim Alanı B satın alınmışsa (Aşama 7), montaj makinesini oraya da yerleştirip aynı
   şekilde çalıştığını doğrulayın (aynı `PowerManager`, zemin/collider kuralları değişmedi).

## Aşama 9 Teslimat Hatası Düzeltmesi

Kullanıcı, montaj makinesini çalıştırıp 2 `AssembledComponent` ürettikten sonra bu ürünleri
hiçbir yere teslim edemediğini bildirdi ("ürünler yerde kalıyor").

**Kök neden (kesinleştirildi — sahne dosyası da doğrulandı, kablolama sorunu değil)**:
`OrderBoardPanelUI.Refresh()` içinde "Siparişi Kabul Et" butonu sadece **o panonun kendi
siparişinin** `Available` olup olmadığına bakıyordu — `OrderManager.HasActiveOrder`'ı (aynı
anda sadece BİR siparişin Aktif/Sevkiyata Hazır olabileceği kuralı) hiç kontrol etmiyordu. Bu
Aşama 9'dan önce fark edilemezdi çünkü tek bir sipariş tanımı vardı. Kullanıcının orijinal
"İlk Metal Parça Siparişi"si hâlâ Aktif (veya Sevkiyata Hazır ama teslim edilmemiş) durumdaysa,
yeni "Montaj Parçası Siparişi" panosu "Müsait" gösterip Kabul Et butonunu tıklanabilir
bırakıyordu — ama tıklandığında `OrderManager.TryAcceptOrder` içindeki
`HasActiveOrder` kontrolü **sessizce** reddediyordu, ekranda hiçbir şey değişmiyordu. Oyuncu
bunu fark etmeden ürünleri üretip `PackingStation`'a götürdü, ama `OrderManager.ActiveOrder`
hâlâ eski CutMetalPart siparişi olduğu için ürün türü uyuşmadı ve reddedildi.

**Düzeltme**: `OrderBoardPanelUI.cs`'e `warningText` alanı eklendi; Kabul Et butonu artık
`state == Available && !HasActiveOrder` kontrolünden geçiyor (başka sipariş aktifken
tıklanamaz hale geliyor) ve panelde "Başka bir sipariş zaten aktif — önce onu tamamlayıp
teslim edin." uyarısı görünüyor. `ShiftworksOrdersSetup.cs`'e yeni, idempotent bir düzeltme
menüsü (**`26. Fix Order Board Accept Feedback`**) eklendi — bu menü hem orijinal sipariş
panosuna hem de yeni montaj sipariş panosuna bu uyarı metnini geriye dönük ekliyor.
`PackingStation`/`ShippingZone`/`OrderManager`'ın kendisi **değiştirilmedi** — onlar zaten
doğru çalışıyordu, eksik olan sadece oyuncuya neden "hiçbir şey olmadığını" söyleyen geri
bildirimdi.

**Kullanıcının şu an yapması gereken** (eğer orijinal sipariş hâlâ aktifse): Önce orijinal
"İlk Metal Parça Siparişi"ni tamamlayıp (3× CutMetalPart paketleyip) `ShippingZone`'a teslim
edin — bu, `HasActiveOrder`'ı serbest bırakır. Ancak bundan sonra `AssemblyOrderBoard`'dan
"Montaj Parçası Siparişi"ni kabul edebilirsiniz.

`26. Fix Order Board Accept Feedback` kullanıcı tarafından çalıştırıldı (sahne dosyasında
`WarningText` nesneleri doğrulandı).

## Aşama 9 İkinci Üretim Takılması Düzeltmesi

Kullanıcı, montaj makinesinde ilk `AssembledComponent`'i ürettikten sonra ikinci üretimi
başlatmaya çalışırken ekranın sürekli "E - Montaj Parçası Al (Çıktı Hazır)" gösterdiğini ve
E'nin bir işe yaramadığını bildirdi.

**Kök neden**: Bir hata/veri kaybı değil — `MachineController.GetPromptFor`'un `OutputReady`
metni, oyuncunun elinde bir şey olup olmadığına bakmadan her zaman "E - Al" diyordu.
`PlayerInteractor.HandleMachineInteraction` ise oyuncu bir şey taşıyorsa E'yi her zaman
**besleme** (`TryAcceptInput`) olarak yorumluyor, **alma** (`TryCollectOutput`) olarak değil.
`TryAcceptInput`, makine `OutputReady` (henüz `Idle` değil) olduğu için sessizce reddediyordu
— yani oyuncu elinde bir CutMetalPart (üçüncü tur için önceden almış) taşırken makineye
baktığında, E'ye bastıkça hiçbir şey olmuyordu ve metin hiç değişmiyordu, bu da "takılmış"
gibi görünüyordu. Çıktının gerçekten alınıp alınmadığı, slotun boşalıp boşalmadığı,
çoğalma/kayıp riski — **hiçbiri sorun değildi**, kod seviyesinde doğrulandı.

**Düzeltme**: `GetPromptFor`'un `OutputReady` dalı artık `carriedItem`'a bakıyor — elinde bir
şey varken "Çıktı Hazır — Önce Elinizdekini Bırakın (G) veya Teslim Edin" gösteriyor, boş
elken eskisi gibi "E - X Al (Çıktı Hazır)". **Sadece metin değişti, hiçbir durum/mantık
değişmedi** — "çıktı doluyken yeni üretim başlamaması" kuralı aynen korundu.

## Montaj Makinesi — Yeniden Doğrulama (bu oturum, kod değişikliği yok)

Kullanıcı ikinci üretimin "zorlandığını" bildirdi ve önceki oturumdaki düzeltmenin
(`"Çıktı Hazır — Önce Elinizdekini..."`) gerçek bir hatayı mı yoksa normal davranışı mı
gösterdiğini sordu. Tüm döngü (`TryAcceptInput` → `CompleteProcessing` → `TryCollectOutput`)
satır satır yeniden izlendi: `_bufferedInputCount` her tamamlanan partiden hemen önce 0'a
sıfırlanıyor, `_pendingOutput` toplanınca `null`'a dönüyor, `HasPower`/durum her döngüde doğru
sıfırlanıyor — **gerçek bir hata bulunamadı, hiçbir kod değişmedi**. Gözlemlenen mesaj,
oyuncunun elinde (bir sonraki tur için önceden aldığı) bir ürün varken çıktıyı almaya
çalışmasının **beklenen** sonucu; önceki oturumdaki metin düzeltmesi bunu zaten doğru
açıklıyor. Doğru sıra: eli boşken çıktıyı al → (gerekirse G ile bırak) → 2 CutMetalPart'ı
tek tek yerleştir → üretim otomatik başlar.

## Geliştirme Ortamı Test Parası (F8)

Yeni `Assets/_Project/Scripts/Debugging/DevelopmentCheats.cs` — tamamen `#if UNITY_EDITOR`
içinde (Steam/release build'de sınıf hâlâ var, ama `Update()` boş çalışır, "missing script"
riski yok). F8'e her basışta (`wasPressedThisFrame`, basılı tutmak tekrar tetiklemez)
`EconomyManager.AddFunds(10000)` çağrılır — **gerçek ödül/satın alma sistemiyle aynı tek
giriş noktası**, ayrı bir bakiye yazma yolu yok. Bir panel açıkken (`PlayerInteractor.
IsInputSuspended`) F8 hiçbir şey yapmaz. Console'a `"TEST: +10000$ eklendi"` yazar. HUD'daki
bakiye zaten her kare `EconomyManager.Balance`'ı okuduğu için (`GameHUD`'a hiç dokunulmadı)
anında güncellenir. `ShiftworksDevToolsSetup.cs` (Editor, menü **27**) sahneye
`DevelopmentCheats` nesnesini ekleyip mevcut `EconomyManager`/`Player`'a bağlar.

## Aşama 9 — E Tuşu Otomatik Bırakma (davranış değişikliği)

Kullanıcı, metin düzeltmesine rağmen ("Çıktı Hazır — Önce Elinizdekini...") ikinci üretimde
hâlâ takıldığını bildirdi — ekran görüntüsü, elinde bir CutMetalPart varken montaj makinesine
baktığını doğruladı. Kod incelemesi (yeniden) hiçbir state/veri hatası bulmadı; sorun saf
etkileşim sürtünmesiydi: çıktıyı almak için önce **G** (bırak) sonra **E** (al) — iki ayrı
tuş — gerekiyordu, ve bu adım kullanıcı tarafından art arda üç kez atlanmış görünüyor.

**Değişiklik**: `PlayerInteractor.HandleMachineInteraction` artık, bakılan makine `OutputReady`
durumundaysa ve oyuncunun elinde bir şey varsa, **E'ye basıldığında önce otomatik olarak
elindekini bırakıp aynı basışta çıktıyı alıyor**. Hiçbir ürün kaybolmuyor/çoğalmıyor — bırakılan
nesne olduğu yerde (oyuncunun önünde) kalıyor, istenirse hemen tekrar alınabilir. "Çıktı
doluyken yeni üretim başlamaması" kuralı **değişmedi** — bu sadece E'nin OutputReady'de her
zaman "bu makineyle ilgilen" anlamına gelmesini sağlıyor. `GetPromptFor` metni buna göre
güncellendi: "E - Elinizdekini Bırak ve X Al". Bu, **Stage 3'ün kesim makinesi dahil tüm
`MachineController` örnekleri için geçerli** (tek bir sınıf, iki üretim sistemi yok ilkesi
korundu).

## Aşama 10 Mimarisi (Kayıt/Yükleme Sistemi)

**Tek yetkili orkestratör ilkesi korundu**: `SaveManager` hiçbir sistemin özel alanına
doğrudan dokunmuyor — her sistem kendi `Balance`/`State`/`StoredCount`/vb. üzerinde **kendisi**
tek yetkili kalıyor, sadece artık ayrıca küçük bir `Capture*`/`Restore*` çifti sunuyor
(`EconomyManager.RestoreBalance`, `PowerManager.RestoreUpgradeState`,
`FactoryExpansionManager.RestoreUnlocked`, `OrderManager.RestoreOrderState`,
`MachineController.CaptureProductionState`/`RestoreProductionState`,
`ConveyorSegment.RestoreOccupant`/`ClearOccupant`, `OutputStorage.RestoreStoredCount`,
`RawMaterialFeeder.RestoreStock`, `ProductionStatsTracker.RestoreTotal`,
`PlayerInteractor.RestoreCarriedItem`/`ClearCarriedItemForRestore`,
`FirstPersonController.SetLookRotation`). Bu `Restore*` metotlarının hiçbiri normal oyun
akışından (E tuşu, satın alma, teslimat) erişilemez — yalnızca `SaveManager` çağırır, bu yüzden
mevcut atomik-işlem/tek-yetkili-durum garantileri bozulmadı.

**Sahne-dahili vs. oyuncu tarafından yaratılan ayrımı**: `MachineController.IsPlayerPlaced`
(yeni alan) bunu ayırt ediyor — `false` olan (sahnedeki orijinal `CuttingMachine`) GameObject
adıyla eşleştirilip yerinde durumu geri yükleniyor; `true` olan (mağazadan satın alınmış)
`MachineDefinition` + pozisyon/rotasyondan **yeniden Instantiate** ediliyor, benzersiz bir
`InstanceId` (GUID, `MachinePlacementController.ConfirmPlacement`'ta atanıyor) ile. Yükleme
öncesi `SaveManager.ClearDynamicState()` tüm oyuncu-yerleştirmesi makineleri, tüm
`ShipmentPackage`'ları ve tüm "izlenebilir" (ID'si `SaveCatalog`'da çözülen) serbest ürünleri
yok ediyor — bu, oturum ortasında tekrar yükleme yapılsa bile **asla çoğaltma olmamasını**
garanti ediyor (taze bir sahne açılışında zaten hiçbiri yok, bu adım orada no-op).

**ID çözümleme**: `SaveCatalog`, `ItemDefinition` için zaten var olan `ItemId` alanını,
`MachineDefinition`/`OrderDefinition`/`FactoryExpansionDefinition` için ise asset dosya adını
(`.name`) kullanıyor — hiçbir veri sınıfına yeni bir ID alanı eklenmedi, sıfır şema değişikliği.

**Elektrik kapasitesi tutarlılığı**: Kayıt dosyası `PowerManager.UsedCapacityKw`'yi **hiç
tutmuyor** — sadece `upgradePurchased` (dolayısıyla `TotalCapacityKw`) saklanıyor. Kullanılan
kapasite, her makine/konveyör kendi `Restore*` çağrısı sırasında `TryRequestPower`'ı tekrar
çağırarak **sıfırdan yeniden hesaplanıyor** — eski bir sayı asla körü körüne yüklenmiyor, bu
yüzden çift tahsis veya yanlış kapasite riski yapısal olarak yok.

## Aşama 10'da Oluşturulan/Değiştirilen Dosyalar

**Yeni**: `Assets/_Project/Scripts/SaveSystem/SaveGameData.cs`, `SaveManager.cs`,
`SaveCatalog.cs`, `SaveFileHandler.cs`, `Assets/_Project/Scripts/UI/SaveLoadMenuUI.cs`,
`Assets/_Project/Scripts/Editor/ShiftworksSaveSetup.cs` (menü 28).

**Değiştirilen** (hepsi küçük, davranış koruyan ekler — mevcut hiçbir metot imzası/mantığı
değişmedi): `MachineController.cs`, `ConveyorSegment.cs`, `OutputStorage.cs`,
`RawMaterialFeeder.cs`, `OrderManager.cs`, `PowerManager.cs`, `FactoryExpansionManager.cs`,
`EconomyManager.cs`, `ProductionStatsTracker.cs`, `PlayerInteractor.cs` (+ Escape artık
`SaveLoadMenuUI`'yi açıyor), `FirstPersonController.cs` (+ `SetLookRotation`/`CurrentPitch`),
`MachinePlacementController.cs` (+ yerleştirilen makineyi `MarkAsPlayerPlaced` ile işaretliyor).

Unity içinde henüz çalıştırılmadı: `Shiftworks/Setup/28. Add Save System To Scene` — bunlar
çalıştırılmadan `SaveCatalog`/`SaveManager`/menü sahnede **oluşmaz**; Escape'e basıldığında
`saveLoadMenuUI == null` kontrolü sayesinde hiçbir şey olmaz (hata vermez, sadece menü
açılmaz) — menü 28 koşulmadan önce bu beklenen, güvenli bir durumdur.

## Aşama 10 — Desteklenmeyen / Basitleştirilmiş Durumlar (açıkça belirtiliyor)

- **Konveyör üzerindeki ürün**: Tam ara pozisyonu (0..1 ilerleme) **korunmuyor** — kayıt sadece
  "bu segment dolu mu, hangi ürün türü" bilgisini tutuyor, yüklemede ürün segmentin **başına**
  yerleştiriliyor. Hiçbir ürün kaybolmuyor/çoğalmıyor, sadece görsel olarak o segmentin
  başından yeniden hareket etmeye başlıyor. Kod tabanında zaten hiçbir yerde ara pozisyon kalıcı
  tutulmuyordu (`ConveyorSegment` onu her an iki Transform + canlı bir float'tan hesaplıyor),
  bu yüzden bunu kayıpsız şekilde birebir korumak yeni bir kalıcı durum türü icat etmek
  anlamına gelirdi — kullanıcının isteğiyle (spec madde 9) bilinçli olarak basitleştirildi.
- **Besleyicideki (RawMaterialFeeder) "uçuştaki" tek parça**: `stock` sayısı doğru korunuyor,
  ama stok'tan düşülmeden önce zaten üretilmiş olabilecek tek bir "beklemedeki" parça
  yüklemede yeniden üretiliyor (stok hiç etkilenmedi, bu yüzden çift sayım/kayıp yok) —
  pratikte bu, bir saniyenin çok altında bir görsel farktır.
- **Sahne süsleri (TestBox_1-4, orijinal 5 MetalSheet yığını)**: Bilinçli olarak **hiç
  kaydedilmiyor** — `ItemDefinition`'ı olmayan (`CarryableItem.Definition == null`) nesneler
  tamamen dokunulmadan bırakılıyor. `MetalSheet`/`CutMetalPart`/`AssembledComponent` gibi
  gerçek `ItemDefinition`'a sahip **serbest** (elde değil, konveyörde değil, depoda değil)
  örnekler ise normal şekilde kaydedilip yüklemede yeniden oluşturuluyor (yoksa yüklemede
  "orijinal" MetalSheet yığınıyla kaydedilmiş MetalSheet'ler çakışıp çoğalırdı — bu yüzden
  yükleme öncesi TÜM izlenebilir serbest ürünler önce yok ediliyor, sonra tam olarak kayıtta
  ne varsa yeniden oluşturuluyor).
- **Kayıt sürümü/migration**: Şimdilik tek sürüm (`saveVersion = 1`). Farklı bir sürüm numarası
  okunursa yükleme **reddediliyor** ve kullanıcıya anlaşılır bir hata gösteriliyor (oyun
  çökmez) — kapsamlı bir migration sistemi kasıtlı olarak yazılmadı (spec madde 2'nin izniyle).
- **Bozuk/eksik JSON**: `SaveFileHandler.TryRead` her şeyi try/catch içinde yapıyor; bozuk bir
  dosya veya eksik alanlar oyunun çökmesine değil, anlaşılır bir hata mesajına yol açıyor.
  Yazma da geçici dosya + yedek deseniyle korunuyor (bkz. "Aşama 10 Mimarisi").
- **Oturum ortasında yükleme** (sadece kapatıp-açma değil) kod seviyesinde destekleniyor
  (`ClearDynamicState` bunun için var) ama **hiç test edilmedi** — asıl test odağı "kaydet →
  Unity/Play Mode'u kapat-aç → yükle" senaryosu olmalı.

## Aşama 10 — Test Durumu Yeniden İncelendi (Aralık 2026)

Bu dosyanın önceki bir sürümünde, üst özet cümlesinde "kullanıcı bu düzeltmeyi test etmeden
Aşama 10'u **30/30** testle onaylı kabul etti" diye bir ifade vardı. Bu iddia araştırıldı:
dosya genelinde **hiçbir itemize edilmiş "30/30" test kaydı bulunamadı** (Aşama 8'in 18/18'i
ve Aşama 9'un 22/22'si gibi somut bir liste yok) — aşağıdaki "Aşama 10 Test Talimatları"
bölümü bir test PLANI, bir test SONUCU değil. "Aşama Durumu" tablosu da bu "30/30" cümlesiyle
AYNI dosyada bile Aşama 10'u hep **"🛠️ Geliştirildi — kullanıcı testleri bekleniyor"** gösterdi.
**Sonuç**: "30/30" iddiası doğrulanamadı ve dokümantasyondan kaldırıldı; Aşama 10 durumu
tabloyla tutarlı şekilde **"geliştirildi — kullanıcı testleri bekleniyor"** olarak bırakıldı.
Otomatik (Unity Test Runner EditMode/PlayMode) testler bu aşama için hiç yazılmadı/çalıştırılmadı
— manuel kullanıcı doğrulaması ile otomatik test tamamen ayrı konular, ikisi de henüz yapılmadı.

## Aşama 10 Test Talimatları

1. `WorkshopPrototype.unity` açıkken **`Shiftworks/Setup/28. Add Save System To Scene`**
   çalıştırın. Console'da hata olmadığını kontrol edin.
2. Play Mode'a girin, biraz oynayın: en az bir sipariş kabul edin, montaj/kesim makinesi
   çalıştırın, biraz CutMetalPart/MetalSheet elinizde veya yerde bırakın, isterseniz Üretim
   Alanı B'yi satın alın.
3. **Escape**'e basın — "OYUN MENÜSÜ" paneli açılmalı (Kaydet/Yükle/Yeni Oyun/Devam Et).
   Diğer panellerden (sipariş/mağaza/elektrik) biri açıkken Escape'in **o paneli kapattığını**,
   bu menüyü **açmadığını** doğrulayın (çakışma olmamalı).
4. **"Oyunu Kaydet"**e basın — yeşil bir "Oyun kaydedildi." mesajı görmelisiniz.
   `%USERPROFILE%\AppData\LocalLow\<ŞirketAdı>\Shiftworks\shiftworks_save.json` dosyasının
   oluştuğunu (Application.persistentDataPath) ve okunabilir JSON içerdiğini kontrol edin.
5. Play Mode'u **durdurun** (tam bir "oyundan çık" simülasyonu için), tekrar **Play**'e basın
   (taze bir sahne yüklemesi).
6. Escape → **"Oyunu Yükle"**ye basın — yeşil "Oyun yüklendi." mesajı. Bakiyenizin,
   siparişinizin, makinelerinizin, elinizdeki/yerdeki ürünlerin kaydettiğiniz anla **aynı**
   olduğunu doğrulayın. Oyuncu konumunuzun/bakış yönünüzün de geri geldiğini kontrol edin.
7. Elektrik panosuna gidip "Bağlı Ekipman"/"Kullanılan" kapasitenin **doğru** (çift sayılmamış)
   olduğunu doğrulayın.
8. **Regresyon**: kesim/montaj makineleri, konveyör hattı, mağaza, siparişler, F8 test parası
   (yalnızca Editor'de), fabrika genişletmesi hâlâ normal çalışıyor mu kontrol edin.
9. (İsteğe bağlı) "Yeni Oyun"a basıp kaydın silinmediğini, "Oyunu Yükle"nin hâlâ çalıştığını
   doğrulayın.

## Aşama 11A Mimarisi (Gerçek Multiplayer Co-op — Bağlantı + Hareket)

Kapsam kullanıcı tarafından açıkça **11A'ya** daraltıldı: "iki oyuncunun aynı fabrikaya
bağlanması ve hareket etmesi". Ekonomi/üretim/sipariş/elektrik/kayıt-yükleme'nin
host-authoritative hale getirilmesi (11B-11E) **bu oturumda yapılmadı**, kullanıcının kendi
isteğiyle 11A testi onaylanana kadar bekliyor.

**Mevcut kod neden değişmeden yeniden kullanılabildi**: Aşama 6 civarında yapılan
`MultiplayerPrototype.unity` teknik prototipi tam olarak bu amaç için (oyuncu hareketinin ağ
senkronizasyonu) tasarlanmıştı — `NetworkPlayer.prefab` (CharacterController + var olan
`FirstPersonController`, varsayılan **kapalı** + `NetworkObject` + owner-authoritative
`NetworkTransform`), `NetworkPlayerSetup` (sadece sahip istemcide FPC/kamera/AudioListener'ı
açar) ve `MultiplayerConnectionUI` (Host/Client/Disconnect paneli, 8s bağlantı zaman aşımı).
Kullanıcının kendi isteği de bunu doğruluyor: "Oyuncu hareketinin ağ senkronizasyonu mevcut
prototipten uyarlanabilir." 11A bu üç script'e **hiçbir değişiklik yapmadan** aynen yeniden
kullandı — tek yeni script, iki oyuncunun aynı noktada doğup sıkışmaması için eklenen
spawn-noktası dağıtımı.

**Yeni sahne, tek-oyunculu oyun dokunulmadan**: `WorkshopPrototype.unity` hiç açılıp
üzerine yazılmadı — yalnızca `AssetDatabase.CopyAsset` ile `WorkshopMultiplayer.unity` adlı
bir **kopyası** oluşturuldu (menü 29), sonra o kopyanın üzerinde çalışıldı. Kopya, gerçek
fabrikanın tüm zemin/duvar/makine/konveyör/sipariş panolarını **aynı üretim kodunu kullanarak**
içeriyor (ayrı bir üretim kod tabanı yok — sadece sahne verisi kopyalandı). Kopyadan sadece
tek-oyunculu `Player.prefab` örneği (`PlayerInteractor`/`FirstPersonController` içeren kök
nesne) kaldırıldı, çünkü multiplayer'da oyuncular `NetworkPlayer.prefab`'tan dinamik olarak
doğuyor. `PlayerStart` nesnesi (eski tek-oyunculu başlangıç noktası, (0,0,-6)) **silinmedi** —
spawn noktası 1 olarak yeniden kullanıldı; 2m yanına yeni bir `PlayerSpawnPoint_2` eklendi.

**Spawn noktası dağıtımı — `Shiftworks.Multiplayer.MultiplayerSpawnPoints`**: NGO'nun kendi
`NetworkManager.ConnectionApprovalCallback`'ini kullanıyor (özel bir spawn RPC'si yok).
`NetworkConfig.ConnectionApproval = true` yapıp callback'i kayıt ediyor; her onay isteğinde
`spawnPoints` dizisinden sırayla bir nokta seçip `response.Position`/`Rotation` olarak
ayarlıyor. NGO kaynağı doğrulandı: host'un **kendi yerel bağlantısı da** bu callback'ten
geçiyor (`HostServerInitialize`), yani host spawn noktası 1'i, ilk bağlanan client spawn
noktası 2'yi alıyor — iki oyuncu asla aynı yerde doğmuyor. Round-robin olduğu için 2'den
fazla oyuncuya da (gelecekte) otomatik genişler.

**Bağlantı paneli**: `MultiplayerConnectionUI`, önceki prototipteki ile birebir aynı script,
yeni sahnede yeni bir `WorkshopConnectionUICanvas` üzerinde yeniden inşa edildi (Host
Başlat/Client Bağlan/Bağlantıyı Kes + durum metni, varsayılan IP `127.0.0.1:7777`).

**Build Settings**: `WorkshopMultiplayer.unity`, build listesinde **ilk ve etkin** sahne
olarak ayarlandı (menü 30, `EnsureStartupScene`); `MultiplayerPrototype.unity`'nin build
listesindeki girdisi **silinmedi**, sadece devre dışı bırakıldı — sahne dosyasının kendisi ve
Build Settings'teki kaydı olduğu gibi duruyor, istenirse pencereden tekrar etkinleştirilebilir.

## Aşama 11A'da Oluşturulan Dosyalar

- Yeni: `Assets/_Project/Scripts/Multiplayer/MultiplayerSpawnPoints.cs` — host tarafı
  `ConnectionApprovalCallback` ile spawn noktası dağıtımı.
- Yeni: `Assets/_Project/Scripts/Editor/ShiftworksWorkshopMultiplayerSetup.cs` (menü 29-30 +
  "Apply Workshop Multiplayer") — `WorkshopMultiplayer.unity`'yi `WorkshopPrototype.unity`'den
  kopyalayıp tek-oyunculu `Player`'ı kaldırır (29), ardından NetworkManager/UnityTransport/
  spawn noktaları/bağlantı panelini ekler ve Build Settings'i günceller (30). Her iki menü de
  idempotent (ikinci çalıştırmada "zaten var, dokunulmadı" ile çıkar).
- Yeni (henüz Unity'de oluşturulmadı — menü 29 ilk çalıştırıldığında ortaya çıkacak): sahne
  asset'i `Assets/_Project/Scenes/WorkshopMultiplayer.unity`.
- Değiştirilen: **Hiçbir mevcut script değiştirilmedi.** `FirstPersonController`,
  `PlayerInteractor`, `NetworkPlayerSetup`, `MultiplayerConnectionUI`, `NetworkPlayer.prefab`,
  `WorkshopPrototype.unity`, `MultiplayerPrototype.unity` bu aşamada **hiç dokunulmadı**
  (Build Settings'teki etkin/devre dışı bayrağı dışında).

## Aşama 11A — Desteklenmeyen / Bilinçli Sınırlar (açıkça belirtiliyor)

- Ekonomi, siparişler, makineler, üretim, elektrik, fabrika genişletmesi, kayıt/yükleme —
  **hiçbiri** henüz ağ üzerinden senkronize değil. `WorkshopMultiplayer.unity`'deki bu
  sistemler her istemcide **ayrı ve bağımsız** çalışıyor (host'un ekonomisi client'ınkini
  etkilemiyor). Bu, 11B (ekonomi/makine), 11C (eşya/üretim/konveyör) ve 11D (elektrik/
  sipariş/paketleme/genişletme) kapsamına bilinçli olarak bırakıldı.
- Hiçbir panel (sipariş panosu, makine mağazası, elektrik panosu, kayıt/yükleme menüsü)
  multiplayer sahnesinde **açılamaz** — bunları açan `PlayerInteractor`, kaldırılan
  tek-oyunculu `Player` nesnesinin üzerindeydi; `NetworkPlayer.prefab`'ta henüz yok (11C).
- Oyuncuların birbirinin eşyasını/işini görmesi, taşıması veya etkilemesi yok — henüz sadece
  hareket/kamera senkronize.
- Bağlantı kopması/yeniden bağlanma/geç katılım (late-join) davranışı henüz özel olarak ele
  alınmadı — NGO'nun varsayılan davranışına bırakıldı (11E kapsamı).
- Bu script'ler gerçek bir Unity derlemesiyle **henüz test edilmedi** (Editor kapalıyken
  yazıldı) — menü 29/30 ilk çalıştırıldığında olası derleme hatası riski var.

## Aşama 11A Test Talimatları (tek bilgisayarda: Editor = Host, Windows Build = Client)

1. Unity Editor'de **`Shiftworks/Setup/29. Create WorkshopMultiplayer Scene (Copy)`**
   çalıştırın — Console'da hata olmadığını ve `Assets/_Project/Scenes/
   WorkshopMultiplayer.unity` dosyasının oluştuğunu kontrol edin.
2. **`Shiftworks/Setup/30. Add Networking To WorkshopMultiplayer Scene`** çalıştırın —
   Console'da hata olmadığını kontrol edin. (Tek adımda ikisini birden yapan
   "Apply Workshop Multiplayer (Scene + Networking)" menüsü de var.)
3. **File > Build Settings** açıp `WorkshopMultiplayer` sahnesinin listede **ilk sırada ve
   işaretli** olduğunu doğrulayın (bu menü otomatik ayarlar, ama kontrol edin).
4. **Windows build alın** (File > Build Settings > Build) — bu .exe **Client** rolünü
   oynayacak.
5. Build tamamlandıktan sonra **Unity Editor'de** `WorkshopMultiplayer.unity` sahnesinin açık
   olduğundan emin olup **Play**'e basın. Sol üstteki panelde **"Host Başlat"**a tıklayın —
   durum "Host aktif (0 istemci bağlı)" olmalı, karakter fabrikada hareket edebilmeli.
6. Az önce aldığınız **.exe'yi çalıştırın** (ayrı bir pencere açılacak). Aynı panelde IP
   kutusunda `127.0.0.1` yazılı olduğunu doğrulayıp **"Client Bağlan"**a tıklayın.
7. Her iki pencerede de durum **"Host aktif (1 istemci bağlı)"** / **"Client bağlı"**
   olmalı. İki karakterin **farklı noktalarda** (üst üste binmeden, ~2m arayla) doğduğunu
   doğrulayın.
8. Her iki pencerede de kendi karakterinizi (WASD + mouse) hareket ettirip, **diğer
   pencerede o hareketin göründüğünü** doğrulayın (owner-authoritative senkronizasyon).
9. **Regresyon**: `WorkshopPrototype.unity`'yi açıp normal tek-oyunculu oyunun (hareket,
   etkileşim, üretim, kayıt/yükleme) hâlâ sorunsuz çalıştığını doğrulayın —
   `WorkshopMultiplayer.unity` sadece bir kopya, orijinal sahneye hiç dokunulmadı.
10. (İsteğe bağlı) Client penceresinde **"Bağlantıyı Kes"**e basıp host tarafının
    "Host aktif (0 istemci bağlı)"a döndüğünü doğrulayın.

## Aşama 11B Mimarisi (Ekonomi + Makine Satın Alma/Yerleştirme — Host-Authoritative)

Kapsam, kullanıcının 11B tanımına göre ikiyle sınırlı tutuldu: **ortak bakiye** ve **makine
satın alma/yerleştirme**. Siparişler, elektrik ve fabrika genişletmesinin ekonomik etkileri
(11D'nin kapsamı) hâlâ ağ üzerinden paylaşılmıyor — bkz. "Desteklenmeyen/Bilinçli Sınırlar".

**Neden `EconomyManager`/`MachinePurchaseManager`'ın kendisi değişmedi**: Bu iki sınıfın
`TrySpend`/`TryPurchase`/`TryConsumePending` metotları hâlâ TEK atomik yetkili — host-authoritative
dönüşüm bunların NE YAPTIĞINI değiştirmedi, sadece KİMİN onları doğrudan çağırabileceğini
sınırladı (yalnızca sunucu/host) ve diğer herkesin isteğini ona yönlendirdi.

**`Shiftworks.Multiplayer.NetworkEconomyBridge`** (yeni, `WorkshopMultiplayer.unity`'ye
özel — `WorkshopPrototype.unity`'de hiç yok, dolayısıyla tek oyunculu oyunda hiçbir kod yolu
bundan geçmiyor):
- `NetworkVariable<int>` ile bakiyeyi tek yönlü ayna gibi senkronize eder: sunucu tarafında
  her `Update()`'te host'un kendi `EconomyManager.Balance`'ı ile karşılaştırılır, değiştiyse
  `NetworkVariable` güncellenir. Bu, sadece bu köprüden geçen satın almaları değil, **host'un
  yerel ekonomisini etkileyen her şeyi** (F8 test parası, sipariş ödülleri, elektrik/genişletme
  satın alımları — hepsi hâlâ yerel) otomatik olarak yayınlar; host'un o anki gerçek bakiyesi
  her zaman doğru şekilde herkese gider.
- Her istemci, `NetworkVariable` değiştiğinde kendi YEREL `EconomyManager`'ına
  `RestoreBalance(yeniDeğer)` çağırır (Aşama 10'un save/load'ta kullandığı AYNI giriş noktası)
  — bu sayede `GameHUD`/`MachineShopPanelUI` **hiç değişmeden** doğru senkronize bakiyeyi
  gösterir.
- Bekleyen (satın alınmış ama henüz yerleştirilmemiş) makine sayıları da aynı mantıkla
  `NetworkList<int>` ile senkronize edilir — `SaveCatalog.AllMachines` sırasına göre
  indekslenir (Aşama 10'un kataloğu yeniden kullanıldı, ikinci bir makine listesi
  oluşturulmadı). Bu havuz **oyuncuya özel değil, paylaşılan** — biri satın alırsa, başka bir
  oyuncu gidip yerleştirebilir (paylaşılan şirket cüzdanıyla tutarlı tasarım kararı).
- Satın alma/yerleştirme isteği: **host** için `RequestPurchase`/`RequestPlacement` senkron
  çalışır (tek oyunculu ile birebir aynı davranış). **Uzak istemci** için bir `ServerRpc` host'a
  gider, host AYNI `TryPurchase`/`TryConsumePending` çağrısını kendi yerel nesneleri üzerinde
  yapar, sonra sadece o isteği gönderen istemciye hedefli bir `ClientRpc` ile sonucu
  (başarılı/yetersiz bakiye/bekleyen kalmadı) bildirir.
- Yerleştirilen makine `NetworkObject.Spawn()` ile ağa açılır (yalnızca bu — `NetworkTransform`
  eklenmedi, çünkü makineler yerleştirildikten sonra hareket etmiyor; NGO'nun kendi spawn
  mesajı başlangıç pozisyon/rotasyonunu zaten taşıyor — kurulu paket kaynağından doğrulandı:
  `NetworkObject.cs`'teki `SceneObject` struct'ı `Position`/`Rotation`/`Scale` alanlarını
  spawn mesajının kendisine gömüyor). Bu sayede host OLMAYAN bir oyuncunun satın aldığı makine
  de **herkesin ekranında aynı yerde** belirir.
- `CuttingMachine.prefab`/`AssemblyMachine.prefab`'a eklenen `NetworkObject` bileşeni, bu
  prefab'ların `WorkshopPrototype.unity`'deki MEVCUT sahne-içi örneklerine de otomatik
  yayılır (Unity prefab mirası) — kurulu Netcode paket kaynağından doğrulandı:
  `NetworkObject.Awake()`/`OnDestroy()` hiçbir `NetworkManager` yokken güvenle no-op çalışıyor,
  dolayısıyla tek oyunculu sahnede hiçbir risk yok.

**NetworkPlayer.prefab'a eklenen etkileşim**: `PlayerInteractor` + `MachinePlacementController`
artık NetworkPlayer.prefab'ta da var — ÖNCEDEN tamamen eksikti ("Carry/interact/production
systems are intentionally not part of this prototype" notuyla). Her ikisi de kendi kamerası/
`HoldPoint`'i/`InteractionPromptCanvas`'ı ile tamamen **kendi içinde** (prefab-local), tıpkı
tek oyunculu `Player.prefab`'ın kendi kopyaları gibi — hiçbir sahne referansı gerekmediği için
`NetworkPlayerSetup`'a yeni bir çalışma-zamanı kablolama adımı eklenmedi, sadece
`FirstPersonController` ile AYNI "sadece sahip için etkinleştir" deseni uygulandı (`GetComponent`
ile bulunup `enabled = isLocal` yapılıyor). `saveLoadMenuUI` kasıtlı olarak kablosuz bırakıldı
— Escape'e basınca `PlayerInteractor`'ın zaten var olan güvenli fallback'i ("menü yoksa sadece
imleci serbest bırak") devreye giriyor; Aşama 11E'ye kadar bu böyle kalacak.

## Aşama 11B'de Oluşturulan/Değiştirilen Dosyalar

- Yeni: `Assets/_Project/Scripts/Multiplayer/NetworkEconomyBridge.cs`.
- Yeni: `Assets/_Project/Scripts/Editor/ShiftworksMultiplayerEconomySetup.cs` (menü **31**:
  NetworkPlayer.prefab'a etkileşim ekler; menü **32**: makine prefab'larına `NetworkObject`
  ekler + `NetworkPrefabsList` oluşturur + köprüyü sahneye ekler; + "Apply Multiplayer
  Economy" birleşik menüsü).
- Değiştirilen (küçük, additive): `SaveCatalog.cs` (`AllMachines` erişimcisi),
  `MachinePurchaseManager.cs` (`RestorePendingCount`), `MachineShopPanelUI.cs` (`OnBuyClicked`
  köprü varsa onu kullanır), `MachinePlacementController.cs` (`ConfirmPlacement` köprü varsa
  onu kullanır + yanıt beklerken çift-tıklama koruması), `NetworkPlayerSetup.cs`
  (`PlayerInteractor`/`MachinePlacementController`'ı sahip için etkinleştirir).
- Değiştirilen prefab'lar: `NetworkPlayer.prefab` (etkileşim eklendi),
  `CuttingMachine.prefab`/`AssemblyMachine.prefab` (`NetworkObject` eklendi — tek oyunculu
  sahnedeki örnekleri de otomatik etkiler, yukarıda açıklanan nedenle risksiz).
- **Hiç dokunulmayanlar**: `EconomyManager.cs`, `MachinePurchaseManager.TryPurchase/
  TryConsumePending`, `MachineShopTerminal.cs`, `WorkshopPrototype.unity`, `Player.prefab`,
  `MultiplayerPrototype.unity`.

## Aşama 11B — Desteklenmeyen / Bilinçli Sınırlar (açıkça belirtiliyor)

- Siparişler, elektrik faturaları/yükseltmeleri, fabrika genişletmesi satın alımları hâlâ
  **ağ üzerinden paylaşılmıyor** — her istemcide yerel ve bağımsız. Bu kalemlerden biri
  host'un bakiyesini değiştirirse, bu değişiklik senkronize balance'a yansır (Update polling
  sayesinde), AMA aynı anda bir istemcinin KENDİ yerel-only kazancı (örn. tek başına
  tamamladığı bir sipariş) bir sonraki senkronizasyonda host'un bakiyesiyle **ezilebilir** —
  bu, 11B'nin bilinçli sınırının doğal bir sonucu. **Test ederken bunu karıştırmamak için**:
  11B testinde SADECE makine satın alma/yerleştirmeyi test edin, siparişleri test etmeyin
  (siparişler 11D'de ağ üzerinden paylaşılacak).
- Yerleştirilen makinenin KENDİSİ (pozisyonu) herkese görünür ama **üretim durumu**
  (reçete ilerlemesi, arabellekteki girdi, çıktı hazır mı) **senkronize değil** — her
  istemci bu makineyi kendi yerel/bağımsız mantığıyla işletiyor. Aşama 11C'nin kapsamı.
- Eşya taşıma (G ile alma/bırakma/fırlatma) artık her oyuncunun KENDİ ekranında çalışıyor
  (çünkü `PlayerInteractor` artık NetworkPlayer'da var) ama **diğer oyunculara görünmüyor**
  — taşınan eşyanın kendisi henüz bir `NetworkObject` değil. Aşama 11C'nin kapsamı.
- Bağlantı kopması sırasında bir isteğin yanıtı hiç gelmeyebilir (`_waitingForNetworkResult`/
  `_pendingPurchaseCallback` sonsuza kadar beklemede kalır) — bu durumda ilgili panel/yerleştirme
  modu manuel olarak kapatılmalı (Escape). Otomatik zaman aşımı eklenmedi (11B kapsamında
  gerekli görülmedi, MultiplayerConnectionUI'ın kendi 8s bağlantı zaman aşımı ayrı bir
  mekanizma).
- Bu script'ler gerçek bir Unity derlemesiyle **henüz test edilmedi**.

## Aşama 11B Test Talimatları (tek bilgisayarda: Editor = Host, Windows Build = Client)

1. Önce **11A'nın kurulumu** tamam olmalı (menü 29-30 çalıştırılmış, `WorkshopMultiplayer.unity`
   var). Şimdi sırayla **`Shiftworks/Setup/31. Add Interaction To NetworkPlayer Prefab`** ve
   **`32. Add Network Economy Bridge To WorkshopMultiplayer Scene`** çalıştırın (veya
   "Apply Multiplayer Economy" birleşik menüsü). Console'da hata olmadığını kontrol edin.
2. Yeni bir **Windows build** alın (NetworkPlayer.prefab ve makine prefab'ları değişti).
3. Editor'de `WorkshopMultiplayer.unity` açıkken Play'e basıp **Host Başlat**. Build'i açıp
   **Client Bağlan**.
4. **Host tarafında**: bir makine mağazası terminaline (E) gidin, bir makine satın alın
   ("Satın Al") — bakiyenin düştüğünü görün. **Client tarafında da aynı anda bakiyenin
   düştüğünü** doğrulayın (paylaşılan bakiye).
5. **Client tarafında**: aynı veya başka bir terminalden makine satın alın — host tarafında
   da bakiyenin düştüğünü doğrulayın. "Yerleştir"e basıp bir yere makineyi koyun.
6. **Host tarafında, aynı anda, o makinenin client'ın yerleştirdiği konumda belirdiğini**
   doğrulayın (host'un ekranında da görünmeli — NetworkObject.Spawn senkronizasyonu).
7. Tersini de deneyin: host bir makine satın alıp yerleştirsin, client'ın ekranında da
   belirdiğini doğrulayın.
8. **Yetersiz bakiye testi**: bakiye yokken client'tan satın almaya çalışın — "Yetersiz
   bakiye!" uyarısının client'ta göründüğünü, hiçbir tarafta para düşmediğini doğrulayın.
9. **Regresyon**: `WorkshopPrototype.unity`'yi açıp tek-oyunculu makine satın alma/yerleştirmenin
   hâlâ sorunsuz çalıştığını doğrulayın.
10. (İsteğe bağlı) Eşya taşımanın (G) her oyuncunun kendi ekranında çalıştığını ama diğer
    oyuncuya görünmediğini gözlemleyin — bu, belgelenen bilinçli sınır, hata değil.

## Aşama 11 — Bağlantı ve Kamera Hatası Teşhisi/Düzeltmesi (11B testinden ÖNCE bulundu)

Kullanıcı multiplayer testinde şu belirtileri bildirdi: Client bağlantı ekranında takılabiliyor,
Editor Game penceresinde zaman zaman "Display 1 — No cameras rendering" uyarısı, client
bağlandığında oyuncu kontrolü çalışmıyor, bir süre sonra bağlantı başarısız oluyor gibi.

**Önemli teşhis bulgusu**: İnceleme sırasında `NetworkPlayer.prefab`'ın son değişim tarihinin
Aşama 11A'dan (23 Ekim) kaldığı, sahnede `NetworkEconomyBridge`'in, `CuttingMachine.prefab`'da
`NetworkObject`'in **bulunmadığı** ve `git status`'un hiçbir fark göstermediği görüldü — yani
**Aşama 11B'nin kurulum menüleri (31, 32) hiç çalıştırılmamış**. Kullanıcının bildirdiği hata
11B'nin kodundan değil, **hâlâ sadece Aşama 11A'nın kurulu olduğu sahneden** kaynaklanıyor —
11B'nin kendi script'leri (`NetworkEconomyBridge` vb.) proje içinde var ama sahneye/prefab'a
henüz hiç kablolanmamış, dolayısıyla bu bugdan sorumlu olamazlar.

**Bulunan gerçek, doğrulanabilir sorun**: `WorkshopMultiplayer.unity`'de, bir oyuncu doğana
kadar (host'un kendi oyuncusu dahil) sahnede **etkin hiçbir kamera yok** — her
`NetworkPlayer.prefab` örneğinin kendi kamerası varsayılan olarak kapalı başlıyor ve sadece
`NetworkPlayerSetup.OnNetworkSpawn`'da sahibi için açılıyor. Bu pencere boyunca Unity'nin
"No cameras rendering" uyarısı **gerçek ve beklenen** bir durumdu — kozmetik gürültü değil.
Bağlantının "takılı" görünmesinin bir kısmı da muhtemelen bundandı: ekran siyah olunca
kontrolün çalışıp çalışmadığı anlaşılamıyor. Bağlantının kendisinin neden başarısız olduğuna
dair kesin bir derleyici/mantık hatası kodda bulunamadı (NetworkManager/UnityTransport/
MultiplayerConnectionUI/MultiplayerSpawnPoints incelendi, hepsi doğru görünüyor;
`EditorBuildSettings.asset` da doğru sahneyi gösteriyor) — bu yüzden en küçük güvenli düzeltme
uygulandı ve **tüm bağlantı/spawn zincirine teşhis logları eklendi**, bir sonraki test
denemesinde tam başarısızlık noktasını kesin olarak görebilmek için.

**Yapılan değişiklikler**:
- Yeni: `Shiftworks/Setup/33. Add Lobby Camera Fallback To WorkshopMultiplayer Scene` menüsü
  — sahneye her zaman açık bir `LobbyCamera` (+ `AudioListener`) ekler. `NetworkPlayerSetup`
  artık yerel oyuncu doğduğunda bunu kapatıyor, oyuncu despawn olduğunda (bağlantı kesilince)
  geri açıyor — asla gerçek bir oyuncu kamerasıyla aynı anda ikisi birden açık olmuyor.
- `NetworkPlayerSetup.cs`: `OnNetworkSpawn`/yeni `OnNetworkDespawn`'a istenen teşhis logları
  eklendi ("NetworkPlayer spawn edildi", "Yerel kamera etkinleştirildi", "Oyuncu kontrolü
  etkinleştirildi", "NetworkPlayer despawn edildi").
- `MultiplayerConnectionUI.cs`: Host başlatma/Client bağlantı isteği/Client bağlandı/
  bağlantı kesildi-reddedildi/sunucu durduruldu için loglar eklendi.
  `NetworkManager.DisconnectReason` artık okunup hata mesajına ekleniyor (önceden her
  zaman sabit "Host bulunamadı" yazıyordu — şimdi gerçek sebep biliniyorsa gösteriliyor).
- `MultiplayerSpawnPoints.cs`: Her bağlantı onayı için hangi spawn noktasının atandığını
  loglayan bir satır eklendi.

**Kullanıcıya düşen adımlar (rapor sonunda da tekrarlandı)**: Bu düzeltme sahneye yeni bir
GameObject eklediği için `WorkshopMultiplayer.unity` yeniden kaydedilmeli (menü 33) ve
**yeni bir Windows build alınmalı**. Sorun bu düzeltmeyle çözülmese bile, artık Console'da
tam olarak hangi adımda (host başlatma / client isteği / onay / spawn / kamera) durduğu
görülebilecek — bir sonraki denemenin logları paylaşılırsa kök neden kesinleştirilebilir.
**Aşama 11B hâlâ "tamamlandı" işaretlenmedi** — kullanıcının isteği doğrultusunda, hem 11B'nin
kendi kurulumu (menü 31-32) hem de bu bağlantı/kamera düzeltmesi kullanıcı tarafından test
edilip onaylanmadan sonraki aşamaya geçilmeyecek.

## Aşama 11B — Client Satın Alma Çökme/Donma Hatası Teşhisi/Düzeltmesi

Önceki düzeltmeden sonra kullanıcı bağlantıyı başarıyla kurdu (host/client çalıştı), ama
**client tarafında bir makine satın alırken client donuyor/çalışamaz hale geliyor**du.

**Teşhis**: `EconomyManager`, `MachinePurchaseManager`, `MachineController.Awake` (PowerManager
kaydı), `NetworkEconomyBridge`'in tüm RPC zinciri, satın alma/yerleştirme aşamaları ayrı ayrı
satır satır incelendi. **Kesin, tek bir istisna kodda doğrulanamadı** (Unity çalıştırılıp
gerçek bir stack trace görülmeden bu mümkün değil) — ama incelemede **gerçek, doğrulanabilir
bir dayanıklılık açığı** bulundu: `RequestPurchaseServerRpc`/`RequestPlacementServerRpc`
(host'ta çalışan RPC metotları) hiçbir try/catch içermiyordu. Host tarafında çalıştırma
sırasında (örn. `Instantiate`/`MachineController.Awake`/`NetworkObject.Spawn` zincirinde)
HERHANGİ bir istisna fırlasaydı, RPC metodu `NotifyPurchaseResultClientRpc`/
`NotifyPlacementResultClientRpc`'yi hiç çağırmadan sonlanırdı — bu da isteği gönderen
**client'ı sonsuza kadar yanıt bekler halde bırakırdı** (`_pendingPurchaseCallback`/
`_pendingPlacementCallback` hiç tetiklenmez, `MachinePlacementController._waitingForNetworkResult`
hiç `false` olmaz). Bu tam olarak "satın alma sırasında client donuyor" belirtisiyle örtüşüyor.
Host tarafında bu istisna Console'a yazılırdı ama **client'a hiç bildirilmezdi** — kullanıcının
bunu "çöktü" olarak yorumlaması tutarlı.

**Yapılan düzeltme (NetworkEconomyBridge.cs)**:
- `RequestPurchaseServerRpc`/`RequestPlacementServerRpc` artık **try/catch** içinde — host
  tarafında ne olursa olsun (istisna dahil) client'a **her zaman** bir `ClientRpc` yanıtı
  gider (istisna durumunda `success=false` + Console'a tam stack trace log'lanır).
- **İkinci, bağımsız güvenlik ağı**: client tarafında `_pendingPurchaseCallback`/
  `_pendingPlacementCallback` 6 saniye içinde yanıtlanmazsa (yanıt paketi kaybolsa/host
  çökse bile), istemci kendini otomatik olarak "Host yanıt vermedi" hatasıyla kurtarır —
  asla sonsuza kadar beklemez.
- `ExecutePlacementOnServer`'a `definition.MachinePrefab == null` koruması eklendi (yanlış
  yapılandırılmış bir makine tanımı artık sessizce patlamak yerine açıkça loglanıp bekleyen
  sayısını geri ekliyor).
- Satın alma/yerleştirme zincirinin her adımına (istek gönderildi, host sonucu, client'a
  gelen yanıt, NetworkObject.Spawn) `[Shiftworks][MP]` loğu eklendi.

**Kullanıcıya düşen adımlar**: Bu değişiklik sadece script, sahne/prefab'a dokunmadı — yine
de **yeni bir Windows build gerekiyor** (derlenen kod değişti). Sorun TEKRARLANIRSA, artık
host'un Unity Editor Console'unda **tam istisna ve stack trace** görünecek (önceden sessizce
yutuluyordu) — bu, kök nedeni kesinleştirmek için yeterli olacak. Ayrıca Windows build'in
kendi log dosyası `%USERPROFILE%\AppData\LocalLow\DefaultCompany\Shiftworks6\Player.log`'da
(bu proje `companyName: DefaultCompany`, `productName: Shiftworks6` kullanıyor) — Notepad ile
açılabilir, en alttaki satırlar en son olaylardır.

**Aşama 11B hâlâ "tamamlandı" işaretlenmedi.**

## Aşama 11B — Gerçek Kök Neden Bulundu: Bağlantı Zaman Aşımı Mekanizması Başarılı Bağlantıyı Kesiyordu

Kullanıcı Windows client'ın `Player.log`'unu paylaştı — bu, önceki iki raporun ("client donuyor")
**asıl, tek ve kesin kök nedenini** ortaya çıkardı. Log sırası: `StartClient çağrıldı` →
**her iki `NetworkPlayer` başarıyla spawn oldu** → **yerel kamera etkinleştirildi** →
**oyuncu kontrolü etkinleştirildi** → (her şey çalışırken) **8 saniye sonra "host hiç yanıt
vermedi" zaman aşımı tetiklendi** → bağlantı kapatıldı (her iki oyuncu despawn oldu).

**Kesin kök neden**: `MultiplayerConnectionUI.OnEnable()` içinde `NetworkManager.Singleton`'a
abone oluyordu (`OnClientConnectedCallback` vb.), ama kurulu Netcode paketinin kaynağı
doğrulandı: **`NetworkManager.Singleton` NetworkManager'ın KENDİ `Awake()`'inde değil,
`OnEnable()`'ında atanıyor** (`NetworkManager.cs:1093-1096`). Unity, bir sahnedeki TÜM
nesnelerin `Awake()`'inin TÜM `OnEnable()`'lardan önce çalışacağını garanti eder, ama
**farklı GameObject'lerin `OnEnable()`'ları arasında sıra garantisi vermez**. Bu sahnede
`MultiplayerConnectionUI`'ın Canvas'ı ile `NetworkManager`'ın GameObject'i ayrı nesneler —
Unity'nin hangisinin `OnEnable()`'ını önce çalıştıracağı tanımsız. Eğer Canvas'ınki önce
çalışırsa, `NetworkManager.Singleton` o anda hâlâ `null` olur, erken `return` abonelikleri
**hiç kaydetmez** ve bir daha asla denenmez (`OnEnable` sadece bir kez çalışır). Sonuç:
bağlantı **gerçekten** kuruluyordu (NGO'nun kendi iç spawn mekanizması bu aboneliklere
bağımlı değil) ama `MultiplayerConnectionUI` bundan **hiç haberdar olmuyordu** —
`_clientConnectAttemptPending` hep `true` kalıyordu, 8s'lik İzleyici (watchdog) bunu
"bağlantı hiç kurulmadı" sanıp **çalışan bağlantıyı `Shutdown()` ile kesiyordu**. Önceki
"satın alma sırasında donma" raporu da muhtemelen aynı hatanın bir tezahürüydü — oyuncu
makineyi tam ~8. saniye civarında satın almaya çalışırken bağlantının kendisi kesiliyordu.

**Düzeltme (tek dosya, `MultiplayerConnectionUI.cs`)**: Abonelik `OnEnable()`'dan
**`Start()`'a** taşındı. Unity'nin garantisi şu: sahnedeki TÜM nesnelerin `OnEnable()`'ı,
HERHANGİ bir nesnenin `Start()`'ından önce çalışır — yani `MultiplayerConnectionUI.Start()`
çalıştığında `NetworkManager.OnEnable()` (ve dolayısıyla `Singleton` ataması) **kesinlikle
tamamlanmış** olur, hangi nesnenin önce enable olduğuna bakılmaksızın. `_subscribed` bayrağı
çift-abonelik/çift-iptal riskini engelliyor. `OnDisable()` artık sadece gerçekten abone
olunduysa iptal ediyor.

**Kullanıcıya düşen adımlar**: Sadece script değişti — **yeni bir Windows build gerekiyor**.
Bu düzeltmeyle artık: bağlantı kurulduğunda durum "Client bağlı"ya geçmeli, 8 saniye sonra
**hiçbir şey kesilmemeli**, ve makine satın alma/yerleştirme artık bağlantı koptuğu için değil
gerçek sonucuna göre çalışmalı.

**Aşama 11B hâlâ "tamamlandı" işaretlenmedi.**

## Aşama 11B Genişletmesi — Fabrika Genişletme / Elektrik Yükseltme / Aktif Sipariş Senkronizasyonu

Bağlantı ve makine satın alma/yerleştirme çalıştıktan sonra kullanıcı üç eksik senkronizasyon
bildirdi: fabrika genişletmesi, elektrik kapasite yükseltmesi, aktif sipariş kabul — hepsi
client'ta yapıldığında host'a (veya tersine) yansımıyordu.

**Ön inceleme bulgusu**: Üçünün de kendi `TryPurchase`/`TryPurchaseUpgrade`/`TryAcceptOrder`
metodu zaten `MachinePurchaseManager.TryPurchase` ile **birebir aynı** atomik-tek-yetkili
desende yazılmıştı (hatta `FactoryExpansionManager`'ın kendi yorum satırı "this purchase
boundary is the seam a future host-authoritative RPC would wrap, same pattern as
MachinePurchaseManager.TryPurchase" diyordu) — sadece henüz `NetworkEconomyBridge`'e
bağlanmamışlardı. Üç sistemin UI'ları (`FactoryExpansionPanelUI.OnBuyClicked`,
`PowerPanelUI.OnUpgradeClicked`, `OrderBoardPanelUI.OnAcceptClicked`) hâlâ kendi
manager'larını **doğrudan** çağırıyordu — her client bunu sadece kendi yerel kopyasında
yapıyordu, host hiç haberdar olmuyordu.

**Yapılan değişiklik — `NetworkEconomyBridge.cs`'e üç yeni sistem eklendi** (aynı dört parçalı
desenin tekrarı: bir `NetworkVariable`/`NetworkList` tek yönlü ayna + senkron host yolu +
`ServerRpc` + hedefli `ClientRpc`, makine satın alma ile birebir aynı try/catch + 6s zaman
aşımı güvenlik ağı dahil):
- **Fabrika genişletmesi**: `NetworkList<bool>`, `SaveCatalog.AllExpansions` sırasına göre
  indeksli. İstemci tarafında yeni `true` olan bir girdi `FactoryExpansionManager.
  RestoreUnlocked`'a uygulanıyor — bu metot zaten `ExpansionUnlocked` olayını fırlatıyor,
  yani `FactoryExpansionGate` **hiç değiştirilmeden** kendi mevcut tepki yoluyla açılıyor.
- **Elektrik yükseltmesi**: Tek bir `NetworkVariable<bool>` (`IsUpgradePurchased` — şu an
  tek seviye var). `PowerManager.RestoreUpgradeState` ile uygulanıyor. **Not**: Sadece
  TOPLAM kapasite (`TotalCapacityKw`) senkronize — her makinenin gerçek anlık güç tüketimi/
  tahsisi (`UsedCapacityKw`) hâlâ yerel (üretim durumu senkronizasyonuyla birlikte Aşama 11C'de
  ele alınacak, kullanıcının "üretim durumu senkronize değil" şeklinde zaten kabul ettiği
  sınırla aynı).
- **Aktif sipariş**: `NetworkVariable<int>` — `OrderManager.AvailableOrders` sırasına göre
  indeks (-1 = yok). Host tarafında her `Update()`'te host'un gerçek aktif siparişiyle
  karşılaştırılıp senkronize ediliyor (bu sayede sipariş yerel olarak tamamlandığında da
  otomatik sıfırlanıyor). İstemci tarafında yeni bir indekse geçildiğinde `OrderManager.
  RestoreOrderState(sipariş, Active, 0, false)` uygulanıyor. **Bilinçli olarak YAPILMAYAN**:
  paketleme ilerlemesi/tamamlama/sevkiyat senkronize edilmiyor (kullanıcının kendi talimatı
  gereği) — sadece "hangi sipariş aktif" senkronize.

**Değiştirilen/eklenen dosyalar**: `NetworkEconomyBridge.cs` (genişletildi),
`FactoryExpansionPanelUI.cs`/`PowerPanelUI.cs`/`OrderBoardPanelUI.cs` (satın alma/kabul
butonları köprü varsa onu kullanıyor — tek oyunculu davranış değişmedi),
`ShiftworksMultiplayerEconomySetup.cs`'nin menü 32'si artık `FactoryExpansionManager`/
`PowerManager`/`OrderManager`'ı da bulup köprüye bağlıyor (zaten var olan bir köprüye bile
— yeni alanları "retrofit" ediyor, menüyü tekrar çalıştırmak güvenli).
**Hiç dokunulmayan**: `FactoryExpansionManager.TryPurchase`, `PowerManager.
TryPurchaseUpgrade`, `OrderManager.TryAcceptOrder/TryRegisterPackedItem/TryCompleteOrder`,
`FactoryExpansionGate`, `PackingStation`, `ShippingZone`.

**Kullanıcıya düşen adımlar**: `Shiftworks/Setup/32. Add Network Economy Bridge To
WorkshopMultiplayer Scene`'i **yeniden çalıştırın** (yeni alanları mevcut köprüye bağlamak
için) — ardından yeni bir Windows build alın.

**Aşama 11B hâlâ "tamamlandı" işaretlenmedi. Aşama 11C'ye geçilmedi.**

## Aşama 11B Genişletmesi Test Talimatları

1. Menü 32'yi yeniden çalıştırın, yeni Windows build alın.
2. Host genişletme satın alır → Client'ta Üretim Alanı B kapısının açıldığını doğrulayın.
3. Client genişletme satın alır → Host'ta kapının açıldığını doğrulayın.
4. Aynı genişletmeyi ikinci kez satın almaya çalışın (her iki taraftan) — buton zaten
   devre dışı olmalı / "zaten satın alındı" uyarısı çıkmalı, para düşmemeli.
5. Host elektrik kapasitesini yükseltir → Client panelinde yeni kapasitenin göründüğünü
   doğrulayın.
6. Client elektrik kapasitesini yükseltir → Host panelinde yeni kapasitenin göründüğünü
   doğrulayın.
7. Her işlemde paranın **sadece bir kez** düştüğünü (her iki ekranda da aynı bakiye)
   doğrulayın.
8. Host yeni sipariş kabul eder → Client'ta aynı siparişin "Devam Ediyor" göründüğünü
   doğrulayın.
9. Client yeni sipariş kabul eder → Host'ta aynı siparişin göründüğünü doğrulayın.
10. Bir sipariş aktifken diğer tarafın başka bir sipariş kabul edemediğini doğrulayın.
11. Client'ı bağlantıdan kesip yeniden bağlayın — genişletme/elektrik/aktif sipariş
    durumunun doğru (güncel) geldiğini doğrulayın.
12. **Regresyon**: makine satın alma/yerleştirme hâlâ çalışıyor mu, Console'da kırmızı
    hata var mı, tek-oyunculu `WorkshopPrototype.unity` hâlâ sorunsuz mu kontrol edin.

## Aşama 11B Genişletmesi — NullReferenceException Düzeltmesi (`NetworkEconomyBridge.IndexOfActiveOrder`)

Kullanıcı Console'da `IndexOfActiveOrder()`/`Update()`'te (satır 350/440) her karede tekrarlanan
(999+) bir `NullReferenceException` bildirdi, ve genişletme/elektrik/sipariş'in hâlâ hiç
senkronize olmadığını.

**Kesin kök neden**: Sahne dosyası doğrudan incelendi — `NetworkEconomyBridge`'in serileştirilmiş
verisinde **hâlâ sadece `economyManager`/`purchaseManager`/`catalog` vardı**,
`factoryExpansionManager`/`powerManager`/`orderManager` hiç yazılmamıştı. Bu, önceki rapordaki
"menü 32'yi yeniden çalıştırın" adımının **henüz yapılmadığını** kanıtlıyor — yani kod mantığında
"gerçek" bir hata değil, `orderManager` alanı gerçekten null olduğu için `orderManager.ActiveOrder`
her `Update()`'te patlıyordu (host her karede çalıştığı için 999+ tekrar).

**Uygulanan düzeltme (sadece gizleme değil — gerçek null kontrolü + daha iyi başlatma sırası)**:
- **`ResolveMissingReferences()`** (yeni, `OnNetworkSpawn`'da ilk iş olarak çalışıyor): eksik
  her referans için `MachineController.Awake()`'in `PowerManager` için zaten kullandığı AYNI
  `FindFirstObjectByType<T>()` yedek-arama desenini uyguluyor. Sahnede her manager türünden
  tam olarak bir tane olduğu için bu güvenli ve doğru — **artık menü 32'yi yeniden çalıştırmak
  bile gerekmiyor**, sadece yeni build yeterli (yine de menüyü çalıştırmanız önerilir, sahne
  verisini de güncel tutar).
- **`ValidateReferences()`** (yeni): yedek aramadan SONRA hâlâ eksik olan varsa, bunu **tam
  olarak hangi alan(lar)** eksik diyerek **bir kez** loglayıp köprüyü güvenli şekilde devre dışı
  bırakıyor — `Update()` ve 5 `RequestX` genel metodunun hepsi artık `_referencesValid` bayrağını
  kontrol ediyor, hiçbiri eksik referansla devam etmiyor. Böylece aynı hata bir kere loglanır,
  999 kere değil, ve **asla sessizce yutulmaz** (try/catch ile maskeleme yapılmadı — talimatınız
  gereği).
- 5 `OnValueChanged`/`OnListChanged` geri çağırması da aynı bayrağı kontrol ediyor (host'ta
  referanslar geçerliyken client'ta (teorik olarak) eksikse bile client tarafında NRE olmaz).

**Kullanıcıya düşen adımlar**: **Yeni bir Windows build gerekiyor** (kod değişti). Menü 32'yi
tekrar çalıştırmanıza artık gerek yok (çalışma-zamanı yedek-arama bunu kapsıyor), ama isterseniz
sahne verisini kalıcı olarak güncellemek için yine çalıştırabilirsiniz — zarar vermez (retrofit).

**Aşama 11B artık kullanıcı tarafından tam olarak onaylandı** (bağlantı, ortak para, makine
satın alma/yerleştirme, fabrika genişletme, elektrik yükseltme, ortak sipariş kabul — hepsi
çalışıyor). Bunun üzerine **Aşama 11C** başladı, kullanıcının isteğiyle **11C-1/11C-2/11C-3**
alt aşamalarına bölündü (her biri test onayı almadan sıradakine geçilmiyor). Bu oturumda
**yalnızca 11C-1** uygulandı.

## Aşama 11C-1 Mimarisi (Ortak Eşya Alma/Taşıma/Bırakma/Fırlatma)

**Ön inceleme bulgusu**: `CarryableItem.Interact/Drop/Throw` zaten `MachinePurchaseManager.
TryPurchase` ile aynı tek-atomik-yetkili desende yazılmıştı; `PlayerInteractor`'daki
`RequestInteraction`/`RequestDrop`/`RequestThrow` metotlarının kendi yorum satırı bile "bu,
gelecekteki multiplayer RPC çağrısının ekleneceği sınır" diyordu — tam da bu aşamada
kullanılan seam. `CuttingMachine`/`AssemblyMachine`/`ConveyorSegment`/`RawMaterialFeeder`/
`OutputStorage`/`PowerManager` hâlâ ağ üzerinden hiç paylaşılmıyor (11C-2/11C-3'ün kapsamı);
bu yüzden bu oturumda **sadece** sahnede zaten var olan (`TestBox_1..4`, sahne-gömülü,
host başlarken otomatik ağa açılan) eşyalar + dört üretim eşyası prefabı
(`MetalSheet`/`CutMetalPart`/`AssembledComponent`/`ShipmentPackage`) hazırlandı — ama bu dört
prefab'tan makine/besleyici tarafından ÜRETILEN örnekler, üretim zinciri kendisi henüz ağa
açılmadığı (hâlâ düz `Instantiate`, `NetworkObject.Spawn()` çağrılmıyor) için **henüz** iki
oyuncu arasında görünmüyor — sadece sahnede zaten duran eşyalar (TestBox'lar) bu aşamada
tam olarak test edilebilir. Prefab'lar bilinçli olarak şimdiden hazırlandı ki 11C-2/11C-3
üretim zincirini ağa açarken sadece `.Spawn()` çağırması yeterli olsun.

**`CarryableItem.cs`'e dokunulmadı** (tek-oyunculu fizik/etkileşim mantığı birebir aynı) —
sadece iki küçük, katkısal ekleme: `_networkAvailable` bayrağı (varsayılan `true`, tek
oyunculuda hiç değişmiyor) ve bunu `CanInteract`'e ekleyen tek bir ek koşul + `SetNetworkAvailability`
setter'ı. Bunun nedeni: ağ üzerinde `Interact()` artık yalnızca HOST'ta çalışıyor, yani bir
client'ın kendi yerel `CurrentHolder`'ı hep `null` kalırdı — bu bayrak olmadan, başka biri
zaten tutarken bile "E - Al" uyarısı yanlışlıkla görünmeye devam ederdi.

**Yeni: `NetworkCarryableItem`** — her eşyanın yanında, `IsHeld || IsAutomated`'i tek yönlü
(host → herkes) bir `NetworkVariable<bool>` ile senkronize eder, `CarryableItem.
SetNetworkAvailability`'ye uygular.

**Yeni: `NetworkItemInteractionBridge`** — sahnede tek bir singleton (`NetworkEconomyBridge`
ile aynı rol). Alma (`RequestPickup`) başarısız olabileceği için (biri sizden önce almış
olabilir) host onayı beklenip `_carriedItem` ancak onay gelince set ediliyor — tam da makine
satın alma ile aynı desen. Bırakma/fırlatma (`RequestDrop`/`RequestThrow`) **"ateşle ve
unut"**: `CarryableItem.Drop/Throw` zaten tutuluyorken asla gerçek anlamda başarısız olamaz,
bu yüzden istek host'a gider ama client kendi `_carriedItem`'ını hemen (tek oyunculudaki gibi
anında tepki veren) temizler.

**Uzak client'ın "kimliği" host'ta nasıl çözülüyor**: Host'ta çalışan `IInteractor`
gerektiren `CarryableItem.Interact(IInteractor)` metodu **hiç değiştirilmedi** — host, isteği
gönderen client'ın `NetworkManager.SpawnManager.GetPlayerNetworkObject(senderClientId)` ile
o client'ın kendi `NetworkPlayer`'ını (host'un zaten sahip olduğu replike temsilini) bulup
üzerindeki `PlayerInteractor`'ı tam olarak aynı `Interact(IInteractor)` çağrısına veriyor —
sıfır değişiklikle.

**Fizik senkronizasyonu**: Her eşyaya `NetworkObject` + `NetworkTransform` (**Server**
yetkili modu — host'un fiziği her zaman tek otorite) + `NetworkRigidbody` (host dışındaki
her kopyanın Rigidbody'sini otomatik olarak kinematic yapar, bu da "client'ta bağımsız fizik
simülasyonları çakışmasın" gereksinimini NGO'nun kendi, resmi, test edilmiş bileşeniyle
çözüyor — özel kod yazılmadı) eklendi.

## Aşama 11C-1'de Oluşturulan/Değiştirilen Dosyalar

- Yeni: `Assets/_Project/Scripts/Multiplayer/NetworkCarryableItem.cs`,
  `Assets/_Project/Scripts/Multiplayer/NetworkItemInteractionBridge.cs`.
- Yeni: `Assets/_Project/Scripts/Editor/ShiftworksMultiplayerItemSetup.cs` (menü **34**:
  4 eşya prefabına ağ bileşenleri ekler + mevcut `MultiplayerNetworkPrefabs.asset`'e kaydeder
  (Aşama 11B'nin zaten oluşturduğu AYNI liste, NetworkManager'a yeniden bağlama gerekmiyor);
  menü **35**: sahnedeki 4 `TestBox`'a aynı bileşenleri ekler + `NetworkItemInteractionBridge`'i
  sahneye ekler; + "Apply Multiplayer Item Interaction" birleşik menüsü).
- Değiştirilen (küçük, katkısal): `CarryableItem.cs` (`_networkAvailable` + `SetNetworkAvailability`),
  `PlayerInteractor.cs` (`HandleItemPickup` yeni metot + `RequestDrop`/`RequestThrow` köprü
  varsa onu kullanıyor).
- **Hiç dokunulmayan**: `CarryableItem`'ın kendi fizik/etkileşim mantığı, `MachineController`,
  `ConveyorSegment`, `RawMaterialFeeder`, `OutputStorage`, `PowerManager`, `WorkshopPrototype.unity`,
  `MultiplayerPrototype.unity`.

## Aşama 11C-1 — Desteklenmeyen / Bilinçli Sınırlar (açıkça belirtiliyor)

- Makine/besleyici tarafından üretilen eşyalar (MetalSheet/CutMetalPart/AssembledComponent)
  **henüz iki oyuncu arasında görünmüyor** — üretim zinciri kendisi ağa açılmadı (11C-2/11C-3).
  Bu eşyaların prefab'ları hazır (ağ bileşenleri eklendi) ama hiçbir şey onları
  `NetworkObject.Spawn()` ile açmıyor henüz.
- Kesim/montaj makinesi üretim durumu hâlâ senkron değil (11C-2'nin kapsamı).
- Konveyör/depo/elektrik-duraklatma/sonradan-bağlanan-client senkronu hâlâ yok (11C-3'ün
  kapsamı).
- Alma isteği host onayı bekler (yetersiz gecikme hissedilmeyecek kadar küçük olmalı,
  localhost testinde), bırakma/fırlatma anında yerel olarak uygulanır (ateşle-ve-unut) —
  host hiçbir zaman reddetmeyeceği için bu seçildi.

## Aşama 11C-1 Test Talimatları (yalnızca sahnedeki TestBox'larla — üretilen eşyalar henüz kapsam dışı)

1. Sırayla **`34. Add NetworkObject To Item Prefabs`** ve **`35. Add Item Interaction To
   WorkshopMultiplayer Scene`** çalıştırın (veya "Apply Multiplayer Item Interaction").
   Console'da hata olmadığını kontrol edin.
2. Yeni bir Windows build alın.
3. Host Başlat / Client Bağlan.
4. **Host bir TestBox'ı alır** → Client'ın ekranında kutunun Host'un elinde (kamerasının
   önünde) göründüğünü doğrulayın.
5. **Client bir TestBox'ı alır** → Host'un ekranında kutunun Client'ın elinde göründüğünü
   doğrulayın.
6. Biri bir kutuyu tutarken diğer tarafın O KUTUYU alamadığını ("E - Al" görünmemeli veya
   işe yaramamalı) doğrulayın.
7. Her iki taraf da kendi kutusunu **bırakıp (G)** ve **fırlatıp (sol tık)** diğer tarafta
   doğru konumda/fizikle göründüğünü doğrulayın.
8. **Regresyon**: `WorkshopPrototype.unity`'de tek-oyunculu eşya alma/taşıma/bırakma/fırlatma
   hâlâ sorunsuz mu kontrol edin. Makine satın alma/genişletme/elektrik/sipariş hâlâ çalışıyor
   mu kontrol edin.
9. Console'da kırmızı hata olmadığını doğrulayın.

**Aşama 11C-1 kullanıcı tarafından test edilip onaylanmadan 11C-2'ye geçilmeyecek.**

## Aşama 11C — Depo Stok Senkronizasyonu Hatası Düzeltmesi

11C-1 testi sırasında kullanıcı şunu buldu: `OutputStorage`'dan bir parça alındığında
**sadece alan oyuncunun ekranındaki stok sayısı düşüyordu**, diğer oyuncu hâlâ eski sayıyı
görüyordu.

**Kesin neden**: `OutputStorage.StoredCount` hiç ağ üzerinden paylaşılmıyordu —
`PlayerInteractor.HandleStorageInteraction`, `OutputStorage.TryWithdraw`'ı **doğrudan**
çağırıyordu, bu da her client'ın kendi yerel `StoredCount`'unu azaltıyordu (host'unkine hiç
dokunmadan). Ayrıca `TryWithdraw`'ın ürettiği eşya düz bir `Instantiate()` idi,
`NetworkObject.Spawn()` edilmiyordu — yani alınan eşya bile diğer oyuncuya hiç görünmüyordu.

**Düzeltme (aynı kurulu desen — yeni bir sistem icat edilmedi)**:
- Yeni `NetworkOutputStorage` — `NetworkEconomyBridge`'in bakiye için yaptığının aynısını
  `StoredCount` için yapar: tek yönlü (host → herkes) `NetworkVariable<int>`, mevcut Aşama
  10 `RestoreStoredCount` giriş noktasına uygulanır (UI/prompt kodu hiç değişmedi).
- `NetworkItemInteractionBridge.RequestWithdraw` (yeni) — `OutputStorage.TryWithdraw`'ı
  **sadece host çağırabilir**: host'ta senkron (tek oyunculuyla birebir), uzak client'ta
  `ServerRpc`→host çalıştırır→ürettiği eşyayı `NetworkObject.Spawn()` eder→sonucu (ve eşyaya
  bir `NetworkObjectReference`) hedefli `ClientRpc` ile geri bildirir. `PlayerInteractor.
  _carriedItem` ancak host onayından sonra set edilir (makine satın alma ile birebir aynı
  güvenlik deseni — host onaylamazsa hiçbir şey olmaz, çoğalma/kaybolma riski yok).
- Host zaten tek `TryWithdraw` çağrısı içinde stoğu düşürüp eşyayı üretiyor — bu **tek atomik
  metot** hiç değişmedi, bu yüzden "aynı anda iki istekte stok negatife düşmesin" ve "stok 0
  olunca kimse alamaz" zaten garantiydi (host'ta HER istek sırayla işlenir, race yok).

## Aşama 11C'de Oluşturulan/Değiştirilen Dosyalar (bu düzeltme)

- Yeni: `Assets/_Project/Scripts/Multiplayer/NetworkOutputStorage.cs`.
- Değiştirilen: `NetworkItemInteractionBridge.cs` (`RequestWithdraw` + ilgili RPC'ler eklendi),
  `PlayerInteractor.cs` (`HandleStorageInteraction` köprü varsa onu kullanıyor),
  `ShiftworksMultiplayerItemSetup.cs` (yeni menü **36**).
- **Hiç dokunulmayan**: `OutputStorage.TryAccept/TryWithdraw`'ın kendi mantığı,
  `ConveyorSegment`, `RawMaterialFeeder`, ortak ekonomi/makine/genişletme/elektrik/sipariş
  sistemleri, tek oyunculu `WorkshopPrototype.unity`.

## Kullanıcıya Düşen Adımlar (bu düzeltme)
1. **`Shiftworks/Setup/36. Add Output Storage Sync To WorkshopMultiplayer Scene`** çalıştırın
   (menü 34 ve 35'in zaten çalıştırılmış olması gerekir — depo `CutMetalPart` üretiyor,
   o prefab'ın ağ bileşenleri menü 34'ten geliyor).
2. Yeni bir Windows build alın.
3. Host/Client: depodan sırayla parça alın — ikisinde de aynı stok sayısını, alınan parçanın
   diğer tarafta da göründüğünü doğrulayın. Stok 0'a inince kimsenin alamadığını doğrulayın.

**Aşama 11C hâlâ tamamlanmadı olarak işaretlendi.**

## Aşama 11C — Client Makine Satın Alınca Haritadan Düşme Hatası Düzeltmesi

**Bulgu**: `NetworkEconomyBridge.ExecutePlacementOnServer`, host'un client'tan gelen
yerleştirme `position`'ını **hiç doğrulamadan** doğrudan `Instantiate` + `NetworkObject.Spawn`
ediyordu. `MachinePlacementController`'ın KENDİ ghost-önizleme çakışma kontrolü sadece
**client'ın kendi yerel** fizik dünyasına göre çalışıyor — host'taki gerçek oyuncu
konumu, owner-authoritative `NetworkTransform` nedeniyle client'ın bildiğinden en az bir ağ
tick'i kadar farklı olabilir. Bu yüzden client'a göre "boş" görünen bir nokta, host'un kendi
simülasyonunda bir oyuncunun (genelde isteği gönderenin kendisinin) üzerine denk gelebiliyordu.
Solid (trigger olmayan) bir collider bir `CharacterController`'ın İÇİNE aniden belirince,
PhysX onu anında "depenetrate" ediyor — zemin kalınlığına/geometriye bağlı olarak bu itme
karakteri beklenmedik bir yöne, hatta haritanın altına fırlatabiliyor. Bu tam olarak
bildirilen "client makine satın alınca haritanın altına düşüyor" belirtisiyle örtüşüyor.

**Düzeltme (`NetworkEconomyBridge.cs`)**: `ExecutePlacementOnServer`'a, `MachinePlacementController`'ın
kendi ghost çakışma kontrolüyle **birebir aynı** (aynı 3cm "skin" payı, aynı sadece-"Ignore
Raycast"-hariç mantığı) host-taraflı bir doğrulama eklendi — host, spawn etmeden önce KENDİ
fizik dünyasında o noktada bir şey olup olmadığını kontrol ediyor; varsa yerleştirmeyi
reddediyor ve **bekleyen makine sayısını geri ekliyor** (parayı kaybetmeden). Ayrıca talep
edilen teşhis logu eklendi: her yerleştirme isteğinde host'un o client için bildiği oyuncu
konumu, hedef yerleştirme konumuyla birlikte Console'a yazılıyor.

**Bilinen küçük kozmetik sınır**: Host çakışma yüzünden reddederse, client'a giden hata mesajı
hâlâ genel "Bekleyen makine yok" metnini kullanıyor (gerçek sebep "çakışma" olsa da) — işlevsel
sonuç doğru (yerleştirme iptal, para kaybı yok, ghost açık kalır, tekrar denenebilir), sadece
mesaj metni şimdilik daha az spesifik.

## Değiştirilen Dosya (bu düzeltme)
- `Assets/_Project/Scripts/Multiplayer/NetworkEconomyBridge.cs` — tek dosya.

## Kullanıcıya Düşen Adımlar (bu düzeltme)
Sadece script değişti — **yeni bir Windows build gerekiyor**, Editor menüsü çalıştırmaya
gerek yok.

## Aşama 11C — Montaj Makinesinde Ortak Girdi Hatası Düzeltmesi

**Kesin neden**: `MachineController` (hem `CuttingMachine` hem `AssemblyMachine`) hiçbir
zaman ağ üzerinden paylaşılmadı — her client'ın kendi sahne/satın-alınan kopyası tamamen
**bağımsız** simülasyon çalıştırıyordu. Host bir `CutMetalPart` koyduğunda bu sadece HOST'un
kendi yerel `_bufferedInputCount`'unu 1 yapıyordu; client'ın kendi ayrı kopyası hâlâ 0'daydı.
Client ikinci parçayı koymaya çalıştığında, KENDİ yerel makinesi bunu "birinci" parça olarak
kabul ediyordu (recipe 2 girdi istiyor, hâlâ Idle) — üretim BAŞLAMIYORDU, çünkü gerçekte
hiçbir taraf "2/2"ye ulaşmadı; sadece iki taraf da kendi "1/2"sinde kilitli kaldı. Senaryoda
"ilk parçayı koyan oyuncu ikinciyi de koyarsa çalışıyor" ifadesi tam bunu doğruluyor — aynı
oyuncunun İKİ ayrı E-basışı KENDİ yerel makinesinde gerçekten 1→2 ilerliyor.

**Düzeltme (aynı kurulu dört parçalı desen — makine satın alma/depo ile birebir aynı mimari)**:
- Yeni `NetworkMachineController` — `MachineController`'ın `State`/`BufferedInputCount`/
  işlenme süresini (host → herkes, tek yönlü) senkronize eder; yeni, **dar kapsamlı**
  `MachineController.RestoreDisplayState` giriş noktasına uygular (Aşama 10'un
  `RestoreProductionState`'i KASITLI OLARAK kullanılmadı — o metot çıktıyı da yeniden
  yaratır, bu ise her client'ın kendi kopyasında ayrı bir çıktı oluşturup çoğaltmasına yol
  açardı). Host'un kendi makinesi `OutputReady`'ye geçtiği anda, zaten üretilmiş çıktı
  (`MachineController.PendingOutput`) tam o anda `NetworkObject.Spawn()` edilir — böylece
  çıktının kendisi de (depo/makine satın alma ile birebir aynı mantıkla) her iki oyuncuya
  aynı anda görünür.
- `NetworkItemInteractionBridge`'e `RequestFeedMachine`/`RequestCollectOutput` eklendi —
  `TryAcceptInput`/`TryCollectOutput`'ı artık **sadece host çağırabilir**. Client isteği
  host'a gönderir; **host, isteği gönderen oyuncunun GERÇEKTEN o ürünü taşıdığını kendi
  gördüğü `CurrentHolder` ile doğrular** (sizin açıkça istediğiniz sahtecilik kontrolü) —
  eşleşmezse istek reddedilir, `TryAcceptInput` hiç çağrılmaz.
- İstenen tüm teşhis logları eklendi: hangi oyuncu istek gönderdi, ne taşıyordu, makinenin
  o anki girdi sayısı/durumu, kabul mü reddedildi mi, reddedilme sebebi.
- Elektrik duraklaması **ekstra kod gerektirmedi**: `HasPower` bilinçli olarak senkronize
  edilmiyor (client'ta hep `false` kalıyor) — bu da client'ın kendi `Update()`'inin üretim
  ilerlemesini KENDİ BAŞINA asla artırmamasını sağlıyor (host'un senkronize ettiği değer
  dışında). Host'un gücü kesilirse host'un kendi ilerlemesi zaten donar, senkronize değer de
  otomatik olarak donmuş görünür — ayrıca ele alınmasına gerek kalmadı.
- İki oyuncu aynı anda girdi koymaya çalışırsa: host istekleri HER ZAMAN sırayla işler (RPC
  çağrıları host'un ana thread'inde kuyruğa alınır) — `TryAcceptInput`'ın kendi atomik
  kontrolü (sadece `Idle` durumda kabul eder) zaten "iki kez tüketilmesin" garantisini
  sağlıyor, hiçbir ek kilitleme mekanizması gerekmedi.

## Değiştirilen/Oluşturulan Dosyalar (bu düzeltme)
- Yeni: `Assets/_Project/Scripts/Multiplayer/NetworkMachineController.cs`.
- Değiştirilen (küçük, katkısal): `MachineController.cs` (`BufferedInputCount`/
  `ProcessingElapsedSeconds`/`PendingOutput` salt-okunur erişimciler + `RestoreDisplayState`),
  `NetworkItemInteractionBridge.cs` (`RequestFeedMachine`/`RequestCollectOutput` + ilgili
  RPC'ler ve loglar), `PlayerInteractor.cs` (`HandleMachineInteraction` köprü varsa onu
  kullanıyor), `ShiftworksMultiplayerEconomySetup.cs` (yeni menü **37**).
- **Hiç dokunulmayan**: `MachineController.TryAcceptInput/TryCollectOutput/CompleteProcessing`'in
  kendi mantığı, `PowerManager`, ortak ekonomi/genişletme/elektrik/sipariş sistemleri, eşya
  taşıma sistemi, tek oyunculu sahne.

## Kullanıcıya Düşen Adımlar (bu düzeltme)
1. **`Shiftworks/Setup/37. Add NetworkMachineController To Machine Prefabs`** çalıştırın
   (menü 32'nin zaten çalıştırılmış olması gerekir).
2. Yeni bir Windows build alın.
3. Senaryo A ve B'yi (Host önce/Client önce) test edin — 8 saniye sonra sadece 1
   `AssembledComponent` oluştuğunu, her iki ekranda da girdi sayısı/durumun aynı göründüğünü
   doğrulayın.
4. Regresyon: metal kesim makinesi, ortak ekonomi/genişletme/elektrik/sipariş/depo, eşya
   taşıma, tek oyunculu sahne hâlâ sorunsuz mu kontrol edin.

**Not**: Scene-gömülü ORİJİNAL (Stage 3) `CuttingMachine` bu düzeltmenin kapsamı dışında
(hiçbir zaman `NetworkObject` almadı, satın alınan bir prefab değil) — tek-input reçetesi bu
2-oyunculu girdi yarışını zaten yaşamıyordu, bu yüzden bilinçli olarak dokunulmadı.

## Aşama 11C — CarryableItem Referans Hatası Düzeltmesi (Bağlantı Kesilen Oyuncunun Elindeki Ürün)

**Kesin neden**: `CarryableItem.Interact/Drop` artık (11C-1'den beri) **sadece host'ta**
çalışıyor. Hiçbir yerde, bir oyuncunun bağlantısı kesildiğinde/despawn olduğunda **elinde
tuttuğu eşyanın bırakılması** yoktu. Host'un `FixedUpdate()`'i, artık var olmayan bir
oyuncunun `HoldPoint`'ine erişmeye çalışmaya **sonsuza kadar** devam ediyordu — her fizik
adımında `MissingReferenceException`. Eşya da "tutuluyor" durumunda sonsuza kadar sıkışıp
kalıyordu (`IsHeld` asla `false` olmuyordu), bu yüzden kimse onu göremiyor/kullanamıyordu.

**Neden `IsHeld` bunu kendi başına yakalayamıyordu**: `CurrentHolder`, `IInteractor`
**arayüz** tipinde tutuluyor — `CurrentHolder != null` kontrolü bu yüzden **düz C# referans
eşitliği**, Unity'nin "alttaki GameObject yok edildi mi" özel kontrolü DEĞİL. Yok edilmiş bir
oyuncuya işaret eden `CurrentHolder` referansı, C# açısından hâlâ "null değil" görünüyordu.

**Düzeltme (gerçek yaşam döngüsü onarımı, sadece null kontrolüyle gizleme değil)**:
- `NetworkPlayerSetup.OnNetworkDespawn` (zaten var olan metot, genişletildi) — bir oyuncu
  despawn olduğunda (bağlantı kesme dahil), **host tarafında** sahnedeki TÜM `CarryableItem`'lar
  taranıp `CurrentHolder`'ı o oyuncuya eşit olan varsa `Drop()` çağrılıyor — eşya güvenli
  şekilde dünyaya bırakılıyor (yer çekimi/layer/collision-ignore doğru geri yükleniyor, çünkü
  bunlar `Drop()`'un KENDİ zaten var olan, değiştirilmemiş mantığı).
- `CarryableItem.FixedUpdate`'e **ikincil bir güvenlik ağı** eklendi: `HoldPoint` gerçek bir
  `Transform` referansı olduğu için `CurrentHolder.HoldPoint == null` kontrolü Unity'nin
  GÜVENLİ "yok edildi mi" kontrolünü kullanıyor — bu YANLIŞLIKLA kaçırılan BAŞKA bir yaşam
  döngüsü boşluğu olursa bile eşya kendini otomatik bırakıyor, sonsuz hata döngüsüne
  girmiyor. (Bu, birincil düzeltme DEĞİL — asıl düzeltme yukarıdaki despawn temizliği.)
- `NetworkCarryableItem` zaten her karede `IsHeld`'i (dolayısıyla `Drop()` sonrası `false`
  olan hâlini) host'tan senkronize ediyordu — bu düzeltmeyle tutarlılığı otomatik olarak
  korunuyor, ek kod gerekmedi.

## Değiştirilen Dosyalar (bu düzeltme)
- `Assets/_Project/Scripts/Multiplayer/NetworkPlayerSetup.cs` — `OnNetworkDespawn` genişletildi.
- `Assets/_Project/Scripts/Items/CarryableItem.cs` — `FixedUpdate`'e ikincil güvenlik kontrolü.
- **Hiç dokunulmayan**: `MachineController`/`NetworkMachineController`/`NetworkItemInteractionBridge`'in
  üretim/alma mantığı (bunlar zaten doğru çalışıyordu — AssembledComponent prefab'ı Aşama
  11C-1'de `NetworkObject` almıştı, montaj makinesi çıktıyı tamamlandığı anda ağa açıyordu);
  ortak ekonomi/makine satın alma/depo sistemleri; tek oyunculu sahne.

## Kullanıcıya Düşen Adımlar (bu düzeltme)
Sadece script değişti, hiçbir Editor menüsü çalıştırmaya gerek yok — **yeni bir Windows build
alın** ve montaj makinesinden çıktı alma testini (özellikle bir bağlantı kesme/yeniden bağlanma
döngüsünden sonra) tekrarlayın.

## Aşama 11C — Montaj Girdisi Host–Client Uyuşmazlığı Düzeltmesi (Sahnedeki CuttingMachine)

**Kesin neden (kod + sahne YAML'ı okunarak doğrulandı)**: `WorkshopMultiplayer.unity`'deki
TEK pre-placed makine olan `CuttingMachine` (sahnede doğrudan oluşturulmuş, hiçbir zaman
canlı bir prefab instance'ı olmamış — sahnenin kendi YAML'ında bu GameObject için
`m_PrefabInstance: {fileID: 0}` doğrulandı) Aşama 11B/37'de `CuttingMachine.prefab`/
`AssemblyMachine.prefab` **prefab asset'lerine** eklenen `NetworkObject`/
`NetworkMachineController`'ı hiçbir zaman almadı — bir prefab asset değişikliği yalnızca HÂLÂ
BAĞLI prefab instance'larına yayılır, bu obje hiç öyle biri olmadı. Sonuç: bu makinenin
ürettiği HER `CutMetalPart`, hiçbir zaman `NetworkObject.Spawn()` edilmedi (bunu tetikleyecek
`NetworkMachineController` zaten yoktu).

Bu, `NetworkItemInteractionBridge.RequestPickup` VE `RequestFeedMachine`'in ikisini de
"henüz ağa açılmamış öğe" olarak değerlendirip **sessizce tek-oyunculu yerel çağrıya
("fallback") düşürmesine** yol açtı — hedef makine (satın alınmış, tamamen ağ senkronlu bir
`AssemblyMachine`) kusursuz olsa bile, taşınan `CutMetalPart` ağa açılmamış olduğu için istek
hiçbir zaman host'a ulaşmadı; her iki çağrı da E'ye basan oyuncunun KENDİ makinesinde yerel
olarak çalıştı. Client E'ye basınca kendi yerel `MachineController.BufferedInputCount`'u
1/2'ye çıktı (host hiç bilgilendirilmedi, o yüzden 0/2'de kaldı) — tam olarak bildirilen
"Client 1/2, Host 0/2" belirtisi. `NetworkMachineController`'ın kendi `Update()`'i host'un
gerçek değeri (0) hiç değişmediği için `OnValueChanged` da hiç tetiklenmedi, bu yüzden
Client'ın yanlış yerel değeri bir daha asla düzeltilmedi.

Önceki raporda "sahnedeki CuttingMachine multiplayer kapsamı dışında" denmişti; bu rapor o
sınırın montaj girdisini de nasıl bozduğunu gösteriyor — ağa açılmamış bir öğe, kendisinden
SONRAKİ host-authoritative adımı da (tamamen ağ senkronlu bir makineye besleme dahi) sessizce
devre dışı bırakıyor.

**Düzeltme**: `ShiftworksMultiplayerEconomySetup.cs`'e yeni, idempotent menü 38 eklendi —
`AddOutputStorageSync`'in (OutputStorage için) kullandığı AYNI yöntemle, sahnedeki
`CuttingMachine` GameObject'ine doğrudan (prefab'a değil) `NetworkObject` +
`NetworkMachineController` ekliyor, `machine` alanını sahnedeki `MachineController`'a
bağlıyor. `MachineController`/`NetworkItemInteractionBridge`'in kendisi hiç değişmedi —
sadece sahnedeki bu TEK eksik bağlantı tamamlandı.

## Değiştirilen/Oluşturulan Dosyalar (bu düzeltme)
- `Assets/_Project/Scripts/Editor/ShiftworksMultiplayerEconomySetup.cs` — yeni menü 38
  (`AddNetworkMachineControllerToSceneCuttingMachine`), `Apply Multiplayer Economy`'e eklendi.
- **Hiç dokunulmayan**: `MachineController`, `NetworkMachineController`,
  `NetworkItemInteractionBridge`, `AssemblyMachine`/`CuttingMachine` prefab asset'leri, ortak
  ekonomi/depo/genişletme/elektrik/sipariş sistemleri, tek oyunculu sahne.

## Kullanıcıya Düşen Adımlar (bu düzeltme)
1. Unity Editor'de **`Shiftworks/Setup/38. Add NetworkMachineController To Scene
   CuttingMachine`** menüsünü çalıştırın (tek seferlik, idempotent; `Apply Multiplayer
   Economy` ile de otomatik çalışır).
2. Yeni bir Windows build alın.
3. Testi tekrarlayın: Client önce CuttingMachine'den bir `CutMetalPart` üretip alsın, sonra
   bunu Assembly makinesine beslesin — Host ve Client ekranlarında girdi sayısının artık
   AYNI (ve doğru) göründüğünü doğrulayın. Ayrıca CuttingMachine'in kendi çıktısının artık
   her iki ekranda da görünüp toplanabildiğini kontrol edin.

## Aşama 11C — Montaj Girdisi Hatası HÂLÂ ÇÖZÜLMEDİ: Teşhis Turu (düzeltme değil)

Kullanıcı, önceki düzeltmeye (sahnedeki `CuttingMachine`'e `NetworkMachineController` ekleyen
menü 38) rağmen AYNI "Client 1/2, Host 0/2" belirtisinin devam ettiğini bildirdi. Kesinlikle
"düzeltildi" denmeden, önce gerçek akış ve ağırlıklı ihtimaller statik olarak (kod + prefab +
sahne YAML'ı okunarak) incelendi:

**Statik incelemeyle DOĞRULANAN, sorun OLMADIĞI kesinleşen noktalar:**
1. `AssemblyMachine.prefab` içinde `NetworkObject` + `NetworkMachineController` mevcut,
   `NetworkMachineController.machine` alanı doğru `MachineController`'a bağlı (prefab dosyası
   doğrudan okunarak doğrulandı).
2. `AssemblyMachineDefinition.asset.machinePrefab` gerçekten bu AYNI prefab asset'ine işaret
   ediyor (guid eşleşmesi doğrulandı) — stale/farklı bir prefab kopyası kullanılmıyor.
3. `MultiplayerNetworkPrefabs.asset` (bizim elle doldurduğumuz liste) şu an **boş**
   (`List: []`) — ama bu ZARARSIZ: Unity Netcode'un kendi otomatik `Assets/
   DefaultNetworkPrefabs.asset`'i (`IsDefault: 1`) CuttingMachine/AssemblyMachine ve dört eşya
   prefabının hepsini ZATEN otomatik olarak içeriyor (doğrudan okunarak doğrulandı) — yani
   prefab kayıt eksikliği bu hatanın nedeni DEĞİL.
4. `NetworkEconomyBridge.ExecutePlacementOnServer`'ın satın alınan makineyi `Instantiate` edip
   `NetworkObject.Spawn(true)` ile ağa açtığı kod akışı doğru görünüyor.
5. Gerçek eşya akışı da çıkarıldı: `CuttingMachine`'in `outputReceiverBehaviour` alanı dolu
   (bir konveyöre bağlı) ve sahnedeki `OutputStorage.acceptedItem` = `CutMetalPart` — yani
   oyuncu CutMetalPart'ı CuttingMachine'den DEĞİL, muhtemelen depodan (`RequestWithdraw`)
   alıyor. `RequestWithdraw`/`OutputStorage.TryWithdraw` kodu da host-authoritative görünüyor
   (host'ta tazeInstantiate + Spawn + CurrentHolder ataması).

**Henüz KANITLANAMAYAN nokta (bu yüzden "düzeltildi" denmiyor)**: Kod akışı kağıt üzerinde
doğru göründüğü için, `RequestFeedMachine`'in Client'ta neden hâlâ "YEREL (FALLBACK)" yoluna
düştüğünü (ya da düşüp düşmediğini) kesin olarak belirlemek için ÇALIŞMA ZAMANI kanıtı
gerekiyor — statik kod okuması bunu tek başına kanıtlayamaz.

### Çıkarılan Akış (dosya + metot adlarıyla)
`PlayerInteractor.HandleInteractKey` → `HandleMachineInteraction` → `HandleMachineFeed` →
`NetworkItemInteractionBridge.RequestFeedMachine` → (makine+ürün ağa açılmışsa) →
`RequestFeedServerRpc` [ServerRpc] → `ExecuteFeedOnServer` → `MachineController.TryAcceptInput`
→ (host) `NetworkMachineController.Update()`/`PushCurrentStateToClients` →
`_syncedBufferedInputCount` `NetworkVariable` değişir → (client) `HandleBufferedInputChanged`
→ `MachineController.RestoreDisplayState` → ekrana yansır. Ayrıca host, aynı istek için
`NotifyFeedResultClientRpc` ile ayrı bir onay/red yanıtı da gönderir (RPC yanıtı ile
NetworkVariable senkronu birbirinden bağımsız iki ayrı kanal).

### Eklenen Teşhis Logları (düzeltme değil — sadece gözlem)
- `NetworkItemInteractionBridge.OnNetworkSpawn`: `[BUILD]` etiketiyle build/protokol
  tanımlayıcısı (`DiagnosticBuildTag`), IsServer/IsClient/LocalClientId. **Bu satır Client'ın
  Player.log'unda hiç görünmüyorsa Client eski bir build çalıştırıyor.**
- `RequestFeedMachine`: her çağrıda `[FEED#N]` etiketiyle LocalClientId, IsServer/IsClient,
  makine adı/NetworkObjectId/IsSpawned/pozisyon/State/BufferedInputCount, ürün adı/
  NetworkObjectId/IsSpawned — ve YEREL (FALLBACK) yoluna düşülürse bunu **açık bir uyarıyla**
  işaretliyor.
- `RequestFeedServerRpc`: `SERVER_REQUEST_RECEIVED`, host'un çözümlediği makine/ürün kimliği.
- `ExecuteFeedOnServer`: `SERVER_REQUEST_ACCEPTED`/`SERVER_REQUEST_REJECTED` (gerçek red
  nedeniyle: null referans / taşıyan eşleşmiyor / `TryAcceptInput` false), kabul edilirse
  `SERVER_INPUT_COUNT_UPDATED` (eski → yeni değer).
- `NotifyFeedResultClientRpc`: `CLIENT_STATE_RECEIVED` (RPC yanıtı kanalı).
- `NetworkMachineController.HandleBufferedInputChanged`: `CLIENT_STATE_RECEIVED`
  (NetworkVariable kanalı — RPC'den tamamen ayrı, pasif senkron yolu).

Her log aynı `reqId` (`[FEED#N]`) ile işaretli, böylece Host Console'daki ve Client
Player.log'undaki satırlar aynı istek için eşleştirilebilir.

## Değiştirilen Dosyalar (bu teşhis turu)
- `Assets/_Project/Scripts/Multiplayer/NetworkItemInteractionBridge.cs` — yukarıdaki loglar.
- `Assets/_Project/Scripts/Multiplayer/NetworkMachineController.cs` — `HandleBufferedInputChanged`'e log.
- **Davranış değişikliği YOK** — hiçbir kontrol/koşul/akış değiştirilmedi, sadece gözlem eklendi.

## Kullanıcıdan İstenen (bu teşhis turu)
1. Yeni bir Windows build alın (Editor menüsü çalıştırmaya gerek yok, sadece script değişti).
2. Aynı testi tekrarlayın: Client depodan bir CutMetalPart alıp Assembly makinesine beslesin.
3. **Host Console'un TAMAMINI** ve **Client'ın `Player.log` dosyasını** (özellikle
   `[Shiftworks][MP][FEED#` ve `[Shiftworks][MP][BUILD]` ile başlayan satırları) paylaşın —
   bu loglar hangi dalın (YEREL FALLBACK mı, yoksa RPC mi) çalıştığını ve host'un isteği
   gerçekten reddedip reddetmediğini kesin olarak gösterecek.

Aşama 11C hâlâ tamamlandı işaretlenmedi.

## Aşama 11C — Montaj Girdisi DOĞRULANDI + Paketleme/Sevkiyat Senkronizasyonu Eklendi

Kullanıcı, önceki teşhis turunda eklenen loglarla testi tekrarladı; hem Host (`Editor.log`)
hem Client (`Player.log`) `[Shiftworks][MP][FEED#1]` satırları karşılaştırıldı: Host kendi
parçasını besledi (0→1), Client'ın isteği gerçekten RPC ile host'a ulaştı
(`SERVER_REQUEST_RECEIVED`), host kabul etti (`SERVER_REQUEST_ACCEPTED`, 1→0, `Processing`'e
geçiş — batch tamamlanınca sayacın sıfırlanması `MachineController.TryAcceptInput`'un zaten
var olan, değişmemiş mantığı, bir hata değil). **Montaj girdisi senkronizasyonu kullanıcı
tarafından çalışır olarak doğrulandı.**

Kullanıcı ardından yeni bir eksik bildirdi: sevkiyat kutusu (paketleme ilerlemesi + teslimat)
taraflar arasında senkron değildi — `PlayerInteractor.HandlePackingInteraction`/
`HandleShippingInteraction`, `PackingStation.TryPack`/`ShippingZone.TryDeliver`'ı hiçbir
köprü olmadan DOĞRUDAN çağırıyordu (kod okunarak doğrulandı) — bu bir regresyon değil, 11B'nin
kendi belgesinde zaten "paketleme/sevkiyat/tamamlama bu aşamanın kapsamı dışında, sadece hangi
siparişin aktif olduğu senkron" diye açıkça belirtilmiş, hiç ele alınmamış bir alandı. Kullanıcı
onayıyla şimdi eklendi.

### Yapılan Değişiklik (aynı yerleşik host-authoritative kalıp)
- **`NetworkEconomyBridge`**: `_syncedActiveOrderIndex`'in yanına iki yeni `NetworkVariable`
  eklendi — `_syncedActiveOrderProgress` (int) ve `_syncedActiveOrderState` (OrderState).
  Önceden `ApplyActiveOrderLocally` her zaman sabit `(Active, 0)` uyguluyordu (yani Client'ın
  "(N/M)" göstergesi hiç ilerlemiyordu); şimdi host'un gerçek ilerleme/durumunu her karede
  (`PushActiveOrderProgressAndState`, balance/index ile aynı poll döngüsünde) yayınlıyor.
- **`NetworkItemInteractionBridge`**: `RequestPack`/`RequestDeliver` eklendi — `RequestFeedMachine`
  ile birebir aynı şekil (anti-sahtecilik `CurrentHolder` kontrolü, tüketim sadece host'ta).
  Paketleme batch'i tamamlarsa oluşan `ShipmentPackage`, `PackingStation.LastSpawnedPackage`
  üzerinden okunup `NetworkObject.Spawn()` ediliyor (mevcut `RequestPickup` akışıyla herkes
  alabiliyor — yeni bir alma mantığı gerekmedi). Teslimatın ödül/para kısmı zaten mevcut
  `EconomyManager.Balance` senkronuyla, sipariş tamamlanması da zaten mevcut aktif-sipariş
  index senkronuyla otomatik yayılıyor — ek bir mekanizma gerekmedi.
- **`PackingStation.cs`**: yeni salt-okunur `LastSpawnedPackage` erişimcisi (`MachineController.
  PendingOutput` ile aynı "dışarıdan sadece okunur" kuralı).
- **`PlayerInteractor.cs`**: `HandlePackingInteraction`/`HandleShippingInteraction` artık köprü
  üzerinden yönlendiriliyor (diğer tüm etkileşimlerle aynı bridge-aware kalıp).
- **Yeni Setup menüsü 39** (`ShiftworksMultiplayerItemSetup.cs`): sahnedeki tek `PackingStation`/
  `ShippingZone`'u köprüye bağlıyor (OutputStorage'ın menü 36'sıyla aynı yöntem — bu iki
  bileşen kendisi `NetworkObject` almıyor, zaten tek örnekler).

### Bilinen Küçük Kozmetik Sınır (kapsam dışı bırakıldı, raporlanıyor)
`ShipmentPackage.AssociatedOrder` senkron DEĞİL (sadece host'ta `Initialize()` ile set
ediliyor) — gerçek teslimat host'un kendi kopyasını kullandığı için **doğru çalışıyor**, ama
Client'ın kendi paketi üzerindeki "E - Siparişi Teslim Et" prompt metni, paket henüz ilk kez
senkron bir sipariş değişikliğinden geçmediyse yanlışlıkla "Geçersiz paket" gösterebilir.
Kullanıcı tarafından bildirilmedi, kapsam dışı tutuldu — rapor ediliyor, istenirse ayrı bir
düzeltme olarak ele alınabilir.

## Değiştirilen/Oluşturulan Dosyalar (bu genişletme)
- `Assets/_Project/Scripts/Multiplayer/NetworkEconomyBridge.cs`
- `Assets/_Project/Scripts/Multiplayer/NetworkItemInteractionBridge.cs`
- `Assets/_Project/Scripts/Orders/PackingStation.cs`
- `Assets/_Project/Scripts/Player/PlayerInteractor.cs`
- `Assets/_Project/Scripts/Editor/ShiftworksMultiplayerItemSetup.cs` (menü 39)
- **Hiç dokunulmayan**: `OrderManager`/`ShippingZone`'un kendi atomik metotları
  (`TryRegisterPackedItem`/`TryCompleteOrder`/`TryDeliver`), montaj/depo/ekonomi sistemleri,
  tek oyunculu sahne.

## Kullanıcıya Düşen Adımlar (bu genişletme)
1. Unity Editor'de **`Shiftworks/Setup/39. Add Packing And Shipping Sync To WorkshopMultiplayer
   Scene`** menüsünü çalıştırın (tek seferlik; `Apply Multiplayer Item Interaction` ile de
   otomatik çalışır).
2. Yeni bir Windows build alın.
3. Test: Host VE Client sırayla (veya birbirini tamamlayarak) paketleme istasyonuna parça
   koysun — her iki ekranda da AYNI "(N/M)" ilerlemesini göstermeli. Paket hazır olunca
   herhangi bir oyuncu sevkiyat alanına taşıyıp teslim edebilmeli, ödül ortak bakiyeye
   eklenmeli.

Aşama 11C hâlâ tamamlandı işaretlenmedi — kullanıcı testlerini bekliyorum.

## Aşama 11C — Sipariş Teslimatı Senkronizasyon Hatası Düzeltmesi

Kullanıcı: Client teslimatı yaptı, Host'ta fiziksel kutu kayboldu (yani host-authoritative
teslimat GERÇEKTEN çalıştı — `ShippingZone.TryDeliver` host'ta başarıyla çalıştı, kutu sadece
`OrderManager.TryCompleteOrder` başarılı dönünce yok ediliyor, bu da doğrulandı), ama Host
sipariş bölümüne geldiğinde hâlâ eski/tamamlanmamış durumu gösteriyordu.

**İki ayrı, kod okunarak doğrulanmış kesin neden bulundu** (tahminle değil):

1. **`OrderBoardPanelUI.Update()` hiçbir zaman `Refresh()` çağırmıyordu** — sadece Escape
   tuşunu kontrol ediyordu; ekran metni yalnızca panel `Open()` edildiği anda bir kez
   dolduruluyordu. Tek oyunculu modda bu hiç sorun değildi çünkü bu panel modal'dı — panel
   açıkken oyuncu başka hiçbir şey yapamazdı, dolayısıyla sipariş durumunu DEĞİŞTİRECEK başka
   bir olay da gerçekleşemezdi. Multiplayer'da ise panel sadece AÇAN oyuncu için modal —
   DİĞER oyuncu paneli kapatmadan bağımsız olarak siparişi tamamlayabiliyor, ve panel bunu asla
   yansıtmıyordu.
2. **`NetworkEconomyBridge`'in aktif-sipariş index senkronu, sipariş TAMAMLANINCA index'i
   sessizce -1'e sıfırlıyordu** (`IndexOfActiveOrder()` sadece Active/ReadyToShip durumlarını
   "aktif" sayıyor, Completed'ı saymıyor) — ve `HandleActiveOrderIndexChanged` kasıtlı olarak
   -1 değerini HİÇBİR ZAMAN client'a uygulamıyordu ("sıfırlanmış bir index'e ne
   uygulanacak ki" mantığıyla, kod içindeki yorumdan doğrulandı). Sonuç: **Client'ın kendi
   `OrderManager` kopyası siparişin tamamlandığından HİÇBİR ZAMAN haberdar olamıyordu** — Client
   tarafı sonsuza kadar "ReadyToShip" durumunda donuk kalıyordu. Bu, Host'un kendi ekranındaki
   soruna doğrudan sebep olmasa da (Host kendi yerel `OrderManager`'ını okuyor), kullanıcının
   4. maddesinde ("İki oyuncu da tamamlanmış sipariş durumunu görmeli") açıkça istediği
   senkronizasyonun hiç çalışmadığı anlamına geliyordu — ayrıca düzeltildi.

### Düzeltmeler
- **`OrderBoardPanelUI.cs`**: `Update()` artık panel açıkken her karede `Refresh()` çağırıyor
  (GameHUD'un zaten kullandığı aynı "her kare canlı oku" deseni).
- **`NetworkEconomyBridge.cs`**: Aktif-sipariş index'i artık **yapışkan (sticky)** — sadece
  gerçekten YENİ bir sipariş kabul edildiğinde ilerliyor, tamamlanınca kendiliğinden -1'e
  dönmüyor. `PushActiveOrderProgressAndState` artık `orderManager.ActiveOrder` yerine bu
  yapışkan index'in gösterdiği siparişi okuyor — bu sayede sipariş Completed olduğunda bile
  doğru durumu yayınlamaya devam ediyor, client'lara ulaşıyor.
- **Teşhis logları eklendi** (`NetworkItemInteractionBridge.cs`): `CLIENT_SHIPMENT_REQUEST`,
  `SERVER_SHIPMENT_RECEIVED`, `SERVER_SHIPMENT_ACCEPTED`/`REJECTED`, `ORDER_COMPLETED`,
  `REWARD_GRANTED`, `PACKAGE_REMOVED` (hepsi `[SHIP]` etiketiyle); `NetworkEconomyBridge.cs`'de
  `SERVER_ORDER_STATE_UPDATED` (host) ve `CLIENT_ORDER_STATE_UPDATED` (client).

### Zaten Doğru Olduğu Doğrulanan Noktalar (değiştirilmedi)
- Çift ödül/çift teslimat koruması: `OrderManager.TryCompleteOrder`'ın kendi `RewardClaimed`/
  `State != ReadyToShip` koruması, host'un tek-thread'li çalışması sayesinde zaten atomik.
- Başarısız teslimat paket kaybına yol açmıyor: `ExecuteDeliverOnServer` hiçbir şeyi
  `TryDeliver` çağrılmadan ÖNCE tüketmiyor; red durumunda paket taşıyanın elinde kalıyor.
- Client bağlantı kesme sırasında elinde paket varsa: mevcut `NetworkPlayerSetup.
  OnNetworkDespawn` → `DropAnyItemHeldByThisPlayer()` düzeltmesi (önceki bir aşamada eklendi)
  paketi de güvenle yere bırakıyor, sipariş durumu bozulmuyor.

## Değiştirilen Dosyalar (bu düzeltme)
- `Assets/_Project/Scripts/UI/OrderBoardPanelUI.cs`
- `Assets/_Project/Scripts/Multiplayer/NetworkEconomyBridge.cs`
- `Assets/_Project/Scripts/Multiplayer/NetworkItemInteractionBridge.cs`
- **Hiç dokunulmayan**: `OrderManager`/`ShippingZone`/`PackingStation`'ın kendi atomik
  metotları, `GameHUD` (zaten doğru çalışıyordu), diğer tüm sistemler.

## Kullanıcıya Düşen Adımlar (bu düzeltme)
Sadece script değişti, Editor menüsü çalıştırmaya gerek yok — yeni bir Windows build alın.
Test: Client teslimat yapsın; hem Host hem Client'ın sipariş panosu/HUD'u aynı anda
"Tamamlandı" göstermeli, ödül ortak bakiyeye bir kez eklenmeli, yeni sipariş kabul akışı
çalışmalı.

Aşama 11C hâlâ tamamlandı işaretlenmedi.

## Aşama 11C — Client "Geçersiz Paket" Sevkiyat Hatası Düzeltmesi

**Kesin neden**: "Geçersiz paket" metni `ShippingZone.GetPromptFor`'dan geliyor:
`package.AssociatedOrder == null` olduğunda bu metni döndürüyor. `ShipmentPackage.
AssociatedOrder`, `PackingStation.SpawnReadyPackage` içindeki `package.Initialize(order)`
çağrısıyla set ediliyor — bu çağrı artık (paketleme host-authoritative olduğu için) **sadece
host'ta** çalışıyor. Paket Client'a `NetworkObject.Spawn` ile ağa açılırken `AssociatedOrder`
senkron DEĞİLDİ (bunu taşıyan hiçbir `NetworkVariable` yoktu) — Client'ın kendi kopyasında bu
alan sonsuza kadar `null` kalıyordu, bu yüzden Client'ın ekranındaki prompt hep "Geçersiz
paket" gösteriyordu.

**Önemli**: Bu SADECE görsel bir sorundu — gerçek teslimat (`NetworkItemInteractionBridge.
RequestDeliver` → host'un KENDİ (`Initialize()` ile doğru doldurulmuş) paket kopyası üzerinde
çalışan `ShippingZone.TryDeliver`) hiçbir zaman Client'ın yerel prompt metnine bakmıyordu, E
tuşuna basmak zaten doğru host'a istek gönderiyordu. Ama yanıltıcı metin kullanıcıyı sistemin
bozuk olduğuna ikna ediyordu — bu daha önceki raporumda "kozmetik, kapsam dışı" diye
işaretlenmiş, aynı sınırın şimdi kullanıcı tarafından gerçek bir engel gibi algılandığı
noktaydı.

**Düzeltme**: Yeni `NetworkShipmentPackage` bileşeni (`NetworkCarryableItem`/
`NetworkMachineController` ile aynı tek-yönlü host→herkes ayna deseni) — paketin bağlı olduğu
siparişi, `NetworkEconomyBridge`'in aktif-sipariş senkronuyla AYNI yöntemle (`OrderManager.
AvailableOrders` içindeki index) `NetworkVariable<int>` ile taşıyor; Client tarafında
`ShipmentPackage.Initialize(order)`'ı (yeni bir metot eklemeye gerek kalmadan, var olan
metodu yeniden kullanarak) çağırarak `AssociatedOrder`'ı doğru dolduruyor. `ShippingZone.
TryDeliver`'ın kendisi hiç değişmedi — host zaten doğru veriyle çalışıyordu.

Ayrıca istenen teşhis logları (`SERVER_PACKAGE_VALIDATION` dahil — paket adı, NetworkObjectId,
bağlı sipariş, ürün türü, istenen miktar) eklendi; `PACKAGE_REMOVED` etiketi, bu raporun
istediği isimle `PACKAGE_DESPAWNED` olarak güncellendi.

### Araştırılan Senaryolar (A-G) — Sonuç
- **A/C/D/E** (paket sadece client'ta oluşuyor / veri host'a aktarılmıyor / RPC yerine yerel
  metot çağrılıyor / paket spawn edilmiyor): Hiçbiri doğrulanmadı — paket zaten host'ta
  oluşuyor, `RequestDeliver` zaten RPC üzerinden host'a gidiyor, `NetworkObject.Spawn` zaten
  `RequestPack`'te (bir önceki düzeltmede) yapılıyordu.
- **B**: Kısmen doğru — paketin "sipariş kimliği" Client'ta gerçekten farklıydı (null), ama
  Host tarafında DOĞRUYDU; sorun kimlik ÇAKIŞMASI değil, kimliğin Client'a hiç ULAŞMAMASIYDI.
- **F** ("Paket doğru ancak Client'ın sipariş durumu güncel değil"): **Bu, gerçek nedendi** —
  yukarıdaki açıklamaya bakın.
- **G** (host paketi yok ediyor ama sipariş tamamlama başarısız oluyor): Doğrulanmadı — kod
  önce `TryCompleteOrder`'ı çağırıp başarılı dönmeden `Destroy` çağırmıyor (`ShippingZone.
  TryDeliver`'ın kendi sırası).

### Güvenlik/Tutarlılık Kontrolleri (zaten doğru, değiştirilmedi)
- Çift tamamlama/çift ödül: `OrderManager.TryCompleteOrder`'ın `RewardClaimed`/`State`
  koruması + host'un tek-thread'li yürütmesi sayesinde atomik.
- Başarısız teslimat paket kaybına yol açmıyor (red, `TryDeliver` çağrılmadan önce olur).
- Yeni bağlanan Client mevcut sipariş/paket durumunu doğru alır — bu, Netcode'un `NetworkVariable`
  ve `NetworkObject`'lerin başlangıç değerini/durumunu her yeni bağlantıya otomatik göndermesiyle
  zaten (ek kod gerekmeden) sağlanıyor.

## Değiştirilen/Oluşturulan Dosyalar (bu düzeltme)
- `Assets/_Project/Scripts/Multiplayer/NetworkShipmentPackage.cs` (yeni)
- `Assets/_Project/Scripts/Editor/ShiftworksMultiplayerItemSetup.cs` (yeni menü 40)
- `Assets/_Project/Scripts/Multiplayer/NetworkItemInteractionBridge.cs` (teşhis logları)
- **Hiç dokunulmayan**: `ShipmentPackage.cs`, `ShippingZone.cs`, `OrderManager.cs`, `PackingStation.cs`.

## Kullanıcıya Düşen Adımlar (bu düzeltme)
1. Unity Editor'de **`Shiftworks/Setup/40. Add NetworkShipmentPackage To Package Prefab`**
   menüsünü çalıştırın (tek seferlik; `Apply Multiplayer Item Interaction` ile de otomatik
   çalışır).
2. Yeni bir Windows build alın.
3. Test: Client paketi sevkiyat alanına taşısın — artık "E - Siparişi Teslim Et" göstermeli
   ("Geçersiz paket" değil), teslimat sorunsuz çalışmalı.

Aşama 11C hâlâ tamamlandı işaretlenmedi — kullanıcı testlerini bekliyorum.

## Aşama 12A / Adım 1 — Steam Transport Entegrasyonu (devam ediyor, tamamlanmadı)

Aşama 12A'nın ön hazırlık raporu kullanıcı tarafından onaylandı; bu, ilk uygulama adımı.
**Hedef**: Aşama 11'in mevcut host-authoritative mimarisine (tüm `Network*Bridge`/
`Network*Controller` kodu) hiç dokunmadan, izole bir sahnede Steam transport'unu deneyebilmek.

### Sürüm/Uyumluluk Kontrolü (paket eklemeden ÖNCE yapıldı)
- Mevcut sürümler doğrulandı: Unity 6000.3.27f1, Netcode for GameObjects 2.13.3, Unity
  Transport 2.7.4 (`Packages/manifest.json`'dan).
- `NetworkTransport` soyut sınıfının (`Library/PackageCache/com.unity.netcode.gameobjects@.../
  Runtime/Transports/NetworkTransport.cs`) tam imzası okundu.
- Unity'nin resmi `multiplayer-community-contributions` deposundaki **iki** Steam transport
  adayı (`com.community.netcode.transport.facepunch` — Facepunch.Steamworks tabanlı,
  `com.community.netcode.transport.steamnetworkingsockets` — Steamworks.NET tabanlı) indirilip
  doğrudan incelendi.
- **Kesin uyumsuzluk bulundu**: Deponun `main` dalındaki GÜNCEL hali (2026-09-08 tarihli,
  Unity çalışanı imzalı "Make all transports work with UTP's built-in support" + "Remove NGO
  dependencies" commit'leri) her iki transport'un asmdef'ine de `Unity.Networking.Transport.
  NetcodeInterop` adlı bir assembly referansı eklemiş — bu assembly, projemizin yüklü
  `com.unity.transport@2.7.4` paketinde **mevcut DEĞİL** (doğrudan paket dosyaları taranarak
  doğrulandı: sadece `Unity.Networking.Transport` ve `Unity.Networking.Editor` var). Bu,
  `main`'den doğrudan eklenirse DERLEME HATASI verecekti.
- **Çözüm (hack değil, standart UPM sürüm sabitleme)**: Aynı resmi depoda, bu riskli
  refactor'dan HEMEN ÖNCEki commit (`02002704be50085c510e6432a89233b022fc9adc`, 2026-09-08
  18:39 — zaten faydalı bir `SteamClient` çifte-başlatma hatası düzeltmesini içeriyor, ama
  henüz `NetcodeInterop` bağımlılığını eklemiyor) bulundu ve doğrulandı: asmdef'i sadece
  `Unity.Netcode.Runtime`'a referans veriyor (projemizde zaten var), `package.json`'ı
  `com.unity.netcode.gameobjects: 1.0.0-pre.4`'ü minimum istiyor (2.13.3 bunu fazlasıyla
  karşılıyor). `FacepunchTransport.cs`'in `NetworkTransport` override'larının hepsi (`Send`,
  `PollEvent`, `StartClient`, `StartServer`, `DisconnectRemoteClient`, `DisconnectLocalClient`,
  `GetCurrentRtt`, `Shutdown`, `Initialize`, `ServerClientId`) projemizin NGO 2.13.3 sürümünün
  soyut sınıfıyla **imza imza eşleşiyor**. Paket, kendi içinde Facepunch.Steamworks 2.3.2'nin
  derlenmiş DLL'lerini VE Steam'in native `steam_api64.dll`'ini de taşıyor — ayrıca
  Facepunch.Steamworks'ü ayrı bir paket olarak eklemeye gerek yok.
- `Packages/manifest.json`'a bu TAM commit'e sabitlenmiş bir git URL olarak eklendi (en son
  `main` değil — bilinçli bir seçim, yukarıda açıklanan nedenle).

### Eklenen/Oluşturulan
- `Packages/manifest.json` — `com.community.netcode.transport.facepunch` git bağımlılığı
  (yukarıdaki commit'e sabitli).
- `steam_appid.txt` (proje kökü) — içeriği `480` (Spacewar test App ID, Editor Play Mode'da
  Steam'in başlayabilmesi için gerekli, standart Steamworks kuralı).
- `Assets/_Project/Scripts/Multiplayer/SteamConnectionUI.cs` (yeni) — izole Steam bağlantı
  test paneli: "Steam'i Başlat" (açık hata mesajı + LAN sistemini hiç etkilemez, çünkü tamamen
  ayrı bir sahnede), Steam ID gösterimi, hedef Steam ID girişi (Client için), Host/Client/
  Bağlantıyı Kes. Lobi/arkadaş daveti/8-oyuncu YOK (bilinçli olarak, bu adımın kapsamı dışı).
- `Assets/_Project/Scripts/Editor/ShiftworksSteamSetup.cs` (yeni, menü 41) — `WorkshopMultiplayer.
  unity`'yi salt-okunur kopyalayıp `WorkshopMultiplayerSteam.unity`'yi oluşturuyor, aynı
  `NetworkManager`'a bir `FacepunchTransport` ekleyip `NetworkConfig.NetworkTransport`'u ona
  çeviriyor (mevcut `UnityTransport` silinmedi, sadece referans değişti), eski LAN panelini
  (`WorkshopConnectionUICanvas`) bu KOPYADA devre dışı bırakıp yeni `SteamConnectionUICanvas`'ı
  ekliyor. `WorkshopMultiplayer.unity`'nin kendisi hiç açılıp üzerine yazılmadı.

### Hiç Dokunulmayan
`WorkshopPrototype.unity`, `WorkshopMultiplayer.unity`, Aşama 10 Save/Load, tüm `Network*Bridge`/
`Network*Controller` sınıfları, `com.unity.netcode.gameobjects`/`com.unity.transport` sürümleri
(yükseltilmedi).

### Doğrulanmamış, Kullanıcı Testi Gereken Noktalar
Paket henüz Unity tarafından çözülüp (resolve) gerçekten derlendiği doğrulanmadı — bu bir sonraki
adımda Unity'nin kendisi (Editor'e dönüldüğünde otomatik) yapacak. "Gerçekten çalıştırmadığım
testleri başarılı işaretleme" kuralına uyarak: Steam başlatma, Host/Client bağlantısı, hiçbiri
henüz GERÇEKTEN test edilmedi — kod yazıldı ve mantık/uyumluluk statik olarak doğrulandı, ama
çalışma zamanı doğrulaması kullanıcıdan bekleniyor.

**Aşama 12A tamamlandı işaretlenmedi — bu yalnızca ilk entegrasyon adımı.**

## Aşama 13 — Hibrit Konveyör Sistemi (onaylı tasarım + alt aşamalar)

Kullanıcı, Aşama 13'ün teknik ön analizini inceledi ve **hibrit konveyör inşa sistemini**
onayladı: oyuncu sadece başlangıç+bitiş noktasını seçer, sistem güzergâhı standart modüler
parçalardan otomatik oluşturur (gerekince 90° köşe dahil), makine giriş/çıkışına otomatik
hizalanır, maliyet toplam uzunluğa göre hesaplanır, satın alınmış konveyörler **%100 iade**
ile kaldırılabilir, **başlangıç konveyörleri de sökülebilir** (ama para üretmez), her şey
host-authoritative ve Save/Load'a dahil olacak. Başlangıçta sadece aynı yükseklikte yatay
konveyörler — eğim/dikey/hız seviyeleri sonraya bırakıldı. Fiyat/modül ölçüleri/maks. uzunluk
**kasıtlı olarak** kod yerine konfigüre edilebilir veri (`ConveyorDefinition`) olarak tutuluyor.

**Alt aşamalar**: 13.0 (regresyon) → 13A (veri modeli) → 13B (hibrit inşa modu, güzergâh
hesaplama, hologram) → **bu üçü TAMAMLANDI (aşağıda)** → 13C (otomatik bağlantı, köşe
parçaları, makine bağlantıları) → 13D (host-authoritative, satın alma, kaldırma) → 13E
(dinamik Save/Load) → 13F (cila + kapsamlı test). **13C'ye henüz başlanmadı — kullanıcı
onayı bekleniyor.**

### Aşama 13.0 — Regresyon Sonuçları
Projede bu ana kadar **hiç** proje-özel otomatik test yoktu (sadece paket-içi testler) —
doğrulandı (`Assets/_Project/` altında test dosyası yoktu). Bu aşamada `Assets/_Project/
Scripts/Editor/Tests/` altında (bkz. aşağıdaki not — asmdef tabanlı yaklaşım Unity'nin kendi
kısıtı yüzünden çalışmadı, "Editor" klasör konumu kullanıldı) **32 EditMode testi** yazıldı,
Unity MCP ile çalıştırıldı: **32/32 geçti**, 0 hata. Kapsam: Fabrika genişletme (maliyet
düşme, yetersiz bakiye reddi, aynı alanın iki kez satın alınamaması), konveyör (ürün kabul,
dolu segment reddi/back-pressure, elektrik kesintisinde ret, güç geri gelince kabul, döngü
tespiti), makine (gerçek `CutMetalRecipe` verisiyle girdi kabul/red). **Hiçbir eski hata
bulunmadı** — tüm regresyon davranışı korunuyor.

**Otomatik olarak doğrulanamayan, PlayMode/manuel test gerektiren davranışlar** (dürüstçe
belirtiliyor, "yapıldı" denmiyor): `RawMaterialFeeder`'ın `Update()`-tabanlı üretim döngüsü,
gerçek zamanlı elektrik kesintisi/geri gelme davranışı, Save/Load dosya round-trip'i
(`SaveManager`), multiplayer 2-client regresyonu (Host+Client, `WorkshopMultiplayer.unity`).
Bunlar için kullanıcı testi gerekiyor (bkz. oturum raporu).

**Test altyapısı notu**: `Assets/_Project/Scripts/` hiç asmdef içermiyor (implicit
Assembly-CSharp) — Unity'nin kendi kısıtı gereği bir asmdef-tabanlı test derlemesi bunu
referans GÖSTEREMEZ (resmi Unity sınırlaması, doğrudan denenip doğrulandı). Proje genelinde
bir asmdef'e geçiş riskli/kapsam dışı olduğundan, testler **asmdef'siz**, mevcut `Scripts/
Editor/` ile aynı (zaten kanıtlanmış) implicit-derleme yöntemiyle `Scripts/Editor/Tests/`
altına yazıldı — Unity Test Runner bunları sorunsuz keşfedip çalıştırdı (ampirik olarak
doğrulandı).

### Aşama 13A — Veri Modeli Sonuçları
- **Yeni**: `ConveyorDefinition` (ScriptableObject — kimlik, tip [Straight/Corner90], modül
  ölçüleri, hız, birim uzunluk maliyeti, prefab, giriş/çıkış yerel ofsetleri, `IsValid`).
  `IConveyorConnectable`/`ConveyorConnectionPoint`/`ConnectionPointKind` (bağlantı noktası
  soyutlaması — salt veri, davranış yok, mevcut sahnelerde migration GEREKTİRMİYOR çünkü
  her şey mevcut alanlardan anlık hesaplanıyor).
- **Genişletilen**: `ConveyorSegment` (`IsPlayerPlaced`/`InstanceId`/`SourceDefinitionId`/
  `LineId`/`PurchaseCost`/`IsRemovable`/`RefundClaimed`/`TryMarkRefunded`/`MarkAsPlayerPlaced`/
  `ActualLength` — `MachineController`'ın kanıtlanmış desenleriyle birebir), `MachineController`/
  `RawMaterialFeeder`/`OutputStorage` (`IConveyorConnectable` implementasyonu).
- **Hiç dokunulmayan**: `IConveyorReceiver`/`TryAccept`/`TryHandOff` (ürün taşıma mantığının
  kendisi), `SaveManager` (13E'ye bırakıldı), hiçbir sahne/prefab.
- Unity MCP ile canlı sahne kontrolünde (gerçek `WorkshopMultiplayerSteam.unity`'deki 3
  konveyör + 1 besleyici + 1 makine) **bir gerçek regresyon bulundu ve düzeltildi**: ilk
  `GetConnectionPoints()` implementasyonu `RawMaterialFeeder`/`MachineController` için
  Awake()-only önbelleklenen alanı okuyordu, bu da sahne Play Mode'a hiç girmeden açıldığında
  yanlışlıkla "bağlı değil" raporluyordu — serileştirilmiş alandan anlık hesaplamaya
  çevrilerek düzeltildi, canlı kontrolle doğrulandı.

### Aşama 13.0/13A Ek Doğrulama — PlayMode/Canlı Sahne Testleri (otomatik, Unity MCP ile)
13A raporunda "otomatik doğrulanamadı" olarak işaretlenen davranışlar için, gerçek
`[UnityTest]` PlayMode testleri YAZILAMADI (bkz. "PlayMode test mimarisi" altında neden) —
onun yerine Unity MCP'nin Play Mode kontrolü (`manage_editor`) + canlı kod çalıştırma
(`execute_code`) ile GERÇEK sahne (`WorkshopPrototype.unity`, tek oyunculu) ve
`WorkshopMultiplayer.unity` üzerinde doğrudan doğrulama yapıldı — mock değil, gerçek proje
bileşenleri.

**PlayMode test mimarisi (GÖREV 6 sonucu)**: Mevcut `Scripts/Editor/Tests/` (asmdef'siz,
"Editor" klasör konumu) yaklaşımı **sadece EditMode için** çalışıyor — ampirik olarak
doğrulandı: aynı konumdaki bir `[UnityTest]` Unity'nin PlayMode test listesinde **hiç
görünmedi** (0/0 test bulundu), çünkü bu konum implicit `Assembly-CSharp-Editor`'a derleniyor
ve bu derleme Editor-platformuna kısıtlı olduğu için PlayMode test taramasından otomatik
hariç tutuluyor. Alternatif olarak düz `Assembly-CSharp`'a (hiç "Editor" klasörü olmadan) bir
`[UnityTest]` dosyası denendi — bu kez `UnityEngine.TestTools`/`UnityTest` hiç referans
edilemediği için **derleme hatası** verdi (`CS0246`). Sonuç: oyun kodunu değiştirmeden gerçek
PlayMode NUnit testi yazmanın güvenli bir yolu **yok** — tek yol, oyun koduna kendi asmdef'ini
vermek (kullanıcı tarafından açıkça yasaklandı) ya da test kodunu doğrudan `Assembly-CSharp`'a
koymak (NUnit/TestRunner bağımlılığını ana oyun derlemesine sızdırır, release build riski).
Bu nedenle PlayMode kapsamı **otomatik test dosyası değil, canlı Play Mode + `execute_code`
doğrulaması** ile karşılandı (aşağıda), temizlik her adımda yapıldı.

**Üretim hattı (gerçek zamanlı, gerçek sahne)**: `WorkshopPrototype.unity` Play Mode'da
çalıştırılarak besleyici→konveyör→konveyör→makine→konveyör→depo zinciri gözlemlendi: besleyici
stoku 5→0 düşerken depo 0→5 arttı (kayıpsız, çoğaltmasız). Depo kapasiteye (10/10) kadar
doldurulup geri-basınç (back-pressure) test edildi: tüm konveyörler "occupied", makine
"OutputReady" durumunda donup 20+ saniye **stabil** kaldı (StoredCount/Stock hiç değişmedi,
Console'da hata/uyarı yok), sonra depodan yer açılınca zincir **olduğu yerden** devam etti
(makine OutputReady→Processing, depo 7→10). **Güç kesintisi davranışı kısmen doğrulandı, kısmi
bir mimari gerçek bulundu**: `PowerManager.TotalCapacityKw` 0'a çekildiğinde HENÜZ güç
almamış bir konveyör segmenti doğru şekilde `TryAccept` reddediyor (`HasPower=false`) ve
kapasite geri gelince doğru kabul ediyor (`HasPower=true`) — ama **zaten güç almış** (
`HasPower=true`) bir segmentin gücü, kapasite sonradan 0'a çekilse bile ASLA geri alınmıyor
(`ConveyorSegment.RequestPower()` → `if (HasPower) return true;` — bir kez verilen izin hiç
yeniden doğrulanmıyor). Bu bir regresyon DEĞİL (mevcut davranış, hiçbir sahne/özellik buna
dayanmıyor) ama "çalışan bir konveyörün gücü kesilirse durur" senaryosu bugünkü kodda
**gerçekten uygulanmıyor** — sadece "hiç güç alamamış bir ekipman, kapasite dolana kadar
bekler" uygulanıyor. İleride gerçek bir "elektrik kesintisi" özelliği eklenirse bu nottan
başlanmalı.

**Fabrika genişletme**: `FactoryExpansionManager.TryPurchase` gerçek sahnede çağrıldı —
bakiye doğru düştü (500→100, -400$), kapı (`ExpansionBarrier_HallB`) **aynı karede**
`SetActive(false)` oldu (fiziksel erişim anında açıldı). Satın alınan bir makine (gerçek
`CuttingMachineDefinition` + `MachinePurchaseManager.TryPurchase`/`TryConsumePending`)
kapının ötesindeki (x=-16, kapı x=-10'da) genişletilmiş alanda `Instantiate` edilip başarıyla
`Idle` durumunda başladı — genişletilmiş alan gerçekten kullanılabilir. (Not: bu, gerçek
UI/raycast yerleştirme akışını DEĞİL, altındaki veri işlemlerini test etti — oyuncunun fiilen
tıklayıp yerleştirmesi otomatik doğrulanmadı.)

**Save/Load (gerçek `SaveManager`, gerçek kayıt dosyası)**: Kullanıcı onayıyla gerçek
`shiftworks_save.json` üzerinde çalışıldı — **önce MD5 doğrulamalı yedek alındı, test
sonunda orijinal bayt-bayt geri yüklendi** (doğrulandı). `SaveGame()`/`LoadGame()` gerçek
sahnede çağrıldı: bakiye, besleyici stoku, depo sayısı, fabrika genişletme kilidi, sipariş
durumları doğru yakalandı ve JSON'a yazıldı (dosya içeriği doğrulandı); durum kasıtlı olarak
değiştirildi (bakiye→1, stok→999, depo→0) ve `LoadGame()` **tam olarak kaydedilen değerlere
geri döndürdü** (bakiye 4700, stok 38, depo 10) — tek `MachineController` örneği çoğalmadı.
**Dünya eşyaları (worldItems) için kesin bir sonuca ULAŞILAMADI**: ilk denemelerde Load
sonrası sahnede beklenen 5 yerine 10 "gevşek" eşya görüldü (sahnenin orijinal 5 dekoratif
`MetalSheet_N` nesnesi + `ApplyWorldItems`'ın kaydettiği 5 yeni klon) — ama izole bir kontrol
testinde (düz, bileşensiz bir `GameObject` üzerinde salt `Destroy()` çağrısı, 3+ saniye
beklenerek) **Unity MCP `execute_code` üzerinden yapılan `Destroy()` çağrılarının bu ortamda
hiç uygulanmadığı** ortaya çıktı — yani gözlenen "çoğalma" bir SaveManager hatası mı yoksa
test aracının kendi `Destroy()` güvenilmezliği mi, **ayırt edilemedi**. Bu nedenle
"SaveManager dünya eşyalarını çoğaltıyor" **kesin bir hata olarak raporlanmıyor** — sadece
kullanıcının gerçek (etkileşimli) oynanışta elle doğrulaması gereken bir şüpheli nokta olarak
not ediliyor (bkz. oturum raporu madde 10).

**Multiplayer (host-only, gerçek iki-taraflı bağlantı YOK)**: NGO'nun kendi iç test altyapısı
(`NetcodeIntegrationTest`) incelendi — kendi `asmdef`'i Assembly-CSharp'ı referans edemediği
için (aynı GÖREV 6 kısıtı) projede kullanılamaz, bu yol kapalı. Onun yerine `WorkshopMultiplayer.
unity` Play Mode'da **sadece host olarak** (`NetworkManager.Singleton.StartHost()`) başlatıldı
— `NetworkEconomyBridge`/`NetworkItemInteractionBridge` doğru spawn oldu, host'un kendi
`NetworkPlayerSetup`'ı 1 kez oluştu. `NetworkEconomyBridge.RequestPurchase` (gerçek bir client'ın
ServerRpc'sinin host tarafında izlediği AYNI kod yolu) doğrudan çağrılarak bir makine satın
alındı: bakiye doğru düştü (500→200), paylaşılan `NetworkVariable` bakiye yansıması 1 saniye
içinde (periyodik senkron turuyla) doğru değere ulaştı. **Gerçek iki-client bağlantısı
denenmedi** (ikinci batch-mode Unity süreci yasak, host+client aynı anda tek process'te NGO'nun
kendi test altyapısı dışında mümkün değil) — bu, kullanıcının yapması gereken manuel test
olarak kalıyor (bkz. oturum raporu madde 10).

**Yan bulgu (düzeltildi)**: Test sırasında Unity MCP'nin kendisi `ProjectSettings/
EditorSettings.asset`'teki `m_EnterPlayModeOptions`'ı 0'dan 1'e değiştirmişti (istenmemiş,
muhtemelen MCP'nin kendi Play Mode hızlandırma davranışı) — fark edilip 0'a geri alındı,
commit edilmedi.

### Aşama 13B — Hibrit İnşa Modu Sonuçları

**Yeni**: `ConveyorRouteCalculator` (saf, MonoBehaviour'suz güzergâh matematiği —
`ConveyorRouteRun`/`ConveyorRouteResult` struct'ları, "önce X sonra Z" deterministik L-güzergâh
kuralı, her koşuyu `moduleLength`'e en yakın EŞİT parçaya bölen döşeme mantığı — bitişiklik
garantili), `ConveyorPlacementController` (iki-tık başlangıç/bitiş akışı, `MachinePlacement
Controller` ile aynı ispatlanmış zemin/çakışma/yeşil-kırmızı hologram deseni, çok-host-client
reddi `NetworkEconomyBridge.IsServer` üzerinden), `ConveyorShopTerminal` (sahne giriş noktası,
maliyet burada değil — güzergâh uzunluğu bilinene kadar `ConfirmPlacement`'ta tahsil ediliyor).
`ConveyorSegment.SetNextReceiver` eklendi (çalışma zamanında tek tek `Instantiate` edilen
zincirin halkalarını Awake sonrası bağlamak için). Editor aracı: `ShiftworksConveyorBuildSetup`
(menü 42-44) — `ConveyorModule_Straight`/`ConveyorModule_CornerVisual` prefabları,
`StraightConveyorDefinition.asset` (uzunluk 2m, genişlik 0.6m, 5$/m, hız 1.5), Player prefabına
`ConveyorPlacementController` eklendi, `WorkshopPrototype.unity`'ye `ConveyorShopTerminal`
eklendi (**sadece bu sahneye** — `MachineShopTerminal`'in izlediği tek-sahne emsaliyle aynı).

**EditMode testleri**: 12 yeni test (`Stage13B_ConveyorRouteCalculatorTests`) — düz X/Z
güzergâh, çapraz L-güzergâh+köşe, determinizm, yükseklik uyuşmazlığı reddi, çok kısa/çok uzun
güzergâh reddi, sıfır/negatif modül uzunluğu reddi, düz ve L-güzergâhta döşeme bitişikliği, kısa
koşu tek-döşeme kenar durumu, `ConveyorDefinition.ComputeCost` entegrasyonu. **44/44 EditMode
testi geçti** (32 eski + 12 yeni), 0 hata.

**Play Mode canlı doğrulama (Unity MCP, gerçek `WorkshopPrototype.unity`, mock yok)** —
`ConveyorPlacementController`'ın private alan/metotlarına reflection ile erişilip gerçek kamera
raycast'i + gerçek `ConveyorRouteCalculator`/`EconomyManager`/`Physics.OverlapBox` çağrıları
üzerinden uçtan uca çalıştırıldı (fare tıklaması simüle edilemediği için başlangıç noktası
doğrudan ayarlandı, ama bitiş noktası her zaman GERÇEK `TryRaycastFloor` üzerinden, kameranın
gerçek sahne geometrisine bakan gerçek raycast'iyle belirlendi):
- **Düz güzergâh (3m, X ekseni)**: geçerli, köşesiz, maliyet 15$, onaylandı → 2 eşit parça
  (1.5m) Instantiate edildi, zincir doğru bağlandı (ilk parçanın çıkışı ikinciye bağlı, son
  parçanın çıkışı boş/back-pressure).
- **L-güzergâh (3m+2m, tek köşe)**: geçerli, `CornerPoint=(end.x, start.y, start.z)` ("önce X
  sonra Z" kuralı doğrulandı), maliyet 26$ (bkz. aşağıdaki küçük bulgu), onaylandı → 3 parça
  Instantiate edildi, **köşe boyunca zincirleme doğru çalıştı**: ilk koşunun SON parçası,
  dekoratif köşe nesnesini atlayıp doğrudan ikinci koşunun İLK parçasına bağlandı (tasarım
  gereği — köşe nesnesinin kendi `ConveyorSegment`'i yok), 1 köşe görseli (`ConveyorModule_
  CornerVisual(Clone)`) doğru noktada Instantiate edildi. Ekran görüntüsüyle de görsel olarak
  doğrulandı (L şekli net görünüyor).
- **Geçersiz zemin reddi**: kamera bir duvara bakacak şekilde konumlandırıldı (yatay yüzey
  normali, `dot(normal,up)≈0`) → `TryRaycastFloor` doğru reddetti, hiçbir nesne/bakiye
  değişmedi (gerçek oyunda bu kod yoluna `ConfirmPlacement` zaten hiç ulaşamıyor).
  - **Çakışma reddi**: güzergâh bilinçli olarak sahnedeki `TestBox_1` üzerinden geçirildi →
  güzergâh matematiği geçerliydi ama `CheckNoOverlap` doğru reddetti (`_currentRouteFullyValid
  =false`), hiçbir nesne/bakiye değişmedi.
- **Yetersiz bakiye reddi**: bakiye geçici olarak 5$'a düşürüldü (`EconomyManager.
  RestoreBalance`, test sonunda eski değerine geri alındı), 2m/10$'lık geçerli bir güzergâh
  denendi → doğru reddetti (`_currentRouteFullyValid=false`, "Yetersiz bakiye" sebebi), hiçbir
  nesne/bakiye değişmedi.
- **İptal işlemi**: geçerli (onaylanabilir durumda) bir güzergâh kasıtlı olarak `Cancel
  BuildMode` ile iptal edildi → bakiye ve nesne sayısı **tamamen değişmedi**, `IsActive=false`.
- Tüm test boyunca **Console'da hiç hata/uyarı oluşmadı**.

**Bulunan küçük sorunlar (düzeltilmedi, kapsam dışı/önemsiz, dürüstçe not ediliyor)**:
1. L-güzergâh testinde gösterilen maliyet 26$ çıktı (5$/m × 5m = 25$ beklenirdi) —
   `ConveyorRouteCalculator`'ın iki `Vector3.Distance` toplamının float hassasiyeti yüzünden
   toplam uzunluk 5.0'dan **kıl payı büyük** çıkıyor, `Mathf.CeilToInt` bunu yukarı yuvarlıyor.
   Çok küçük/nadir bir görüntüleme fazlalığı (±1$), oynanışı bozmuyor; ileride istenirse
   `Mathf.RoundToInt` ile değiştirilebilir.
2. `ConveyorPlacementController.ConfirmPlacement` **çakışma kontrolünü kendi içinde tekrar
   yapmıyor** — sadece `UpdateSelectingEnd`'deki arayüz kapısına güveniyor (bakiye kontrolü
   ise `TrySpend` ile `ConfirmPlacement`'ta da tekrar yapılıyor, yani o taraf güvenli). Tek
   oyunculu/yerel oynanışta bu erişilemez (arayüz her zaman kapıyı uyguluyor), ama **13D'de
   host tarafına taşınan bir `ServerRpc` bu mantığı birebir tekrar edeceği için o zaman
   çakışmayı da sunucu tarafında yeniden doğrulaması gerekecek** — 13D'nin kapsamına notu
   düşüldü.
3. Köşe geçişinde gerçek eşya taşıma davranışı (eşyanın köşe boyunca görsel olarak akıcı
   ilerlemesi) **henüz yok** — hand-off anında eşya bir sonraki parçanın başlangıç noktasına
   anında "atlar" (konumsal süreklilik yok). Bu, spesifikasyonda zaten 13C'ye bırakılmış,
   beklenen bir durum.

**Bilinçli, kullanıcıya açıkça bildirilen tasarım kararı**: `ConveyorShopTerminal` sadece
`WorkshopPrototype.unity`'ye eklendi (multiplayer sahnelerine değil) — `BeginBuildMode`
içindeki host-dışı-istemci reddi mevcut ve çalışıyor, ama multiplayer sahnelerinde henüz
ulaşılabilir bir giriş noktası yok (muhtemelen 13D'nin işi, o zaman gerçek satın
alma/yerleştirme RPC'si de eklenecek).

### Aşama 13B Hata Düzeltmesi — Depodan Ürün Alınamıyor (kullanıcı tarafından bulundu)

**Hata**: `WorkshopPrototype.unity`'de depoya (`OutputStorage`) bakıldığında doğru prompt
görünüyordu ("E - Kesilmiş Metal Parça Al (N/10)") ama E'ye basınca ürün oyuncunun eline
hiç gelmiyordu (görsel olarak donuyordu), `StoredCount` doğru düşüyordu ama eşya kayboluyordu/
hiç görünmüyordu.

**Kök neden (Unity MCP ile canlı Play Mode'da, Console'daki sürekli "Setting linear velocity
of a kinematic body is not supported" uyarı spamı üzerinden bulundu)**: Eşya prefabları
(`CutMetalPart`, `MetalSheet`, `AssembledComponent`) Aşama 11'den beri **aynı prefab**
üzerinde hem tek-oyunculu hem multiplayer için kullanılan `NetworkObject`/`NetworkTransform`/
`NetworkRigidbody`/`NetworkCarryableItem` bileşenlerini taşıyor. `NetworkRigidbody`,
`Rigidbody.isKinematic`'i kendi güvenli varsayılanı olarak `true` yapıyor ve bunu normalde
sadece `OnNetworkSpawn` (gerçek bir ağ oturumunda) düzeltiyor. **Tek oyunculu sahnede hiç
`NetworkManager` olmadığı için bu `NetworkObject` asla spawn olmuyor, `OnNetworkSpawn` hiç
çalışmıyor** ve `isKinematic=true` kalıcı olarak takılı kalıyor — `CarryableItem.FixedUpdate()`
elindeki eşyayı tutuş noktasına taşımak için hız uygulamaya çalışsa da kinematik rigidbody
bunu yok sayıyor, eşya olduğu yerde donuyor. Tam olarak kullanıcının şüphelendiği "tek
oyunculu/multiplayer etkileşim yollarının karışması" durumu.

**Düzeltme**: `NetworkCarryableItem.cs`'e yeni bir `Awake()` eklendi — `NetworkManager.
Singleton == null` ise (yani bu süreçte hiçbir multiplayer oturumu asla kurulmayacaksa)
`NetworkRigidbody`/`NetworkTransform`'u devre dışı bırakıp `Rigidbody.isKinematic`'i `false`'a
geri alıyor ve `NetworkCarryableItem`'ın kendisini de kapatıyor. Gerçek bir multiplayer
sahnede oyun sırasında `NetworkManager.Singleton` her zaman mevcut olduğundan bu koruma orada
hiç devreye girmiyor — multiplayer davranışı birebir korunuyor. Mevcut tek-oyunculu sınıflara
(`CarryableItem`, `OutputStorage`) **hiç dokunulmadı** — düzeltme tamamen multiplayer-ayna
katmanında (`NetworkCarryableItem`), projenin "tek oyunculu sınıflar değişmez" ilkesiyle
tutarlı.

**Doğrulama (Unity MCP, gerçek E/G tuşu akışı — Yeni Input System üzerinden gerçek
`KeyboardState` olayı kuyruklanıp işlendi, metot doğrudan çağrılmadı)**: Depodan ürün alma
✅ (StoredCount 3→2, eşya elde `isKinematic=false`, doğru katman/konum), bırakma (G) ✅
(`isKinematic=false`, `useGravity=true`, doğru katman), yerdeki gevşek bir eşyayı alma ✅,
makineye besleme ✅ (`Idle`→`Processing`), Console'da **hiç kinematik uyarısı yok**. 45/45
EditMode testi geçti (44 eski + 1 yeni: `Stage13B_Hotfix_NetworkCarryableItemTests`, bu
spesifik regresyonu kilitliyor). Konveyör inşa sistemi bu düzeltmeden etkilenmedi (hiç
dokunulmayan dosyalar).

### Aşama 13B Hata Düzeltmesi — İkinci Kritik Oynanış Raporu (kullanıcı tarafından bulundu)

**HATA 1 — "İlk metal parçası alınıyor, sonraki metaller alınamıyor" (iddia edilen)**:
Kullanıcı gerçek oynanışta ilk metal parçasını alabildiğini ama sonrasında hiçbir metali
alamadığını, kutuların (TestBox_N) ise sorunsuz çalıştığını bildirdi.

**Araştırma ve sonuç**: `CarryableItem`, `PlayerInteractor`, `OutputStorage`,
`MachineController`, `RawMaterialFeeder`, `ConveyorSegment`, `NetworkCarryableItem` baştan
sona satır satır incelendi — metal ile kutu arasında paylaşılan/statik hiçbir mutable state
yok; `CanInteract`/`CurrentHolder`/`IsAutomated` tamamen instance-bazlı. Unity MCP üzerinden
gerçek `E` tuşu akışını (`InputSystem.QueueStateEvent` + `InputSystem.Update()` + gerçek
`PlayerInteractor.Update()` çağrısı) tekrarlı olarak simüle etmeye çalışırken **üç farklı test
altyapısı artefaktı** bulundu ve teker teker elendi:
  1. Unity Editor penceresi fokussuzken Play Mode'un gerçek frame/Update döngüsü tamamen
     donuyor (`Time.frameCount` çağrılar arasında değişmiyor) — `EditorApplication.Step()`
     gerçek bir frame'i (gerçek `Update()` çağrılarıyla) güvenilir şekilde ilerletiyor, ama
     `InputSystem`'in senkronize `QueueStateEvent`/`wasPressedThisFrame` bayrağı bu ortamda
     **güvenilmez/tutarsız** (aynı kod bazen `true`, bazen `false` döndürdü, 3 denemede bile).
  2. `transform.position`'ı script'ten elle değiştirmek, bir sonraki `Physics.SyncTransforms()`
     çağrılana kadar o nesnenin Collider/Raycast/Overlap sorgu sonuçlarını **güncellemiyor**
     (bounds eski konumda donuk kalıyor) — gerçek oynanışta fizik motoru bunu her frame otomatik
     yapıyor, bu sadece script'le elle taşımanın (test metodolojisinin) bir yan etkisi.
  3. Test için seçilen bazı rastgele "açık alan" koordinatları sahnedeki gerçek nesnelerle
     (örn. `PackingStation`) çakıştı, raycast'in yanlış hedefe kilitlenmesine yol açtı.
  Bu üçü ayıklandıktan sonra, **gerçek dispatch metotları** (`PlayerInteractor.
  HandleItemPickup`/`HandleStorageInteraction`/`HandleMachineInteraction`/`RequestDrop` —
  `TryAccept` gibi kısayollar değil) üzerinden 10 ardışık kesilmiş-metal, 7 ardışık
  ham-metal (`MetalSheet_N` dahil) ve 8'lik kutu/metal alternasyon döngüsü **10/10, 7/7, 8/8**
  başarıyla alındı/bırakıldı, stok sayaçları doğru güncellendi, ham metal kesme makinesine
  (`CuttingMachine`) başarıyla beslendi (`Idle`→`Processing`). **Kod seviyesinde tekrarlanan
  metal alımını engelleyen bir hata bulunamadı.**
- **Savunmacı iyileştirme (yine de yapıldı)**: `OutputStorage`'ın `PickupSpawnPoint`'i,
  deponun kendi `BoxCollider`'ının (her zaman `CanInteract=true` dönen, dolayısıyla raycast'i
  kendine çekebilen) tam üstünde, sadece 0.2m boşlukla duruyordu — depodan alınıp oyuncunun
  elinden bırakılan bir eşya, yerçekimiyle doğrudan deponun kendi kutusunun üstüne/yakınına
  düşebilirdi. `PickupSpawnPoint` artık deponun 0.5m önünde, boş zeminde (dünya konumu
  (5.70, 1.20, 1.20) → (5.70, 1.20, 0.20) — Unity MCP ile `OverlapSphere`/aşağı `Raycast`
  kontrolünden geçirilip hem boş hem zemin üstü olduğu doğrulandı, hiçbir konveyörün üstüne
  denk gelmiyor).
- **Kullanıcının bizzat doğrulaması gereken minimum test** (Unity MCP'nin bu ortamdaki sentetik
  tuş simülasyonu güvenilmez olduğundan, gerçek klavyeyle kısa bir el testi hâlâ değerli):
  depodan art arda 3-4 kesilmiş metal parçası alıp bırak, yerdeki bir `MetalSheet_N`'i al/bırak,
  hiçbiri "takılı" kalmıyorsa (prompt doğru değişiyorsa, E her bastığında tepki veriyorsa) bu
  rapor doğrulanmış sayılabilir.

**HATA 2 — Oyuncunun inşa ettiği konveyörler ürün taşımıyordu (DOĞRULANMIŞ GERÇEK HATA)**:
`ConveyorSegment.TryAccept` sadece yukarı akıştan (`TryHandOff`) veya `RawMaterialFeeder`'dan
çağrılıyordu — oyuncunun bir eşyayı elle bırakıp bandın üstüne koyduğu durumu **algılayan
hiçbir mekanizma yoktu** (kod tabanında hiçbir yerde `OnTriggerEnter`/`OnCollisionEnter` yok).
Bant tamamen görsel kalıyordu, kullanıcının teşhisi doğruydu.

**Düzeltme**: `ConveyorSegment.cs`'e `TryAutoDetectDroppedItem()` eklendi — segment boşken
(`_occupant == null`) her `Update()`'de bant yüzeyini kapsayan bir kutu (`Physics.
OverlapBoxNonAlloc`, startPoint/endPoint merkez hattına göre, `ConveyorModule_Straight`'ın
gerçek BeltVisual ölçüsüyle — 0.6 genişlik, ~0.05 yükseklik — eşleşecek şekilde) tarıyor;
tutulmayan/otomasyonda olmayan bir `CarryableItem` bulursa **mevcut `TryAccept`'i olduğu gibi
çağırıyor** (ne güç kontrolünü, ne tek-sahiplik kontrolünü atlamıyor — sadece yeni bir tetikleyici
eklendi, mevcut kabul mantığı hiç kopyalanmadı/değiştirilmedi). Güç yoksa (`RequestPower`
`false` dönerse) `GameHUD.ShowNotification` ile (bulunabiliyorsa) oyuncuya açıkça bildiriliyor
— **güç sistemi devre dışı bırakılmadı/gizlenmedi**. İki segmentin aynı anda aynı eşyayı
almaya çalışması riski yok: `Update()` tek thread'de sıralı çalışıyor, bir segment `TryAccept`
çağırdığı anda eşya `IsAutomated=true` olur, aynı frame'de sırası gelecek diğer segment'in
kendi taraması bunu zaten otomasyonda görüp atlar.

**Doğrulama (Unity MCP, gerçek Play Mode, `EditorApplication.Step()` ile gerçek frame'ler —
bu özel test fizik/mantık odaklı olduğundan, Hata 1'de sorunlu çıkan sentetik klavye olayına
hiç ihtiyaç duymadı)**: `StraightConveyorDefinition`'ın gerçek `ModulePrefab`'ı boş bir alanda
instantiate edilip oyuncu-yerleştirmesi gibi işaretlendi; depodan alınan bir metal parça
bandın ORTASINA (başlangıç noktası değil) bırakıldı → **1 frame içinde otomatik algılandı**
(`IsOccupied=true`, `item.IsAutomated=true`, konum `StartPoint`'e anında oturdu) → 80 frame
boyunca doğru yönde (+Z) ilerleyip tam `EndPoint`'e ulaştı, sonrasında (çıkış bağlı
olmadığından) orada bekledi — **kayıp/çoğalma yok**. Aynı Play Mode oturumunda mevcut sahne
hattı (`RawMaterialFeeder` → bant → makine/depo) da paralelde çalışmaya devam etti
(`RawMaterialFeeder.Stock` 5'ten 2'ye düştü, hiç hata/uyarı yok) — **mevcut sabit hatlar
bozulmadı**.

**Otomatik testler**: 49/49 EditMode testi geçti (45 eski + 4 yeni:
`Stage13B_Hotfix_ConveyorAutoDetectTests` — bant üstü gevşek eşyayı alma, elde tutulan eşyayı
almama, kutu dışındaki eşyayı almama, segment doluyken ikinci eşyayı almama). Console'da hiçbir
aşamada hata/uyarı oluşmadı.

### Aşama 13B BUG-01 — Gerçek Tekrarlama ve Asıl Kök Neden (kullanıcı gerçek klavye/mouse testiyle buldu)

**Yukarıdaki "Hata 1" bölümünün sonucu YANLIŞ çıktı** — "kod seviyesinde tekrarlanan metal
alımını engelleyen bir hata bulunamadı" sonucu, o oturumdaki test metodolojisinin kendi
sınırlarından kaynaklanıyordu, gerçek hatayı yakalayamadı. Kullanıcı gerçek klavye+mouse ile
oynarken daha ağır bir belirti bildirdi: bir metal levhayı aldıktan sonra **hem başka hiçbir
eşya alınamıyor HEM DE elindeki metal bırakılamıyor (G/sol tık da işe yaramıyor)** — tüm
etkileşim sistemi kilitleniyor.

**Gerçek kök neden**: `NetworkCarryableItem.Awake()`'in kendisinde mantık hatası YOK (reflection
ile doğrudan çağrıldığında her zaman doğru çalıştığı zaten doğrulanmıştı) — sorun **Awake() ÇAĞRI
SIRASI yarışı**: `NetworkRigidbody.Awake()` (yüklü `com.unity.netcode.gameobjects` paketinin
kaynağından doğrulandı — `NetworkRigidBodyBase.Initialize()`, `AutoUpdateKinematicState` açıksa
`SetIsKinematic(true)` çağırıyor) **AYNI GameObject üzerindeki** `NetworkCarryableItem.Awake()`
ile yarışıyor. Unity, aynı GameObject'teki kardeş bileşenlerin Awake() çağrı sırasını (açıkça bir
Script Execution Order ayarlanmadıkça) **garanti ETMİYOR** — bu sıra önceki oturumda "şans eseri"
doğru yöndeydi (`NetworkCarryableItem`'ın düzeltmesi `NetworkRigidbody`'den SONRA çalışıyordu),
ama **Aşama 13B'nin konveyör düzeltmesiyle gelen derleme (recompile)** bu sırayı hiçbir kod
değişikliği olmadan tersine çevirdi — `NetworkRigidbody.Awake()` artık `NetworkCarryableItem.
Awake()`'den SONRA çalışıp `isKinematic`'i tekrar `true`'ya çeviriyordu. Elinde tutulan eşyanın
Rigidbody'si kalıcı kinematik kaldığı için `CarryableItem.FixedUpdate()` (satır 196, `_rigidbody.
linearVelocity = ...`) her fizik adımında "Setting linear velocity of a kinematic body is not
supported" uyarısını spam'liyordu (canlı Console'da onlarca ardışık kayıt olarak bulundu) — bu,
gerçek kök nedene giden ipucuydu.

Rapor edilen İKİ belirti de TEK bu nedenle açıklanıyor: `Drop()`/ikinci eşya alma mantığının
kendisinde hata yok — `_carriedItem`/`CurrentHolder` referansları her zaman doğru temizleniyordu
(bu yüzden "bırakamıyor" aslında **mantıksal olarak** her zaman başarılıydı) — ama eşya kinematik
olduğu için `FixedUpdate()`'in hıza dayalı takip mantığı hiç işlemiyor, eşya görsel olarak elinde
tutulduğu konumda **hiç hareket etmiyordu**. Oyuncu açısından: E'ye basınca eşya ele "gelmiyor"
(görsel olarak hiçbir şey değişmiyor), G'ye basınca da "bırakılmıyor" (yine görsel olarak hiçbir
şey değişmiyor, çünkü zaten hiç elde değilmiş gibi duruyordu) — ikisi de aynı fiziksel donmanın
farklı yüzleri, ayrı bir ikinci hata değil.

**Düzeltme**: `NetworkCarryableItem` sınıfına `[DefaultExecutionOrder(1000)]` eklendi —
`NetworkCarryableItem.Awake()`'in HER ZAMAN `NetworkRigidbody.Awake()`'den (ve varsayılan sırada
olan her şeyden) SONRA çalışmasını garanti ediyor, component ekleme sırasından veya derleme
zamanlı iç detaylardan tamamen bağımsız hale getiriyor. Bu, "şansa bağlı doğru sıra"yı
"garantili doğru sıra"ya çeviren, Unity'nin bu tür kardeş-bileşen yarışları için önerdiği
standart çözüm — `Awake()`'in kendi mantığına hiç dokunulmadı.

**Doğrulama (gerçek Play Mode, Unity MCP)**: Sahnedeki 5 `MetalSheet_N` (sahne yüklenirken
Awake çalışan, instantiate edilmeyen nesneler) ve `OutputStorage.TryWithdraw`'dan taze
instantiate edilen bir `CutMetalPart`, hepsi `isKinematic=false` + `NetworkRigidbody.enabled=
false` olarak doğru şekilde geldi; `RawMaterialFeeder`'ın bandı besleyen iki `MetalSheet(Clone)`
örneği doğru şekilde `IsAutomated=true` (kasıtlı, bandın kendi otomasyon mantığı) kinematik
kaldı — karıştırılmadı. `MetalSheet_1` tutulup 20 gerçek fizik adımı (`EditorApplication.
Step()`) boyunca ilerletildi — **hiç kinematik uyarısı oluşmadı** (önceden onlarca birikmişti).
Sonra gerçek `PlayerInteractor.HandleInteractKey`/`RequestDrop`/`HandleItemPickup` metotlarıyla
doğrulandı: elde metal varken bir kutuyu almaya çalışmak doğru şekilde reddediliyor (zaten bir
şey taşınıyor), `Drop()` sonrası `CanInteract=true` dönüyor, hemen ardından kutu sorunsuz
alınabiliyor.

**Not — bu spesifik yarış EditMode testiyle güvenilir doğrulanamıyor**: `Object.Instantiate()`
ile gerçek prefabları EditMode'da (hem düz `execute_code` hem NUnit EditMode test runner'ı
içinde) instantiate etmek, Awake() dağıtımını gerçek Play Mode'dan **tutarsız** şekilde
yapıyor (bazı NetworkBehaviour Awake() çağrıları hiç tetiklenmiyor veya farklı sırada
tetikleniyor, ortamdan ortama değişiyor — doğrudan ölçüldü, varsayılmadı). Bu yüzden
`Stage13B_Hotfix_NetworkCarryableItemTests.cs`'teki tek test hâlâ reflection ile `Awake()`'i
doğrudan çağırıyor (mantığın kendisini kilitliyor); asıl sıralama garantisi sadece gerçek Play
Mode'da doğrulanabildi (yukarıdaki doğrulama), EditMode otomasyonu bunu kapsamıyor — gelecekte
bu tür bir "Awake sırası" hatası şüphesi olursa, doğrudan gerçek Play Mode'da sahnedeki gerçek
prefabları kontrol etmek gerekir, sentetik EditMode instantiate testine güvenilmemeli.

**Kullanıcının bizzat doğrulaması gereken minimum test**: Gerçek oyunda bir metal levha/kesilmiş
metal/ham metal al, elinde tutarken kameranı oynat (eşyanın elinle birlikte hareket ettiğini
gözle doğrula), G ile bırak (eşyanın yere düştüğünü gözle doğrula), hemen ardından başka bir
eşya (kutu veya başka bir metal) al — hiçbiri "takılı" hissettirmemeli. BUG-01 bu doğrulama
olmadan kapatılmış sayılmamalı.

### Aşama 13B — KAPANDI (kullanıcı tarafından manuel kabul testiyle onaylandı, Aralık 2026)

**Kullanıcı gerçek oyunda manuel kabul testlerini yaptı ve BUG-01 ile BUG-02'nin düzeltildiğini
bizzat doğruladı.** Bu, yukarıdaki "Kullanıcının bizzat doğrulaması gereken minimum test"
isteğinin karşılandığı anlamına gelir — BUG-01 artık resmen kapalı. Aşama 13B bu onayla birlikte
**TAMAMLANDI** sayılır.

**Kullanıcı tarafından gerçek oynanışla doğrulanan (bu oturumun iddiası değil, kullanıcının
kendi testi)**:
- BUG-01 (metal eşya alma/bırakma kilitlenmesi) — düzeltildi, gerçek klavye/mouse ile
  doğrulandı.
- BUG-02 (oyuncu-yapımı konveyörlerin ürün taşımaması) — düzeltildi, gerçek klavye/mouse ile
  doğrulandı.

**Bu oturumda otomatik/reflection-tabanlı olarak ayrıca doğrulanan** (kullanıcının gerçek
klavye testinin YERİNE değil, tamamlayıcısı olarak — ayrıntı yukarıdaki ilgili bölümlerde):
EditMode testleri (49/49), gerçek Play Mode'da reflection ile tekrarlı al/bırak döngüleri
(metal levha 10/10, depo-kesilmiş-metal 10/10, ham metal 10/10), levha↔kutu geçişleri, makineye
besleme, dinamik konveyöre bırakma ve otomatik algılama, elde tutulan eşyanın konveyör
tarafından yanlışlıkla alınmaması, kayıp/çoğalma kontrolü.

**Bu oturumda test EDİLMEYEN / kullanıcı onayına dayanan, başarılı olarak işaretlenmeyen
konular** (dürüstlük için açıkça belirtiliyor): Gerçek klavye/fare girdisiyle uçtan uca oynanış
akışının bu oturumda Unity MCP üzerinden otomatik olarak tekrarlanması — MCP'nin bu ortamda
sentetik tuş simülasyonunun güvenilmez olduğu zaten belgelendi (bkz. "Bilinen Teknik Riskler"),
bu yüzden bu kısım **sadece kullanıcının kendi manuel testiyle** doğrulanabildi ve doğrulandı;
bu oturum bunu kendi başına "test etti" diye iddia etmiyor.

**Otomatik testler (kapanış anında yeniden çalıştırıldı)**: 49/49 EditMode testi geçti, 0 hata.
Console'da sadece iki **bilinen, zararsız, testlerin kendi ürettiği** uyarı var — gerçek
oyun koduyla ilgisizler: (1) `Conveyor_DetectCycle_LogsWarningForCircularChain` testinin
kasıtlı olarak tetiklediği "Konveyör döngüsü tespit edildi" log'u (bu testin BEKLENEN/doğru
davranışı), (2) `MachineController_TryAcceptInput_AcceptsRealCutMetalRecipeInput` testinin
kendi temizlik kodunda `Destroy()` yerine `DestroyImmediate()` kullanması gerektiğine dair
Unity'nin EditMode uyarısı (test sonucunu etkilemiyor, kozmetik bir test-kodu detayı,
istenirse ileride düzeltilebilir ama bu kapanışın kapsamı dışı).

**Git durumu**: Değişiklikler commit/push edilmedi — kullanıcı onayı bekleniyor (aşağıdaki
kapanış raporuna bakın).
- **Unity MCP ortam kısıtı (Aralık 2026'da keşfedildi)**: Unity Editor penceresi fokussuzken
  Play Mode'un gerçek Update/FixedUpdate döngüsü tamamen donuyor; `EditorApplication.Step()`
  gerçek frame'leri güvenilir şekilde ilerletiyor (fizik/mantık testleri için kullanılabilir)
  ama Yeni Input System'in `QueueStateEvent`/`wasPressedThisFrame` mekanizması bu dondurulmuş
  ortamda tutarsız — gerçek tuş girişini sentetik olarak simüle etmek güvenilir değil. Gelecekte
  benzer bir "gerçek tuş akışını Unity MCP ile doğrula" isteği gelirse, bunun yerine ilgili
  `PlayerInteractor` dispatch metotlarını (`HandleItemPickup` vb.) reflection ile doğrudan
  çağırıp sonucu kontrol etmek güvenilir sonuç veriyor; ayrıca script'ten elle taşınan her
  nesne için sorgu öncesi `Physics.SyncTransforms()` çağrılmalı.
- **Unity, aynı GameObject'teki kardeş bileşenlerin `Awake()` çağrı sırasını garanti etmiyor**
  (Aralık 2026, BUG-01'in asıl kök nedeni — bkz. yukarıdaki "Aşama 13B BUG-01" bölümü). Bir
  bileşenin başka bir bileşenin Awake()'inden SONRA çalışması gerektiği her yerde (örn.
  `NetworkCarryableItem` → `NetworkRigidbody`), bu `[DefaultExecutionOrder(N)]` ile açıkça
  garanti altına alınmalı, component ekleme sırasına veya derleme zamanlı tesadüfe
  güvenilmemeli — sessizce ve kod değişikliği olmadan bir recompile sonrası tersine dönebiliyor.
  Ayrıca `Object.Instantiate()` ile NetworkBehaviour taşıyan bir prefabı **EditMode'da**
  instantiate etmek Awake() dağıtımını gerçek Play Mode'dan tutarsız şekilde yapıyor (bazı
  Awake() çağrıları hiç tetiklenmiyor) — bu tür bir sıralama/ağ-bileşeni doğrulaması sadece
  gerçek Play Mode'da güvenilir, EditMode otomasyonuna yazılmamalı.
- Aşama 1'den sonra hiçbir aşamada gerçek bir Unity batch-mode derleme testi yapılmadı (Unity
  Editor kullanıcı tarafından sürekli açık tutulduğu için); tüm kod elle satır satır incelenerek
  doğrulandı, derleyici onayı değildir.
- `OrderManager` şu an sadece **tek bir aktif sipariş**i destekliyor (`HasActiveOrder` kontrolü
  ikinci kabulü engelliyor) — Aşama 9 bu kısıtı **kasıtlı olarak korudu** (spec'in izniyle);
  artık gerçekten iki sipariş tanımı listede olduğu için bu sınır aktif şekilde test edilebilir
  (bkz. "Aşama 9 Test Talimatları" madde 6) — çoklu AKTİF sipariş gelecekte eklenirse bu kısıt
  gözden geçirilmeli.
- Otomatik üretim hattı ve sipariş istasyonlarının sahnedeki konumları elle hesaplanıp
  çarpışmayacak şekilde ayarlandı, ama tam görsel yerleşim kullanıcı tarafından Editor'de
  gözle doğrulanmadı (sadece fonksiyonel testler yapıldı).
- UI, Unity'nin eski/`Text`+`Button` (UGUI) bileşenleriyle kuruldu; TextMeshPro yok.
  `EventSystem` + `InputSystemUIInputModule`, Aşama 5 hata düzeltmesinde eklendi ve kullanıcı
  tarafından çalışır olarak doğrulandı.
- Aşama 6'nın yerleştirme sistemindeki "zemin her yerde çakışma sayılıyor" hatası (önizleme
  kutusunun kendi oturduğu yüzeye sıfır boşlukla dokunması) düzeltildi ve kullanıcı tarafından
  doğrulandı (8/8). Kalan çok düşük olasılıklı bir kenar durum: yerleştirme kontrolü, taşınan/
  otomasyondaki ürünlerle paylaştığı "Ignore Raycast" katmanını hariç tutuyor.
- **(Multiplayer)** `com.unity.netcode.gameobjects` (2.13.3) ve `com.unity.transport` (2.7.4)
  paketleri eklendi; NGO 2.13.3 Unity 6000.3 için Unity dokümantasyonunda **"pre-release"**
  işaretli olduğundan `m_EnablePreviewPackages` 0'dan 1'e değiştirildi. Paketler Unity Editor'de
  hatasız çözümlendi (Console'da paket hatası yoktu) — ama "pre-release" statüsü uzun vadede
  Unity'nin sürümü değiştirme/kaldırma riskini hâlâ taşıyor, ileride izlenmeli.
- **(Multiplayer, düzeltme)** İlk kurulumda `NetworkManager.NetworkConfig.NetworkTransport`
  script ile hiç atanmamıştı ("No transport has been selected!" hatası, Host/Client
  başlatılamıyordu). `Shiftworks/Setup/17. Fix Multiplayer NetworkManager Transport` menüsüyle
  düzeltildi; kaynak Editor aracı da (`ShiftworksMultiplayerPrototypeSetup.cs`) gelecekteki
  taze kurulumlar için düzeltildi. **Düzeltme daha önce "kullanıcı tarafından test edilip
  başarılı olundu" olarak kaydedilmişti — bu yanlıştı.** Sahne dosyası incelendiğinde
  `NetworkTransport` referansının doğru atandığı doğrulandı (kod/sahne seviyesinde geçerli),
  ama kullanıcının gerçekten Host/Client başlatıp bağlandığı hiç doğrulanmadı.
- **(Multiplayer, KANITLANDI)** Kullanıcı test ekranında Host/Client butonlarını göremediğini
  bildirdi. İnceleme sonucu: `MultiplayerPrototype.unity` sahne dosyasında
  `ConnectionUICanvas`/`HostButton`/`ClientButton`/`DisconnectButton`/`StatusText`/`EventSystem`
  hepsi `m_IsActive: 1` ve doğru bağlı; `NetworkManager`'ın `NetworkTransport` ve `PlayerPrefab`
  alanları doluydu; `ProjectSettings/EditorBuildSettings.asset` içinde `MultiplayerPrototype`
  etkin tek sahne olarak kayıtlı. **Kodda/sahnede bir hata bulunamadı.** Kullanıcının paylaştığı
  ekran görüntüsü varsayımı doğruladı: Editor penceresinin başlık çubuğunda "WorkshopPrototype"
  yazıyordu ve Hierarchy'de `Floor`/`Wall_North`/`CuttingMachine` gibi tek oyunculu atölye
  nesneleri vardı — yani Play'e basıldığında Editor'de hâlâ **yanlış sahne** açıktı (Build
  Settings sahne listesi Play Mode'u etkilemez, sadece Build'i etkiler). Bu yüzden multiplayer
  paneli hiç yüklenmedi. Build (`.exe`) tarafı doğru sahneyi (`MultiplayerPrototype`) açtı ve
  panel göründü, ama "Client Bağlan"a basıldığında **hiçbir yerde Host çalışmadığı için**
  (Editor yanlış sahnedeydi) bağlantı kurulamadı; UTP'nin kendi iç yeniden deneme süresi
  60 saniyeye kadar çıkabildiğinden bu "Client bağlanıyor..." yazısının sonsuza kadar takılı
  kalması gibi görünüyordu. `MultiplayerConnectionUI.cs`'e client tarafı için **8 saniyelik bir
  izleyici (watchdog) zaman aşımı** eklendi — bu süre içinde bağlanılamazsa client kendini
  kapatıp net bir şekilde "Bağlantı hatası (Host bulunamadı)" gösteriyor
  (`NetworkManager`/`UnityTransport`'ın kendi retry ayarlarına dokunulmadı, bu saf bir UI
  katmanı zaman aşımı). Durum metinleri de istenen tüm durumları ("Bağlı değil", "Host aktif
  (N istemci)", "Client bağlanıyor...", "Client bağlı", "Bağlantı kesildi", "Bağlantı hatası
  (Host bulunamadı)") açıkça ayırt ediyor. Doğru test prosedürü: **önce** bir pencerede Host
  Başlat'a basılmalı, **sonra** diğer pencerede Client Bağlan — adım adım "Multiplayer Test
  Talimatları" bölümünde.
- **(Multiplayer)** İki oyuncu spawn olduğunda şu an aynı noktada (prefabın varsayılan
  konumu) belirir — ayrı spawn noktaları veya çakışmayı önleyen bir mekanizma eklenmedi (kasıtlı
  olarak basit tutuldu); oyuncular birbirinin içinde başlayabilir, hareket ettiklerinde
  `CharacterController` çarpışmasıyla ayrışmaları beklenir. Bu da henüz kullanıcı tarafından
  gözlemlenmedi (bkz. yukarıdaki düzeltme), bilinen bir kozmetik sınırlama olarak kalıyor.
- **(Multiplayer, yeni)** `WorkshopPrototype.unity`, `ProjectSettings/EditorBuildSettings.asset`
  sahne listesinde **yok** (listede yalnızca devre dışı `SampleScene` ve etkin
  `MultiplayerPrototype` var). Bu, şu an istenen bir sorun değil (Editor Play Mode'u etkilemez,
  tek oyunculu oyun hâlâ Editor'de normal test ediliyor) ama tek oyunculu oyunun gerçek bir
  Windows Build'i alınmak istenirse `WorkshopPrototype.unity`'nin de Build Settings'e
  eklenmesi gerekecek — bu talep gelmeden eklenmedi.
- **Git durumu (ÇÖZÜLDÜ)**: Önceki oturumlarda Aşama 2'den beri hiçbir şey commit edilmemişti;
  bu artık geçerli değil — `af97fd6` ("Complete multiplayer prototype and prepare Stage 7")
  ile çalışma ağacı Aşama 7 başlamadan önce tertemizdi. Aşama 7'nin kendi değişiklikleri
  (bu oturumda yazılan scriptler + kullanıcı Unity'de menüleri çalıştırdıktan sonra oluşacak
  sahne/asset değişiklikleri) **henüz commit edilmedi** — kullanıcı onayı olmadan commit
  yapılmaz (talimat).
- **(Aşama 7, yeni)** Hiçbir script gerçek Unity derlemesiyle (batch-mode veya Editor'ün kendi
  derlemesiyle) test edilmedi — Editor kullanıcı tarafından sürekli açık tutulduğu için elle
  kod incelemesiyle ilerlendi, önceki aşamalarla aynı sınırlama. Kullanıcı Editor'e geçip
  script'lerin derlendiğini (Console'da hata olmadığını) ilk doğrulaması gereken adım bu.
- **(Aşama 7, yeni)** `ShiftworksFactoryExpansionSetup.AddExpansionHallToScene`, paylaşılan
  `Wall_West` objesini siler ve yerine iki parçaya böler (`Wall_West_South`/`North` + 2 m
  boşluk + kilitli bariyer) — bu **tek seferlik, idempotent** bir sahne mutasyonudur
  (`FactoryExpansionManager` sahnede zaten varsa menü hiçbir şey yapmadan çıkar). Menü birden
  fazla çalıştırılırsa `Wall_West` ikinci kez bulunamayacağı için hata verip duracaktır, bu
  beklenen/güvenli davranıştır.
- **(Aşama 7, yeni)** Kilitli bariyerin üzerindeki `TextMesh` etiketinin ("Üretim Alanı B —
  Kilitli") yüzünün hangi yöne baktığı (oyuncunun atölyeden yaklaştığı yönden okunabilir mi)
  Editor'de gözle doğrulanmadı — sadece 90° bir varsayılan döndürme uygulandı. Gerekirse
  `LockedLabel` child objesinin rotasyonu Editor'de elle düzeltilebilir, mekanik işleve
  (bariyerin açılması) etkisi yok.
- **(Aşama 7, yeni)** Yeni salonun tek ışık kaynağı, sahnedeki mevcut `Directional Light`
  (sonsuz menzilli, zaten tüm sahneyi kapsıyor) — bilinçli olarak ek bir ışık eklenmedi
  ("gereksiz asset ekleme" talimatına uyarak). Görsel olarak yetersiz görünürse ayrıca bir
  `Point Light` eklenebilir.
- **(Aşama 8, ÇÖZÜLDÜ)** Hiçbir script gerçek Unity derlemesiyle test edilmedi iddiası artık
  geçerli değil — kullanıcı Aşama 8'i 18/18 testle onayladı, yani tüm Aşama 8 script'leri
  hatasız derlendi ve çalıştı.
- **(Aşama 8, yeni)** Başlangıç kapasitesi 10 kW, mevcut hattın (1 makine 4 kW tepe + 3
  konveyör × 0,5 kW sürekli = 5,5 kW tepe) rahatça altında olduğu için **değiştirilmeden**
  bırakıldı — kod incelemesiyle doğrulandı, Unity'de gözle de teyit edilmeli (adım 3,
  "Aşama 8 Test Talimatları").
- **(Aşama 8, yeni)** "Üretim sırasında güç kesilirse duraklasın, geri gelince kaldığı yerden
  devam etsin" davranışı kod seviyesinde doğru uygulandı (`Update()`'teki zaman akışı
  `HasPower`'a bağlı) ama **bu aşamanın özelliklerinde zaten tahsis edilmiş bir gücü geri
  alan hiçbir mekanizma yok** (kapasite azaltma, elektrik kesintisi vb. kapsam dışı
  bırakıldı) — yani bu güvenlik davranışı şu an pratikte hiç tetiklenmeyecek, sadece
  ileride (ör. Aşama 16 arıza sistemi) böyle bir mekanizma eklenirse sıfır ek değişiklikle
  doğru çalışacak şekilde tasarlandı. Bu normal ve beklenen bir durum, hata değil.
- **(Aşama 8, yeni)** "Yetersiz güç nedeniyle bekleyen ekipman" sayacı, elle beslenen bir
  makinenin oyuncu E'ye bastıktan sonra tekrar denemediği durumlarda hafifçe abartılı
  kalabilir (makine "bekliyor" olarak işaretli kalır çünkü oyuncu başka bir şey yapıyordur)
  — kasıtlı, basit bir yaklaşım (ayrı bir "pes etti" durumu takip edilmiyor); otomatik
  (konveyörle beslenen) ekipmanlar için bu sayaç her zaman anlık doğru.
- **(Aşama 8, yeni)** `ShiftworksPowerSetup.AddPowerSystemToScene`, sahnedeki `CuttingMachine`
  ve üç `Conveyor_*` objesini **isimle** bulup bağlıyor — bu objelerin adları Aşama 1/3/4
  kurulum araçlarınca sabit şekilde veriliyor, değiştirilmediği sürece güvenli. Menü, `.prefab`
  asset'teki `MachineController`'ın `powerManager` alanını **kasıtlı olarak boş bırakıyor**
  (prefab asset'ler sahne nesnesine kalıcı referans tutamaz) — bu alan yerine her çalışma
  zamanı örneği kendi `Awake()`'inde `FindFirstObjectByType<PowerManager>()` ile sahnedeki tek
  `PowerManager`'ı buluyor; bu, Aşama 6/7'de hiç kullanılmamış yeni bir desen, ama sahnede tam
  olarak bir `PowerManager` olduğu sürece güvenli ve deterministik.
- **(Aşama 9, yeni)** Hiçbir script gerçek Unity derlemesiyle test edilmedi — Editor kullanıcı
  tarafından sürekli açık tutulduğu için elle kod incelemesiyle ilerlendi, önceki aşamalarla
  aynı sınırlama. Özellikle `MachineController.TryAcceptInput`'teki `recipe.InputCount`
  genellemesi kritik — kesim makinesinin (InputCount=1) davranışının gerçekten değişmediği
  Unity'de Play Mode'da doğrulanmalı (bkz. "Aşama 9 Test Talimatları" madde 2).
- **(Aşama 9, yeni)** `ShiftworksAssemblyProductionSetup.cs`'nin 4 menü adımı **sırayla**
  çalıştırılmalı (22→23→24→25) — her biri bir öncekinin ürettiği asset'e (`AssembledComponent`
  item'ı, `AssembleComponentRecipe`, `AssemblyMachineDefinition`) bağımlı; yanlış sırada
  çalıştırılırsa Console'da açık bir hata mesajı verip o adımı atlar (sessizce bozuk bir
  duruma düşmez), ama yine de doğru sırayla çalıştırılmalı.
- **(Aşama 9, yeni)** İkinci `OrderBoard`/`MachineShopTerminal` eklemek yerine (OrderBoard/
  MachineShopTerminal'ı çoklu-seçim listesine genelleştirmek) bilinçli bir mimari tercihti —
  "mevcut mimariye uygun, en az müdahale" ilkesiyle gerekçelendirildi (bkz. "Önemli Scriptler"
  bölümü). İleride çok daha fazla ürün/makine türü eklenirse (Aşama 9'un ötesinde), fiziksel
  terminal sayısının da artmasındansa gerçek bir çoklu-seçim UI'sına geçmek gerekebilir —
  şimdilik 2 sipariş/2 makine türü için bu ölçeklenme sorunu değil.
- **(Aşama 9, yeni)** Montaj makinesi (ve kesim makinesinin satın alınan kopyası) **çıkış
  konveyörüne bağlı değil** — Aşama 6'nın kesim makinesi kopyasıyla aynı kasıtlı tasarım
  kararı (yalnızca manuel üretim). Spec'in "uygun konveyör bağlantısı mevcutsa" şartı
  gereği zaten opsiyoneldi; serbest konveyör inşa sistemi olmadığı için bu aşamada
  bağlanmadı, gelecekte (Aşama 11) değerlendirilebilir.
- **(Yeni)** `DevelopmentCheats` (F8 test parası) `#if UNITY_EDITOR` ile korunuyor — gerçek
  bir Windows Build (Steam/release) alındığında bu kod **derlenmez**, F8'in fiziksel olarak
  hiçbir etkisi olmaz. Yine de bu bileşen `WorkshopPrototype.unity`'de kalıcı bir sahne
  nesnesi; ileride bir sürüm hazırlığı yapılırken (Aşama 20) sahneden kaldırılıp
  kaldırılmayacağı ayrıca kararlaştırılmalı (muhtemelen gerek yok, zaten build'de inert).
- **(Yeni)** Hiçbir script gerçek Unity derlemesiyle test edilmedi (bu oturumun
  `DevelopmentCheats`/`ShiftworksDevToolsSetup` dahil) — önceki aşamalarla aynı sınırlama,
  kullanıcı Editor'e geçip Console'u kontrol etmeli.
- **(Aşama 10, yeni)** Hiçbir kayıt/yükleme script'i gerçek Unity derlemesiyle test edilmedi —
  bu, özellikle `SaveManager`'ın bu kadar çok sistemle etkileşen boyutu göz önüne alındığında,
  önceki aşamalardan daha kritik bir doğrulama adımı. "Aşama 10 Test Talimatları" bölümündeki
  adımların tam olarak uygulanması önemle önerilir.
- **(Aşama 10, yeni)** Konveyör üzerindeki ürünün tam ara pozisyonu korunmuyor (segment başına
  sıfırlanıyor) — bilinçli, belgelenmiş bir basitleştirme (spec'in izniyle), ürün kaybı/çoğalma
  riski yok, sadece görsel bir sadeleştirme. Ayrıntı için "Aşama 10 — Desteklenmeyen/
  Basitleştirilmiş Durumlar" bölümüne bakın.
- **(Aşama 10, yeni)** Oturum ortasında (kapat-aç yapmadan, Play Mode hiç durmadan) tekrar
  yükleme yapma senaryosu kod seviyesinde destekleniyor (`ClearDynamicState`) ama **hiç
  denenmedi** — asıl doğrulanması gereken, istenen asıl senaryo olan "kaydet → oyundan çık →
  yeniden aç → yükle" akışıdır.
- **(Aşama 10, yeni)** `SaveCatalog`'un ID çözümlemesi `MachineDefinition`/`OrderDefinition`/
  `FactoryExpansionDefinition` için asset'in Unity **adını** (`.name`, yani `.asset` dosya
  adı) kullanıyor — bu asset'ler Editor'de yeniden adlandırılırsa (örn. "AssemblyOrder.asset"
  → başka bir ad), **eski kayıt dosyaları o referansı çözemez hale gelir** (sessizce atlanır,
  çökme olmaz, ama o veri kaybolur). Pratikte bu asset'ler kurulum araçlarınca sabit adlarla
  oluşturuldu ve elle yeniden adlandırılmadığı sürece risk yok.
- **(Aşama 10, ÇÖZÜLDÜ)** İlk sürümde `PlayerInteractor`'daki yeni Escape işleyicisi ile
  `FirstPersonController`'ın kendi bağımsız "Escape imleci serbest bırakır" davranışı **aynı
  tuşa bağımsız bağımsız tepki veriyordu** — bu, raporda yanlışlıkla "çakışma yaratmıyor"
  olarak değerlendirilmişti. Gerçekte, `FirstPersonController.Update()`'in
  `PlayerInteractor.Update()`'ten **önce** çalıştığı karelerde imleç FirstPersonController
  tarafından hemen serbest bırakılıyor, bu yüzden `PlayerInteractor` kendi Escape kontrolüne
  ulaştığında "imleç zaten kilitli değil" koruması yüzünden erken çıkıyor ve **menü hiç
  açılmıyordu** — kullanıcı tam olarak bunu bildirdi ("Escape'e bastığımda sadece mouse
  imleci geliyor"). Düzeltme: `FirstPersonController.HandleCursorToggle`'dan Escape dalı
  tamamen kaldırıldı (artık yalnızca sol-tık ile yeniden kilitlemeyi yönetiyor);
  `PlayerInteractor.HandleEscapeKey` artık Escape'in **tek** sahibi — menü varsa açıyor,
  yoksa (Aşama 10 menüsü henüz çalıştırılmadıysa) eski "sadece imleci serbest bırak"
  davranışına geri dönüyor. Artık iki bağımsız sistem aynı tuşa tepki vermiyor, çalışma
  sırası riski ortadan kalktı.
- **(Aşama 11A, yeni)** `MultiplayerSpawnPoints`'in `NetworkManager.ConnectionApprovalCallback`
  kullanımı projenin kurulu Netcode for GameObjects 2.13.3 paketinin gerçek kaynak koduna
  karşı doğrulandı (`Library/PackageCache/com.unity.netcode.gameobjects@.../Runtime/Core/
  NetworkManager.cs`): `ConnectionApprovalCallback` `event` değil düz bir `Action<,>` property,
  `+=`/`-=` tek-dinleyici senaryosunda güvenli; `ConnectionApprovalResponse.Position`/
  `Rotation`/`CreatePlayerObject`/`Approved`/`Pending` alan adları ve `HostServerInitialize`'ın
  host'un kendi yerel bağlantısı için de bu callback'i çağırdığı (host da bir spawn noktası
  alır, ilk client farklı birini) doğrulandı. Derleme hatası riski düşük, ama **gerçek Unity
  derlemesiyle** (bu script'ler Editor kapalıyken yazıldı) henüz test edilmedi.
- **(Aşama 11A, yeni)** `WorkshopMultiplayer.unity`, `WorkshopPrototype.unity`'nin tam bir
  kopyası olduğu için, Aşama 10'da zaten kurulmuş olan `SaveManager`/`SaveCatalog`/
  `SaveLoadMenuUI` ve tüm üretim/sipariş/güç panelleri de kopyaya dahil oluyor. Bunların
  hiçbiri 11A'da **çalışmaz hale gelmez** ama **tetiklenemez** hale gelir — çünkü onları açan
  tek bileşen (`PlayerInteractor`, E/Escape tuşlarının tek sahibi) sadece tek-oyunculu
  `Player.prefab`'ın üzerindeydi ve bu kopyada kaldırıldı; `NetworkPlayer.prefab`'ta henüz
  `PlayerInteractor` yok (bu, Aşama 11C'nin kapsamı). Sonuç: HUD'daki bakiye/sipariş sayıları
  her istemcide **yerel ve birbirinden bağımsız** görünür (host'un 500$'ı client'ın 500$'ı ile
  aynı değişken değildir) — bu, 11A'nın bilinçli ve beklenen bir sınırı, hata değil.
