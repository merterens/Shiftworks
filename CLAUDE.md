# Shiftworks

## Oyun Konsepti
Birinci şahıs fabrika simülasyonu. Oyuncu ham madde taşır, makinelerde işler, siparişleri
paketler ve teslim ederek para kazanır, fabrikayı büyütür. Stilize 3D grafikler, PC/Steam
hedefli, **1–8 oyunculu online co-op** hedefleniyor (mimari host-authoritative olacak).
Şu an için geliştirme **tek oyunculu prototip** aşamasında.

## Teknoloji Altyapısı
- **Unity 6000.3.27f1** (Unity 6.3 LTS), **URP 17.3.0**
- **Yeni Input System (1.20.1)** — `activeInputHandler: 1`, eski Input Manager tamamen kapalı.
  Eski Input Manager API'leri (`Input.GetKey` vb.) **kullanılmaz**.
- UI: Unity'nin yerleşik UGUI'si (`Canvas`/`Text`/`Button`/`Image`). TextMeshPro veya başka bir
  UI paketi **eklenmedi**.
- **Netcode for GameObjects (2.13.3)** + **Unity Transport (2.7.4)** — LAN/IP multiplayer
  (host-authoritative, bkz. Multiplayer Hedefi).
- **(Aşama 12A)** **Steam transport** — `com.community.netcode.transport.facepunch`
  (Unity'nin resmi `multiplayer-community-contributions` deposundan, belirli bir commit'e
  **sabitlenmiş** git paketi — `main` dalının güncel hali `Unity.Networking.Transport.
  NetcodeInterop` adlı, projemizdeki Unity Transport'ta olmayan bir assembly'ye bağımlı hale
  geldiği için bilinçli olarak sabitlendi, ayrıntı `docs/PROJECT_STATUS.md`'de). Facepunch.
  Steamworks 2.3.2 + native `steam_api64.dll`'i paketin kendisi taşıyor, ayrı paket gerekmedi.
  Test App ID **480 (Spacewar)** — `steam_appid.txt` proje kökünde — **gerçek bir Steam App
  ID'miz henüz yok**, 480 sadece geliştirme/test içindir.
- **Unity MCP** (`com.coplaydev.unity-mcp`) — Claude Code'un Unity Editor'ü doğrudan
  yönetebilmesi için kuruldu (sahne/hierarchy/GameObject/prefab/component/console/Play Mode
  erişimi). Bkz. "Geliştirme Kuralları"ndaki MCP-öncelikli iş akışı.
- Sahneler: `Assets/_Project/Scenes/WorkshopPrototype.unity` (asıl tek oyunculu oyun sahnesi,
  **hiç açılıp üzerine yazılmadı**), `Assets/_Project/Scenes/MultiplayerPrototype.unity` (eski,
  minimal multiplayer teknik prototip — artık aktif geliştirme kapsamı dışı),
  `Assets/_Project/Scenes/WorkshopMultiplayer.unity` **(Aşama 11)** (gerçek fabrikanın
  `AssetDatabase.CopyAsset` ile alınmış güvenli bir kopyası + LAN/IP ağ katmanı — **host-
  authoritative multiplayer'ın asıl test sahnesi**) ve `Assets/_Project/Scenes/
  WorkshopMultiplayerSteam.unity` **(Aşama 12A)** (`WorkshopMultiplayer.unity`'nin aynı
  yöntemle alınmış kopyası, tek fark: `NetworkManager`'ın transport'u Steam'e (`FacepunchTransport`)
  çevrilmiş — LAN sahnesi hiç değiştirilmedi).

## Mevcut Kod Mimarisi
Tüm oyun kodu `Assets/_Project/Scripts/` altında, namespace'e göre klasörlenmiş:

| Klasör / Namespace | İçerik |
|---|---|
| `Core/Interaction` | `IInteractable`, `IInteractor` — tüm etkileşim sisteminin temel sözleşmesi |
| `Player` | `FirstPersonController` (hareket/bakış/imleç), `PlayerInteractor` (raycast, E/G/sol-tık), **(Aşama 13B)** `ConveyorPlacementController` (inşa modu — başlangıç/bitiş seçimi, önizleme, `PlayerInteractor.SetPlacementModeActive` ile girdi askıya alma) |
| `Items` | `CarryableItem`, `ItemDefinition`, `RecipeDefinition` |
| `Machines` | `MachineController`, `MachineState`, `MachineDefinition`, `MachinePurchaseManager`, `MachineShopTerminal` (üretim + satın alma/yerleştirme, tek yetkili durum) |
| `Conveyors` | `ConveyorSegment` (sabit HAT segmentleri + **(Aşama 13B)** `TryAutoDetectDroppedItem` — oyuncunun elle bant üstüne bıraktığı gevşek eşyaları algılayıp mevcut `TryAccept`'e yönlendirir), `IConveyorReceiver`, `RawMaterialFeeder`, `OutputStorage`, **(Aşama 13A)** `ConveyorDefinition` (satın alınabilir konveyör türü verisi), `ConveyorRouteCalculator` (iki nokta arasını düz/köşeli segment dizisine böler), `IConveyorConnectable`, **(Aşama 13B)** `ConveyorShopTerminal` (konveyör satın alma/inşa modunu başlatma terminali) |
| `Orders` | `OrderManager`, `OrderDefinition`, `OrderState`, `PackingStation`, `ShippingZone`, `ShipmentPackage` |
| `Economy` | `EconomyManager` |
| `Factory` | **(Aşama 7)** `FactoryExpansionDefinition`, `FactoryExpansionManager` (satın alma/kilit açma — tek yetkili durum), `FactoryExpansionGate` (bariyer, sadece durumu okur), `FactoryExpansionTerminal` |
| `Power` | **(Aşama 8)** `IPowerConsumer`, `PowerManager` (kapasite/tahsis — tek yetkili durum), `ProductionStatsTracker` (fabrika geneli üretim sayacı), `PowerPanelTerminal` |
| `UI` | `InteractionPromptUI` (bakış göstergesi), `GameHUD` (genel bildirim desteğiyle), `OrderBoardPanelUI`, `MachineShopPanelUI`, **(Aşama 7)** `FactoryExpansionPanelUI`, **(Aşama 8)** `PowerPanelUI`, **(Aşama 10)** `SaveLoadMenuUI` |
| `Multiplayer` | **(Aşama 11, TAMAMLANDI — kullanıcı tarafından tam test onaylı)** Host-authoritative mimari: her sistemin tek yetkili durumu host'ta kalır, bir dizi `Network*Bridge`/`Network*Controller` bunu `NetworkVariable`/`NetworkList` ile tek yönlü senkronize eder, istekleri `ServerRpc`'yle host'a yönlendirip `ClientRpc`'yle geri bildirir — hiçbir tek oyunculu sınıf (`EconomyManager`, `MachinePurchaseManager`, `MachineController`, `OrderManager`, `OutputStorage`, `CarryableItem`...) değişmedi. `NetworkPlayerSetup`, `MultiplayerConnectionUI`, `MultiplayerSpawnPoints` (N oyuncuya round-robin spawn — kod zaten 2'nin ötesine genelleniyor). `NetworkEconomyBridge` — ortak bakiye, makine satın alma/yerleştirme, fabrika genişletme, elektrik yükseltme, aktif sipariş (index/ilerleme/durum, **yapışkan index** — sipariş tamamlanınca bile client'a doğru yansır). `NetworkItemInteractionBridge` — eşya alma/bırakma/fırlatma/depo alma/makine besleme-toplama/paketleme/sevkiyat, hepsi anti-sahtecilik `CurrentHolder` kontrollü. `NetworkCarryableItem`, `NetworkMachineController`, `NetworkOutputStorage`, `NetworkShipmentPackage` — ilgili tek-oyunculu sınıfın durumunu host'tan herkese yansıtan ince ayna bileşenleri. `NetworkPlayerSetup.OnNetworkDespawn` bağlantısı kopan oyuncunun elindeki eşyayı güvenle bırakır. **Bilinen, bilinçli kapsam dışı**: `ConveyorSegment`/`RawMaterialFeeder` **hiç ağa bağlı değil** — her client kendi yerel kopyasını simüle ediyor (bkz. Aşama 13 ön analizi, `docs/PROJECT_STATUS.md`). **(Aşama 12A)** `SteamConnectionUI`, `ShiftworksSteamSetup` — izole Steam transport test akışı (Host/Client, lobi/davet/8-oyuncu YOK, bilinçli olarak ertelendi). |
| `Debugging` | **(Aşama 9)** `DevelopmentCheats` — F8 ile +10.000 $ test parası, tamamen `#if UNITY_EDITOR` içinde, Steam/release build'de inert |
| `SaveSystem` | **(Aşama 10)** `SaveManager` (kaydet/yükle — tek yetkili orkestratör, her sistemin KENDİ Capture*/Restore* uç noktalarını çağırır), `SaveGameData` (JSON'a giden düz veri sınıfları), `SaveCatalog` (ID↔asset çözümleyici), `SaveFileHandler` (güvenli dosya I/O — geçici dosya + yedek) |
| `Editor` | `ShiftworksSceneSetup`, `ShiftworksInteractionSetup`, `ShiftworksProductionSetup`, `ShiftworksAutomationSetup`, `ShiftworksOrdersSetup`, `ShiftworksMachineShopSetup`, `ShiftworksMultiplayerPrototypeSetup`, **(Aşama 7)** `ShiftworksFactoryExpansionSetup`, **(Aşama 8)** `ShiftworksPowerSetup`, **(Aşama 9)** `ShiftworksAssemblyProductionSetup`, `ShiftworksDevToolsSetup`, **(Aşama 10)** `ShiftworksSaveSetup`, **(Aşama 11A)** `ShiftworksWorkshopMultiplayerSetup`, **(Aşama 11B/11C)** `ShiftworksMultiplayerEconomySetup`, `ShiftworksMultiplayerItemSetup`, **(Aşama 12A)** `ShiftworksSteamSetup`, **(Aşama 13B)** `ShiftworksConveyorBuildSetup` (konveyör modül prefabları + tanımı, Player prefab güncellemesi, Conveyor Shop Terminal) — idempotent sahne/prefab kurulum araçları (menü: `Shiftworks/Setup/...`, en son kullanılan numara: 44) |
| `Editor/Tests` | **(Aşama 13A/13B)** `Shiftworks.Tests.EditMode` namespace'inde NUnit EditMode test paketi (`TestUtils` ortak reflection yardımcıları + konveyör veri modeli/güzergâh/auto-detect/NetworkCarryableItem regresyon testleri) — 49/49 geçiyor, `Shiftworks/Setup` menüsünden değil Unity'nin Test Runner penceresinden (veya Unity MCP `run_tests`'ten) çalıştırılır |

**Tasarım ilkeleri (tüm sistemlerde tutarlı şekilde uygulanıyor):**
- Her sistemin durumu **tek bir yetkili kaynaktan** yönetilir (`MachineController.State`,
  `OrderManager`, `EconomyManager.Balance`) — ileride host-authoritative multiplayer'a
  taşınacak sınır burası.
- Kritik işlemler (ürün tüketimi + durum değişimi) **tek atomik metot** içinde yapılır
  (örn. `TryAcceptInput`, `TryRegisterPackedItem`, `TryCompleteOrder`) — çift tetikleme veya
  çoğaltma riskini yapısal olarak engeller.
- Yeni bir dünya nesnesi oyuncuyla etkileşecekse `IInteractable` uygular; `PlayerInteractor`
  bunu tek bir raycast ile bulur (**ayrı/çakışan raycast veya tuş sistemi oluşturulmaz**).
- Görsel/animasyon kodu her zaman durumu **okur**, asla durumu **yazmaz**.

## Geliştirme Kuralları
- Yeni Input System dışında girdi API'si kullanma.
- Mevcut çalışan sistemleri (FPS, taşıma, üretim, konveyör, sipariş/ekonomi, multiplayer) bozma;
  sahneyi baştan oluşturma — her değişiklik **idempotent bir Editor aracıyla** yapılır.
- Unity Editor projede açıkken **ikinci bir batch-mode Unity süreci başlatma**; derleme testi
  gerekiyorsa önce Editor'ün kapatılması istenir.
- Git commit/push yalnızca açıkça istendiğinde ve kullanıcı onayıyla yapılır.
- Gereksiz yeni sistem/paket eklenmez; var olan mantık kopyalanmaz, genişletilir.
- Steam Direct ücreti (veya başka bir ödeme) gerektiren hiçbir işlem yapılmaz.

### Unity MCP — Öncelikli Geliştirme Yöntemi (Aralık 2026'dan itibaren kalıcı kural)
Proje artık Unity MCP (`com.coplaydev.unity-mcp`) ile kurulu — Claude Code Unity Editor'e
doğrudan bağlanabiliyor. Bundan sonraki her oturumda:
- Sahne/Hierarchy inceleme, Console kontrolü, Play Mode durumu/testleri, GameObject/prefab/
  component oluşturma ve düzenleme, ekran görüntüsü/görsel kontrol — **MCP araçlarıyla kendin
  yap**, kullanıcıdan Unity Editor'de elle tıklamasını isteme. Bu yetenekler MCP'nin o anki
  gerçek araç setine göre değerlendirilir (bağlantı koptuysa veya bir araç yoksa, dosya
  tabanlı inceleme + kullanıcıdan istemeye geri dönülür, bu açıkça belirtilir).
- Güvenli/rutin işlemlerde (okuma, inceleme, test çalıştırma, Play Mode'a girip çıkma) her
  adımda onay isteme — kullanıcı müdahalesi yalnızca gerçekten belirsiz/riskli bir karar
  gerektiğinde istenir.
- MCP üzerinden yapılan değişiklikler de aynı kurallara tabi: idempotent olmalı, mevcut
  çalışan sistemleri bozmamalı, sahne/prefab/Build Settings değişiklikleri kullanıcı onayı
  gerektirebilecek kapsamdaysa önce bildirilmeli.
- Unity MCP bağlantısı zaman zaman kopabiliyor (`ECONNREFUSED`) — Unity Editor'de
  **`Window > MCP for Unity`** penceresinden sunucunun çalıştığından emin olun.

## Multiplayer Hedefi
Uzun vadede **host-authoritative** 1–8 oyunculu co-op.

**Aşama 11 ("gerçek host-authoritative 2 oyunculu multiplayer co-op") TAMAMLANDI** —
kullanıcı tarafından 11A/11B/11C'nin tümü test edilip onaylandı (11C'nin son test turu 10/10,
paketleme/sevkiyat 9/9, montaj makinesi ortak girdi/çıktı dahil). Ortak bakiye, makine satın
alma/yerleştirme, fabrika genişletme, elektrik yükseltme, sipariş kabul/paketleme/sevkiyat,
eşya alma/taşıma/bırakma/fırlatma, depo stok senkronu, kesim+montaj makinelerinin üretim
durumu (ortak/çok girdili üretim dahil), bağlantı kopması dayanıklılığı — hepsi
host-authoritative ve test edilmiş durumda. **Bilinçli, bilinen kapsam dışı**: konveyör
bantları/hammadde besleyici hâlâ ağa bağlı değil (her client kendi yerel kopyasını simüle
ediyor — Aşama 13A/13B'nin oyuncu-yapımı konveyör inşa sistemi de **yerel/tek-oyunculu**
doğrulandı, ağa bağlanması henüz Aşama 13'ün sonraki bir alt aşamasının kapsamında), host göçü
(host ayrılırsa oturum sona eriyor, bilinçli bir karar olarak henüz ele alınmadı), multiplayer
oturumunda host kayıt/yükleme. Ayrıntılı mimari ve test geçmişi `docs/PROJECT_STATUS.md`'deki
"Aşama 11 — TAMAMLANDI (Özet)" bölümünde.

**Aşama 13A/13B (hibrit konveyör inşa modu — veri modeli + inşa/satın alma akışı) TAMAMLANDI** —
oyuncu artık `ConveyorShopTerminal` üzerinden konveyör satın alıp `ConveyorPlacementController`
ile iki nokta arasını (`ConveyorRouteCalculator`'ın otomatik düz/köşeli güzergâh hesabıyla)
inşa edebiliyor. İlk geliştirme turunda kullanıcının gerçek oynanışta bulduğu iki kritik hata
kök nedenine inilip düzeltildi ve kullanıcı tarafından manuel kabul testiyle doğrulandı: (1)
metal eşya alma/bırakma sisteminin tamamen kilitlenmesi — asıl neden `NetworkRigidbody` ile
`NetworkCarryableItem` arasındaki, Unity'nin garanti etmediği bir `Awake()` çağrı sırası
yarışıydı (`[DefaultExecutionOrder]` ile kalıcı çözüldü); (2) oyuncu-yapımı konveyörlerin ürün
taşımaması — bant üstüne bırakılan gevşek eşyaları algılayan hiçbir mekanizma yoktu
(`ConveyorSegment.TryAutoDetectDroppedItem` eklendi). Ayrıntı `docs/PROJECT_STATUS.md`.

**Aşama 12A (Steam transport altyapısı) kısmen geliştirildi** — `WorkshopMultiplayerSteam.
unity`'de izole bir Steam Host/Client bağlantı testi kuruldu (bkz. Teknoloji Altyapısı).
Kullanıcı Steam'in çalıştığını bildirdi, ama kapsam (sadece başlatma mı, gerçek iki-taraflı
bağlantı mı) netleşmedi — Aralık 2026 itibarıyla kullanıcı bunun ayrıntılarına GİRMEDEN
**stratejik önceliği değiştirdi**, aşağıya bakın.

### Geliştirme Önceliği — Stratejik Karar (Aralık 2026, kalıcı kural)
Kullanıcının açık kararı: **oyun mekanikleri, içerik, grafikler, ses ve kullanıcı deneyimi
tamamlanmadan kapsamlı Steam testi veya halka açık tanıtım yapılmayacak.** Bu nedenle:
- Steam lobisi, arkadaş daveti, 4–8 oyunculu testler ve bağlantı kararlılığı **son aşamalara
  ertelendi** (yeni Aşama 25/26 — bkz. `docs/ROADMAP.md`). Mevcut çalışan Steam transport
  altyapısı (Aşama 12) **korunuyor, kaldırılmıyor**, sadece genişletilmesi ertelendi.
  Bunların test kapsamındaki belirsizlikleri yeni oyun mekaniklerinin geliştirilmesini
  **engellememeli**.
- Yeni mekanikler (Aşama 13'ten itibaren) **multiplayer uyumlu geliştirilmeye devam
  edilecek** (host-authoritative mimari, tek yetkili durum, atomik işlemler — bu projenin
  zaten var olan tasarım ilkesi, değişmedi) — ama doğrulama **yerel** (Editor+Windows build,
  LAN/`WorkshopMultiplayer.unity`) üzerinden yapılacak, Steam üzerinden kapsamlı test
  gerektirmeyecek.
- Yerel multiplayer **regresyon testleri** her yeni aşamada yapılmaya devam ediyor.

## Proje Belgeleri — Her Yeni Oturumda Okunmalı
1. **Bu dosya (`CLAUDE.md`)** — genel bağlam, Unity MCP iş akışı, stratejik öncelik kararı.
2. **`docs/PROJECT_STATUS.md`** — hangi aşamanın tamamlandığı, mevcut sahne/prefab/script
   envanteri, bilinen riskler.
3. **`docs/ROADMAP.md`** — 28 aşamalık genel plan (Aralık 2026'da yeniden yapılandırıldı,
   eski 20 aşamalık plandan hiçbir özellik kaybedilmedi — eşleme `docs/ROADMAP.md`'nin kendi
   "Notlar" bölümünde), sıradaki aşama.

Yeni bir aşamaya başlamadan önce bu üç dosya + ilgili mevcut script'ler okunmalı (mümkünse
Unity MCP ile sahnenin/Hierarchy'nin kendisi de incelenmeli); `docs/PROJECT_STATUS.md` her
aşama tamamlandığında güncellenmelidir.
