# Shiftworks — Ertelenen Manuel Testler

Kullanıcının 2026-12-22 kararı: kapsamlı manuel testler asset/grafik entegrasyonu sonrasına
ertelendi, ilerleme MCP-first otonom testlerle (EditMode + gerçek Unity MCP Play Mode/reflection)
sağlanıyor (bkz. `CLAUDE.md`'deki "Çalışma Düzeni" bölümü). Bu dosya, gerçek klavye/fare/görsel
doğrulama gerektiren ve bu yüzden PASS olarak işaretlenemeyen maddeleri **aşama bazlı** biriktirir
— her yeni aşama kendi listesini ekler, önceki aşamaların listesi üzerine YAZILMAZ.

Bir madde burada durduğu sürece o aşamanın raporunda "PASS" değil, "kod incelemesiyle
doğrulandı" / "MCP reflection ile doğrulandı" gibi açıkça ayrıştırılmış bir etiketle anılır.

---

## Aşama 13D.1 — Konveyör Sökme Sistemi (2026-12-22)

Gerçek klavye/fare ile:
- F ile sökme moduna giriş.
- Tab ile tek-segment/tüm-grup geçişi.
- Sol tık ile onay.
- Esc ile iptal.

(Hepsi kod incelemesiyle "mevcut kanıtlanmış desenle birebir aynı" olarak değerlendirildi —
`PlayerInteractor`/`ConveyorPlacementController`'ın zaten kanıtlanmış `Keyboard.current`/
`Mouse.current` tek-satırlık okuma deseniyle — ama bu ortamda `wasPressedThisFrame`'in
`EditorApplication.Step()` ile güvenilir tetiklenmediği bilinen kısıt nedeniyle GERÇEK donanımla
denenmedi.)

Görsel:
- Kırmızı vurgunun (`MaterialPropertyBlock` renk ataması) gerçek ekranda doğru göründüğünün bir
  ekran görüntüsüyle doğrulanması (bu turda sadece kod/veri olarak doğrulandı).

## Aşama 13D.2 — Dolu Hat Sökme + Bağlantı/Elektrik/Ekonomi (2026-12-22)

13D.1'in yukarıdaki F/Tab/Sol-tık/Esc + kırmızı vurgu maddeleri hâlâ geçerli (bu aşama onları
tekrar denemedi, aynı kod yolları).

Gerçek klavye/fare/görsel ile ek olarak:
- Dolu bir hattı F→Sol-tık ile gerçekten sökerken ürünün ekranda görsel olarak yere düştüğünün
  izlenmesi (bu turda MCP reflection ile `ReleaseOccupantForRemoval`/`ConfirmRemoval` doğrudan
  çağrılarak doğrulandı — gerçek fizik/yerçekimi davranışı çalıştı, ama oyuncunun F tuşuna
  basıp sonucu EKRANDA izlemesi ayrı bir doğrulama).
- Yere düşen ürünün E tuşuyla gerçekten elle geri alınması (reflection ile `CanInteract`/
  `IsAutomated` durumu doğrulandı, ama gerçek E-tuşu etkileşimi denenmedi).
- Bir makine/feeder'a doğrudan bağlı, dolu bir segmentin sökülmesi sonrası o makine/feeder'ın
  gerçek oynanışta (yeni bir konveyör bağlanana kadar) beklediğinin gözlemlenmesi.

## Aşama 13D.3 — Multiplayer İnşa, Sökme ve Yetkiler (2026-12-22)

**Önemli metodolojik not**: bu aşamanın tüm otonom doğrulaması **host-only** gerçekleşti — tek
bir Unity süreci, `NetworkManager.StartHost()` ile host+yerel-oyuncu birleşik. Bu, host'un
`RequestBuild`/`RequestRemove`/`RequestReverse` çağrılarının `IsServer` dalını (senkron, doğrudan
C# çağrısı) GERÇEKTEN egzersiz eder — ama gerçek bir `[ServerRpc]`/`[ClientRpc]` ağ-üzerinden
round-trip'i (serileştirme/paket kaybı/gecikme) DENEMEZ, çünkü host kendi isteğini hiç RPC'ye
sokmadan yerel yürütür. İkinci, gerçek bir client süreci bu ortamda başlatılamadı (CLAUDE.md'nin
"ikinci bir batch-mode Unity süreci başlatma" kuralı) — bu yüzden aşağıdaki maddeler gerçek
iki-taraflı ağ testi olarak RAPORLANMADI, sadece host-only olarak işaretlendi:

- Gerçek bir İKİNCİ Unity client'ın (ayrı makine veya ayrı süreç, LAN/IP üzerinden) host'a
  bağlanıp: konveyör inşa etmesi, sökmesi, yön değiştirmesi — hepsi bu oturumda sadece host'un
  kendi isteklerinin `IsServer` dalı üzerinden doğrulandı, gerçek `ServerRpc` wire-format'ı
  üzerinden DEĞİL (bkz. aşağıdaki serileştirme notu).
- `ConveyorBuildRequest`/`ConveyorRemovalRequest`/`ConveyorRemovalTargetRef`'in elle yazılan
  `NetworkSerialize<T>` implementasyonlarının GERÇEK bir `FastBufferWriter`/`FastBufferReader`
  round-trip'inden geçtiğinin canlı doğrulanması denendi — `BufferSerializer<T>`'nin iç
  (`internal`) `BufferSerializerWriter`/`BufferSerializerReader` sarmalayıcıları .NET reflection
  ile bile inşa edilemedi (`FastBufferWriter`/`FastBufferReader`'ın unsafe/ref-struct alanları
  yüzünden "Cannot invoke method with stack pointers via reflection" — ortamın kesin bir
  kısıtlaması, atlanabilir bir hata değil). Bunun yerine `NetworkSerialize` metotlarının kod
  incelemesiyle yazma/okuma sırasının birebir simetrik olduğu doğrulandı (PASS değil, "kod
  incelemesiyle doğrulandı").
- Gerçek iki client arasında: client A'nın host'a gönderdiği bir inşa isteğinin client B'nin
  ekranında da (NetworkConveyorModuleSync replikasyonu üzerinden) doğru göründüğünün gözlemlenmesi.
- Oyuncu yetkisi kısıtlamasının (`SetPlayerPermission`) gerçek bir kısıtlanmış client'ın kendi
  F/G/Sol-tık girdisiyle denenip reddedildiğinin görsel/UX doğrulaması (bu turda sadece
  `HasPermission`/`ExecuteBuildOnServer` doğrudan çağrılarıyla mantık doğrulandı).
- `PushReceiverUpdate`'in bilinen sınırı: bir makineye/feeder'a/scene-gömülü segmente bağlanan
  bir konveyörün o bağlantı bilgisini **tek seferlik ClientRpc broadcast** ile göndermesi — o
  RPC'den SONRA oyuna katılan (late-join) bir client bu bağlantıyı hiç görmez (13D.4'ün late-join
  replikasyon çalışmasını bekliyor, bu aşamada bilinçli olarak düzeltilmedi).
- Alternatif rota (Tab tuşu) networking kapsam dışı bırakıldı: uzaktaki bir client Tab ile
  alternatif rota İSTEYEMEZ (açık mesajla reddedilir) — sadece HOST kendi yerel alternatif
  rotasını inşa edebilir, sonuç yine de her client'a senkronize edilir. Bir client'ın gerçekten
  Tab'a basıp bu reddi EKRANDA gördüğünün doğrulanması yapılmadı.
- Gerçek eşzamanlı (iki client'ın AYNI segmenti aynı anda sökmeye/yön değiştirmeye çalışması) bir
  yarış koşulu — host-only ortamda simüle edilemedi, sadece idempotency-cache'in AYNI reqId'yi iki
  kez (senkron, art arda) reddetmediğini (ilk sonucu tekrar döndürdüğünü, ikinci kez mutasyon
  yapmadığını) doğrulayan doğrudan metot çağrısı testiyle dolaylı güvence sağlandı.

Host-only olarak GERÇEKTEN doğrulanan (canlı MCP Play Mode, `WorkshopMultiplayer.unity`,
`NetworkManager.StartHost()`): konveyör inşası (tek segment + çok segmentli zincir, doğru
maliyet/apportionment), tüm-grup sökme (tam $ iadesi), tek-segment sökme, yön değiştirme, build
idempotency (aynı reqId → tek harcama), remove idempotency (aynı reqId → tek iade), izin
kısıtlaması (`SetPlayerPermission` → `RequestBuild` gerçekten reddediliyor), mesafe doğrulaması
(uzak hedef reddediliyor), çakışma kontrolü (engelli güzergâh reddediliyor), **dolu hat sökme
güvenlik kapısı** (çok oyunculu modda dolu bir segment varsa TÜM seçim reddediliyor, kısmi
mutasyon yok) — hepsi gerçek `NetworkObject` spawn/despawn ve gerçek `EconomyManager.Balance`
değişimiyle, konsol hatasız. Tek oyunculu regresyon da `WorkshopPrototype.unity`'de canlı
doğrulandı (`NetworkConveyorBuildBridge.Instance == null`, refactored statik `BuildChain` eskisiyle
birebir aynı davrandı).

Kozmetik, zararsız bir NGO uyarısı not edildi (hata değil): `ConveyorModule_Straight` hem NGO'nun
kendi otomatik `DefaultNetworkPrefabs` listesinde hem de projenin elle yönetilen
`MultiplayerNetworkPrefabs` listesinde bulunduğundan, her `StartHost()`'ta "duplicate
GlobalObjectIdHash" uyarısı + NGO'nun kendi zararsız dedup log'u basılıyor — `CuttingMachine`/
`AssemblyMachine` prefabları da AYNI şekilde iki listede birden, muhtemelen onlar için de aynı
uyarı basılıyordur (bu oturumda doğrulanmadı). Spawn/despawn'ın 10+ gerçek operasyonda hatasız
çalıştığı doğrulandığından işlevsel bir sorun değil, sadece konsol gürültüsü.

## Aşama 13D.4 — Host Otoriteli Üretim Simülasyonu (2026-12-22)

**Aynı metodolojik sınır, 13D.3'ten beri değişmedi**: bu aşamanın tüm otonom doğrulaması da
**host-only** gerçekleşti (tek Unity süreci, `NetworkManager.StartHost()`). Host'un
`RequestPlaceOnConveyor`/`RequestRemove` çağrılarının `IsServer` dalı GERÇEKTEN egzersiz edildi,
ama gerçek bir `[ServerRpc]`/`[ClientRpc]` ağ-üzerinden round-trip'i yine DENENMEDİ. Aşağıdaki
maddeler gerçek iki-taraflı ağ testi olarak RAPORLANMADI:

- Gerçek bir İKİNCİ Unity client'ın host'a bağlanıp: kendi elindeki bir ürünü G tuşuyla gerçek
  klavye/fare girdisiyle bir konveyöre akıllıca yerleştirmesi, host'un bunu kabul/reddetmesinin
  o client'ın ekranında (ürünün elinden çıkıp/çıkmamasıyla) doğru göründüğünün gözlemlenmesi —
  bu oturumda sadece host'un kendi `RequestPlaceOnConveyor` çağrısının `IsServer` dalı üzerinden
  doğrulandı.
- `ConveyorPlaceRequest`'in elle yazılan `NetworkSerialize<T>` implementasyonunun gerçek bir
  `FastBufferWriter`/`FastBufferReader` round-trip'inden geçtiğinin canlı doğrulanması — 13D.3'te
  belgelenen AYNI ortam kısıtı (`BufferSerializerWriter`/`BufferSerializerReader`'ın unsafe/
  ref-struct alanları yüzünden .NET reflection ile bile inşa edilemiyor) burada da geçerli;
  sadece kod incelemesiyle (yazma/okuma sırası birebir simetrik) doğrulandı, PASS olarak
  raporlanmadı.
- Gerçek iki client arasında: client A'nın host'a gönderdiği bir ürün-yerleştirme isteğinin,
  client B'nin ekranında da (ürünün CarryableItem prefabının zaten taşıdığı NetworkTransform/
  NetworkRigidbody replikasyonu üzerinden) doğru konumda göründüğünün gözlemlenmesi.
- Gerçek iki client arasında: client A'nın dolu bir hattı sökmesinin, serbest kalan ürünün
  client B'nin ekranında da aynı konumda belirdiğinin gözlemlenmesi (host-only ortamda sadece
  host'un kendi sahnesinde doğrulandı).
- Gelişmiş client interpolasyonu/late-join senkronizasyonu bilinçli olarak bu aşamada
  GELİŞTİRİLMEDİ (13D.5'in işi) — bir client'ın konveyör/feeder/makine hareketini ne kadar
  pürüzsüz gördüğü veya geç katılan bir client'ın mevcut üretim durumunu ne zaman doğru
  göreceği bu yüzden hiç test edilmedi.
- `Stage13D4_ProductionAuthorityTests.cs`'in `OutputStorage.TryWithdraw`/`RawMaterialFeeder.
  Update`'in başarı (authoritative) yolu — EditMode'da `Instantiate()`'in yeni örneğin
  `Awake()`'ini tetiklemediği canlı doğrulanan bir ortam sınırlaması nedeniyle EditMode testiyle
  KAPSANMADI; gerçek MCP Play Mode ile doğrulandı (bkz. `docs/STAGE_13D_TECHNICAL_PLAN.md` EK-19.6),
  ama gerçek klavye/fare/iki-client girdisiyle DEĞİL.

## Aşama 13D.5 — Client Görsel Senkronizasyonu ve Late Join (2026-12-22)

**Aynı metodolojik sınır, 13D.3'ten beri değişmedi**: tüm otonom doğrulama yine **host-only**
gerçekleşti (tek Unity süreci). Bu aşamada bir adım daha ileri gidildi — `SendLateJoinSnapshot`'ın
`ApplyLateJoinSnapshotClientRpc`'si host'un kendi client ID'sini hedefleyen GERÇEK bir
`ClientRpc` üzerinden çalıştırıldı (reflection'la inşa edilmiş bir buffer DEĞİL, gerçek NGO
serileştirme/seri-çözme koduyla) — ama bu round trip'in HEDEFİ yine host'un kendisiydi, gerçek
ikinci bir client yoktu. Aşağıdaki maddeler gerçek iki-taraflı ağ testi olarak RAPORLANMADI:

- Gerçek bir İKİNCİ Unity client'ın host'a GEÇ bağlanıp (host zaten üretimde, bazı segmentler
  sökülmüş, bazı hatlar ters çevrilmiş durumdayken), `LateJoinSnapshot`'ı gerçekten alıp
  uyguladığının ve ekranında doğru sahne durumunu (sökülmüş başlangıç segmentlerinin gerçekten
  yok olması, kalan segmentlerin doğru yönde/bağlantıda görünmesi) gösterdiğinin gözlemlenmesi.
- Gerçek iki client arasında: bir ürünün konveyör üzerinde ilerlerken client B'nin ekranında ne
  kadar "pürüzsüz" göründüğünün (gerçek `NetworkTransform` interpolasyonunun görsel kalitesi,
  gerçek ağ gecikmesi/jitter altında) gözlemlenmesi — bu oturumda sadece NGO'nun konfigüre
  edilmiş `NetworkTransform` ayarlarının (okuma, canlı gözlem DEĞİL) doğrulanmasıyla sınırlı
  kaldı.
- Gerçek iki client arasında: host'un bir hattı aynı ağ tick'i içinde art arda (çift sayıda)
  çevirmesi durumunda, ZATEN BAĞLI bir client'ın `OnValueChanged` ile tek bir coalesced güncelleme
  alıp almadığının ve `ShouldReplayReversal`'ın bunu doğru işlediğinin gerçek ağ üzerinden
  gözlemlenmesi — bu oturumda sadece host'un KENDİ segmentinde, `_lastAppliedReversalVersion`
  reflection'la sıfırlanarak simüle edildi (late-join senaryosunun birebir aynısı, ama gerçek
  "zaten bağlı client" senaryosu DEĞİL).
- `LateJoinSnapshot`/`WiringEntryData`'nın elle yazılan `NetworkSerialize<T>`
  implementasyonunun gerçek bir `FastBufferWriter`/`FastBufferReader` round-trip'inden geçtiği
  BU KEZ gerçek bir `ClientRpc` dağıtımıyla doğrulandı (13D.3/13D.4'ün "reflection'la buffer
  inşa edilemiyor" sınırının ötesinde) — ama yine host'un kendi client ID'sini hedefleyerek;
  gerçek bir UZAK client'ın bu veriyi doğru deserialize ettiği hâlâ doğrulanmadı.
- Gerçek klavye/fare girdisiyle: iki ayrı oyuncunun aynı anda bir hattı sökme/yön değiştirme
  girişiminde bulunması gibi gerçek eşzamanlılık senaryoları (tek-threadli Unity/NGO ana
  döngüsü varsayımı kod incelemesiyle doğrulandı, gerçek paralel girdi ile DEĞİL).

## Aşama 13D.6 — Atomik İşlemler ve Bağlantı Güvenliği (2026-12-22)

**Aynı metodolojik sınır**: tüm otonom doğrulama yine **host-only** gerçekleşti (tek Unity
süreci, ikinci client YOK). Bu aşamanın "eşzamanlı işlem" testleri, iki farklı sahte
`senderClientId` ile aynı gerçek sunucu metodunu ARDIŞIK çağırarak simüle edildi — NGO'nun
gerçek "eşzamanlılığı"nın zaten tam olarak bu (tek-threadli, araya hiçbir şey girmeden ardışık)
olduğu gerekçesiyle dürüst bir simülasyon olarak değerlendirildi, ama gerçek iki ayrı client'ın
AYNI ANDA tetiklediği bir yarış durumu DEĞİL. Aşağıdaki maddeler gerçek iki-taraflı/gerçek-
eşzamanlı test olarak RAPORLANMADI:

- Gerçek İKİ ayrı Unity client'ının (iki ayrı makine/süreç) gerçekten AYNI ANDA, gerçek
  klavye/fare girdisiyle: aynı segmenti sökmeye çalışması; aynı konuma/bağlantı noktasına inşa
  etmeye çalışması; biri yön değiştirirken diğerinin aynı hattı sökmeye çalışması; biri ürün
  yerleştirirken diğerinin aynı hattı sökmeye çalışması. Bu oturumda TÜMÜ reflection ile
  ardışık sahte-clientId çağrılarıyla simüle edildi (bkz. `docs/STAGE_13D_TECHNICAL_PLAN.md`
  EK-21.1/21.2), gerçek ağ gecikmesi/paketleşme/eşzamanlı gönderim ile DEĞİL.
- Gerçek bir client'ın bağlantısının GERÇEKTEN kopması (ağ kablosu çekme, process kill,
  timeout) sırasında: elindeki ürünün fiziksel dünyaya güvenle bırakıldığının, host'un
  `HandleClientDisconnected`/`PurgeClientState`'inin gerçekten tetiklendiğinin, ve diğer
  oyuncunun üretime kesintisiz devam edebildiğinin gözlemlenmesi. Bu oturumda
  `HandleClientDisconnected` sahte bir clientId ile reflection üzerinden DOĞRUDAN çağrılarak
  test edildi (gerçek bir `OnClientDisconnectCallback` tetiklenmesi DEĞİL).
- Gerçek bir client'ın GERÇEKTEN yeniden bağlanması (aynı fiziksel oyuncu, yeni bir NGO
  bağlantısıyla): `SendLateJoinSnapshot`'ın gerçekten tetiklendiğinin, güncel fabrika
  durumunun eksiksiz aktarıldığının, ve eski oturumdan kalan hiçbir isteğin/yetkinin
  sızmadığının gerçek ağ üzerinden gözlemlenmesi. Bu oturumda sadece `HandleClientConnected`
  AYNI sahte clientId ile tekrar reflection üzerinden çağrılarak, exception atıp atmadığı ve
  yetkinin varsayılana döndüğü kontrol edildi.
- Gerçek host bağlantı kopması (host process kill, ağ kaybı) sırasında: client'ın
  `MultiplayerConnectionUI.OnClientDisconnected`'ının gerçekten tetiklendiğinin, ekranda doğru
  mesajın göründüğünün, ve `NetworkManager.Shutdown()`'ın gerçekten çağrıldığının
  gözlemlenmesi. Bu callback host-only ortamda hiç tetiklenemez (NGO bunu sadece LOKAL client
  için ateşler) — bu değişiklik SADECE kod incelemesiyle doğrulandı, hiç canlı test edilmedi.
- `ExecuteBuildOnServerCore`'un yeni build-rollback try/catch'inin GERÇEK bir istisnayla
  (örn. `ConveyorPlacementController.BuildChain`/`SpawnAndSyncChain` içinde beklenmedik bir
  null-reference veya başka bir runtime hatası) tetiklenip `AddFunds` ile doğru iade yaptığının
  gözlemlenmesi. Denenen tek tetikleyici (`modulePrefab = null`) `ConveyorDefinition.IsValid()`
  tarafından daha erken yakalandığından, bu try/catch hiç canlı tetiklenmedi — sadece kod
  incelemesiyle doğrulandı. **(13D.7'de ÇÖZÜLDÜ — bkz. aşağıdaki 13D.7 bölümü:** bir prefab'ın
  `ConveyorSegment` bileşeni eksik olacak şekilde gerçek bir geçici prefab ASSET'i takılarak
  GERÇEK bir istisna canlı tetiklendi, rollback (para iadesi + segment/network-object temizliği)
  doğru çalıştığı kanıtlandı. `SpawnAndSyncChain`'in KENDİ içindeki, `BuildChain` başarılı
  olduktan SONRAki özel dalı ise hâlâ canlı tetiklenemedi — bu dar dal aşağıda yeniden
  listeleniyor.)

## Aşama 13D.7 — Genel Entegrasyon ve Teknik Kapanış Denetimi (2026-12-22)

Tam ayrıntı ve kategorize edilmiş sonuç tablosu `docs/STAGE_13D_TECHNICAL_PLAN.md`'nin EK-22
bölümünde. Bu turda hâlâ gerçek klavye/fare/ikinci-makine testi gerektiren, bu yüzden "Test
edilmedi" / "Manuel kabul ertelendi" olarak işaretlenen maddeler:

- **Gerçek iki-client (host + bağımsız ikinci Unity client süreci) multiplayer entegrasyon
  testinin TAMAMI** — inşa/sökme/yön değiştirme, ortak bakiye/yetkilerin client ekranında
  görünümü, host-otoriteli üretimin client ekranında doğru/akıcı görünmesi, remote RPC
  serialization/deserialization, dolu-hat sökme + ürün sahipliğinin client tarafından
  deneyimlenmesi, eşzamanlı işlemlerin GERÇEK iki ayrı süreçten gelmesi, late join/reconnection'ın
  GERÇEK ikinci bir oyuncu tarafından deneyimlenmesi, player disconnect'in host ekranında
  görülmesi, host oturumu kapanışının client ekranında görülmesi. **Teknik engel**: bu oturumun
  araç setinde (Unity MCP + Bash/PowerShell + tarayıcı araçları) `MultiplayerConnectionUI`'ın
  host/client seçimi + IP girişi + bağlan düğmesini headless/komut-satırı argümanıyla tetikleyen
  hiçbir mekanizma kodda yok, ve ikinci bir native pencereyi (bir standalone build'in penceresini)
  sürecek bir computer-use/ekran-kontrol aracı bu oturumda YOK. `com.unity.multiplayer.playmode`
  paketi (Unity'nin editör-içi sanal çoklu-oyuncu test paketi) KURULU DEĞİL — kurulması bu testi
  editör içinden mümkün kılabilir, ama yeni bir paket eklemek CLAUDE.md'nin "gereksiz paket
  eklenmez" kuralı gereği kullanıcının kendi kararı olmalı.
- `ExecuteBuildOnServerCore`'un `SpawnAndSyncChain`'in KENDİSİ (BuildChain başarılı olduktan
  SONRA, segment'ler zaten oluşmuşken/bazıları zaten spawn olmuşken) başarısız olduğu özel dalı
  — gerçekçi bir canlı tetikleyici bulunamadı, sadece kod incelemesiyle doğrulandı (aynı
  foreach+Despawn/Destroy deseni `PlaceModule`/`BuildChain` seviyesinde canlı kanıtlandığından
  risk düşük değerlendiriliyor).
- `PackingStation.TryPack`/`ShippingZone.TryDeliver`'ın kendi UI-tetiklemeli akışının bu turda
  AYRICA canlı tetiklenmesi — sahnede eşleşen bir `AssembledComponent` bulunamadı (Aşama 9'dan
  beri değişmeyen kod, `OrderManager`'ın kendi accept/pack-count/complete/reward döngüsü ayrıca
  canlı doğrulandığından risk düşük).
- Performansın GERÇEK, Editör-overhead'inden arındırılmış per-segment maliyet eğrisi — 6/56/106/
  206 segment ölçümleri Editör içinde yapıldı (~2.0-2.7ms/frame aralığında, ama bu ölçekte
  Editör'ün kendi gürültüsü ölçülebilir sinyali gölgeliyor); temiz bir sinyal için gerçek bir
  standalone (non-Editor) build'te ölçüm gerekir.
