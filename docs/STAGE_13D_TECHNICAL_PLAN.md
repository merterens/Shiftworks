# Aşama 13D — Teknik Hazırlık ve Mimari Plan

**Durum: Tasarım onaylandı — teknik plan hazır — 13C manuel kabulü ve kapanışı bekleniyor.**
13D'ye henüz başlanmadı. Bu belge yalnızca planlama içindir; hiçbir kaynak kodu, sahne,
prefab veya proje ayarı bu oturumda değiştirilmedi (bkz. Bölüm 22 ve oturum sonu özeti).

Bu plan **salt-okunur kod incelemesine** dayanıyor. Her bulgu ya `dosya:satır` referansıyla
**doğrulanmış** (kodu gerçekten okudum) ya da açıkça **varsayım/öneri** olarak işaretli.
Hiçbir uygulama yapılmadı; aşağıdaki hiçbir madde "tamamlandı" değildir.

---

## 1. Mevcut proje durumu

- Aşama 13C (13C.0-13C.6) kod+test seviyesinde tamamlandı, artı 2026-12-15 tarihli
  kapanış-sonrası düzeltme (MachineController/OutputStorage'ın Input doluluk raporlaması).
  **84/84 EditMode PASS** (son doğrulanmış sonuç — bu oturumda yeniden çalıştırılmadı, kota
  talimatı gereği).
- 13C **gerçek oyuncu girdisiyle manuel kabul testini bekliyor** — kapanmadı.
- Hiçbir commit/push yapılmadı. `git status` bu oturumun başında doğrulandı: 13 değiştirilmiş
  + 14 yeni (script+.meta) dosya + `Assets/Resources.meta`/`Assets/Screenshots/` (13C'ye ait
  değil, önceki bir işlemden kalma, dokunulmadı). Bkz. Bölüm 22.
- Unity MCP bağlantısı bu oturumda doğrulandı (çalışıyor).
- 13D implementasyonu **başlamadı**. Bu belge sadece hazırlıktır.

---

## 2. Onaylanan yedi tasarım kararı (özet — tam metin kullanıcının orijinal talimatında)

1. **Hibrit sökme**: tek segment VEYA tüm hat (LineId bazlı), F/Tab/Sol-tık/Esc (kesinleşmemiş).
2. **Fiziksel ürün düşürme**: sökülen bant üzerindeki ürün silinmez/ışınlanmaz, fiziksel
   olarak fabrikada kalır, host yönetir (multiplayer'da).
3. **%100 gerçek maliyet iadesi**: `PurchaseCost` üzerinden, başlangıç konveyörleri $0 iade.
4. **Akıllı bağlantı yönetimi**: sökülen segmentin bağlantıları temizlenir, sökülmeyenler
   backpressure ile beklemeye devam eder, yeni bağlantıda otomatik devam.
5. **Varsayılan eşit yetki, host kısıtlayabilir**: inşa/sökme/yön değiştirme, host-authoritative.
6. **Host kontrollü hibrit senkronizasyon**: gerçek üretim sadece host'ta, client görsel-only.
7. **Akıllı çakışma yönetimi + atomik işlemler**: önizleme kilitlemez, gerçek işlem host'ta
   tam doğrulamayla atomik.

Bu yedi karar `CLAUDE.md`, `docs/PROJECT_STATUS.md`, `docs/ROADMAP.md`'ye bu oturumda
kaydedildi (bkz. Bölüm 22).

---

## 3. Kod tabanı denetimi — doğrulanmış bulgular

Format: **Dosya:Satır** — Sınıf.Metot — Mevcut davranış — 13D riski/etkisi.

### 3.1 Konveyör veri modeli (Karar 1/3 için ZATEN HAZIR — önemli bulgu)

- **[ConveyorSegment.cs:80-117](Assets/_Project/Scripts/Conveyors/ConveyorSegment.cs:80)** —
  `IsPlayerPlaced`, `InstanceId`, `SourceDefinitionId`, `LineId`, `PurchaseCost`, `IsRemovable`,
  `RefundClaimed` zaten mevcut. Hepsinin doc yorumu AÇIKÇA "Stage 13D is the only intended
  caller" diyor — bu Aşama 13A'da bilinçli olarak 13D için hazırlanmış bir veri modeli.
  **13D'nin yapması gereken: bu alanları KULLANAN bir sökme akışı yazmak, veri modelini
  yeniden icat etmek değil.**
- **[ConveyorSegment.cs:175-201](Assets/_Project/Scripts/Conveyors/ConveyorSegment.cs:175)** —
  `MarkAsPlayerPlaced(instanceId, sourceDefinitionId, lineId, purchaseCost, powerPerMeterKw)` —
  idempotent (ikinci çağrıda no-op), `PurchaseCost`'u YERLEŞTİRME ANINDA donduruyor (sonraki
  fiyat değişikliği eski alımı etkilemiyor — Karar 3'ün "fiyat değişikliklerinin eski satın
  alma maliyetini etkilememesi" şartı zaten karşılanmış).
- **[ConveyorSegment.cs:271-283](Assets/_Project/Scripts/Conveyors/ConveyorSegment.cs:271)** —
  `TryMarkRefunded(out float refundAmount)` — `RefundClaimed || !IsPlayerPlaced ||
  PurchaseCost <= 0f` ise `false` döner (çift iade VE başlangıç-konveyörü-iadesi ikisi de
  zaten engellenmiş). **13D'nin eklemesi gereken tek şey**: bunu çağırıp dönen `refundAmount`'ı
  gerçekten `EconomyManager`'a eklemek — mantık zaten var, sadece bağlanmamış.
- **[ConveyorSegment.cs:207-210](Assets/_Project/Scripts/Conveyors/ConveyorSegment.cs:207)** —
  `SetRemovable(bool)` — başlangıç segmentlerinin "sökülebilir ama $0 iade" davranışı için
  zaten var olan tek metot.

### 3.2 Maliyet dağılımı ve yuvarlama riski (Karar 3, Soru 10 — SOMUT RİSK BULUNDU)

- **[ConveyorDefinition.cs:90](Assets/_Project/Scripts/Conveyors/ConveyorDefinition.cs:90)** —
  `ComputeCost(length) = Mathf.Max(0f, length) * Mathf.Max(0f, costPerUnitLength)` — **tamamen
  doğrusal, sabit terim YOK**. Matematiksel olarak `Σ ComputeCost(tile_i) == ComputeCost(Σ tile_i)`
  (float hassasiyeti dışında) — segment-bazlı maliyet toplamı ile tüm-hat maliyeti her zaman
  eşit.
- **[ConveyorPlacementController.cs:799-811](Assets/_Project/Scripts/Player/ConveyorPlacementController.cs:799)** —
  `PlaceModule`: her tile için `float cost = _definition.ComputeCost(tileLength)` — **YUVARLANMAMIŞ
  float** olarak `segment.PurchaseCost`'a yazılıyor.
- **[ConveyorPlacementController.cs:263](Assets/_Project/Scripts/Player/ConveyorPlacementController.cs:263)** —
  Oyuncudan gerçekte tahsil edilen tutar: `_currentCost = Mathf.RoundToInt(_definition.ComputeCost(_currentRoute.TotalLength))`
  — **TOPLAM uzunluk üzerinden TEK SEFERLİK yuvarlama**.
  **RİSK**: Eğer 13D'nin iade mantığı her segmentin `PurchaseCost`'unu AYRI AYRI
  `Mathf.RoundToInt` ile yuvarlayıp toplarsa, bu toplam `_currentCost`'tan 1-2 birim
  SAPABİLİR (yuvarlama kayması — örn. 3 segment × 1.5$ = 4.5$: ayrı ayrı yuvarlanırsa
  3×2=6$, toplu yuvarlanırsa 4$ veya 5$). **Önerilen çözüm**: iade mantığı tüm segmentlerin
  HAM (yuvarlanmamış) `PurchaseCost` float'larını topla, yuvarlamayı SADECE EconomyManager'a
  eklerken, TEK SEFERLİK yap — satın alma anındaki yuvarlama mantığıyla simetrik. Bu, "parça
  parça sökme ile tüm hattı sökmenin aynı toplam iadeyi sağlaması" şartını garanti eder.

### 3.3 Hat (LineId) bazlı toplu işlem — hazır bir şablon var (Karar 1 için)

- **[ConveyorLineReversal.cs](Assets/_Project/Scripts/Conveyors/ConveyorLineReversal.cs)** —
  13C.3'te yazılmış, LineId bazlı atomik toplu işlemin **tam çalışan örneği**: saf/testli
  `TryReverseLine(segments, connectables, out reason)` + sahne-sorgulu ince sarmalayıcı
  `TryReverseLine(lineId, out reason)`. Zincir baş/kuyruk tespiti (`nextInLine` sözlüğü +
  tek-baş/tek-kuyruk doğrulaması), "serbest hat" kontrolü (dıştan hiçbir Output bu hattın
  başına bağlı olmamalı), mutasyondan ÖNCE TÜM doğrulamanın bitmiş olması (atomiklik).
  **13D.1'in sökme mantığı (özellikle "tüm hattı sökme") bu dosyayı DOĞRUDAN şablon olarak
  kullanmalı** — aynı LineId-toplama + zincir-yürüme desenini "sök" eylemine uygulamak,
  sıfırdan bir graf algoritması yazmaktan çok daha düşük riskli.
- **RİSK (kullanıcının kendi sorduğu soru, DOĞRULANDI)**: `TryReverseLine(string lineId,...)`
  TÜM segmentlerin `LineId == lineId` olanları toplayıp TEK bir zincir olduğunu varsayıyor
  (tek baş + tek kuyruk zorunlu, aksi halde "Hat bozuk" reddi). **Bir ORTA segment söküldüğünde,
  aynı LineId altında kalan segmentler artık İKİ AYRI bağlantısız alt-zincir olur** — bu durumda
  `ConveyorLineReversal`'ın kendisi bile (sökme sonrası hiçbir şey onu çağırmasa da) o LineId
  için "Hat bozuk: birden fazla baş/kuyruk var" diye artık YANLIŞ şekilde reddeder, eğer biri
  parçalardan birini yön değiştirmeye çalışırsa. **Önerilen çözüm**: kısmi sökme sonrası,
  sökülen segmentin komşularından başlayarak KALAN segmentleri `nextInLine`-tarzı bir graf
  yürüyüşüyle bağlantılı bileşenlere ayır; orijinal LineId'yi bileşenlerden BİRİNE (örn. en çok
  segment içerene) bırak, DİĞERLERİNE yeni `Guid.NewGuid()` LineId'leri ata. Bu, mevcut
  `ConveyorLineReversal`'ı değiştirmeden doğru çalışır hale getirir.

### 3.4 Elektrik temizliği (Soru 11 — RİSK DÜŞÜK, zaten çalışıyor)

- **[PowerManager.cs:58-72](Assets/_Project/Scripts/Power/PowerManager.cs:58)** —
  `Unregister(consumer)` doc yorumu: "Safe to call even if the consumer was never granted
  power or never registered — releases any held allocation and drops all bookkeeping, so a
  destroyed/disabled object never leaves capacity permanently locked." Kodu da bunu
  doğruluyor: `_granted.Remove(consumer)` başarılıysa `UsedCapacityKw` düşürülüyor.
- **[ConveyorSegment.cs:146-152](Assets/_Project/Scripts/Conveyors/ConveyorSegment.cs:146)** —
  `OnDestroy()` zaten `powerManager.Unregister(this)` çağırıyor.
  **Sonuç: bir segment `Destroy()` edildiğinde elektrik kapasitesi OTOMATİK VE GÜVENLİ şekilde
  serbest kalıyor — 13D'nin bu konuda YENİ kod yazmasına gerek YOK**, sadece sökme akışının
  gerçekten `Destroy(segment.gameObject)` çağırdığından emin olması yeterli.

### 3.5 Multiplayer — host/client ayrımı (Soru 1-3, 6, 14 — DOĞRULANDI)

- **[ConveyorPlacementController.cs:120-126](Assets/_Project/Scripts/Player/ConveyorPlacementController.cs:120)** —
  `BeginBuildMode`: `NetworkEconomyBridge.Instance != null && !bridge.IsServer` ise inşa
  moduna girişin TAMAMEN reddedildiği, kaba bir `IsServer` bool kontrolü. **Bu, gerçek bir
  istek/doğrulama akışı DEĞİL** — sadece host'un yerelde inşa etmesine izin veriyor, client'lara
  hiçbir RPC yolu yok. Host'un kendi inşa ettiği konveyör de **hiçbir NetworkObject.Spawn
  çağrısı almıyor** (ConveyorSegment Network* hiçbir şeyden türemiyor — bkz. 3.6) — yani BUGÜN,
  host tek-oyunculu modda inşa ediyormuş gibi davranıyor, diğer client'lar o hattı HİÇ görmüyor.
- **[NetworkEconomyBridge.cs:644-705, 825-875, 911-926](Assets/_Project/Scripts/Multiplayer/NetworkEconomyBridge.cs:644)** —
  Makine satın alma/yerleştirme için TAM, çalışan bir Request→ServerRpc→Execute(doğrulama+
  `Instantiate`+`NetworkObject.Spawn`)→ClientRpc(hedefli) döngüsü mevcut. **Bu, 13D.3'ün
  konveyör inşa/sökme RPC akışı için DOĞRUDAN kopyalanabilecek, kanıtlanmış bir şablon.**
  `ExecutePlacementOnServer` (satır 825-875) özellikle örnek: tanım çözümleme → ödeme
  (`TryConsumePending`) → engel kontrolü (`IsPositionBlockedOnServer`) → `Instantiate` →
  `NetworkObject.Spawn(true)` — hepsi host tarafında, tek metotta.
- **[NetworkCarryableItem.cs:9-24](Assets/_Project/Scripts/Multiplayer/NetworkCarryableItem.cs:9)** —
  Eşya alma/bırakma/fırlatma istekleri `NetworkItemInteractionBridge` üzerinden gidiyor (bu
  oturumda dosyanın kendisi açılmadı, sadece referans okundu — **varsayım değil, doc yorumundan
  doğrudan alıntı**, ama dosyanın TAM içeriği bu oturumda incelenmedi, 13D.4 başlamadan önce
  tam okunmalı).

### 3.6 Multiplayer — client bağımsız üretim simülasyonu (Karar 6, Soru 6 — BUGÜN DE GEÇERLİ, DOĞRULANDI)

- Komut: `grep -l "NetworkBehaviour\|NetworkVariable\|NetworkObject"` sonucu
  `Assets/_Project/Scripts/Conveyors/*.cs` ve `Assets/_Project/Scripts/Machines/*.cs`
  içinde **SADECE** `MachineController.cs` eşleşti, ve o eşleşme bile sadece bir yorum
  satırıydı (`MachineController.cs` hâlâ düz bir `MonoBehaviour`, satır 39 ile doğrulandı).
  **`ConveyorSegment`, `RawMaterialFeeder`, `OutputStorage`, `ConveyorDefinition`,
  `ConveyorConnectionFinder`, `ConveyorCurveCalculator`, `ConveyorLineReversal` — HİÇBİRİ
  herhangi bir Network* sınıfından türemiyor veya referans almıyor.**
  **Sonuç: CLAUDE.md'nin "konveyör bantları/hammadde besleyici hiç ağa bağlı değil" iddiası
  güncel kodda HÂLÂ TAMAMEN GEÇERLİ** — her client bugün kendi `RawMaterialFeeder`/
  `ConveyorSegment.Update()` döngüsünü bağımsız çalıştırıyor, host ile senkron değil. Gerçek
  bir multiplayer oturumunda bu, host ve her client'ın birbirinden BAĞIMSIZ ürün
  oluşturduğu/tükettiği anlamına gelir (Soru 14'ün cevabı: EVET, bugün host ve client aynı
  ürünün farklı kopyalarını oluşturabilir — konveyör/feeder/makine-girdi-çıktı zincirinde).
- **[NetworkMachineController.cs:8-30](Assets/_Project/Scripts/Multiplayer/NetworkMachineController.cs:8)** —
  Host-authoritative "ayna" deseninin ÇALIŞAN, kanıtlanmış örneği: `MachineController`
  dokunulmadan kalıyor, `NetworkMachineController` sadece State/BufferedInputCount/
  ProcessingElapsed'i `NetworkVariable` ile tek yönlü (host→herkes) yansıtıyor. Kritik teknik
  numara (satır 25-29'daki doc yorumu): **"HasPower kept false forever on a non-host client's
  own copy — this is what makes that copy's own Update() loop correctly stay inert"** — yani
  client'ın yerel kopyası KENDİ GÜÇ TALEBİNİ asla alamadığı için kendi üretim ilerlemesini asla
  yürütemiyor, böylece host'un simülasyonuyla asla YARIŞMIYOR. **Bu AYNI numara
  `ConveyorSegment`/`RawMaterialFeeder` için de doğrudan uygulanabilir**: bir
  `NetworkConveyorSegment`/`NetworkRawMaterialFeeder` eklenirse, client'ın yerel
  `PowerManager` kaydı hiç yapılmaz/`HasPower` hep false kalır → client'ın yerel `Update()`'i
  otomatik olarak inert kalır, host'un NetworkVariable ile yansıttığı duruma güvenir. **Yeni bir
  "simülasyonu durdur" mekanizması icat etmeye gerek yok — var olan deseni genişletmek yeterli.**

### 3.7 Teyit edilmemiş / bu oturumda incelenmemiş alanlar (dürüstlük notu)

- `NetworkItemInteractionBridge.cs`, `NetworkRigidbody` kullanımı, `NetworkOutputStorage.cs`,
  `NetworkShipmentPackage.cs` — bu dosyaların TAM içeriği bu oturumda okunmadı (sadece başka
  dosyaların yorumlarından isim/rol çıkarımı yapıldı). 13D.4/13D.5 başlamadan önce tam
  okunmalı.
- Late-join snapshot mekanizması (Soru 13) — `NetworkEconomyBridge.OnNetworkSpawn` kısmen
  görüldü (satır 124) ama late-join'in TAM akışı bu oturumda izlenmedi — **varsayım**: mevcut
  `NetworkVariable`/`NetworkList` mirror'ları Netcode'un kendi "spawn sırasında mevcut değeri
  gönder" davranışına güveniyor (bu, NGO'nun standart davranışıdır ama bu projede özel bir
  ek kontrol olup olmadığı doğrulanmadı).
  Teknik hazırlık öncelik listesinde en düşük öncelikli madde olduğu için (Bölüm 10, madde 5)
  kota kısıtı nedeniyle bu oturumda derinlemesine incelenmedi — **13D.5 başlamadan önce
  mutlaka tam okunmalı.**
- `ConveyorShopTerminal.cs`, `PlayerInteractor.SetPlacementModeActive` — bu oturumda yeniden
  okunmadı (önceki 13C oturumlarından bilgiye güvenildi); 13D.1 implementasyonu başlamadan
  önce güncel haliyle tekrar doğrulanmalı.
- 13C'nin KENDİSİNDE 13D'yi engelleyecek bir hata bu oturumda BULUNMADI (Soru 17) — ama
  arama kapsamlı değildi, sadece yukarıdaki dosyalar incelendi.

---

## 4. Mevcut multiplayer teknik borçları (özet)

1. Konveyör inşası host-only, RPC'siz, network-sync'siz (bkz. 3.5).
2. Konveyör/feeder üretim simülasyonu her client'ta bağımsız, senkron değil (bkz. 3.6).
3. Host göçü yok (CLAUDE.md'de zaten bilinen, kapsam dışı — 13D de buna girmiyor, Bölüm 8).
4. Dinamik (oyuncu yapımı) hiçbir konveyör/segment NetworkObject değil.
5. Sökme/iade mekanizmasının KENDİSİ (tek-oyunculu bile) henüz hiç yazılmadı — sadece veri
   modeli hazır (bkz. 3.1).

---

## 5. Önerilen mimari

**İlke**: Var olan "host-authoritative tek yetkili durum + ince ayna/bridge" deseni
(`NetworkMachineController`, `NetworkEconomyBridge`) KONVEYÖRLER için de birebir
genişletiliyor — yeni bir paralel mimari İCAT EDİLMİYOR.

| Sorumluluk | Önerilen sınıf | Mevcut mi? | Not |
|---|---|---|---|
| Sökme kontrolcüsü (girdi, mod) | `ConveyorRemovalController` (yeni, `ConveyorPlacementController`'ın kardeşi) | Hayır | `ConveyorPlacementController`'ın `BeginBuildMode`/`EndBuildMode`/`PlayerInteractor.SetPlacementModeActive` desenini birebir taklit eder |
| Sökme önizlemesi | Aynı sınıf içinde, `ConveyorPlacementController`'ın önizleme deseniyle | Hayır | Kırmızı vurgulama + segment sayısı + uzunluk + iade + etkilenen ürün sayısı |
| Hat/segment kimlik yönetimi | `ConveyorSegment` (mevcut alanlar) + yeni bir `ConveyorLineUtility` ya da `ConveyorLineReversal`'a eklenecek statik yardımcı | Kısmen | LineId bölünmesi mantığı (3.3) buraya eklenir |
| Bağlantı yönetimi | `ConveyorConnectionFinder` (mevcut) | Kısmen | Sökme sonrası "boşalan nokta" için yeni bir şey gerekmez — zaten sahne-geneli taranıyor |
| Ürün serbest bırakma | Yeni, küçük bir statik yardımcı (örn. `ConveyorItemRelease`) | Hayır | `CarryableItem`'ın var olan "automated/carried" durum API'sini kullanır (bu oturumda `CarryableItem.cs`'in TAM API'si incelenmedi — 13D.2 başlamadan önce okunmalı) |
| Para iadesi | `EconomyManager` (mevcut `TrySpend`'in simetriği, örn. `AddFunds`/benzeri — mevcut API bu oturumda doğrulanmadı) | Kısmen | Segment.`TryMarkRefunded` zaten var, sadece EconomyManager'a bağlanacak |
| Multiplayer işlem talepleri | `NetworkEconomyBridge`'e YENİ Request/ServerRpc/ClientRpc üçlüsü eklenir (mevcut sınıfa, yeni bir bridge DEĞİL) | Kısmen (desen var, konveyöre özel RPC yok) | `RequestPlacement`/`ExecutePlacementOnServer` şablonunun birebir kopyası |
| Yetki yönetimi | `NetworkEconomyBridge` içinde yeni, host-yazılabilir `NetworkVariable<PlayerPermissions>` benzeri (oyuncu başına) | Hayır | Basit, genişletilebilir bir bayrak seti — gelişmiş UI 13D kapsamı DIŞINDA |
| Host-authoritative üretim | Yeni `NetworkConveyorSegment`, `NetworkRawMaterialFeeder` (mevcut `NetworkMachineController` deseninin birebir kopyası) | Hayır | bkz. 3.6 — "HasPower hep false" numarası client'ı inert tutar |
| Client görsel senkron | Aynı yeni sınıflar içinde, NetworkVariable + olay-tabanlı güncelleme | Hayır | bkz. Bölüm 7 |
| Late join | Mevcut NGO spawn-time mirror davranışı (varsayım, doğrulanmadı) | Belirsiz | 13D.5 öncesi doğrulanmalı |
| Disconnect temizliği | `NetworkPlayerSetup.OnNetworkDespawn` deseninin genişletilmesi (elindeki ürünü bırakma zaten var) | Kısmen | Devam eden sökme/inşa talebi varsa iptal mantığı eklenir |

**Yeniden kullanılan mevcut sınıflar (değişmeyecek)**: `ConveyorSegment`, `MachineController`,
`PowerManager`, `EconomyManager` (çekirdek mantık), `ConveyorConnectionFinder`,
`ConveyorCurveCalculator`, `ConveyorLineReversal` (sadece küçük bir bölme yardımcısıyla
genişler, mevcut davranışı değişmez).

**Gerçekten yeni olması gereken sınıflar**: `ConveyorRemovalController` (Player), sökme için
bir `ConveyorLineSplit`/benzeri küçük statik yardımcı (Conveyors), host-authoritative ayna
çiftleri `NetworkConveyorSegment` + `NetworkRawMaterialFeeder` (Multiplayer), yetki bayrakları
için küçük bir veri yapısı.

**WorkshopPrototype sahnesi**: Yukarıdaki hiçbir yeni sınıf `NetworkManager` varlığına
ZORUNLU bağımlı değil — `MachineController.CanReverseDirection`'ın zaten yaptığı gibi
(`NetworkEconomyBridge.Instance == null` ise davranış tek-oyunculu gibi devam eder, satır
239-241) aynı null-check deseni her yeni host-doğrulamalı akışta tekrarlanacak. Bu, tek
oyunculu sahnenin NetworkManager'sız çalışmaya devam etmesini mimari olarak garanti eder.

---

## 6. Veri modelleri ve kimlik yönetimi

Zaten var (bkz. 3.1): `InstanceId`, `SourceDefinitionId`, `LineId`, `PurchaseCost`,
`IsRemovable`, `RefundClaimed`. 13D.1/13D.2'nin eklemesi gerekenler:
- Kısmi sökme sonrası LineId bölünmesi için deterministik bir kural (bkz. 3.3 — önerilen:
  en büyük kalan bileşen eski LineId'yi korur, diğerleri yeni GUID alır).
- Sökme işlem talepleri için benzersiz bir istek kimliği (Karar 7 — "her işlem için benzersiz
  talep kimliği") — mevcut RPC şablonunda (`RequestPlacementServerRpc`) böyle bir kimlik
  YOK, sadece `ServerRpcParams.Receive.SenderClientId` kullanılıyor. 13D.3/13D.6 için YENİ bir
  istek-kimliği alanı (örn. `Guid` veya artan `ulong`) eklenmeli — mevcut şablonda tekrar
  işleme koruması (idempotency) için hazır bir alan yok, bu AÇIK bir eksik (Soru/Karar 7).

---

## 7. RPC ve NetworkVariable stratejisi

- **İnşa/sökme/yön değiştirme talepleri**: `NetworkEconomyBridge`'in mevcut
  `Request*(args, Action<bool,string> onResult)` → `[ServerRpc(RequireOwnership=false)]` →
  host doğrulama+uygulama → `[ClientRpc]` hedefli yanıt şablonunun birebir kopyası (bkz. 3.5).
- **Dinamik konveyör temsili**: Segment başına `NetworkObject.Spawn` (makine yerleştirme
  şablonunun birebir genişlemesi — bkz. 3.5, `ExecutePlacementOnServer`). Bir hat N segmentten
  oluşuyorsa, host N kez `Instantiate`+`Spawn` yapar, sonra `SetNextReceiver` ile zincirler
  (tek-oyunculu `BuildAndWireChain`'in host tarafında çalışan hali). **Alternatif** ("hat
  bazlı tek NetworkObject") daha az ağ nesnesi ama projede HİÇ emsali olmayan yeni bir desen
  — 13D.3'te emsalsiz riski almamak için ÖNERİLMİYOR; sadece gerçek performans ölçümü
  (13D.7) bunu gerektirirse yeniden değerlendirilmeli.
- **Üretim durumu senkronu (ürün hareketi)**: Her frame tam `Transform` göndermek yerine
  (kullanıcının "binlerce ürünü her frame göndermeyen" uyarısı) — **önerilen**: segment başına
  küçük bir `NetworkVariable` (occupant item kimliği + hangi zaman damgasında hangi `_progress`
  değerinde olduğu), SADECE el-değiştirme (hand-off) ANINDA güncellenir (periyodik değil,
  olay-tabanlı). Client, iki güncelleme arası `_progress`'i YEREL olarak zaman bazlı
  enterpolasyonla hesaplar (host'un `_progress += speed*dt/segmentLength` formülünün aynısı,
  sadece görsel amaçlı, hiçbir üretim kararı almadan). Bu, kullanıcının listelediği "segment
  kimliği, ilerleme değeri ve zaman bilgisine dayalı görsel interpolasyon" + "olay tabanlı
  güncellemeler" seçeneklerinin birleşimi. **Somut sıklık/süre değerleri (kaç ms'de bir
  düzeltme snapshot'ı vb.) bu planda KESİNLEŞTİRİLMEDİ** — kullanıcının açık talimatı gereği
  ("ölçüm yapmadan kesinleştirme") bu, 13D.4/13D.7'de gerçek ölçümle belirlenecek.
- **Makine/depo mevcut deseni**: `NetworkMachineController`'ın "HasPower hep false → client
  simülasyonu inert" numarası `NetworkConveyorSegment`/`NetworkRawMaterialFeeder`'a birebir
  taşınır (bkz. 3.6).

---

## 8. Host/client sorumlulukları

Host: konveyör inşası/sökülmesi/yön değiştirme UYGULAMASI, ham madde oluşturma, segmentler
arası aktarım, makineye giriş/işleme/çıktı, depolama, backpressure, elektrik, ürün
alma/bırakma/fizik, late-join durum aktarımı — kullanıcının Karar 6'da listelediği tam liste,
bu plan hiçbirini değiştirmiyor.

Client: önizleme (inşa/sökme/yön), talep gönderme, host'un yansıttığı durumu görsel olarak
gösterme. Host migration bu aşamada YOK (Karar 7 + CLAUDE.md'nin mevcut, bilinen kapsam dışı
kararıyla tutarlı) — host ayrılırsa client'lar ana menüye yönlendirilir (mevcut davranış,
CLAUDE.md'ye göre zaten böyle).

---

## 9. İnşaat ve sökme işlem akışları (önerilen, uygulanmadı)

**İnşaat (13D.3 — mevcut tek-oyunculu akışın multiplayer genişlemesi)**:
Client `ConveyorPlacementController` önizlemeyi YEREL hesaplar (kilitlenme yok, Karar 7) →
Sol tık → `RequestBuildConveyor(tiles, startSnapId, endSnapId)` → ServerRpc → host: gönderici
doğrula → yetki kontrol et (Karar 5) → bakiye kontrol et → GÜNCEL bağlantı/çakışma durumunu
YENİDEN hesapla (önizlemedeki değil, host'un kendi anlık sahne durumu — `ConfirmPlacement`'ın
zaten yaptığı re-validation deseninin host tarafı) → hepsi geçerliyse `TrySpend` + segmentleri
`Instantiate`+`Spawn`+zincirle (atomik: biri bile başarısız olursa hiçbiri kalmaz) →
ClientRpc(başarı/başarısızlık, sebep).

**Sökme (13D.1/13D.2)**: Client `ConveyorRemovalController` önizlemeyi YEREL hesaplar (kırmızı
vurgulama, segment sayısı, iade tutarı, etkilenen ürün sayısı) → Sol tık →
`RequestRemoveConveyor(targetSegmentId veya lineId, scope)` → ServerRpc → host: gönderici+yetki
doğrula → GÜNCEL durumu yeniden kontrol et (segment hâlâ var mı, başka biri zaten söktü mü —
Karar 7'nin "iki oyuncunun aynı segmenti sökmesi" senaryosu) → ürünleri fiziksel bırak (Karar 2)
→ bağlantıları temizle (Karar 4) → LineId bölünmesini uygula (bkz. 3.3) → `TryMarkRefunded`
çağır, HAM floatları topla, TEK SEFERLİK yuvarlayıp `EconomyManager`'a ekle (bkz. 3.2) →
segmentleri `Despawn`+`Destroy` (PowerManager.Unregister otomatik tetiklenir, bkz. 3.4) →
ClientRpc(başarı/başarısızlık+iade tutarı).

---

## 10. Para iadesi güvenliği

Bkz. 3.1 (veri modeli hazır) ve 3.2 (yuvarlama riski + önerilen çözüm). Ek kural: iade
SADECE host'un gerçek sökme işlemi başarıyla tamamlandıktan SONRA `EconomyManager`'a
eklenir — önizleme veya başarısız istek asla bakiyeye dokunmaz (mevcut `ConfirmPlacement`'ın
"TrySpend en son, her şey doğrulandıktan sonra" deseniyle simetrik).

---

## 11. Ürün yaşam döngüsü (sökme sırasında)

`CarryableItem`'ın TAM "automated/carried" durum API'si bu oturumda incelenmedi (bkz. 3.7) —
bu, 13D.2'nin en büyük AÇIK noktası. Planlanması gereken (kullanıcının kendi listesinden,
henüz çözülmedi, sadece hedef):
- Segment'in `_occupant` referansını güvenli temizleme (private alan — `ConveyorSegment`'e
  yeni bir public "ReleaseOccupant" benzeri metot gerekecek, bu oturumda YAZILMADI).
  **Risk**: `_occupant` zaten private; bu oturumda bu alana dışarıdan erişen bir metot
  bulunamadı/eklenmedi — 13D.2'nin ilk işi muhtemelen `ConveyorSegment`'e küçük, dar bir
  "sök" API'si eklemek olacak.
- Rigidbody/Collider'ın yeniden etkinleştirilmesi — `CarryableItem`'ın taşınırken bunları
  nasıl kapattığı bu oturumda doğrulanmadı (varsayım: `BeginAutomatedTransport`'un simetriği
  bir "EndAutomatedTransport" gerekecek, ama bu metodun var olup olmadığı DOĞRULANMADI).
- Multiplayer'da gerçek fiziksel bırakma host'ta olmalı (Karar 2) — `NetworkCarryableItem`/
  `NetworkRigidbody`'nin bunu nasıl yansıtacağı 3.7'deki açık nokta.

---

## 12. Bağlantı ve elektrik yönetimi

Bkz. 3.4 (elektrik — zaten güvenli) ve Bölüm 5 tablosu (bağlantı — `ConveyorConnectionFinder`
zaten sahne-geneli tarıyor, sökme sonrası "boşalan nokta" için ekstra bir temizlik
mekanizması GEREKMİYOR, çünkü Finder her zaman CANLI sahneyi tarıyor, statik bir kayıt
tutmuyor — bu, 13C.6 kapanış-sonrası düzeltmede de doğrulanmış bir mimari özellik).

---

## 13. Yetki sistemi

Temel, test edilebilir bir kontrol mekanizması (Karar 5) — önerilen: `NetworkEconomyBridge`'e
(veya yeni, küçük bir `NetworkPermissionBridge`'e) host-yazılabilir, herkes-okur bir
`NetworkVariable<ConveyorPermissionFlags>` (oyuncu başına, `[Flags] enum { Build=1, Remove=2,
Reverse=4 }` gibi). Her RPC'nin host tarafı bu bayrakları kontrol eder. Gelişmiş UI/host
menüsü KAPSAM DIŞI (kullanıcının açık talimatı) — sadece test edilebilir bir alt yapı.

---

## 14. Late join ve disconnect

Late join: bkz. 3.7 — DOĞRULANMADI, varsayım NGO'nun standart spawn-time mirror davranışına
dayanıyor, 13D.5 öncesi tam incelenmeli. Disconnect: `NetworkPlayerSetup.OnNetworkDespawn`'ın
mevcut "elindeki ürünü güvenli bırak" deseni (CLAUDE.md'den bilinen, bu oturumda dosyanın
kendisi yeniden okunmadı) — devam eden bir inşa/sökme talebinin bağlantı koptuğunda nasıl
temizleneceği (Karar 7) YENİ bir mantık gerektirir, mevcut pattern'de karşılığı yok.

---

## 15. Uygulama alt aşamaları (kullanıcının taslağı, teknik bağımlılığa göre gözden geçirildi)

Kullanıcının önerdiği sıra (13D.0-13D.7) teknik bağımlılıklar açısından **mantıklı ve
değiştirilmesi gerekmiyor** — tek-oyunculu sökme/iade (13D.1-13D.2) multiplayer inşa/sökme
senkronuna (13D.3) mantıksal olarak önce gelmeli (önce mantık doğru çalışsın, sonra ağa
taşınsın), ve üretim otoritesi (13D.4) client görselleştirmesinden (13D.5) önce gelmeli
(önce host'un ne yaptığı netleşsin, sonra client'a nasıl gösterileceği). Aşağıda her alt
aşama için istenen 8 madde:

### 13D.0 — Baseline ve teknik hazırlık
- **Hedef**: 13C'yi kapatmak, baseline'ı doğrulamak.
- **Bağımlılıklar**: 13C manuel kabulü (kullanıcıdan).
- **Değişecek dosyalar**: Yok (sadece kontrol).
- **Yaklaşım**: Kullanıcı 13C'yi onaylar → commit/push (onayla) → 84 testin son hali + bu
  planın baseline'ı olarak kabul edilir.
- **Test yöntemi**: Yok (zaten yapıldı).
- **Tamamlanma kriteri**: 13C commit edilmiş, 13D.1 başlayabilir.
- **Teknik risk**: Düşük.
- **Göreceli büyüklük**: Çok küçük (saatler değil, dakikalar).

### 13D.1 — Güvenli konveyör sökme altyapısı (tek-oyunculu)
- **Hedef**: Tek segment + tüm hat sökme, önizleme, başlangıç konveyörü sökülebilirliği.
- **Bağımlılıklar**: 13D.0.
- **Değişecek dosyalar**: Yeni `ConveyorRemovalController.cs` (Player), `ConveyorSegment.cs`'e
  küçük bir "sök" API'si eklenir (occupant temizleme + Destroy çağrısı), `ConveyorLineReversal.cs`
  veya yeni bir dosyaya LineId-bölme yardımcısı, `PlayerInteractor.cs`'e sökme modu için
  girdi yönlendirmesi (13C.3'teki `ConveyorSegmentInteractionForwarder` deseninin benzeri).
- **Yaklaşım**: Bölüm 9'daki akış, tek-oyunculu kısım. `ConveyorLineReversal`'ı şablon al (3.3).
- **Test yöntemi**: EditMode (saf graf/LineId-bölme mantığı için) + Canlı MCP Play Mode
  (gerçek Destroy/occupant/PowerManager davranışı için, Physics'e bağımlı).
- **Tamamlanma kriteri**: Bölüm 17'deki single-player sökme senaryolarının tümü PASS.
- **Teknik risk**: Orta (LineId bölme mantığı yeni, `CarryableItem`'ın tam API'si henüz
  doğrulanmadı — 13D.2'ye sızabilir).
- **Göreceli büyüklük**: Orta-büyük.

### 13D.2 — Ürün, bağlantı, elektrik ve ekonomi (tek-oyunculu)
- **Hedef**: Fiziksel ürün bırakma, %100 iade, tekrarlanan iade koruması.
- **Bağımlılıklar**: 13D.1 (sökme çekirdeği var olmalı).
- **Değişecek dosyalar**: `CarryableItem.cs` (yeni bir "bırak" metodu, TAM API önce
  okunmalı), `ConveyorSegment.cs` (zaten var olan `TryMarkRefunded`'ı çağıran kod),
  `EconomyManager.cs` (iade ekleme metodu — mevcut API doğrulanmalı).
- **Yaklaşım**: Bölüm 9 + Bölüm 11.
- **Test yöntemi**: EditMode (iade toplamı/yuvarlama — bkz. 3.2) + Canlı MCP Play Mode
  (gerçek fiziksel bırakma, Rigidbody/Collider).
- **Tamamlanma kriteri**: Bölüm 17'nin ilgili senaryoları PASS, kısmi=tam iade eşitliği
  doğrulanmış.
- **Teknik risk**: Orta-yüksek (ürün fiziksel bırakma — zemin altı/duvar içi sıkışma koruması
  yeni bir problem sınıfı, bu projede emsali yok).
- **Göreceli büyüklük**: Orta.

### 13D.3 — Multiplayer inşaat, sökme ve yetkiler
- **Hedef**: Client inşa/sökme talebi, host doğrulaması, dinamik senkron, yetkiler.
- **Bağımlılıklar**: 13D.1, 13D.2 (host tarafının çağıracağı mantık hazır olmalı).
- **Değişecek dosyalar**: `NetworkEconomyBridge.cs` (yeni Request/RPC üçlüleri),
  `ConveyorPlacementController.cs` (host-only gate kaldırılıp RPC'ye yönlendirilir),
  `ConveyorRemovalController.cs` (aynı şekilde).
- **Yaklaşım**: Bölüm 7+9, mevcut `RequestPlacement` şablonu.
- **Test yöntemi**: EditMode (RPC-öncesi doğrulama mantığı, saf fonksiyon olarak) + Canlı MCP
  Play Mode (host tek başına) + **gerçek Host+Client LAN testi** (kullanıcının talimatı: temel
  iki-oyunculu LAN, 8-oyunculu stres testi SONRAKİ aşamada).
- **Tamamlanma kriteri**: İki gerçek client arasında inşa/sökme görünür şekilde senkron.
- **Teknik risk**: Yüksek (ilk kez конveyör NetworkObject oluyor, hiç test edilmemiş yol).
- **Göreceli büyüklük**: Büyük.

### 13D.4 — Host-authoritative üretim simülasyonu
- **Hedef**: Client bağımsız üretiminin kaldırılması.
- **Bağımlılıklar**: 13D.3 (segmentler zaten NetworkObject olmalı).
- **Değişecek dosyalar**: Yeni `NetworkConveyorSegment.cs`, `NetworkRawMaterialFeeder.cs`
  (Multiplayer) — `NetworkMachineController.cs` deseni (bkz. 3.6).
- **Yaklaşım**: Bölüm 7 (NetworkVariable stratejisi) + "HasPower hep false" numarası.
- **Test yöntemi**: Canlı MCP Play Mode (host) + gerçek Host+Client LAN (ürün sayısı
  tutarlılığı — Bölüm 17).
- **Tamamlanma kriteri**: Client'ta bağımsız ürün oluşmuyor, host'un ürettiği ürünler her
  client'ta aynı sayıda görünüyor.
- **Teknik risk**: Yüksek (performans + doğruluk dengesi, ölçülmeden kesinleşmeyecek
  parametreler var — Bölüm 7).
- **Göreceli büyüklük**: Büyük.

### 13D.5 — Client görselleştirmesi ve durum aktarımı
- **Hedef**: Ürün hareketi interpolasyonu, late join, yeniden bağlantı.
- **Bağımlılıklar**: 13D.4.
- **Değişecek dosyalar**: 13D.4'ün aynı yeni dosyaları (genişletilir).
- **Yaklaşım**: Bölüm 7's olay-tabanlı + yerel-zaman-enterpolasyonu önerisi.
- **Test yöntemi**: Gerçek Host+Client LAN (görsel akıcılık gözlemsel, otomatik test zor).
- **Tamamlanma kriteri**: Geç katılan oyuncu mevcut hatları/ürünleri doğru görüyor.
- **Teknik risk**: Orta (late-join mekanizması bu oturumda doğrulanmadı — bkz. 3.7).
- **Göreceli büyüklük**: Orta.

### 13D.6 — Eşzamanlı işlemler ve bağlantı kopması
- **Hedef**: Atomik işlem güvenliği, tekrarlanan RPC koruması, disconnect temizliği.
- **Bağımlılıklar**: 13D.3-13D.5.
- **Değişecek dosyalar**: `NetworkEconomyBridge.cs` (istek kimliği/idempotency alanı — bkz.
  Bölüm 6), `NetworkPlayerSetup.cs` (disconnect temizliği genişletilir).
- **Yaklaşım**: Bölüm 9's akışlara istek-kimliği + "ana thread'de sıralı işlem" (kullanıcının
  kendi sorusu: "Unity ana thread üzerinde sıralı işlem yürütmenin yeterli olup olmadığını
  değerlendir" — **DEĞERLENDİRME**: Netcode'un ServerRpc çağrıları zaten Unity'nin ana
  thread'inde, sıralı şekilde işleniyor (Netcode for GameObjects'in kendi davranışı — bu
  projede özel bir doğrulama yapılmadı ama bu, NGO'nun belgelenmiş standart davranışıdır);
  bu nedenle ayrı bir thread-lock/transaction altyapısı GEREKMİYOR, sadece HER RPC'nin
  kendi içinde "mevcut durumu yeniden oku, sonra karar ver" atomikliğini koruması yeterli —
  tıpkı `ConfirmPlacement`'ın zaten yaptığı gibi).
- **Test yöntemi**: Gerçek Host+Client LAN (çakışan talepler — iki client aynı anda aynı
  segmenti sökmeye çalışır vb.).
- **Tamamlanma kriteri**: Bölüm 17'nin eşzamanlılık senaryoları PASS.
- **Teknik risk**: Orta.
- **Göreceli büyüklük**: Orta.

### 13D.7 — Entegrasyon, regresyon ve kabul testleri
- **Hedef**: Tam doğrulama + dokümantasyon.
- **Bağımlılıklar**: 13D.1-13D.6.
- **Değişecek dosyalar**: Yeni EditMode test dosyaları, `docs/PROJECT_STATUS.md`.
- **Yaklaşım**: Bölüm 17's tam liste.
- **Test yöntemi**: Hepsi (Bölüm 17'de yöntem bazında ayrıştırıldı).
- **Tamamlanma kriteri**: Kullanıcının manuel kabulü.
- **Teknik risk**: Düşük (doğrulama aşaması, yeni kod değil).
- **Göreceli büyüklük**: Orta (test yazımı + manuel test süresi).

---

## 16. Değişmesi beklenen dosyalar (toplu liste)

**Yeni**: `Assets/_Project/Scripts/Player/ConveyorRemovalController.cs`,
`Assets/_Project/Scripts/Multiplayer/NetworkConveyorSegment.cs`,
`Assets/_Project/Scripts/Multiplayer/NetworkRawMaterialFeeder.cs`, ilgili `.meta` dosyaları,
yeni EditMode test dosyaları (`Stage13D_*.cs`).
**Değişecek**: `ConveyorSegment.cs` (sökme API'si), `ConveyorLineReversal.cs` veya yeni bir
dosya (LineId bölme), `CarryableItem.cs` (bırakma metodu), `EconomyManager.cs` (iade ekleme),
`ConveyorPlacementController.cs` (host-gate → RPC), `PlayerInteractor.cs` (sökme modu girdisi),
`NetworkEconomyBridge.cs` (yeni RPC'ler + yetki), `NetworkPlayerSetup.cs` (disconnect
genişlemesi).
**Değişmeyecek (bilinçli)**: `PowerManager.cs`, `ConveyorConnectionFinder.cs`,
`ConveyorCurveCalculator.cs`, `MachineController.cs`, `OutputStorage.cs`,
`RawMaterialFeeder.cs` (tek-oyunculu çekirdeği).

---

## 17. Numaralandırılmış kabul testleri

Yöntem kısaltmaları: **[EM]** EditMode, **[PM]** Canlı MCP Play Mode (reflection/doğrudan
metot çağrısı — GERÇEK klavye/fare girdisi DEĞİL), **[LAN]** gerçek Host+Client LAN oynanışı
(gerçek girdi), **[REG]** regresyon (mevcut testler).

**Single-player**
1. Tek segment sökme — [EM]+[PM]
2. Tüm hat sökme — [EM]+[PM]
3. Birbirine bağlı bağımsız hatların korunması (LineId bölme) — [EM] (bkz. 3.3)
4. Başlangıç konveyörü sökme ($0 iade) — [PM]
5. Sökme önizlemesi ve iptal (para/nesne değişimi yok) — [PM]
6. Dolu konveyör sökme (üzerindeki ürün) — [PM]
7. Ürünlerin tekrar alınabilmesi — [PM]
8. Ürün kaybı ve çoğalması kontrolü — [PM]
9. Gerçek satın alma maliyeti iadesi — [EM] (yuvarlama) + [PM]
10. Kısmi ve tam sökme iade eşitliği — [EM] (bkz. 3.2'nin önerdiği çözüm)
11. Tekrarlanan iade koruması — [EM] (`TryMarkRefunded` zaten testli davranış, bkz. 3.1)
12. Makine ve depo bağlantılarının temizlenmesi — [PM]
13. Elektrik kapasitesinin serbest kalması — [EM] (bkz. 3.4, zaten çalışıyor, regresyon testi yeterli)
14. Açık uçta ürün beklemesi (backpressure) — [PM] (mevcut backpressure mekanizması — [REG])
15. Yeni bağlantıyla üretimin devam etmesi — [PM]

**Multiplayer**
16. Host inşaatı client'a yansır — [LAN]
17. Client inşaatı hosta ve diğer client'lara yansır — [LAN]
18. Host sökmesi bütün oyunculara yansır — [LAN]
19. Client sökmesi bütün oyunculara yansır — [LAN]
20. Ortak para iadesi doğru senkronize edilir — [LAN]
21. Yetkisiz işlemler reddedilir — [EM] (host-tarafı doğrulama saf fonksiyon olarak) + [LAN]
22. Host ve client yön değiştirme işlemleri — [LAN] (mevcut `CanReverseDirection`/
    `RequestDirectionReversal` zaten host-only gate'li, bkz. 3.1's komşu bulgu — [REG]+[LAN])
23. Aynı konveyöre eşzamanlı sökme talebi — [LAN]
24. Çakışan inşaat talepleri — [LAN]
25. Yetersiz ortak bakiye — [EM]+[LAN]
26. Aynı bağlantı noktasına eşzamanlı talep — [LAN]
27. Tekrarlanan RPC — [EM] (istek-kimliği mantığı saf fonksiyon olarak) + [LAN]
28. Ürün aktarımı sırasında sökme — [PM]+[LAN]
29. Client tarafında bağımsız ürün oluşmaması — [LAN]
30. Ham madde→konveyör→makine→konveyör→depo üretim zinciri (multiplayer) — [LAN]
31. Host ve client ürün sayısı tutarlılığı — [LAN]
32. Elektrik kesintisi ve yeniden çalışma (multiplayer) — [LAN]
33. Backpressure (multiplayer) — [LAN]
34. Ürün alma/bırakma (multiplayer, mevcut akışla çakışma yok) — [REG]+[LAN]
35. Sonradan katılan oyuncu — [LAN]
36. Client bağlantısının kopması — [LAN]
37. Yeniden bağlantı — [LAN]
38. Host oturumunun sona ermesi (mevcut davranış, YENİ migration yok) — [REG]+[LAN]

**Regresyon**
39. Stage 10 Save/Load — [REG] (not: dinamik konveyör Save/Load KAPSAM DIŞI, ama MEVCUT
    Save/Load'un sökme sonrası bozulmadığı doğrulanmalı)
40. Stage 11 multiplayer ekonomi/makine — [REG]
41. Fabrika genişletme, elektrik, depo, sipariş/teslimat, montaj makinesi çoklu giriş — [REG]
42. Mevcut 13C konveyör inşaatı (eğri/snap/yön/alternatif rota/maliyet) — [REG] (84/84
    EditMode zaten baseline — bkz. Bölüm 1)
43. Metal/kutu etkileşimleri — [REG]
44. Single-player sahnesinin bağımsız çalışması (NetworkManager yok) — [PM]+[REG]

**Performans**
45. Çok sayıda konveyör segmenti — [PM] (13C'nin 38-tile/75m ölçümü baseline, bkz.
    `docs/PROJECT_STATUS.md` Bölüm 7)
46. Çok sayıda hareketli ürün — [LAN] (ölçüm, kesinleşmemiş eşik)
47. Ağ mesajı sıklığı/veri hacmi — [LAN] (ölçüm)
48. Host/Client CPU maliyeti, GC allocation — [LAN] (ölçüm, gerçek Unity Profiler ile —
    13C'de BU ARAÇ HİÇ AÇILMADI, 13D'de açılması ÖNERİLİR)
49. NetworkObject sayısı — [LAN] (ölçüm)
50. Late join snapshot maliyeti — [LAN] (ölçüm)

**Not**: [PM] ile işaretli hiçbir sonuç gerçek klavye/fare girdisi olarak raporlanmamalı —
13C'nin kendi raporlarında olduğu gibi, bu her zaman açıkça ayrıştırılmalı.

---

## 18. Performans ölçüm planı

13C'nin ölçüm yöntemi (reflection-tetiklemeli `Update()` çağrıları, Unity Profiler PENCERESİ
hiç açılmadı — bkz. `docs/PROJECT_STATUS.md` Bölüm 10) 13D için YETERSİZ olacak, çünkü ağ
trafiği/CPU maliyeti gerçek bir Play Mode + gerçek Profiler penceresi gerektirir. **Öneri**:
13D.7'de Unity Profiler penceresi GERÇEKTEN açılıp Host+Client LAN testinde canlı ölçüm
yapılmalı — bu, 13C'nin "bilinen sınırlama" olarak bıraktığı bir boşluğu da kapatır.
Somut eşik değerleri (örn. "X ürün/segment üstünde Y ms'den fazla sürmemeli") bu planda
KESİNLEŞTİRİLMEDİ — kullanıcının talimatı gereği ölçülmeden belirlenmeyecek.

---

## 19. Teknik riskler (büyükten küçüğe)

1. **LineId bölünmesi mantığı henüz yazılmadı** (3.3) — `ConveyorLineReversal` şablonu var
   ama kısmi sökme sonrası bölme algoritması sıfırdan yazılacak.
2. **`CarryableItem`'ın tam "automated/carried" API'si bu oturumda doğrulanmadı** (3.7, 11) —
   13D.2'nin en büyük bilinmeyeni.
3. **Dinamik konveyör NetworkObject senkronu hiç test edilmemiş bir yol** — makine
   yerleştirme şablonu var ama N-segmentli zincir + sonradan sökme/yeniden bağlama
   kombinasyonu bu projede emsalsiz.
4. **Üretim senkron sıklığı/maliyeti ölçülmeden belirlenemez** — 13D.4/13D.7'nin gerçek LAN
   ölçümüne kadar açık kalacak.
5. **Late-join mekanizması doğrulanmadı** (3.7) — varsayımla ilerleniyor.
6. **Yuvarlama kayması** (3.2) — SOMUT, anlaşılmış bir risk ama çözümü basit (toplam floatı
   bir kez yuvarla) — düşük risk, yüksek netlik.
7. **Elektrik/bağlantı temizliği** (3.4, 12) — zaten çalışan altyapıya dayanıyor, DÜŞÜK risk.

---

## 20. 13E ve sonraki aşamalarla uyumluluk

- `InstanceId`/`SourceDefinitionId`/`LineId` zaten `SaveCatalog`'un ID-bazlı deseniyle uyumlu
  tasarlanmış (3.1) — 13E'nin dinamik konveyör Save/Load'u bu alanları doğrudan kullanabilir.
  **Ama 13D'nin KENDİSİ dinamik konveyör Save/Load'u YAZMAYACAK** (kapsam dışı, Bölüm 8) —
  sadece alanların varlığı 13E'yi kolaylaştıracak.
  **Soru/risk**: sökme sonrası LineId bölünmesi (3.3) kalıcı bir ID değişikliği yaratıyorsa,
  13E'nin save dosyasında bu ID'lerin nasıl stabil kalacağı 13D sırasında NOT edilmeli ama
  ÇÖZÜLMEYECEK (13E'nin kendi kapsamı).
- Splitter/Merger/dikey konveyör/forklift (kapsam dışı) — `IConveyorConnectable`/
  `ConveyorConnectionFinder`'ın mevcut tek-Input/tek-Output varsayımı bu sistemler için
  yeterli DEĞİL (birden fazla çıkış/giriş noktası gerekecek) — 13D bu varsayımı
  DEĞİŞTİRMEYECEK, ama yeni `NetworkConveyorSegment` tasarlanırken "tek occupant" varsayımının
  ileride bir Splitter tarafından nasıl zorlanacağı AŞIRI sıkı kodlanmamalı (örn. segment
  başına tek bir occupant NetworkVariable'ı, ileride bir Splitter'ın birden fazla çıkışını
  temsil edemeyebilir — bu bir TASARIM notu, 13D'de çözülmeyecek).

---

## 21. Kullanıcı tarafından henüz kesinleştirilmemiş teknik kararlar

1. Sökme modu kontrolleri (F/Tab/Sol-tık/Esc) — kullanıcının kendi talimatı "henüz
   kesinleştirilmedi" diyor.
2. Senkron sıklığı/interpolasyon süresi/snapshot boyutu (Bölüm 7, 18) — ölçülmeden
   belirlenmeyecek.
3. LineId bölünmesinde hangi parçanın eski ID'yi koruyacağı — bu planın önerisi ("en büyük
   kalan bileşen") kullanıcı onayı bekliyor.
4. `EconomyManager`'a iade ekleme metodunun tam imzası — mevcut API bu oturumda
   doğrulanmadı, 13D.2 başlarken netleşecek.
5. İstek-kimliği (idempotency) alanının tam veri tipi/yaşam süresi (Bölüm 6, 13D.6).
6. **(EK-4, V2)** İki bağımsız hattın sonradan birleşmesinde LineId'lerin birleştirilip
   birleştirilmeyeceği — bu plan şimdilik "birleştirme yok, her LineId ayrı sökülür" öneriyor
   (daha dar ama güvenli); kullanıcı isterse 13D.1'e birleştirme mantığı eklenebilir.
7. **(EK-2 madde 1, V2)** `WorkshopMultiplayer.unity`'deki sahneye gömülü kesim makinesinin
   gerçekten `NetworkObject` taşıyıp taşımadığı — kod yorumundan çıkarım, sahne üzerinden
   DOĞRULANMADI; eğer eksikse bu Aşama 11'i ilgilendirir, 13D başlamadan önce Unity MCP ile
   kontrol edilmeli.

---

## 22. Implementasyona başlama koşulları

1. Kullanıcı 13C'nin manuel kabul testini (docs/PROJECT_STATUS.md Bölüm 11, 9 adım) tamamlar.
2. Kullanıcı 13C'yi commit/push onayı verir (bu oturumda YAPILMADI — hâlâ bekliyor).
3. Kullanıcı bu planı (ve Bölüm 21'deki açık kararları) gözden geçirip onaylar.
4. 13D.0 başlar — ancak bu ÜÇ koşul sağlandıktan SONRA.

**Bu oturumda DOĞRULANDI**: Hiçbir kaynak kod, sahne, prefab veya proje ayarı
değiştirilmedi — `git status` bu oturumun başındaki ve sonundaki hali AYNI (bkz. Bölüm 1).
Yeni dosya sadece bu plan belgesi + aşağıda listelenen üç dokümantasyon güncellemesi.

---

# EK (V2) — Derinlemesine Mimari Denetim, İkinci Tur (2026-12-16)

Bu ek, Bölüm 1-22'yi GEÇERSİZ KILMAZ — onları tamamlar/derinleştirir. 13C hâlâ manuel kabul
bekliyor, 13D implementasyonu hâlâ BAŞLAMADI, hiçbir kaynak kod/sahne/prefab/proje ayarı bu
turda da değiştirilmedi (bkz. EK-13 "Doğrulama").

## EK-1. Bu turda tamamlanan eksik analizler

Önceki raporun 3.7'de "incelenmedi" diye işaretlediği listeden bu turda GERÇEKTEN okunanlar:
`CarryableItem.cs` (tam), `NetworkCarryableItem.cs` (tam), `NetworkItemInteractionBridge.cs`
(Pickup/Drop/Throw/Withdraw/Feed/Collect akışlarının tamamı, satır 182-910 arası hedefli
okuma), `NetworkOutputStorage.cs`/`NetworkShipmentPackage.cs` (başlangıç/mirror deseni),
`NetworkPlayerSetup.cs` (disconnect/Drop akışı), `ConveyorSegment.cs`'in `Update`/`TryHandOff`/
`ClearOccupant`/`RestoreOccupant` gövdeleri (satır 396-475), Player script'lerinde tüm mevcut
klavye/mouse binding'leri (`grep` ile `Keyboard.current`/`Mouse.current` kullanımlarının tamamı),
Multiplayer klasöründe late-join/disconnect'e özel kod arayan bir `grep` taraması.

**Hâlâ tam okunmadı** (bu turda da, kota/öncelik nedeniyle): `NetworkRigidbody`'nin PAKET
içindeki (Netcode for GameObjects) tam implementasyonu (üçüncü taraf paket kodu, proje kodu
değil — incelemenin asıl değeri zaten proje tarafındaki KULLANIM NOKTALARINDAydı, onlar
okundu); Stage 10 `SaveManager`/`SaveGameData`/`SaveFileHandler`'ın tam içeriği (EK-11'de
SADECE 13E'ye hazırlık notu olarak, salt-okunur/yüzeysel bir bakışla ele alındı — kullanıcının
13. madde talimatı "13E implementasyonuna başlama" olduğu için derinlemesine denetim bilinçli
olarak YAPILMADI); `ConveyorShopTerminal.cs` (kontrol tuşu çakışması analizinde ihtiyaç
duyulmadı, terminal etkileşimi zaten E tuşuyla açılıyor, çakışma riski yok).

## EK-2. Yeni tespit edilen teknik sorunlar (dosya/metot referanslı)

1. **Başlangıç (scene-baked) makinede oyuncu-tetikli besleme/toplama bile ağa bağlı değil** —
   [NetworkItemInteractionBridge.cs:251-265](Assets/_Project/Scripts/Multiplayer/NetworkItemInteractionBridge.cs:251)
   `RequestFeedMachine`, makinenin/ürünün `NetworkObject`'i yoksa veya spawn edilmemişse
   doğrudan `machine.TryAcceptInput(carriedItem)`'ı YEREL çağırıyor — RPC'ye hiç gitmiyor.
   Kod yorumu bunu açıkça "bu dal PURCHASED/networked bir makine için çalışıyorsa KENDİSİ
   BUG'dır" diye işaretliyor. `WorkshopMultiplayer.unity`'deki sahneye gömülü orijinal kesim
   makinesinin gerçekten `NetworkObject` taşıyıp taşımadığı bu oturumda sahne üzerinden
   doğrulanmadı (kod yorumundan çıkarım, kesin değil) — eğer taşımıyorsa, Aşama 11'in
   "TAMAMLANDI" raporunun aksine, oyunun İLK makinesinde E-tuşuyla besleme/toplama
   multiplayer'da HENÜZ host-authoritative değil demektir. **13D.4 başlamadan önce Unity MCP
   ile `WorkshopMultiplayer.unity` sahnesindeki kesim makinesinin component listesi
   doğrulanmalı** — eğer gerçekten NetworkObject eksikse, bu 13C'yi değil Aşama 11'i
   ilgilendiren bir bulgudur ve ayrı değerlendirilmeli (13D'nin konveyör kapsamına girmez,
   CLAUDE.md'ye "bilinen risk" olarak not düşülmesi önerilir).
2. **`reqId`/istek kimliği GÖRÜNÜŞTE var ama GERÇEKTE hiçbir tekrar-işleme koruması
   sağlamıyor** — [NetworkItemInteractionBridge.cs:231](Assets/_Project/Scripts/Multiplayer/NetworkItemInteractionBridge.cs:231)
   `_feedRequestCounter`'dan türeyen `reqId`, `ExecuteFeedOnServer` (satır 317-353) içinde
   SADECE log etiketlemesi için kullanılıyor (`[FEED#{reqId}]`) — hiçbir yerde "bu reqId zaten
   işlendi mi" diye kontrol edilmiyor. Bu, 13D'nin Bölüm 8/Section 8 (atomik işlem güvenliği)
   için doğrudan bir şablon OLAMAYACAĞI anlamına geliyor — mevcut desen taklit edilirse
   idempotency YANILTICI bir şekilde "zaten var" sanılır. Somut öneri EK-9'da.
3. **Anti-sahtecilik deseni GERÇEK ve çalışıyor, ama sadece CurrentHolder'a bakıyor, mesafe
   kontrolü yok** — [NetworkItemInteractionBridge.cs:329](Assets/_Project/Scripts/Multiplayer/NetworkItemInteractionBridge.cs:329)
   `item.CurrentHolder != interactor` kontrolü host'un KENDİ görüşünü esas alıyor (istemcinin
   iddiasına güvenmiyor) — bu doğru ve 13D'nin yeni RPC'leri aynı deseni (host kendi state'ine
   bakar, client'ın gönderdiği veriye güvenmez) kopyalamalı. Ama hiçbir yerde oyuncunun
   makineye/segmente FİZİKSEL MESAFESİ kontrol edilmiyor — düşük öncelikli, bugüne kadar
   sorun yaratmamış (muhtemelen PlayerInteractor'ın raycast menzili zaten pratik bir sınır
   koyuyor), ama 13D'nin sökme/inşa RPC'leri EKLERKEN bu kontrolü de eklemesi (kullanıcının
   kendi Section 8 talebindeki "mesafe kontrolü" maddesi) önerilir — var olanı taklit etmek
   yeterli değil, bu NOKTADA var olandan daha katı olunmalı.
4. **`CarryableItem.EndAutomatedTransport()` PRIVATE — konveyör sökme için dışarıdan
   çağrılabilir bir "bırak" API'si yok** — [CarryableItem.cs:153-158](Assets/_Project/Scripts/Items/CarryableItem.cs:153)
   Bugün bir ürünün otomatik taşımadan çıkması SADECE `Interact()` (oyuncu E'ye basıp alır)
   üzerinden oluyor. Decision 2'nin "konveyör sökülünce ürün yere düşsün" gereksinimi bunu
   OYUNCUSUZ tetikleyebilmeli — yeni bir public metot gerekiyor (bkz. EK-7).
5. **`ConveyorSegment.ClearOccupant()` ürünü SİLİYOR, Decision 2 için KULLANILAMAZ** —
   [ConveyorSegment.cs:452-463](Assets/_Project/Scripts/Conveyors/ConveyorSegment.cs:452)
   Bu metot Stage 10 Save/Load'un "yüklemeden önce eski durumu temizle" ihtiyacı için yazılmış
   ve `Destroy(_occupant.gameObject)` çağırıyor. 13D'nin sökme kodu YANLIŞLIKLA bu metodu
   çağırırsa ürün kaybı (Decision 2'nin doğrudan yasakladığı davranış) oluşur. **13D.2 bu
   metodu DEĞİŞTİRMEMELİ, yanına yeni bir `ReleaseOccupantToFloor()` benzeri metot EKLEMELİ**
   (bkz. EK-7) — "var olan mantık kopyalanmaz" ilkesi burada "var olanı YANLIŞ AMAÇLA yeniden
   kullanma" tuzağına karşı okunmalı.
6. **Client tarafındaki bağımsız üretim, sadece bir "görsel gecikme" değil, GERÇEK bir gölge
   simülasyon** — `RawMaterialFeeder`/`ConveyorSegment` hiçbir Network* bileşeni taşımadığı
   (V1'de doğrulandı) VE bu scriptlerin `Instantiate()` çağırdığı item'lar hiçbir yerde
   `.Spawn()` edilmediği için: her client KENDİ bağımsız, asla paylaşılmayan `CarryableItem`
   GameObject'leri üretiyor, bunları kendi yerel `MachineController`/`OutputStorage`
   kopyalarına besliyor — bu, host'un paylaşılan ekonomisini/deposunu ETKİLEMİYOR (oyuncunun
   GÖRDÜĞÜ ortak sayılar zaten `NetworkEconomyBridge`/`NetworkOutputStorage`'ın host'tan
   mirror'ladığı değerler) ama her client'ın arka planda sessizce kendi local
   `PowerManager`/state'ini tüketip büyütmesi anlamına geliyor — şu an HİÇBİR görünür belirtisi
   yok (bu yüzden Aşama 11 testlerinde fark edilmemiş olması şaşırtıcı değil), ama 13D.4 host-
   authoritative geçişinin NEDEN gerekli olduğunu daha kesin gerekçelendiriyor.
7. **Late join'de dinamik konveyörler için ÖZEL bir senkron kodu YOK — ve muhtemelen
   GEREKMEYECEK** — `Multiplayer/` klasöründe `OnClientConnectedCallback`'in SADECE bağlantı
   UI'sında (`MultiplayerConnectionUI.cs`, `SteamConnectionUI.cs`) kullanıldığı, hiçbir veri
   senkron amaçlı kullanılmadığı doğrulandı. Bugünkü ekonomi/makine/depo/sipariş senkronu late
   join'de "bedavaya" çalışıyor — bunun nedeni NGO'nun kendi standart davranışı (yeni bağlanan
   client, o an spawn edilmiş TÜM NetworkObject'leri ve onların NetworkVariable'larının O
   ANKİ değerini otomatik alır; proje kodunda bunun için özel bir satır yok, YAZILMASINA DA
   GEREK YOK). **Sonuç**: 13D.4 dinamik konveyör segmentlerini gerçek `NetworkObject.Spawn()`
   ile temsil ettiği an, late join SORUNU AYRICA ÇÖZÜLMESİ GEREKEN BİR MADDE DEĞİL, NGO'nun
   var olan mekanizmasının doğal bir sonucu olacak — bu, EK-6'daki mimari A tercihini daha da
   güçlendiriyor. (Bu, "muhtemelen" değil, NGO'nun belgeli/standart spawn-replikasyon
   davranışına dayanıyor — ama bu projede UÇTAN UCA gerçek bir LAN testiyle DOĞRULANMADI,
   13D.7'nin gerçek Host+Client testinde ilk kez doğrulanacak.)

## EK-3. Para iadesi — kesin, deterministik dağıtım algoritması

Kullanıcının verdiği örnek ($3,33 × 3 segment = $10 toplam, ayrı ayrı yuvarlarsan $9 çıkıyor)
gerçek bir risk — **çözüm: segment payları toplam üzerinden değil, charged (tam sayı) toplamın
kendisi üzerinden "en büyük kalan" (largest remainder / Hamilton apportionment) yöntemiyle
dağıtılmalı, ve bu dağıtım SATIN ALMA ANINDA (ConveyorPlacementController.PlaceModule/
BuildAndWireChain içinde) BİR KERE yapılıp her segmentin PurchaseCost'una donmuş şekilde
yazılmalı** — iade anında hiçbir yeniden hesaplama yapılmaz, sadece önceden donmuş değerler
toplanır.

**Algoritma** (N segmentlik bir hat, toplam uzunluk `L`, `chargedTotal = Mathf.RoundToInt(ComputeCost(L))` — bugünkü [ConveyorPlacementController.cs:263](Assets/_Project/Scripts/Player/ConveyorPlacementController.cs:263) ile AYNI formül, değişmiyor):

1. Her segment için `share_i = (length_i / L) * chargedTotal` (float) — DİKKAT: ham
   `length_i * costPerUnitLength` değil, zaten TAM SAYIYA yuvarlanmış `chargedTotal`'ın
   uzunluk-orantılı payı. Bu seçim `Σ share_i = chargedTotal` eşitliğini TANIM GEREĞİ garanti
   eder.
2. `base_i = Mathf.FloorToInt(share_i)`, `remainder_i = share_i - base_i`.
3. `leftoverUnits = chargedTotal - Σ base_i` — matematiksel olarak her zaman `[0, N-1]`
   aralığında bir tam sayıdır (standart apportionment özelliği).
4. Segmentleri `remainder_i`'ye göre AZALAN sırada sırala; eşitlik durumunda **InstanceId'nin
   build sırasındaki sabit üretim sırasına** göre deterministik sırala (host/client arasında
   ve Save/Load sonrasında aynı sonucu vermesi için şart — rastgelelik/Dictionary sıralaması
   KULLANILMAMALI).
5. Sıralı listenin İLK `leftoverUnits` elemanına `cost_i = base_i + 1`, kalanlara
   `cost_i = base_i` ata.
6. `cost_i`, `MarkAsPlayerPlaced(..., purchaseCost: cost_i, ...)` ile DONDURULUR (mevcut alan,
   sadece HESAPLANMA YÖNTEMİ değişiyor — veri modeli değişikliği yok, `PurchaseCost`'un tipi
   float kalabilir, sadece artık hep tam sayı bir değer taşıyacak).

**Garanti edilenler**: `Σ cost_i === chargedTotal` (tanım gereği, yuvarlama farkı kalmaz) ·
uzunluk-orantılı adil dağıtım · sökme sırası sonucu etkilemez (her `cost_i` yerleştirme anında
sabitlenir, sökme sırasında sadece okunur) · fiyat değişikliği geçmişi etkilemez (zaten mevcut
`MarkAsPlayerPlaced` donmuş alan davranışı) · başlangıç segmentleri `IsPlayerPlaced=false`
olduğu için zaten $0 (mevcut `TryMarkRefunded` guard'ı, değişiklik yok) · çift iade zaten
`RefundClaimed` ile engelli (değişiklik yok).

**10 sayısal test senaryosu**:

| # | Senaryo | `length_i` | `chargedTotal` | `share_i` | `cost_i` | Doğrulama |
|---|---|---|---|---|---|---|
| 1 | Eşit 3 segment, tam sayı toplam | 1,1,1 (L=3), $1/m | 3 | 1,1,1 | 1,1,1 | Σ=3 ✓, kalan=0 |
| 2 | **Kullanıcının kendi örneği** | 1,1,1 (L=3), ham $3,333/segment | 10 | 3.33,3.33,3.33 | 4,3,3 (kalan=1, en büyük remainder'a) | Σ=10 ✓ (naif yöntem 9 verirdi) |
| 3 | Farklı uzunluk, remainder eşitliği | 1,2,3 (L=6), $2,5/m | 15 | 2.5,5.0,7.5 | 3,5,7 (kalan=1, iki 0.5 remainder'dan deterministik sıradaki ilkine) | Σ=15 ✓ |
| 4 | Tek segment (N=1) | 5 (L=5), $3/m | 15 | 15.0 | 15 | Σ=15 ✓, kalan=0 |
| 5 | Çok küçük segment $0 alabilir | 0.1, 9.9 (L=10), $1/m | 10 | 0.1,9.9 | 0,10 | Σ=10 ✓ — $0 alması BUG değil, kabul edilebilir |
| 6 | Düşük toplam, aşağı yuvarlama | 0.49×3 (L=1.47), $1/m | 1 | 0.333×3 | 1,0,0 (kalan=1) | Σ=1 ✓ |
| 7 | Büyük N (kavramsal) | 40 segment | — | — | — | `leftoverUnits` HER ZAMAN `≤ N-1`, garanti ölçekte de geçerli |
| 8 | Sökme sırası bağımsızlığı | Senaryo 3'ün {3,5,7}'si | 15 | — | — | Tek seferde tüm hat=15; veya sırayla seg1(3)+seg3(7)+seg2(5)=15 — AYNI |
| 9 | Çift iade koruması | Herhangi bir segment | — | — | — | İlk sökmede `RefundClaimed=true`; tekrar istekte `TryMarkRefunded` false döner, $0 |
| 10 | Satın alma sonrası fiyat değişikliği | `cost_i` donmuş | — | — | — | `ConveyorDefinition.costPerUnitLength` sonradan değişse bile donmuş `cost_i` okunur, etkilenmez |

## EK-4. LineId / OriginalBuildId — mevcut kodun kendi belirsizliği

Mevcut `LineId` (13C.3'ten beri) **"inşaat partisi" (build-batch) kimliğidir, "güncel fiziksel
bağlantı" kimliği DEĞİLDİR** — bu, kullanıcının sorduğu ayrımın KODDA ZATEN (isimlendirilmeden)
var olduğu anlamına geliyor: `ConveyorLineReversal.TryReverseLine(string lineId, ...)`
(canlı-sahne sarmalayıcısı) segmentleri FİZİKSEL BAĞLANTIYI YÜRÜYEREK değil, **STOKLANMIŞ
LineId alanını PAYLAŞANLARI filtreleyerek** topluyor. Yani bugün bile, iki ayrı inşaatla
yapılmış hat sonradan birbirine bağlansa, "tüm hattı ters çevir" komutu sadece BİR LineId'nin
segmentlerini kapsar — tüm fiziksel hattı değil.

**Sonuç/risk seviyesi düşürüldü**: Bu daha önce "büyük risk" olarak işaretlenmişti; ama
`ConveyorLineReversal`'ın MUTASYONDAN ÖNCE TAM DOĞRULAMA yapan atomik tasarımı (V1'de
doğrulandı) sayesinde, bölünmüş/tutarsız bir LineId grubu üzerinde ters çevirme denenirse
sonuç VERİ BOZULMASI değil, **doğrulama hatasıyla reddedilen bir işlemdir** ("free line"/
head-tail kontrolü zaten bunu yakalar). Yani gerçek etkisi: kullanıcı parçalanmış bir hattı
ters çevirmeye çalışırsa işlem başarısız olur (can sıkıcı ama güvenli), para/ürün kaybı olmaz.

**Öneri**: `OriginalBuildId` diye YENİ bir alan EKLEMEYE gerek yok — hiçbir 13D gereksinimi
(iade zaten segment-bazlı donmuş `PurchaseCost` ile bağımsız çalışıyor) bunu gerektirmiyor,
gereksiz veri modeli büyümesi olur. Bunun yerine:
- `LineId` MEVCUT haliyle (build-time Guid) kalır, "tüm hat sök" işlemi 13C.3'teki AYNI
  "LineId paylaşanları filtrele" deseniyle uygulanır (yeni risk eklemez, kanıtlanmış kodu
  tekrar kullanır).
- **Yeni, küçük, izole bir mantık**: bir ORTA segment sökülüp hat ikiye bölündüğünde, kalan
  iki parçadan BİRİ (deterministik kural: daha BÜYÜK parça — segment sayısınca) eski LineId'yi
  korur, DİĞERİ `Guid.NewGuid()` ile yeni bir LineId alır. Bu, `ConveyorConnectionFinder`'ın
  zaten var olan bağlantı-yürüme yardımcılarını kullanan, `ConveyorRemovalController`'a
  eklenecek ayrı bir adım — `ConveyorLineReversal`'a DOKUNMAZ.
- İki bağımsız hattın sonradan birleşmesi durumunda LineId'leri BİRLEŞTİRME (iki parçayı tek
  LineId altına toplama) şu an için ERTELENİYOR — kullanıcı onayı gerekmeyen, sadece "tüm hat
  sök" davranışının bugünkünden daha dar/parçalı çalışmasına (birleşmiş hattın SADECE bir
  LineId'lik kısmı tek seferde sökülebilir) yol açan, KABUL EDİLEBİLİR bir sınırlama olarak
  not düşülüyor — kullanıcı isterse 13D.1'de birleştirme mantığı da eklenebilir (açık karar,
  Bölüm 21'e eklendi).

## EK-5. Host otorite modeli — HasPower'dan bağımsız açık bir "SimulationAuthority" kontrolü

Kullanıcı haklı: `HasPower=false` elektrik kapasitesi kavramıdır, multiplayer yetki kavramı
değildir — bugün `NetworkMachineController`'ın bu ikisini birbirine bağlamasının İŞE YARAMASI
bir tesadüf/yan etkidir, 13D'nin yeni sınıflarının kopyalayacağı bir desen OLMAMALI.

**Öneri**: `MachineController.CanReverseDirection`'ın zaten kullandığı
`NetworkEconomyBridge.Instance == null || NetworkEconomyBridge.Instance.IsServer` ifadesi
tek bir paylaşılan statik yardımcıya çıkarılmalı (öneri: `Shiftworks.Multiplayer.
SimulationAuthority.IsAuthoritative` adında salt-okunur bir `static bool` property) — tek
oyunculu sahnede (NetworkManager yok) her zaman `true`, multiplayer'da sadece host'ta `true`.
Bu, YENİ bir sınıf ama YENİ bir KAVRAM değil — var olan, kanıtlanmış ifadeyi tek yere toplamak.

**Nereye uygulanmalı**: `ConveyorSegment.Update()`/`RawMaterialFeeder`'ın kendi üretim
döngüsünün EN BAŞINA bir `if (!SimulationAuthority.IsAuthoritative) { /* 13D.4: görsel
interpolasyon; return; } `guard'ı.

**"Sadece Update'i durdurmak yeterli mi?" — EVET, ŞU KOŞULLA**: Bu projede konveyör/besleyici
zincirinin HER adımı (`TryHandOff`, `TryAccept`, `TryAutoDetectDroppedItem`) SADECE ilgili
segmentin KENDİ `Update()`'i içinden tetikleniyor — hiçbir yerde bu metotlar bağımsız bir
coroutine/event/RPC'den çağrılmıyor (bu oturumda `ConveyorSegment.cs` satır 396-475 ve
`RawMaterialFeeder`'ın genel yapısı — V1'de tam okundu — bu doğrulamayı destekliyor). Oyuncu-
tetikli besleme/toplama (`E` tuşu) ZATEN `NetworkItemInteractionBridge` RPC'siyle AYRI ele
alınıyor (EK-2 madde 1'deki istisna dışında) — yani SimulationAuthority guard'ı SADECE
otomatik/konveyör zincirini durdurmak için yeterli, oyuncu-tetikli yollara ayrıca dokunmaya
gerek yok. Tek incelik: guard, `Update()`'in EN BAŞINA konmalı (bugünkü kod zaten `_occupant
== null` kontrolünden ÖNCE `AnimateMarkers()` çağırıyor — görsel animasyon SimulationAuthority'
den bağımsız, her client'ta çalışmaya devam etmeli, SADECE üretim/taşıma mantığı durmalı —
guard'ın animasyon çağrısından SONRA, taşıma mantığından ÖNCE yerleştirilmesi gerekiyor).

## EK-6. Dinamik konveyör ağ mimarisi — üç seçeneğin karşılaştırması (formülle, ölçülmeden)

| Kriter | A: Segment-başına NetworkObject | B: Hat-başına NetworkObject + segment listesi | C: Merkezi durum yöneticisi |
|---|---|---|---|
| NetworkObject sayısı | = N (segment sayısı) | ≈ hat sayısı (N'den çok daha az) | O(1) |
| Kısmi (tek segment) sökme | Doğal — tek NetworkObject despawn | ZOR — hat ortasından bölünme, listeyi ikiye ayırmayı gerektirir (Decision 1'in ÖNCELİKLİ senaryosuyla DOĞRUDAN çatışır) | Mümkün ama merkezi state'te manuel indeks yönetimi gerekir |
| Spawn/despawn maliyeti | O(k), k=işlem büyüklüğü, N'den bağımsız | O(1) obje ama liste-içi mutasyon O(etkilenen eleman) | O(1) obje, state mutasyonu merkezi |
| Host/Client CPU (tahmini, ÖLÇÜLMEDİ) | Baz maliyet ≈ O(N × bağlı istemci) her tick'te dirty-check (NGO'nun kendi optimizasyonu: değişiklik yoksa trafik ~0) | Daha düşük obje sayısı → daha düşük baz tick maliyeti | En düşük obje sayısı, ama custom senkron mantığının kendi CPU maliyeti ölçülmeden bilinmiyor |
| Late join maliyeti | O(N) tek seferlik spawn mesajı | O(hat sayısı), daha küçük patlama | O(1) obje + tüm state'in tek seferlik transferi |
| Save/Load uyumu | Bugünkü 1:1 segment↔kayıt eşlemesiyle BİREBİR uyumlu | Yeni bir liste-serileştirme şeması gerekir | En çok yeni şema gerektirir |
| Mevcut NGO deseniyle uyum | **YÜKSEK** — satın alınan makine yerleştirmenin (`NetworkEconomyBridge.ExecutePlacementOnServer`) KANITLANMIŞ Instantiate+Spawn deseniyle BİREBİR aynı | Orta — `NetworkList<T>` projede HİÇ kullanılmamış (grep ile doğrulandı), yeni desen riski | Düşük — CLAUDE.md'nin "kapsamlı mimari yeniden yazım" yasağına en çok yaklaşan seçenek |
| Geliştirme karmaşıklığı | Düşük (var olanı kopyala/uyarla) | Orta-Yüksek | Yüksek |
| 8 oyuncuya ölçeklenebilirlik | Teorik tavan ölçülmeli (13D.7) ama mimari seçimi aşan, N×client'a bağlı EVRENSEL bir maliyet — B/C de aynı temel maliyeti farklı yerde taşır |

**Öneri (V1'in sonucu DOĞRULANDI, derinleştirildi)**: **A** — en düşük risk, en çok kod yeniden
kullanımı, Decision 1'in (parçalı sökme) öncelikli senaryosunu doğal karşılıyor. Yüksek
segment sayısında (>1000) gerçek bir CPU tavanı çıkarsa, GELECEKTE (13D kapsamı dışı) A'nın
üzerine "küçük gruplar halinde NetworkObject'leri birleştirme" gibi bir optimizasyon
eklenebilir — şimdi tasarlanmıyor, sadece bir kaçış yolu olarak not düşülüyor.
Ölçülmemiş hiçbir sayı gerçek benchmark gibi sunulmadı — yukarıdaki tüm "tahmini" ifadeler
13D.7'de gerçek Profiler ölçümüyle doğrulanacak.

## EK-7. Ürün yaşam döngüsü — gerçek kod, gerçek durum geçişleri

Kodda GERÇEKTEN var olan durumlar (varsayımsal bir "durum enum'u" YOK — durum, birkaç bool/
referans alanının KOMBİNASYONUNDAN türüyor): **Serbest/fizik** (`!IsHeld && !IsAutomated`) ·
**Oyuncu elinde** (`IsHeld`, `CurrentHolder != null`, `Rigidbody.isKinematic=false` ama
`useGravity=false`) · **Otomatik/konveyörde** (`IsAutomated`, `Rigidbody.isKinematic=true`,
`detectCollisions=false`, pozisyon `SetAutomatedPosition` ile elle atanıyor) · **Makine
içinde** (ürün objesi YOK EDİLMİŞ durumda — `MachineController.TryAcceptInput` muhtemelen
item'ı tüketip Destroy ediyor, bu oturumda satır-satır re-doğrulanmadı ama V1'de dosyanın
genel yapısı okunmuştu) · **Depoda** (`OutputStorage.StoredCount`, ayrı bir sayaç — item
GameObject'i YOK, sadece sayı) · **Paket/teslimat** (`ShipmentPackage`, ayrı bir GameObject).

**Kritik bulgu — "aynı anda hem taşınıyor hem konveyörde" MÜMKÜN DEĞİL, yapısal olarak
engelli**: [CarryableItem.cs:58-61](Assets/_Project/Scripts/Items/CarryableItem.cs:58)
`CanInteract` = `!IsHeld && !IsAutomated && _networkAvailable` — ve `Interact()` (satır 70-80)
`IsAutomated` iken çağrılırsa ÖNCE `EndAutomatedTransport()`'u çağırıp otomatik durumu
kapatıyor, SONRA elde tutmayı başlatıyor — tek bir atomik C# metodu içinde, iki durumun asla
ÇAKIŞMADAN geçiş yapmasını garanti ediyor. **Host/client aynı ürünün bağımsız kopyasını
oluşturabilir mi?** Oyuncu-tetikli pickup/feed/collect için HAYIR (RPC+CurrentHolder anti-
sahtecilik korumalı, EK-2 madde 3) — ama EK-2 madde 6'daki "gölge üretim" nedeniyle, konveyör/
besleyici ZİNCİRİNİN ürettiği item'lar için EVET, her client kendi bağımsız kopyasını üretiyor
(sadece host'un ürettiği görünür/paylaşılan değildir). **Client bağlantısı koptuğunda elindeki
ürüne ne oluyor?** [NetworkPlayerSetup.cs:91-113](Assets/_Project/Scripts/Multiplayer/NetworkPlayerSetup.cs:91)
zaten güvenli — `OnNetworkDespawn`'da host, o oyuncunun tuttuğu item'ı bulup `Drop()` çağırıyor
(zaten TEST EDİLMİŞ, Stage 11C düzeltmesi, DOKUNULMAYACAK).

**Decision 2 (fiziksel bırakma) için somut, YENİ gereken API** (henüz YAZILMADI, sadece
tasarım): `CarryableItem`'a PUBLIC bir `ReleaseToFloor()` metodu (bugünkü private
`EndAutomatedTransport()`'u saran) · `ConveyorSegment`'e `ClearOccupant()`'ın YANINA (onu
DEĞİŞTİRMEDEN) yeni bir `ReleaseOccupantToFloor()` metodu — occupant'ı `Destroy` ETMEDEN,
`item.ReleaseToFloor()` çağırıp `_occupant=null; _progress=0f` yapan. **Zaten BEDAVA çalışan
alt-gereksinimler**: "yakındaki konveyörlerce yeniden algılanma" — `TryAutoDetectDroppedItem`
(Stage 13B) zaten bunu yapıyor, DOKUNULMUYOR · "taşıma sırasında sökmede tam-bir-kez bırakma" —
Unity'nin tek-thread'li ana döngüsü bunu YAPISAL OLARAK garanti ediyor (gerçek bir eşzamanlılık
riski yok, sadece yeni metodun `_occupant==null` durumuna karşı null-safe olması yeterli) ·
"çoklu segment aynı anda sökülürse çakışmama" — her segment kendi occupant'ını KENDİ dünya
pozisyonunda bırakıyor, segmentler farklı konumlarda olduğu için doğal olarak çakışmıyor
(bitişik iki segmentin ucunda hafif kümelenme olabilir, işlevsel bir sorun değil).

## EK-8. Kontrol tuşu çakışması denetimi

`grep` ile Player klasöründeki TÜM `Keyboard.current`/`Mouse.current` kullanımları tarandı:
`E`=etkileşim (`PlayerInteractor.cs:80`) · `Esc`=bağlama göre iptal (`PlayerInteractor.cs:85`,
`ConveyorPlacementController.cs:154`, `MachinePlacementController.cs:123`) · `Tab`=inşa
modunda alternatif rota önerisini aç (`ConveyorPlacementController.cs:312`, SADECE inşa modu
aktifken) · `Sol tık`=bağlama göre (rota başlat/onayla, makine yerleştir, bırak-fallback)
(`ConveyorPlacementController.cs:195,308`, `MachinePlacementController.cs:138`,
`PlayerInteractor.cs:528`) · `G`=fırlat (`PlayerInteractor.cs:523`) · `R`=makine yerleştirmede
döndür (`MachinePlacementController.cs:129`). **`F` tuşu projede HİÇBİR YERDE kullanılmıyor**
(grep ile proje genelinde doğrulandı) — önerilen sökme-modu tuşu ÇAKIŞMASIZ.

**`Tab`'ın tekrar kullanımı güvenli mi?** Evet, KOŞULLU olarak: `Tab` bugün SADECE
`ConveyorPlacementController.IsActive` (inşa modu) iken okunuyor; önerilen sökme modu AYRI,
KARŞILIKLI DIŞLAYICI bir mod olacağı için (`PlayerInteractor.SetPlacementModeActive`'in zaten
var olan `IsInputSuspended` tekli-bayrak deseniyle) aynı tuşun farklı modda farklı anlam
taşıması `Esc`'in zaten yaptığı şeyin (bağlama göre iptal) AYNISI — yeni bir çakışma riski
eklemiyor, SADECE inşa modu ve sökme modu AYNI ANDA AKTİF OLAMAZ kuralının kesin uygulanması
şart (önerilen: `ConveyorRemovalController.BeginRemovalMode`, `ConveyorPlacementController.
IsActive` true ise reddetmeli, ve tersi).

**Henüz netleşmemiş, implementasyonda karar verilmesi gereken**: sökme moduna girerken oyuncu
elinde item TAŞIYORSA ne olmalı (önerilen: izin verme, "eliniz boşken sökme moduna girin" —
`ConveyorPlacementController.BeginBuildMode`'un bugün AÇIKÇA bu kontrolü yapıp yapmadığı bu
oturumda doğrulanmadı, implementasyon öncesi kontrol edilmeli). Tuş değişikliği bu oturumda
YAPILMADI, sadece çakışma analizi tamamlandı.

## EK-9. Atomik işlem ve RPC güvenliği — somut idempotency tasarımı

Mevcut `reqId` deseninin YANILTICI olduğu EK-2 madde 2'de tespit edildi — 13D'nin yeni RPC'leri
için GERÇEK bir koruma öneriliyor: Host tarafında, HER bağlı client için, HER işlem KATEGORİSİ
(build/remove/reverse — ayrı ayrı) için **tek bir `int lastProcessedRequestId` tutan küçük bir
`Dictionary<ulong, int>`** (bellek kullanımı O(bağlı client sayısı), sınırsız büyümez — client
ayrılınca kaydı silinir, `NetworkPlayerSetup`'ın zaten yaptığı disconnect temizliğine eklenir).
Client, her yeni istekte KENDİ monoton artan sayacını gönderir (mevcut `_feedRequestCounter`
deseniyle AYNI, sadece artık GERÇEKTEN kontrol ediliyor); ServerRpc handler'ı, gelen
`requestId <= lastProcessedRequestId[senderClientId]` ise işlemi SESSİZCE reddeder (ne para
değişir ne obje oluşur), aksi halde işler ve sayaçları günceller. NGO'nun ServerRpc'leri zaten
Unity ana thread'inde SIRALI çalıştığı için (projenin kendi kodunda ayrıca doğrulanmadı, NGO'nun
standart/belgeli davranışı — V1'de de bu varsayımla "ekstra thread-lock gerekmez" sonucuna
varılmıştı, bu tur bunu DEĞİŞTİRMİYOR) bu sözlüğe eşzamanlı erişim riski yoktur, kilit
gerekmez. `Destroy()`'un frame sonuna ertelenmesi: bir segment `Destroy()` edildikten SONRA
aynı frame içinde ona referans veren bir RPC/çağrı gelirse, Unity'nin "sahte null" davranışı
(`== null` operatörü destroy edilmiş ama henüz gerçekten silinmemiş nesneler için `true`
döner) zaten GÜVENLİ bir sinyal verir — yeni kod bu nesnelere erişmeden önce her zaman `== null`
kontrolü yapmalı (projenin geri kalanında zaten yaygın bir desen, örn. `CarryableItem.cs:178`
yorumunda da bahsediliyor).

## EK-10. Late join ve disconnect — bulgular

EK-2 madde 7'de detaylandırıldığı gibi: ekonomi/makine/depo/sipariş zaten NGO'nun standart
`NetworkVariable` spawn-senkron davranışıyla "bedava" çalışıyor, özel kod yok ve 13D.4 sonrası
da gerekmeyecek — TEK KOŞUL, dinamik segmentlerin gerçekten `NetworkObject.Spawn()` edilmesi
(mimari A, EK-6). Disconnect (tutulan item'ın bırakılması) zaten `NetworkPlayerSetup.cs:91-136`
içinde ÇALIŞIYOR ve test edilmiş — DOKUNULMUYOR. **Yeni gereken**: önizleme sırasında
(henüz RPC gönderilmemiş, sadece client-local bir "hayalet" rota/sökme önizlemesi) bağlantı
kopması zaten hiçbir sunucu durumunu etkilemiyor (önizleme asla host state'ine yazmıyor, EK-9
tasarımıyla tutarlı) — bu nedenle ÖZEL bir "önizleme sırasında disconnect" temizlik kodu
GEREKMİYOR, sadece client'ın kendi local nesnelerini (varsa önizleme ghost prefab'ları) normal
sahne/obje yaşam döngüsü zaten temizler. Host disconnect: CLAUDE.md'nin zaten belirttiği gibi
otomatik host migration 13D kapsamı DIŞI, mevcut davranış (oturum sona erer) korunuyor.

## EK-11. 13E Save/Load hazırlık notu (salt-okunur, implementasyon YOK)

Bu alt-başlık SADECE kullanıcının "13E implementasyonuna başlama" talimatına uyularak not
düşülüyor, Stage 10 kod tabanı bu turda DERİNLEMESİNE incelenmedi (sadece `ConveyorSegment.
RestoreOccupant`/`ClearOccupant`'ın var olduğu zaten biliniyordu). Riskler, implementasyon
YAPILMADAN, sadece gözlem olarak: (1) dünya item'larının yüklemede çoğalması riski muhtemelen
"yükleme öncesi sahnedeki TÜM mevcut item'ları temizle, SONRA kayıttakileri yeniden oluştur"
sırasının `Destroy()`'un frame-sonu ertelemesiyle çakışmasından kaynaklanıyor olabilir —
KESİN TEŞHİS için Stage 10'un asıl yükleme kodu (bu turda okunmadı) incelenmeli; (2) donmuş
`PurchaseCost`/`LineId`/`InstanceId` zaten JSON-serileştirilebilir basit tipler (float/string)
olduğu için 13E'nin bunları kaydetmesi ek bir veri modeli değişikliği gerektirmeyecek; (3)
sökülmüş bir başlangıç (free/starter) segmentinin yüklemede "geri gelmemesi" için, 13E'nin
kayıt şemasına "bu starter segment sökülmüş" bilgisini (ya pozitif bir "mevcut segmentler
listesi" ya da negatif bir "sökülmüş starter ID'leri" listesi) eklemesi gerekecek — hangisi
olacağı 13E'nin kendi tasarım kararı, burada ÖNERİ dışında bir şey yapılmadı.

## EK-12. Test planı eklemeleri

Önceki 50 maddelik listeye (Bölüm 17) EK olarak, bu turda istenen hata senaryoları:

| # | Senaryo | Doğrulama yöntemi |
|---|---|---|
| 51 | Yuvarlama nedeniyle eksik/fazla iade (EK-3 senaryo 2 ve 6) | [EM] — largest-remainder algoritmasının kendisi saf/deterministik, birim testle doğrulanabilir |
| 52 | Hat kimliği bölünmesi (EK-4) — ortadan sökme sonrası iki parçanın LineId'si | [EM] |
| 53 | Tekrarlanan sökme talebi (aynı requestId iki kez) | [EM] (ServerRpc handler saf mantığı reflection ile çağrılabilir) veya [PM] |
| 54 | Ürün aktarımı sırasında (TryHandOff ortasında) sökme | [PM] — gerçek zamanlama, reflection'la simüle edilmeli |
| 55 | Client tarafında bağımsız üretim (EK-2 madde 6) — host state'i etkilemediğinin doğrulanması | [LAN] |
| 56 | Client elektrik göstergesi tutarsızlığı | [LAN] |
| 57 | Gecikmiş ağ mesajları (eski requestId'li RPC geç gelirse) | [EM] — EK-9 tasarımının saf mantık testi |
| 58 | Late join sırasında fabrika değişikliği (yeni oyuncu bağlanırken host inşa/sökme yapıyor) | [LAN] — gerçek iki-client testi gerekiyor |
| 59 | Ürün taşırken bağlantı kopması | [LAN] |
| 60 | Sökülmüş başlangıç konveyörünün Save/Load sonrası geri gelmesi | [REG] + 13E implementasyonu sırasında yeniden değerlendirilecek, 13D'de test EDİLEMEZ (henüz dinamik sökme yok) |

[EM]=EditMode birim testi, [PM]=Unity MCP ile reflection-tetiklemeli canlı Play Mode testi
(GERÇEK klavye/mouse girdisi DEĞİL), [LAN]=gerçek Host+Client iki-makine/iki-pencere LAN
testi, [REG]=regresyon (mevcut davranışın bozulmadığının doğrulanması).

## EK-13. Doğrulama

Bu tur boyunca okunan HER dosya salt-okunur `Read`/`Grep` ile incelendi — hiçbir `Edit`/`Write`
kaynak kod/sahne/prefab dosyasına uygulanmadı. Tek yazma işlemleri: bu plan belgesine EK (V2)
bölümü + `CLAUDE.md`/`docs/PROJECT_STATUS.md`/`docs/ROADMAP.md`'ye kısa planlama notları.
Hiçbir otomatik test yeniden çalıştırılmadı (talimat gereği), hiçbir ekran görüntüsü alınmadı,
ikinci bir batch-mode Unity süreci başlatılmadı, Steam'e dokunulmadı, gerçek kayıt dosyası
açılmadı/değiştirilmedi. 13C'nin "manuel kabul bekliyor" durumu DEĞİŞMEDİ, 13D implementasyonu
BAŞLAMADI, commit/push YAPILMADI.

## EK-14 (2026-12-21) — Aşama 13C.7 uyumluluk notları (yukarıdaki plan DEĞİŞTİRİLMEDİ, sadece ek)

Kullanıcının 13C.7'de onaylayıp uygulattığı iki karar (dikişsiz dinamik konveyör mesh'i + akıllı
ürün yerleştirme — tam ayrıntı `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md` Bölüm 13) bu planın
YUKARIDAKİ hiçbir bölümünü geçersiz kılmıyor. Bu EK sadece iki sistemin birlikte nasıl
çalışacağını kaydediyor; **13D implementasyonu bu EK ile de BAŞLAMADI.**

1. **Dinamik mesh ve 13D'nin kısmi sökme akışı**: `ConveyorBeltMeshBuilder.Build(...)` saf bir
   fonksiyondur — tek girdisi `ConveyorCurveTile.CenterlineSamples`/`CenterlineTangents`'tır,
   segment'in `InstanceId`/`SourceDefinitionId`/`LineId`/`PurchaseCost` gibi hiçbir 13D alanını
   OKUMAZ/YAZMAZ. 13D.2'nin (kısmi sökme) bir segmenti silip komşularının mesh'ini yeniden
   hesaplaması gerektiğinde, bu fonksiyon DEĞİŞİKLİK GEREKTİRMEDEN tekrar çağrılabilir — tek
   gereken, kalan komşu tile'ların KENDİ `CenterlineSamples`/`Tangents`'ının (zaten `ConveyorSegment`
   üzerinde player-placed modüllerde mevcut OLMASI GEREKİYOR, şu an sadece `ConveyorPlacementController.
   PlaceModule` sırasında GEÇİCİ olarak kullanılıp `ConveyorCurveTile` struct'ı atılıyor,
   `ConveyorSegment`'in KENDİSİNDE KALICI OLARAK SAKLANMIYOR). **Yeni bulgu/risk**: 13D.2
   başladığında, bir segmentin kendi `CenterlineSamples`/`Tangents`'ını (ya da en azından mesh'i
   yeniden üretmeye yetecek eğri parametrelerini) KALICI olarak saklaması gerekebilir — şu anki
   `ConveyorSegment` bunu YAPMIYOR (mesh bir kere inşa edilip `BeltVisual.sharedMesh`'e atanıyor,
   kaynak örnek verisi atılıyor). Kısmi sökme sonrası KALAN bir tile'ın mesh'ini DEĞİŞTİRMEYE
   gerek yoksa (13D.2'nin mevcut tasarımı sadece SİLİNEN segmentleri kaldırıp kalanlara
   dokunmuyorsa) bu risk hiç gerçekleşmez — ama eğer 13D.2 kısmi sökme sonrası kalan bir ucun
   mesh'ini "kısaltma" gibi bir davranış eklerse, bu yeni alanın eklenmesi gerekir. **13D.2
   tasarımı netleşene kadar bu sadece bir not, bir engel DEĞİL.**
2. **Multiplayer (13E) regenerasyonu**: Mesh inşası deterministik ve saf olduğu için, host'un
   `CenterlineSamples`/`Tangents`'ı (ya da bunları yeniden üretecek `Start`/`End`/teğet
   parametrelerini) `NetworkObject.Spawn` ile her client'a iletmesi yeterli — her client kendi
   `ConveyorBeltMeshBuilder.Build(...)` çağrısıyla ÖZDEŞ (bit-eşdeğer, bkz. Bölüm 13.1'deki test)
   bir mesh üretir. Bu, 13D'nin mevcut planındaki "host kontrollü hibrit senkronizasyon" kararıyla
   (Karar 6) doğrudan uyumlu — host SADECE veri gönderir, mesh inşası her client'ta yerel ve ucuz.
3. **Akıllı ürün yerleştirmenin multiplayer boşluğu (YENİ iş kalemi, 13D'nin onaylı 7 kararının
   KAPSAMINDA DEĞİL)**: `PlayerInteractor.TryPlaceOnConveyor` şu an SADECE `NetworkItemInteractionBridge.
   Instance == null` (tek oyunculu) dalında çalışıyor — multiplayer'da oyuncular G'ye bastığında
   hâlâ eski fiziksel bırakma davranışını görüyor (regresyon DEĞİL, bilinçli bir kapsam sınırı).
   13D/13E host-authoritative üretime geçtiğinde, bu özelliğin multiplayer'a taşınması muhtemelen
   `NetworkItemInteractionBridge`'e yeni bir "hedefli konveyör yerleştirme" `ServerRpc`'si eklenmesini
   gerektirecek — mevcut `TryPickUp`/`TryDrop` RPC şablonunun (Request→ServerRpc→host-taraflı
   `TryAcceptAtProgress` çağrısı→`ClientRpc` ile sonucu yansıtma) doğrudan genişletilmesiyle
   yapılabilir gibi görünüyor (13D'nin zaten `NetworkEconomyBridge.ExecutePlacementOnServer`
   için önerdiği Request→ServerRpc→ClientRpc şablonuyla AYNI desen). **Bu, 13D'nin alt aşama
   sıralamasına (13D.0-13D.7) resmi olarak EKLENMEDİ** — sadece burada kayda geçiriliyor, 13D
   başladığında kullanıcıyla birlikte kapsam/sıra kararı verilmeli.
4. **`CarryableItem.BeginAutomatedTransport`'un `if (IsHeld) return;` koruması**: 13C.7'nin
   çifte-sahiplik hatasını bulup düzelttiği bu koruma, 13D'nin EK (V2) bölümünde zaten belgelenen
   "ürün yaşam döngüsü" analizine doğrudan ilgili bir veri noktası — 13D'nin fiziksel bırakma
   (Decision 2) için tasarlayacağı YENİ metotların da AYNI "önce elden bırak, sonra otomatik
   duruma geçir" sıralama kuralına uyması gerekecek (aksi halde aynı sınıf hata tekrarlanabilir).
   Bu, EK (V2)'nin zaten not ettiği "`ClearOccupant()` occupant'ı SİLİYOR, yeni ayrı metot
   gerekiyor" bulgusuyla aynı dikkat seviyesini gerektiren, ikinci bir "sıralama kritik" nokta
   olarak kaydediliyor.

Yukarıdakilerin hiçbiri bu planın Bölüm 1-17 ve EK-1 ila EK-13'ündeki hiçbir kararı, mimari
öneriyi veya kabul testini DEĞİŞTİRMİYOR — sadece 13C.7'nin yeni eklediği iki sistemin bu planla
nasıl kesiştiğini kaydediyor. 13D implementasyonu hâlâ BAŞLAMADI.
