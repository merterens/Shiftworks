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

### Çalışma Düzeni — MCP-First Otonom Test + Ertelenen Manuel Testler (2026-12-22'den itibaren kalıcı kural)
Kullanıcı kapsamlı manuel testleri asset ve grafik entegrasyonu sonrasına erteledi:
- İlerleme **MCP-first otonom testlerle** sağlanır (EditMode + gerçek Unity MCP Play Mode,
  reflection/doğrudan metot çağrısı) — bu, bir önceki maddenin (13C otonom kabul turu)
  genelleştirilip kalıcı hale gelmiş hâli.
- **Gerçek klavye/fare girdisiyle manuel test yapılmadığında bu asla "PASS" olarak yazılmaz** —
  her zaman "kod incelemesiyle doğrulandı" / "MCP reflection ile doğrulandı" gibi açıkça
  ayrıştırılmış bir etiketle kaydedilir.
- Ertelenen gerçek manuel testler, aşama bazlı biriktirilerek `docs/DEFERRED_MANUAL_TESTS.md`
  dosyasında tutulur (üzerine yazılmaz, her aşama kendi listesini ekler).
- Kullanıcıya yalnızca **zorunlu müdahale** (onay/karar gerektiren) veya **kritik engel**
  durumlarında danışılır — rutin ilerleme kendiliğinden devam eder.
- **Commit/push onay kuralı değişmedi** — hâlâ sadece kullanıcı açıkça istediğinde yapılır.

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

**Aşama 13D (konveyör sökme/iade + multiplayer host-authoritative üretim) — 13D.0'dan 13D.7'ye
kadar implementasyon TAMAMLANDI (2026-12-22). Durum: Teknik implementasyon tamamlandı — gerçek
multiplayer (genuine iki-client wire testi) ve manuel kabul bekliyor** (2026-12-22 kapanış
kontrolü ile teyit edildi — bkz. aşağıdaki 13D.7 paragrafı ve `docs/DEFERRED_MANUAL_TESTS.md`).
13D.0 (teknik hazırlık/
denetim, aşağıdaki orijinal planlama metni), 13D.1 (tek-oyunculu sökme altyapısı — iki-kimlikli
LineId/OriginalBuildId modeli, `ConveyorCostApportionment`, `ConveyorLineSplit`,
`SimulationAuthority`, `ConveyorRemovalController`), 13D.2 (dolu hat sökme güvenliği —
`ReleaseOccupantForRemoval`, genelleştirilmiş `DetachUpstreamReference`), 13D.3 (multiplayer
inşa/sökme/yön-değiştirme — `NetworkConveyorBuildBridge`, `NetworkConveyorModuleSync`, host
doğrulaması, idempotency, oyuncu yetkileri — çok oyunculu dolu-hat sökme 13D.4'e kadar bilinçli
olarak ENGELLİ) ve **13D.4 (host otoriteli üretim simülasyonu)** hepsi MCP-first otonom
testlerle doğrulandı. 13D.4: `SimulationAuthority.IsAuthoritative` artık `ConveyorSegment.
Update/TryAcceptAtProgress`, `RawMaterialFeeder.Update`, `MachineController.Update/
TryAcceptInput/TryCollectOutput`, `OutputStorage.TryAccept/TryWithdraw`'ın HER BİRİNE açıkça
kablolandı (önceden sadece dolaylı/tek yollu `HasPower=false` sonucuna güveniliyordu) — artık
bir client kendi bağımsız üretim simülasyonunu asla çalıştıramıyor, sadece host'un gerçek
durumunu NetworkTransform/NetworkRigidbody üzerinden izliyor. Yeni `NetworkRawMaterialFeederSync`
(host'un oluşturduğu her ham maddeyi `NetworkObject.Spawn` eden ince eşlik bileşeni, `NetworkMachineController.
SpawnPendingOutputIfNeeded`'ın aynı deseni — önceden ham madde HİÇ ağa açılmıyordu). Yeni
`NetworkConveyorBuildBridge.RequestPlaceOnConveyor` (host doğrulamalı/atomik G-tuşu akıllı
yerleştirme RPC'si) `PlayerInteractor.RequestDrop`'un önceden her zaman düz fiziksel bırakma
yapan (akıllı yerleştirmeyi tamamen atlayan) çok oyunculu açığını kapattı. Ürün sahipliği
artık host-otoriteli olduğundan, 13D.3'ün geçici "çok oyunculu modda dolu hat sökülemez"
engeli KALDIRILDI — `NetworkConveyorBuildBridge.ExecuteRemoveOnServerCore` artık dolu bir
hattı reddetmek yerine `ConveyorSegment.ReleaseOccupantForRemoval()` ile occupant'ı host
tarafından fiziksel dünyaya bırakıp sonra söküyor (tek-oyunculu `ConfirmRemoval`'ın aynı sırası).
EditMode test sayısı 169'dan **179'a** çıktı (179/179 PASS — 10 yeni test, authority-gate'lerin
hem "bloklanır" hem "host/tek-oyunculuda bozulmaz" tarafını kapsıyor; `RawMaterialFeeder.Update`/
`OutputStorage.TryWithdraw`'ın başarı yolu, Instantiate()'in bu EditMode test ortamında Awake()'i
tetiklemediği doğrulanan bir ortam sınırlaması nedeniyle sadece gerçek MCP Play Mode ile
doğrulandı, EditMode'da test edilMEDİ). Gerçek MCP Play Mode'da (host-only, tek Unity süreci)
doğrulanan senaryolar: feeder→conveyor→machine→storage tam üretim zinciri (5/5 ham madde gerçekten
`NetworkObject.Spawn` edildi, hepsi işlendi), host-local G-tuşu akıllı yerleştirme (kabul VE dolu-
hedef reddi — reddedilince ürün elde atomik olarak kaldı), dolu hat sökme (önceden reddedilen
senaryo artık başarıyla sökülüp ürünü serbest bırakıyor — serbest kalan ürün mevcut, değiştirilmemiş
`TryAutoDetectDroppedItem` tarafından anında yeniden yutulup üretime geri döndü, kayıp/çoğalma yok).
Gerçek iki-taraflı (host+ayrı client) RPC/wire-serialization testi 13D.3'te olduğu gibi YAPILMADI —
bu sınır 13D.7 entegrasyon planında açık madde olarak kalıyor. Commit/push YAPILMADI (kullanıcının
açık talimatı bekleniyor). Tam ayrıntı `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-19 bölümünde.

**13D.5 (client görsel senkronizasyonu ve late join, 2026-12-22) EK olarak TAMAMLANDI.** Kullanıcının
talimatı üzerine önce mevcut NGO altyapısı denetlendi: oyuncu-yapımı segmentlerin geometrisi/
kimliği/topolojisi (`NetworkConveyorModuleSync`'in kendi `NetworkVariable`'ı) ve ürünlerin
konumu/sahiplik durumu (`NetworkTransform`/`NetworkRigidbody`/`NetworkCarryableItem`'ın
`_syncedUnavailable` NetworkVariable'ı) zaten NGO'nun standart spawn-senkron davranışıyla late
join'de "bedava" doğru geliyor — **hiçbiri için yeni bir senkron sistemi YAZILMADI** (talimatın
kendi "çakışan transform senkronizasyon sistemleri oluşturma" şartına uyularak). Canlı MCP ile
`MetalSheet` prefabının gerçek `NetworkTransform` ayarları da doğrulandı: `Interpolate=true`,
`PositionThreshold=0.001`, `PositionMaxInterpolationTime=0.1s` — talimatın istediği "host
güncellemeleri arasında client-taraflı görsel interpolasyon" zaten NGO'nun kendi yerleşik
mekanizmasıyla etkin durumda, ek kod gerekmedi. Bu denetim gerçek, önceden bilinmeyen İKİ boşluk
ortaya çıkardı, ikisi de düzeltildi: (1) **`ReversalVersion` parite hatası** —
`NetworkConveyorModuleSync.ApplyLocally`'nin eski mantığı ("versiyon değiştiyse BİR kez
`ReverseOwnDirection()` çağır") yanlıştı, çünkü `ReverseOwnDirection()` bir ANAHTAR (iki kez
çağrılırsa orijinaline döner) — late-join'de `_lastAppliedReversalVersion=0`'dan gerçek ÇİFT
sayılı bir geçmişe (net değişmemiş) tek sıçrayışla atlayan bir client'ı YANLIŞLIKLA çevirirdi;
aynı hata, host aynı hattı bir ağ tick'i içinde iki kez çevirirse ZATEN BAĞLI bir client için de
gerçekleşebilirdi (`NetworkVariable` sadece tick başına son değeri gönderir). Düzeltme: yeni
`public static bool ShouldReplayReversal(int lastApplied, int newVersion)` — ham versiyon
farkı yerine TEK/ÇİFT pariteye bakıyor. Canlı MCP Play Mode ile GERÇEK bir oyuncu-yapımı hat
üzerinde kanıtlandı: host'un kendi 2 gerçek çevirmesi sonrası (net değişmemiş), bir late-join
simülasyonu (`_lastAppliedReversalVersion` sıfırlanıp güncel veri yeniden uygulanarak) segmenti
YANLIŞLIKLA çevirmedi (eski kod çevirirdi); 3. gerçek çevirmeden sonra (net değişmiş) aynı
simülasyon DOĞRU şekilde bir kez çevirdi — gerçek `startPoint`/`endPoint` private alan
referansları okunarak doğrulandı. (2) **Late-join'de iki NetworkObject-dışı boşluk** — sahne-
gömülü (NetworkObject'siz) başlangıç segmentlerinin sökülmesi SADECE tek-seferlik bir
`DestroySceneObjectClientRpc` ile duyuruluyordu (bu RPC'den SONRA bağlanan bir client hiç
öğrenemezdi) ve dinamik-olmayan bir sahibin (feeder/sahne-segmenti/makine) bağlantı değişikliği
de SADECE tek-seferlik bir `ApplyUpstreamWiringClientRpc` ile duyuruluyordu (13D.3'ün kendi
bilinen, belgelenmiş boşluğu). Düzeltme: yeni `NetworkConveyorBuildBridge.SendLateJoinSnapshot`
— `NetworkManager.OnClientConnectedCallback`'e host-taraflı kaydolup (host'un kendi client'ı
hariç), her yeni client'a HEDEFLİ, TEK SEFERLİK bir `LateJoinSnapshot` (yeni
`INetworkSerializable` struct) gönderiyor: sökülmüş başlangıç segmentlerinin adları (host'un
kendi kalıcı `_removedStarterSegmentNames` kümesi) + her dinamik-olmayan sahibin GÜNCEL
bağlantısı (yeni `public static GatherNonSyncedWiring(...)` ile canlı sahne durumundan TAZE
yeniden türetiliyor — artımlı defter tutma YOK, projenin "her yöntem taze sahne durumuna karşı
yeniden doğrulamalı" ilkesiyle tutarlı). Oyuncu-yapımı bir segment bilinçli olarak hariç
tutuluyor (kendi `NetworkConveyorModuleSync`'i zaten late-join'de ücretsiz doğru geliyor —
tekrarı gereksiz olurdu). `PushReceiverUpdate`/`ApplyUpstreamWiringClientRpc` yeni paylaşılan
`BuildWiringEntry`/`ApplyWiringEntry` yardımcılarını kullanacak şekilde yeniden düzenlendi
(canlı broadcast ve late-join anlık görüntüsü asla birbirinden sapamaz). EditMode test sayısı
179'dan **195'e** çıktı (16 yeni test — parite mantığı için 7 parametrize durum +
`GatherNonSyncedWiring` için 6 sahne-durumu testi + `BuildWiringEntry`/`ApplyWiringEntry`'nin
sahne-adı yolu için 2 round-trip testi + sabit testler; `NetworkObjectReference` yolu ve gerçek
RPC dağıtımı EditMode'da test EDİLMEDİ, sadece gerçek MCP Play Mode ile). Gerçek MCP Play
Mode'da (host-only) doğrulanan senaryolar: `GatherNonSyncedWiring`'in gerçek sahne durumundan
(feeder→Conveyor_In_1→Conveyor_In_2→CuttingMachine→Conveyor_Out_1→OutputStorage) doğru 5
kablolama kaydı üretmesi + İKİ oyuncu-yapımı test segmentinin doğru hariç tutulması; gerçek bir
başlangıç segmentinin (`Conveyor_In_1`) multiplayer sökme yoluyla sökülüp `_removedStarterSegmentNames`'e
eklenmesi; `SendLateJoinSnapshot`'ın TAM round trip'i — gerçek `NetworkObject.Spawn`'lı bir
host'un kendi client ID'sini HEDEFLEYEN gerçek bir `ClientRpc` dağıtımı üzerinden (bu, 13D.3/13D.4'ün
"gerçek `FastBufferWriter`/`FastBufferReader` round trip'i reflection'la inşa edilemiyor" diye
belgelediği sınırın ÖTESİNDE bir doğrulama — burada reflection'la bir buffer inşa EDİLMEDİ,
gerçek bir RPC gerçekten gönderilip gerçek NGO serileştirme/seri çözme koduyla işlendi), 0
konsol hatası, üretim zincirinin geri kalanının (balance/storage/machine state) bozulmadan
kalması. **Dürüstçe belirtilmesi gereken sınır**: bu round trip host'un kendi client ID'sini
hedefledi (gerçek ikinci bir client yok) — gerçek uzak-client wire-round-trip'i hâlâ
doğrulanamadı, 13D.7'nin açık maddesi olarak kalıyor. Ölçülen ağ yapılandırması (canlı paket
yakalama DEĞİL): `NetworkManager.NetworkConfig.TickRate=30`, `MetalSheet`'in `NetworkTransform`'ı
`PositionThreshold=0.001`/`PositionMaxInterpolationTime=0.1s` — konveyör üzerinde hareket eden
bir ürün pratikte her tick'te (30/sn) küçük bir delta gönderir, `LateJoinSnapshot` ise sadece
bir client bağlandığında TEK SEFER gönderilir (sürekli değil). Tam ayrıntı
`docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-20 bölümünde.

**13D.6 (atomik işlemler ve bağlantı güvenliği, 2026-12-22, aynı gün) EK olarak TAMAMLANDI.**
Kullanıcının 7 maddelik talimatı üzerine önce mevcut güvenlik altyapısı (EK-9, EK-18, EK-19,
EK-20) yeniden yazılmadan önce denetlendi: NGO'nun ServerRpc çağrılarını host'un ana thread'inde
SIRAYLA, gerçek paralellik OLMADAN işlemesi, projenin "her `Execute*OnServerCore` taze sahne
durumuna karşı yeniden doğrulamalı" ilkesiyle birleşince, talimatın listelediği "eşzamanlı
işlem" tehlikelerinin ÇOĞUNU (aynı konuma/bağlantı-noktasına eşzamanlı inşa, ortak bütçeyi aşan
eşzamanlı satın alma) kod değişikliği GEREKTİRMEDEN zaten güvenli kılıyor — canlı MCP'yle iki
farklı sahte `senderClientId` ardışık çağrılarak doğrulandı. Bu denetim GERÇEK, önceden
bilinmeyen İKİ boşluk ortaya çıkardı, ikisi de düzeltildi: (1) **`FindObjectsByType`/
`GameObject.Find`, `Destroy()`/`Despawn()` çağrısından SONRA bile AYNI frame içinde hâlâ
"bulunabilir"** — `ExecuteReverseOnServerCore`'un hat segmentlerini `FindObjectsByType` ile
tazeden topladığı için, az önce sökülmüş (ama henüz gerçekten yok edilmemiş) bir segmenti hâlâ
bulup ÜZERİNDE başarıyla yön değiştirebildiği canlı kanıtlandı (düzeltme öncesi: `removeOk=True`
sonrası aynı hat için reverse `reverseOk=True` döndü — reddedilmesi gerekirken); aynı boşluk
sahne-gömülü segmentlerde sökme-sonrası-ürün-yerleştirme (`ExecutePlaceOnConveyorOnServerCore`)
için de vardı (oyuncu-yapımı segmentler için bu zaten güvenliydi, çünkü oradaki
`NetworkObjectReference.TryGet` `Despawn()`'dan hemen sonra doğru `false` dönüyor). Düzeltme:
her iki metoda da yeni `ConveyorSegment.IsClaimedForRemoval` kontrolü eklendi — düzeltme sonrası
aynı senaryolar sırasıyla "Hat bulunamadı (sökülüyor)." ve "Hedef konveyör artık mevcut değil
(sökülüyor)." ile doğru reddediliyor, canlı kanıtlandı. (2) **Sahne-gömülü ($0) segmentlerin
çifte sökülmesine karşı hiçbir koruma yoktu** — mevcut `RefundClaimed`/`TryMarkRefunded` SADECE
ücretli/oyuncu-yapımı segmentleri korur, `TryMarkRefunded` $0 segmentler için her zaman `false`
döner ve `RefundClaimed`'i hiç set etmez. Yeni, evrensel `ConveyorSegment.IsClaimedForRemoval`/
`ClaimForRemoval()` eklendi — `ExecuteRemoveOnServerCore`'un İKİ AYRI AŞAMALI kullanımı (ÖNCE
seçimdeki HER hedef için salt-okunur kontrol, SONRA sadece `ValidateDistance` de geçtikten
sonra HER hedefi claim eden ayrı bir döngü — kısmi-claim-ama-hiç-sökülmeme hatasını yapısal
olarak engelliyor). Canlı kanıt: sahne-gömülü bir segmentin ikinci sökme isteği öncesi
`stillFindableByName=True` (guard'ın GERÇEKTEN gerekli olduğunu kanıtlıyor) ama yeni guard'la
doğru reddedildi ("Sökülemez: hedeflerden biri zaten başka bir işlemle sökülüyor."). Ayrıca:
`NetworkConveyorBuildBridge`'in 4 private `IdempotencyCache<TResult>`'ı (`_buildCache`,
`_removeCache`, `_reverseCache`, `_placeCache`) + `_permissions` sözlüğü artık yeni
`HandleClientDisconnected`/`PurgeClientState` (yeni `NetworkManager.OnClientDisconnectCallback`
aboneliği) ile ayrılan client için temizleniyor (talimatın "önbelleğin sınırsız büyümesini
engelle" maddesi) — canlı kanıt: sahte bir clientId için önce `Store`/`SetPlayerPermission`
ile dolduruldu, ikisi de VAR olduğu doğrulandı, `HandleClientDisconnected` çağrıldı, ikisi de
GİTTİĞİ doğrulandı (`foundAfter=False hasPermAfter=False`). Yeniden bağlanma, 13D.5'in
`SendLateJoinSnapshot`'ının HER yeni bağlanan client için koşulsuz tetiklenmesi sayesinde ek kod
gerekmeden çalışıyor (NGO ilk-katılımı yeniden-bağlanmadan AYIRT ETMİYOR, ve her yeniden
bağlanan oyuncu NGO'dan yepyeni bir `clientId` alıyor — projenin `ulong clientId`'nin ötesinde
kalıcı bir oyuncu-kimliği olmadığından bilinçli bir politika kararı: eski clientId'nin
girdilerini temizlemek yeterli, yeni clientId zaten temiz başlıyor). `ExecuteBuildOnServerCore`'a,
para harcandıktan (`TrySpend` başarılı) SONRA dünya mutasyonu (`BuildChain`/`SpawnAndSyncChain`)
TAMAMLANMADAN istisna fırlarsa `economyManager.AddFunds(cost)` ile iade eden bir try/catch
eklendi — **dürüstçe belirtilmesi gereken sınır**: denenen en belirgin tetikleyici
(`ConveyorDefinition.modulePrefab = null`) `ConveyorDefinition.IsValid()` tarafından `TrySpend`
çağrılmadan ÇOK ÖNCE zaten yakalandığından ("modulePrefab atanmamış"), bu try/catch GERÇEK bir
istisna ile canlı tetiklenerek kanıtlanamadı, sadece kod incelemesiyle doğrulandı (PASS olarak
işaretlenmedi). Son olarak, talimatın 5. maddesinin "host migration geliştirme" başlığı somut
olarak sadece "client güvenli şekilde ana menüye dönmeli ve anlaşılır bağlantı kesilme bildirimi
almalı" istiyordu — **gerçek host migration, projenin uzun süredir BİLİNÇLİ kapsam-dışı
kararıyla çelişeceğinden UYGULANMADI** (bu kapsam yorumu kullanıcıya önceden sorulmadı, burada
bildiriliyor); bunun yerine `MultiplayerConnectionUI.OnClientDisconnected`'a, `_transientTimer`
zaten bir "Bağlantıyı Kes" mesajı göstermiyorsa (yani gönüllü değil bir kopuşsa), savunmacı bir
`NetworkManager.Shutdown()` + net bir "Durum: Bağlantı kesildi (host oturumu sona erdi veya
bağlantı koptu)" mesajı eklendi (projenin ayrı bir ana menü sahnesi hiç yok, bu panel zaten
bağlantı giriş noktası) — bu SADECE kod incelemesiyle doğrulandı (host-only ortamda bu callback
hiç tetiklenemez, NGO onu sadece LOKAL client'ın kendi bağlantısı için ateşler); aynı paralel
desene sahip `SteamConnectionUI.cs` talimatın açık isteğiyle BİLİNÇLİ OLARAK dokunulmadı. EditMode
test sayısı 195'ten **202'ye** çıktı (202/202 PASS, +7 yeni — `IsClaimedForRemoval`/
`ClaimForRemoval` saf davranışı + `IdempotencyCache.Purge`, ikisi de NetworkObject/
NetworkManager gerektirmiyor, cache örneğinin kendi runtime type'ı üzerinden reflection'la
erişiliyor). Gerçek MCP Play Mode'da (host-only) 10 senaryo doğrulandı (tam liste
`docs/STAGE_13D_TECHNICAL_PLAN.md` EK-21.8'de). Gerçek iki-client wire-round-trip testi
13D.3/13D.4/13D.5'te olduğu gibi YAPILMADI — 13D.7'nin açık maddesi. Commit/push YAPILMADI
(kullanıcının açık talimatı bekleniyor). Tam ayrıntı `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin
EK-21 bölümünde.

**13D.7 (genel entegrasyon ve teknik kapanış denetimi, 2026-12-22, aynı gün) EK olarak
TAMAMLANDI.** Kullanıcının beş bölümlük talimatı üzerine otonom MCP-first kapanış denetimi.
**Kalan 13D.6 açıkları**: disconnected-player item-drop yeniden canlı doğrulandı (değişmedi);
yetki-bypass-via-reconnect yapısal sınırı (dormant `SetPlayerPermission` API hiçbir UI'dan
erişilemiyor + NGO'nun kalıcı olmayan `clientId`'si) dürüstçe belgelendi, DÜZELTİLMEDİ (kalıcı
kimlik sistemi gerektirir — Steam entegrasyonu hem stratejik karar hem bu denetimin kendi
talimatıyla kapsam dışı, bilinçli karar); build-rollback zinciri üç katmana genişletildi
(`ConveyorPlacementController.PlaceModule`'a prefabın `ConveyorSegment`'siz olma durumuna karşı
savunma, `BuildChain`'in çok-döşemeli rollback'i, `ExecuteBuildOnServerCore`'un segment/
NetworkObject temizliği) ve GERÇEK bir kontrollü hata enjeksiyonuyla (geçici bir kırık prefab
ASSET'i: `PrefabUtility.SaveAsPrefabAsset` ile oluşturulup `ConveyorShopTerminal.Definition.
modulePrefab`'a geçici takıldı) canlı doğrulandı — tam para iadesi, sıfır orphan segment; 13D.6'nın
"istisna canlı tetiklenemedi" notu böylece ÇÖZÜLDÜ. İdempotency önbelleğinin tek bir uzun-bağlı
client için 64-girdi sınırını aştığı HİÇBİR durumda görülmedi (100 depolamada en eski 36'sı
tahliye edildi), yeni bir EditMode testiyle kalıcı hale getirildi. **Tek-oyunculu genel
regresyon** (`WorkshopPrototype.unity`, canlı MCP Play Mode): düz/eğrili/eğimli inşa, makine/
feeder/depo bağlantıları, akıllı yerleştirme+fiziksel bırakma, tam otomatik üretim zinciri,
elektrik kesintisi+toparlanma, backpressure (sıfır kayıp), yön değiştirme, tekli/tüm-grup/dolu-
hat sökme, iade, ekonomi/sipariş/genişletme — hepsi Gerçek teknik PASS. Bu sırada naif bir
manuel sökme denemesi (gerçek `ConfirmRemoval` akışını atlayarak) GERÇEK bir dangling-interface-
referansı (`_nextReceiver`) ürettiği CANLI kanıtlandı — 13D.3'ün kendi tasarım notunun ("arayüz
tipli alanlar Unity'nin fake-null'undan yararlanamaz") doğruluğunu teyit etti; gerçek
`ConfirmRemoval` akışıyla (DetachUpstreamReference + TryMarkRefunded + Destroy +
ConveyorLineSplit.ReassignLineIdsAfterRemoval) düzeltilip doğru tamamlandı. **Multiplayer genel
entegrasyon**: genuine iki-client wire-testi bu turda da teknik engel nedeniyle YAPILAMADI
(`com.unity.multiplayer.playmode` paketi kurulu değil — yeni paket eklemek kullanıcı onayı
gerektirir; projede headless/komut-satırı client-bağlanma mekanizması yok; bu oturumda ikinci bir
native pencereyi sürecek computer-use aracı da yok) — host-only build/reverse/remove döngüsü,
disconnect-purge, `GatherNonSyncedWiring` bugünkü değişikliklerden sonra yeniden doğrulandı
(Host-only PASS, genuine multiplayer PASS olarak SUNULMADI). **Performans**: 6/56/106/206
segmentte Editör içi ölçüm (~2.0-2.7ms/frame, Gen0 GC çok düşük) — Editör'ün kendi gürültüsü bu
ölçekte gerçek per-segment trendi gölgelediğinden, temiz sinyal için standalone build gerektiği
dürüstçe not edildi (tahmin edilerek PASS yazılMADI). EditMode test sayısı 202'den **205'e**
çıktı (205/205 PASS, +3 yeni: `Stage13D7_ClosureAuditTests`). Bu denetimde otonom düzeltilen
kritik hata YOK (rollback zinciri ilk denemede doğru çalıştı). Commit/push YAPILMADI. **13E'ye
BAŞLANMADI.** Steam sistemlerine/gerçek kayıt dosyalarına dokunulmadı. Tam ayrıntı ve madde-bazlı
kategorizasyon `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-22 bölümünde; ertelenen manuel testler
`docs/DEFERRED_MANUAL_TESTS.md`'nin "Aşama 13D.7" bölümünde.

Aşağıdaki metin, 13D.0-13D.3'ün implementasyonlarından ÖNCEKİ orijinal tasarım/teknik-hazırlık
oturumunun değişmemiş kaydıdır (tarihsel referans olarak korunuyor):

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
4. **`docs/STAGE_13D_TECHNICAL_PLAN.md`** (2026-12-22, EK-22 ile güncel) — Aşama
   13D'nin (konveyör sökme/iade + multiplayer host-authoritative üretim) onaylanmış yedi
   tasarım kararı, kod tabanı denetimi, mimari öneri, alt aşama sıralaması (13D.0-13D.7) ve
   numaralandırılmış kabul testleri. **13D.0-13D.7 implementasyonu TAMAMLANDI (2026-12-22) —
   Teknik implementasyon tamamlandı, gerçek multiplayer ve manuel kabul bekliyor** — bkz.
   yukarıdaki "Aşama 13D" bölümü. Aşama 13E'ye başlamak için kullanıcının ayrı bir onayı/
   talimatı gerekir.

Yeni bir aşamaya başlamadan önce bu dosyalar + ilgili mevcut script'ler okunmalı (mümkünse
Unity MCP ile sahnenin/Hierarchy'nin kendisi de incelenmeli); `docs/PROJECT_STATUS.md` her
aşama tamamlandığında güncellenmelidir.
