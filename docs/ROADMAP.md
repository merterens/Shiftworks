# Shiftworks — 28 Aşamalık Yol Haritası

Bu belge genel yöndür; her aşama başlamadan önce ayrıntılı kapsam ayrıca konuşulur. Her aşama
tamamlandığında `docs/PROJECT_STATUS.md` güncellenmelidir.

**(Aralık 2026)** Bu belge 20 aşamadan 28 aşamaya yeniden yapılandırıldı — kullanıcının
stratejik kararıyla: *"Oyun mekanikleri, içerik, grafikler, ses ve kullanıcı deneyimi
tamamlanmadan kapsamlı Steam testi veya halka açık tanıtım yapılmayacak."* Steam'in ağır
kısımları (lobi, arkadaş daveti, 4-8 oyunculu testler, bağlantı kararlılığı) son aşamalara
ertelendi; **hiçbir eski özellik kaybedilmedi** — tam eşleme aşağıdaki "Notlar" bölümünde.

| # | Aşama | Durum |
|---|---|---|
| 1 | FPS karakter ve atölye prototipi | ✅ Tamamlandı |
| 2 | Eşya alma, taşıma ve fizik | ✅ Tamamlandı |
| 3 | İlk üretim makinesi (kesim) | ✅ Tamamlandı |
| 4 | Konveyör bantları ve otomatik üretim hattı | ✅ Tamamlandı |
| 5 | Sipariş, ekonomi, paketleme ve teslimat | ✅ Tamamlandı |
| 6 | Makine satın alma ve yerleştirme | ✅ Tamamlandı |
| 7 | Fabrika genişletme — hazır üretim alanı satın alma ("Üretim Alanı B") | 🛠️ Geliştirildi — kullanıcı testleri bekleniyor |
| 8 | Elektrik kapasitesi, makine güç tüketimi ve üretim verimliliği | ✅ Tamamlandı (18/18 kullanıcı testi) |
| 9 | Yeni ürünler, makineler ve çok aşamalı üretim (montaj makinesi, AssembledComponent) | ✅ Tamamlandı (22/22 kullanıcı testi) |
| 10 | Kayıt / yükleme sistemi (save/load) | 🛠️ Geliştirildi — kullanıcı testleri bekleniyor (bkz. Notlar — "30/30" iddiası doğrulanamadı) |
| 11 | Gerçek host-authoritative 2 oyunculu multiplayer co-op (Netcode/RPC entegrasyonu) | ✅ **Tamamlandı** — 11A/11B/11C tümü kullanıcı tarafından test edildi ve onaylandı (11C'nin son turu 10/10, paketleme/sevkiyat 9/9) |
| 12 | **Temel Steam entegrasyonu** (Steamworks SDK, Steam transport, Host/Client bağlantı altyapısı — mevcut yerel/LAN sistemi yedek olarak korunur) | 🛠️ Kısmen geliştirildi (12A/Adım 1) — kapsam netleştirilmeyi bekliyor, **lobi/davet/4-8 oyuncu/kararlılık Aşama 25-26'ya ertelendi** |
| 13 | Hibrit konveyör inşa modu (onaylı tasarım — otomatik güzergâh, %100 iade, host-authoritative) + **13D**: sökme/iade + multiplayer host-authoritative üretim | ✅ **13C TAMAMEN KAPANDI (2026-12-22, kullanıcı onayı ile)** — 13.0-13C.10 kod+test tamamlandı (141/141 EditMode), 13A-13C.10'un TÜMÜ kullanıcı tarafından manuel test edilip onaylandı. Serbest açılı/yarıçaplı eğimli konveyör, akıllı snap bağlantıları (makine çıkışı dahil, 13C.10), otomatik+manuel yön, uzunluğa bağlı elektrik, çakışma/alan/bakiye doğrulaması + deterministik alternatif rota önerisi, sınırlı/oranlı yükseklik toleransı. Ayrıntılı kabul tablosu, teknik (otonom MCP) ve manuel (kullanıcı) test sonuçları ayrı ayrı `docs/PROJECT_STATUS.md`'deki "Aşama 13C — NİHAİ RAPOR" ve "Aşama 13C — GENEL KAPANIŞ" bölümlerinde. **13D.0-13D.4 TAMAMLANDI (2026-12-22)** — sökme/iade (tek-oyunculu + dolu hat), multiplayer
inşa/sökme/yön-değiştirme (host doğrulaması, idempotency, oyuncu yetkileri) VE host-authoritative
üretim simülasyonu (ürün sahipliği tek-otoriteli hale geldi, G-tuşu akıllı yerleştirme
multiplayer'da düzeltildi, **çok oyunculu dolu-hat sökme engeli KALDIRILDI**) implementasyonu
+ MCP-first otonom testlerle doğrulandı (bkz. `docs/STAGE_13D_TECHNICAL_PLAN.md` EK-16/17/18/19).
**13D.5 (client görsel senkronizasyonu + late-join anlık görüntüsü) TAMAMLANDI (2026-12-22)** —
`ReversalVersion` parite hatası düzeltildi (late-join'de/çift-hızlı-yön-değiştirmede yanlış
çevirme riski), sahne-gömülü başlangıç segmenti sökümü + dinamik-olmayan sahiplerin bağlantısı
artık yeni bir hedefli `LateJoinSnapshot` ile geç katılan her client'a da ulaşıyor (bkz.
`docs/STAGE_13D_TECHNICAL_PLAN.md` EK-20). **13D.6 (atomik işlemler ve bağlantı güvenliği)
TAMAMLANDI (2026-12-22)** — eşzamanlı işlem denetimi (NGO'nun tek-thread'li ServerRpc sırası
çoğu "eşzamanlı" tehlikeyi zaten güvenli kılıyor), sökme sırasında yön değiştirme/ürün
yerleştirme ile sahne-gömülü segmentlerin çifte sökülmesine karşı İKİ GERÇEK boşluk bulunup
düzeltildi (`ConveyorSegment.IsClaimedForRemoval`), disconnect'te idempotency önbelleği/yetki
temizliği, build-rollback, client-taraflı host-kopması bildirimi eklendi (gerçek host migration
bilinçli olarak kapsam dışı bırakıldı — bkz. `docs/STAGE_13D_TECHNICAL_PLAN.md` EK-21).
**13D.7 (genel entegrasyon ve teknik kapanış denetimi) TAMAMLANDI (2026-12-22)** — build-rollback
zinciri üç katmana genişletilip GERÇEK bir kontrollü hata enjeksiyonuyla canlı doğrulandı
(para iadesi + segment/network-object temizliği), idempotency önbelleğinin tek-client kapasite
sınırı canlı+otomatik test edildi, yetki-bypass-via-reconnect yapısal sınırı dürüstçe belgelendi
(düzeltilmedi, bilinçli kapsam kararı), tek-oyunculu genel regresyonun TAMAMI (inşa türleri,
bağlantılar, akıllı yerleştirme, otomatik üretim, elektrik kesintisi/toparlanma, backpressure,
yön değiştirme, sökme türleri, iade, ekonomi/sipariş/genişletme) canlı MCP Play Mode ile yeniden
doğrulandı. Genuine iki-client multiplayer wire-testi bu turda da teknik engel nedeniyle
YAPILAMADI (headless/otomasyon mekanizması yok, `com.unity.multiplayer.playmode` kurulu değil) —
host-only yeniden doğrulamayla sınırlı kaldı, dürüstçe raporlandı. Performans 6/56/106/206
segmentte Editör içinde ölçüldü (~2.0-2.7ms/frame), temiz sinyal için standalone build'in
gerekliliği not edildi. EditMode 202'den **205'e** çıktı (205/205 PASS). Commit/push YAPILMADI.
Ayrıntı `docs/STAGE_13D_TECHNICAL_PLAN.md` EK-22'de. **13D (13.0 → 13D.7) ARTIK TEKNİK OLARAK
KAPALI** — Splitter/Merger/dikey eğim (genel mekanik)/forklift hâlâ bilinçli kapsam dışı;
makine giriş/çıkış soketlerinin görsel belirginliği Aşama 21'e not edildi (yukarı bakın);
genuine iki-client multiplayer testi kullanıcının kendi yapacağı bir manuel adım olarak
`docs/DEFERRED_MANUAL_TESTS.md`'de kalıyor |
| 14 | Forklift ve palet lojistiği (araçla taşıma, toplu nakliye) | Planlandı |
| 15 | Gece-gündüz döngüsü ve vardiya sistemi | Planlandı |
| 16 | Uyuma ve sabaha geçme (zaman atlama, enerji/yorgunluk) | Planlandı |
| 17 | Makine eskimesi, arızalar, bakım ve tamir mekanikleri | Planlandı |
| 18 | Fabrika güvenliği, kapı kilitleme ve hırsızlık | Planlandı |
| 19 | Makine yükseltmeleri (hız/kalite/kapasite seviyeleri) | Planlandı |
| 20 | Oynanış derinliği ve içerik zenginleştirme | Planlandı |
| 21 | 3D modeller, grafikler ve animasyonlar | Planlandı |
| 22 | Ses efektleri ve atmosfer | Planlandı |
| 23 | Arayüz, menüler ve kullanıcı deneyimi | Planlandı |
| 24 | Oyun dengesi ve optimizasyon | Planlandı |
| 25 | Steam lobileri ve arkadaş daveti | Planlandı (ertelendi — bkz. stratejik karar) |
| 26 | 1–8 oyunculu testler ve bağlantı kararlılığı | Planlandı (ertelendi — bkz. stratejik karar) |
| 27 | Kapalı beta ve son hata düzeltmeleri | Planlandı |
| 28 | Steam yayın hazırlıkları | Planlandı |

### Aşama 21 için kullanıcı geri bildirimi (2026-12-22, 13C genel kapanışı sırasında kaydedildi)

Kullanıcı 13C.10'un manuel testleri sırasında, makine çıkışına canlı snap artık mümkün olsa
da konveyör-uyumlu makinelerin giriş/çıkış noktalarının **görsel olarak belirgin olmadığını**
belirtti — oyuncu şu an bir makinenin hangi yüzünün/noktasının bağlantı için kullanılacağını
sahne geometrisinden tahmin etmek zorunda. Tasarım kararı **Aşama 21'de (3D modeller/grafik/
animasyon)** verilecek; bu oturumda sadece aday fikirler not ediliyor, hiçbiri şimdi
uygulanmadı:

- Her konveyör-uyumlu makinede/ekipmanda **belirgin fiziksel giriş/çıkış soketleri** (küçük
  bir çıkıntı/yuva, kablo-benzeri bir port gibi okunabilir bir şekil).
- **Bağlantı renkleri** — örn. Output için bir renk, Input için başka bir renk, tutarlı bir
  kod boyunca.
- **Yön okları** — soketin üzerinde veya yakınında, ürünün hangi yöne akacağını gösteren
  sabit bir görsel işaret (inşa modunun zaten kullandığı akış-okuyla aynı ailede olabilir).
- **Standart soket ölçüleri** — tüm makine/feeder/storage prefab'ları arasında tutarlı bir
  boyut/konum kuralı, böylece oyuncu bir kez öğrendiği "soket nasıl görünür" bilgisini her
  ekipmanda yeniden kullanabilir.
- **İnşa modunda görsel vurgulama** — `ConveyorPlacementController` zaten aktifken, menzildeki
  tüm uygun (boş) bağlantı noktalarının sahnede geçici olarak vurgulanması (örn. hafif bir
  parıltı/çerçeve), böylece oyuncu snap aramasının nereyi kabul ettiğini önceden görebilir.

### Aşama 25/26 için teknik borç (2026-12-22, 13D.7 kapanış kontrolü sırasında kaydedildi)

**13D.7 denetiminde tespit edilen, bilinçli olarak ŞİMDİ ÇÖZÜLMEYEN bir yapısal sınır**:
`NetworkConveyorBuildBridge.SetPlayerPermission`/`PlayerConveyorPermission` (oyuncu başına
inşa/sökme/yön-değiştirme yetki kısıtlaması, 13D.3'ten beri var) `ulong clientId` ile anahtarlı,
ve NGO her yeniden bağlanan oyuncuya YENİ bir `clientId` veriyor (asla eskisini yeniden
kullanmıyor) — projede bunun ötesinde kalıcı bir oyuncu kimliği (hesap/Steam ID) yok. Bu yüzden
kısıtlanmış bir oyuncu, bağlantıyı kesip yeniden bağlanarak kısıtlamayı YAPISAL olarak aşabilir.
Şu an bu önemli değil çünkü özelliğin kendisi hiçbir oyun-içi UI'dan tetiklenmiyor (dormant
host-only API, sıfır üretim çağrı noktası). **Gerçek düzeltme, Steam/lobi entegrasyonunun
(Aşama 25: Steam lobileri ve arkadaş daveti) kendi kalıcı oyuncu kimliği (Steam ID) altyapısını
beklemeli** — o zaman `clientId` yerine Steam ID bazlı kalıcı bir yetki kaydı tasarlanabilir.
Şimdiden yeni bir kimlik mimarisi kurulMADI (13D.7'nin kapsamı dışı, Steam'e dokunmama
talimatıyla da tutarlı). Aşama 25/26'ya başlanırken bu not yeniden gözden geçirilmeli.

Bu adaylardan hiçbiri birbirini dışlamıyor — Aşama 21'de birkaçı birlikte seçilebilir.

## 🛠️ Multiplayer Üzerine Önemli Not — Aşama 11 TAMAMLANDI, Aşama 12 Kısmi, Steam Kapsamı Ertelendi
Aşama 6 civarında küçük bir iki oyunculu teknik ağ prototipi (`MultiplayerPrototype.unity`,
sadece oyuncu hareketi/kamerası) geliştirilmişti; bu, asıl host-authoritative multiplayer
çalışmasının ilk adımıydı. **Aşama 11, kullanıcının isteğiyle 11A (bağlantı+hareket), 11B
(ekonomi/makine/genişletme/elektrik/sipariş kabul) ve 11C (eşya taşıma, üretim senkronu —
kesim+montaj, depo, paketleme/sevkiyat, bağlantı kopması dayanıklılığı) alt aşamalarına
bölündü ve HER BİRİ kullanıcı tarafından Unity'de test edilip onaylandı** — gerçek
`WorkshopPrototype.unity` fabrikasının güvenli bir kopyası (`WorkshopMultiplayer.unity`)
üzerinde, host-authoritative mimariyle (her sistemin tek yetkili durumu host'ta; `Network*Bridge`
bileşenleri bunu `NetworkVariable`/RPC ile senkronize ediyor, tek-oyunculu sistemlerin kendisi
değişmedi). **Bilinçli, bilinen kapsam dışı**: `ConveyorSegment`/`RawMaterialFeeder` hiç ağa
bağlı değil (Aşama 13'ün kendi kapsamına dahil edilecek).

**Aşama 12 (temel Steam entegrasyonu)** kısmen geliştirildi (12A/Adım 1 — `FacepunchTransport`,
izole `WorkshopMultiplayerSteam.unity` test sahnesi) ama **kapsamı netleşmedi** (yalnızca Steam
başlatma mı test edildi, yoksa gerçek iki-taraflı bağlantı mı — ayrıntı `docs/PROJECT_STATUS.md`).
**Aralık 2026'da kullanıcı stratejik önceliği değiştirdi**: Steam'in kalan kapsamı (lobi,
arkadaş daveti, 4-8 oyunculu testler, bağlantı kararlılığı) **Aşama 25-26'ya ertelendi** —
oyun mekanikleri/içerik/grafik/ses/UX bitmeden kapsamlı Steam testi veya tanıtım yapılmayacak.
Mevcut çalışan Steam transport altyapısı **korunuyor, kaldırılmıyor**; yeni mekanikler
(Aşama 13'ten itibaren) host-authoritative mimariyle, **yerel** (LAN) regresyon testleriyle
geliştirilmeye devam ediyor. Ayrıntılı mimari, test sonuçları ve bilinen sınırlamalar için bkz.
`docs/PROJECT_STATUS.md`'deki **"Aşama 11 — TAMAMLANDI (Özet)"** bölümü.

## Notlar
- **Çalışma düzeni (2026-12-22'den itibaren kalıcı kural)**: Kullanıcı kapsamlı manuel testleri
  asset/grafik entegrasyonu sonrasına erteledi — ilerleme artık **MCP-first otonom testlerle**
  sağlanıyor (EditMode + gerçek Unity MCP Play Mode/reflection), gerçek klavye/fare girdisiyle
  doğrulanmamış hiçbir madde "PASS" yazılmıyor, ertelenen manuel testler aşama bazlı
  `docs/DEFERRED_MANUAL_TESTS.md`'de birikiyor, kullanıcıya sadece zorunlu onay/kritik engel
  durumunda danışılıyor. Commit/push onay kuralı değişmedi. Ayrıntı `CLAUDE.md`/
  `docs/PROJECT_STATUS.md`'de.
- Sıralama kesin değildir; bağımlılıklara göre aşamalar arasında küçük kaymalar olabilir — bu,
  geliştirme ilerledikçe netleşecektir.
- Aşama 7 kapsamı netleşti ve uygulandı: serbest/hibrit inşaat sistemi **bilinçli olarak bu
  aşamada yapılmadı** — kullanıcı "A: Hazır üretim alanı satın alma" seçeneğini onayladı.
  Modüler mimari (`FactoryExpansionDefinition`/`Manager`/`Gate`/`Terminal`) ileride
  Üretim Alanı C/D gibi yeni salonların yalnızca yeni bir veri asset'i + sahne kurulumu
  olarak eklenmesine izin verecek şekilde tasarlandı; kod tekrar yazılmadan genişletilebilir.
  **Hâlâ kullanıcı testi bekliyor** (bu belgenin ilk sürümünden beri değişmedi). Ayrıntılar
  için `docs/PROJECT_STATUS.md`.
- Aşama 8, 9: kullanıcı tarafından doğrudan bu sırayla talep edildi, 18/18 ve 22/22 testle
  onaylandı. Jeneratör yakıtı/elektrik kabloları/kesinti olayları/bataryalar/güneş panelleri
  (Aşama 8), yeni ham madde ekonomisi/serbest konveyör inşaatı/çoklu aktif sipariş/kayıt-
  yükleme/makine arızaları/elektrik faturası/Steam entegrasyonu (Aşama 9) **bilinçli olarak
  kapsam dışı** bırakıldı — bir kısmı şimdi ileriki aşamalarda ele alınıyor. Ayrıntılar için
  `docs/PROJECT_STATUS.md`.
- **Aşama 10 ("Kayıt / yükleme sistemi") — test durumu yeniden incelendi (Aralık 2026)**:
  Bu belgenin ve `docs/PROJECT_STATUS.md`'nin bir önceki sürümünde, üst özet metninde "kullanıcı
  bu düzeltmeyi test etmeden Aşama 10'u **30/30** testle onaylı kabul etti" diye bir cümle
  vardı. Bu iddia araştırıldı: `docs/PROJECT_STATUS.md`'de Aşama 8'in 18/18'i ve Aşama 9'un
  22/22'si gibi **hiçbir itemize edilmiş "30/30" test listesi bulunamadı** — "Aşama 10 Test
  Talimatları" bölümü sadece bir test PLANI (yapılacaklar listesi), bir test SONUCU değil.
  "Aşama Durumu" tablosu da (bu belgenin ve `PROJECT_STATUS.md`'nin HER sürümünde, bu "30/30"
  cümlesiyle aynı anda bile) Aşama 10'u hep **"🛠️ Geliştirildi — kullanıcı testleri bekleniyor"**
  olarak gösterdi — yani "30/30" cümlesinin kendisi dokümantasyonun geri kalanıyla zaten
  tutarsızdı. Sonuç: **"30/30" iddiası doğrulanamadı, dokümantasyondan kaldırıldı**, Aşama 10
  durumu tabloyla tutarlı şekilde **"geliştirildi — kullanıcı testleri bekleniyor"** olarak
  bırakıldı. Otomatik (Unity Test Runner) testler de hiç yazılmadı/çalıştırılmadı — bu tamamen
  ayrı bir konu, henüz ele alınmadı.
- Aşama 11 ("Gerçek host-authoritative 2 oyunculu multiplayer co-op"): kullanıcı tarafından
  11A/11B/11C alt aşamalarına bölündü, her biri ayrı ayrı test edilip onaylandı, **TAMAMLANDI**.
  Ayrıntılar için `docs/PROJECT_STATUS.md`.
- **Aşama 13 (hibrit konveyör sistemi) alt aşama adlandırması Aşama 11'den FARKLI**: kullanıcı
  bilinçli olarak `13.0` (regresyon), `13A`-`13F` (veri modeli → inşa modu → bağlantı → ağ →
  Save/Load → cila) şemasını onayladı — `11A`/`11B`/`11C` ile karıştırılmamalı, ikisi ayrı
  numaralandırma. `13.0`, `13A` ve `13B` **TAMAMLANDI ve kullanıcı tarafından onaylandı** —
  13B'nin ilk geliştirme turunda kullanıcının gerçek oynanışta bulduğu iki kritik hata (metal
  eşya alım/bırakma sisteminin kilitlenmesi — asıl kök neden `NetworkRigidbody` ile
  `NetworkCarryableItem` arasındaki Awake() çağrı sırası yarışıydı; oyuncu-yapımı konveyörlerin
  ürün taşımaması — algılama mekanizması hiç yoktu) kök nedenine inilip düzeltildi, kullanıcı
  manuel kabul testiyle ikisini de doğruladı (ayrıntı `docs/PROJECT_STATUS.md`). **`13C` (serbest
  eğimli konveyör + akıllı bağlantı + yön + elektrik + inşaat doğrulaması, 13C.1-13C.6 alt
  aşamaları) kod+test seviyesinde TAMAMLANDI** — geniş bir canlı Play Mode/MCP doğrulama turu
  yapıldı (3 gerçek hata bulunup düzeltildi), ama **gerçek klavye/mouse girdisiyle kullanıcı
  manuel kabul testi henüz yapılmadı** — tam rapor `docs/PROJECT_STATUS.md`'deki "Aşama 13C —
  NİHAİ RAPOR"da. **`13C.7` (dikişsiz dinamik konveyör mesh'i + akıllı ürün yerleştirme, 2026-12-21)
  kullanıcının iki yeni onayı üzerine EK olarak TAMAMLANDI** — eski faceted görsel kusuru kökten
  düzeltildi, G tuşuyla elde tutulan ürünün konveyöre akıllıca yerleştirilmesi eklendi (bu süreçte
  gerçek bir "çifte sahiplik" hatası bulunup düzeltildi); EditMode test sayısı 84'ten **111'e**
  çıktı, hepsi geçiyor; ayrıntı `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin 13. Bölümünde ve
  `docs/PROJECT_STATUS.md`'deki "Aşama 13C.7" girdisinde. Çoklu oyunculu akıllı yerleştirme
  bilinçli olarak kapsam dışı bırakıldı (13D/13E'ye yeni bir iş kalemi olarak not edildi).
  **`13C.8` (manuel konveyör eğrilik kontrolü, 2026-12-21) EK olarak TAMAMLANDI** — kullanıcının
  13C.7 manuel testinde fark ettiği eksiklik üzerine (her iki uç da snapsızken rota her zaman
  dümdüzdü): Q/R/T ile, snap olmadan da aynı iki nokta arasında farklı (hafif/keskin) eğrilikler
  oluşturulabiliyor artık — `ConveyorCurveCalculator`'a opsiyonel `manualCurvatureDegrees`
  parametresi eklendi (snap edilmiş teğetler yapısal olarak korunuyor, paralel bir rota sistemi
  oluşturulmadı); EditMode test sayısı 111'den **120'ye** çıktı, hepsi geçiyor; ayrıntı
  `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin 14. Bölümünde ve `docs/PROJECT_STATUS.md`'deki
  "Aşama 13C.8" girdisinde. **`13C.9` (yön değiştirme hotfix, 2026-12-22) EK olarak TAMAMLANDI** —
  kullanıcının gerçek klavye/fare testinde bulduğu tek hata ("yön değişmiyor, çalışmayı
  bırakıyor"): serbest bir hattın açık ucuna ulaşan ürün sonsuza dek `IsAutomated` kalıyordu
  (oyuncu geri alamıyordu), bu da reversal'ın kendi "dolu hat değiştirilemez" kuralıyla hattı
  kalıcı olarak kilitliyordu — reversal algoritmasının kendisinde hata YOKTU. Düzeltme sırasında
  bulunan ikinci (sonsuz döngü) hata da giderildi. EditMode test sayısı 120'den **128'e** çıktı,
  hepsi geçiyor; ayrıntı `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin 15. Bölümünde ve
  `docs/PROJECT_STATUS.md`'deki "Aşama 13C.9" girdisinde. 13C'nin kullanıcı manuel kabulü hâlâ
  bekleniyor. **`13D`'nin kapsamı netleşti
  (2026-12-16): konveyör sökme/iade sistemi + multiplayer host-authoritative üretim
  senkronu** (Splitter/Merger/dikey eğim/forklift DEĞİL — bunlar hâlâ bilinçli kapsam dışı,
  sonraki bir aşamaya bırakıldı). Kullanıcının onayladığı yedi tasarım kararı + tam teknik
  hazırlık planı `docs/STAGE_13D_TECHNICAL_PLAN.md`'de — **tasarım onaylandı, teknik plan
  hazır (2026-12-16'da ikinci, derinlemesine bir denetim turuyla genişletildi — belgenin
  "EK (V2)" bölümü: kesin para-iadesi algoritması, NetworkObject mimari karşılaştırması, ürün
  yaşam döngüsü, RPC idempotency tasarımı), ama implementasyon henüz BAŞLAMADI**; 13C'nin
  manuel kabulü ve kapanışı bekleniyor. **`13C` genel kapanış denetimi + `13C.10` makine
  çıkışı snap hotfix (2026-12-22, aynı gün) EK olarak TAMAMLANDI**: eski 42 maddelik tablonun
  #8/#9/#10 koşullu PASS'leri taze ekipmanla gerçek test edildi; ayrıca makinenin Output'una
  (zeminden 1.45m yukarıda) canlı snap'in GERÇEKTEN imkânsız olduğu (tasarım sınırı değil,
  oynanış hatası) bulunup düzeltildi — kamera-ışını-bazlı snap arama + `ConveyorCurveCalculator`'ın
  flat yükseklik kuralının `MaxHeightPerHorizontalMetre=0.5` oranlı, hâlâ sınırlı bir toleransla
  genişletilmesi (**bu satırın yukarıdaki "dikey eğim DEĞİL" notuyla çelişmiyor**: eklenen şey
  mevcut makine bağlantı noktalarının gerçek yükseklik farkını (örn. 0.95m) karşılayacak dar,
  sabit bir bağlantı toleransı — yeni bir eğim/rampa MEKANİĞİ, grade kontrolü veya çok katlı
  fabrika düzeni değil; o genel "dikey eğim sistemi" hâlâ bilinçli kapsam dışı). EditMode test
  sayısı 128'den **141'e** çıktı. Ayrıntı `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`'nin 16. ve
  17. Bölümlerinde. **13C'nin GENEL KAPANIŞI hâlâ kullanıcının kendi açık onayını bekliyor.**
- **`13D.0`-`13D.4` implementasyonu TAMAMLANDI (2026-12-22, 13C'nin genel kapanışının hemen
  ardından, aynı gün)**: `13D.1` (tek-oyunculu konveyör sökme altyapısı — iki-kimlikli
  LineId/OriginalBuildId modeli, deterministik "en büyük kalan" para iadesi), `13D.2` (dolu hat
  sökme güvenliği — ürünün fiziksel olarak serbest bırakılması + upstream makine/feeder
  referans temizliği), `13D.3` (multiplayer inşa/sökme/yön-değiştirme — `NetworkConveyorBuildBridge`/
  `NetworkConveyorModuleSync`, host-taraflı tam yeniden doğrulama, reqId-bazlı idempotency,
  varsayılan-eşit+host-kısıtlayabilir oyuncu yetkileri; çok oyunculu dolu-hat sökme `13D.4`'e
  kadar bilinçli olarak ENGELLİ), `13D.4` (host otoriteli üretim simülasyonu —
  `SimulationAuthority.IsAuthoritative` artık konveyör/feeder/makine/depo'nun HER otomatik
  mutasyon yoluna açıkça kablolandı, yeni `NetworkRawMaterialFeederSync` ham maddeyi artık
  gerçekten ağa açıyor, yeni `RequestPlaceOnConveyor` G-tuşu akıllı yerleştirmeyi multiplayer'da
  düzeltti, **çok oyunculu dolu-hat sökme engeli artık KALDIRILDI**) — hepsi MCP-first otonom
  testlerle doğrulandı (179/179 EditMode + çok sayıda gerçek MCP Play Mode senaryosu).
  Commit/push hiçbirinde yapılmadı. Ayrıntı `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin
  EK-16/EK-17/EK-18/EK-19 bölümlerinde.
- **`13D.5` (client görsel senkronizasyonu ve late join) TAMAMLANDI (2026-12-22, aynı gün)**:
  mevcut NGO altyapısı (NetworkTransform'un yerleşik interpolasyonu, NetworkVariable'ların
  otomatik late-join spawn-senkronu) denetlenip zaten yeterli bulundu — çakışan yeni bir
  transform-senkron sistemi YAZILMADI. İki gerçek boşluk bulunup düzeltildi: (1)
  `ReversalVersion` parite hatası — `ReverseOwnDirection()` bir ANAHTAR olduğundan eski
  "versiyon değiştiyse bir kez çevir" mantığı late-join'de veya aynı tick'teki çift
  çevirmede net-değişmemiş bir hattı yanlışlıkla çevirebiliyordu, yeni `ShouldReplayReversal`
  TEK/ÇİFT pariteye bakarak düzeltti (gerçek MCP Play Mode'da bir hat üzerinde kanıtlandı); (2)
  sahne-gömülü başlangıç segmenti sökümü ve dinamik-olmayan sahiplerin (feeder/sahne-segmenti/
  makine) bağlantı değişikliği sadece tek-seferlik `ClientRpc`'lerle duyuruluyordu — yeni
  `NetworkConveyorBuildBridge.SendLateJoinSnapshot`/`GatherNonSyncedWiring` her yeni bağlanan
  client'a hedefli, tek-seferlik bir `LateJoinSnapshot` göndererek bunu kapattı. EditMode test
  sayısı 179'dan **195'e** çıktı, gerçek MCP Play Mode'da host'un kendi client ID'sini
  hedefleyen GERÇEK bir `ClientRpc` round trip'i dahil doğrulandı (gerçek ikinci client YOK —
  13D.7'nin açık maddesi). Commit/push yapılmadı. Ayrıntı `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin
  EK-20 bölümünde.
- **`13D.6` (atomik işlemler ve bağlantı güvenliği) TAMAMLANDI (2026-12-22, aynı gün)**: mevcut
  güvenlik altyapısı yeniden yazılmadan önce denetlendi — NGO'nun tek-thread'li ServerRpc sırası
  + projenin "taze sahne durumuna karşı yeniden doğrula" ilkesi, çoğu "eşzamanlı işlem"
  tehlikesini (aynı konuma/bağlantı-noktasına eşzamanlı inşa, ortak bütçeyi aşan eşzamanlı
  satın alma) zaten kod değişikliği gerekmeden güvenli kılıyor — canlı MCP'yle doğrulandı. İKİ
  GERÇEK, önceden bilinmeyen boşluk bulunup düzeltildi: (1) `FindObjectsByType`/`GameObject.Find`
  bir segment `Destroy()`/`Despawn()` edildikten SONRA bile AYNI frame içinde hâlâ onu
  döndürüyordu — bu yüzden sökme sonrası aynı hattı ters çevirme/ürün yerleştirme (sahne-gömülü
  segmentlerde) yanlışlıkla başarılı olabiliyordu; yeni `ConveyorSegment.IsClaimedForRemoval`
  kontrolü `ExecuteReverseOnServerCore`/`ExecutePlaceOnConveyorOnServerCore`'a eklenerek
  kapatıldı (düzeltme öncesi/sonrası davranış farkı canlı MCP'de kanıtlandı); (2) sahne-gömülü
  ($0) segmentlerin çifte sökülmesine karşı hiçbir koruma yoktu (mevcut `RefundClaimed` sadece
  ücretli segmentleri korur) — aynı `IsClaimedForRemoval`/`ClaimForRemoval()` guard'ı (iki-
  aşamalı: önce tüm hedefler kontrol edilir, sonra hepsi geçerse hepsi claim edilir) bunu
  evrensel hale getirdi. Ayrıca: disconnect'te `NetworkConveyorBuildBridge`'in 4 idempotency
  önbelleği + yetki girdisi artık temizleniyor (sınırsız büyüme önlendi), build-rollback
  try/catch eklendi (para harcanıp dünya mutasyonu tamamlanmadan istisna olursa iade eder —
  istisna canlı tetiklenemedi, sadece kod incelemesiyle doğrulandı), ve host bağlantısı
  kopmasında client'a net bir bildirim + güvenli dönüş eklendi — **gerçek host migration
  bilinçli olarak UYGULANMADI** (projenin uzun süredir belgelenmiş kapsam-dışı kararı korundu).
  EditMode test sayısı 195'ten **202'ye** çıktı, gerçek MCP Play Mode'da 10 host-only senaryo
  doğrulandı (gerçek ikinci client YOK — 13D.7'nin açık maddesi). Commit/push yapılmadı.
  Ayrıntı `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-21 bölümünde.
- **`13D.7` (genel entegrasyon ve teknik kapanış denetimi) TAMAMLANDI (2026-12-22, aynı gün)**:
  kullanıcının beş bölümlük talimatı üzerine otonom denetim. **Bölüm 1** (kalan 13D.6 açıkları):
  disconnected-player item-drop yeniden canlı doğrulandı; yetki-bypass-via-reconnect yapısal
  sınırı (dormant `SetPlayerPermission` API + NGO'nun kalıcı-olmayan `clientId`'si) dürüstçe
  belgelendi, düzeltilmedi (kalıcı kimlik sistemi gerektirir, bilinçli kapsam kararı); build-
  rollback üç katmana genişletildi (`PlaceModule`'ün `ConveyorSegment`-eksik-prefab savunması,
  `BuildChain`'in çok-döşemeli rollback'i, `ExecuteBuildOnServerCore`'un segment/NetworkObject
  temizliği) ve GERÇEK bir kontrollü hata enjeksiyonuyla (geçici kırık prefab ASSET'i) canlı
  doğrulandı — 13D.6'nın "istisna canlı tetiklenemedi" notu ÇÖZÜLDÜ; idempotency önbelleğinin
  tek-client 64-girdi sınırı canlı+otomatik test edildi. **Bölüm 2** (tek-oyunculu genel
  regresyon, `WorkshopPrototype.unity`): düz/eğrili/eğimli inşa, bağlantılar, akıllı yerleştirme,
  otomatik üretim zinciri, elektrik kesintisi/toparlanma, backpressure, yön değiştirme, tekli/
  tüm-grup/dolu-hat sökme, iade, ekonomi/sipariş/genişletme — hepsi canlı MCP Play Mode ile
  Gerçek teknik PASS (sökme testinde bir dangling-interface-referansı CANLI kanıtlandı, gerçek
  `ConfirmRemoval` akışıyla düzeltildi — 13D.3'ün tasarım notunun doğruluğunu teyit etti).
  **Bölüm 3** (multiplayer genel entegrasyon): genuine iki-client wire-testi yine teknik engel
  nedeniyle YAPILAMADI (`com.unity.multiplayer.playmode` kurulu değil, headless client-bağlanma
  mekanizması yok) — host-only build/reverse/remove/disconnect-purge/late-join-wiring bugünkü
  değişikliklerden sonra yeniden doğrulandı (Host-only PASS). **Bölüm 4** (performans): 6/56/
  106/206 segmentte Editör içi ölçüm (~2.0-2.7ms/frame, düşük GC), temiz sinyal için standalone
  build gerektiği dürüstçe not edildi (tahmin edilerek PASS yazılmadı). EditMode test sayısı
  202'den **205'e** çıktı (+3 yeni: `Stage13D7_ClosureAuditTests`). Commit/push yapılmadı.
  Ayrıntı `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-22 bölümünde. **`13D` (13.0 → 13D.7) durumu:
  Teknik implementasyon tamamlandı — gerçek multiplayer (genuine iki-client wire testi) ve
  manuel kabul bekliyor.** Yetki-bypass-via-reconnect sorunu Aşama 25/26 teknik borcu olarak
  aşağıda ayrı bir notta kaydedildi (yeni kimlik mimarisi ŞİMDİ geliştirilmedi).
- **Aşama 12-28 yeniden yapılandırması (Aralık 2026) — tam eşleme (hiçbir özellik kaybedilmedi)**:

  | Eski (20 aşamalık plan) | Yeni (28 aşamalık plan) |
  |---|---|
  | 12 Steam lobi sistemi ve 1–8 oyuncu desteği (tamamı) | **Bölündü**: 12 (temel Steam/transport/Host-Client altyapısı, korunuyor) + 25 (lobi/davet) + 26 (1-8 oyuncu/bağlantı kararlılığı) |
  | 13 Konveyör inşa modu | 13 (aynı, sıradaki hedef) |
  | 14 Forklift ve lojistik | 14 (aynı, "palet" eklendi) |
  | 15 Gece-gündüz döngüsü ve vardiya sistemi | 15 (aynı) |
  | 16 Uyuma ve sabaha geçme | 16 (aynı) |
  | 17 Kapı kilitleri, hırsızlık ve güvenlik sistemleri | **18** (Fabrika güvenliği, kapı kilitleme ve hırsızlık — 17/18 ile yer değiştirdi) |
  | 18 Makine eskimesi, arızalar ve tamir mekanikleri | **17** (Makine eskimesi, arıza, bakım ve tamir) |
  | 19 Makine yükseltmeleri | 19 (aynı) |
  | 20 Görsel cila, animasyon, ses tasarımı, optimizasyon ve Steam yayına hazırlık (tamamı) | **Bölündü**: 21 (3D modeller/grafik/animasyon) + 22 (ses efektleri/atmosfer) + 23 (arayüz/menü/UX) + 24 (oyun dengesi/optimizasyon) + 28 (Steam yayın hazırlıkları) |
  | *(yeni, eski planda yoktu)* | **20** (Oynanış derinliği ve içerik zenginleştirme) — kullanıcının "içerik/oyun mekanikleri tamamlanmadan Steam'e geçilmeyecek" kararının doğal karşılığı olarak eklendi |
  | *(yeni, eski planda yoktu)* | **27** (Kapalı beta ve son hata düzeltmeleri) — Steam yayınından hemen önceki son doğrulama adımı olarak eklendi |

  17/18'in yer değiştirmesi ve 20'nin dört ayrı aşamaya bölünmesi dışında **sıralama mantığı
  değişmedi** — sadece Steam'in ağır kısmı en sona taşındı ve iki yeni aşama (içerik derinliği,
  kapalı beta) somut bir kontrol noktası olarak eklendi.
