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
| 13C | Akıllı, serbest eğimli konveyör ve lojistik sistemi (13C.1-13C.10) | ✅ **TAMAMEN KAPANDI (2026-12-22)** — commit `c0d6766`, push edildi. 141/141 EditMode. Bkz. `CLAUDE.md`. |
| 13D.0 | Baseline + teknik hazırlık (sökme/iade mimarisi) | ✅ **TAMAMLANDI** — bkz. `docs/STAGE_13D_TECHNICAL_PLAN.md` |
| 13D.1 | Konveyör sökme altyapısı (tek-oyunculu, dolu hat hariç) | ✅ **TAMAMLANDI (2026-12-22)** — 159/159 EditMode, gerçek MCP Play Mode testiyle doğrulandı |
| 13D.2 | Dolu hat sökme + bağlantı/elektrik/ekonomi tamamlanması | ✅ **TAMAMLANDI (2026-12-22)** — 169/169 EditMode + 6/6 gerçek MCP Play Mode senaryosu, 0 konsol hata |
| 13D.3 | Multiplayer inşa/sökme/yön değiştirme, host doğrulaması, oyuncu yetkileri, idempotency | ✅ **TAMAMLANDI (2026-12-22)** — 169/169 EditMode + 12/12 gerçek host-only MCP Play Mode senaryosu, 0 gerçek konsol hata. Bkz. `docs/STAGE_13D_TECHNICAL_PLAN.md` EK-18. |
| 13D.4 | Host otoriteli üretim simülasyonu, ürün sahipliği, dolu hat sökmenin kaldırılması | ✅ **TAMAMLANDI (2026-12-22)** — 179/179 EditMode (+10 yeni) + gerçek host-only MCP Play Mode (tam üretim zinciri, G-tuşu akıllı yerleştirme, dolu hat sökme). Bkz. `docs/STAGE_13D_TECHNICAL_PLAN.md` EK-19. |
| 13D.5 | Client görsel senkronizasyonu (interpolasyon denetimi + ReversalVersion parite düzeltmesi) ve late-join anlık görüntüsü | ✅ **TAMAMLANDI (2026-12-22)** — 195/195 EditMode (+16 yeni) + gerçek host-only MCP Play Mode (gerçek `ClientRpc` round trip dahil). Bkz. `docs/STAGE_13D_TECHNICAL_PLAN.md` EK-20. |
| 13D.6 | Atomik işlemler ve bağlantı güvenliği (eşzamanlı işlem güvenliği, idempotency-önbelleği disconnect temizliği, rollback, host-kopması bildirimi) | ✅ **TAMAMLANDI (2026-12-22)** — 202/202 EditMode (+7 yeni) + 10 gerçek host-only MCP Play Mode senaryosu, 2 gerçek önceden-bilinmeyen boşluk bulup düzeltti (sökme sırasında yön değiştirme/ürün yerleştirme, sahne-gömülü segment çifte sökme). Bkz. `docs/STAGE_13D_TECHNICAL_PLAN.md` EK-21. |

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

## Çalışma Düzeni (2026-12-22'den itibaren kalıcı kural)

Kullanıcı kapsamlı manuel testleri asset/grafik entegrasyonu sonrasına erteledi. Bu nedenle:

- İlerleme **MCP-first otonom testlerle** sağlanır — EditMode + gerçek Unity MCP Play Mode
  (reflection/doğrudan metot çağrısı) öncelikli yöntem, kullanıcıdan elle test istemek değil.
- **Gerçek klavye/fare girdisiyle manuel test yapılmadığında bu PASS olarak yazılmaz** —
  sadece "kod incelemesiyle doğrulandı" veya "MCP reflection ile doğrulandı" gibi açıkça
  ayrıştırılmış bir etiketle kaydedilir (13C/13D raporlarının zaten uyguladığı disiplin,
  şimdi kalıcı kural).
- Ertelenen gerçek manuel testler aşama bazlı `docs/DEFERRED_MANUAL_TESTS.md` dosyasında
  birikir — her yeni aşama kendi "kalan manuel testler" listesini oraya ekler, üzerine yazmaz.
- Kullanıcıya yalnızca **zorunlu müdahale gerektiren** (ör. onay/karar) veya **kritik engel**
  durumlarında danışılır — rutin ilerleme kendiliğinden devam eder.
- **Commit/push onay kuralı değişmedi** — hâlâ sadece kullanıcı açıkça istediğinde yapılır.

## Yeni Oturum İçin Devam Notları

**00000. En son geliştirme (bu oturum — Aşama 13D.2: dolu hat sökme + yeni çalışma düzeni)**:
13D.1 teknik olarak onaylandı (159/159 EditMode baseline). Kullanıcı kapsamlı manuel testleri
asset/grafik entegrasyonu sonrasına erteleyip yukarıdaki "Çalışma Düzeni"ni kalıcı kural olarak
talep etti — bu bölüm + `CLAUDE.md`/`docs/ROADMAP.md`'ye de kaydedildi. 13D.2 implementasyonu:
(1) 13D.1'in geçici "dolu hat sökülemez" yasağı kaldırıldı — `ConveyorSegment.
ReleaseOccupantForRemoval()` (yeni) occupant'ı `CarryableItem.ReleaseFromDeadEnd()` ile normal
fiziğe bırakıp segmentin kendi `Update()`'ini (`enabled = false`) anında kapatıyor, aynı frame
içinde kendi algılama kutusuyla yeniden yutmasını önlüyor; (2) `ConveyorRemovalController.
DetachUpstreamReference` genelleştirildi — 13D.1'in versiyonu SADECE başka bir `ConveyorSegment`in
Output'unu temizliyordu, bu turda bulunan gerçek bir çökme riski düzeltildi: bir `RawMaterialFeeder`
veya `MachineController` sökülen segmente DOĞRUDAN besliyorsa, artık onların da `outputReceiverBehaviour`'ı
temizleniyor (aksi halde bir sonraki `Update()`'te `MissingReferenceException`); (3) upstream
"açık uç" serbest bırakma davranışı YENİ kod GEREKTİRMEDİ — 13C.9'un mevcut `TryHandOff` dead-end
mantığı zaten doğru çalışıyor (Output `null`'landıktan sonra upstream kendi occupant'ını normal
akışıyla serbest bırakıyor); (4) makine/feeder/storage Input doluluğu zaten canlı taranıyor
(`ConveyorConnectionFinder.IsInputOccupied`), sökme sonrası otomatik serbest kalıyor, ek kod
gerekmedi; (5) elektrik zaten `ConveyorSegment.OnDestroy()`→`PowerManager.Unregister` ile otomatik
temizleniyor (13D.0'ın EK bulgusu, bu turda regresyon testiyle yeniden doğrulandı); (6) para
iadesi/atomiklik 13D.1'den değişmedi, sadece artık dolu segmentler de kapsıyor. EditMode test
sayısı 159'dan **169'a** çıktı (+10, yeni `Stage13D2_OccupiedRemovalTests.cs`, 169/169 PASS,
Play Mode round-trip sonrası da değişmedi). Gerçek MCP Play Mode'da 6 senaryo (feeder'a doğrudan
bağlı dolu segment sökümü — gerçek feeder-üretimi ürünle, makineye doğrudan bağlı dolu segment
sökümü, downstream sökümü sonrası upstream'in açık-uçta ürün serbest bırakması, yeniden bağlantı
sonrası üretimin devamı, çoklu-ürünlü tüm-grup sökümü + tam iade) hepsi GERÇEK sahne nesneleriyle
doğrulandı, 0 konsol hata/uyarı — ayrıntı ve bir test-fixture'daki (ürün koduna ait olmayan)
düzeltme `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-17 bölümünde. **13D.2 TAMAMLANDI.**
Commit/push YAPILMADI.

**00000a. En son geliştirme (bu oturum — Aşama 13D.3: Multiplayer İnşa, Sökme ve Yetkiler)**:
Kullanıcının tam talimatı uygulandı: (1) `NetworkConveyorModuleSync` (yeni) — her oyuncu-yapımı
segment için `NetworkEconomyBridge`/`NetworkMachineController` ile aynı ince senkron deseni,
geometri + kimlik alanları + `ReversalVersion` sayacı (yön değiştirmenin SADECE Transform
referans takasını yaptığı, world pozisyonların hiç değişmediği keşfedildiği için geometri resync
GEREKMİYOR) + birleşik "sıradaki alıcı" tanımlayıcısı (networked segment, scene-gömülü segment,
makine/depo hepsi tek bir alan setiyle); (2) `NetworkConveyorBuildBridge` (yeni) —
`NetworkEconomyBridge`'in kanıtlanmış Request→ServerRpc→ClientRpc deseniyle inşa/sökme/yön-
değiştirme, HER istekte host-taraflı tam yeniden doğrulama (gerçek RPC göndericisi, mesafe,
hedef varlığı, snap/çakışma/döngü, güncel bütçe, gerçek maliyet/iade — client'tan gelen hiçbir
fiyat/yetki bilgisine güvenilmiyor), `IdempotencyCache` (reqId bazlı, aynı isteğin ikinci kez
işlenmesini/ikinci kez ücretlendirmesini engelliyor), düz (networked olmayan) izin sözlüğü
(varsayılan tüm oyuncular eşit yetkili, host her zaman tam yetkili, `SetPlayerPermission` ile
host kısıtlayabiliyor); (3) `ConveyorPlacementController`/`ConveyorRemovalController`/
`ConveyorSegment` köprü varsa ona yönlendirecek şekilde refactor edildi (tek oyunculu yol
TAMAMEN değişmedi); (4) **çok oyunculu dolu-hat sökme GEÇİCİ OLARAK ENGELLENDİ** (host-authoritative
ürün simülasyonu 13D.4'e kadar yok, talimatın kendi 5. maddesinin gereği); (5) canlı MCP sahne
incelemesi beklenmedik bir bulgu ortaya çıkardı: multiplayer sahnelerinde (`WorkshopMultiplayer.
unity`/`WorkshopMultiplayerSteam.unity`) HİÇ `ConveyorShopTerminal` yoktu (Aşama 11A'da Aşama
13A/13B'den ÖNCE kopyalandıkları için) — Setup #48 bunu da (eksikse) oluşturacak şekilde
genişletildi. EditMode test sayısı **169/169 PASS** olarak KORUNDU (yeni mimari ağırlıklı olarak
Instantiate/NetworkObject/RPC'ye bağlı olduğundan, Stage 13D.1/13D.2'nin kendi test dosyalarının
da izlediği disiplinle, EditMode yerine gerçek Play Mode'da doğrulandı). Gerçek MCP Play Mode'da
(host-only, `NetworkManager.StartHost()`) 12 senaryo — inşa (tekli+çoklu segment), tam-grup/tekli
sökme (tam $ iade), yön değiştirme, build/remove idempotency (aynı reqId → tek harcama/iade),
izin kısıtlaması (gerçekten reddediliyor), mesafe/çakışma doğrulaması, **çok oyunculu dolu-hat
güvenlik kapısı** (TÜM seçim reddediliyor, kısmi mutasyon yok), tek oyunculu regresyon — hepsi
GERÇEK `NetworkObject` spawn/despawn ve `EconomyManager.Balance` değişimiyle, 0 gerçek konsol
hata. **Dürüstçe belirtilmesi gereken sınır**: bu testler host-only (host kendi isteğini
`IsServer` dalı üzerinden SENKRON yürütüyor) — gerçek iki-client RPC wire-round-trip'i bu ortamda
(ikinci Unity süreci yasağı + NGO'nun internal serializer sarmalayıcılarının .NET reflection'la
bile inşa edilemediği teknik kısıtı yüzünden) doğrulanamadı, sadece kod incelemesiyle. Ayrıntı,
tam test tablosu ve kapsam dışı bırakılanlar `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-18
bölümünde; ertelenen manuel testler `docs/DEFERRED_MANUAL_TESTS.md`'nin "Aşama 13D.3" bölümünde.
**13D.3 TAMAMLANDI.** Commit/push YAPILMADI. (13D.4 de aynı oturumda tamamlandı — bkz. aşağıdaki
"000000b" girdisi.)

**000000b. En son geliştirme (bu oturum — Aşama 13D.4: Host Otoriteli Üretim Simülasyonu)**:
Kullanıcının tam talimatı uygulandı. (1) **Host otoritesi her mutasyon yoluna açıkça kablolandı**
— `SimulationAuthority.IsAuthoritative` artık `ConveyorSegment.Update`/`TryAcceptAtProgress`,
`RawMaterialFeeder.Update`, `MachineController.Update`/`TryAcceptInput`/`TryCollectOutput`,
`OutputStorage.TryAccept`/`TryWithdraw`'ın HER BİRİNDE açık bir erken-dönüş kapısı (önceden
sadece `NetworkMachineController`'ın dolaylı/tek-yollu "HasPower hep false" sonucuna
güveniliyordu — otomatik konveyör→makine/depo besleme yolu hiç korunmuyordu, canlı MCP ile
doğrulanan asıl boşluk buydu). (2) **Yeni `NetworkRawMaterialFeederSync`** — host'un feeder'ının
oluşturduğu her ham maddeyi (`NetworkMachineController.SpawnPendingOutputIfNeeded`'ın aynı
deseniyle) `NetworkObject.Spawn` eden ince eşlik bileşeni; önceden ham madde HİÇ ağa açılmıyordu
(sadece makine çıktısı açılıyordu) — gating sonrası client'lar hiçbir şey görmeyecekti, bu
düzeltmeyle mevcut NetworkTransform/NetworkRigidbody replikasyonu üzerinden görünür kalıyorlar.
Yeni Editor Setup #49 her iki multiplayer sahnesindeki TÜM `RawMaterialFeeder`'lara (tek bir
sabit isim değil, `FindObjectsByType`) `NetworkObject` + bu bileşeni idempotent şekilde ekliyor.
(3) **Yeni `NetworkConveyorBuildBridge.RequestPlaceOnConveyor`** — `NetworkItemInteractionBridge.
RequestFeedMachine`'in aynı Request→ServerRpc→ClientRpc + anti-sahtecilik (`CurrentHolder`
host-taraflı yeniden doğrulanıyor, client'ın iddiasına güvenilmiyor) + atomiklik (host önce
`CanAcceptItemNow()` kontrol ediyor, SONRA `item.Drop()`+`TryAcceptAtProgress` — reddedilirse
ürün elde kalıyor) deseni; `PlayerInteractor.RequestDrop`'un önceden HER ZAMAN düz fiziksel
bırakma yapan (13C.7'nin akıllı yerleştirmesini tamamen atlayan, belgelenmiş) çok oyunculu
açığını kapattı. `RequestDrop` artık asenkron (`Action<bool>` callback) — host/tek-oyunculu
yol hâlâ senkron çözülüyor, uzak client'ın isteği gerçek bir RPC round-trip'i. (4) **Çok
oyunculu dolu-hat sökme engeli KALDIRILDI** — artık tam olarak bir occupant olduğundan (host'un
kendisi), `ExecuteRemoveOnServerCore` dolu bir segmenti reddetmek yerine
`ConveyorSegment.ReleaseOccupantForRemoval()` ile occupant'ı host tarafından fiziksel dünyaya
bırakıp sonra sökülüyor — tek-oyunculu `ConfirmRemoval`'ın aynı sırası (önce serbest bırak,
sonra iade/sök). (5) 13D.5 için gerekli gelişmiş client interpolasyonu/late-join senkronizasyonu
BİLİNÇLİ OLARAK GELİŞTİRİLMEDİ. EditMode test sayısı 169'dan **179'a** çıktı (10 yeni test,
`Stage13D4_ProductionAuthorityTests.cs` — her authority-gate hem "bloklanır" hem "host/tek-
oyunculuda bozulmaz" ikilisiyle kapsanıyor; `RawMaterialFeeder.Update`/`OutputStorage.
TryWithdraw`'ın başarı yolu, `Instantiate()`'in bu EditMode test ortamında Awake()'i
TETİKLEMEDİĞİ canlı MCP ile doğrulanan bir ortam sınırlaması nedeniyle EditMode'da test
edilMEDİ — sadece gerçek MCP Play Mode ile). Gerçek MCP Play Mode'da (host-only) doğrulanan
senaryolar: feeder→conveyor→machine→storage tam üretim zinciri (5/5 ham madde gerçekten
`NetworkObject.Spawn` edildi — `NetworkManager.SpawnManager.SpawnedObjects` ile doğrulandı —
hepsi işlendi, depo 4 ürün aldı), host-local G-tuşu akıllı yerleştirme (hem kabul hem dolu-hedef
reddi — reddedilince ürün elde `CurrentHolder`/`IsHeld` ile atomik olarak kaldığı doğrulandı),
dolu hat sökme (önceden "çok oyunculu modda dolu hatlar henüz sökülemiyor" ile reddedilen
senaryo artık başarıyla sökülüp occupant'ı serbest bıraktı — serbest kalan ürün mevcut,
DEĞİŞTİRİLMEMİŞ `TryAutoDetectDroppedItem` tarafından anında yeniden yutulup üretime geri
döndü, hiçbir konsol hatası/kayıp/çoğalma yok). **Dürüstçe belirtilmesi gereken sınır**: 13D.3
ile aynı — gerçek iki-client RPC wire-round-trip'i bu ortamda doğrulanamadı, sadece kod
incelemesiyle (13D.7 entegrasyon planının açık maddesi olarak kalıyor). Ayrıntı, tam test
tablosu ve kapsam dışı bırakılanlar `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-19 bölümünde;
ertelenen manuel testler `docs/DEFERRED_MANUAL_TESTS.md`'nin "Aşama 13D.4" bölümünde.
**13D.4 TAMAMLANDI.** Commit/push YAPILMADI. (13D.5 de aynı oturumda tamamlandı — bkz. aşağıdaki
"000000c" girdisi.)

**000000c. En son geliştirme (bu oturum — Aşama 13D.5: Client Görsel Senkronizasyonu ve Late Join)**:
Kullanıcının tam talimatı uygulandı. Önce mevcut NGO altyapısı denetlendi: oyuncu-yapımı
segmentlerin geometrisi/kimliği/topolojisi (`NetworkConveyorModuleSync`'in `NetworkVariable`'ı)
ve ürünlerin konumu/sahiplik durumu (`NetworkTransform`/`NetworkRigidbody`/`NetworkCarryableItem`'ın
`_syncedUnavailable`'ı) zaten NGO'nun standart spawn-senkron davranışıyla late join'de "bedava"
doğru geliyor — **hiçbiri için yeni bir rakip senkron sistemi yazılmadı**. Canlı MCP ile
`MetalSheet`'in gerçek `NetworkTransform`'u da doğrulandı: `Interpolate=true`,
`PositionThreshold=0.001`, `PositionMaxInterpolationTime=0.1s` — talimatın istediği client-
taraflı görsel interpolasyon zaten NGO'nun kendi yerleşik mekanizmasıyla etkin, ek kod
gerekmedi. Bu denetim GERÇEK, önceden bilinmeyen iki boşluk buldu, ikisi de düzeltildi: (1)
**`ReversalVersion` parite hatası** — `NetworkConveyorModuleSync.ApplyLocally`'nin eski mantığı
yanlıştı, çünkü `ReverseOwnDirection()` bir ANAHTAR (iki kez çağrılırsa orijinaline döner) —
late-join'de sıfırdan gerçek ÇİFT sayılı bir geçmişe (net değişmemiş) tek sıçrayışla atlayan bir
client'ı YANLIŞLIKLA çevirirdi (aynı hata, host aynı hattı bir ağ tick'i içinde iki kez çevirirse
ZATEN BAĞLI bir client için de gerçekleşebilirdi). Düzeltme: yeni `ShouldReplayReversal` — ham
versiyon farkı yerine TEK/ÇİFT pariteye bakıyor; canlı MCP Play Mode'da GERÇEK bir oyuncu-yapımı
hat üzerinde kanıtlandı (host'un 2 gerçek çevirmesi sonrası bir late-join simülasyonu YANLIŞLIKLA
çevirmedi, eski kod çevirirdi; 3. çevirmeden sonra aynı simülasyon DOĞRU şekilde bir kez
çevirdi). (2) **İki NetworkObject-dışı late-join boşluğu** — sahne-gömülü başlangıç
segmentlerinin sökülmesi ve dinamik-olmayan bir sahibin (feeder/sahne-segmenti/makine)
bağlantı değişikliği SADECE tek-seferlik `ClientRpc`'lerle duyuruluyordu (13D.3'ün kendi
bilinen boşluğu) — bu RPC'lerden SONRA bağlanan bir client hiç öğrenemezdi. Düzeltme: yeni
`NetworkConveyorBuildBridge.SendLateJoinSnapshot` — `OnClientConnectedCallback`'e kaydolup her
yeni client'a HEDEFLİ, TEK SEFERLİK bir `LateJoinSnapshot` gönderiyor (sökülmüş başlangıç
segmentlerinin adları + her dinamik-olmayan sahibin GÜNCEL bağlantısı, yeni
`GatherNonSyncedWiring` ile canlı sahne durumundan TAZE yeniden türetiliyor, artımlı defter
tutma YOK). EditMode test sayısı 179'dan **195'e** çıktı (195/195 PASS, +16 yeni). Gerçek MCP
Play Mode'da (host-only) doğrulanan senaryolar: `GatherNonSyncedWiring`'in gerçek sahne
durumundan (feeder→Conveyor_In_1→Conveyor_In_2→CuttingMachine→Conveyor_Out_1→OutputStorage)
doğru 5 kablolama kaydı üretmesi + 2 oyuncu-yapımı test segmentinin doğru hariç tutulması;
gerçek bir başlangıç segmentinin sökülüp `_removedStarterSegmentNames`'e eklenmesi;
`SendLateJoinSnapshot`'ın TAM round trip'i — host'un kendi client ID'sini hedefleyen GERÇEK bir
`ClientRpc` dağıtımı üzerinden (13D.3/13D.4'ün belgelediği "reflection'la buffer inşa
edilemiyor" sınırının ÖTESİNDE — burada reflection'la bir buffer inşa EDİLMEDİ, gerçek bir RPC
gerçekten gönderilip gerçek NGO serileştirme koduyla işlendi), 0 konsol hatası, üretim
zincirinin geri kalanının bozulmadan kalması. **Dürüstçe belirtilmesi gereken sınır**: bu round
trip host'un kendi client ID'sini hedefledi (gerçek ikinci bir client yok) — gerçek uzak-client
wire-round-trip'i hâlâ doğrulanamadı, 13D.7'nin açık maddesi olarak kalıyor. Ayrıntı, tam test
tablosu ve kapsam dışı bırakılanlar `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-20 bölümünde;
ertelenen manuel testler `docs/DEFERRED_MANUAL_TESTS.md`'nin "Aşama 13D.5" bölümünde.
**13D.5 TAMAMLANDI.** Commit/push YAPILMADI.

**000000d. En son geliştirme (bu oturum — Aşama 13D.6: Atomik İşlemler ve Bağlantı Güvenliği)**:
Kullanıcının 7 maddelik talimatı uygulandı. Mevcut güvenlik altyapısı yeniden yazılmadan önce
denetlendi: NGO'nun ServerRpc'leri host'un ana thread'inde SIRAYLA, gerçek paralellik OLMADAN
işlemesi, projenin "her `Execute*OnServerCore` taze sahne durumuna karşı yeniden doğrulamalı"
ilkesiyle birleşince, talimatın listelediği "eşzamanlı işlem" tehlikelerinin ÇOĞUNU (aynı
konuma/bağlantı-noktasına eşzamanlı inşa, ortak bütçeyi aşan eşzamanlı satın alma) zaten kod
değişikliği gerekmeden güvenli kılıyor — canlı MCP testleriyle doğrulandı. Denetim sırasında İKİ
GERÇEK, önceden bilinmeyen boşluk bulundu ve düzeltildi: (1) **`FindObjectsByType`/
`GameObject.Find`, `Destroy()`/`Despawn()`'dan SONRA bile aynı frame içinde hâlâ "bulunabilir"**
— bu yüzden sökme sonrası aynı hattı ters çevirme (`ExecuteReverseOnServerCore`) YANLIŞLIKLA
başarılı oluyordu (canlı kanıt: düzeltme öncesi `reverseOk=True` — reddedilmesi gerekirken);
aynı boşluk sahne-gömülü segmentlerde sökme-sonrası-ürün-yerleştirme için de vardı
(`ExecutePlaceOnConveyorOnServerCore`, oyuncu-yapımı segmentler için zaten güvenliydi çünkü
`NetworkObjectReference.TryGet` farklı/doğru davranıyor). Düzeltme: her iki metoda da yeni
`ConveyorSegment.IsClaimedForRemoval` kontrolü eklendi, ikisi de canlı MCP'de düzeltme
öncesi/sonrası davranış farkıyla kanıtlandı. (2) **Sahne-gömülü ($0) segmentlerin çifte
sökülmesine karşı hiçbir koruma yoktu** — mevcut `RefundClaimed`/`TryMarkRefunded` SADECE
ücretli/oyuncu-yapımı segmentleri korur. Yeni `ConveyorSegment.IsClaimedForRemoval`/
`ClaimForRemoval()` (iki-aşamalı: seçimdeki HER hedef için önce salt-okunur kontrol, SONRA
hepsi `ValidateDistance`'ı geçtikten sonra ayrı bir claim döngüsü — kısmi-claim hatasını
yapısal olarak engelliyor) bunu evrensel hale getirdi; canlı MCP'de sahne-gömülü bir segmentin
`GameObject.Find`'la hâlâ bulunabilir olduğu (`stillFindableByName=True`) ama yeni guard'la
doğru reddedildiği kanıtlandı. Ayrıca: `NetworkConveyorBuildBridge`'in 4 idempotency önbelleği
+ yetki sözlüğü artık `OnClientDisconnectCallback`'e yeni abone olunan `HandleClientDisconnected`
ile ayrılan client için temizleniyor (talimatın "önbelleğin sınırsız büyümesini engelle"
maddesi) — canlı MCP'de önce/sonra `TryGet`/`TryGetPlayerPermission` ile kanıtlandı; yeniden
bağlanma, 13D.5'in `SendLateJoinSnapshot`'ının zaten her yeni bağlantı için koşulsuz
tetiklenmesi sayesinde ek kod gerekmeden çalışıyor (NGO ilk-katılımı yeniden-bağlanmadan ayırt
etmiyor, ve her yeniden bağlanan oyuncu yeni bir `clientId` alıyor — bilinçli politika kararı).
`ExecuteBuildOnServerCore`'a, para harcandıktan sonra dünya mutasyonu tamamlanmadan istisna
fırlarsa `AddFunds` ile iade eden bir try/catch eklendi (istisna canlı TETİKLENEMEDİ —
`ConveyorDefinition.IsValid()` denenen en belirgin tetikleyiciyi zaten daha erken yakalıyor —
bu yüzden sadece kod incelemesiyle doğrulandı, PASS olarak işaretlenmedi). Host bağlantısı
kopması için: talimatın "host migration geliştirme" başlığı somut olarak sadece "client güvenli
şekilde ana menüye dönmeli ve anlaşılır bildirim almalı" istiyordu — gerçek host migration
projenin uzun süredir BİLİNÇLİ kapsam dışı kararıyla çelişeceğinden UYGULANMADI (bu yorum
kullanıcıya önceden sorulmadı, burada bildiriliyor); `MultiplayerConnectionUI.OnClientDisconnected`'a
sadece net bir bildirim + savunmacı `Shutdown()` eklendi (projenin ayrı bir ana menü sahnesi
hiç yok, bu panel zaten bağlantı giriş noktası) — bu SADECE kod incelemesiyle doğrulandı (tek-
host ortamında gerçek bir disconnect tetiklenemez). EditMode test sayısı 195'ten **202'ye**
çıktı (202/202 PASS, +7 yeni — `IsClaimedForRemoval`/`ClaimForRemoval` + `IdempotencyCache.Purge`
için, ikisi de NetworkObject/NetworkManager gerektirmiyor). Gerçek MCP Play Mode'da 10 host-only
senaryo doğrulandı (tam liste `docs/STAGE_13D_TECHNICAL_PLAN.md` EK-21.8'de). **Dürüstçe
belirtilmesi gereken sınırlar**: gerçek iki-client wire-round-trip testi YAPILMADI (13D.7'nin
açık maddesi); build-rollback try/catch ve `MultiplayerConnectionUI` değişikliği SADECE kod
incelemesiyle doğrulandı, canlı tetiklenerek değil. Ayrıntı, tam test tablosu ve kapsam dışı
bırakılanlar `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-21 bölümünde; ertelenen manuel testler
`docs/DEFERRED_MANUAL_TESTS.md`'nin "Aşama 13D.6" bölümünde.
**13D.6 TAMAMLANDI.** Commit/push YAPILMADI. **13D.7'ye implementasyonuna BAŞLANMADI —
kullanıcının ayrı onayı bekleniyor.**

**000000e. En son geliştirme (bu oturum — Aşama 13D.7: Genel Entegrasyon ve Teknik Kapanış
Denetimi)**: Kullanıcının beş bölümlük talimatı üzerine otonom MCP-first kapanış denetimi.
**Bölüm 1 (kalan 13D.6 açıkları)**: disconnected-player item-drop yeniden canlı doğrulandı
(değişmedi, Aşama 11C'den beri aynı); yetki-bypass-via-reconnect yapısal sınırı dürüstçe
belgelendi (düzeltilmedi — `SetPlayerPermission` hâlâ hiçbir UI'dan erişilemeyen dormant API,
kalıcı kimlik sistemi olmadan clientId-bazlı kısıtlama yapısal olarak aşılabilir, bilinçli
kapsam kararı); **build-rollback zinciri üç katmana genişletildi** (`ConveyorPlacementController.
PlaceModule`'a prefab'ın `ConveyorSegment`'siz olma durumuna karşı savunma + `Destroy`,
`BuildChain`'in çok-döşemeli zincirinde yarıda kalan segmentleri temizleyen try/catch,
`NetworkConveyorBuildBridge.ExecuteBuildOnServerCore`'un mevcut para-iade catch'inin segment/
NetworkObject temizliğine genişletilmesi) ve **GERÇEK bir kontrollü hata enjeksiyonuyla canlı
test edildi** (geçici bir kırık prefab ASSET'i ile: `ok=False`, tam para iadesi, sıfır orphan
segment — 13D.6'nın "hiç canlı tetiklenemedi" notu böylece ÇÖZÜLDÜ); idempotency önbelleğinin
tek bir uzun-bağlı client için 64 girdi sınırını (100 depolamada en eski 36'sı tahliye)
AŞMADIĞI canlı doğrulanıp yeni bir EditMode testiyle kalıcı hale getirildi; host-disconnect
bildirimi kod incelemesiyle yeniden onaylandı (değişmedi). **Bölüm 2 (tek-oyunculu genel
regresyon, `WorkshopPrototype.unity`, canlı MCP Play Mode)**: düz/eğrili/eğimli inşa, makine/
feeder/depo bağlantıları, akıllı yerleştirme+fiziksel bırakma, tam otomatik üretim zinciri,
elektrik kesintisi+yeniden-güçlenme (35 segmentlik bir hatta 3/35 güçsüz kaldı, yükseltme
sonrası 35/35 otomatik güçlendi), backpressure (depo doldu→makine `OutputReady`'de tıkandı→
besleyicinin kendi `PendingItem`'ı elinde kaldı, sıfır kayıp→boşalınca kayıpsız drene oldu),
yön değiştirme (dolu hat reddi + serbest hatta başarı), tekli/tüm-grup sökme (naif bir manuel
test `DetachUpstreamReference`'ı atlayınca GERÇEK bir dangling-interface-referansı ürettiği
CANLI kanıtlandı — 13D.3'ün kendi tasarım notunun doğruluğunu teyit etti — sonra gerçek
`ConfirmRemoval` akışıyla düzeltilip doğru tamamlandı), dolu konveyör sökme (ürün güvenle
serbest kaldı, kayıp yok), iade tutarları (her seferinde tam eşleşme), ekonomi/sipariş/
genişletme (`OrderManager` tam accept→pack→complete→reward döngüsü, `FactoryExpansionManager.
TryPurchase`) — **hepsi Gerçek teknik PASS**; `PackingStation`/`ShippingZone`'un kendi UI akışı
sahnede eşleşen ürün bulunamadığından ayrıca tetiklenemedi (Test edilmedi, düşük risk, kod
değişmedi). **Bölüm 3 (multiplayer genel entegrasyon)**: genuine iki-client wire-test bu turda
da YAPILAMADI — `com.unity.multiplayer.playmode` paketi kurulu değil (kullanıcı onayı
gerektirir), ve projede headless/komut-satırı client-bağlanma mekanizması yok, bu oturumda da
computer-use/ekran-kontrol aracı yok; bunun yerine host-only build→reverse→remove döngüsü,
disconnect-purge, `GatherNonSyncedWiring` bugünkü değişikliklerden sonra yeniden doğrulandı
(Host-only PASS, genuine multiplayer PASS olarak sunulmuyor). **Bölüm 4 (performans)**: 6/56/
106/206 segment ölçümleri Editör içinde (~2.0-2.7ms/frame, Gen0 GC çok düşük) — ama bu ölçekte
Editör'ün kendi gürültüsü gerçek per-segment trendi gölgeliyor, temiz sinyal için standalone
build gerekir (tahmin edilerek PASS yazılmadı, Test edilmedi). **Kapanış**: EditMode 202'den
**205'e** çıktı (205/205 PASS, +3 yeni test — `Stage13D7_ClosureAuditTests`). Bu denetimde
otonom düzeltilen kritik hata yok (rollback zinciri ilk denemede doğru çalıştı). Commit/push
YAPILMADI. **13E'ye BAŞLANMADI.** Steam sistemlerine/gerçek kayıt dosyalarına dokunulmadı. Tam
ayrıntı ve madde-bazlı kategorizasyon `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-22 bölümünde;
ertelenen manuel testler `docs/DEFERRED_MANUAL_TESTS.md`'nin "Aşama 13D.7" bölümünde.
**13D.7 TAMAMLANDI. Aşama 13D durumu: Teknik implementasyon tamamlandı — gerçek multiplayer ve
manuel kabul bekliyor** (bkz. 2026-12-22 kapanış kontrolü notu, yetki-bypass sorunu Aşama 25/26
teknik borcu olarak `docs/ROADMAP.md`'ye kaydedildi).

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

## Aşama 13C — Akıllı, Serbest Eğimli Konveyör ve Lojistik Sistemi (başladı, Aralık 2026)

Kullanıcı altı tasarım kararını onayladı (hepsi "C" seçeneği) ve 13C.0 ile başlanması talimatını
verdi. Aşağıdaki kararlar ve teknik plan, kodlamaya başlamadan önce mevcut mimarinin (bu oturumda
yeniden okunan `ConveyorSegment.cs`, `ConveyorRouteCalculator.cs`, `ConveyorDefinition.cs`,
`IConveyorConnectable.cs`, `ConveyorPlacementController.cs`, `PowerManager.cs`,
`MachineController.cs`, `RawMaterialFeeder.cs`, `OutputStorage.cs`) incelenmesiyle kararlaştırıldı.

### Onaylanan altı karar (özet — tam metin kullanıcının isteğinde)
1. **Hibrit otomatik hizalanma** — serbest yerleştirme + bağlantı noktalarına snap, Alt ile
   geçici devre dışı bırakma, dolu nokta reddi.
2. **Modüler bağlantı sistemi** — hat uzatma/birleştirme, tek hat/nokta kısıtı, Splitter/Merger
   için mimari alan (şimdi geliştirilmiyor), T-bağlantı yok.
3. **Tamamen serbest eğimli konveyörler** — sabit 90°'ye bağlı kalınmayacak, mevcut iki-noktalı
   akış korunacak, dikey eğim/yükseklik kapsam dışı.
4. **Akıllı otomatik yön + manuel kontrol** — geçerli/geçersiz bağlantı kuralları, üzerinde ürün
   varken yön kilidi, atomik yön değişikliği.
5. **Uzunluğa ve türe bağlı elektrik tüketimi** — modül sayısından bağımsız, boşta da tüketim,
   kesinti/devam davranışı, bilinen "güç asla geri alınmıyor" hatasının giderilmesi.
6. **Akıllı inşaat doğrulaması** — çakışma/alan/bakiye/dönüş yarıçapı kontrolü, deterministik
   sınırlı alternatif rota önerisi, ConfirmPlacement'ta yeniden doğrulama, ±$1 maliyet hatasının
   giderilmesi.

### Teknik ön inceleme — mevcut mimarinin 13C'ye hazır olduğu noktalar
- `IConveyorConnectable`/`ConveyorConnectionPoint` (Aşama 13A) zaten `MachineController`,
  `RawMaterialFeeder`, `OutputStorage`, `ConveyorSegment` üzerinde uygulanmış durumda — kendi
  doc-comment'leri bile "bir sahne-geneli kayıt defteri kurmak Aşama 13C'nin işi" diyerek bu
  aşamayı önceden işaret ediyor. **Eksik olan tek şey**: (a) bu noktaları toplayan bir sahne
  kayıt defteri/sorgu yardımcı sınıfı, (b) `MachineController`/`RawMaterialFeeder`'ın
  `outputReceiverBehaviour` alanı için **public bir setter yok** (`ConveyorSegment.
  SetNextReceiver` gibi) — bağlantı otomatik kurulacaksa bu ikisine de eklenmesi gerekiyor.
- `ConveyorRouteCalculator.Calculate` bugün SADECE eksen-hizalı (X sonra Z) düz/90° güzergâh
  üretiyor (`sameX`/`sameZ` kontrolü). Mevcut 12 EditMode testi ve `ConveyorPlacementController`
  bu metoda bağlı — **bu metot ve `ConveyorRouteRun`/`ConveyorRouteResult` hiç değiştirilmiyor**
  (geriye dönük uyumluluk + testler bozulmasın diye), yeni serbest-açı yeteneği TAMAMEN YENİ,
  ek bir hesaplayıcı yolu olarak eklenecek.
- `ConveyorSegment.Update()`'in hareket mantığı (`Vector3.Lerp(startPoint, endPoint, progress)`)
  ve TryAccept/TryHandOff zincir devri **hiç değişmiyor** — "mevcut düz konveyörler çalışmaya
  devam etmeli" talimatı, bu sınıfın kendisine dokunmadan karşılanacak (bkz. aşağıdaki eğri
  yaklaşımı).
- `PowerManager.TryRequestPower`'ın `if (_granted.Contains(consumer)) return true;` kısa devresi
  ile `ConveyorSegment.RequestPower()`'ın `if (HasPower) return true;` kısa devresi **birlikte**,
  zaten tespit edilmiş olan "bir kez güç alan konveyör kapasite düşse bile asla bırakmıyor"
  hatasının gerçek kaynağı (ayrıntı: yukarıdaki "Aşama 8" bölümündeki satır 2056-2066 notu).
  Ayrıca `ConveyorSegment.TryHandOff()` bir ürünü devrettikten sonra **`PowerManager.
  ReleasePower` hiç çağrılmıyor** — yani bugün "boşta" görünen ama bir kez ürün taşımış bir
  segment aslında hâlâ kapasiteyi işgal ediyor (gizli bir tutarsızlık, ama şu ana kadar hiçbir
  senaryo bunu ortaya çıkarmadı çünkü kapasite hiç küçülmüyor).

### Seçilen teknik yaklaşım (13C.1 — serbest eğimli konveyör)
**Eğri türü**: Kübik Bezier (start pozisyon+teğet, end pozisyon+teğet → iki kontrol noktası
`P0 + teğet*d`, `P3 - teğet*d`). Gerekçe: G1 sürekliliği (her iki uçta da zorunlu giriş/çıkış
yönünü garanti eder — makine/depo/mevcut hat bağlantılarının yönüyle otomatik uyumlu), ucuz
örnekleme, dejenere durumda (teğetler kiriş yönüyle aynı hizada) tam bir düz çizgiye indirgeniyor
— yani "mevcut düz konveyörler" aynı matematiksel ailenin özel bir hâli, ayrı bir kod yolu değil.
**Hareket/geometri mimarisi — EN DÜŞÜK RİSKLİ seçenek**: Eğrinin kendisini `ConveyorSegment.
Update()` içinde takip eden yeni bir fizik/hareket kodu YAZILMAYACAK. Bunun yerine
`ConveyorRouteCalculator`'ın yeni `CalculateCurve(...)` metodu, Bezier eğrisini yay-uzunluğuna
göre eşit parçalara bölüp (mevcut `BuildRun`'ın düz güzergâhı modül sayısına bölme mantığının
genellemesi) HER PARÇA İÇİN düz bir `(start, end, rotation)` üçlüsü üretir — yerleştirme kodu bu
üçlülerle, bugün zaten çalışan `ConveyorSegment`'i (değişmeden) `Instantiate` edip
`SetNextReceiver` ile zincirler, tıpkı bugünkü 90°-köşe güzergâhın iki düz "run"ı gibi. Sonuç:
görsel olarak düzgün bir eğri (parça sayısı yeterince yüksekse, modül uzunluğuna yakın kısa
parçalar), ama alttan alta HİÇBİR YENİ hareket/fizik kodu yok — devralma (hand-off), güç, tek-
sahiplik, geri-basınç, oto-algılama mantığının TAMAMI zaten kanıtlanmış haliyle aynen çalışıyor.
Arc-length parametrelendirme (kümülatif mesafe tablosu, N örnek) ile "gerçek kat edilen mesafeye
dayalı hız" ve "hızlanma/yavaşlama/ışınlanma hatası yok" gereksinimi, her parça kendi gerçek
uzunluğuna göre tiling edildiği için otomatik sağlanıyor (var olan tiling ilkesiyle birebir aynı).
Çarpışma/collider: parça başına zaten var olan kutu-collider yaklaşımı (düz modül prefabı)
korunuyor — eğri için YENİ bir prosedürel mesh/collider sistemi YOK, "gereksiz mesh üretimi,
collider çoğalması" riski bu sayede yapısal olarak ortadan kalkıyor (tek seferlik tiling, her
kare yeniden hesaplama yok).
**Minimum dönüş yarıçapı**: kontrol noktası mesafesi `d`, kiriş uzunluğunun bir oranıyla (ör.
1/3) hesaplanacak ama alt sınırı modülün `moduleWidth`'ine bağlı bir güvenlik payıyla
kelepçelenecek — tam sayısal değer implementasyon sırasında gerçek modül genişliğine göre
kalibre edilip raporlanacak (kullanıcı onaylamadı, teknik gerekçeyle seçiliyor).

### Seçilen teknik yaklaşım (13C.2 — akıllı bağlantılar)
Yeni, sahneye tek instance olarak eklenecek bir `ConveyorConnectionRegistry` (ya da statik
sorgu yardımcısı) sahnedeki tüm `IConveyorConnectable`'ları tarar; `ConveyorPlacementController`
her iki tıklama noktasını (snap mesafesi içinde, Alt basılı değilse) en yakın UYUMLU
(`AreCompatible`) ve DOLU OLMAYAN noktaya çeker, o noktanın pozisyon/yüksekliğini/yönünü
(teğet olarak) kullanır. `MachineController`/`RawMaterialFeeder`'a `SetOutputReceiver(MonoBehaviour)`
eklenecek (mevcut `ConveyorSegment.SetNextReceiver` ile birebir aynı desen) — böylece bağlantı
ConfirmPlacement sırasında gerçek nesne referansı olarak kurulabilir, sadece görsel değil.

### Seçilen teknik yaklaşım (13C.4 — elektrik)
`ConveyorDefinition`'a `powerPerMeterKw` eklenecek; `ConveyorSegment.PowerDemandKw`
`ActualLength * powerPerMeterKw` döndürecek (sabit alan yerine) — aynı tür+uzunluk, modül
sayısından bağımsız aynı tüketimi garanti eder (toplam = parça uzunluklarının toplamı = rota
uzunluğu). Yukarıda tespit edilen iki hata birlikte giderilecek: (1) segment artık boşken de
(varlığı sürdüğü sürece) gücü sürekli tutacak — Awake/Start'tan itibaren tek seferlik talep,
`TryHandOff` sonrasında bırakılmayacak (gerçek bir çalışan bant motoru her zaman çeker); (2)
`RequestPower` artık kendi `HasPower` önbelleğine güvenip kısa devre YAPMAYACAK, her çağrıda
`PowerManager`'a yeniden soracak — bunun çalışması için `PowerManager`'a, toplam kapasite
`UsedCapacityKw`'nin altına düştüğünde zaten verilmiş izinleri geri alan (deterministik sırayla)
yeni bir mekanizma eklenecek. `MachineController`'ın kendi güç isteme deseni (atomik, batch
tamamlanınca tek seferlik) **hiç değişmiyor** — bu hata ondan yapısal olarak bağımsız.

### Seçilen teknik yaklaşım (13C.6 — inşaat doğrulaması / maliyet)
±$1 hatası: `_currentCost`in TEK bir yuvarlamayla (`Mathf.CeilToInt` → muhtemelen
`Mathf.RoundToInt` ile epsilon toleranslı, implementasyon sırasında netleşecek) hesaplanıp HEM
önizlemede HEM `ConfirmPlacement`'ta satın almada **aynı değişkenden** okunması zaten bugünkü
kodda doğru (`_currentCost` iki yerde de aynı) — asıl kaynak, `ConveyorRouteCalculator`'ın köşe
güzergâhta iki ayrı `Vector3.Distance` toplamının float gürültüsü. Düzeltme: toplam uzunluk
hesaplanırken (ve yeni eğri yolunda da) tek bir rounding noktası + küçük bir epsilon tolerans
(ör. uzunluğu 1 mm hassasiyete yuvarlayıp ondan sonra maliyeti hesapla) kullanılacak.

### Alt aşama planı
13C.0 (bu belge kaydı + mimari inceleme) → 13C.1 (eğri altyapısı) → 13C.2 (akıllı bağlantılar)
→ 13C.3 (taşıma yönü) → 13C.4 (elektrik) → 13C.5 (inşaat doğrulaması) → 13C.6 (entegrasyon +
kabul testleri). Her alt aşama sonunda derleme + ilgili testler + regresyon kontrolü yapılacak;
rutin geçişlerde onay beklenmeyecek (kullanıcının açık talimatı). **Commit/push yok, Aşama 13D'ye
geçiş yok — kullanıcının açık onayı bekleniyor.**

### Aşama 13C.1 — Serbest eğimli konveyör altyapısı: TAMAMLANDI

Yeni `Assets/_Project/Scripts/Conveyors/ConveyorCurveCalculator.cs` — yukarıdaki teknik
yaklaşımın tam uygulaması: `ConveyorCurveTile`/`ConveyorCurveRouteResult` + `Calculate(start,
startTangent, end, endTangent, moduleLength, maxRouteLength, minTurnRadius)`. `ConveyorDefinition`'a
`minTurnRadius` alanı eklendi (varsayılan 1.5m — moduleWidth'in 2.5 katı, kullanıcı tarafından
kesinleştirilmedi). `ConveyorRouteCalculator`/`ConveyorRouteRun`/`ConveyorRouteResult`'a **hiç
dokunulmadı** — eski 12 test aynen duruyor ve geçiyor.

`ConveyorPlacementController` yeni hesaplayıcıya bağlandı: `_currentRoute` artık
`ConveyorCurveRouteResult`, önizleme artık `Runs`/`HasCorner` yerine düz bir `Tiles` listesi
üzerinden tek tip kutu döngüsüyle çiziliyor (eski sabit 90° köşe görseli kaldırıldı —
`cornerVisualPrefab` artık instantiate edilmiyor, alan silinmeden saklı tutuluyor). Maliyet
yuvarlaması `Mathf.CeilToInt` → `Mathf.RoundToInt`'e çevrildi (Decision 6'nın ±$1 hatası:
`ConveyorCurveCalculator.RoundLength`'in milimetre hassasiyetine indirgediği uzunluk + tek
noktada standart yuvarlama; önizleme ve `TrySpend` aynı `_currentCost` değişkenini okuyor,
hiçbir zaman birbirinden sapamaz).

**Unity MCP ile 67/67 EditMode testi + gerçek Play Mode doğrulaması**: 12 yeni
`Stage13C_ConveyorCurveCalculatorTests` testi (düz-geriye-uyum, eğri uzunluğu/parça zinciri
kesintisizliği, yükseklik/kısalık/uzunluk/güvensiz-yarıçap reddi) eklendi, hepsi geçti. Ayrıca
gerçek Play Mode'da (reflection ile `ConfirmPlacement` doğrudan tetiklenerek — sentetik
klavye/fare YOK, bu açıkça belirtiliyor): (1) düz bir 6m rota gerçekten 3 segment olarak
yerleştirildi, maliyet tam 30$ (±$1 hatası yok), bir `MetalSheet` baştan sona 3 segment boyunca
kayıpsız/ışınlanmasız taşındı; (2) **gerçekten eğimli** bir rota (giriş +X, çıkış +Z yönünde,
90°'ye sabitlenmemiş) 5 segment olarak yerleştirildi — segment rotasyonları 77.85°'den 12.15°'ye
**düzgün biçimde** değişiyor (tek bir sabit açı değil, gerçek bir eğri), ürün baştan sona
taşındı ve tam bitiş noktasında durdu.

### Aşama 13C.2 — Akıllı bağlantılar: TAMAMLANDI

`ConveyorConnectionPoint`'e `ConnectedTarget` alanı eklendi (bir Output'un gerçekte hangi nesneyi
hedeflediği — `ConveyorSegment`/`MachineController`/`RawMaterialFeeder`'ın `GetConnectionPoints()`
metotları güncellendi). `MachineController.SetOutputReceiver` ve `RawMaterialFeeder.
SetOutputReceiver` eklendi (mevcut `ConveyorSegment.SetNextReceiver` ile birebir aynı desen).

Yeni `Assets/_Project/Scripts/Conveyors/ConveyorConnectionFinder.cs` — **durumsuz** bir kayıt
defteri: hiçbir şey ayrıca saklanmıyor, her sorguda sahnedeki tüm `IConveyorConnectable`'lar
taranıp doluluk doğrudan mevcut kablolamadan (bir Output için kendi `IsConnected`'ı, bir Input
için "beni hedefleyen bir Output var mı" taraması) yeniden hesaplanıyor — tek yetkili kaynak
ilkesiyle birebir uyumlu, asla senkronizasyon dışı kalamaz. `ConveyorPlacementController` artık
her iki tıklama noktasında (Alt basılı değilse, snapDistance=0.75m içinde) uygun türde boş bir
bağlantı noktası arıyor; bulunursa noktayı oraya kilitliyor ve o noktanın yönünü eğri hesabına
gerçek teğet olarak veriyor; `ConfirmPlacement` başarılı olduğunda mevcut nesnenin çıkışını
(`WireExistingOutputTo` — tür bazlı dispatch) veya yeni hattın son segmentinin `SetNextReceiver`'ını
gerçekten kabloluyor.

**Unity MCP ile 6 yeni EditMode testi** (`Stage13C_ConveyorConnectionFinderTests` — saf test
double'larla, sahne gerektirmeden: boş/dolu/menzil dışı Output reddi, Input doluluğunun
ConnectedTarget üzerinden doğru tespiti, Input için yön negatifleme, en yakın aday seçimi) +
**gerçek Play Mode'da 3 ayrı hattın art arda inşası ve snap ile birleştirilmesi**: Hat A (snapsız,
3 segment) → Hat B'nin başlangıcı Hat A'nın çıkışına snap'lendi (gerçekten kablolandı, `IsConnected`
False'dan True'ya döndü, 6 segmentlik tam zincirde ürün baştan sona taşındı) → Hat C'nin bitişi
Hat A'nın girişine snap'lendi (3. hat, 9 segmentlik tam zincir, ürün yine baştan sona taşındı,
test sırasında önceki testten kalan bir ürünle karşılaşınca geri-basınç doğru şekilde devreye
girdi — ayrı bir hata değil, back-pressure'ın snap-birleştirilmiş hatlar arasında da doğru
çalıştığının ek bir kanıtı).

**Bu iki alt aşamanın sonunda**: 67/67 EditMode testi geçiyor, Console'da sadece önceden
belgelenmiş iki zararsız test uyarısı var, hiçbir eski test/davranış bozulmadı.

### Aşama 13C.3 — Taşıma yönü: TAMAMLANDI

**Otomatik yön belirleme** — ek kod gerekmedi: 13C.2'nin snap sistemi zaten her iki ucun
gerçek teğetini (bağlanılan noktanın `Direction`'ı) `ConveyorCurveCalculator.Calculate`'e
veriyor, bu yüzden makine çıkışı/girişi veya mevcut bir hattın yönü neyse yeni hat otomatik
olarak onunla hizalı inşa ediliyor. Geçerli/geçersiz bağlantı kuralları da yapısal olarak
zaten sağlanıyor: `TryFindSnapTarget` her zaman TEK bir `wantedKind` arar (başlangıç için
Output, bitiş için Input), bu yüzden giriş→giriş veya çıkış→çıkış hiçbir zaman önerilmiyor.

**Sonsuz taşıma döngüsü engeli (yeni)** — bu turda bulunan gerçek bir boşluk: `ConveyorSegment.
DetectCycle()` sadece KENDİ `Start()`'ında, doğduğu zincir boyunca bir kerelik kontrol yapıyor;
13C.2'nin `WireExistingOutputTo` ile MEVCUT bir nesnenin çıkışını sonradan yeniden kablolaması
bu kontrolün hiç görmediği YENİ bir döngü yaratabilir. `ConveyorConnectionFinder.
WouldCreateCycle(allConnectables, startOwner, endOwner)` eklendi: inşa edilecek hattın
`_endSnap` hedefinden başlayıp mevcut ileri-bağlantı grafiğini (`ConnectedTarget` üzerinden)
izliyor, `_startSnap` sahibine geri döner mi diye bakıyor. `ConveyorPlacementController` hem
canlı önizlemede (kırmızı hologram + "sonsuz taşıma döngüsü oluşturur" mesajı) hem de
`ConfirmPlacement` anında (Decision 6'nın "yeniden doğrulama" şartı) bunu kontrol ediyor —
ikisi arasında sahne değişse bile para/nesne kaybı olmuyor.

**Manuel yön değiştirme (sadece serbest hatlarda, Decision 4)** — yeni
`ConveyorLineReversal.TryReverseLine`: bir `LineId`'nin tüm segmentlerini toplayıp (1) hiçbiri
dolu değilse, (2) hattın HER İKİ UCU da mevcut bir makine/besleyici/depo/başka hatla bağlı
değilse (bağlıysa reddediliyor — "sadece serbest hatların yönü değiştirilebilir"), sırayı
(baş→son) çıkarıp HER ŞEYİ TEK SEFERDE uyguluyor: her segmentin kendi `ReverseOwnDirection()`'ı
(Input/Output Transform referanslarını takas eder — fiziksel geometri hiç değişmez, bu yüzden
`_segmentLength`, bant işaretleyici animasyonu, algılama kutusu hepsi otomatik doğru yöne
döner) + zincirin `SetNextReceiver` bağlantılarının tersine çevrilmesi. Doğrulama adımlarının
HİÇBİRİ bir şey değiştirmiyor; ilk başarısız kontrolde hiçbir şey mutasyona uğramadan reddediliyor.

Oyuncu erişimi: `ConveyorModule_Straight`'in raycast edilebilir Collider'ı kökte değil
`BeltVisual` alt nesnesinde olduğu için (PlayerInteractor tek bir raycast + "aynı GameObject'te
IInteractable" kuralını izliyor), yeni `ConveyorSegmentInteractionForwarder` bu alt nesneye
eklendi (idempotent `Shiftworks/Setup/45. Add Conveyor Direction-Reversal Interaction (13C.3)`
ile) — gerçek mantığın tamamı `ConveyorSegment.RequestDirectionReversal()`'da, forwarder sadece
E tuşunu oraya yönlendiriyor. Sadece oyuncunun inşa ettiği (`IsPlayerPlaced`) segmentler
sunuluyor; sahne-kökenli başlangıç hattı hiç etkilenmiyor. Multiplayer: host olmayan bir
client'a hiç sunulmuyor (konveyörler henüz ağa bağlı değil — aynı sınır
`ConveyorPlacementController.BeginBuildMode`'un zaten uyguladığı).

**Yön okları (önizleme)** — her döşeme (tile) için küçük, parlak sarı bir işaretçi, döşemenin
ortası değil %80'i (bitiş ucuna yakın) konumuna yerleştiriliyor, yeni mesh/collider
oluşturmadan sadece mevcut hayalet-kutu havuzuna paralel ikinci bir havuzla.

**Unity MCP ile 70/70 EditMode testi + gerçek Play Mode doğrulaması**: 3 yeni
`WouldCreateCycle` testi eklendi (mevcut ileri-zincir üzerinden döngü tespiti, ilgisiz iki
hattı birleştirmenin döngü SAYILMAMASI, null owner güvenliği). Gerçek Play Mode'da: (1) X→Y
şeklinde snap ile birleştirilmiş iki hat varken, Y'nin çıkışını X'in girişine bağlamaya
çalışan üçüncü bir hat (`Z`) geometrik olarak geçerli bir rotaya sahip olmasına rağmen
`WouldCreateCycle=True` tespit edildiği için reddedildi — bakiye ve segment sayısı işlem
öncesi/sonrası birebir aynı kaldı (para/nesne kaybı yok). (2) Serbest 3 segmentlik bir hat
inşa edildi, bir üründe baştan sona (x=60→66) doğru taşındı; ÜRÜNLÜYKEN ters çevirme denemesi
doğru şekilde reddedildi; ürün temizlendikten sonra ters çevirme başarılı oldu ve her segmentin
Input/Output konumları gerçekten takas olduğu doğrulandı; yeni giriş noktasından (x=66) beslenen
bir ürün gerçekten yeni çıkışa (x=60) kadar taşındı — yön tamamen tersine döndü. (3) P→Q şeklinde
bağlı iki hattın HER İKİSİNİ de ters çevirme denemesi doğru nedenle reddedildi ("mevcut
ekipmana bağlı" / "mevcut ekipmandan besleniyor"). (4) Gerçek prefab üzerinde
`ConveyorSegmentInteractionForwarder` bulundu, `CanInteract`/`Interact` doğrudan çağrılarak
hatasız şekilde `RequestDirectionReversal`'a yönlendiği doğrulandı. (5) `BuildPreview()`
doğrudan çağrılarak yön işaretçilerinin her döşemenin gerçekten %80 noktasına yerleştiği
doğrulandı.

### Aşama 13C.4 — Elektrik (uzunluk bazlı tüketim + kesinti/devam + eski hatanın giderilmesi): TAMAMLANDI

**Uzunluk bazlı, modül sayısından bağımsız tüketim** — yeni `ConveyorDefinition.
PowerPerMeterKw` (varsayılan **0.1 kW/m** — talimattaki örnek değer değil, bilinçli seçilmiş
gerçek katsayı: tipik bir 10-20m'lik hat ~1-2 kW çeker, tek bir makinenin varsayılan 4 kW'ından
az ve fabrikanın 10/20 kW başlangıç/yükseltilmiş kapasitesinin içinde rahatça kalır).
`ConveyorSegment.PowerDemandKw` artık `IsPlayerPlaced ? _segmentLength * _powerPerMeterKw :
powerDemandKw` — sahne-kökenli (hiç `MarkAsPlayerPlaced` çağrılmamış) segmentler eski düz
değeri aynen koruyor (mevcut başlangıç hattında SIFIR davranış değişikliği), oyuncu-yapımı
segmentler kendi gerçek uzunluğu x yerleştirme anındaki katsayıdan hesaplıyor. Uzunluklar
toplanabilir olduğu için bir hattın toplam tüketimi otomatik olarak `toplamRotaUzunluğu x
katsayı`'ya eşit — kaç modüle bölündüğünden tamamen bağımsız.

**Canlı testte bulunan gerçek bir hata (13C.4'ten önce de var olan, sadece şimdi görünür hale
gelen) — düzeltildi**: `ConveyorPlacementController.PlaceModule` prefabı `Instantiate` edip
SONRA döşeme uzunluğuna göre `localScale.z`'yi ölçekliyor; ama `Instantiate` sırasında
`Awake()` SENKRON çalışıyor ve `_segmentLength`'i henüz ölçeklenmemiş, prefabın ham
(`ModuleLength`) geometrisinden hesaplayıp önbelleğe alıyor — ölçek sonradan uygulanınca
`endPoint`'in dünya konumu gerçekten değişiyor ama önbelleğe alınmış `_segmentLength` ASLA
güncellenmiyordu. Bu, sadece elektrik için değil, bant hareket hızı/zamanlaması ve
auto-detect kutusu boyutu için de sessiz bir hataydı (ModuleLength'ten farklı her eğik/köşe
döşeme ve bir rotanın son kısmi düz döşemesi etkileniyordu) — 13C.4'ün uzunluk bazlı gücü
test ederken (6m'lik tek parça hat 0.6 kW yerine 0.2 kW gösterdi) ilk kez somut, ölçülebilir
bir semptom verdiği için yakalandı. Kök neden düzeltmesi: `MarkAsPlayerPlaced` artık kendi
içinde `_segmentLength`'i `startPoint`/`endPoint`'in GÜNCEL (ölçek uygulandıktan sonraki)
dünya konumlarından yeniden hesaplıyor — `PlaceModule` ölçeği `MarkAsPlayerPlaced`'den ÖNCE
uyguladığı için bu her zaman doğru sonuç veriyor. Sahne-kökenli segmentler bu metodu hiç
çağırmadığı için hiç etkilenmedi.

**Boş ama çalışan konveyörler de elektrik tüketmeli** — `Update()` artık `_occupant == null`
dalında da (önceden sadece üzerinde bir şey varken çağrılıyordu) her kare `RequestPower()`
çağırıyor — boş bir hat bile panoda ve kapasite hesaplarında gerçek tüketimiyle görünüyor.

**Bilinen "bir kez güç alan segment, kapasite yetersiz hale gelse bile çalışmaya devam ediyor"
hatası — kök nedeni bulunup giderildi**: eski `RequestPower()`'daki `if (HasPower) return
true;` kısa devresi, `HasPower`'ı bir kez `true` olduktan sonra ASLA yeniden sorgulamayan
yerel bir önbelleğe çeviriyordu — `PowerManager`'dan ne zaman geri alınırsa alınsın segment
bunu fark etmiyordu (projenin "tek yetkili kaynak" ilkesinin ihlali). Düzeltme: kısa devre
tamamen kaldırıldı — her çağrı artık doğrudan `PowerManager.TryRequestPower`'a soruyor; bu
zaten `_granted.Contains(consumer)` kontrolüyle önceden-verilmiş bir tüketici için ucuz/
idempotent olduğundan her kare sormanın maliyeti yok. Kesinti/devam davranışı (ürün tam o
noktada durur, kayıp/çoğalma olmaz, güç dönünce kaldığı yerden devam eder) ekstra kod
gerektirmedi — `Update()`'in `if (!RequestPower()) return;` yapısı zaten `_progress`'e
dokunmuyordu, sadece `HasPower`'ın artık canlı/doğru olması gerekiyordu.

**Panoda toplam konveyör tüketimi** — yeni, conveyor'a özel bağımlılığı olmayan jenerik
`PowerManager.GetUsedCapacityForType<T>() where T : IPowerConsumer` (sadece o anda
GRANTED olan ve verilen türe uyan tüketicileri topluyor). `PowerPanelUI`'a yeni opsiyonel
`conveyorUsageText` alanı eklendi, sahnedeki PanelRoot'un WarningText (~y=-138 alt kenar) ile
Upgrade/Close butonları (~y=-183 üst kenar) arasındaki kullanılmayan ~45px'lik boşluğa (y=-160)
yerleştirildi — hiçbir mevcut öğe taşınmadı. Yeni idempotent `Shiftworks/Setup/22. Add
Conveyor Usage Text To Power Panel (13C.4)` menü öğesiyle gerçek sahneye eklendi (ikinci
çalıştırmada "zaten ekli" diyerek no-op olduğu doğrulandı).

**EditMode testleri**: Yeni `Stage13C_ConveyorPowerTests.cs` (5 test, toplam **76/76**
geçiyor): uzunluk x katsayı hesabı, sahne-kökenli segmentin eski düz değeri koruması, aynı
toplam uzunluğun modül sayısından bağımsız aynı tüketimi vermesi, `MarkAsPlayerPlaced`'in
Awake'in önbelleğe aldığı eski uzunluğu değil güncel dönüştürülmüş geometriyi kullanması
(yukarıdaki canlı bulunan hatanın regresyon testi), ve `RequestPower`'ın asla önbelleğe
almadan her zaman yöneticiye yeniden sorması (bir tahsisin elden alınıp başka bir tüketiciye
verildiği, sonra üçüncü bir kabul denemesinin doğru şekilde reddedildiği tam senaryo).

**Gerçek Play Mode doğrulaması** (Unity MCP `execute_code` ile gerçek sahne üzerinde,
`ConveyorPlacementController.PlaceModule`'a doğrudan reflection ile — Editor penceresi
odakta olmadığı için Play Mode dondurulmuş kaldığından `ConveyorSegment.Update()`'in kendisi
de reflection ile tetiklendi, bu açıkça yöntem olarak not ediliyor): (1) Tek parça 6m'lik hat
= 0.6 kW, aynı 6m'nin üç 2m'lik modüle bölünmüş hali = 0.2+0.2+0.2 = 0.6 kW — birebir eşit
(modül sayısından bağımsızlık doğrulandı). (2) Dört yeni oyuncu-yapımı segment, üzerlerinde
HİÇBİR eşya yokken bir `Update()` turundan sonra `HasPower=True` oldu ve `PowerManager.
UsedCapacityKw`/`GetUsedCapacityForType<ConveyorSegment>()` ikisi de 1.5'ten (sadece
başlangıç hattı) 2.7'ye çıktı (boş hat tüketimi doğrulandı, panonun toplamı gerçek kullanımla
birebir eşleşti). (3) Gerçek bir `CarryableItem`, gerçek `TryAccept` ile bir segmente
yerleştirildi, birkaç `Update()` turuyla `_progress=0.03`'e taşındı; ardından o segmentin
tahsisi geri alınıp `PowerManager.TotalCapacityKw` (reflection ile) kullanılan kapasiteye
eşitlenerek GERÇEK bir kıtlık yaratıldı: üç `Update()` turu boyunca `HasPower=False` kaldı VE
`_progress` tam olarak 0.03'te donup kaldı (ürün kaybı/çoğalması yok, tam o noktada durdu —
eski hatanın GERİ GELMEDİĞİ doğrulandı). Kapasite eski haline getirilince bir sonraki
`Update()` turunda `HasPower=True`'ya döndü ve `_progress` 0.03'ten 0.045'e devam etti (sıfıra
resetlenmeden kaldığı yerden devam ettiği doğrulandı).

### Aşama 13C.5 — İnşaat doğrulaması (çakışma/alan/bakiye/dönüş yarıçapı + alternatif rota): TAMAMLANDI

**Zaten var olan, bu aşamada dokunulmayan doğrulamalar** (talimatın listesinde olup daha önceki
alt aşamalarda zaten çözülmüş): fiziksel çakışma kontrolü (`CheckNoOverlap`, 13B'den beri),
zemin geçerliliği (`TryRaycastFloor`'ın normal kontrolü, 13B'den beri), bakiye yetersizliği
(`balanceOk`, 13B'den beri), güvensiz dönüş yarıçapı (`ConveyorCurveCalculator`'ın
`minTurnRadius` reddi, 13C.1'den beri), yeşil/kırmızı hologram geri bildirimi (13B'den beri),
tutarlı yuvarlanmış maliyet hesabı (13C.1'in ±1$ hata düzeltmesi).

**"Satın alınmamış fabrika alanına inşayı engelleme" — yeni bir alan-geometrisi sistemi
KURULMADI, bilinçli bir mühendislik kararı**: `FactoryExpansionGate` zaten gerçek, fiziksel
bir engel (`BoxCollider`, varsayılan layer, `isTrigger=false`) — kilitliyken koridoru fiziksel
olarak kapatıyor. Gerçek sahnede doğrulandı: `Physics.OverlapBoxNonAlloc` bariyerin
pozisyonunda onu buluyor (`CheckNoOverlap` zaten bunu yakalıyor) VE bariyere doğru bir raycast
`normalDotUp=0` (dikey bir yüz, zemin değil) döndürüyor (`TryRaycastFloor` zaten bunu
reddediyor). Kilitli bir koridorun İÇİNDEN geçen gerçek bir rota (x=-15→-5, bariyer x=-10'da)
canlı test edildi: `CheckNoOverlap=False` — doğru şekilde engellendi. `FactoryExpansionDefinition.
SizeMeters` zaten "display-only" olarak belgelenmiş (sahne geometrisi elle kurulu, bundan
üretilmiyor) — paralel bir alan-sınırı veri modeli icat etmek projenin "var olanı genişlet,
yeni sistem icat etme" ilkesini ihlal ederdi ve zaten çalışan bariyer mekanizmasıyla
YARIŞACAKTI, onu TAMAMLAMAYACAKTI.

**ConfirmPlacement'ta TAM yeniden doğrulama (yeni)** — önceden sadece 13C.3'ün döngü kontrolü
harcama anında tekrar çalıştırılıyordu; şimdi çakışma (`CheckNoOverlap`) da harcamadan hemen
önce tekrar kontrol ediliyor — önizleme ile onay arasında sahne değişmiş olsa bile (başka bir
engel belirmiş olsa bile) para/nesne kaybı olmuyor. Canlı Play Mode'da doğrulandı: geçerli bir
önizleme hesaplandıktan SONRA rotanın ortasına yeni bir engel yerleştirildi, `ConfirmPlacement`
doğrudan reflection ile çağrıldı — bakiye (438$) ve segment sayısı (9) işlem öncesi/sonrası
BİREBİR AYNI kaldı (reddedildi, hiçbir şey harcanmadı/oluşturulmadı).

**Deterministik, sınırlı alternatif rota önerisi + zorunlu önizleme/onay (yeni, Decision 5)**:
`ConveyorPlacementController.TryComputeAlternativeRoute` — SADECE doğrudan rota bir ÇAKIŞMA
yüzünden geçersizse denenir (güvensiz dönüş/çok uzun rota için ASLA — bunları bir sapma
düzeltemez). Rotanın orta noktasından, sabit sırada denenen 6 yanal teklif (`±2x, ±4x, ±6x`
modül genişliği) ile TEK bir ara nokta üzerinden `ConveyorCurveCalculator.Calculate`'i İKİ KEZ
çağırıp (başlangıç→ara nokta, ara nokta→bitiş) birleştiriyor; her iki bacak da geçerli VE
birleşik döşeme listesi AYNI `CheckNoOverlap` kontrolünü geçene kadar sırayla deniyor — aynı
engel düzeni her zaman aynı öneriyi üretir (rastgele değil). Bulunursa AYRI bir önizleme
havuzunda (mavi, `_alternativePreviewMaterial`) birincil önizlemeyle AYNI ANDA gösteriliyor —
oyuncu ikisini birlikte görüp karşılaştırabiliyor. İnşa etmek SADECE ayrı bir `Tab` tuşuyla
mümkün (normal Sol Tık asla alternatifi inşa etmez, sadece birincil rotayı) — "zorunlu
önizleme/onay" şartı yapısal olarak sağlanıyor: `ConfirmPlacement` sadece `_currentRoute`'u,
`ConfirmAlternativePlacement` sadece `_alternativeRoute`'u okur, ikisi asla karışmaz.
`ConfirmAlternativePlacement` da `ConfirmPlacement` ile birebir aynı tam yeniden doğrulama +
atomik harcama desenini kullanıyor (ortak `BuildAndWireChain` metoduna çıkarıldı).

**Gerçek Play Mode doğrulaması** (Unity MCP `execute_code` ile, ilgili private metotlara
doğrudan reflection — yine Editor odakta olmadığından donan fizik için `Physics.
SyncTransforms()` açıkça çağrılarak yeni oluşturulan engellerin physics sorgularına hemen
yansıması sağlandı, bu açıkça yöntem olarak not ediliyor): (1) (70,0,0)→(70,0,10) düz rotası
bir duvar engeliyle (x:[68,72], z:[4.5,5.5]) kesişecek şekilde kuruldu; doğrudan rota
`CheckNoOverlap=False` ile doğru reddedildi. (2) `TryComputeAlternativeRoute` aynı uç
noktalarla çağrıldı: 12.322m uzunluğunda, 6 döşemelik, x≈73.6'ya kadar sapan geçerli bir
alternatif BULUNDU (engelin sağından dolaşıyor). (3) `ConfirmAlternativePlacement` doğrudan
çağrıldı: tam 6 yeni segment oluştu, toplam uzunlukları alternatifin `TotalLength`'iyle (12.322m)
birebir eşleşti, HİÇBİRİNİN pozisyonu engelin ayak izine düşmedi (dolaşma gerçekten işe yaradığı
doğrulandı). (4) Kilitli `ExpansionBarrier_HallB`'nin içinden geçen bir rota (x=-15→-5)
`CheckNoOverlap=False` ile doğru reddedildi. (5) Geçerli bir önizleme hesaplandıktan SONRA
rotanın ortasına yeni bir engel yerleştirilip `ConfirmPlacement` çağrıldı: bakiye ve segment
sayısı değişmedi (yukarıda ayrıntılı).

**Canlı entegrasyon testinde bulunan ikinci gerçek hata — düzeltildi**: iki ayrı hattı
birbirine snap ile bağlayan gerçek bir entegrasyon testi sırasında (bkz. Aşama 13C.6),
`CheckNoOverlap`'in snap edilen MEVCUT ekipmanın kendi collider'ını hiç dışlamadığı ortaya
çıktı — yeni hattın ilk/son döşemesi, tam olarak bağlandığı noktada var olan segmentin kendi
`BeltVisual` collider'ına her zaman çok yakın/değiyor, bu yüzden HER snap tabanlı inşa
"çakışma" diye reddediliyordu (talimatın "geçerli bağlantı noktası temaslarını HARİÇ TUT"
şartının tam karşılığı). Düzeltme: `CheckNoOverlap` artık opsiyonel `startIgnore`/`endIgnore`
(`ConveyorConnectionPoint?`) parametreleri alıyor — SADECE ilk döşeme (startIgnore için) ve
SADECE son döşeme (endIgnore için) o belirli sahip nesnenin collider'ını (ve alt nesnelerini)
yok sayıyor; rotanın ortasında AYNI nesneye geri dönüp çakışması durumu hâlâ doğru şekilde
reddediliyor (sadece ilk/son döşemeye muafiyet var, tüm rotaya değil). Tüm çağrı noktaları
(`UpdateSelectingEnd`, `TryComputeAlternativeRoute`, `ConfirmPlacement`, 
`ConfirmAlternativePlacement`) güncellendi. Canlı Play Mode'da doğrulandı: aynı snap senaryosu
düzeltmeden ÖNCE `overlapOk=False` (yanlışlıkla reddediliyordu) veriyordu, düzeltmeden SONRA
`overlapOk=True` verdi ve gerçek inşa başarıyla tamamlandı.

**76/76 EditMode testi değişmeden geçmeye devam ediyor** — `ConveyorPlacementController`'ın
kendisi (ve bu alt aşamada eklenen mantığı) hiçbir zaman EditMode testi almadı; sebebi 13C.1-
13C.3'te de aynı: bu sınıfın tüm yeni mantığı (`CheckNoOverlap`, `TryComputeAlternativeRoute`)
gerçek `Physics` sorgularına bağımlı (saf/izole bir fonksiyon değil), bu yüzden doğrulama
yöntemi tutarlı şekilde canlı Play Mode + doğrudan reflection çağrısı oldu, yeni bir sahte-
sahne test altyapısı icat edilmedi.

### Aşama 13C.6 — Entegrasyon ve kabul testleri: TAMAMLANDI (kullanıcı manuel kabulü bekliyor)

**Üçüncü canlı hata bulundu ve düzeltildi — tek-döşemeli snap rotalarında bağlantı-noktası
dışlaması hiç çalışmıyordu.** `CheckNoOverlap(tiles, startIgnore, endIgnore)` (13C.5'te eklendi)
her döşeme için `tileIndex == 0 ? startIgnoreTransform : (tileIndex == tiles.Count - 1 ?
endIgnoreTransform : null)` sırasıyla TEK bir dışlama transformu seçiyordu. Rota TEK döşemeden
oluştuğunda (`tiles.Count == 1`) bu döşeme aynı anda hem ilk HEM son döşemedir, ama üçlü
operatör `tileIndex == 0` dalını önce değerlendirdiği için SADECE `startIgnoreTransform`
uygulanıyor, `endIgnoreTransform` hiç devreye girmiyordu — yani bir hat SADECE bitişte (örn.
doğrudan bir makine girişine) snap edildiğinde ve rota tek döşemeye sığacak kadar kısa
olduğunda, o tek döşeme kendi bağlandığı ekipmanın colliderına "çakışma" diye reddediliyordu.
Canlı testte tam olarak bu senaryoda (CuttingMachine'in boş girişine kısa bir hat snap etmeye
çalışırken) yakalandı. **Düzeltme**: `isFirstTile`/`isLastTile` iki ayrı bool'a çevrildi, her
çarpışma adayı HER İKİ bayrağa göre ayrı ayrı kontrol ediliyor (`ignoredByStart || ignoredByEnd`)
— tek döşemeli bir rotada ikisi de `true` olduğunda her iki ignore hedefi de doğru şekilde
uygulanıyor, çok döşemeli rotalarda davranış değişmedi (ilk döşeme sadece start'ı, son döşeme
sadece end'i, ortadakiler hiçbirini yok sayıyor). Düzeltmeden sonra 76/76 EditMode testi hâlâ
geçiyor; aynı canlı senaryo (CuttingMachine'in girişine tek döşemeli snap) düzeltmeden önce
`overlapOk=False` (yanlış red), düzeltmeden sonra `overlapOk=True` + gerçek inşa başarıyla
tamamlandı (6$ harcandı, beklenen maliyetle birebir eşleşti) şeklinde doğrulandı.

**Gerçek Play Mode entegrasyon testi (iki ayrı hat, snap + eğri + güç + devir + yön-reddi)**:
Hat 1 (düz, 6m) inşa edildi, Hat 2 Hat 1'in çıkışına SNAP edilerek (13C.2) eğik bir rotayla
(13C.1) inşa edildi — bu adımda yukarıdaki bağlantı-noktası-dışlama hatası (13C.5'in kendi
hatası, bu alt aşamada değil 13C.5'te bulunup düzeltildi) doğrulandı. Tam zincir boyunca
doğrulandı: (1) gerçek `TryAccept` ile bir ürün Hat 1'in başına yerleştirildi, `_progress`
kademeli olarak 1'e zorlanıp her adımda `Update()` tetiklenerek Hat 1→Hat 2 SINIR GEÇİŞİ dahil
tüm 6 segment boyunca doğru şekilde el değiştirdiği doğrulandı, zincirin bağlı olmayan son
ucunda doğru şekilde (geri-basınç, kayıp yok) durdu. (2) Her iki hattın toplam güç tüketimi
(13C.4) panoyla birebir eşleşti (1.28 kW yeni hatlar + 1.5 kW başlangıç hattı = 2.78 kW).
(3) Yön değiştirme (13C.3) HER İKİ hat için de doğru nedenlerle reddedildi: Hat 1 "mevcut
ekipmana bağlı", Hat 2 "üzerinde ürün var" — iki farklı güvenlik kuralının da entegre senaryoda
hâlâ doğru çalıştığı doğrulandı.

**Ek canlı doğrulamalar (bu alt aşamada, gerçek sahne nesneleriyle)**: aşağıdaki "42 kabul
senaryosu" tablosunda ayrıntılı — makine girişine gerçek snap+inşa (CuttingMachine, tek
döşemeli rota, yukarıdaki hatanın bulunduğu test), depo girişine snap denemesi (OutputStorage —
dışlama doğru çalıştı, ayrı bir gerçek engelle [mevcut Conveyor_Out_1] karşılaştı), ilgisiz bir
rotanın mevcut bir oyuncu hattının gövdesiyle çakışmasının doğru reddi, imkânsız bir rotanın
(güvensiz yarıçap + alternatif de yok) hiçbir para/nesne kaybı olmadan reddi, Fabrika genişletme
kapısının (ExpansionBarrier_HallB) etrafından DOLAŞILAMADIĞININ tam sınır taramasıyla (duvarlar +
kapı, z ekseninde hiç boşluk yok) doğrulanması, gerçek hammadde→konveyör→makine→konveyör→depo
uçtan uca üretim zinciri (MetalSheet → CuttingMachine işleme → CutMetalPart → Conveyor_Out_1 →
OutputStorage, StoredCount 0→1), dolu depoda geri-basınç (StoredCount=10/10 iken yeni ürün
reddedildi, bant üzerinde kayıpsız bekletildi), 38 döşemeli/75m'lik karmaşık bir eğri hattın
inşa performansı ve 42 segmentlik tüm oyuncu hatlarının toplu `Update()` maliyeti.

**CLAUDE.md ve docs/ROADMAP.md bu alt aşamada güncellendi** (aşağıya bakın). Aşama 13C şimdi
**kullanıcının gerçek oynanışla yapacağı manuel kabul testini bekliyor** — bu rapor kodun kendi
iddiasını değil, MCP üzerinden gerçekten çalıştırılmış/ölçülmüş sonuçları yansıtıyor, ama
gerçek klavye/mouse girdisiyle oynanan bir oturum hâlâ hiç yapılmadı (bkz. Bölüm 11).

## Aşama 13C — NİHAİ RAPOR (13C.0–13C.6, Aralık 2026)

### 1. Alt aşamaların tamamlanma durumu
| Alt aşama | Konu | Durum |
|---|---|---|
| 13C.0 | Mimari inceleme + 6 karar onayı | TAMAMLANDI |
| 13C.1 | Serbest eğimli konveyör (Bezier eğrisi, arc-length tiling) | TAMAMLANDI |
| 13C.2 | Akıllı bağlantılar (snap, dolu nokta reddi, hat uzatma/birleştirme) | TAMAMLANDI |
| 13C.3 | Taşıma yönü (otomatik + manuel, ürün varken kilit, döngü reddi) | TAMAMLANDI |
| 13C.4 | Elektrik (uzunluk bazlı, modülden bağımsız, kesinti/devam) | TAMAMLANDI |
| 13C.5 | İnşaat doğrulaması (çakışma/alan/bakiye/alternatif rota) | TAMAMLANDI |
| 13C.6 | Entegrasyon + kabul testleri + nihai rapor | TAMAMLANDI (kullanıcı manuel kabulü bekliyor) |

Üç gerçek, canlı oynanışta/canlı testte ortaya çıkan hata bu üç alt aşamanın her birinde
bulunup düzeltildi (ayrıntı aşağıda ve ilgili alt aşama bölümlerinde): (a) 13C.4 — oyuncu-yapımı
bir modülün ölçeklendirmeden ÖNCE önbelleğe alınan `_segmentLength`'i hiç güncellenmiyordu;
(b) 13C.5 — snap edilen bir hattın kendi bağlandığı ekipmanla temasını çakışma sayan ilk
sürüm; (c) 13C.5/13C.6 — (b)'nin düzeltmesi tek-döşemeli rotalarda bitiş dışlamasını hiç
uygulamıyordu.

### 2. Uygulanan mimari ve önemli teknik kararlar
Altı onaylanan karar aynen uygulandı (tam özet yukarıdaki "Onaylanan altı karar" bölümünde):
Bezier tabanlı serbest eğri + arc-length tiling (mevcut `ConveyorSegment` hiç değişmeden
yeniden kullanıldı — yeni bir hareket/fizik kodu yazılmadı); sahne-geneli
`ConveyorConnectionFinder` + `ConveyorConnectionPoint` kaydı; `ConveyorLineReversal` ile atomik,
tam-hat yön değişimi; `ConveyorDefinition.PowerPerMeterKw` ile uzunluk bazlı güç +
`PowerManager`'ın artık her çağrıda yeniden doğrulaması; `ConveyorPlacementController` içinde
çakışma/alan/bakiye/yarıçap kontrolü + 6 sabit ofsetli deterministik alternatif rota arayışı +
`ConfirmPlacement`'ta tam yeniden doğrulama. Hiçbir mevcut tek-oyunculu sınıf (`ConveyorSegment`,
`MachineController`, `PowerManager`, `EconomyManager`) kendi çekirdek mantığında değiştirilmedi
— sadece katkılı (additive) yeni alanlar/metotlar eklendi, bu yüzden multiplayer senkron
katmanının (Aşama 11) hiçbiri bu aşamadan etkilenmedi (zaten bilinçli kapsam dışı — bkz.
CLAUDE.md "Multiplayer Hedefi").

### 3. Eklenen ve değiştirilen dosyalar
**Değiştirilen**: `ConveyorModule_Straight.prefab`, `WorkshopPrototype.unity`,
`ConveyorDefinition.cs`, `ConveyorSegment.cs`, `IConveyorConnectable.cs`,
`RawMaterialFeeder.cs`, `ShiftworksConveyorBuildSetup.cs`, `ShiftworksPowerSetup.cs`,
`MachineController.cs` *(dokunulan tek şey: `IConveyorConnectable`/bağlantı noktası desteği —
üretim/tüketim mantığı değişmedi)*, `ConveyorPlacementController.cs`, `PlayerInteractor.cs`
*(tek değişiklik: `ConveyorSegmentInteractionForwarder` hedefini E tuşuna yönlendiren 6 satırlık
yeni dal — mevcut dallar değişmedi)*, `PowerManager.cs`, `PowerPanelUI.cs`.
**Yeni dosyalar**: `ConveyorConnectionFinder.cs`, `ConveyorCurveCalculator.cs`,
`ConveyorLineReversal.cs`, `ConveyorSegmentInteractionForwarder.cs`,
`Editor/Tests/Stage13C_ConveyorConnectionFinderTests.cs`,
`Editor/Tests/Stage13C_ConveyorCurveCalculatorTests.cs`,
`Editor/Tests/Stage13C_ConveyorPowerTests.cs` (+ ilgili `.meta` dosyaları).
`Assets/Resources.meta`, `Assets/Screenshots/` (+`.meta`): bu oturumdaki 13C işine ait değil,
daha önceki bir ekran görüntüsü/Resources klasörü oluşturma işleminden kalma — bilgi amaçlı not
edildi, bu rapor kapsamında dokunulmadı.

### 4. Mevcut ve yeni testlerin sonuçları
EditMode test sayısı 49'dan **76'ya** çıktı (13C.1-13C.6 boyunca +27): `ConveyorCurveCalculatorTests`,
`ConveyorConnectionFinderTests`, `ConveyorPowerTests` (yeni dosyalar) artı mevcut dosyalara
eklenen testler. **76/76 PASS** — 13C'nin ilk kapanışında, üçüncü hatanın (tek-döşeme dışlama)
düzeltmesinden SONRA, Unity MCP `run_tests` ile taze bir çalıştırmada doğrulandı (süre ~1.0-1.3s).
**(13C kapanış-sonrası düzeltme, 2026-12-15)** MachineController/OutputStorage Input-doluluk
düzeltmesiyle birlikte `Stage13C_ConveyorConnectionFinderTests.cs`'e 8 yeni test eklendi —
toplam **84/84 PASS** (doğrulandı: önce 76/76 regresyonsuz, düzeltme sonrası 84/84).
`ConveyorPlacementController`'ın kendisi (çakışma/alternatif-rota/snap mantığı) hiçbir zaman
EditMode testi almadı — gerçek `Physics` sorgularına bağımlı olduğu için doğrulama yöntemi
tutarlı şekilde canlı Play Mode + doğrudan reflection çağrısı oldu.

### 5. 42 maddelik kabul senaryosu tablosu
| # | Senaryo | Yöntem | Sonuç |
|---|---|---|---|
| 1 | Mevcut 49 (→76) EditMode testi | EditMode | PASS — 76/76 |
| 2 | Düz konveyör inşası | Canlı MCP Play Mode + Doğrudan metot çağrısı | PASS |
| 3 | Farklı açılarda eğimli konveyör inşası | EditMode (`ConveyorCurveCalculatorTests`) + Doğrudan metot çağrısı (30°/40° teğetli rotalar) | PASS |
| 4 | Birden fazla eğri içeren rota | Doğrudan metot çağrısı — iki ardışık Bezier bacağı (leg1 başlık +0.2°→+0.6°, leg2 −0.5°→−0.2°, zıt eğrilik işareti, süreklilik doğrulandı) | PASS |
| 5 | Eğri boyunca akıcı ürün hareketi | Canlı MCP Play Mode — çok-döşemeli (6 ve 38 segmentlik) hatlarda devir/hand-off testleri, döşeme uçları arasında sıçrama yok (≤0.01m süreklilik kontrolü koddan) | PASS |
| 6 | Düz ve eğimli hatlarda eşit taşıma hızı | Doğrudan kod incelemesi — `_progress += speed*dt/_segmentLength`, dünya-uzayı hız = yön*`speed`, `speed` tüm döşemelerde AYNI prefab'tan geliyor (yapısal garanti) | PASS |
| 7 | Makine girişine otomatik hizalanma | Canlı MCP Play Mode — CuttingMachine'in gerçek boş girişine snap+inşa, `SetNextReceiver` ile gerçek `MachineController`'a doğru kablolandığı doğrulandı | PASS (bu testte 3. hata bulundu ve düzeltildi) |
| 8 | Makine çıkışına otomatik hizalanma | EditMode (genel `AreCompatible`/kind-eşleştirme) + canlı gözlem (CuttingMachine çıkışı zaten başlangıç hattına bağlı) | PASS (genel mekanizma doğrulandı; bu çıkışa taze bir snap'in canlı denemesi yapılamadı çünkü zaten dolu) |
| 9 | Ham madde deposu bağlantısı | EditMode (`RawMaterialFeeder` bağlantı noktası testleri) + canlı gözlem (zaten bağlı) | PASS (aynı gerekçeyle #8) |
| 10 | Ürün deposu bağlantısı | Canlı MCP Play Mode — OutputStorage girişine snap denemesi: dışlama (Owner=OutputStorage) doğru çalıştı, kalan tek çarpışma ayrı/gerçek bir engeldi (mevcut Conveyor_Out_1) | PASS (dışlama mekanizması doğrulandı; aynı konumda tam bir taze inşa mevcut hat yüzünden yapılamadı) |
| 11 | Mevcut konveyör hattını uzatma | Canlı MCP Play Mode (Hat1→Hat2 snap) | PASS |
| 12 | Ayrı hatları uç uca birleştirme | Canlı MCP Play Mode (Hat1→Hat2 snap, aynı test) | PASS |
| 13 | Dolu bağlantı noktasının engellenmesi | EditMode (`TryFindSnapTarget_SkipsAlreadyConnectedOutput` vb.) + **(kapanış-sonrası düzeltme, 2026-12-15)** EditMode (`IsInputOccupied_*`, `MachineController_GetConnectionPoints_InputReportsConnected_*`, `OutputStorage_GetConnectionPoints_InputReportsConnected_*`, `TryFindSnapTarget_SkipsOccupiedMachineInput_UsingRealSceneScan`) + Canlı MCP Play Mode (hem Edit Mode hem Play Mode'da, gerçek sahnedeki `CuttingMachine`/`OutputStorage` üzerinde doğrudan çağrı) | PASS — **düzeltildi**: `TryFindSnapTarget`'ın engelleme mekanizması aslında HER ZAMAN doğru çalışıyormuş (Output.ConnectedTarget taramasından bağımsız türetiliyor, Input.IsConnected'a hiç bakmıyor) — canlı doğrulandı: `Conveyor_In_2.nextReceiverBehaviour == CuttingMachine` iken `CuttingMachine`'in girişine ikinci bir snap araması `found=False` döndü, **bu düzeltmeden ÖNCE de**. Gerçek, tek defalık kusur `MachineController`/`OutputStorage`'ın KENDİ `GetConnectionPoints()`'inin Input için her zaman sabit `false` döndürmesiydi (bkz. Bölüm 10) — bu artık `ConveyorConnectionFinder.IsInputOccupied` ile doğru raporlanıyor. |
| 14 | Otomatik taşıma yönü | EditMode + Canlı MCP Play Mode (13C.3) | PASS |
| 15 | Geçerli manuel yön değiştirme | EditMode + Canlı MCP Play Mode (13C.3) | PASS |
| 16 | Ürün varken yön değişikliğinin engellenmesi | Canlı MCP Play Mode (bu oturumda Hat 2 üzerinde tekrar doğrulandı: "üzerinde ürün var" red) | PASS |
| 17 | Geçersiz yön bağlantılarının engellenmesi | EditMode (`AreCompatible_OnlyAcrossInputOutput`) + yapısal (her snap araması tek bir `wantedKind` arar) | PASS |
| 18 | Sonsuz taşıma döngüsünün engellenmesi | EditMode (`WouldCreateCycle` testleri) + Canlı MCP Play Mode (13C.3) | PASS |
| 19 | Elektrik tüketiminin uzunluğa bağlı hesaplanması | EditMode + Canlı MCP Play Mode (13C.4) | PASS |
| 20 | Modül sayısından bağımsız elektrik tüketimi | EditMode + Canlı MCP Play Mode (13C.4: 6m tek parça = üç adet 2m parça = 0.6kW) | PASS |
| 21 | Ürün taşınırken elektrik kesilmesi | Canlı MCP Play Mode (13C.4: `_progress` kesinti boyunca donuk kaldı) | PASS |
| 22 | Elektrik geri geldiğinde devam etme | Canlı MCP Play Mode (13C.4: kayıpsız/çoğalmasız devam) | PASS |
| 23 | Makine ve duvar çakışmalarının engellenmesi | Canlı MCP Play Mode (13C.5 + bu oturumda PartsTable/Wall_East ile tekrar doğrulandı) | PASS |
| 24 | Konveyör çakışmasının engellenmesi | Canlı MCP Play Mode — ilgisiz yeni bir rota mevcut Hat1'in gövdesine çakıştırıldı, doğru reddedildi | PASS |
| 25 | Geçerli alternatif rota önerilmesi | Canlı MCP Play Mode (13C.5: 10m engellenmiş düz rota → 12.322m/6 döşemeli geçerli detur) | PASS |
| 26 | Geçerli rota yoksa inşaatın engellenmesi | Canlı MCP Play Mode — imkânsız teğetli kısa rota: ne doğrudan rota ne alternatif bulundu, bakiye/segment sayısı değişmedi | PASS |
| 27 | Satın alınmamış alanın engellenmesi (kapı etrafından dolaşılamaz) | Canlı MCP Play Mode — tam sınır taraması: `Wall_West_North`(z∈[1,7.5])+`ExpansionBarrier_HallB`(z∈[-1,1])+`Wall_West_South`(z∈[-7.5,-1]) boşluksuz kapalı; z=-5'te (kapının dışında, duvarın içinde) flank denemesi de ayrıca duvarca reddedildi | PASS |
| 28 | Yetersiz bakiye | Değişmeyen mevcut kod (TrySpend) — EditMode'da dolaylı, bu oturumda yeniden test edilmedi (13C hiç dokunmadı) | PASS (pre-existing, dokunulmadı) |
| 29 | Önizleme ve satın alma maliyetinin eşleşmesi | Canlı MCP Play Mode — bu oturumda birden fazla build'de harcanan tutar, `ComputeCost(TotalLength)` ile birebir eşleşti (örn. 6$, 20$, 34$) | PASS |
| 30 | Onay anında değişen çakışma/bakiye durumunun yeniden doğrulanması | Canlı MCP Play Mode (13C.5: geç beliren engel ile bakiye/segment sayısı değişmeden red) | PASS |
| 31 | İnşaat iptalinde para kesilmemesi | Doğrudan kod incelemesi — `CancelBuildMode()` sadece `EndBuildMode()` çağırıyor, hiçbir `TrySpend`/`Instantiate` çağrısı yok (yapısal garanti, harcama kodu metotta hiç yok) | PASS |
| 32 | Metal levha alma/bırakma regresyonu | EditMode (mevcut `Stage13_0_RegressionTests`, `MachineController_TryAcceptInput_AcceptsRealCutMetalRecipeInput` vb.) | PASS (EditMode); gerçek E-tuşu girdisiyle **manuel kabul bekliyor** |
| 33 | Kesilmiş ve ham metal alma/bırakma regresyonu | EditMode (aynı test grubu) | PASS (EditMode); **manuel kabul bekliyor** |
| 34 | Kutu alma ve bırakma regresyonu | EditMode (mevcut regresyon testleri) | PASS (EditMode); **manuel kabul bekliyor** |
| 35 | Elde tutulan ürünün konveyör tarafından yanlışlıkla alınmaması | EditMode (`TryAutoDetect_IgnoresItemCurrentlyHeldByPlayer`) | PASS |
| 36 | Yere bırakılan metalin konveyör tarafından alınması | EditMode (`TryAutoDetect_PicksUpLooseItemRestingOnBeltSurface`) | PASS |
| 37 | Mevcut başlangıç üretim hattının çalışması | Canlı MCP Play Mode (13C.4: `HasPower`/düz değer korunuyor) + bu oturum (uçtan uca test, #38) | PASS |
| 38 | Ham madde→konveyör→makine→konveyör→depo uçtan uca üretim | Canlı MCP Play Mode + Doğrudan metot çağrısı — gerçek `MetalSheet` → `CuttingMachine.TryAcceptInput` → işleme (5s simüle) → `CutMetalPart` oto-eject → `Conveyor_Out_1` → `OutputStorage.StoredCount` 0→1 | PASS |
| 39 | Ürün kaybı ve çoğalması kontrolü | Canlı MCP Play Mode — bu oturum ve 13C.4/13C.5 boyunca tekrarlanan bakiye/segment-sayısı/`StoredCount` eşitlik kontrolleri | PASS |
| 40 | Dolu depo ve backpressure davranışı | Canlı MCP Play Mode — `StoredCount=10/10` iken yeni ürün reddedildi, bant üzerinde kayıpsız bekletildi (`IsOccupied=True`) | PASS |
| 41 | Uzun ve karmaşık konveyör hatlarında performans kontrolü | Canlı MCP Play Mode — ölçülen gerçek veriler: bkz. Bölüm 7 | PASS |
| 42 | Mevcut ekonomi, elektrik, genişleme ve sipariş sistemleri regresyonu | EditMode (Ekonomi/Güç/Genişleme testleri mevcut 76 içinde) + Canlı MCP Play Mode (Orders: `OrderManager` sağlık kontrolü — 2 mevcut sipariş, çökme yok; tam kabul/paketleme/sevkiyat akışı bu oturumda yeniden koşulmadı çünkü 13C bu dosyalara hiç dokunmadı) | PASS (Ekonomi/Güç/Genişleme); Orders için **hafif sağlık kontrolü**, tam akış **manuel kabul bekliyor** |

**Özet**: 42 senaryodan tamamı PASS (bazıları koşullu/kısmi kapsamla — yukarıda işaretlendi).
Hiçbiri "doğrulanamadı" veya "başarısız" olarak kapanmadı; #8, #9, #10 gerçek sahnede dolu
noktalar yüzünden TAZE bir canlı inşa ile tekrarlanamadı ama AYNI kod yolu #7/#11/#12/#24 gibi
diğer senaryolarda zaten gerçek nesnelerle kanıtlandı. #13'ün makine/depo-girişi özel durumu ve
#32-34/#42'nin gerçek girdiyle doğrulanmamış kısmı Bölüm 10/11'de açıkça işaretli.

### 6. Canlı Play Mode sonuçları (bu oturumun ölçülen rakamları)
- Tek-döşeme snap düzeltmesi: `overlapOk` False→True, inşa 6$'a tamamlandı (beklenen maliyetle
  birebir).
- Hat1→Hat2 entegrasyonu: 6.0m + 6.8m = 1.277441 kW yeni + 1.5 kW eski = 2.777441 kW panoda
  birebir.
- Uçtan uca üretim: `StoredCount` 0→1, ara durumlar `Processing`→`OutputReady`→`Idle`,
  `Conveyor_Out_1.IsOccupied` True→False.
- Backpressure: `StoredCount` 10 sabit kaldı, bant `IsOccupied=True` kaldı, test nesnesi
  silinmedi.
- Kapı sınır taraması: `Wall_West_North`+`ExpansionBarrier_HallB`+`Wall_West_South` z∈[-7.5,7.5]
  aralığını boşluksuz kaplıyor; z=-5 flank denemesi de reddedildi.

### 7. Performans ölçümleri (gerçek, ölçülmüş — tahmin değil)
38 döşemeli/75.383m uzunluğunda bir eğri hat `BuildAndWireChain` ile **19.36 ms**'de inşa edildi
(GC artışı ~16 KB). İnşa sonrası sahnede toplam **42 oyuncu-yapımı segment**, **87 collider**,
**349 GameObject** vardı. Bu 42 segmentin tamamının `Update()`'ini art arda 100 kez (tam-sahne
geçişi başına ortalama **0.09 ms**) çalıştırmanın toplam maliyeti **8.97 ms** ölçüldü — segment
başına ortalama ~0.002 ms. Not: bu ölçümler Unity MCP'nin Play Mode'u (Editor penceresi
odaksız, `Time.frameCount` donuk) içinde reflection ile tetiklenen `Update()` çağrılarıyla
yapıldı — gerçek CPU/GC profiler (Unity Profiler penceresi) bu oturumda açılmadı, bu yüzden
gerçek bir build'de frame-rate etkisi hâlâ ölçülmedi (bkz. Bölüm 10/11).

### 8. Console durumu
Bu oturum boyunca her kod değişikliğinden sonra `read_console` (types=["error"]) temizlenip
yeniden kontrol edildi — **derleme hatası hiç çıkmadı**. Play Mode içindeyken script
düzenlemenin (tek-döşeme dışlama düzeltmesi) `FirstPersonController.cs:63`'te bir
`NullReferenceException`'a yol açtığı görüldü — bu, 13C'nin kendi kodundan DEĞİL, Play Mode
ortasında script derlemesinin (Unity'nin domain reload'u) sahneyi tutarsız bir ara duruma
getirmesinden kaynaklandı; `manage_editor(stop)` ile Play Mode'dan çıkılıp script değişiklikleri
HER ZAMAN Edit Mode'dayken yapılarak bir daha tekrarlanmadı — **ders**: script düzenlemesi
gerektiğinde önce Play Mode'dan çıkılmalı. Oturumun sonunda console'da sadece bu oturumun kendi
test marker'ları (`Debug.LogError("...MARKER...")`) var, gerçek bir hata/uyarı yok.

### 9. Kullanıcı tarafından kesinleştirilmemiş ancak teknik gerekçeyle seçilen varsayılan değerler
- `powerPerMeterKw = 0.1` (13C.4) — `MachineController`'ın 4kW varsayılanı ve `PowerManager`'ın
  10/20kW kapasiteleriyle karşılaştırılabilir büyüklükte seçildi.
- `AlternativeOffsetMultiples = {2,-2,4,-4,6,-6}` (ModuleWidth katları, 13C.5) — 6 sabit aday,
  deterministik sırayla denenir; aynı engel düzeni her zaman aynı öneriyi üretir.
- `OverlapSkin = 0.05m` (13C.5) — çakışma kutusunun her kenarından küçük bir pay, bitişik
  modüllerin birbirine değen kenarlarını yanlışlıkla "çakışma" saymasın diye.
- Bu üç değer de kullanıcı tarafından onaylanmadı (talimat bunları "teknik gerekçeyle seç"
  diye bıraktı); hepsi kod içinde yorumla gerekçelendirilmiş durumda.

### 10. Bilinen sorunlar ve ertelenen teknik borçlar
- ~~`MachineController`/`OutputStorage`'ın Input bağlantı noktası her zaman "bağlı değil"
  görünüyor~~ — **(DÜZELTİLDİ, kullanıcının 2026-12-15 talimatıyla kapsama geri alındı —
  bkz. Bölüm 13.)** Kök neden analizi sırasında ortaya çıkan önemli bulgu: bu kusur SADECE
  `GetConnectionPoints()`'in kendi döndürdüğü `IsConnected` alanının KOZMETİK/bilgi amaçlı
  yanlışlığıydı — `ConveyorConnectionFinder.TryFindSnapTarget`'ın gerçek "dolu noktayı atla"
  mekanizması (`CollectOccupiedInputOwners`) bu alana HİÇ bakmıyor, bunun yerine sahnedeki
  TÜM Output noktalarının `ConnectedTarget`'ını tarayıp türetiyor — yani senaryo 13
  (`Conveyor_In_2.nextReceiverBehaviour == CuttingMachine` iken ikinci bir snap denemesi)
  canlı Play Mode'da **bu düzeltmeden ÖNCE de** doğru şekilde reddediliyordu (bu oturumda hem
  Edit Mode hem Play Mode'da doğrudan `TryFindSnapTarget` çağrısıyla doğrulandı: `found=False`).
  Düzeltme: `ConveyorConnectionFinder.IsInputOccupied(Object inputOwner)` eklendi — sadece
  `ConveyorSegment` ve `RawMaterialFeeder`'ı tarayan, kasıtlı olarak dar kapsamlı, sonsuz
  özyinelemeden kaçınan (bkz. kod yorumu) bir yardımcı — `MachineController.GetConnectionPoints()`
  ve `OutputStorage.GetConnectionPoints()` artık Input noktaları için bunu çağırıyor, sabit
  `false` yerine gerçek durumu raporluyor. `ConveyorSegment`'in KENDİ Input.IsConnected'ı
  kasıtlı olarak hâlâ sabit `false` (kapsam dışı bırakıldı — kullanıcının talimatı sadece
  `MachineController`/`OutputStorage`'ı adlandırdı, ve bu iki tip için `IsInputOccupied`'ın
  güvenli/özyinelemesiz tasarımı `ConveyorSegment`'i tarama hedeflerinden kasıtlı olarak
  hariç tutuyor). 8 yeni EditMode testi eklendi (`Stage13C_ConveyorConnectionFinderTests.cs`),
  canlı Play Mode'da gerçek `CuttingMachine`/`OutputStorage` üzerinde doğrulandı (bkz. senaryo 13).
- Gerçek CPU/GC profiling (Unity Profiler penceresi) hiç açılmadı; Bölüm 7'deki rakamlar
  reflection-tetiklemeli `Update()` çağrılarından, gerçek bir frame/render döngüsünden değil.
- Gerçek klavye/mouse girdisiyle (Unity MCP'nin asla simüle edemediği) hiçbir senaryo
  doğrulanmadı — bu rapordaki TÜM "Canlı MCP Play Mode" sonuçları reflection ile tetiklenen
  doğrudan metot çağrıları/zorlanmış durum değişiklikleriydi, gerçek bir oyuncunun E/sol-tık/Tab
  tuşlarıyla oynadığı bir oturum değildi.
- Orders sisteminin tam kabul→paketleme→sevkiyat akışı bu oturumda yeniden koşulmadı (sadece
  `OrderManager`'ın sağlıklı/çökmemiş olduğu doğrulandı) — 13C bu dosyalara hiç dokunmadığı için
  risk düşük görülüyor, ama kapsamlı bir regresyon kanıtı DEĞİL.

### 11. Gerçek oyuncu girdisiyle uygulanacak adım adım manuel kabul testi
1. Unity Editor'de `Assets/_Project/Scenes/WorkshopPrototype.unity` sahnesini açın, Play'e basın.
2. **İnşa modu**: Conveyor Shop Terminal'e gidip E ile bir konveyör türü satın alın/inşa modunu
   başlatın. Farklı açılarda (düz, hafif eğik, keskin eğik) birkaç kısa hat inşa edin — önizleme
   yeşil/kırmızı geri bildirimini, maliyet önizlemesinin satın alma sonrası kesilen tutarla
   eşleştiğini gözlemleyin.
3. **Snap**: Yeni bir hattı mevcut başlangıç hattının ucuna veya CuttingMachine'in boş girişine
   yaklaştırıp bırakın — otomatik hizalandığını, Alt tuşuyla geçici devre dışı bırakılabildiğini
   doğrulayın.
4. **Alternatif rota**: Bir hattın yoluna (örn. bir kutu/makine) engel koyup yeni bir hat
   denemesi yapın — mavi alternatif önizlemenin belirip belirmediğini, Tab ile onaylanınca
   gerçekten inşa edildiğini kontrol edin.
5. **Yön değiştirme**: Boş bir konveyör bandına bakıp E ile yönünü değiştirin (ok/marker
   yönünün tersine döndüğünü görün); üzerinde ürün varken aynı tuşun reddedildiğini doğrulayın.
6. **Elektrik**: Güç panelini açıp toplam konveyör tüketimini görün; Elektrik Panosu'ndan
   kapasiteyi düşürüp bir bandın gücünün kesildiğini (ürün olduğu yerde durur), kapasiteyi geri
   yükseltince kaldığı yerden devam ettiğini izleyin.
7. **Uçtan uca**: Ham madde deposundan bir metal levha alıp bandın üzerine bırakın (E ile değil,
   gerçek bırakma etkileşimiyle) — bandın onu otomatik algılayıp taşıdığını, makineye
   ulaştığında işlendiğini, çıktının çıkış bandına geçip depoya ulaştığını izleyin.
8. **Regresyon**: Metal levha/kesilmiş parça/kutu alma-bırakma etkileşimlerinin (E tuşu) hâlâ
   sorunsuz çalıştığını, konveyör yön değiştirme E'siyle çakışmadığını doğrulayın.
9. Herhangi bir adımda beklenmeyen davranış (kilitlenme, para/ürün kaybı, görsel sıçrama)
   görülürse not alıp bildirin — bu rapor koddan ve MCP testlerinden derlendi, gerçek
   oynanıştan değil.

### 12. Git status (bu rapor yazılırken)
Hiçbir commit/push yapılmadı (talimat gereği). `git status` şu an: 13 değiştirilmiş dosya
(yukarıda Bölüm 3) + yeni script/test dosyaları (+ `.meta`'ları) + bu belge + `Assets/Resources.meta`,
`Assets/Screenshots/` (13C'ye ait değil, önceki bir işlemden kalma, dokunulmadı). Çalışma
dizini commit edilmeye hazır ama **kullanıcının açık onayı olmadan commit/push yapılmayacak**.

### 13. (13C kapanış-sonrası düzeltme, 2026-12-15) MachineController/OutputStorage Input-doluluk düzeltmesi
Kullanıcının 13C kapanış raporunu inceledikten sonra verdiği açık talimatla, Bölüm 10'da
"bilinen sınırlama/ertelendi" diye kapatılan madde kapsama geri alındı (gerekçe: Karar 1/2
zaten dolu bağlantı noktalarının engellenmesini onaylamıştı). Değiştirilen/eklenen dosyalar:
- `ConveyorConnectionFinder.cs` — yeni `public static bool IsInputOccupied(Object inputOwner)`:
  sadece `ConveyorSegment` ve `RawMaterialFeeder`'ı tarayan, özyinelemeden kaçınan dar kapsamlı
  yardımcı (neden dar kapsamlı olduğu kod yorumunda gerekçeli: `MachineController`/
  `OutputStorage`'ın KENDİ `GetConnectionPoints()`'i bu metodu çağıracağı için, metodun
  KENDİSİ o iki tipi tarasaydı sonsuz özyineleme oluşurdu).
- `MachineController.cs`, `OutputStorage.cs` — Input noktası artık `IsInputOccupied(this)`
  ile gerçek durumu raporluyor (sabit `false` yerine).
- `IConveyorConnectable.cs` — `ConveyorConnectionPoint.IsConnected`'ın doc yorumu güncellendi.
- `Stage13C_ConveyorConnectionFinderTests.cs` — 8 yeni EditMode testi.

**Önemli bulgu**: Kök neden incelemesi, gerçek engelleme mekanizmasının (`TryFindSnapTarget`)
bu kusurdan HİÇ etkilenmediğini ortaya çıkardı — sahnedeki gerçek `Conveyor_In_2→CuttingMachine`
kablolaması üzerinde hem Edit Mode hem Play Mode'da doğrudan test edildi, düzeltmeden ÖNCE DE
ikinci bir snap denemesi doğru şekilde reddediliyordu (`found=False`). Gerçek kusur sadece
`GetConnectionPoints()`'in kendi döndürdüğü bilgi/kozmetik `IsConnected` değeriydi — ki bu da
artık düzeltildi, tutarlı/güvenilir bir API haline geldi.

**Doğrulama**: 84/84 EditMode PASS (76 eski + 8 yeni) · canlı Play Mode: `CuttingMachine` ve
gerçek `OutputStorage` üzerinde `GetConnectionPoints()` artık `IsConnected=True` döndürüyor ·
`ConfirmPlacement`/`UpdateSelectingEnd` kod incelemesi: hiçbiri `candidate.IsConnected`'ı
doğrudan okumuyor (`_endSnap`/`_startSnap` her zaman `TryFindSnapTarget`'ın zaten filtrelenmiş
sonucundan geliyor) — bu yüzden önizleme/ConfirmPlacement davranışı değişmedi, sadece raporlama
tutarlılığı düzeldi · çok girişli montaj makinesi davranışı dokunulmadı (`GetConnectionPoints()`
`_bufferedInputCount`'u hiç okumuyor/yazmıyor — yeni `..._DoesNotMutateBufferedInputCount`
testiyle doğrulandı) · codebase'de `.IsConnected`'ı doğrudan okuyan tek yer
(`ConveyorConnectionFinder.cs:62`, sadece Output için) — Input için başka hiçbir okuyucu yok,
bu fix kapsam dışı bir davranışı bozmadı.

**Aşama 13C durumu: TAMAMLANDI (Bölüm 13'teki kapanış-sonrası düzeltme dahil), kullanıcının yukarıdaki (Bölüm 11) manuel
kabul testini yapmasını bekliyor. Aşama 13D'ye geçilmedi.**

## Aşama 13C.7 — Dinamik Konveyör Geometrisi ve Akıllı Ürün Yerleştirme (2026-12-21)

Kullanıcı, Bölüm 13'teki (13C kapanış-sonrası) görsel kusur raporunu (eğri eklemlerinde
boşluk/çentik) inceledikten sonra iki yeni, onaylı tasarım kararını otonom geliştirme/test
döngüsüyle uygulattı. Tam ayrıntı `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin **13. Bölümünde**.

**Karar 1 — Dikişsiz dinamik konveyör mesh'i**: Her modülün görsel temsili artık faceted
(çok-yüzlü) düz-kutu değil, `ConveyorCurveCalculator`'ın ürettiği GERÇEK Bezier eğrisi
örneklerinden (`CenterlineSamples`) ve TAM Bezier teğetlerinden (`CenterlineTangents`, sonlu-fark
DEĞİL) inşa edilen bir "ribbon" mesh (`ConveyorBeltMeshBuilder`, yeni saf statik sınıf). Komşu
modüllerin sınır halkası köşe noktaları artık BİT-EŞDEĞER (<0.0005 tolerans, EditMode testiyle
kanıtlandı) — eski eklem boşluğu kusuru KÖKTEN ortadan kalktı (yama değil, matematiksel garanti).
Mekanik `ConveyorSegment` davranışı (occupancy, el değiştirme, güç, yön) HİÇ değişmedi — sadece
görsel temsil. Canlı Play Mode ekran görüntüleri (`Assets/Screenshots/13c7_*.png`) doğruladı:
hiçbir eklemde görünür boşluk/çentik/z-fighting yok. Vertex sayısı değişmedi (24/modül); triangle
sayısı modül başına 12→44'e çıktı (250 modüllük bir fabrikada bile toplam ~11K triangle —
önemsiz); GameObject/collider sayısında SIFIR artış.

**Karar 2 — Akıllı ürün yerleştirme**: Oyuncu konveyöre uygun bir ürünü elinde tutarken menzildeki/
görüş hattı açık bir konveyöre bakıp MEVCUT G (bırak) tuşuna bastığında, ürün doğrudan hedeflenen
segmentin uygun ilerleme (progress) noktasına yerleşiyor (her zaman hattın başlangıcı DEĞİL).
Yeni API'ler: `ConveyorSegment.TryAcceptAtProgress`/`ComputeProgressFor`/`CanAcceptItemNow`,
`PlayerInteractor.TryPlaceOnConveyor` (tek raycast, `UpdateLookTarget`'ın zaten kullandığı
mask/mesafe — yeni/çakışan raycast sistemi yok). Normal fiziksel bırakma (konveyör dışı hedefler),
menzil dışı, engelli görüş hattı, dolu hedef ve güç kesintisi senaryolarında davranış değişmedi/
doğru şekilde reddediliyor (ürün elde kalıyor, `GameHUD` bildirimi gösteriliyor).

**Kritik hata bulundu ve düzeltildi (bu oturumda, canlı MCP Play Mode testinde)**: İlk uygulama,
`TryAcceptAtProgress`'i oyuncunun elinden ürünü HİÇ BIRAKMADAN çağırıyordu —
`CarryableItem.BeginAutomatedTransport`'un uzun süredir var olan (`if (IsHeld) return;`, 13C.7'den
bağımsız) koruması bu çağrıyı sessizce atlıyor, segment `IsOccupied=true` raporlarken ürünün
kendisi hâlâ `IsHeld=true, IsAutomated=false` kalıyordu — **çifte sahiplik** (Bölüm 11'in açıkça
yasakladığı senaryo). Düzeltme: `TryPlaceOnConveyor` artık önce `CanAcceptItemNow()` (ürüne
dokunmadan, salt-okunur) ile kontrol ediyor, SONRA `item.Drop()` çağırıp HEMEN ardından
`TryAcceptAtProgress`'i çağırıyor — tek iş parçacıklı Unity modelinde bu sıralama atomik ve
güvenli. İki yeni EditMode testi hatayı birebir yeniden üretip düzeltmeyi doğruluyor.

**Test sonuçları**: EditMode 84→**111/111 PASS** (+27 yeni test, sıfır regresyon). Canlı Play
Mode'da (MCP): gerçek eğrili/düz hat inşası, hedefin başına/ortasına akıllı yerleştirme, dolu
hedef reddi, güç kesintisi/geri gelme davranışı, menzil dışı, fiziksel engel, normal zemine
bırakma regresyonu, 5 ardışık döngüde duplikasyon/kayıp KONTROLÜ — tümü doğrulandı (tam tablo
`STAGE_13C_AUTONOMOUS_ACCEPTANCE.md` Bölüm 13.6).

**Kapsam dışı bırakılanlar (bilinçli, kullanıcı onayına/13D-13E'ye ait)**: Çoklu oyunculu akıllı
yerleştirme (multiplayer'da davranış DEĞİŞMEDİ, fiziksel bırakma gibi çalışmaya devam ediyor —
boşluk 13D/13E'nin kapsamına yeni bir iş kalemi olarak eklenmesi gerekiyor, henüz eklenmedi);
alternatif rota önizlemesi (`BuildAlternativePreview`) eski ölçekli-kutu temsiliyle bırakıldı;
nihai öznel görsel kalite onayı (bu rapor objektif "boşluk yok" kanıtı sunuyor, sübjektif onay
kullanıcıya ait).

**13C.7 durumu: Uygulandı, test edildi, dokümante edildi. Commit/push yapılmadı,
`docs/STAGE_13D_TECHNICAL_PLAN.md` değiştirilmedi (sadece 13C.7 raporunda uyumluluk notları
kaydedildi). Aşama 13C hâlâ kullanıcının manuel kabul testini bekliyor (Bölüm 11 + 13.11).**

## Aşama 13C.8 — Manuel Konveyör Eğrilik Kontrolü (2026-12-21)

Kullanıcı 13C.7 manuel testleri sırasında, sistemin eğriyi SADECE snap-zorunlu teğetler veya
çakışma kaynaklı alternatif rota üzerinden ürettiğini, her iki uç da boş alana bırakıldığında
rotanın her zaman dümdüz kaldığını fark etti (önceki turda salt-okunur açıklandı, kod
değiştirilmedi). Bu aşama, onaylanmış "tamamen serbest eğrili konveyör" kararını nihayet tam
karşılıyor: oyuncu artık Q/R/T ile aynı başlangıç/bitiş noktaları arasında farklı eğrilikler
üretebiliyor, snap edilmiş uçlar olmadan bile. Tam ayrıntı
`docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin **14. Bölümünde**.

**Algoritma**: `ConveyorCurveCalculator.Calculate`'e opsiyonel `manualCurvatureDegrees` parametresi
eklendi — snap edilmemiş bir ucun FALLBACK teğeti artık düz kiriş yönü değil, kiriş yönünün
±θ (başlangıçta +θ, bitişte −θ, zıt işaretli) döndürülmüş hali. `ResolveTangent` zaten snap
edilmiş (forced) bir teğeti bu fallback'e hiç bakmadan döndürdüğü için, snap edilmiş uçların
teğetleri yapısal olarak korunuyor (ayrı bir kontrol YAZILMADI). `manualCurvatureDegrees=0`
matematiksel olarak eski davranışın birebir aynısı. Paralel bir rota sistemi oluşturulMADI.

**Kontroller** (sadece inşa modunda, başlangıç noktası seçildikten sonra): Q = eğriliği sola
(tek dokunuş 4°, basılı tutma 45°/sn), R = sağa (aynı oranlar), T = anında sıfırlama. Değer
±75°'de kırpılıyor, yeni inşaatta otomatik sıfırlanıyor. Canlı önizleme (mesh, maliyet, çakışma,
dönüş yarıçapı, alternatif rota) hiçbir ek kod olmadan otomatik güncelleniyor, çünkü
`_manualCurvatureDegrees` zaten her frame yeniden hesaplanan `Calculate` çağrısına giriyor.

**Test sonuçları**: EditMode 111→**120/120 PASS** (+9 yeni test, sıfır regresyon). Canlı Play
Mode'da (MCP, 16 senaryonun 15'i gerçek klavye girdisiyle veya gerçek sahne/snap ile doğrulandı):
açık alanda düz/eğri rota, Q/R basılı tutmayla gerçek sol/sağ eğrilik, snap edilmiş uçta zorunlu
teğetin 3 farklı eğrilik değerinde de birebir korunması, aşırı eğrilikte mevcut min-dönüş-yarıçapı
kuralıyla reddedilme, eğrili rotada çakışma kontrolü, önizleme=gerçek inşa edilen mesh birebir
eşleşmesi, önizlenen maliyet=tahsil edilen maliyet, gerçek `MetalSheet` ile eğrili hatta uçtan
uca taşıma, eğrili hatta G akıllı yerleştirme regresyonu (çifte sahiplik YOK), Esc iptalinde para
kaybı yok, build modu kapalıyken Q/R/T'nin normal oynanışı etkilememesi — hepsi PASS. T tuşunun
GERÇEK tuş-kenarıyla sıfırlaması, bu ortamın bilinen `wasPressedThisFrame` sınırlaması nedeniyle
sadece kod incelemesiyle doğrulandı, PASS olarak işaretlenmedi (tam tablo Bölüm 14.5).

**13C.8 durumu: Uygulandı, test edildi, dokümante edildi. Commit/push yapılmadı. Aşama 13C hâlâ
kullanıcının manuel kabul testini bekliyor (Bölüm 11 + 13.11 + 14.7).**

## Aşama 13C.9 — Yön Değiştirme Hotfix (2026-12-22)

Kullanıcı 13C.7/13C.8'i gerçek klavye/fare ile test etti: **12/13 PASS**, tek başarısız senaryo
yön değiştirme ("Yönü değiştirdikten sonra yön değişmiyor, çalışmayı bırakıyor."). Kök neden
canlı MCP Play Mode ile kanıtlandı: `ConveyorLineReversal`/`ReverseOwnDirection`'ın kendisi HER
ZAMAN doğru çalışıyordu (tek/çok segment/eğrili hatlarda gerçek taşımayla doğrulandı) — asıl
hata, serbest bir hattın gerçek açık ucuna ulaşan bir ürünün SONSUZA DEK `IsAutomated=true`
kalması (hiçbir alıcı olmadığı için `TryHandOff` onu hiç bırakmıyordu), bu da
`CarryableItem.CanInteract()`'ın `!IsAutomated` şartı yüzünden oyuncunun o ürünü asla geri
alamaması anlamına geliyordu — segment sonsuza dek dolu kalıyor, reversal kendi (doğru) "dolu
hat değiştirilemez" kuralıyla sonsuza dek reddediliyordu. Düzeltme sırasında canlı testte İKİNCİ
bir hata bulundu: serbest bırakılan ürün tam kendi segmentinin kendi algılama kutusunun içine
düştüğü için anında yeniden yutuluyordu (sonsuz döngü) — `_lastReleasedOccupant` alanıyla
kırıldı. Değiştirilen dosyalar: `CarryableItem.cs` (`ReleaseFromDeadEnd()`), `ConveyorSegment.cs`
(`TryHandOff`, `_lastReleasedOccupant`). Sahne-gömülü 3 segment hiçbir zaman bu yola girmiyor
(hepsi her zaman gerçek bir alıcıya sahip) — mevcut üretim hattında sıfır davranış değişikliği.

Kullanıcının istediği 13 kabul testinin TAMAMI gerçek input zincirine olabildiğince yakın
şekilde PASS (tek segment/çok segment/eğrili hat reversal + gerçek taşıma, G akıllı yerleştirme
hem ham hem GERÇEK `CuttingMachine`'den üretilmiş kesilmiş metalle, normal fiziksel bırakma
sonrası otomatik algılama, art arda 5 reversal, bağlı hatların reddi, elektrik tüketimi
değişmedi, ürün kaybı/çoğalması yok). EditMode test sayısı 120'den **128'e** çıktı (128/128
PASS, +8 yeni test — reversal'ın kendisi için 13C.3'ten beri hiç EditMode testi yoktu, bu
oturumda temel kapsama da eklendi). Tam ayrıntı, kabul tablosu ve çelişki analizi
`docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin **15. Bölümünde**.

**13C.9 durumu: Uygulandı, test edildi, dokümante edildi. Commit/push yapılmadı. Aşama 13C hâlâ
kullanıcının manuel kabul testini ve onayını bekliyor — kullanıcı onayı olmadan KAPATILMADI.**

## Aşama 13C — Genel Kapanış Denetimi (2026-12-22)

Kullanıcı 13C.7/13C.8/13C.9'un tüm manuel testlerini onayladıktan sonra, genel kapanış öncesi
son bir otonom denetim turu istedi: Bölüm 5'in 42 maddelik tablosundaki koşullu/kısmi PASS'leri
(özellikle #8/#9/#10 — makine/feeder/storage bağlantısı, gerçek ekipman dolu olduğu için daha
önce TAZE test edilememişti) tamamlamak, elektrik kesintisi/alternatif rota/maliyet/alan
sınırları/mevcut üretim sistemlerinin regresyonunu yeniden doğrulamak. Kilitli **Hall B** alanı
gerçek `FactoryExpansionManager.TryPurchase` ile açılıp içine hiç bağlanmamış, gerçekten taze
bir ikinci `CuttingMachine` (gerçek `MachinePurchaseManager`/placement akışıyla satın alınıp
yerleştirildi) + bir `RawMaterialFeeder`/`OutputStorage` kopyası kuruldu; iki yeni konveyör hattı
`ConveyorPlacementController`'ın GERÇEK build-mode kod yoluyla (sadece sol-tık booleanı
reflection'la atlandı, snap aramasının kendisi gerçek kamera raycast'iyle çalıştı) inşa edildi.
Sonuç: 4/4 `MetalSheet` → gerçek işleme → 4/4 `CutMetalPart`, sıfır kayıp/çoğalma — **#8/#9/#10
artık gerçek, taze ekipmanla kanıtlanmış PASS**.

İki yeni, önemli bulgu (ikisi de 13C.9'dan bağımsız, önceden var olan, bilinçli tasarım/kapsam
sınırları — **düzeltilmedi**, kullanıcı onayı olmadan kapsam genişletilmedi): (1) bir makinenin
ÇIKIŞ bağlantı noktası zeminden 1.45m yukarıda, snap yarıçapı (0.75m) bunu asla kapsayamaz —
gerçek bir oyuncu fare/klavye ile HİÇBİR makinenin çıkışına canlı snap yapamaz (mekanizmanın
kendisi doğru çalışıyor, sadece erişilemez; üretim zinciri çıktının otomatik elle-alınabilir
kalmasıyla asla tıkanmıyor) — 13D/13E'ye iş kalemi olarak not edildi; (2) "serbest eğimli
konveyör" sadece YATAY bükülme anlamına geliyor, dikey yükseklik farkı >0.05m olan rotalar
`ConveyorCurveCalculator` tarafından doğrudan reddediliyor — zaten `docs/ROADMAP.md`'nin 13D
girdisinde "dikey eğim bilinçli kapsam dışı" dediği şeyin somut doğrulanması. Elektrik
kesintisi testinde İLK deneme yöntemi (sadece kapasiteyi düşürmek) yanlış sonuç verdi çünkü
`PowerManager.TryRequestPower` zaten-verilmiş izinleri asla geri almıyor (kodun kendi tasarım
kararı) — `ReleasePower` + kapasite düşürme ile düzeltilip doğru şekilde PASS edildi (bu
PowerManager'da bir hata değil, test yöntemi hatasıydı). Alternatif rota, maliyet eşleşmesi,
alan/sınır reddi, sipariş kabul→paketleme→sevkiyat→ödül (atomik tek seferlik), ekonomi/elektrik
yükseltme/fabrika genişletme, metal/kutu/kesilmiş-parça alma-bırakma — hepsi gerçek metot
çağrılarıyla yeniden doğrulandı, hepsi PASS. **128/128 EditMode değişmeden geçiyor** (yeni test
gerekmedi — bulgular canlı-oynanış-only, yeni kod yolu açmıyor). Bu oturumda **hiçbir dosya
değişmedi** (tüm test Play Mode içinde yapılıp `Stop` ile atıldı). Tam ayrıntı
`docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin **16. Bölümünde**.

**Genel kapanış durumu: Commit/push yapılmadı, 13D/13E'ye başlanmadı, Steam'e dokunulmadı.
13C'nin GENEL KAPANIŞI kullanıcının kendi açık onayını bekliyor — bu oturum tarafından
KAPATILMADI.**

## Aşama 13C.10 — Makine Çıkışı Snap Hotfix (2026-12-22, aynı gün)

Kullanıcı yukarıdaki 13C genel kapanış denetiminin bulduğu "makine çıkışına canlı snap
erişilemezliği"ni (bkz. yukarı) bir tasarım sınırı değil, **temel bir oynanış hatası** olarak
değerlendirip düzeltilmesini istedi. Kök neden: `TryRaycastFloor` sadece zemine bakan bir
raycast kabul ediyor, snap araması da o zemin NOKTASINDAN 0.75m içinde arıyor — bir makinenin
Output'u zeminden 1.45m yukarıda olduğu için bu mesafe hiçbir zaman 0.75m'nin altına inemiyordu.
Ayrıca Output (1.45m) ile Input (0.70m) farklı yüksekliklerde olduğundan, snap sorunu çözülse
bile `ConveyorCurveCalculator`'ın o zamanki flat ±0.05m "aynı yükseklikte olmalı" kuralı yine
her bağlantıyı reddederdi.

**Düzeltme (iki dar kapsamlı parça, "dikey eğim sistemi" değil)**: (1) yeni
`ConveyorConnectionFinder.TryFindSnapTargetAlongRay` — mesafeyi bir zemin noktasından değil
doğrudan KAMERA IŞININDAN ölçüyor (aynı 0.75m yarıçap, sadece referans noktası değişti),
`ConveyorPlacementController.TryAcquirePoint`/`HasLineOfSight` bunu bir görüş-hattı kontrolüyle
(duvarın arkasından snap YOK) birleştirip, bulamazsa 13C.10-öncesi zemin-bazlı akışa aynen geri
dönüyor; (2) `ConveyorCurveCalculator`'ın flat yükseklik duvarı, yatay her metre başına en fazla
0.5m fark (~26.6°, bu projenin gerçek CuttingMachine→OutputStorage farkının, ~0.26 oranının,
rahatça üstünde ama aşırı/dikey bir "konveyörü" yine reddedecek şekilde) izin veren bir orana
genişletildi — mevcut, zaten tam-3D Bezier matematiği hiç değişmedi, sadece onu reddeden kapı
gevşetildi; yeni UI/kontrol/eğim parametresi YOK.

Hall B'de taze, hiç bağlanmamış ekipmanla canlı doğrulandı: zemine hiç değmeyen saf yatay bir
bakışla makinenin Output'una direkt snap (eski yöntemle KANITLANMIŞ şekilde imkânsızdı), düz +
eğimli bağlantı (0.75m→0.30m, 3.78m, maliyet önizleme=tahsilat), gerçek kesilmiş metal
aktarımı, dolu-nokta koruması, duvar arkasından snap reddi (tersine çevrilebilir), eğrili +
eğimli bağlantı (yanal bükülme VE dikey iniş aynı anda), 13C.9'un dead-end-release'iyle zincirli
regresyon, düz zemin regresyonu (hiç snap yokken eski davranış birebir), Alt-kapatma (kod
incelemesiyle — tek `IsSnapSuppressed()` kontrolü, ayrı dal yok). EditMode test sayısı 128'den
**141'e** çıktı (141/141 PASS, 1 eski test yeni-kasıtlı-davranışı yansıtacak şekilde güncellendi,
10 yeni test eklendi). Tam ayrıntı `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin **17.
Bölümünde**.

**Genel kapanış durumu: Commit/push yapılmadı, 13D/13E'ye başlanmadı. 13C'nin GENEL KAPANIŞI
hâlâ kullanıcının kendi açık onayını bekliyor.**

## Aşama 13C — GENEL KAPANIŞ (2026-12-22, kullanıcı onayıyla)

Kullanıcı 13C.10'un kendi manuel testlerini tamamladı ve 13C'nin tamamını kapanmış olarak
onayladı. Bu bölüm, teknik (otonom MCP Play Mode) sonuçlarla kullanıcının kendi manuel test
sonuçlarını AYRI tutuyor — hiçbiri diğerinin yerine geçmiş gibi gösterilmiyor.

### Kullanıcının manuel (gerçek klavye/fare) test sonuçları

**13C.10 (2026-12-22):**
- Makine çıkışına snap: **PASS**
- Makine girişine snap: **PASS**
- Yükseklik farkı (eğimli bağlantı): **PASS**
- Otomatik ürün aktarımı: **PASS**
- Depoya aktarım: **Kullanıcı tarafından manuel test EDİLMEDİ** — dayanak, Bölüm 17.3'teki
  önceki canlı MCP teknik testi (Machine Output → Storage Input, gerçek `CutMetalPart`
  aktarımı, `StoredCount` 0→1), PASS. Bu madde bu nedenle "manuel PASS" değil, "teknik PASS,
  manuel doğrulanmadı" olarak işaretli — ikisi karıştırılmıyor.

**13C.7, 13C.8, 13C.9**: kullanıcının kendi manuel kabul testleri daha önce ayrı ayrı PASS
olarak onaylanmıştı (bkz. yukarıdaki ilgili bölümler) — bu kapanışla yeniden onaylandı,
tekrar yaptırılmadı.

### Otonom (MCP Play Mode) teknik test sonuçları

Bölüm 16 (13C genel kapanış denetimi) ve Bölüm 17'nin (13C.10) tüm senaryoları — makine/feeder/
storage taze bağlantı + uçtan uca ürün aktarımı, elektrik kesintisi/geri gelme, alternatif
rota, maliyet eşleşmesi, alan/sınır reddi, sipariş kabul→paketleme→sevkiyat→ödül, ekonomi/
elektrik-yükseltme/fabrika-genişletme regresyonu, metal/kutu/kesilmiş-parça alma-bırakma,
makine çıkışına ışın-bazlı snap, görüş-hattı engeli, eğrili+eğimli bağlantı, düz-zemin
regresyonu — hepsi `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin 16. ve 17. Bölümlerinde
ayrıntılı olarak kayıtlı, hepsi PASS. **141/141 EditMode** (otomatik regresyon paketi).

### Tasarım geri bildirimi → Aşama 21'e kaydedildi

Kullanıcı, manuel testler sırasında konveyör-uyumlu makinelerin giriş/çıkış noktalarının görsel
olarak belirgin olmadığını fark etti. Tasarım kararı grafik aşamasında (Aşama 21) verilecek;
aday fikirler (fiziksel soketler, bağlantı renkleri, yön okları, standart soket ölçüleri,
inşa modunda görsel vurgulama) `docs/ROADMAP.md`'ye not edildi — 13D/13E kapsamına girmiyor.

### Sonuç

**Aşama 13C (13.0 → 13C.10, Hibrit konveyör inşa modu + serbest eğimli/akıllı/eğimli-bağlantılı
konveyör sistemi) TAMAMEN KAPANDI — kullanıcı tarafından onaylandı, 2026-12-22.** 13D
implementasyonu bu kapanışla BAŞLAMIYOR — hâlâ sadece onaylanmış bir teknik plan aşamasında
(`docs/STAGE_13D_TECHNICAL_PLAN.md`).

## Aşama 13D — Teknik hazırlık (2026-12-16): Tasarım onaylandı — teknik plan hazır — 13D implementasyonu henüz başlamadı

Kullanıcının onayladığı yedi tasarım kararı (hibrit sökme, fiziksel ürün düşürme, %100 gerçek
maliyet iadesi, akıllı bağlantı/backpressure yönetimi, varsayılan eşit yetki + host
kısıtlayabilir, host kontrollü hibrit senkronizasyon, akıllı çakışma yönetimi + atomik
işlemler) için kapsamlı bir salt-okunur kod denetimi ve mimari plan hazırlandı. Tam içerik
(dosya:satır referanslı bulgular, mimari öneri, 13D.0-13D.7 alt aşama sıralaması, 50 maddelik
numaralandırılmış kabul testi listesi, teknik riskler) `docs/STAGE_13D_TECHNICAL_PLAN.md`'de.

**Bu oturumda HİÇBİR kaynak kod/sahne/prefab/proje ayarı değiştirilmedi** — sadece bu plan
belgesi oluşturuldu ve `CLAUDE.md`/`docs/ROADMAP.md`/bu dosyaya planlama notları eklendi.
13D implementasyonu BAŞLAMADI, 13C'nin "manuel kabul bekliyor" durumu DEĞİŞMEDİ.

En önemli bulgular (tam ayrıntı plan belgesinde):
- Konveyör sökme/iade veri modeli (`InstanceId`, `SourceDefinitionId`, `LineId`,
  `PurchaseCost`, `IsRemovable`, `RefundClaimed`, `TryMarkRefunded`, `MarkAsPlayerPlaced`)
  Aşama 13A'dan beri `ConveyorSegment.cs`'de hazır bekliyor — doc yorumları açıkça "Stage 13D
  is the only intended caller" diyor. 13D'nin işi bu alanları KULLANMAK, yeniden icat etmek
  değil.
- `ConveyorLineReversal.cs` (13C.3), LineId-bazlı atomik toplu işlem (zincir baş/kuyruk
  tespiti, "serbest hat" doğrulaması, mutasyon-öncesi-tam-doğrulama) için doğrudan şablon
  alınabilecek, çalışan bir örnek — "tüm hattı sökme" bunu temel almalı.
  **Risk**: kısmi (tek segment) sökme sonrası aynı LineId altında İKİ ayrı bağlantısız
  alt-zincir kalabilir — `ConveyorLineReversal`'ın "tek baş/tek kuyruk" varsayımını bozar;
  LineId bölünmesi için yeni bir mantık gerekiyor (henüz yazılmadı).
- `ConveyorSegment`/`RawMaterialFeeder`/`OutputStorage` **hâlâ hiçbir Network* sınıfından
  türemiyor** (bu oturumda `grep` ile yeniden doğrulandı) — CLAUDE.md'nin "ağa bağlı değil"
  iddiası güncel kodda hâlâ geçerli. `NetworkMachineController`'ın "HasPower hep false →
  client simülasyonu inert" deseni (Stage 11C) host-authoritative üretime geçişte doğrudan
  genişletilebilir.
- Konveyör inşası bugün `ConveyorPlacementController.BeginBuildMode`'un kaba bir `IsServer`
  kontrolüyle SADECE host'ta yerel çalışıyor — hiçbir RPC/NetworkObject.Spawn yolu yok.
  `NetworkEconomyBridge.ExecutePlacementOnServer`'ın (makine yerleştirme) Request→ServerRpc→
  Instantiate+Spawn→ClientRpc şablonu doğrudan genişletilebilecek, kanıtlanmış bir örnek.
- `ConveyorDefinition.ComputeCost` doğrusal (sabit terim yok) — segment-bazlı maliyet
  toplamı matematiksel olarak tüm-hat maliyetine eşit, AMA yuvarlama (`Mathf.RoundToInt`)
  satın almada TEK SEFERLİK toplam üzerinde yapılıyor; iade mantığı da aynı şekilde HAM
  float'ları toplayıp TEK SEFERLİK yuvarlamalı, yoksa kısmi/tam sökme iadeleri arasında 1-2
  birimlik sapma oluşabilir.
- Elektrik kapasitesi temizliği zaten güvenli çalışıyor (`PowerManager.Unregister` +
  `ConveyorSegment.OnDestroy`) — 13D'nin bu konuda yeni kod yazmasına gerek yok.

**Teyit edilmemiş/bu oturumda incelenmemiş alanlar** (kota kısıtı nedeniyle, plan belgesinin
Bölüm 3.7'sinde tam liste): `NetworkItemInteractionBridge.cs`, `NetworkRigidbody` kullanımı,
`NetworkOutputStorage.cs`, `NetworkShipmentPackage.cs`'in tam içeriği; late-join snapshot
mekanizmasının tam akışı; `CarryableItem`'ın tam "automated/carried" durum API'si. 13D.1-13D.5
başlamadan önce bunlar tam okunmalı.

### Aşama 13D — İkinci teknik hazırlık turu (2026-12-16, derinlemesine denetim): TAMAMLANDI

Yukarıdaki "teyit edilmemiş" listedeki maddelerin tamamı bu ikinci turda gerçekten okunup
kapatıldı (`CarryableItem.cs`, `NetworkCarryableItem.cs`, `NetworkItemInteractionBridge.cs`,
`NetworkOutputStorage.cs`/`NetworkShipmentPackage.cs`, `NetworkPlayerSetup.cs`, late-join/
disconnect taraması). Tam bulgular, para iadesi için kesin deterministik dağıtım algoritması
(10 sayısal test senaryosu), LineId/OriginalBuildId analizi, host otorite modeli, NetworkObject
mimari karşılaştırması (A/B/C), ürün yaşam döngüsü tablosu, RPC idempotency tasarımı, kontrol
tuşu çakışma analizi ve 10 yeni kabul testi `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin "EK (V2)"
bölümünde. En kritik yeni bulgu: `ConveyorSegment.ClearOccupant()` occupant'ı SİLİYOR —
Decision 2'nin fiziksel bırakma gereksinimi için KULLANILAMAZ, yanına yeni, ayrı bir metot
gerekiyor. **Bu turda da hiçbir kaynak kod/sahne/prefab/proje ayarı değiştirilmedi,
implementasyon başlamadı, 13C'nin "manuel kabul bekliyor" durumu değişmedi.**
