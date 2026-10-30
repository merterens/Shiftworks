# Shiftworks — 20 Aşamalık Yol Haritası

Bu belge genel yöndür; her aşama başlamadan önce ayrıntılı kapsam ayrıca konuşulur. Her aşama
tamamlandığında `docs/PROJECT_STATUS.md` güncellenmelidir.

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
| 10 | Kayıt / yükleme sistemi (save/load) | 🛠️ Geliştirildi — kullanıcı testleri bekleniyor |
| 11 | Gerçek host-authoritative 2 oyunculu multiplayer co-op (Netcode/RPC entegrasyonu) | ✅ **Tamamlandı** — 11A/11B/11C tümü kullanıcı tarafından test edildi ve onaylandı (11C'nin son turu 10/10, paketleme/sevkiyat 9/9) |
| 12 | **Steam lobi sistemi ve 1–8 oyuncu desteği** (Steamworks entegrasyonu, davet/lobi akışı, Aşama 11'in 2 oyunculu host-authoritative mimarisinin 8 oyuncuya genişletilmesi) | 🎯 **Sıradaki hedef** |
| 13 | Konveyör inşa modu (oyuncunun serbestçe hat kurması) | Planlandı |
| 14 | Forklift ve lojistik (araçla taşıma, toplu nakliye) | Planlandı |
| 15 | Gece-gündüz döngüsü ve vardiya sistemi | Planlandı |
| 16 | Uyuma ve sabaha geçme (zaman atlama, enerji/yorgunluk) | Planlandı |
| 17 | Kapı kilitleri, hırsızlık ve güvenlik sistemleri | Planlandı |
| 18 | Makine eskimesi, arızalar ve tamir mekanikleri | Planlandı |
| 19 | Makine yükseltmeleri (hız/kalite/kapasite seviyeleri) | Planlandı |
| 20 | Görsel cila, animasyon, ses tasarımı, optimizasyon ve Steam yayına hazırlık | Planlandı |

## 🛠️ Multiplayer Üzerine Önemli Not — Aşama 11 TAMAMLANDI
Aşama 6 civarında küçük bir iki oyunculu teknik ağ prototipi (`MultiplayerPrototype.unity`,
sadece oyuncu hareketi/kamerası) geliştirilmişti; bu, asıl host-authoritative multiplayer
çalışmasının ilk adımıydı. **Aşama 11, kullanıcının isteğiyle 11A (bağlantı+hareket), 11B
(ekonomi/makine/genişletme/elektrik/sipariş kabul) ve 11C (eşya taşıma, üretim senkronu —
kesim+montaj, depo, paketleme/sevkiyat, bağlantı kopması dayanıklılığı) alt aşamalarına
bölündü ve HER BİRİ kullanıcı tarafından Unity'de test edilip onaylandı** — gerçek
`WorkshopPrototype.unity` fabrikasının güvenli bir kopyası (`WorkshopMultiplayer.unity`)
üzerinde, host-authoritative mimariyle (her sistemin tek yetkili durumu host'ta; `Network*Bridge`
bileşenleri bunu `NetworkVariable`/RPC ile senkronize ediyor, tek-oyunculu sistemlerin kendisi
değişmedi). Mevcut sınırlama: oyuncu sayısı 2 ile sınırlı, Steam lobi/davet yok — bunlar şimdi
**Aşama 12**'nin kapsamı. Ayrıntılı mimari, test sonuçları ve bilinen sınırlamalar için bkz.
`docs/PROJECT_STATUS.md`'deki **"Aşama 11 — TAMAMLANDI (Özet)"** bölümü.

## Notlar
- Sıralama kesin değildir; bağımlılıklara göre (örn. elektrik sisteminin makine yükseltmelerinden
  önce/sonra gelmesi) aşamalar arasında küçük kaymalar olabilir — bu, geliştirme ilerledikçe
  netleşecektir.
- Aşama 7 kapsamı netleşti ve uygulandı: serbest/hibrit inşaat sistemi **bilinçli olarak bu
  aşamada yapılmadı** — kullanıcı "A: Hazır üretim alanı satın alma" seçeneğini onayladı.
  Modüler mimari (`FactoryExpansionDefinition`/`Manager`/`Gate`/`Terminal`) ileride
  Üretim Alanı C/D gibi yeni salonların yalnızca yeni bir veri asset'i + sahne kurulumu
  olarak eklenmesine izin verecek şekilde tasarlandı; kod tekrar yazılmadan genişletilebilir.
  Ayrıntılar için `docs/PROJECT_STATUS.md`.
- Aşama 8, bu belgenin orijinal sırasında 10. sıradaydı ("Elektrik sistemi ve üretim
  verimliliği"); kullanıcı bunu doğrudan "Aşama 8" olarak talep etti, bu yüzden eski 8 ve 9
  ("Yeni ürünler..." / "Makine yükseltmeleri...") bir basamak kaydırıldı — tam olarak bu
  belgenin kendi öngördüğü türden küçük bir sıralama kayması. Jeneratör yakıtı, elektrik
  kabloları/direkleri, elektrik kesintisi olayları, bataryalar, güneş panelleri ve
  multiplayer elektrik senkronizasyonu **bilinçli olarak kapsam dışı** bırakıldı (kullanıcının
  isteğiyle); gelecekteki bir aşamada değerlendirilebilir. Aşama 8, kullanıcı tarafından
  18/18 testle onaylandı. Ayrıntılar için `docs/PROJECT_STATUS.md`.
- Aşama 9 ("Yeni ürünler, makineler ve çok aşamalı üretim") kullanıcı tarafından doğrudan bu
  sırayla talep edildi; eski 9 ("Makine yükseltmeleri") bir basamak daha kaydırılıp 10 oldu.
  Yeni ham madde satın alma ekonomisi, serbest konveyör inşaatı, çoklu aktif sipariş,
  kayıt/yükleme, makine arızaları/bakım, elektrik faturası, yeni fabrika genişleme alanları,
  Steam entegrasyonu ve multiplayer üretim senkronizasyonu **bilinçli olarak kapsam dışı**
  bırakıldı. Ayrıntılar için `docs/PROJECT_STATUS.md`.
- Aşama 10 ("Kayıt / yükleme sistemi") kullanıcı tarafından doğrudan bu sırayla talep edildi —
  bu belgenin orijinal sırasında 17. sıradaydı. "Makine yükseltmeleri" (eski 10) onun yerine
  17'ye kaydı; 11-16 arası değişmedi. Steam Cloud, çoklu kayıt yuvası, otomatik kayıt,
  multiplayer save/load, şifreleme ve kapsamlı sürüm migration'ı **bilinçli olarak kapsam
  dışı** bırakıldı. Ayrıntılar için `docs/PROJECT_STATUS.md`.
- Aşama 11 ("Gerçek host-authoritative 2 oyunculu multiplayer co-op") kullanıcı tarafından
  doğrudan bu sırayla talep edildi — bu belgenin orijinal sırasında 18. sıradaydı ("Online
  co-op ağ altyapısı"). Eski 11-17 ("Konveyör inşa modu" → "Makine yükseltmeleri") bir basamak
  kaydırılıp 12-18 oldu; 19-20 değişmedi. Kullanıcı bu aşamayı açıkça alt aşamalara böldü
  (11A: bağlantı + hareket, 11B: ekonomi/makine/genişletme/elektrik/sipariş kabul, 11C: eşya
  taşıma + üretim senkronu + depo + paketleme/sevkiyat + bağlantı kopması dayanıklılığı) ve her
  alt aşamanın kullanıcı testiyle onaylanmadan bir sonrakine geçilmemesini istedi (11D/11E
  olarak ayrıca planlanan host kayıt-yükleme kapsamı, 11C'nin genişleyen kapsamına dahil
  edilmedi — bilinçli olarak Aşama 11'in dışında bırakıldı, bkz. `docs/PROJECT_STATUS.md`'deki
  "Aşama 11 — TAMAMLANDI (Özet)"). **Aşama 11, 11A/11B/11C'nin tamamı kullanıcı tarafından test
  edilip onaylanarak TAMAMLANDI.** Ayrıntılar için `docs/PROJECT_STATUS.md`.
- Aşama 12 artık **"Steam lobi sistemi ve 1–8 oyuncu desteği"** olarak belirlendi — eski
  Aşama 19'un ("Steam entegrasyonu ve davet sistemi") konusu, Aşama 11'in hemen ardından
  gelecek şekilde öne çekildi. Eski 12-18 ("Konveyör inşa modu" → "Makine yükseltmeleri") bir
  basamak kaydırılıp 13-19 oldu; eski 19'un kendi yeri artık yeni 12'nin içeriğiyle dolu, 20
  değişmedi. 1-8 oyuncu desteği, CLAUDE.md'de zaten belirtilen uzun vadeli hedefin
  (host-authoritative 1–8 oyunculu online co-op) doğal devamı — Aşama 11'in 2 oyunculu
  mimarisi bu aşamada 8 oyuncuya genişletilecek.
