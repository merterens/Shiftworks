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
| 13 | Hibrit konveyör inşa modu (onaylı tasarım — otomatik güzergâh, %100 iade, host-authoritative) | ✅ **13.0/13A/13B TAMAMLANDI** — 49/49 EditMode testi geçti, Play Mode'da düz+köşeli güzergâh doğrulandı; kullanıcının gerçek oynanışta bulduğu iki kritik hata (metal eşya alım/bırakma kilitlenmesi, oyuncu-yapımı konveyörlerin ürün taşımaması) düzeltildi ve **kullanıcı tarafından manuel kabul testiyle onaylandı** — 13C (otomatik bağlantı, köşe parçaları) sıradaki adım |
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
  manuel kabul testiyle ikisini de doğruladı (ayrıntı `docs/PROJECT_STATUS.md`). `13C` sıradaki
  adım.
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
