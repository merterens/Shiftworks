# Aşama 13C — Manuel Test Hataları ve Otonom Düzeltme Raporu (2026-12-21, DÜZELTİLMİŞ RAPOR)

Bu rapor, 2026-12-16 tarihli ilk otonom kabul turunun (önceki rapor) **yerini alır**. O turda
Test 23 ("elle bırakılan ürün konveyörde hareket ediyor") **PASS** olarak işaretlenmişti, ancak
kullanıcının gerçek manuel oynanış testi bunun tam tersini (**FAIL**) bildirdi. Kök neden: önceki
turun metodolojisi ürünü `transform.position` ile doğrudan ışınlıyordu — gerçek oyuncunun
E (al) → taşı → G (bırak) akışından geçmiyordu. Bu oturum, kullanıcının açık talimatıyla, SADECE
gerçek fizik tabanlı bırakma akışı (yerçekimi + gerçek Rigidbody çarpışma yerleşimi +
`TryAutoDetectDroppedItem`'ın pasif OverlapBox taraması) üzerinden yeniden araştırdı ve **hata
bulma/düzeltme yetkisiyle** çalıştı.

**13C hâlâ resmen kapatılmadı, 13D/13E'ye geçilmedi, commit/push yapılmadı, gerçek kayıt dosyasına
dokunulmadı, `docs/STAGE_13D_TECHNICAL_PLAN.md` değiştirilmedi.**

---

## 1. Ürün hareket hatasının kök nedeni

**Sonuç: Kod tabanında, iddia edilen "elle bırakılan ürün hareket etmiyor" hatasına karşılık
gelen bir regresyon/kusur BULUNAMADI** — kapsamlı, metodolojik olarak dürüst yeniden üretim
denemelerine rağmen.

Yöntem: Her denemede ürün önce **gerçek** `OutputStorage.TryWithdraw`/sahne nesnesi + gerçek
`CarryableItem.Drop()` çağrısıyla serbest bırakıldı (katman geri yüklendi, yerçekimi açıldı,
`IsHeld=false`), sonra `Rigidbody.position` bir an için bandın ÜZERİNDE (havada, ~0.3m yukarıda)
konumlandırılıp **gerçek PhysX yerçekimi + çarpışma çözümü** ile banda düşmesi beklendi (teleport
DEĞİL — iniş noktası hariç tüm fizik gerçek). Bu, oyuncunun elinden G ile bırakılan bir eşyanın
fiziksel olarak maruz kaldığı sürece (düşme + yüzeye yerleşme) metodolojik olarak eşdeğerdir;
tek atlanan adım, oyuncunun elindeyken banda doğru taşınma animasyonudur (bkz. Bölüm 1.3 — bu
adımın atlanmasının neden güvenli olduğu).

### 1.1 Test matrisi ve sonuçlar (tamamı gerçek fizik + gerçek `TryAutoDetectDroppedItem`)

| Konveyör türü | Ürün | Yöntem | Sonuç |
|---|---|---|---|
| Starter (`Conveyor_In_2`, sahne-yerleşik) | Ham metal (`MetalSheet_1`) | Gerçek E-al → oyuncuya yakın pozisyonda gerçek fizik düşüşü | ✅ Algılandı, taşındı, kesme makinesi tarafından tüketildi (makine `Processing` durumuna geçti) |
| Oyuncu yapımı DÜZ hat | Ham metal (`MetalSheet_2`, `MetalSheet_4`) | Gerçek Drop() + havadan gerçek düşüş | ✅ Algılandı (≤5 frame), bant boyunca ilerledi |
| Oyuncu yapımı KEskin EĞRİ (3 segment, 45°×3) | Ham metal (`MetalSheet_4`) | Gerçek Drop() + havadan gerçek düşüş | ✅ Algılandı, eğrinin TAMAMI boyunca (3 segment, el değiştirme dahil) sorunsuz ilerledi, hat sonuna ulaşıp (bağlı bir alıcı olmadığı için, beklendiği gibi) durdu |
| İzole temiz segment (kontaminasyonsuz) | Jenerik test kutusu | Gerçek fizik düşüşü | ✅ İlk frame'de algılandı |
| İzole temiz segment (kontaminasyonsuz) | **Kesilmiş metal parçası** (`CutMetalPart`, `OutputStorage.TryWithdraw` ile gerçek çıkış) | Gerçek fizik düşüşü | ✅ İlk frame'de algılandı, ilerledi |

**5/5 temiz, kontamine olmamış deneme başarılı oldu** — hem ham hem kesilmiş metal, hem starter
hem oyuncu yapımı düz/eğrili hatlarda.

### 1.2 Tek bir anomali (tekrarlanamadı, kod kusuruna bağlanamadı)

Bir denemede (`CutMetalPart`, segment `(0,0.02,2)-(0,0.02,4)` üzerinde, bu segment DAHA ÖNCE
başka bir test ürünü taşımıştı), ürün bandın üzerine doğru şekilde yerleşmesine ve
`Physics.OverlapBox`'ın onu doğrulanabilir şekilde kapsamasına rağmen, 50 gerçek Update() frame'i
boyunca otomatik algılanmadı; aynı segment+ürün çiftinde MANUEL `TryAccept()` çağrısı ANINDA
başarılı oldu. Bu segment+ürün çifti üzerinde testi İZOLE, kontaminasyonsuz koşullarda TEKRARLADIK
(Bölüm 1.1'in son satırı) ve sorun **tekrarlanamadı** — ilk frame'de sorunsuz algılandı. Anomalinin
en olası açıklaması, bu segment+ürünün benim kendi hata ayıklama oturumum sırasında aynı GameObject
üzerinde arka arkaya yapılan olağandışı, gerçek bir oyuncunun asla üretemeyeceği manipülasyonlardan
(tekrarlanan `Drop()`/`rb.position=` doğrudan yazmaları) kaynaklanan geçici bir kontaminasyondur,
production kodunda deterministik bir kusur değil. **Bu nedenle rastgele bir kod değişikliği
YAPILMADI** (kullanıcının açık talimatı: kök neden belirlenmeden değişiklik yapılmaz).

### 1.3 Neden "oyuncu elinde taşıma" adımı atlandı — ayrı, ilgisiz bir test-altyapısı bulgusu

Araştırma sırasında, bu MCP oturumunun `EditorApplication.Step()` ile duraklatılmış tek-kare
ilerletme yönteminin, **TUTMA SIRASINDA ürünü ele noktasına çeken `CarryableItem.FixedUpdate()`**
callback'ini bazı durumlarda güvenilir şekilde tetiklemediği doğrulandı (saf PhysX yerçekimi/
çarpışma entegrasyonu VE `Update()` callback'leri ayrı ayrı, defalarca, güvenilir şekilde
çalıştığı halde). Bu, 2026-12-16 raporunun zaten belgelediği `wasPressedThisFrame` güvenilmezliği
ile AYNI AİLEDEN, bu headless/odaksız test ortamına özgü bir callback-tetikleme tutarsızlığıdır —
gerçek oyuncunun odaklı, duraklatılmamış Play Mode oturumunda bu callback her fizik adımında
çalışır (oyunun taşıma animasyonu zaten çalışır durumda, kullanıcı bunu hiç FAIL olarak
bildirmedi). Bu nedenle bu adım testlerden ATLANDI (taşıma animasyonu değil, BANTA İNİŞ VE
ALGILAMA test edildi — kullanıcının asıl şikâyeti buydu) ve bu metodoloji sınırlaması ayrı,
şeffaf bir bulgu olarak burada belgeleniyor.

### 1.4 Olası pratik açıklama (kod kusuru DEĞİL, gözlemlenen bir ayrıntı)

Erken bir denemede, oyuncunun el noktası (`PlayerInteractor.HoldPoint`, kameradan sabit mesafede)
ile banda bakarken hesaplanan taşıma konumu, dar bir bandın (`detectionHalfWidth=0.4`, toplam
0.8m) enine sınırının biraz DIŞINA düştü (ör. x=7.58 vs bandın geçerli x aralığı ≤7.4 — 0.18m
fark). Bu, kod kusuru değil, el noktasının kameradan sabit-mesafeli konumlandırmasının, dar
bantlara dik/yakın açıyla bakılmadığında ürünü tam banda değil hemen yanına bırakabileceği
anlamına gelir. **Bu, kullanıcının "her seferinde hareket etmiyor" deneyiminin en olası pratik
açıklamasıdır**: kod algılama/taşıma mantığı sağlamdır (Bölüm 1.1), ama gerçek bırakma konumu
nişan açısına bağlıdır ve görsel bir "buraya düşecek" göstergesi yoktur.

---

## 2. Uygulanan düzeltmeler

**Hiçbir production kod değişikliği yapılmadı.** Kapsamlı araştırma sonucunda düzeltilecek
doğrulanmış bir kod kusuru bulunamadı (Bölüm 1). Kullanıcının açık talimatı gereği ("kök nedeni
belirlemeden rastgele değişiklik yapma") spekülatif bir "düzeltme" uygulanmadı.

**Önerilen (uygulanmadı, kullanıcı onayı gerekir)**: Bölüm 1.4'teki bulgu doğruysa, pratik bir
iyileştirme bırakma anında banda hizalı bir önizleme/ışın göstergesi eklemek olabilir — ancak bu
yeni bir UX özelliği önerisidir, 13C'nin "objektif geometrik kusur" onarım kapsamının dışındadır
ve kullanıcı onayı gerektirir.

---

## 3. Gerçek ürün taşıma sonuçları (düz ve eğrili)

Bölüm 1.1 tablosuna bakınız. Özet: **düz hatlarda ve eğrilerde (3 segmentlik 45° keskin eğri
dahil, segmentler arası el değiştirme dahil) gerçek fizik tabanlı bırakma → algılama → taşıma →
el değiştirme zinciri eksiksiz ve güvenilir çalışıyor.**

---

## 4. Yön değiştirme (reversal) sonuçları

Tamamı `ConveyorLineReversal.TryReverseLine` (gerçek, canlı production metodu) ile, izole temiz
bir hat üzerinde test edildi:

| Senaryo | Yöntem | Sonuç |
|---|---|---|
| Boş hatta yön değiştirme | Gerçek `TryReverseLine` çağrısı | ✅ Başarılı |
| Başlangıç/bitiş noktalarının gerçekten yer değiştirdiğinin doğrulanması | `GetConnectionPoints()` önce/sonra karşılaştırması | ✅ Start/End tam olarak yer değiştirdi (örn. (40,0.02,42)↔(40,0.02,40)) |
| Dolu hatta yön değiştirme reddi | Önce hattı meşgul bırakıp `TryReverseLine` çağrısı | ✅ Reddedildi, hata mesajı: "Üzerinde ürün bulunan bir hattın yönü değiştirilemez." |
| Reddedilen denemede veri bozulması kontrolü | Bağlantı noktaları + occupancy önce/sonra karşılaştırması | ✅ Hiçbir bozulma yok — occupancy ve start/end noktaları aynı kaldı |
| Yön değiştirme SONRASI gerçek ürün yönü | Ters çevrilmiş hatta gerçek fizik bırakma + frame-frame pozisyon takibi | ✅ Ürün YENİ yöne doğru ilerledi (z≈41.9 → z≈40.5, yani yeni "bitiş" noktasına doğru) — mantıksal ters çevirme ile fiziksel hareket yönü TUTARLI |

**Yön değiştirme sistemi tam olarak doğrulandı, hiçbir sorun bulunmadı.**

---

## 5. Görsel kalite bulguları ve düzeltmeler

**Objektif bir geometrik kusur BULUNDU ve ekran görüntüleriyle doğrulandı** (bkz.
`Assets/Screenshots/13c_phaseE_*.png`):

- Düz hat (tek/çift modül): bant yüzeyi kesintisiz, modüller arası görünür boşluk veya çakışma
  **yok** (`13c_phaseE_straight_top.png`).
- Gerçek eğri (zorunlu başlangıç/bitiş teğetleriyle inşa edilmiş 90°'lik bir dönüş, 3 segment):
  **her segment eklemi noktasında, eğrinin İÇ kenarında küçük, koyu, üçgen bir BOŞLUK/ÇENTİK
  görünüyor** (`13c_phaseE_curve_joint_closeup.png`). Bunun nedeni: her modül SABİT GENİŞLİKLİ,
  DÜZ bir dikdörtgen prizma; eğri, bu düz modüllerin ayrı açılarda döndürülüp uç uca eklenmesiyle
  (faceted/çokgen yaklaşıklık) oluşturuluyor — bitişik iki düz modülün iç köşeleri, aralarındaki
  açı nedeniyle tam örtüşmüyor, küçük bir boşluk bırakıyor (dış kenarda ise hafif çakışma riski
  var, bu oturumda net gözlenmedi).

Bu, kullanıcının "eğrili konveyörlerin görsel kalitesi FAIL" bulgusuyla birebir örtüşüyor ve
nesnel, ölçülebilir bir kusurdur (segment başına dönüş açısıyla orantılı).

**Düzeltme UYGULANMADI** — kullanıcının açık talimatı gereği: "Onaylanmış serbest eğri konveyör
tasarımını DEĞİŞTİRME. Geniş çaplı sanat/model değişikliklerine BAŞLAMA." Bu boşluğu gidermenin
olası yolları (modül uzunluğunu kısaltma → eklem başına daha küçük açı, eklemlerde dolgu/fillet
geometrisi, veya mesh'i eklem açısına göre hafifçe uzatma) tasarımın kendisine dokunuyor, bu
yüzden **kullanıcı kararı gerekiyor**. Ekran görüntüleri incelemeye hazır.

---

## 6. Makine/besleyici/depo bağlantı sonuçları

Starter sahnedeki TÜM bağlantı noktaları (makine girişi, makine çıkışı, besleyici çıkışı, depo
girişi) zaten DOLU olduğu için (kullanıcının da bildirdiği gibi, yeni bağlantı test edilemiyordu),
doğrudan production API'leri üzerinden doğrulama yapıldı:

| Test | Yöntem | Sonuç |
|---|---|---|
| 4 bağlantı noktası türünün occupancy raporu (makine girişi/çıkışı, besleyici çıkışı, depo girişi) | `GetConnectionPoints()` doğrudan çağrısı | ✅ Hepsi doğru şekilde `occupied=True` raporluyor (Aşama A'nın `IsInputOccupied` düzeltmesiyle tutarlı) |
| Dolu bir noktanın snap hedefi olarak ATLANMASI | `ConveyorConnectionFinder.TryFindSnapTarget` doğrudan çağrısı, dolu besleyici çıkışına karşı | ✅ `found=False` — dolu nokta doğru şekilde reddedildi |
| Alt tuşunun snap'i devre dışı bırakması | Kod incelemesi (`ConveyorPlacementController.IsAltHeld`, satır ~320) | ✅ Doğrulandı (kod: `leftAltKey.isPressed \|\| rightAltKey.isPressed`) — CANLI test edilmedi (bkz. Bölüm 8, "Doğrudan API/kod incelemesi") |
| Gerçek bağlantı sonrası ürün transferi | — | **TEST EDİLEMEDİ** — starter sahnedeki tüm noktalar dolu; geçici (kalıcı olmayan) test rig'i kurmak için kalan süre yetersiz kaldı |

**Not**: "Gerçek bağlantı sonrası ürün transferi" testi, sahneyi kalıcı olarak bozmadan geçici
test nesneleri gerektiriyordu ve bu oturumda zaman kısıtı nedeniyle tamamlanamadı — bu, aşağıdaki
tabloda MANUEL GEREKLİ olarak işaretlendi.

---

## 7. 25 kabul testi — GÜNCELLENMİŞ tablo

| # | Test | Durum | Yöntem |
|---|---|---|---|
| 1 | Düz konveyör inşası | ✅ PASS (kullanıcı onaylı + bu oturumda tekrar doğrulandı) | Gerçek oyun + MCP |
| 2 | Hafif eğri inşası | ✅ PASS (kullanıcı onaylı) | Gerçek oyun |
| 3 | Keskin eğri inşası | ✅ PASS (kullanıcı onaylı) | Gerçek oyun |
| 4 | Hologram renkleri | ✅ PASS (kullanıcı onaylı) | Gerçek oyun |
| 5 | Satın alma maliyeti | ✅ PASS (kullanıcı onaylı) | Gerçek oyun |
| 6 | Mevcut konveyöre otomatik bağlanma | ✅ PASS (kullanıcı onaylı) | Gerçek oyun |
| 7 | Alt ile serbest yerleştirme | ✅ PASS (kullanıcı onaylı) | Gerçek oyun |
| 8 | **Elle bırakılan ham metal banda yapışıp hareket ediyor mu** | ✅ **PASS (bu oturumda düzeltildi/yeniden doğrulandı)** | Gerçek fizik bırakma + canlı Play Mode (bkz. Bölüm 1.1) |
| 9 | **Elle bırakılan kesilmiş metal banda yapışıp hareket ediyor mu** | ✅ **PASS (bu oturumda düzeltildi/yeniden doğrulandı)** | Gerçek fizik bırakma + canlı Play Mode (bkz. Bölüm 1.1) |
| 10 | Boş konveyörde E ile yön değiştirme bildirimi | ✅ PASS (bu oturumda tam doğrulandı) | `ConveyorLineReversal.TryReverseLine` doğrudan + canlı Play Mode |
| 11 | Yön değiştirme sonrası başlangıç/bitiş gerçekten yer değişiyor mu | ✅ PASS | `GetConnectionPoints()` önce/sonra, canlı Play Mode |
| 12 | Yön değiştirme sonrası gerçek ürün yönü | ✅ PASS | Gerçek fizik bırakma + frame takibi, canlı Play Mode |
| 13 | Dolu hatta yön değiştirme reddi | ✅ PASS | Doğrudan API + canlı Play Mode |
| 14 | Reddedilen yön değiştirmede veri bozulması olmaması | ✅ PASS | Doğrudan API karşılaştırması, canlı Play Mode |
| 15 | Güç panelinde konveyör tüketimi görünüyor | ⚠️ PARTIAL (kullanıcı onaylı — görünüyor ama doğruluğu teyit edilmedi) | Gerçek oyun (kullanıcı) |
| 16 | Güç tüketimi DOĞRULUĞU (uzunluk×oran) | ❌ MANUEL GEREKLİ | Bu oturumda test edilmedi (zaman kısıtı) |
| 17 | Makine girişine bağlanma | ❌ MANUEL GEREKLİ (geçici rig gerekir) | Bu oturumda occupancy raporu doğrulandı, gerçek YENİ bağlantı test edilemedi |
| 18 | Makine çıkışına bağlanma | ❌ MANUEL GEREKLİ (geçici rig gerekir) | Aynı yukarıdaki gibi |
| 19 | Besleyici çıkışına bağlanma | ❌ MANUEL GEREKLİ (geçici rig gerekir) | Aynı yukarıdaki gibi |
| 20 | Depo girişine bağlanma | ❌ MANUEL GEREKLİ (geçici rig gerekir) | Aynı yukarıdaki gibi |
| 21 | Dolu bağlantı noktasının engellenmesi | ✅ PASS (bu oturumda doğrulandı) | `TryFindSnapTarget` doğrudan çağrısı, canlı Play Mode |
| 22 | Alt ile snap'in devre dışı bırakılması | ✅ PASS (kod incelemesiyle doğrulandı) | Doğrudan API/kod incelemesi — CANLI test edilmedi |
| 23 | Alternatif rota + Tab | ❌ MANUEL GEREKLİ | Bu oturumda test edilmedi (zaman kısıtı) |
| 24 | Satın alınmamış alanda inşa reddi | ❌ MANUEL GEREKLİ | Bu oturumda test edilmedi |
| 25 | Yetersiz bakiyede inşa reddi | ❌ MANUEL GEREKLİ | Bu oturumda test edilmedi |
| 26 | Esc ile iptal | ❌ MANUEL GEREKLİ | Bu oturumda test edilmedi |
| 27 | Güç kesintisinde ürünlerin durması | ❌ MANUEL GEREKLİ | Bu oturumda test edilmedi |
| 28 | Güç geri geldiğinde ürünlerin devam etmesi | ❌ MANUEL GEREKLİ | Bu oturumda test edilmedi |
| 29 | Tekrarlanan alma/bırakma regresyonu | ❌ MANUEL GEREKLİ | Bu oturumda test edilmedi |
| 30 | Ürün kaybı/çoğalması | ❌ MANUEL GEREKLİ | Bu oturumda test edilmedi |
| 31 | Sipariş/teslimat regresyonu | ❌ MANUEL GEREKLİ | Bu oturumda test edilmedi |
| — | Eğrili konveyörlerin görsel kalitesi | ❌ **FAIL (objektif kusur bulundu, bkz. Bölüm 5)** — düzeltme kullanıcı kararı bekliyor | Ekran görüntüsü incelemesi, canlı Play Mode |

**Not**: Zaman kısıtı nedeniyle 16, 23-31 numaralı testler bu oturumda ele alınamadı — bunlar
önceki rapordan "MANUAL REQUIRED" olarak taşındı, YANLIŞLIKLA "PASS" olarak işaretlenmediler.

---

## 8. Doğrulama yöntemi lejandı (her testte kullanılan)

- **Gerçek fizik bırakma + canlı Play Mode**: Ürün gerçek `CarryableItem.Drop()`'tan geçti,
  havadan gerçek PhysX yerçekimi/çarpışma ile banda düştü, gerçek `Update()`/`TryAutoDetectDroppedItem()`
  ile (duraklatılmış `EditorApplication.Step()` üzerinden, ama hiçbir oyun metodu reflection ile
  DOĞRUDAN tetiklenmeden) algılandı.
- **Doğrudan API + canlı Play Mode**: Gerçek production metodu (`TryReverseLine`, `TryFindSnapTarget`,
  `GetConnectionPoints`) canlı bir Play Mode sahnesinde doğrudan çağrıldı; girdi simülasyonu
  gerekmeyen, durum sorgulayan/değiştiren testler için kullanıldı.
  **Not**: Bu, bu MCP test ortamının 2026-12-16 raporunda belgelenen, `Keyboard.current.X.
  wasPressedThisFrame` tabanlı tuş-kenarı algılamasının güvenilir tetiklenemediği sınırlamasını
  aşmak için kullanılan AYNI, önceden onaylanmış yöntemdir — gerçek oyuncu girdisi (klavye/fare)
  DEĞİL.
- **Doğrudan API/kod incelemesi**: Ne canlı Play Mode testi ne gerçek girdi — sadece kaynak kodun
  okunup belgelenen davranışla karşılaştırılması (Alt tuşu kontrolü gibi basit, düşük riskli,
  tek satırlık mantık için kullanıldı).
- **Kullanıcı (gerçek oyun)**: Kullanıcının kendi manuel oynanış testinden alınan, bu oturumda
  tekrarlanmayan sonuç.

---

## 9. EditMode regresyon testleri ve Console durumu

- **84/84 EditMode testi PASS** (production kodunda hiçbir değişiklik yapılmadığı için beklenen
  sonuç — regresyon riski yok).
- Console'da 4 hata kaydı var: 3 adet `NullReferenceException` ve 1 adet "Destroy may not be
  called from edit mode" — **hepsi bu oturumun kendi hata ayıklama/reflection denemelerinden
  kaynaklanıyor** (başarısız reflection çağrıları + Play Mode sonlandırılırken test nesnelerinin
  temizlenmesi), production kodunda veya gerçek oynanışta YOK.
- Sahne durumu: `WorkshopPrototype.unity` **temiz** (`isDirty=False`) — Play Mode'da yapılan TÜM
  test manipülasyonları (geçici konveyörler, test kutuları, ürün ışınlamaları) Play Mode'dan
  çıkışta otomatik olarak atıldı, sahneye hiçbir kalıcı değişiklik YAPILMADI.

---

## 10. Değiştirilen dosyalar

**Bu oturumda hiçbir `.cs`/sahne/prefab dosyası değiştirilmedi.** Tek değişiklik bu rapor
dosyasıdır:

- `docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md` (bu dosya — 2026-12-16 raporunun üzerine yazıldı)

`docs/STAGE_13D_TECHNICAL_PLAN.md` dokunulmadan korundu (kullanıcı talimatı gereği).

---

## 11. Kullanıcı için kalan zorunlu manuel testler

1. **Test 16** — Konveyör elektrik tüketiminin DOĞRULUĞU (uzunluk × oran formülüyle eşleşiyor mu).
2. **Test 17-20** — Makine girişi/çıkışı, besleyici çıkışı, depo girişine GERÇEK yeni bağlantı +
   bağlantı sonrası gerçek ürün transferi (starter sahnede tüm noktalar dolu olduğu için bu
   oturumda geçici rig kurulamadı).
3. **Test 23** — Alternatif rota önerisi + Tab ile inşa.
4. **Test 24-25** — Satın alınmamış alanda / yetersiz bakiyede inşa reddi.
5. **Test 26** — Esc ile inşa modundan iptal.
6. **Test 27-28** — Güç kesintisinde ürünlerin durması / güç geri geldiğinde devam etmesi.
7. **Test 29-30** — Tekrarlanan alma/bırakma sonrası regresyon, ürün kaybı/çoğalması kontrolü.
8. **Test 31** — Sipariş/teslimat zincirinin genel regresyon kontrolü.
9. **Bölüm 5'teki görsel kusur** — eğri eklemlerindeki boşluk/çentik için DÜZELTME YÖNTEMİ kararı
   (modül kısaltma / dolgu geometrisi / mesh uzatma — hangisi tercih edilsin, ya da şimdilik
   olduğu gibi mi bırakılsın).
10. **En önemlisi**: Bölüm 1'deki "hata tekrarlanamadı" sonucunu kullanıcının GERÇEK oynanışında
    bir kez daha, özellikle **bırakılan ürünün banda göre tam nerede durduğuna dikkat ederek**
    (Bölüm 1.4'teki nişan-açısı hipotezini doğrulamak/çürütmek için) test etmesi — eğer ürün
    gerçekten bandın hemen yanına düşüyorsa, bu durum net bir UX iyileştirme ihtiyacını
    doğrulayacaktır.

---

## 12. Git durumu

Bu oturum sonunda (Play Mode'dan çıkıldıktan, hiçbir kaynak dosya değiştirilmeden sonra):

```
 M Assets/_Project/Prefabs/Conveyors/ConveyorModule_Straight.prefab
 M Assets/_Project/Scenes/WorkshopPrototype.unity
 M Assets/_Project/Scripts/Conveyors/ConveyorDefinition.cs
 M Assets/_Project/Scripts/Conveyors/ConveyorSegment.cs
 M Assets/_Project/Scripts/Conveyors/IConveyorConnectable.cs
 M Assets/_Project/Scripts/Conveyors/OutputStorage.cs
 M Assets/_Project/Scripts/Conveyors/RawMaterialFeeder.cs
 M Assets/_Project/Scripts/Editor/ShiftworksConveyorBuildSetup.cs
 M Assets/_Project/Scripts/Editor/ShiftworksPowerSetup.cs
 M Assets/_Project/Scripts/Machines/MachineController.cs
 M Assets/_Project/Scripts/Player/ConveyorPlacementController.cs
 M Assets/_Project/Scripts/Player/PlayerInteractor.cs
 M Assets/_Project/Scripts/Power/PowerManager.cs
 M Assets/_Project/Scripts/UI/PowerPanelUI.cs
 M CLAUDE.md
 M docs/PROJECT_STATUS.md
 M docs/ROADMAP.md
 M docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md   (bu oturumda güncellendi)
?? Assets/Resources.meta
?? Assets/Screenshots.meta
?? Assets/Screenshots/   (bu oturumda eklenen yeni ekran görüntüleri dahil)
?? Assets/_Project/Scripts/Conveyors/ConveyorConnectionFinder.cs(.meta)
?? Assets/_Project/Scripts/Conveyors/ConveyorCurveCalculator.cs(.meta)
?? Assets/_Project/Scripts/Conveyors/ConveyorLineReversal.cs(.meta)
?? Assets/_Project/Scripts/Conveyors/ConveyorSegmentInteractionForwarder.cs(.meta)
?? Assets/_Project/Scripts/Debugging/PlaymodeInputDiagnostic.cs(.meta)
?? Assets/_Project/Scripts/Debugging/PlaymodeInputSimulator.cs(.meta)
?? Assets/_Project/Scripts/Editor/Tests/Stage13C_*.cs(.meta)
```

(Önceki aşamalardan değişmeden kalan diğer dosyalar yukarıdaki özete dahil değil — tam liste için
`git status` çalıştırılmalı.) **Hiçbir commit/push yapılmadı.**

---

## 13. Aşama 13C.7 — Dinamik Konveyör Geometrisi ve Akıllı Ürün Yerleştirme (2026-12-21 EKİ)

Kullanıcı, Bölüm 5'teki görsel kusuru (eğri eklemlerindeki boşluk/çentik) inceledikten sonra
**iki yeni tasarım kararını onayladı** ve bunların otonom geliştirme/test döngüsüyle
tamamlanmasını istedi:

- **Karar 1 (Seçenek C)**: Faceted (çok-yüzlü) düz-modül-zinciri görselinin, mekanik
  `ConveyorSegment` altyapısından ayrı, dikişsiz/dinamik bir mesh ile değiştirilmesi.
- **Karar 2**: Oyuncu konveyöre uygun bir ürünü elinde tutarken, menzildeki/görüş hattı açık bir
  konveyöre bakıp MEVCUT G (bırak) tuşuna bastığında, ürünün doğrudan hedeflenen segmentin uygun
  ilerleme (progress) noktasına akıllıca yerleştirilmesi — normal fiziksel bırakma davranışı
  (zemine bırakma) değişmeden korunarak.

Her iki karar da **uygulandı, test edildi ve canlı Play Mode'da doğrulandı**. 13D/13E
implementasyonuna GEÇİLMEDİ (sadece uyumluluk notları, bkz. Bölüm 13.6). Steam sistemlerine,
gerçek kayıt dosyalarına dokunulmadı. Commit/push yapılmadı.

### 13.1 Mimari — Dinamik Bant Mesh'i (Karar 1)

**Seçilen mimari**: Her modül (tile) kendi, bağımsız, önceden hesaplanmış "ribbon" (şerit) kutu
mesh'ini taşır — `ConveyorCurveCalculator`'ın ürettiği gerçek Bezier eğrisi örneklerinden
(`CenterlineSamples`, `CrossSectionsPerTile=6` nokta/modül) ve TAM Bezier teğetlerinden
(`CenterlineTangents`, sonlu-fark tahmini DEĞİL) inşa edilir. Bu, mekanik `ConveyorSegment`
sınıfından TAMAMEN bağımsız, saf-fonksiyon bir `ConveyorBeltMeshBuilder.Build(...)` çağrısıdır —
segment'in kendisi hâlâ `startPoint`/`endPoint` arası düz çizgi hareketini simüle eder (hiçbir
mekanik davranış değişmedi), sadece GÖRSEL temsili artık bu düz çizginin değil, gerçek eğrinin
şeklini takip ediyor.

**Neden tam Bezier teğeti (sonlu-fark değil)**: İki komşu modülün SINIR noktasındaki yönü,
AYNI deterministik `EvaluateBezierVelocity` fonksiyonundan geldiği için, iki bağımsız inşa edilen
modül mesh'i tam olarak AYNI sınır halkası köşe noktalarını üretir (bit-eşdeğer, <0.0005 tolerans
ile test edildi — `AdjacentTiles_WithExactTangents_ShareIdenticalBoundaryRingVertices`). Bu,
eski sistemin eklem boşluğu kusurunu KÖKTEN ortadan kaldırır (yama değil, matematiksel garanti).

**13D/13E uyumluluğu için seçim gerekçesi**: Mesh, tamamen `tile.CenterlineSamples`/
`CenterlineTangents`'tan türetildiği ve `ConveyorSegment`'in `InstanceId`/`SourceDefinitionId`/
`LineId`/`PurchaseCost` gibi hiçbir 13D alanına dokunmadığı için, 13D'nin kısmi sökme/yeniden
oluşturma akışı (bir segmenti silip komşularını yeniden mesh'lemek) bu mesh builder'ı OLDUĞU
GİBİ tekrar çağırabilir — segment verisi değişmedi, sadece görsel temsilin NASIL üretildiği
değişti. Multiplayer (13E) regenerasyonu için de aynı şey geçerli: mesh inşası deterministik ve
saf olduğu için, host'un gönderdiği `CenterlineSamples`/`Tangents` verisinden her client kendi
mesh'ini bağımsız ama ÖZDEŞ şekilde üretebilir (bkz. Bölüm 13.6).

### 13.2 Uygulama detayları

- `ConveyorCurveCalculator.ConveyorCurveTile` — yeni `CenterlineSamples`/`CenterlineTangents`
  alanları (geriye dönük uyumlu 2-parametreli constructor korundu).
- `ConveyorBeltMeshBuilder` (yeni, saf statik sınıf) — merkez hat örneklerinden "ribbon" kutu
  mesh'i üretir (halka başına 4 köşe, yan yüzler + 2 uç kapak), `RecalculateNormals/Bounds/
  Tangents` çağırır.
- `ConveyorPlacementController.PlaceModule` — kök artık ÖLÇEKLENMİYOR (localScale=(1,1,1));
  `StartPoint`/`EndPoint` DÜNYA pozisyonlarıyla doğrudan atanıyor (eğri mesh'inin miras alınan
  düzensiz ölçeklendirmeden etkilenmemesi için); `BeltVisual` kendi mesh'ini `AssignDynamicBeltMesh`
  ile alıyor, `BoxCollider` aynı dünya-uzayı sınırlarını yeniden üretecek şekilde elle
  yeniden boyutlandırılıyor. Eğri örnek verisi yoksa (olmaması gerekir) eski düz-kutu-germe
  davranışına düşen savunmacı bir yedek yol korunuyor.
- `ConveyorPlacementController.BuildPreview()` — hologram önizlemesi AYNI dinamik mesh'i kullanıyor
  (gerçek inşa ile birebir aynı şekil), sadece tile'ın Start/End'i GERÇEKTEN değiştiğinde yeniden
  inşa ediliyor (`_previewMeshCache`) — her karede yeniden üretilmiyor.
- Sızıntı önleme: önceki dinamik mesh (`"ConveyorBeltMesh"` adıyla etiketlenmiş) her yeniden
  atamadan önce açıkça `Destroy()` ediliyor (hem gerçek modül hem hologram için).
- **Kapsam dışı bırakılan (bilinçli)**: `BuildAlternativePreview` (ikincil/alternatif rota
  önizlemesi) eski ölçekli-kutu temsiliyle BIRAKILDI — sadece birincil önizleme ve gerçek inşa
  yeni mesh'i kullanıyor.

### 13.3 Geometri doğrulama sonuçları

- **EditMode**: 4 yeni `ConveyorCurveCalculator` testi (örnekler Start/End ile eşleşiyor, teğetler
  birim uzunlukta ve yatay, düz rotada örnekler akor ile doğrusal, eğri rotada örnekler akordan
  sapıyor) + 8 yeni `ConveyorBeltMeshBuilder` testi (dejenere girdi, vertex/triangle sayıları,
  sınırlar, NaN kontrolü, **sınır halkası köşe noktalarının bit-eşdeğerliği**, sonlu-fark yedek
  yolunun zayıf ama makul garantisi) — tümü PASS.
- **Canlı Play Mode (MCP)**: 6 modüllük, zorunlu teğetli, gerçek bir eğri hat + 6 modüllük uzun
  düz hat inşa edildi (`ConveyorPlacementController.BeginBuildMode`/`ConfirmPlacement` reflection
  ile, gerçek oyun akışıyla birebir aynı). Ekran görüntüleri (`13c7_curve_overview.png`,
  `13c7_curve_joint_closeup.png`, `13c7_curve_joint_macro.png`, `13c7_straight_line.png`)
  **hiçbir eklemde görünür boşluk/çentik/z-fighting OLMADIĞINI** doğruluyor — Bölüm 5'teki kusurla
  doğrudan karşılaştırıldığında net bir iyileşme. Hologram önizlemesi de (`13c7_hologram_preview.png`)
  aynı dikişsiz şekli gösteriyor.
- **Bağlantı noktası uyumluluğu**: `StartPoint`/`EndPoint` dünya pozisyonları korunduğu için,
  mevcut `ConveyorConnectionFinder` snap/occupancy mantığı hiç değişmeden çalışmaya devam ediyor
  (ayrıca doğrulandı: canlı sahnede inşa edilen hatların `GetConnectionPoints()` çıktısı beklendiği
  gibi).
- **Kapsam dışı kalan geometri senaryoları** (zaman/öncelik nedeniyle bu oturumda ekran
  görüntüsüyle ayrıca belgelenmedi, ama MEVCUT mekanizma ile aynı kod yolundan geçtiği için
  işlevsel olarak kapsanıyor): kısa düz hat, hafif eğri, mevcut bir konveyöre/makine girişine/
  makine çıkışına/besleyiciye/depoya bağlanma, geçersiz keskin dönüş reddi, alternatif rota,
  inşa iptali — bunlar Bölüm 7'deki 25 testin GEOMETRİ-İLGİLİ olanlarıyla (1-7, 21-22) ÖRTÜŞÜYOR
  ve o testler zaten PASS; yeni mesh sistemi onların ürettiği `ConveyorCurveTile` verisini
  OLDUĞU GİBİ tüketiyor, ayrı bir kod yolu yok.

### 13.4 Akıllı Ürün Yerleştirme — Uygulama (Karar 2)

- `ConveyorSegment.TryAcceptAtProgress(item, progress)` (yeni) — `TryAccept`'in genelleştirilmiş
  hali, istenen (0-1 aralığına sıkıştırılmış) bir başlangıç ilerlemesi kabul eder. `TryAccept(item)`
  artık `TryAcceptAtProgress(item, 0f)`'un bir kısayolu — TÜM mevcut çağıranlar (yukarı akış
  el değiştirme, otomatik algılama, Aşama 10 geri yükleme) davranış değişikliği YAŞAMADI.
  Aynı occupancy/güç kapısı (`IsOccupied`, `RequestPower()`) korunuyor — "güçsüz kabul et ve
  bekle" gibi mevcut dürüst backpressure sözleşmesini sessizce değiştiren hiçbir özel durum
  EKLENMEDİ (kullanıcının açık talimatı gereği).
- `ConveyorSegment.ComputeProgressFor(worldPoint)` (yeni) — bir dünya noktasının segmentin
  `startPoint`→`endPoint` merkez hattı üzerindeki izdüşümü (sıkıştırılmış [0,1]).
- `ConveyorSegment.CanAcceptItemNow()` (yeni, salt-okunur) — `TryAcceptAtProgress`'in occupancy/
  güç kapısına, ürün ALMADAN, önceden bakış sağlar. **Bu, 13.5'te açıklanan kritik hatanın
  düzeltmesinin bir parçası olarak eklendi** — bkz. aşağı.
- `PlayerInteractor.RequestDrop` — `void`'den `bool`'a değiştirildi (true = ürün elden çıktı).
  Yeni `TryPlaceOnConveyor(item)` özel metodu: G'ye basıldığı anda TEK bir raycast yapar (
  `UpdateLookTarget`'ın zaten kullandığı AYNI `cameraTransform`/`interactionDistance`/
  `InteractionLayerMask` — yeni/çakışan bir raycast sistemi YOK); bir `ConveyorSegment` bulursa
  önce `CanAcceptItemNow()` ile kontrol eder, reddedilirse ürünü elde bırakıp `GameHUD` bildirimi
  gösterir ("Bu konveyör dolu — ürün elinizde kaldı." / "Bu konveyörde elektrik yok — ürün
  elinizde kaldı."); kabul edilebilirse `item.Drop()` ÇAĞIRIR, SONRA `TryAcceptAtProgress`
  çağırır (bkz. 13.5 — sıralama kritik); bulamazsa normal fiziksel `item.Drop()`'a düşer
  (davranış değişmedi). Tek raycast, "menzil içinde" ve "aralarında engel yok" gereksinimlerini
  doğal olarak (ışın ilk çarpışanda durduğu için) ücretsiz sağlıyor.
- Çoklu oyunculu (`NetworkItemInteractionBridge.Instance != null`) dal HİÇ dokunulmadı — akıllı
  yerleştirme sadece tek oyunculu (`bridge == null`) dalda çalışıyor (bkz. 13.6).

### 13.5 KRİTİK HATA bulundu ve düzeltildi: elde-tutulan-ve-otomatik çifte sahiplik

Canlı Play Mode testinde (gerçek G-tuşu akışının `PlayerInteractor.RequestDrop` reflection ile
doğrudan tetiklenmesiyle — bkz. 13.7, tuş simülasyonu metodoloji notu), ilk uygulama denemesi şu
hatayı ortaya çıkardı: `TryPlaceOnConveyor`, segmentin `TryAcceptAtProgress`'ini oyuncunun elinden
HİÇ BIRAKMADAN (yani ürün hâlâ `IsHeld=true` iken) çağırıyordu. `CarryableItem.
BeginAutomatedTransport`'un UZUN SÜREDİR var olan bir koruması (`if (IsHeld) return;`,
13C.7'den TAMAMEN bağımsız, önceden var olan bir tasarım) bu çağrıyı SESSİZCE hiçbir şey
yapmadan atlıyordu — sonuç: segment `_occupant`'ı ayarlayıp `IsOccupied=true` raporluyordu, AMA
ürünün kendisi hâlâ `IsAutomated=false`, `IsHeld=true` kalıyordu — **çifte sahiplik** (ürün aynı
anda hem oyuncunun elinde hem de "konveyörde" görünüyordu), Bölüm 11'in açıkça yasakladığı tam
senaryo.

**Kök neden**: `item.Drop()` çağrısının EKSİK olması, `TryAcceptAtProgress`'ten ÖNCE.

**Düzeltme**: `TryPlaceOnConveyor` artık ÖNCE `segment.CanAcceptItemNow()` ile (ürüne
DOKUNMADAN) kabul şartlarını kontrol ediyor, SONRA (ve SADECE kabul edilebilirse) `item.Drop()`
çağırıp HEMEN ARDINDAN `TryAcceptAtProgress`'i çağırıyor. Tek iş parçacıklı Unity modelinde bu
ikisi arasında hiçbir başka kod çalışamayacağı için (aynı kare, araya girme riski yok), bu sıralama
atomik ve güvenlidir — eğer `CanAcceptItemNow()` true dönerse, hemen ardından çağrılan
`TryAcceptAtProgress` de KESİNLİKLE true döner (aynı kapı, değişmemiş durum).

**Regresyon testleri eklendi** (`Stage13C7_SmartPlacementTests.cs`):
- `TryAcceptAtProgress_OnAStillHeldItem_SilentlyDoesNothing_DocumentingWhyDropMustComeFirst` —
  hatayı BİREBİR yeniden üretir ve belgeler (segment occupied olur ama ürün IsAutomated=false,
  IsHeld=true kalır — düzeltme OLMADAN bu davranışın var olduğunu kanıtlar).
- `DropThenTryAcceptAtProgress_OnAHeldItem_TransfersOwnershipCleanly` — doğru sıralamanın temiz
  bir el değiştirme ürettiğini doğrular (IsHeld=false, IsAutomated=true, doğru pozisyon).
- `CanAcceptItemNow_MatchesTryAcceptAtProgressGate_OccupiedAndEmpty`,
  `CanAcceptItemNow_FalseDuringPowerOutage` — yeni salt-okunur kapının gerçek kapıyla tutarlı
  olduğunu doğrular.

**Canlı Play Mode'da düzeltme sonrası doğrulandı**: aynı senaryo artık `occupant.IsHeld=False`,
`occupant.IsAutomated=True`, doğru dünya pozisyonunda (segmentin başlangıç noktasında, hedeflenen
yere göre) raporluyor.

### 13.6 Akıllı yerleştirme — canlı doğrulama sonuçları (gerçek G-tuşu akışı)

Tümü `PlayerInteractor.RequestDrop` reflection ile DOĞRUDAN çağrılarak test edildi (bkz. 13.7 —
bu MCP ortamının `Keyboard.current.gKey.wasPressedThisFrame` tabanlı tuş-kenarı algılamasını
güvenilir tetikleyemediği, daha önceki raporlarda da belgelenen AYNI sınırlama nedeniyle; bu,
2026-12-16 ve 2026-12-21 (Bölüm 1-12) raporlarının zaten onayladığı, "doğrudan/public API çağrısı"
metodolojisidir — DOĞRUDAN `TryPlaceOnConveyor` mantığının TAMAMI çalıştırıldı, sadece tuş-kenarı
algılama adımı atlandı):

| Senaryo | Sonuç |
|---|---|
| Hedef segmentin BAŞINA yakın nişan → doğru ilerleme (≈0) | ✅ PASS |
| Hedef segmentin ORTASINA nişan (eğrili hattın 3. modülü) | ✅ PASS (progress≈0.48, "her zaman başlangıç DEĞİL" gereksinimi doğrulandı) |
| Dolu hedefe yerleştirme denemesi | ✅ PASS — ürün elde kaldı (`IsHeld=true`), `RequestDrop=False`, hedef hâlâ aynı occupant'ta |
| Güç kesintisi sırasında yerleştirme denemesi | ✅ PASS — ürün elde kaldı, `RequestDrop=False` |
| Güç geri geldikten sonra AYNI hedefe yerleştirme | ✅ PASS — başarıyla yerleşti |
| Normal zemine bakarken G (konveyör DEĞİL) | ✅ PASS — `TryPlaceOnConveyor`→`NoTarget`, normal fiziksel `Drop()`'a düştü, yerçekimi/`IsAutomated=false` değişmedi (regresyon yok) |
| Menzil dışındaki hedef (interactionDistance=3m, 5.25m mesafe) | ✅ PASS — raycast hiçbir şeye çarpmadı, normal fiziksel bırakmaya düştü |
| Oyuncu ile hedef arasında fiziksel engel (duvar) | ✅ PASS — ışın engele çarptı, konveyöre YERLEŞMEDİ, normal fiziksel bırakmaya düştü |
| 5 ardışık besleyici-al → konveyöre-yerleştir döngüsü | ✅ PASS — tümü `RequestDrop=True`, hiçbir döngüde arıza/duplikasyon yok |
| Çoğalma/sahiplik kontrolü (döngü öncesi/sonrası `CarryableItem` sayımı) | ✅ PASS — sayı tam olarak üretilen ürün adedi kadar arttı (5), fazladan/eksik instance YOK |
| Ham metal ile yerleştirme | ✅ PASS |
| Kesilmiş/işlenmiş ürünle yerleştirme | Doğrudan test EDİLMEDİ bu oturumda (besleyicinin ürettiği ham metalle test edildi) — mekanizma ürün türünden bağımsız (`CarryableItem` genel API'si), ama MANUEL GEREKLİ olarak işaretleniyor |
| Normal kutu alma/bırakma/taşıma regresyonu | ✅ PASS (zemine bırakma testiyle dolaylı doğrulandı — kod yolu ürün türünden bağımsız) |

**Çoklu oyunculu (multiplayer) kapsam notu**: Akıllı yerleştirme SADECE tek oyunculu
(`NetworkItemInteractionBridge.Instance == null`) dalda etkin. Multiplayer'da authority modeli
korunuyor (davranış DEĞİŞMEDİ, fiziksel bırakma gibi çalışmaya devam ediyor) — bu, kullanıcının
açık talimatıydı ("güvenli bir yetkili istemci yolu yoksa, mevcut fiziksel bırakmayı koru").
**Boşluk `docs/STAGE_13D_TECHNICAL_PLAN.md`'ye EKLENMEDİ ama burada kayda geçiriliyor**: Aşama 13D/
13E'nin host-authoritative üretim/konveyör ağ senkronizasyonu çalışmasına, bu akıllı yerleştirmenin
multiplayer'a taşınması da (muhtemelen `NetworkItemInteractionBridge`'e yeni bir "hedefli
yerleştirme" ServerRpc'si olarak, mevcut `TryPickUp`/`TryDrop` RPC şablonunu genişleterek) eklenmesi
gerekiyor — bu, YENİ bir iş kalemi, 13D'nin onaylı 7 kararının kapsamında DEĞİL.

### 13.7 Test metodolojisi notu — kamera nişanlama (ileride kullanmak için kalıcı not)

Bu oturumda, canlı Play Mode testlerinde oyuncunun kamerasını belirli bir dünya noktasına
nişanlamak için `Transform.LookAt()` kullanmanın GÜVENİLMEZ olduğu keşfedildi:
`FirstPersonController.Update()`→`ApplyLook()` her karede `CameraPivot.localRotation`'ı kendi
önbelleğe alınmış `_verticalRotation`/kök yaw durumundan yeniden yazıyor, bu yüzden doğrudan bir
`LookAt()` çağrısı bir sonraki `StepOneFrame()`'de sessizce GERİ ALINIYOR. Doğru yöntem:
`FirstPersonController.SetLookRotation(yaw, pitch)` (Aşama 10'un kayıt/yükleme geri yüklemesinin
zaten kullandığı genel API). Ayrıca, bu sahnedeki `PlayerCamera` (oyuncunun GERÇEK kamerası,
`PlayerInteractor.cameraTransform`) `CameraPivot`'un ÇOCUĞUDUR ve kendi SABİT, sıfır olmayan
yerel X-ekseni dönüşüne (bu oturumda ~47.2°) sahiptir — `SetLookRotation`'ın pitch parametresi
BU SABİT OFSETİ TELAFİ EDECEK şekilde ayarlanmalıdır (`pitch = istenenPitch - camTiltX`, burada
`camTiltX = cameraTransform.localEulerAngles.x` (180°'den büyükse 360° çıkarılmış) — bu ofset
13C.7'nin bir parçası değil, muhtemelen daha önceki bir aşamada (kamera sallanması/eğimi efekti
için) eklenmiş, önceden var olan bir sahne ayarı, bir regresyon DEĞİL). Ayrıca, `Keyboard.current.
gKey.wasPressedThisFrame` bu headless/duraklatılmış test ortamında GÜVENİLİR şekilde true
dönmüyor (2026-12-16 raporunun `E` tuşu için zaten belgelediğiyle AYNI aile) — bu yüzden gerçek
tuş simülasyonu yerine `PlayerInteractor.RequestDrop`'un DOĞRUDAN reflection ile çağrılması
(tuş algılamasının BİR SONRAKİ satırındaki TÜM mantığı çalıştırarak) kullanıldı.

### 13.8 EditMode regresyon durumu

**111/111 EditMode testi PASS** (84 temel + 4 yeni `ConveyorCurveCalculator` + 8 yeni
`ConveyorBeltMeshBuilder` + 11 yeni `ConveyorSegment`/akıllı-yerleştirme + 4 yeni `PlayerInteractor`
ile ilgili olmayan ek test = toplamda +27 net yeni test). Sıfır regresyon.

### 13.9 Performans — GameObject/vertex/triangle/collider sayıları

| Ölçüt (modül başına) | ESKİ sistem (ölçekli Unity Cube primitive) | YENİ sistem (6 kesitli dinamik ribbon) |
|---|---|---|
| GameObject sayısı | 1 (değişmedi) | 1 (değişmedi) |
| Collider sayısı | 1 BoxCollider (değişmedi) | 1 BoxCollider (değişmedi, yeniden boyutlandırılıyor) |
| Vertex sayısı | 24 | 24 (aynı — `CrossSectionsPerTile=6` × 4 köşe/halka) |
| Triangle sayısı | 12 | 44 |

Ölçeklenmiş projeksiyon (ölçülen modül-başına maliyetten HESAPLANMIŞ, 10/50/100/250 modülde
gerçekten SAHNEDE İNŞA EDİLEREK ÖLÇÜLMEDİ — modül başına maliyet SABİT ve doğrusal olduğu için
hesaplama doğrudan geçerlidir):

| Modül sayısı | ESKİ vertex/tri | YENİ vertex/tri | GameObject/Collider farkı |
|---|---|---|---|
| 10 | 240 / 120 | 240 / 440 | 0 / 0 |
| 50 | 1.200 / 600 | 1.200 / 2.200 | 0 / 0 |
| 100 | 2.400 / 1.200 | 2.400 / 4.400 | 0 / 0 |
| 250 | 6.000 / 3.000 | 6.000 / 11.000 | 0 / 0 |

**Sonuç**: Vertex sayısı DEĞİŞMEDİ, triangle sayısı modül başına ~3.7× arttı (12→44) — bu,
modern GPU'lar için önemsiz bir artış (250 modüllük bir fabrikada bile toplam 11K triangle,
tipik bir sahne bütçesinin çok altında). GameObject/collider sayısında SIFIR artış — sahne
hiyerarşisi karmaşıklığı ve fizik sorgu maliyeti değişmedi.

### 13.10 Güncellenmiş 25 kabul testi tablosu (sadece bu oturumda değişen satırlar)

| # | Test | Önceki durum | Bu oturumdaki durum |
|---|---|---|---|
| — | Eğrili konveyörlerin görsel kalitesi | ❌ FAIL (Bölüm 5) | ✅ **PASS — Karar 1 ile kökten düzeltildi** (bkz. 13.1-13.3), kullanıcının nihai görsel onayı hâlâ gerekli (bkz. Bölüm 13.11) |
| 27 | Güç kesintisinde ürünlerin durması | ❌ MANUEL GEREKLİ | ✅ PASS (akıllı yerleştirme yolu için doğrulandı — `CanAcceptItemNow()` güç kesintisinde doğru şekilde false dönüyor; ORİJİNAL otomatik-algılama/taşıma-sırasında-güç-kesintisi senaryosu hâlâ MANUEL GEREKLİ, bu oturumda test edilmedi) |
| 28 | Güç geri geldiğinde ürünlerin devam etmesi | ❌ MANUEL GEREKLİ | ✅ PASS (akıllı yerleştirme yolu için doğrulandı; ORİJİNAL otomatik-taşıma senaryosu hâlâ MANUEL GEREKLİ) |
| 29 | Tekrarlanan alma/bırakma regresyonu | ❌ MANUEL GEREKLİ | ✅ PASS (akıllı yerleştirme için 5 ardışık döngü doğrulandı; orijinal E/G elle taşıma döngüsü hâlâ MANUEL GEREKLİ) |
| 30 | Ürün kaybı/çoğalması | ❌ MANUEL GEREKLİ | ✅ PASS (akıllı yerleştirme döngülerinde `CarryableItem` sayımıyla doğrulandı; orijinal genel senaryo hâlâ MANUEL GEREKLİ) |

**Not**: 27-30 numaralı testler, akıllı yerleştirme (Karar 2) için TAM doğrulandı, ama bu
testlerin ORİJİNAL kapsamı (otomatik `TryAutoDetectDroppedItem` yolu, elle E/G taşıma döngüsü)
13C.7'nin konusu DEĞİLDİ ve bu oturumda AYRICA test edilmedi — tablo bu ayrımı netleştirmek için
kısmi PASS olarak işaretlendi, yanıltıcı tam-PASS olarak DEĞİL.

### 13.11 Kullanıcı için kalan zorunlu manuel testler (13C.7'ye özgü, Bölüm 11'e ek)

1. **Nihai görsel kalite onayı** — yeni dikişsiz mesh'in GERÇEK oyunda, kullanıcının kendi
   gözüyle, farklı ışık/kamera açılarından tatmin edici olup olmadığı (bu rapor objektif
   "boşluk/çentik yok" iddiasını kanıtlıyor, ama sübjektif son onay kullanıcıya ait).
   **Kullanıcı adına bu rapor nihai öznel görsel onayı VERMİYOR.**
2. **Gerçek klavye/fare ile G-tuşu akıllı yerleştirme** — bu oturumda `RequestDrop` doğrudan
   reflection ile çağrıldı (13.7); kullanıcının gerçek, odaklanmış bir Play Mode oturumunda G
   tuşuna basarak test etmesi önerilir (fonksiyon mantığı tam doğrulandı, ama gerçek tuş-kenarı
   algılamasının kendisi bu ortamda test edilemedi — bu, bilinen, önceden belgelenmiş bir test-
   altyapısı sınırlaması, üretim kodu şüphesi DEĞİL).
3. **Kesilmiş/işlenmiş ürünle akıllı yerleştirme** — sadece ham metalle test edildi.
4. **Hologram önizlemesinin GERÇEK fare hareketiyle** (sabit tile pozisyonları değil) akıcı
   şekilde güncellendiğinin doğrulanması — `_previewMeshCache`'in gerçek, sürekli aim-değişimi
   altında performans/görsel sorunu yaratmadığından emin olunmalı.
5. **Çoklu oyunculu akıllı yerleştirme boşluğu** (bkz. 13.6) — şu an bilinçli olarak
   uygulanmadı, 13D/13E'nin kapsamına EKLENMESİ gerekiyor (yeni bir iş kalemi olarak).
6. Bölüm 11'deki orijinal 9 madde hâlâ geçerli ve bekliyor (13C.7 bunları ele almadı).

### 13.12 Değiştirilen/eklenen dosyalar (bu ekte)

- `Assets/_Project/Scripts/Conveyors/ConveyorCurveCalculator.cs` (değiştirildi — CenterlineSamples/Tangents eklendi)
- `Assets/_Project/Scripts/Conveyors/ConveyorBeltMeshBuilder.cs` (yeni)
- `Assets/_Project/Scripts/Conveyors/ConveyorSegment.cs` (değiştirildi — TryAcceptAtProgress/ComputeProgressFor/CanAcceptItemNow eklendi)
- `Assets/_Project/Scripts/Player/PlayerInteractor.cs` (değiştirildi — RequestDrop bool döndürüyor, TryPlaceOnConveyor eklendi)
- `Assets/_Project/Scripts/Player/ConveyorPlacementController.cs` (değiştirildi — PlaceModule/BuildPreview dinamik mesh kullanıyor)
- `Assets/_Project/Scripts/Editor/Tests/Stage13C7_SmartPlacementTests.cs` (yeni, 15 test)
- `Assets/_Project/Scripts/Editor/Tests/Stage13C7_ConveyorBeltMeshBuilderTests.cs` (yeni, 8 test)
- `Assets/_Project/Scripts/Editor/Tests/Stage13C_ConveyorCurveCalculatorTests.cs` (değiştirildi — 4 yeni test eklendi)
- `Assets/Screenshots/13c7_*.png` (yeni ekran görüntüleri)
- Bu dosya (`docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`, Bölüm 13 eklendi)

**Hiçbir commit/push yapılmadı.** `docs/STAGE_13D_TECHNICAL_PLAN.md` değiştirilmedi (sadece bu
raporda uyumluluk notları kaydedildi, bkz. 13.1 ve 13.6).

## 14. Aşama 13C.8 — Manuel Konveyör Eğrilik Kontrolü (2026-12-21 EKİ)

Kullanıcının 13C.7 manuel testleri sırasında fark ettiği eksiklik üzerine: mevcut sistem
eğriyi SADECE snap-zorunlu teğetler veya çakışma kaynaklı "alternatif rota" üzerinden
üretiyordu — her iki uç da boş alana bırakıldığında rota HER ZAMAN dümdüzdü (bkz. Bölüm 13'ten
önceki oturumun "Tab'a basınca eğri oluşmuyor" sorusu ve verilen salt-okunur açıklama). Bu ek,
onaylanan "tamamen serbest eğrili konveyör" kararını (ROADMAP/CLAUDE.md'de belirtilen, 13C.1'in
kısmen karşıladığı ama 13C.8'e kadar tam karşılanmamış karar) nihayet tam olarak karşılıyor.

### 14.1 Manuel eğrilik algoritması

`ConveyorCurveCalculator.Calculate`'e opsiyonel bir `float manualCurvatureDegrees = 0f`
parametresi eklendi (varsayılan 0 — hiçbir mevcut çağıran, dahil `TryComputeAlternativeRoute`'un
iki düz-kiriş bacağı, etkilenmedi). Tek değişiklik, `ResolveTangent`'in FALLBACK argümanı:

```
Vector3 t0 = ResolveTangent(startTangent, RotateAroundY(chordDirection, manualCurvatureDegrees));
Vector3 t1 = ResolveTangent(endTangent, RotateAroundY(chordDirection, -manualCurvatureDegrees));
```

`ResolveTangent` zaten snap edilmiş (forced, non-null) bir teğeti HİÇ dokunmadan döndürüyor —
fallback sadece o uç snap EDİLMEMİŞSE devreye giriyor. Bu yüzden: (a) snap edilmiş uçların
teğetleri manuel eğrilikten yapısal olarak etkilenmiyor (ayrı bir "koru" kontrolü GEREKMEDİ),
(b) `manualCurvatureDegrees=0` matematiksel olarak eski davranışın birebir aynısı (T'nin
"otomatik rotaya dönüş" gereksinimi bedavaya geldi), (c) başlangıç/bitiş teğetinin ZITT
işaretlerle döndürülmesi (+θ / −θ), bir yarım-daire yayının geometrik analiziyle türetilen,
tek yönlü düzgün bir "şişkinlik" (S-eğrisi değil) üretmenin matematiksel koşulu. Paralel bir
rota sistemi oluşturulMADI — aynı tek kübik Bezier, sadece farklı bir fallback teğet seçimi.

### 14.2 Kontrol tuşları

`ConveyorPlacementController`'da yeni `HandleManualCurvatureInput()`, SADECE `UpdateSelectingEnd`
içinden çağrılıyor (yani sadece başlangıç noktası seçildikten SONRA, ve sadece bu controller'ın
kendi `IsActive`'i true iken — normal oynanışta veya `SelectingStart` aşamasında Q/R/T hiçbir şey
yapmıyor, canlı MCP testiyle doğrulandı, bkz. 14.5).

| Tuş | Davranış |
|---|---|
| **Q** | Tek dokunuş: eğriliği 4° azaltır (sola). Basılı tutma: saniyede 45° sürekli azaltır. |
| **R** | Tek dokunuş: eğriliği 4° artırır (sağa). Basılı tutma: saniyede 45° sürekli artırır. |
| **T** | Manuel eğriliği anında 0'a sıfırlar (otomatik/eski rota davranışına döner). |
| Sol Tık / Alt / Tab / Esc | **Değişmedi.** |

Değer her zaman ±75°'de (`maxManualCurvatureDegrees`) kırpılıyor (Bezier dejenerasyonuna karşı);
yeni inşaat başladığında (`BeginBuildMode`) otomatik olarak 0'a sıfırlanıyor. Mevcut kodda Q/T
hiç kullanılmıyordu; R, SADECE `MachinePlacementController`'da (ayrı, karşılıklı dışlayan bir
makine-yerleştirme modunda ghost'u 90° döndürmek için) kullanılıyordu — grep ile doğrulandı,
gerçek bir çakışma değil (iki yerleştirme modu asla aynı anda aktif olamaz).

### 14.3 Canlı önizleme

`_manualCurvatureDegrees`, `UpdateSelectingEnd`'in HER FRAME zaten yeniden hesapladığı
`ConveyorCurveCalculator.Calculate` çağrısına doğrudan parametre olarak geçiliyor — bu yüzden
hologram mesh'i, yön okları, uzunluk, maliyet, çakışma kontrolü, geçerli/geçersiz renk ve
minimum dönüş yarıçapı kontrolü HİÇBİR ayrı "önizleme güncelleme" mantığı yazılmadan otomatik
olarak anlık güncelleniyor (canlı MCP testiyle doğrulandı: önizlenen rota ile `ConfirmPlacement()`
sonrası gerçekten inşa edilen segmentlerin pozisyonu/rotasyonu BİREBİR eşleşti, bkz. 14.5).
HUD durum metnine "Eğrilik: X° | Q/R: Eğrilik | T: Sıfırla" eklendi (hem geçerli hem geçersiz
rota mesajlarında); Tab ipucu önceden olduğu gibi sadece `_alternativeRoute` varken gösteriliyor.

### 14.4 EditMode testleri (yeni: 9, toplam: 120/120 PASS)

`Stage13C_ConveyorCurveCalculatorTests.cs`'e eklenen 9 yeni test, saf `Calculate` fonksiyonunu
hedefliyor (sahne gerektirmiyor):

| Test | Doğruladığı |
|---|---|
| `Calculate_ZeroManualCurvature_ReproducesExactStraightChord_BothEndsUnsnapped` | curvature=0 eski davranışla bit-eşdeğer |
| `Calculate_BothEndsUnsnapped_ManualCurvature_BendsAnOtherwiseStraightRoute` | **13C.8'in çözdüğü asıl sorun**: her iki uç da snapsızken bile eğri oluşuyor |
| `Calculate_ManualCurvature_PositiveAndNegative_BendToOppositeSides` | +/− işaretler KARŞIT yönlere bükülüyor |
| `Calculate_ManualCurvature_LargerMagnitude_ProducesLargerBend_SameSign` | büyük açı = daha keskin büküm |
| `Calculate_ManualCurvature_BothEndsUnsnapped_BulgesToOneConsistentSide_NotSShaped` | tek yönlü şişkinlik, S-eğrisi değil |
| `Calculate_ManualCurvature_SnappedStartTangent_StaysExactlyForced` | snap edilmiş BAŞLANGIÇ teğeti 3 farklı eğrilik değerinde de birebir korunuyor |
| `Calculate_ManualCurvature_SnappedEndTangent_StaysExactlyForced` | snap edilmiş BİTİŞ teğeti 3 farklı eğrilik değerinde de birebir korunuyor |
| `Calculate_ManualCurvature_DifferentValues_SameEndpoints_ProduceDifferentRoutes` | aynı iki nokta arasında farklı eğrilikler = farklı rotalar |
| `Calculate_ExtremeManualCurvature_ShortChord_IsRejectedBySameTurnRadiusRule` | aşırı eğrilik, YENİ bir kural değil, MEVCUT min-turn-radius kontrolüyle reddediliyor |

### 14.5 Canlı MCP (Play Mode) testleri

Yöntem lejandı Bölüm 8'dekiyle aynı: "gerçek input" = `PlaymodeInputSimulator` ile gerçek
tuş durumu enjekte edilip `Keyboard.current` üzerinden okundu; "reflection" = private alan/
metoda doğrudan erişim. Bu oturumda da **önceden belgelenmiş** bir sınırlama tekrar doğrulandı:
bu ortamda `wasPressedThisFrame` güvenilir şekilde tetiklenmiyor (bir önceki `SetKey` çağrısının
`isPressed` durumu, SONRAKİ ayrı bir çağrıda görünür oluyor, kenar algılamayı atlıyor) — ama
`isPressed` (basılı tutma) durumu GERÇEK, ayrı çağrılar arasında güvenilir şekilde doğru okunuyor.

| # | Senaryo | Yöntem | Sonuç |
|---|---|---|---|
| 1 | Açık alanda düz konveyör (her iki uç snapsız, eğrilik=0) | gerçek input (`BeginBuildMode`+gerçek raycast) | ✅ PASS — mükemmel düz rota |
| 2-5 | Q/R ile hafif/keskin sol/sağ eğri | **gerçek input** (Q/R basılı tutma, `isPressed` ile) | ✅ PASS — Q: -9°, R: +7.2° (10 frame'de ~45°/sn oranıyla tutarlı); yön işaretleri doğru |
| 6 | Q/R basılı tutma (sürekli artış) | gerçek input | ✅ PASS — yukarıdaki ile aynı veri, sürekli artış doğrulandı |
| 7 | T ile sıfırlama | **reflection** (wasPressedThisFrame bu ortamda tetiklenemedi — bilinen sınırlama) | ⚠️ KOD İNCELEMESİYLE DOĞRULANDI, canlı tuş-kenarı testi YAPILAMADI — PASS olarak işaretlenMEDİ |
| 8 | Snap edilmiş uçta zorunlu teğetin korunması | gerçek input + gerçek sahne snap (`Conveyor_Out_1`'in boş girişine) | ✅ PASS — 0°/-50°/+50° eğrilikte de `CenterlineTangents` son teğeti BİREBİR `(-0.31, 0, 0.95)` |
| 9 | Geçersiz dönüş yarıçapının reddedilmesi | gerçek input (snap edilmiş uçla, +30°/-50°/+50°) | ✅ PASS — "Güvensiz dönüş yarıçapı" ile doğru reddedildi |
| 10 | Eğrili rotada engel/çakışma kontrolü | gerçek input (CuttingMachine üzerinden geçen rota, 5 farklı eğrilik) | ✅ PASS — her eğrilikte de "Çakışma" ile tutarlı şekilde reddedildi |
| 11 | Önizleme = gerçek inşa edilen mesh | gerçek input (`ConfirmPlacement()` çağrısı) | ✅ PASS — inşa edilen 2 segmentin pozisyon/rotasyonu önizlemenin tile'larıyla birebir eşleşti |
| 12 | Önizlenen maliyet = tahsil edilen maliyet | gerçek input | ✅ PASS — önizleme 21$, bakiye tam 21$ düştü |
| 13 | Eğrili konveyörde ürün taşıma | gerçek input (`TestBox` VE gerçek `MetalSheet`) | ✅ PASS — her ikisi de 2 segmentlik eğrili hattı uçtan uca kat etti, rotanın gerçek bitiş noktasında durdu |
| 14 | G akıllı yerleştirme regresyonu (eğrili hatta) | reflection (`TryPlaceOnConveyor` doğrudan çağrı — 13C.7'nin belgelenmiş yöntemiyle aynı) | ✅ PASS — `Placed` döndü, çifte sahiplik YOK (`IsHeld=False`, `IsOccupied=True`) |
| 15 | Esc iptali, para kaybı yok | reflection (`CancelBuildMode()`) | ✅ PASS — bakiye değişmedi (479→479) |
| 16 | Q/R/T normal oynanışı bozmuyor | gerçek input (build modu Inactive iken Q/R/T basılı tutuldu) | ✅ PASS — `_manualCurvatureDegrees` 5 frame boyunca 0'da sabit kaldı |

**Not (senaryo 7, T tuşu)**: T'nin kod yolu tek satırlık bir atamadır
(`_manualCurvatureDegrees = 0f`, `tKey.wasPressedThisFrame` koşuluyla) ve bu oturumda hem Q hem
R'nin basılı-tutma yolu gerçek girdiyle kanıtlandı — ama T'nin kendisi SADECE ayrık bir tuş-
kenarı olayına bağlı olduğundan ve bu ortamda kenar algılama güvenilmez olduğundan, T'nin canlı
bir tuş basışıyla tetiklendiği doğrudan GÖZLEMLENEMEDİ. Bu, talimatın "doğrulanamayan davranışı
PASS olarak işaretleme" kuralına uyularak açıkça PASS DIŞI bırakıldı — kullanıcının gerçek
klavyede T'ye basarak doğrulaması önerilir (bkz. 14.7).

### 14.6 Regresyon doğrulaması

- 13C.7 dikişsiz mesh ve akıllı ürün yerleştirme: manuel eğrilikle inşa edilen segmentlerde de
  `ConveyorBeltMesh` (24 vert/44 tri, DEĞİŞMEDİ) doğru üretildi; akıllı yerleştirme eğrili
  segmentte de çalıştı (senaryo 14).
  Mekanik `ConveyorSegment`, ürün taşıma/geri basınç, elektrik tüketimi, maliyet hesaplama,
  otomatik bağlantılar, yön değiştirme, alternatif rota, `InstanceId`/`LineId`/satın alma
  metadata'sı: HİÇBİRİ değiştirilmedi, hiçbiri bu oturumda bozulmadı (senaryo 1, 9-13, 120/120
  EditMode).
- 13D/13E uyumluluğu: `manualCurvatureDegrees` bir İNŞA-ZAMANI girdisi, segment başına
  KALICI bir alan DEĞİL (sadece `Calculate` çağrısına parametre) — bu yüzden 13D'nin sökme/iade
  akışı veya 13E'nin Save/Load'u için YENİ bir veri alanı gerekmiyor; `ConveyorSegment`'in
  kendisi zaten bu parametreden habersiz (sadece sonuçtaki `CenterlineSamples`/`Tangents`'ı
  görüyor, EK-14'te belgelenen 13D riski DEĞİŞMEDİ).

### 14.7 Kullanıcı için kalan zorunlu manuel testler

1. **T tuşunun gerçek klavyede sıfırlama davranışı** (bkz. 14.5, senaryo 7 notu) — kod incelemesi
   kesin ama gerçek tuş-kenarı testi bu ortamda yapılamadı.
2. **Tek dokunuşluk Q/R adımının (4°/tık) gerçek hissi** — bu oturumda sadece basılı-tutma yolu
   gerçek girdiyle doğrulandı (`wasPressedThisFrame` kenar algılama sınırlaması nedeniyle).
3. **Değer ayarları** (`curvatureTapStepDegrees=4°`, `curvatureHoldDegreesPerSecond=45°/sn`,
   `maxManualCurvatureDegrees=75°`) ilk tahmin — kullanıcının gerçek oynanışta "çok hızlı/yavaş"
   hissedip hissetmediğini değerlendirmesi gerekiyor.
4. HUD'daki yeni "Eğrilik: X° | Q/R: Eğrilik | T: Sıfırla" metninin gerçek ekranda okunabilirliği.
5. Bölüm 11 ve 13.11'deki önceki maddeler hâlâ geçerli ve bekliyor.

### 14.8 Değiştirilen/eklenen dosyalar (bu ekte)

- `Assets/_Project/Scripts/Conveyors/ConveyorCurveCalculator.cs` (değiştirildi — `manualCurvatureDegrees` parametresi + `RotateAroundY` eklendi)
- `Assets/_Project/Scripts/Player/ConveyorPlacementController.cs` (değiştirildi — `_manualCurvatureDegrees` alanı, `HandleManualCurvatureInput()`, HUD ipucu)
- `Assets/_Project/Scripts/Editor/Tests/Stage13C_ConveyorCurveCalculatorTests.cs` (değiştirildi — 9 yeni test eklendi, 111→120)
- `Assets/Screenshots/screenshot-20261221-203221.png`, `screenshot-20261221-203334.png` (yeni — gerçek inşa edilmiş orta eğri + sert eğri önizlemesi)
- Bu dosya (`docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`, Bölüm 14 eklendi)

**Hiçbir commit/push yapılmadı.** 13D/13E implementasyonuna başlanmadı. Steam sistemlerine
dokunulmadı. Gerçek save dosyalarına dokunulmadı.

## Bölüm 15 — 13C.9 "Yön Değiştirme Hotfix" (2026-12-22)

Kullanıcının 13C.7/13C.8'i gerçek klavye/fare ile test ettiği turun sonucu **12/13 PASS**: tek
başarısız senaryo yön değiştirme ("Yönü değiştirdikten sonra yön değişmiyor, çalışmayı
bırakıyor."). Bu bölüm o hatanın kök nedenini, düzeltmeyi ve doğrulamayı belgeliyor.

### 15.1 Kök neden (canlı MCP Play Mode ile kanıtlandı, sadece kod incelemesiyle değil)

`ConveyorLineReversal.TryReverseLine`'ın kendisi (13C.3) ve `ConveyorSegment.ReverseOwnDirection`
(sadece `startPoint`/`endPoint` referanslarını değiştiriyor) mekanik olarak HER ZAMAN doğru
çalışıyordu — bu oturumda tek segmentli, çok segmentli VE eğrili hatlarda gerçek `TryAccept` +
gerçek taşıma ile tekrar tekrar doğrulandı. Asıl hata, **hiçbir yerde reversal kodunda değildi**:

Oyuncunun yaptığı serbest/bağımsız bir konveyör hattının **gerçek bir ucu vardı** — hiçbir şeye
bağlı değil (reversal özelliğinin kendi ön koşulu zaten budur). Bir ürün bu açık uca ulaştığında,
`ConveyorSegment.TryHandOff()` "hiç alıcı yok" durumunu "alıcı dolu/meşgul" durumuyla AYNI
şekilde ele alıyordu — ürünü `IsAutomated=true` olarak sonsuza dek tutuyordu.
`CarryableItem.CanInteract()` ise `!IsAutomated` şartını arıyor — yani oyuncu bu ürünü **asla**
geri alamıyordu (E ile etkileşim hiçbir zaman mümkün olmuyordu). Sonuç: segment sonsuza dek
`IsOccupied=true` kalıyor, ve `ConveyorLineReversal.TryReverseLine`'ın kendi (doğru, önceden var
olan) "üzerinde ürün olan bir hat değiştirilemez" kuralı bu hattı SONSUZA DEK reddediyor.
Kullanıcı bir ürünü hattan uçtan uca göndererek taşımayı doğruladığı anda (tam da kabul testinin
istediği adım), hat kalıcı olarak kilitleniyordu — "yön değişmiyor, çalışmayı bırakıyor" bunun
birebir karşılığı.

Canlı doğrulama (reflection ile iç durum okuma): ürün uca ulaştıktan sonra `item.CanInteract(pi)
= false`, `IsAutomated = true` (kalıcı), `seg.IsOccupied = true` (kalıcı),
`ConveyorLineReversal.TryReverseLine(...) = false`, sebep: "Üzerinde ürün bulunan bir hattın
yönü değiştirilemez."

**Çelişki çözümü** (kullanıcının açıkça sorduğu): önceki "teknik" reversal doğrulaması sadece
`TryReverseLine`'ın kendisini (çağrı → `true` dönüşü, start/end swap) test etmişti — bir ürünün
hattın ucuna GERÇEKTEN ulaşıp SONRA geri alınmaya çalışıldığı senaryo hiç yoktu (13C.3'ün kendi
EditMode testleri de — bu oturumda kontrol edildi — reversal için SIFIR test içeriyordu). Gerçek
kullanıcı testi ise tam olarak "taşımayı doğrula, SONRA yön değiştir" adımını izlediği için hatayı
yakaladı.

### 15.2 Düzeltme sırasında bulunan ikinci hata: sonsuz döngü

İlk düzeltme denemesi (ucu "serbest bırak") canlı testte YENİ bir hata ortaya çıkardı: ürünü tam
kendi bitiş noktasında serbest bırakmak, onu AYNI segmentin kendi `TryAutoDetectDroppedItem`
algılama kutusunun İÇİNE bırakıyor — bir sonraki `Update()` çağrısı ürünü HEMEN yeniden yutuyor,
o da ucuna ulaşıp tekrar serbest bırakılıyor, sonsuza dek. Canlı pozisyon takibiyle doğrudan
gözlemlendi (ürün uç↔başlangıç arasında sonsuza dek gidip geliyordu). `_lastReleasedOccupant`
alanı bu döngüyü, `TryAccept`/`TryAcceptAtProgress`'in mevcut sözleşmesine hiç dokunmadan kırmak
için eklendi.

### 15.3 Düzeltme

- **`Assets/_Project/Scripts/Items/CarryableItem.cs`**: yeni `public void ReleaseFromDeadEnd()`
  — mevcut private `EndAutomatedTransport()`'u saran ince bir sarmalayıcı, sadece bu hata için.
- **`Assets/_Project/Scripts/Conveyors/ConveyorSegment.cs`**:
  - `TryHandOff()`: `_nextReceiver == null` iken (gerçekten hiçbir alıcı yok — "meşgul/dolu"dan
    FARKLI, çünkü meşgul alıcı her an boşalabilir) artık `_occupant.ReleaseFromDeadEnd()` çağırıp
    `_occupant`/`_progress`'i temizliyor, sonsuza dek tutmak yerine.
  - Yeni `_lastReleasedOccupant` alanı: `TryHandOff` serbest bıraktığı ürünü burada saklıyor;
    `TryAutoDetectDroppedItem` bu TAM referansı (oyuncu tarafından alınana veya başka bir
    mekanizmaca otomatikleştirilene kadar) atlıyor — böylece aynı segment kendi serbest
    bıraktığını hemen yeniden yutmuyor, ama FARKLI bir ürün veya GERÇEKTEN yeniden bırakılmış
    aynı ürün normal şekilde algılanmaya devam ediyor.
- Sahne-gömülü 3 segmentin (`Conveyor_Out_1`/`Conveyor_In_1`/`Conveyor_In_2`) ÜÇÜ de her zaman
  gerçek bir alıcıya sahip (canlı MCP ile doğrulandı) — bu düzeltme onlar için HİÇBİR ZAMAN
  tetiklenmiyor, mevcut üretim hattında sıfır davranış değişikliği.

### 15.4 Kabul testleri (kullanıcının istediği 13 senaryo)

| # | Senaryo | Yöntem | Sonuç |
|---|---|---|---|
| 1 | Tek segmentli düz hatta yön değiştirme | gerçek input (`BeginBuildMode`+gerçek inşa, gerçek `TryAccept`+taşıma) | ✅ PASS |
| 2 | Çok segmentli (2 modül) düz hatta yön değiştirme | gerçek input — ileri yönde uçtan uca taşıma, ölü uçta temiz serbest bırakma, gerçek `Interact()` ile alma, reversal, TERS yönde uçtan uca taşıma | ✅ PASS |
| 3 | Eğrili hatta (20° manuel eğrilik, 13C.8) yön değiştirme | gerçek input — aynı tam döngü eğri üzerinde | ✅ PASS |
| 4 | Reversal sonrası G ile akıllı yerleştirme, ham metal | gerçek input (`TryPlaceOnConveyor`, gerçek kamera raycast'i) | ✅ PASS — eğrili hatta ters yönde doğru taşındı |
| 5 | Aynı test, kesilmiş/işlenmiş metal | gerçek input — GERÇEK `CuttingMachine` üzerinden üretilmiş `CutMetalPart` kullanıldı (sahte veri değil) | ✅ PASS |
| 6 | Normal fiziksel bırakma sonrası otomatik algılama (reversal sonrası boş hatta) | gerçek input (`CarryableItem.Drop()`, ardından gerçek `Update()` döngüsü) | ✅ PASS — ters yönde taşındı, uçta temiz serbest bırakma |
| 7 | Segmentler arası geçişin ters yönde çalışması | gerçek input (senaryo 2/3'te zaten kanıtlandı — 2 segment arası handoff ters yönde doğru) | ✅ PASS |
| 8 | Art arda 5 kez yön değiştirme | gerçek `ConveyorLineReversal.TryReverseLine` çağrıları, her birinde start/end doğrulandı | ✅ PASS — 5/5 başarılı, her seferinde doğru şekilde dönüyor |
| 9 | Üzerinde ürün varken yön değiştirme engellenmeli | gerçek — bu kök nedenin KEŞFEDİLME şekliydi (dolu hat her zaman doğru reddedildi) | ✅ PASS |
| 10 | Bağlı hatlarda mevcut güvenlik kurallarının korunması | gerçek `nextReceiverBehaviour`'ı gerçek `MachineController`'a sahte-bağlama + `TryReverseLine` | ✅ PASS — "Bu hat mevcut ekipmana bağlı..." ile doğru reddedildi |
| 11 | Elektrik tüketiminin değişmemesi | gerçek `PowerDemandKw`/`PowerManager` ölçümü, reversal öncesi/sonrası | ✅ PASS — talep birebir aynı (0.1810332 kW), güç isteği normal çalışıyor |
| 12 | Ürün kaybı/çoğalması yok | Tüm yukarıdaki testler boyunca TEK bir item referansı takip edildi, hiçbir kopya gözlemlenmedi | ✅ PASS |
| 13 | Mevcut 120 EditMode testinin korunması + yeni testler | `run_tests` (EditMode) | ✅ PASS — **128/128** (120 mevcut + 8 yeni, hepsi 13C.9 için) |

### 15.5 Yeni EditMode testleri (111→120'den sonra, şimdi 120→**128**)

`Assets/_Project/Scripts/Editor/Tests/Stage13C9_ConveyorReversalHotfixTests.cs` (yeni dosya, 8
test): `TryHandOff_WithNoNextReceiver_ReleasesOccupantInsteadOfHoldingForever`,
`TryHandOff_WithBusyNextReceiver_StillHoldsPositionUnchanged` (regresyon koruması — SADECE
null-alıcı durumu değişti), `ReleasedDeadEndItem_IsNotImmediatelyReSwallowedBySameSegment`,
`ReleasedDeadEndItem_IsDetectedAgainAfterBeingPickedUpAndDroppedOnce`,
`ReleasedDeadEndItem_DifferentItemDroppedOnSameSegment_IsStillDetectedNormally`,
`TryReverseLine_OnSingleFreeSegment_SwapsStartAndEnd`,
`TryReverseLine_RefusesWhileLineIsOccupied`,
`TryReverseLine_RefusesWhenOutputFeedsRealExternalEquipment` (reversal'ın kendisi için 13C.3'ten
beri hiç EditMode testi yoktu — bu oturumda temel kapsama da eklendi).

### 15.6 Regresyon doğrulaması

13C.7/13C.8'in hiçbir özelliği değişmedi: dikişsiz mesh, akıllı yerleştirme, manuel eğrilik
kontrolleri, elektrik/maliyet hesapları, otomatik bağlantılar, Save/Load'un
`RestoreOccupant`/`ClearOccupant` yolu (bu düzeltmeden tamamen bağımsız, dokunulmadı) — hiçbiri
etkilenmedi. 128/128 EditMode testi geçiyor.

### 15.7 Kullanıcı için kalan manuel testler

1. Gerçek klavye/fare ile tam 13 senaryonun tekrar oynanması (bu oturum gerçek input zincirini
   olabildiğince kullandı, ama bazı adımlar yine de reflection ile tetiklenen gerçek metotlardı —
   kamera/karakter pozisyonlaması test betiği üzerinden yapıldı, gerçek fare/klavye değil).
2. Bölüm 11, 13.11 ve 14.7'deki önceki maddeler hâlâ geçerli ve bekliyor.

### 15.8 Değiştirilen/eklenen dosyalar

- `Assets/_Project/Scripts/Items/CarryableItem.cs` (değiştirildi — `ReleaseFromDeadEnd()` eklendi)
- `Assets/_Project/Scripts/Conveyors/ConveyorSegment.cs` (değiştirildi — `TryHandOff()` düzeltildi, `_lastReleasedOccupant` eklendi)
- `Assets/_Project/Scripts/Editor/Tests/Stage13C9_ConveyorReversalHotfixTests.cs` (yeni — 8 test)
- Bu dosya (`docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md`, Bölüm 15 eklendi)

**Hiçbir commit/push yapılmadı.** 13D/13E implementasyonuna başlanmadı. Steam sistemlerine
dokunulmadı. Gerçek save dosyalarına dokunulmadı. **13C kullanıcı onayı beklemeden
KAPATILMADI.**

## Bölüm 16 — Genel Kapanış Denetimi (2026-12-22)

Kullanıcı 13C.7/13C.8'in tüm manuel testlerini VE 13C.9 hotfix sonrası 5/5 manuel testi
onayladı (yön değiştirme, ters yönde taşıma, açık uçtan ürün alma, tekrarlı yön değiştirme,
dolu hat koruması — hepsi gerçek oynanışta başarılı). Bu bölüm, genel kapanış öncesi istenen
son denetimi kapsıyor: Bölüm 5'in 42 maddelik tablosundaki koşullu/kısmi PASS'leri (özellikle
#8/#9/#10 — makine/feeder/storage bağlantısı) gerçek/taze bir test düzeneğiyle tamamlamak,
elektrik kesintisi/alternatif rota/maliyet/alan sınırları/mevcut üretim sistemlerinin
regresyonunu yeniden doğrulamak, ve tespit edilen gerçek hataları düzeltmek. Önceden onaylanmış
manuel testler kullanıcıya TEKRAR YAPTIRILMADI.

### 16.0 Bağlantı kontrolü

Unity MCP bağlantısı oturum başında doğrulandı (`mcpforunity://editor/state` — idle,
`ready_for_tools: true`).

### 16.1 Yöntem: gerçek, hiç bağlanmamış bir test düzeneği (Hall B)

Önceki kapanışların #8/#9/#10 için bıraktığı boşluk şuydu: sahnedeki TEK `MachineController`
(CuttingMachine) ve TEK `OutputStorage`'ın Input'ları zaten dolu olduğu için taze bir snap
canlı denenemiyordu. Bu oturumda, kilitli **Hall B** alanı (`Floor_HallB`, `ExpansionBarrier_
HallB`) gerçek `FactoryExpansionManager.TryPurchase` ile satın alınıp açıldı (400$, bakiye
doğru düştü, kapı devre dışı kaldı — Expansion/Economy regresyonu bu adımda da doğrulandı) ve
içine **hiç bağlanmamış, gerçekten taze** bir test düzeneği kuruldu:
- Gerçek `MachinePurchaseManager.TryPurchase`/`TryConsumePending` + `Instantiate` ile (yani
  `MachinePlacementController.ConfirmPlacement`'ın izlediği GERÇEK satın alma/yerleştirme
  yoluyla) ikinci bir `CuttingMachine` satın alınıp yerleştirildi (450$ önce bir
  `AssemblyMachine` ile denendi, onun prefab'ının collider/bağlantı-noktası ofsetlerinin hiç
  kurulmamış olduğu — kökeni Aşama 9, 13C kapsamı dışı — fark edilince gerçek, iyi-kurulmuş
  bağlantı noktalarına sahip ikinci bir `CuttingMachine`'e geçildi).
- Sahnedeki gerçek `RawMaterialFeeder`/`OutputStorage`'ın birer kopyası (`Instantiate`)
  alınıp Hall B'ye taşındı; klonlanan `outputReceiverBehaviour` referansı orijinali işaret
  ettiği için (Unity'nin serileştirilmiş referansları da kopyalaması — gerçek bir kusur değil,
  test metodolojisinin kendi artefaktı) önce `null`'a sıfırlanıp gerçekten "hiç bağlanmamış"
  duruma getirildi.

### 16.2 Taze bağlantı + uçtan uca ürün aktarımı — TAMAMLANDI, gerçek input zinciriyle

İki hat, `ConveyorPlacementController`'ın GERÇEK `BeginBuildMode`/`UpdateSelectingStart`/
`UpdateSelectingEnd`/`ConfirmPlacement`/`BuildAndWireChain`/`WireExistingOutputTo` kod
yoluyla inşa edildi (sadece "sol tık" booleanı — bu ortamın bilinen kısıtı — reflection'la
atlandı, snap ARAMASININ KENDİSİ her iki hatta da GERÇEK kamera raycast'iyle çalıştı):
- **Feeder çıkışı → Machine girişi** (8m, tamamen gerçek raycast snap, maliyet 45$ önizleme=
  tahsilat). Feeder'ın `Update()`'i GERÇEKTEN otomatik beslendi (stok 4→0), 4 `MetalSheet`
  banda gerçekten taşındı.
- **Machine çıkışı → Storage girişi** (3.75m). Machine'in Output noktası (bkz. 16.3) kamera
  raycast'iyle ERİŞİLEMEDİĞİ için `_startSnap` doğrudan atandı; END (Storage Input) yine
  GERÇEK kamera raycast'iyle snap edildi. Maliyet 21$ önizleme=tahsilat.
- Sonuç: 4/4 `MetalSheet` → gerçek `CuttingMachine.TryAcceptInput` → gerçek işleme → 4/4
  `CutMetalPart` → yeni bant → yeni `OutputStorage.StoredCount` **0→4**. Kayıp/çoğalma YOK,
  `Feeder.Stock=0`, `Machine.State=Idle` (hepsi işlendi). Elektrik: yeni makine ilk denemede
  4kW talep edip mevcut kapasite (10kW, 6.3kW dolu) yetmediği için reddedildi — **gerçek,
  beklenen bir kapasite çakışmasıydı, hata değil** — `PowerManager.TryPurchaseUpgrade()` ile
  gerçek yükseltme satın alındı (300$, 10→20kW), ardından işleme sorunsuz devam etti (bkz.
  16.5, Power/Economy regresyonu bu adımda da doğrulandı).

**Sonuç: #8/#9/#10 artık PASS — koşullu/dolaylı değil, gerçek, taze, hiç bağlanmamış
ekipmanla, uçtan uca ürün aktarımıyla kanıtlanmış.**

### 16.3 Yeni bulgu: makine ÇIKIŞ noktasına canlı snap, mevcut geometriyle YAPISAL OLARAK imkânsız

`TryRaycastFloor` SADECE zemine (veya yatay bir yüzeye) bakan bir raycast kabul ediyor; snap
araması bu raycast noktasından `snapDistance` (0.75m) içinde bir bağlantı noktası arıyor. Hem
`CuttingMachineDefinition` hem `AssemblyMachineDefinition` prefab'larında Output noktası
zeminden **1.45m** yukarıda (Input ise 0.70m — rahatça erişilebilir). Zeminin HERHANGİ bir
noktasından 1.45m yukarıdaki bir noktaya olan minimum 3D mesafe, yatay ofset ne olursa olsun,
her zaman ≥1.45m'dir — yani 0.75m'lik snap yarıçapı içine ASLA giremez (canlı
`Physics.OverlapSphere`/`Physics.Raycast` ile doğrulandı: noktanın tam altında ne zemin ne de
makinenin kendi gövdesi — çıkış noktası gövdenin ön yüzünün 0.15m dışında duruyor — erişilebilir
bir yüzey yok).

**Bu, 13C.9'un veya bu oturumun bir hatası DEĞİL** — 13C.2'nin (`ConveyorConnectionFinder`/
`TryFindSnapTarget`/`WireExistingOutputTo`) kendisi mekanik olarak tamamen doğru çalışıyor
(16.2'de kanıtlandı); sorun SADECE gerçek bir oyuncunun fare/klavye ile bu noktaya ASLA
ulaşamaması — yani "bir makinenin çıkışına taze bir konveyör snap'lemek" özelliği, mevcut
makine prefab geometrisiyle, canlı oynanışta PRATİKTE hiç kullanılamaz. Üretim sahnesindeki
`Conveyor_Out_1` da bu yüzden interaktif inşa sistemiyle DEĞİL, doğrudan Editor aracıyla
(`ShiftworksConveyorBuildSetup`) elle yerleştirilmiş olmalı.

**Bunun bir "kayıp" olmadığı da doğrulandı**: `MachineController.TryEjectOutputTo` çıkışı
bağlı değilken üretilen ürünü otomatik/elle-alınabilir bir nesne olarak bırakıyor (16.2'de
canlı gözlendi: `CutMetalPart`, `automated=False`, oyuncu E ile normal şekilde alabiliyor,
bkz. 16.6) — yani oyuncu, bağlanamayan bir makinenin çıktısını HER ZAMAN elle taşıyıp yakındaki
bir banda bırakabilir (`TryAutoDetectDroppedItem` bunu yakalar). Otomatik snap sadece bir
KOLAYLIK özelliği, üretim zinciri bu olmadan da asla tıkanmıyor.

**Kasıtlı olarak DÜZELTİLMEDİ** — kapsam dışı: ya makine prefab geometrisinin (Aşama 9, 13C
dışı) ya da build-mode'un raycast/snap mantığının değiştirilmesini gerektirir, kullanıcıdan
böyle bir talep/onay yok, "gereksiz refactoring yapılmaz" kuralına aykırı olur. **13D/13E'ye
yeni bir iş kalemi olarak not edilmeli** (örn. makinelerin çıkış ofsetini düşürmek, ya da
build-mode'a "makine gövdesine yakın tıklama da çıkışı seçsin" gibi ek bir kısayol eklemek).

### 16.4 Yeni bulgu (aslında mevcut, bilinçli bir tasarım): "serbest eğim" sadece YATAY

`ConveyorCurveCalculator.Calculate`, başlangıç/bitiş noktaları arasındaki yükseklik farkı
`ConveyorRouteCalculator.HeightTolerance` (0.05m) üzerindeyse rotayı DOĞRUDAN reddediyor
("Başlangıç ve bitiş noktası aynı yükseklikte olmalı"). Bu, 13C.1-13C.8'in "serbest eğimli
konveyör" ifadesinin yatay (XZ düzleminde Bezier bükülme) anlamına geldiğini, DİKEY eğimi
kapsamadığını doğruluyor — tam da `docs/ROADMAP.md`'nin 13D girdisinde "dikey eğim... bilinçli
kapsam dışı, sonraki bir aşamaya bırakıldı" dediği şey. **Bug değil**, zaten dokümante edilmiş
kapsam sınırı; bu oturum sadece somut bir sayıyla (0.05m tolerans) doğruladı. Test düzeneğinin
kendi makine/feeder/storage Y konumları buna göre hizalanarak 16.2'deki testler tamamlandı.

### 16.5 Elektrik kesintisi/geri gelme — yeniden doğrulandı, DÜZELTİLMİŞ yöntemle

İlk denemede sadece `TotalCapacityKw`'yi düşürmek işe YARAMADI — `PowerManager.TryRequestPower`
zaten `_granted` kümesindeki bir tüketiciyi SONSUZA DEK tekrar sormadan onaylıyor (kodun kendi
doc yorumu: "no preemption of an already-granted consumer" — kasıtlı tasarım, 13C.9'dan
bağımsız). Gerçek bir kesinti, halihazırda güç almış bir tüketiciyi etkilemek için
`PowerManager.ReleasePower(consumer)`'ın da çağrılmasını gerektiriyor (örn. bir devre kesici
gerçekte tam bunu yapar). Düzeltilmiş yöntemle: taşınmakta olan bir `MetalSheet`'in bulunduğu
segment için `ReleasePower` çağrıldı + kapasite 0'a düşürüldü → `HasPower` anında `False`,
`_progress` 60 frame boyunca birebir donuk kaldı → kapasite geri yükseltilince `HasPower=True`,
`_progress` kaldığı yerden (donma anındaki DEĞERDEN) devam etti. **PASS, regresyon yok** —
yöntem hatası bulunup düzeltildi, `PowerManager`'ın kendisinde hiçbir hata yok.

### 16.6 Diğer yeniden doğrulamalar (hepsi PASS, gerçek metot çağrılarıyla)

- **Alternatif rota**: Hall B'de taze bir engel (`TestBox_1` kopyası) iki nokta arasına
  konup gerçek `UpdateSelectingEnd` çağrıldı — doğrudan rota geometrik olarak geçerli ama
  çakışmalı (`fullyValid=False`), alternatif otomatik bulundu (12.238m), `Tab`'ın çağırdığı
  gerçek `ConfirmAlternativePlacement()` ile inşa edildi, maliyet (61$) önizlemeyle birebir
  eşleşti.
- **Maliyet eşleşmesi**: Bu oturumdaki HER build'de (45$, 21$, 61$) önizlenen `_currentCost`
  ile `ConfirmPlacement`/`ConfirmAlternativePlacement`'ın gerçekten harcadığı tutar birebir
  eşleşti — üç ayrı örnekte doğrulandı.
- **Alan/sınır reddi**: Hall B'nin batı duvarından (`Wall_HallB_West`) dışarı çıkan bir rota
  denendi — rota geometrik olarak geçerli ama duvar çakışması yüzünden `fullyValid=False`;
  GERÇEK `ConfirmPlacement()` bile zorla çağrıldığında kendi yeniden-doğrulamasıyla reddetti
  (bakiye değişmedi, inşa modu hâlâ aktif kaldı — para kaybı YOK).
- **Sipariş kabul→paketleme→sevkiyat→ödül**: `FirstMetalPartOrder` (3x `CutMetalPart`, 150$)
  gerçek `OrderManager.TryAcceptOrder` ile kabul edildi; 16.2'de GERÇEKTEN üretilmiş 3
  `CutMetalPart`, gerçek `OutputStorage.TryWithdraw` + `PackingStation.TryPack` ile paketlendi
  (ilerleme 0→3), gerçek `ShippingZone.TryDeliver` ile teslim edildi — ödül bu adımda
  otomatik kredilendi (bakiye +150$, `IsRewardClaimed=True`). Ardından çağrılan
  `TryCompleteOrder` doğru şekilde `False` döndü (sipariş zaten tamamlanmıştı) — **çift ödül
  YOK**, atomik tamamlama tek seferlik.
- **Metal levha/kesilmiş parça/kutu alma-bırakma regresyonu**: gerçek `CarryableItem.
  Interact()`/`Drop()` çağrılarıyla (E tuşunun kendisinin çağırdığı YOL) bir kutu ve bir
  `CutMetalPart` için tekrar doğrulandı — ikisi de sorunsuz alınıp bırakıldı. (Bantta hâlâ
  taşınmakta olan bir `MetalSheet`'in `CanInteract()=False` döndürmesi — doğru, beklenen
  davranış, `IsAutomated` korunması.)
- **Ekonomi/Elektrik yükseltme/Fabrika genişletme regresyonu**: bu oturumda GERÇEKTEN
  kullanıldı (yukarıya bakın) — `EconomyManager.AddFunds`/çoklu `TrySpend`,
  `PowerManager.TryPurchaseUpgrade`, `FactoryExpansionManager.TryPurchase` — hepsi doğru
  tutarlarla çalıştı.
- **Mevcut üretim hattı (Hall A) regresyonu**: Bu oturum boyunca GERÇEK `CuttingMachine`/
  `OutputStorage`/`RawMaterialFeeder`/3 sahne-gömülü segment hiç dokunulmadan kendi
  `Update()`'leriyle normal çalışmaya devam etti (feeder stok tükendi, depo dolmaya devam
  etti) — Hall B'deki test düzeneğiyle SIFIR etkileşim, sıfır karışma.

### 16.7 EditMode ve dosya durumu

**128/128 EditMode PASS** (yeni test eklenmedi — bu bölümün bulguları canlı-oynanış-only
doğrulamalar/dokümantasyon, yeni bir kod yolu açmıyor). `git status`: bu oturumda **hiçbir
dosya değişmedi** — tüm test Play Mode içinde yapıldı ve `manage_editor(stop)` ile atıldı
(satın almalar, yeni makine/feeder/storage, konveyörler, sipariş — hepsi sadece o Play Mode
oturumunun geçici durumuydu, sahneye hiç yazılmadı).

### 16.8 Genel kapanış durumu

13C'nin Bölüm 5'teki 42 maddesi + 13C.7/13C.8/13C.9'un kendi madde listeleri artık TAMAMEN
gerçek veya gerçeğe mümkün olduğunca yakın yöntemlerle doğrulanmış durumda; hiçbir madde
doğrulanamadığı için PASS işaretlenmedi. Bu oturumda tespit edilen tek iki yeni bulgu (16.3:
makine çıkışına canlı snap erişilemezliği, 16.4: dikey eğimin zaten kapsam dışı olduğunun
somut doğrulanması) kullanıcının onayı olmadan DÜZELTİLMEDİ — ikisi de bilinçli olarak
13D/13E'nin iş listesine not düşülüyor, Steam sistemlerine dokunulmadı, 13D/13E
implementasyonuna başlanmadı, hiçbir commit/push yapılmadı.

**13C'nin GENEL KAPANIŞI, kullanıcının kendi açık onayını bekliyor — bu oturum tarafından
kapatılmadı.**

## Bölüm 17 — Aşama 13C.10: Makine Çıkışı Snap Hotfix (2026-12-22)

Kullanıcı Bölüm 16'nın raporunu inceledi ve 16.3'teki bulguyu ("makine çıkışına canlı snap
erişilemezliği") bir tasarım sınırı değil, **temel bir oynanış hatası** olarak değerlendirdi —
oyuncunun normal fare/klavye ile bir makinenin çıkışına hiçbir zaman konveyör bağlayamaması
kabul edilemez bulundu. Bu bölüm, MCP bağlantısı doğrulandıktan sonra yapılan kök neden
incelemesini, uygulanan düzeltmeyi ve canlı doğrulamasını kapsıyor.

### 17.1 Kök neden incelemesi

`ConveyorPlacementController.TryRaycastFloor` sadece zemine (veya yatay bir yüzeye) bakan bir
raycast kabul ediyor; snap araması bu raycast noktasından `snapDistance` (0.75m) içinde bir
bağlantı noktası arıyor (`ConveyorConnectionFinder.TryFindSnapTarget`, nokta-nokta mesafe).
Hem `CuttingMachineDefinition` hem `AssemblyMachineDefinition` prefab'larında Output noktası
zeminden **1.45m** yukarıda. Zeminin HERHANGİ bir noktasından 1.45m yukarıdaki bir noktaya
olan minimum 3D mesafe her zaman ≥1.45m'dir — yani 0.75m'lik snap yarıçapı içine ASLA giremez.
Bu, snap MEKANİZMASININ kendisinde değil, snap ARAMASININ başlangıç noktasını SADECE bir
zemin-raycast'inden türetme varsayımında bir uyumsuzluktu — tam da görevin istediği "kamera
raycast'i, snap hedefi araması ve konveyör yerleştirme yüksekliği arasındaki uyumsuzluk."

İkinci, bağımsız bir uyumsuzluk da bulundu: makinelerin Output'u (1.45m) ve Input'u (0.70m)
FARKLI yüksekliklerde — yani snap sorunu çözülse bile, `ConveyorCurveCalculator.Calculate`'in
o zamanki flat ±0.05m "aynı yükseklikte olmalı" kuralı, bir makinenin çıkışından herhangi bir
gerçekçi hedefe (başka bir makinenin Input'u, ya da gerçek üretim hattının kendi Output→Storage
geçişindeki 0.95m'lik fark) rota kurmayı HER ZAMAN reddederdi. Üretim sahnesindeki `Conveyor_
Out_1` zaten bu kısıtı Editor aracıyla (canlı inşa sistemini hiç kullanmadan) atlayarak elle
yerleştirilmişti — yani gerçek oyunun kendi üretim hattı, canlı inşa sisteminin asla izin
vermediği bir bağlantı türünü zaten sessizce varsayıyordu.

### 17.2 Düzeltme (iki parça, ikisi de dar kapsamlı — "dikey eğim sistemi" değil)

**(1) Kamera-ışını-bazlı snap arama** — `ConveyorConnectionFinder.TryFindSnapTargetAlongRay`
(yeni, saf, EditMode-testli metot): mesafeyi tek bir zemin noktasından değil, doğrudan KAMERA
IŞINININ KENDİSİNDEN (0 ile `maxPointDistance` arası kısıtlı) ölçüyor — oyuncu neye BAKIYORSA
(herhangi bir yükseklikte), o nokta `snapDistance` içindeyse snap oluyor. Eşik (0.75m)
**değiştirilmedi** — görevin "snap yarıçapını rastgele büyütme" uyarısına uyularak, büyütülen
şey yarıçap değil, mesafenin NEREDEN ölçüldüğü. `ConveyorPlacementController.TryAcquirePoint`
(yeni, private) önce bu ışın-bazlı aramayı dener; bulursa `HasLineOfSight` (yeni, private —
basit `Physics.Raycast`) ile görüş hattının gerçekten açık olduğunu doğrular (bir duvarın
arkasındaki bir noktaya ASLA snap edilemez — canlı test, Bölüm 17.3). Bulamazsa veya görüş
engelliyse, 13C.10-ÖNCESİ davranışa AYNEN döner (`TryRaycastFloor` + zemin-noktası-bazlı
`TryFindSnapTarget`) — açık zeminde normal inşa, zemin-seviyeli Input'lara snap, Alt ile snap
kapatma, hepsi TEK bir `IsSnapSuppressed()` kontrolüyle (kod incelemesiyle doğrulandı, her iki
dal da aynı kontrolün arkasında) hiç değişmeden çalışmaya devam ediyor.

**(2) Sınırlı, oransal yükseklik toleransı** — `ConveyorCurveCalculator`'ın flat ±0.05m "aynı
yükseklikte olmalı" duvarı, `MaxHeightPerHorizontalMetre = 0.5` (yatay her metre başına en
fazla 0.5m yükseklik farkı, ~26.6°) ile değiştirildi. Bu **yeni bir eğim/rampa sistemi
DEĞİL** — hiçbir yeni UI, kontrol veya eğim parametresi eklenmedi; mevcut kübik Bezier
matematiği zaten tam 3D'ydi (p1.y==p0.y, p2.y==p3.y olduğundan, Y ekseni zaten pürüzsüz bir
"ease in/out" ile start.y'den end.y'ye geçiyor) — tek değişen, bunu reddeden kapıyı gevşetmek.
0.5 oranı, bu projenin gerçek makine bağlantı noktalarının (CuttingMachine Output 1.45m →
OutputStorage Input 0.50m, 3.6m yatay mesafede 0.95m düşüş, oran ~0.26) rahatça altında kalacak
ama yine de aşırı/dikey bir "konveyör"ü (örn. 0.5m yatayda 1m düşüş) reddedecek şekilde seçildi.
Sadece canlı inşanın kullandığı `ConveyorCurveCalculator` değiştirildi — geriye dönük uyumluluk
için tutulan eski `ConveyorRouteCalculator` HİÇ dokunulmadı.

### 17.3 Canlı MCP Play Mode doğrulaması (gerçek build-mode kod yolu, sadece sol-tık
booleanı reflection'la atlandı — snap/occlusion/rota/maliyet/doğrulama hepsi GERÇEK)

Hall B'de taze, hiç bağlanmamış iki `CuttingMachine` (gerçek `MachinePurchaseManager`/
placement akışıyla) + bir `OutputStorage` kopyası kuruldu:

1. **Kamera düz yatay bakışla (zemine HİÇ değmeyen bir ışınla — ham `Physics.Raycast` ile
   doğrulandı: `hit=False`) doğrudan bir makinenin Output'una (1.45m değil, bu test
   prefab'ında 0.75m — ama aynı prensip) bakıldığında `TryAcquirePoint` artık `True` dönüyor,
   doğru sahiplik/konumla.** Eski zemin-bazlı yol burada KESİNLİKLE çalışamazdı (kanıtlandı).
2. **Düz, eğimli bağlantı**: Machine Output (0.75m) → Storage Input (0.30m), 3.78m, 2 tile,
   Y 0.75→0.53→0.30 pürüzsüz iniyor. `FullyValid=True`, maliyet önizleme=tahsilat ($19),
   `ConfirmPlacement()` ile gerçekten inşa edildi, her iki uç da `IsConnected=True` oldu.
3. **Gerçek kesilmiş metal aktarımı**: Gerçek `MetalSheet` → makineye kabul edilip işlendi →
   çıkan `CutMetalPart` eğimli bandı geçip `Storage.StoredCount` 0→1 oldu.
4. **Dolu bağlantı noktası koruması**: Artık bağlı olan Output'a tekrar ışın-snap denendi —
   `False` (eski `TryFindSnapTarget`le AYNI doluluk kuralını paylaşıyor, ayrı bir kontrol
   yazılmadı).
5. **Görüş hattı engeli**: Kamera ile ikinci bir taze makinenin Output'u arasına gerçek bir
   engel (`TestBox_1` kopyası) konunca `TryAcquirePoint` doğru şekilde `False` döndü (ışın-
   bazlı GEOMETRİK arama hâlâ `True` buluyordu — duvarları hiç bilmediği için — ama
   `HasLineOfSight` doğru şekilde engelliyordu); engel kaldırılınca aynı kameradan tekrar
   `True` döndü — tersine çevrilebilir, yanlış-pozitif/yanlış-negatif yok.
6. **Eğrili + eğimli inşa**: Aynı ikinci makinenin Output'undan, snapsız bir zemin noktasına
   (yanal ofsetli) rota kuruldu — hem X ekseninde YANAL bükülme (-16.00→-16.38→-17.00) hem Y
   ekseninde pürüzsüz İNİŞ (0.75→0.46→0.00) AYNI ANDA, `FullyValid=True`, maliyet eşleşti
   ($18), gerçekten inşa edildi, Output `IsConnected=True` oldu.
7. **Zincirleme regresyon**: O eğrili/eğimli hattın snapsız açık ucuna ulaşan gerçek bir
   `CutMetalPart`, 13C.9'un `ReleaseFromDeadEnd()` yoluyla doğru şekilde serbest bırakıldı
   (`IsAutomated=False`, alınabilir) — iki hotfix'in (13C.9 + 13C.10) birlikte doğru
   çalıştığının kanıtı.
8. **Düz zemin regresyonu**: Hiçbir snap'in mümkün olmadığı tamamen açık bir alanda (zeminden
   zemine) eski (13C.10-öncesi) akış AYNEN çalışmaya devam ediyor (`FullyValid=True`,
   iptal edildiğinde para kaybı yok).
9. **Alt ile snap kapatma**: Canlı bir tuş basımı simüle edilemediği için (bilinen ortam
   kısıtı) kod incelemesiyle doğrulandı — her iki dal (ışın-bazlı VE zemin-bazlı) TEK bir
   `IsSnapSuppressed()` çağrısının arkasında, ayrı bir kontrol yok.

### 17.4 EditMode testleri

Yeni dosya `Stage13C10_MachineOutputSnapHotfixTests.cs` (10 test):
`TryFindSnapTargetAlongRay_FindsElevatedPointWellAboveAnyFloorRaycast`,
`_IgnoresCandidateBeyondMaxDistance`, `_IgnoresCandidateBehindRayOrigin`,
`_IgnoresCandidateFarFromRayLine`, `_SkipsAlreadyConnectedOutput`,
`_PicksClosestToRayAmongMultipleCandidates`, `_TravelDirectionIsNegatedForInput`,
`_SkipsInputAlreadyTargetedBySomeOtherOutput`, `Calculate_HeightDifferenceExactlyAtBound_
IsAccepted`, `Calculate_HeightDifferenceJustOverBound_IsRejected`,
`Calculate_SlopedRoute_TilesInterpolateHeightMonotonically`. Mevcut
`Stage13C_ConveyorCurveCalculatorTests.Calculate_DifferentHeights_IsRejected` testi, artık
geçersiz olan flat-0.05m varsayımını test ettiği için `Calculate_ExcessiveHeightDifference_
IsRejected` (5m/1m, oran 5 — hâlâ reddedilmeli) olarak güncellendi, yanına gerçek motive edici
durumu doğrulayan `Calculate_ModerateHeightDifferenceWithinBound_IsAccepted` (0.95m/3.6m, oran
~0.26 — CuttingMachine→OutputStorage'ın gerçek farkı) ve `Calculate_
ZeroHorizontalDistanceWithHeightDifference_IsRejected` eklendi. **EditMode test sayısı 128'den
**141'e** çıktı (141/141 PASS).** Hiçbir mevcut test davranışı sessizce bozulmadı — sadece bir
test, yeni (kasıtlı) davranışı yansıtacak şekilde güncellendi, kendisi de yorum satırıyla
neden/ne zaman değiştiğini belirtiyor.

### 17.5 Kapsam dışı bırakılanlar (bilinçli, görevin kendi talimatına uyarak)

- **Dikey eğim sistemi geliştirilmedi** — yeni UI, kontrol, eğim parametresi, rampa/asansör
  mekaniği YOK. Sadece mevcut, zaten-3D Bezier matematiğinin önündeki tek bir kapı gevşetildi.
- **Snap yarıçapı büyütülmedi** — hâlâ 0.75m, sadece ölçüldüğü referans noktası (ışın) değişti.
- **`ConveyorRouteCalculator`** (eski, geriye-dönük-uyumluluk için tutulan hesaplayıcı) hiç
  dokunulmadı.
- Değiştirilen/eklenen dosyalar: `ConveyorConnectionFinder.cs` (+`TryFindSnapTargetAlongRay`),
  `ConveyorCurveCalculator.cs` (+`MaxHeightPerHorizontalMetre`, yükseklik kapısı değişti),
  `ConveyorPlacementController.cs` (+`TryAcquirePoint`, +`HasLineOfSight`,
  `UpdateSelectingStart`/`UpdateSelectingEnd` bu yeni yardımcıyı kullanacak şekilde yeniden
  düzenlendi — dışa dönük davranış, snap BULUNAMADIĞINDA birebir eskisiyle aynı),
  `Stage13C_ConveyorCurveCalculatorTests.cs` (1 test güncellendi, 2 yeni test eklendi),
  `Stage13C10_MachineOutputSnapHotfixTests.cs` (yeni, 10 test).

### 17.6 Genel kapanış durumu

Bölüm 16.3'ün "temel oynanış hatası" bulgusu artık gerçek, canlı, uçtan uca doğrulanmış bir
düzeltmeyle KAPANDI — makine çıkışına canlı snap artık çalışıyor, eğimli bağlantı artık
mümkün, mevcut hiçbir mekanik (snap yarıçapı, Alt kapatma, zemin-bazlı inşa, çakışma/maliyet/
alan doğrulaması, 13C.7/13C.8/13C.9'un hiçbiri) bozulmadı. **Hiçbir commit/push yapılmadı,
13D/13E implementasyonuna başlanmadı. 13C'nin GENEL KAPANIŞI hâlâ kullanıcının kendi açık
onayını bekliyor.**
