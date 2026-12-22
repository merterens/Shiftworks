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
| `Player` | `FirstPersonController` (hareket/bakış/imleç), `PlayerInteractor` (raycast, E/G/sol-tık + **(Aşama 13C.3)** `ConveyorSegmentInteractionForwarder` hedefini E'ye yönlendiren dal, **(Aşama 13C.7)** `RequestDrop` artık `bool` döndürüyor + `TryPlaceOnConveyor` — G'ye basıldığında mevcut raycast'i yeniden kullanıp elde tutulan ürünü hedeflenen konveyöre akıllıca yerleştirir, tek oyunculu kapsamda), **(Aşama 13B)** `ConveyorPlacementController` (inşa modu — başlangıç/bitiş seçimi, **(Aşama 13C.1/13C.2/13C.5)** serbest eğimli rota + snap + çakışma/alan/bakiye doğrulama + deterministik alternatif rota önerisi, önizleme, `PlayerInteractor.SetPlacementModeActive` ile girdi askıya alma, **(Aşama 13C.7)** `PlaceModule`/`BuildPreview` artık dikişsiz dinamik bant mesh'i kullanıyor,
**(Aşama 13C.8)** `_manualCurvatureDegrees` alanı + `HandleManualCurvatureInput()` — Q/R/T ile
(sadece bitiş noktası seçimi sırasında) manuel eğrilik ayarı, `BeginBuildMode`'da sıfırlanır,
**(Aşama 13C.10)** `TryAcquirePoint`/`HasLineOfSight` (yeni, private) — önce `ConveyorConnectionFinder.
TryFindSnapTargetAlongRay` ile kamera ışınına (herhangi bir yükseklikte) doğrudan bakılan bir
bağlantı noktasına snap dener (görüş hattı açıksa), bulamazsa 13C.10-öncesi zemin-raycast-bazlı
akışa aynen döner — `UpdateSelectingStart`/`UpdateSelectingEnd` bunu kullanacak şekilde yeniden
düzenlendi) |
| `Items` | `CarryableItem`, `ItemDefinition`, `RecipeDefinition` (**(Aşama 13C.9)** `ReleaseFromDeadEnd()` — serbest bir konveyör hattının gerçek açık ucuna ulaşan bir ürünü `IsAutomated` durumundan çıkarıp normal/oyuncu-tarafından-alınabilir hale getirir; mevcut private `EndAutomatedTransport()`'u saran ince bir sarmalayıcı, sadece `ConveyorSegment.TryHandOff`'tan çağrılır) |
| `Machines` | `MachineController`, `MachineState`, `MachineDefinition`, `MachinePurchaseManager`, `MachineShopTerminal` (üretim + satın alma/yerleştirme, tek yetkili durum) |
| `Conveyors` | `ConveyorSegment` (sabit HAT segmentleri + **(Aşama 13B)** `TryAutoDetectDroppedItem` — oyuncunun elle bant üstüne bıraktığı gevşek eşyaları algılayıp mevcut `TryAccept`'e yönlendirir, **(Aşama 13C.4)** uzunluk bazlı/modülden bağımsız elektrik tüketimi + her çağrıda yeniden doğrulanan güç isteği, **(Aşama 13C.7)** `TryAcceptAtProgress`/`ComputeProgressFor`/`CanAcceptItemNow` — akıllı yerleştirme için istenen ilerlemeye kabul + salt-okunur ön-kontrol, `TryAccept` artık bunun progress=0 kısayolu, **(Aşama 13C.9)** `TryHandOff` artık gerçekten alıcısız (serbest hattın açık ucu) bir durumu "alıcı meşgul" durumundan ayırt ediyor — ilkinde `CarryableItem.ReleaseFromDeadEnd()` ile ürünü serbest bırakıyor (sonsuza dek `IsAutomated` tutmak yerine), `_lastReleasedOccupant` alanı bu serbest bırakmanın kendi `TryAutoDetectDroppedItem`'ı tarafından anında yeniden yutulmasını (sonsuz döngü) önlüyor), `IConveyorReceiver`, `RawMaterialFeeder`, `OutputStorage`, **(Aşama 13A)** `ConveyorDefinition` (satın alınabilir konveyör türü verisi, **(Aşama 13C.4)** `PowerPerMeterKw`), `ConveyorRouteCalculator` (iki nokta arasını düz/köşeli segment dizisine böler — değişmedi, geriye dönük uyumluluk için korunuyor), **(Aşama 13C.1)** `ConveyorCurveCalculator` (tamamen serbest açılı/yarıçaplı Bezier eğrisi → arc-length tiling, saf/EditMode-testli, **(Aşama 13C.7)** artık `CenterlineSamples`/`CenterlineTangents` de üretiyor, **(Aşama 13C.8)** opsiyonel `manualCurvatureDegrees` parametresi — snapsız bir ucun fallback teğetini kiriş yönünden ±θ döndürür, snap edilmiş teğetleri yapısal olarak etkilemez, varsayılan 0 eski davranışla birebir aynı, **(Aşama 13C.10)** flat ±0.05m "aynı yükseklikte olmalı" kapısı `MaxHeightPerHorizontalMetre=0.5` oranlı bir toleransla değiştirildi — yeni bir eğim sistemi değil, mevcut tam-3D Bezier'in önündeki kapının gevşetilmesi; sadece bu sınıf değişti, geriye-dönük-uyumluluk için tutulan `ConveyorRouteCalculator` dokunulmadı), **(Aşama 13C.2)** `ConveyorConnectionFinder` (sahne-geneli `IConveyorConnectable` kaydı, snap hedefi arama, dolu-nokta/döngü reddi, **(kapanış-sonrası düzeltme)** `IsInputOccupied` — `MachineController`/`OutputStorage`'ın kendi Input doluluk raporlaması bunu kullanır, **(Aşama 13C.10)** `TryFindSnapTargetAlongRay` — aynı doluluk/mesafe kurallarıyla ama mesafeyi bir zemin noktasından değil kamera ışınının kendisinden ölçer, bir makinenin zeminden yüksekte duran Output'una canlı snap'i mümkün kılar), **(Aşama 13C.3)** `ConveyorLineReversal` (atomik, tam-hat yön değiştirme — bağlı/ürünlü hatları reddeder; **(Aşama 13C.9)** kendisi hiç değişmedi — kullanıcının "yön değişmiyor, çalışmayı bırakıyor" hatasının kök nedeni burada değil, `ConveyorSegment.TryHandOff`'un alıcısız-uç durumunu sonsuza dek doldurmasındaydı, bkz. yukarı), `IConveyorConnectable`, **(Aşama 13B)** `ConveyorShopTerminal` (konveyör satın alma/inşa modunu başlatma terminali), **(Aşama 13C.7)** `ConveyorBeltMeshBuilder` (saf statik sınıf — merkez hat örnekleri+teğetlerinden dikişsiz "ribbon" bant mesh'i üretir, mekanik `ConveyorSegment`'ten tamamen bağımsız) |
| `Orders` | `OrderManager`, `OrderDefinition`, `OrderState`, `PackingStation`, `ShippingZone`, `ShipmentPackage` |
| `Economy` | `EconomyManager` |
| `Factory` | **(Aşama 7)** `FactoryExpansionDefinition`, `FactoryExpansionManager` (satın alma/kilit açma — tek yetkili durum), `FactoryExpansionGate` (bariyer, sadece durumu okur), `FactoryExpansionTerminal` |
| `Power` | **(Aşama 8)** `IPowerConsumer`, `PowerManager` (kapasite/tahsis — tek yetkili durum, **(Aşama 13C.4)** artık kapasite düştüğünde zaten verilmiş izinleri de geri alıyor + `GetUsedCapacityForType<T>()`), `ProductionStatsTracker` (fabrika geneli üretim sayacı), `PowerPanelTerminal` |
| `UI` | `InteractionPromptUI` (bakış göstergesi), `GameHUD` (genel bildirim desteğiyle), `OrderBoardPanelUI`, `MachineShopPanelUI`, **(Aşama 7)** `FactoryExpansionPanelUI`, **(Aşama 8)** `PowerPanelUI` (**(Aşama 13C.4)** toplam konveyör tüketimi metni eklendi), **(Aşama 10)** `SaveLoadMenuUI` |
| `Multiplayer` | **(Aşama 11, TAMAMLANDI — kullanıcı tarafından tam test onaylı)** Host-authoritative mimari: her sistemin tek yetkili durumu host'ta kalır, bir dizi `Network*Bridge`/`Network*Controller` bunu `NetworkVariable`/`NetworkList` ile tek yönlü senkronize eder, istekleri `ServerRpc`'yle host'a yönlendirip `ClientRpc`'yle geri bildirir — hiçbir tek oyunculu sınıf (`EconomyManager`, `MachinePurchaseManager`, `MachineController`, `OrderManager`, `OutputStorage`, `CarryableItem`...) değişmedi. `NetworkPlayerSetup`, `MultiplayerConnectionUI`, `MultiplayerSpawnPoints` (N oyuncuya round-robin spawn — kod zaten 2'nin ötesine genelleniyor). `NetworkEconomyBridge` — ortak bakiye, makine satın alma/yerleştirme, fabrika genişletme, elektrik yükseltme, aktif sipariş (index/ilerleme/durum, **yapışkan index** — sipariş tamamlanınca bile client'a doğru yansır). `NetworkItemInteractionBridge` — eşya alma/bırakma/fırlatma/depo alma/makine besleme-toplama/paketleme/sevkiyat, hepsi anti-sahtecilik `CurrentHolder` kontrollü. `NetworkCarryableItem`, `NetworkMachineController`, `NetworkOutputStorage`, `NetworkShipmentPackage` — ilgili tek-oyunculu sınıfın durumunu host'tan herkese yansıtan ince ayna bileşenleri. `NetworkPlayerSetup.OnNetworkDespawn` bağlantısı kopan oyuncunun elindeki eşyayı güvenle bırakır. **Bilinen, bilinçli kapsam dışı**: `ConveyorSegment`/`RawMaterialFeeder` **hiç ağa bağlı değil** — her client kendi yerel kopyasını simüle ediyor (bkz. Aşama 13 ön analizi, `docs/PROJECT_STATUS.md`). **(Aşama 12A)** `SteamConnectionUI`, `ShiftworksSteamSetup` — izole Steam transport test akışı (Host/Client, lobi/davet/8-oyuncu YOK, bilinçli olarak ertelendi). |
| `Debugging` | **(Aşama 9)** `DevelopmentCheats` — F8 ile +10.000 $ test parası, tamamen `#if UNITY_EDITOR` içinde, Steam/release build'de inert |
| `SaveSystem` | **(Aşama 10)** `SaveManager` (kaydet/yükle — tek yetkili orkestratör, her sistemin KENDİ Capture*/Restore* uç noktalarını çağırır), `SaveGameData` (JSON'a giden düz veri sınıfları), `SaveCatalog` (ID↔asset çözümleyici), `SaveFileHandler` (güvenli dosya I/O — geçici dosya + yedek) |
| `Editor` | `ShiftworksSceneSetup`, `ShiftworksInteractionSetup`, `ShiftworksProductionSetup`, `ShiftworksAutomationSetup`, `ShiftworksOrdersSetup`, `ShiftworksMachineShopSetup`, `ShiftworksMultiplayerPrototypeSetup`, **(Aşama 7)** `ShiftworksFactoryExpansionSetup`, **(Aşama 8)** `ShiftworksPowerSetup`, **(Aşama 9)** `ShiftworksAssemblyProductionSetup`, `ShiftworksDevToolsSetup`, **(Aşama 10)** `ShiftworksSaveSetup`, **(Aşama 11A)** `ShiftworksWorkshopMultiplayerSetup`, **(Aşama 11B/11C)** `ShiftworksMultiplayerEconomySetup`, `ShiftworksMultiplayerItemSetup`, **(Aşama 12A)** `ShiftworksSteamSetup`, **(Aşama 13B)** `ShiftworksConveyorBuildSetup` (konveyör modül prefabları + tanımı, Player prefab güncellemesi, Conveyor Shop Terminal, **(Aşama 13C)** elektrik/snap/yön alanlarının idempotent kurulumu) — idempotent sahne/prefab kurulum araçları (menü: `Shiftworks/Setup/...`, en son kullanılan numara: 44) |
| `Editor/Tests` | **(Aşama 13A/13B/13C/13C.7)** `Shiftworks.Tests.EditMode` namespace'inde NUnit EditMode test paketi (`TestUtils` ortak reflection yardımcıları + konveyör veri modeli/güzergâh/auto-detect/NetworkCarryableItem regresyon testleri, **(Aşama 13C.1/13C.2/13C.4)** `Stage13C_ConveyorCurveCalculatorTests`, `Stage13C_ConveyorConnectionFinderTests`, `Stage13C_ConveyorPowerTests`, **(kapanış-sonrası düzeltme)** `ConveyorConnectionFinderTests`'e eklenen `IsInputOccupied`/Input-doluluk testleri, **(Aşama 13C.7)** `Stage13C7_SmartPlacementTests` (akıllı yerleştirme + elde-tutulan-ürün çifte sahiplik hatasının regresyon testleri), `Stage13C7_ConveyorBeltMeshBuilderTests` (dikişsiz mesh/sınır-köşe bit-eşdeğerlik testleri dahil), `Stage13C_ConveyorCurveCalculatorTests`'e eklenen `CenterlineSamples`/`CenterlineTangents` testleri, **(Aşama 13C.8)** aynı dosyaya eklenen 9 manuel eğrilik testi — sıfır-eğrilik eşdeğerliği, zıt-yön bükülme, büyüklük-orantılı büküm, snap edilmiş uç teğetinin korunması, aşırı eğriliğin mevcut dönüş-yarıçapı kuralıyla reddi, **(Aşama 13C.9)** `Stage13C9_ConveyorReversalHotfixTests` (yeni dosya, 8 test — alıcısız-uç serbest bırakma, kendi-kendini-yutma döngüsü koruması, ve `ConveyorLineReversal` için 13C.3'ten beri ilk kez eklenen temel reversal kapsaması), **(Aşama 13C.10)** `Stage13C10_MachineOutputSnapHotfixTests` (yeni dosya, 10 test — `TryFindSnapTargetAlongRay`'in menzil/doluluk/en-yakın-aday kuralları + `ConveyorCurveCalculator`'ın yeni oranlı yükseklik sınırı), `Stage13C_ConveyorCurveCalculatorTests`'teki flat-0.05m varsayımına dayanan eski test güncellendi — **141/141** geçiyor, `Shiftworks/Setup` menüsünden değil Unity'nin Test Runner penceresinden (veya Unity MCP `run_tests`'ten) çalıştırılır |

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
- **(Aşama 13C otonom kabul turu, 2026-12-16'dan itibaren kalıcı kural)** Gelecekteki bütün
  aşamalarda önce MCP üzerinden otonom test, hata düzeltme ve regresyon doğrulaması
  gerçekleştirilecek. Kullanıcıya yalnızca mevcut araçlarla güvenilir şekilde gerçekleştirilemeyen
  manuel testler bırakılacak. (Bu oturumda kurulan `Shiftworks.Debugging.PlaymodeInputSimulator`/
  `PlaymodeInputDiagnostic` altyapısı ve metodoloji — doğrudan/public API çağrısı + gerçek Play
  Mode durum doğrulaması, her testte yöntem etiketiyle birlikte — için bkz.
  `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`.)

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

**Aşama 13C (akıllı, serbest eğimli konveyör ve lojistik sistemi) TAMAMEN KAPANDI — kullanıcı
tarafından onaylandı, 2026-12-22 (bkz. aşağıdaki 13C.7-13C.10 ve "13C genel kapanış" paragrafları
için en güncel durum).** Kullanıcının onayladığı altı karar (hibrit snap, modüler
bağlantı, tamamen serbest eğimli konveyör, akıllı yön, uzunluğa bağlı elektrik, akıllı inşaat
doğrulaması) 13C.1-13C.5 alt aşamalarında uygulandı, 13C.6'da entegrasyon/kabul testleriyle
kapatıldı. Mevcut hiçbir tek-oyunculu çekirdek sınıf (`ConveyorSegment`, `MachineController`,
`PowerManager`) değişmedi — sadece katkılı yeni alan/metot eklendi. EditMode test sayısı
49'dan **76'ya** çıktı (76/76 geçiyor). Geliştirme sürecinde gerçek Play Mode testinde ÜÇ ayrı
hata bulunup düzeltildi: (1) oyuncu-yapımı bir modülün ölçeklenmeden ÖNCE önbelleğe alınan
uzunluğu hiç güncellenmiyordu (elektrik tüketimini ve hareket hızını etkiliyordu); (2) bir
hattın kendi SNAP edildiği ekipmanla temasının "çakışma" sayılması (her snap tabanlı inşayı
yanlışlıkla reddediyordu); (3) (2)'nin ilk düzeltmesi tek-döşemeli rotalarda bitiş dışlamasını
hiç uygulamıyordu (bir makinenin/deponun boş girişine kısa bir hat snap etmeyi yanlışlıkla
reddediyordu). **(Kapanış-sonrası düzeltme, 2026-12-15) DÜZELTİLDİ**: `MachineController`/`OutputStorage`'ın
Input noktası artık `ConveyorConnectionFinder.IsInputOccupied` ile gerçek sahne-geneli
doluluk durumunu raporluyor (kullanıcının açık talimatıyla, Karar 1/2 kapsamına geri alındı).
Kök neden incelemesi ortaya çıkardı ki gerçek "dolu noktayı atla" snap engeli (`TryFindSnapTarget`)
bu kusurdan hiç etkilenmiyordu — o zaten Output.ConnectedTarget'ı sahne-geneli tarayarak doğru
çalışıyordu; gerçek kusur sadece `GetConnectionPoints()`'in kendi döndürdüğü bilgi amaçlı
`IsConnected` değeriydi. EditMode test sayısı 76'dan **84'e** çıktı (84/84 PASS). Tam 42
senaryolu kabul tablosu, performans ölçümleri ve adım adım manuel kabul testi
`docs/PROJECT_STATUS.md`'deki "Aşama 13C — NİHAİ RAPOR" bölümünde (Bölüm 13'te düzeltme detayı).

**Aşama 13C.7 (dikişsiz dinamik konveyör mesh'i + akıllı ürün yerleştirme, 2026-12-21) EK
olarak TAMAMLANDI.** Kullanıcının onayladığı iki yeni karar: (1) her modülün görsel temsili artık
`ConveyorCurveCalculator`'ın ürettiği gerçek Bezier eğrisi örnekleri/teğetlerinden inşa edilen
dikişsiz bir "ribbon" mesh (`ConveyorBeltMeshBuilder`, yeni saf statik sınıf) — eski faceted
düz-kutu-zinciri kusuru (eğri eklemlerinde boşluk/çentik) KÖKTEN düzeltildi (komşu modüllerin
sınır köşe noktaları artık bit-eşdeğer, EditMode testiyle kanıtlandı), mekanik `ConveyorSegment`
davranışı hiç değişmedi; (2) oyuncu elinde konveyöre uygun bir ürün tutarken mevcut G tuşuyla,
baktığı konveyörün hedeflenen noktasına (her zaman hattın başı DEĞİL) ürünü akıllıca
yerleştirebiliyor (`PlayerInteractor.TryPlaceOnConveyor`, `ConveyorSegment.
TryAcceptAtProgress`/`ComputeProgressFor`/`CanAcceptItemNow`) — normal fiziksel bırakma, menzil/
engel/dolu-hedef/güç-kesintisi davranışları değişmedi. Geliştirme sırasında canlı MCP Play Mode
testinde gerçek bir **çifte sahiplik hatası** bulunup düzeltildi: ilk uygulama, ürünü oyuncunun
elinden bırakmadan `TryAcceptAtProgress`'i çağırıyordu — `CarryableItem.BeginAutomatedTransport`'un
(13C.7'den bağımsız, önceden var olan) `if (IsHeld) return;` koruması bu çağrıyı sessizce
atlıyor, segment dolu görünürken ürün hâlâ oyuncunun elinde kalıyordu; düzeltme, `item.Drop()`'u
önce occupancy/güç kapısını (`CanAcceptItemNow()`) ürüne dokunmadan kontrol edip SONRA çağırarak
atomikleştirdi. Çoklu oyunculu akıllı yerleştirme bilinçli olarak kapsam dışı bırakıldı
(multiplayer'da davranış değişmedi, boşluk 13D/13E'ye yeni bir iş kalemi olarak not edildi).
EditMode test sayısı 84'ten **111'e** çıktı (111/111 PASS). Tam ayrıntı, canlı test tablosu ve
performans ölçümleri `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin 13. Bölümünde.

**Aşama 13C.8 (manuel konveyör eğrilik kontrolü, 2026-12-21) EK olarak TAMAMLANDI.** Kullanıcı,
13C.7 manuel testleri sırasında, her iki ucu da boş alana bırakılan bir konveyörün HER ZAMAN
dümdüz kaldığını (eğri sadece snap zorunlu teğetleri veya çakışma kaynaklı alternatif rota
üzerinden oluştuğunu) fark etti — bu, "tamamen serbest eğrili konveyör" kararının henüz tam
karşılanmadığı anlamına geliyordu. Çözüm: `ConveyorCurveCalculator.Calculate`'e opsiyonel
`manualCurvatureDegrees` parametresi eklendi — snapsız bir ucun fallback teğeti artık düz kiriş
değil, kiriş yönünün ±θ (başlangıçta +θ, bitişte −θ) döndürülmüş hali; snap edilmiş teğetler
`ResolveTangent`'in fallback'e hiç bakmaması sayesinde yapısal olarak etkilenmiyor, ayrı bir
"koru" kontrolü YAZILMADI. Paralel bir rota sistemi oluşturulMADI — aynı tek kübik Bezier.
Yeni kontroller (sadece inşa modunda, bitiş noktası seçimi sırasında): Q/R eğriliği sola/sağa
ayarlar (tek dokunuş 4°, basılı tutma 45°/sn), T anında sıfırlar (eski otomatik rota
davranışına döner). Canlı önizleme (mesh/maliyet/çakışma/dönüş-yarıçapı/alternatif-rota)
hiçbir ek kod olmadan otomatik güncelleniyor, çünkü değer zaten her frame yeniden hesaplanan
`Calculate` çağrısına giriyor. EditMode test sayısı 111'den **120'ye** çıktı (120/120 PASS).
Canlı MCP Play Mode testinde: gerçek Q/R basılı-tutmayla sol/sağ eğrilik, snap edilmiş uçta
zorunlu teğetin 3 farklı eğrilik değerinde birebir korunması, aşırı eğrilikte mevcut min-dönüş-
yarıçapı kuralıyla reddedilme, önizleme=gerçek inşa edilen mesh birebir eşleşmesi, gerçek
`MetalSheet` ile eğrili hatta uçtan uca taşıma, eğrili hatta G akıllı yerleştirme regresyonu
(çifte sahiplik yok), Esc iptalinde para kaybı yok — hepsi doğrulandı (T'nin gerçek tuş-kenarı
testi, bu ortamın bilinen `wasPressedThisFrame` sınırlaması nedeniyle sadece kod incelemesiyle
doğrulandı, PASS olarak işaretlenmedi). Tam ayrıntı ve canlı test tablosu
`docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin 14. Bölümünde.

**Aşama 13C.9 (yön değiştirme hotfix, 2026-12-22) EK olarak TAMAMLANDI.** Kullanıcı 13C.7/13C.8'i
gerçek klavye/fare ile test etti: 12/13 PASS, tek hata yön değiştirmeydi ("Yönü değiştirdikten
sonra yön değişmiyor, çalışmayı bırakıyor."). Canlı MCP Play Mode ile kanıtlanan kök neden:
`ConveyorLineReversal`/`ReverseOwnDirection`'ın kendisinde HİÇBİR hata yoktu (tek/çok segment/
eğrili hatlarda gerçek taşımayla tekrar tekrar doğrulandı) — asıl sorun, serbest bir hattın
gerçek açık ucuna ulaşan bir ürünün `ConveyorSegment.TryHandOff`'ta "alıcı yok" durumunun "alıcı
meşgul" durumuyla aynı şekilde ele alınıp sonsuza dek `IsAutomated=true` tutulmasıydı —
`CarryableItem.CanInteract()`'ın `!IsAutomated` şartı yüzünden oyuncu bu ürünü asla geri
alamıyor, segment sonsuza dek dolu kalıyor, reversal kendi (doğru) "dolu hat değiştirilemez"
kuralıyla sonsuza dek reddediliyordu. Düzeltme: `CarryableItem.ReleaseFromDeadEnd()` (mevcut
private `EndAutomatedTransport()`'u saran yeni bir public sarmalayıcı — Aşama 13D'nin teknik
planında zaten not edilen "bu metot private, fiziksel bırakma için yeni bir yol gerekiyor"
bulgusunun DAR, bu hotfix'e özel bir çözümü; 13D'nin kendi sökme/iade akışının genel ihtiyacını
TAM karşılamıyor, o hâlâ ayrı bir iş kalemi) + `ConveyorSegment.TryHandOff`'un `_nextReceiver ==
null` dalı artık bunu çağırıyor. Düzeltme sırasında canlı testte İKİNCİ bir hata bulundu: serbest
bırakılan ürün tam kendi segmentinin algılama kutusunun içine düştüğü için anında yeniden
yutuluyordu (sonsuz döngü) — yeni `_lastReleasedOccupant` alanıyla kırıldı. Kullanıcının 13
kabul testinin tamamı gerçek input zincirine olabildiğince yakın şekilde PASS (gerçek
`CuttingMachine`'den üretilmiş kesilmiş metalle dahil). Sahne-gömülü 3 segment her zaman gerçek
bir alıcıya sahip olduğu için bu düzeltme onlarda hiç tetiklenmiyor — mevcut üretim hattında
sıfır davranış değişikliği. EditMode test sayısı 120'den **128'e** çıktı (128/128 PASS, +8 yeni
test — `ConveyorLineReversal` için 13C.3'ten beri ilk kez EditMode kapsaması eklendi). Tam
ayrıntı `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin 15. Bölümünde. (13C'nin genel kapanışı
13C.10'dan sonra, 2026-12-22'de kullanıcı tarafından onaylandı — bkz. aşağıdaki paragraflar.)

**Aşama 13C genel kapanış denetimi (2026-12-22, aynı gün) EK olarak TAMAMLANDI.** Kullanıcı
13C.7/13C.8/13C.9'un tüm manuel testlerini onayladıktan sonra, genel kapanış öncesi son bir
otonom denetim istedi: Hall B'de taze, hiç bağlanmamış bir `CuttingMachine`+`RawMaterialFeeder`+
`OutputStorage` üçlüsü kurulup gerçek `ConveyorPlacementController` kod yoluyla bağlandı (4/4
`MetalSheet`→işlenip→4/4 `CutMetalPart`→depo, kayıp yok) — eski 42 maddelik tablonun #8/#9/#10
koşullu PASS'leri artık gerçek, taze test ile kanıtlanmış durumda. Elektrik kesintisi/geri gelme,
alternatif rota, maliyet eşleşmesi, alan/sınır reddi, sipariş kabul→paketleme→sevkiyat→ödül,
ekonomi/elektrik-yükseltme/fabrika-genişletme, metal/kutu/kesilmiş-parça alma-bırakma — hepsi
gerçek metot çağrılarıyla yeniden doğrulandı, hepsi PASS (power-outage testinde ilk yöntem
yanlış sonuç verdi — `PowerManager` asla zaten-verilmiş bir izni kendiliğinden geri almıyor,
`ReleasePower` ile düzeltildi — `PowerManager`'da hata yok, test yöntemi hatasıydı). Bu denetim
sırasında "makine çıkışına canlı snap erişilemezliği" (zeminden 1.45m yukarıdaki Output'a hiçbir
floor-raycast asla ulaşamıyor) ve "serbest eğim sadece yatay, dikey YOK" bulundu, o anda
pre-existing/bilinçli-kapsam-dışı olarak işaretlenip DÜZELTİLMEDİ. Tam ayrıntı
`docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin 16. Bölümünde.

**Aşama 13C.10 (makine çıkışı snap hotfix, 2026-12-22, aynı gün) EK olarak TAMAMLANDI.**
Kullanıcı yukarıdaki bulguyu tasarım sınırı değil **temel oynanış hatası** olarak değerlendirip
düzeltilmesini istedi. Kök neden: `ConveyorPlacementController.TryRaycastFloor` sadece zemine
bakan bir raycast kabul ediyor, snap araması da o zemin NOKTASINDAN 0.75m içinde arıyor — bir
makinenin Output'u zeminden 1.45m yukarıda olduğundan bu mesafe hiçbir zaman 0.75m'nin altına
inemiyordu; ayrıca Output (1.45m) ile Input (0.70m) farklı yükseklikte olduğundan,
`ConveyorCurveCalculator`'ın flat ±0.05m yükseklik kuralı snap çözülse bile her bağlantıyı
reddederdi. Düzeltme (ikisi de dar kapsamlı, yeni bir "dikey eğim sistemi" DEĞİL): (1) yeni
`ConveyorConnectionFinder.TryFindSnapTargetAlongRay` — aynı 0.75m yarıçap, ama mesafe bir zemin
noktasından değil doğrudan kamera IŞININDAN ölçülüyor; `ConveyorPlacementController.
TryAcquirePoint`/`HasLineOfSight` bunu bir görüş-hattı kontrolüyle birleştirip bulamazsa
13C.10-öncesi zemin-bazlı akışa aynen dönüyor; (2) `ConveyorCurveCalculator`'ın flat yükseklik
duvarı `MaxHeightPerHorizontalMetre=0.5` (yatay her metre başına en fazla 0.5m fark, ~26.6°) ile
değiştirildi — mevcut tam-3D Bezier matematiği hiç değişmedi, sadece onu reddeden kapı gevşetildi,
`ConveyorRouteCalculator` dokunulmadı. Hall B'de taze ekipmanla canlı doğrulandı: zemine hiç
değmeyen saf yatay bakışla makinenin Output'una direkt snap (eskiden kanıtlanmış imkânsızdı),
düz+eğimli ve eğrili+eğimli bağlantı, gerçek kesilmiş metal aktarımı, dolu-nokta koruması,
duvar-arkası-snap reddi (tersine çevrilebilir), düz-zemin regresyonu, Alt-kapatma (kod
incelemesiyle). EditMode test sayısı 128'den **141'e** çıktı (141/141 PASS). Tam ayrıntı
`docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin 17. Bölümünde.

**Aşama 13C — GENEL KAPANIŞ (2026-12-22, kullanıcı onayıyla).** Kullanıcı 13C.10'un manuel
testlerini tamamladı: makine çıkışına snap/makine girişine snap/yükseklik farkı/otomatik ürün
aktarımı **PASS**; depoya aktarım kullanıcı tarafından manuel test EDİLMEDİ (dayanak: Bölüm
17.3'teki önceki canlı MCP teknik testi, PASS — bu iki tür sonuç ayrı tutuluyor, biri diğerinin
yerine geçmiş gibi gösterilmiyor). 13C.7/13C.8/13C.9'un manuel kabul testleri de daha önce ayrı
ayrı onaylanmıştı. **Aşama 13C (13.0 → 13C.10) ARTIK TAMAMEN KAPALI.** Kullanıcının giriş/çıkış
soketlerinin görsel belirginliği hakkındaki geri bildirimi (fiziksel soket, bağlantı rengi, yön
oku, standart ölçü, inşa-modu vurgulama — adaylar, tasarım kararı grafik aşamasında) `docs/
ROADMAP.md`'nin Aşama 21 notuna kaydedildi. Tam ayrıntı `docs/PROJECT_STATUS.md`'deki "Aşama
13C — GENEL KAPANIŞ" bölümünde.

**Aşama 13D (konveyör sökme/iade + multiplayer host-authoritative üretim) — Tasarım onaylandı
— teknik plan hazır (ikinci, derinlemesine denetim turu da TAMAMLANDI, 2026-12-16) — 13C'nin
genel kapanışı artık tamamlandı (yukarı bakın), ama 13D implementasyonu henüz BAŞLAMADI.**
İkinci tur önemli bulgular: para iadesi için kesin/
deterministik "en büyük kalan" dağıtım algoritması tasarlandı (kullanıcının $3,33×3=$9 yuvarlama
örneği çözüldü); `CarryableItem.EndAutomatedTransport()`'un private olması ve `ConveyorSegment.
ClearOccupant()`'ın occupant'ı SİLMESİ nedeniyle fiziksel bırakma için YENİ, ayrı metotlar
gerektiği netleşti (mevcut Save/Load metodu bu amaçla KULLANILAMAZ); client-taraflı bağımsız
üretimin salt görsel değil gerçek bir "gölge simülasyon" olduğu doğrulandı; late join'in dinamik
segmentler NetworkObject.Spawn edildiği an NGO'nun kendi mekanizmasıyla "bedava" çalışacağı
belirlendi; mevcut `reqId`'nin GERÇEKTE hiçbir tekrar-işleme koruması sağlamadığı tespit edildi.
Tam ayrıntı `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin "EK (V2)" bölümünde.

Kullanıcının onayladığı yedi tasarım kararı (hibrit sökme, fiziksel ürün düşürme, %100 gerçek maliyet iadesi, akıllı
bağlantı/backpressure yönetimi, varsayılan eşit yetki + host kısıtlayabilir, host kontrollü
hibrit senkronizasyon, akıllı çakışma yönetimi + atomik işlemler) ve bunların tam teknik
hazırlığı (kod denetimi, mimari öneri, alt aşama sıralaması 13D.0-13D.7, numaralandırılmış
kabul testleri) `docs/STAGE_13D_TECHNICAL_PLAN.md`'de. **Henüz implementasyon YAPILMADI** —
bu sadece salt-okunur bir teknik hazırlık oturumuydu, hiçbir kaynak kod/sahne/prefab/proje
ayarı değişmedi. Öne çıkan bulgular: (1) konveyör veri modeli (`InstanceId`/`SourceDefinitionId`/
`LineId`/`PurchaseCost`/`RefundClaimed`/`TryMarkRefunded`) Aşama 13A'dan beri 13D için hazır
bekliyor, sadece kullanılmayı bekliyor; (2) `ConveyorLineReversal` (13C.3), LineId-bazlı atomik
toplu işlem için doğrudan şablon alınabilecek, çalışan bir örnek; (3) `ConveyorSegment`/
`RawMaterialFeeder`/`OutputStorage` hâlâ TAMAMEN ağa bağlı değil (doğrulandı, CLAUDE.md'nin
eski iddiası hâlâ geçerli) — host-authoritative üretime geçiş, `NetworkMachineController`'ın
zaten kanıtlanmış "HasPower hep false → client simülasyonu inert" desenini genişletecek;
(4) konveyör inşası bugün sadece host'ta YEREL çalışıyor, hiçbir RPC/NetworkObject yolu yok
(`ConveyorPlacementController.BeginBuildMode`'un kaba `IsServer` kontrolü) — makine
yerleştirmenin (`NetworkEconomyBridge.ExecutePlacementOnServer`) kanıtlanmış Request→
ServerRpc→ClientRpc şablonu doğrudan genişletilecek; (5) segment-bazlı maliyet toplamı ile
tüm-hat maliyeti matematiksel olarak eşit (`ComputeCost` doğrusal, sabit terim yok) ama
yuvarlamanın SADECE toplamda, TEK SEFERLİK yapılması gerekiyor (aksi halde kısmi/tam sökme
iadeleri 1-2 birim sapabilir). Ayrıntı ve tam risk listesi plan belgesinde.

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
4. **`docs/STAGE_13D_TECHNICAL_PLAN.md`** (2026-12-16) — Aşama 13D'nin (konveyör sökme/iade +
   multiplayer host-authoritative üretim) onaylanmış yedi tasarım kararı, kod tabanı denetimi,
   mimari öneri, alt aşama sıralaması (13D.0-13D.7) ve numaralandırılmış kabul testleri.
   13D implementasyonu BAŞLAMADI — 13C'nin genel kapanışı tamamlandı (2026-12-22), ama 13D'ye
   başlamak için kullanıcının ayrı bir onayı/talimatı gerekir.

Yeni bir aşamaya başlamadan önce bu dosyalar + ilgili mevcut script'ler okunmalı (mümkünse
Unity MCP ile sahnenin/Hierarchy'nin kendisi de incelenmeli); `docs/PROJECT_STATUS.md` her
aşama tamamlandığında güncellenmelidir.
