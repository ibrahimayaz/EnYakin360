# EnYakin360 Uygulaması

Bu uygulamanın amacı müşterilerin ihtiyaç anında üye olmadan (opsiyonel) hizmetlere (en yakın çekici, en yakın çoklu çekici, en yakın vinç, en yakın forklift, en yakın evden eve nakliyat, en yakın lastikçi vb.) hızlı bir biçimde iletişime geçmesini sağlayan bir hizmet platformu oluşturmaktır. Ayrıca bu platform üzerinden müşteriler ihtiyacı olan hizmete teklif verebilmelidir veya müşteriler ihtiyacını belirten ilanı oluşturur, hizmet sahipleri müşteri ilanlarına teklif verebilmelidir. Hizmet sahipleri kendi aralarında ilan verebilir. Örneğin: Çekici hizmeti veren biri boş kapasite ilanı vererek A şehrinden B şehrine "boşum" diyebilmelidir veya nakliye hizmeti için X şehrinden Y şehrine "boşum" diyebilir. Hizmet sahipleri aylık veya yıllık abonelik planları satın alarak platformu kullanabilir.

---

## Kullanıcı Rolleri

- **Misafir Müşteri:** Üye olmadan yakındaki hizmetleri arayabilir, call center üzerinden yönlendirme talep edebilir.
- **Kayıtlı Müşteri:** İlan açabilir, teklif verebilir, yorum ve puanlama yapabilir, geçmiş görüntüleyebilir.
- **Hizmet Sağlayıcı (Bireysel / Firma):** Abonelik satın alarak platform üzerinde hizmet listeler, ilan açar, profil yönetir.
- **Platform Yöneticisi:** İçerik moderasyonu, şikayet yönetimi, kullanıcı ve ilan onayı.

---

## Konum Belirleme Yöntemleri

Hizmet arama ekranında kullanıcı, yakındaki hizmet sağlayıcıları bulmak için aşağıdaki yöntemlerden birini seçebilir:

| Yöntem | Açıklama | Uygun Platform |
|---|---|---|
| **Otomatik Konum (GPS)** | Cihazın anlık konumu alınır, en yakın sağlayıcılar listelenir. | Mobil uygulama |
| **Şehir & İlçe Seçimi** | Kullanıcı açılır listeden şehir ve ilçe seçer; o bölgedeki sağlayıcılar listelenir. | Masaüstü & Mobil |
| **Harita Üzerinden Manuel Seçim** | Kullanıcı haritada bir noktaya tıklar, o noktaya yakın sağlayıcılar listelenir. | Masaüstü & Mobil |

- Masaüstü uygulamada GPS konumu varsayılan olarak **kapalıdır**; şehir/ilçe seçimi veya harita seçimi ön plana çıkar.
- Mobil uygulamada GPS varsayılan olarak **açıktır**; kullanıcı isterse şehir/ilçe seçimine geçebilir.
- Hizmet sağlayıcılar, profilleri üzerinde hizmet verdikleri **şehir ve ilçeleri** tanımlar; bu sayede şehir/ilçe araması doğru sonuçlar döndürür.

---

## Hizmet Sağlayıcı Canlı Konum Takibi

- Seyir halinde olabilen hizmet sağlayıcılar (çekici, nakliyeci vb.) **EnYakin360 Mobil Uygulaması'nı** kendi cihazlarında kurar.
- Uygulama arka planda çalışarak hizmet sağlayıcının **anlık GPS konumunu** sisteme iletir; bu konum harita üzerinde görünür hale gelir.
- Konum paylaşımı yalnızca hizmet sağlayıcı **aktif / müsait** durumuna geçtiğinde başlar; çevrimdışı veya müsait değil modunda konum paylaşılmaz.
- Bu sayede hem uygulama üzerindeki müşteriler hem de call center ekibi, seyir halindeki araçların gerçek zamanlı konumunu haritada görebilir.

---

## Talep Türleri: Acil vs. Planlı

Platform iki farklı talep türünü destekler. Kullanıcı hizmet arama veya ilan oluşturma ekranında talep türünü seçer; bu seçim UI akışını, bildirim önceliğini ve eşleştirme mantığını belirler.

| Özellik | Acil Talep | Planlı Talep |
|---|---|---|
| **Tanım** | Anlık müdahale gerektiren durum (yol arızası, kaza vb.) | Önceden planlanmış hizmet ihtiyacı |
| **Tipik Hizmetler** | Çekici, lastikçi, vinç | Evden eve nakliyat, forklift, uzun güzergah nakliye |
| **Akış** | Doğrudan arama veya call center yönlendirmesi | İlan oluştur → teklif topla → karşılaştır → kabul et |
| **ETA Önemi** | Kritik — tahmini varış süresi gösterilir | Düşük — tarih/saat müşteri tarafından belirlenir |
| **Konum Yöntemi** | GPS (anlık) öncelikli | Şehir/ilçe seçimi veya harita yeterli |
| **Bildirim Önceliği** | Yüksek — push + SMS anında iletilir | Normal — standart bildirim |
| **Misafir Erişimi** | Açık (üye olmadan erişilebilir) | Kapalı (ilan oluşturmak için kayıt gerekli) |
| **Teklif Süresi** | Yok — en hızlı ulaşabilecek sağlayıcıya yönlendirilir | Müşteri belirler (örn. 24 saat, 3 gün) |

### Acil Talep Akışı
1. Müşteri ana ekranda "Acil Yardım" veya ilgili hizmet kategorisini seçer.
2. Konum alınır (GPS / şehir-ilçe); en yakın ve **anlık konumu görünür** müsait sağlayıcılar listelenir.
3. Müşteri sağlayıcıya doğrudan ulaşır (üst plan: telefon, alt plan: call center yönlendirmesi).
4. Sağlayıcının tahmini varış süresi (ETA) ekranda gösterilir.

### Planlı Talep Akışı
1. Müşteri "İlan Oluştur" ekranını açar; talep türü olarak **"Planlı"** seçilir.
2. Hizmet detayları, tercih edilen tarih/saat aralığı ve bütçe (opsiyonel) girilir.
3. İlan yayına girer; hizmet sağlayıcılar teklif verir.
4. Müşteri teklifleri fiyat, puan ve profile göre karşılaştırarak kabul eder.

---

## "Hemen Ara" Butonu ve Call Center Yönlendirmesi

- **Hemen Ara** butonu hizmet sağlayıcının abonelik paketi seviyesine göre davranış gösterir:
  - **Üst paket abonelik:** Müşteri, hizmet sağlayıcının telefon numarasını doğrudan görerek arayabilir.
  - **Alt paket abonelik:** Doğrudan numara görünmez; müşteri "Yönlendir" butonuna basarak call center üzerinden talepte bulunur.
- Call center üzerinden gelen yönlendirme talebi sistem tarafından ilgili hizmet sağlayıcılara iletilir (bildirim/push/SMS).
- Müşteri hizmetleri, yönlendirme yapılan hizmet alıcısına **bilgilendirici SMS atar veya arar** (tahmini süre, hizmet sağlayıcı bilgisi vb.).

### Call Center Dispatch Ekranı

- Müşteriyi arayan call center operatörü, müşterinin bildirdiği **şehir ve ilçeyi** sisteme girer.
- Sistem, o konuma yakın ve **anlık konumu görünür** olan hizmet sağlayıcıları operatörün ekranında **interaktif harita** ve **liste** görünümünde gösterir.
- Operatör harita üzerinde araçların gerçek zamanlı pozisyonlarını, müşteriye olan tahmini mesafe ve sürelerini görebilir.
- Operatör uygun hizmet sağlayıcıyı seçerek yönlendirmeyi tamamlar; seçilen sağlayıcıya bildirim/SMS gönderilir, müşteri de bilgilendirilir.

---

## Hizmet Sağlayıcı Doğrulama ve Onay Süreci

### Kayıt Sırasında İstenen Belgeler

Kayıt sırasında hizmet sağlayıcıdan talep edilen belgeler **platform yöneticisi tarafından dinamik olarak yönetilebilir**; yeni belge türü eklenebilir, mevcut olanlar kaldırılabilir veya zorunlu/opsiyonel olarak işaretlenebilir.

Varsayılan olarak istenen belgeler:
- Ruhsat
- Ticari Araç Belgesi
- Sigorta Poliçesi
- Vergi Levhası

### Onay Süreci

1. Hizmet sağlayıcı kayıt formunu doldurur ve belgelerini sisteme yükler.
2. Kayıt tamamlanır ancak profil **"Onay Bekliyor"** statüsüne düşer; ilan açamaz, platformda listelenmez.
3. Platform yöneticisi;
   - Yüklenen belgeleri inceler,
   - Abonelik ödeme durumunu kontrol eder,
   - Her iki koşul da sağlandığında profili **"Aktif"** olarak onaylar.
4. Onay sonrası hizmet sağlayıcıya bildirim/SMS gönderilir ve platform üzerinde yayına girer.

### Hesap Askıya Alma

- Sahte veya kaçak faaliyet tespit edilen hizmet sağlayıcıların hesabı platform yöneticisi tarafından **askıya alınır**.
- Askıya alınan hesap listelerde görünmez, iletişim butonları devre dışı kalır.
- Askıya alma sebebi yönetici panelinde kayıt altına alınır.

### Abonelik Süresi Dolunca

- Abonelik bitiş tarihinden **7 gün** ve **1 gün** önce hizmet sağlayıcıya hatırlatma bildirimi ve SMS gönderilir.
- Abonelik süresi dolduğunda profil **"Pasif"** statüsüne geçer: listelerde görünmez, iletişim butonları devre dışı kalır, ilan açılamaz.
- Pasif durumdayken abonelik yenilenirse profil otomatik olarak **"Aktif"** statüsüne döner; daha önce açık olan ilanlar yeniden yayına girer.
- Pasif süre **30 gün** aşılırsa profil ve ilanlara ait veriler arşivlenir; hizmet sağlayıcı bu durumda bilgilendirilir.

### Belge Süresi Dolunca

- Sisteme yüklenen belgeler için (sigorta poliçesi, ruhsat vb.) **geçerlilik tarihi** kaydedilir.
- Belge süresi dolmadan **30 gün** önce hizmet sağlayıcıya uyarı bildirimi gönderilir.
- Belge süresi dolduğunda profil **"Belge Güncelleme Gerekli"** statüsüne geçer; profil listelerde görünmeye devam eder ancak yeni belge yüklenip admin onayı alınana kadar bu uyarı etiketi gösterilir.
- Süresi dolan belgeler platform yöneticisine de bildirim olarak iletilir.

### Sahte İlan Önleme

- Müşteri ilanı yalnızca **kayıtlı (üye) müşteriler** tarafından oluşturulabilir; misafir kullanıcılar ilan açamaz.
- Hesap doğrulaması ilan oluşturma önkoşulu olduğundan sahte ilan riski yapısal olarak engellenir.

---

## Gelir Modeli (Platform Komisyon Almaz)

Platform, hizmet sağlayıcı ile müşteri arasındaki ödeme sürecine dahil olmaz. Platformun geliri yalnızca şu kalemlerden oluşur:

| Gelir Kalemi | Açıklama |
|---|---|
| **Abonelik Ücreti** | Hizmet sağlayıcıların aylık veya yıllık plan bedeli |
| **İlan Ücreti** | Abonelik kotası dışında ek ilan açma bedeli |
| **Öne Çıkarma Ücreti** | İlanın veya profilin listelerde üstte gösterilmesi |

---

## Abonelik Planları

Hizmet sağlayıcılar aylık veya yıllık abonelik satın alarak platformu kullanır.

### Dinamik Plan Yönetimi

- Abonelik planlarının tüm parametreleri (isim, fiyat, kota, özellikler) **platform yöneticisi tarafından dinamik olarak yönetilebilir**.
- Yeni plan eklenebilir, mevcut planlar düzenlenebilir veya pasife alınabilir.
- Plan özellikleri değiştirildiğinde mevcut aboneler etkilenmez; değişiklik yeni abonelik döneminden itibaren geçerli olur.

### Plan Özellikleri (Parametreler)

Her plan için yöneticinin yapılandırabileceği özellikler:

- Aylık ilan açma kotası
- Telefon numarasının müşterilere açık görünmesi (üst plan)
- Alt planda call center yönlendirme sistemi üzerinden erişim
- Öne çıkarma hakkı (aylık kullanım adedi)
- Profil fotoğrafı ve medya yükleme limiti
- Arama istatistikleri ve rapor erişimi

### İndirim Kodu

- Abonelik satın alma ekranında **indirim kodu** girilebilir.
- İndirim kodları platform yöneticisi tarafından oluşturulur ve yönetilir.
- Her kod için; indirim oranı/tutarı, geçerlilik tarihi, kullanım limiti ve hangi planlara uygulanacağı tanımlanabilir.

---

## Hizmet Sağlayıcı Profili

- Hizmet sağlayıcıya ait **birden fazla fotoğraf** yüklenebilir (araç, ekipman, belge vb.).
- Profil; açıklama, hizmet bölgesi (şehir ve ilçe bazında), çalışma saatleri, iletişim bilgisi gibi alanlarla geliştirilebilir.
- Hizmet sağlayıcı, hizmet verdiği **şehir ve ilçeleri** profilinde tanımlar; bu bilgi şehir/ilçe bazlı aramalarda kullanılır.
- Her hizmet sağlayıcı için sistem, **tarih ve saat bazında kaç kez arandığının kaydını** tutar.
- Bu veriler hizmet sağlayıcıya **periyodik rapor** olarak sunulur (haftalık / aylık özet: görüntülenme, aranma, tıklanma sayıları).

---

## Yorum ve Puanlama

- Müşteriler hizmet sağlayıcılara yorum ve puan verebilir.
- Hizmet sağlayıcılar da müşterilere yorum ve puan verebilir.
- Yorum ve puanlama yalnızca **gerçekten bu hizmeti almış / vermiş olan taraflara** açıktır; sistem bunu doğrular.
- Doğrulanmamış kullanıcılar yorum yapamaz.

---

## Ödeme ve Faturalandırma

- Hizmet sağlayıcı ile müşteri arasındaki ödeme **platform dışında** gerçekleşir; platform bu sürece karışmaz.
- Hizmet için kabul edilen ödeme yöntemleri (hizmet sağlayıcı ile müşteri arasında): **Nakit, Kredi Kartı, Mobil Ödeme.**
- Platforma yapılan ödemeler (abonelik, ilan, öne çıkarma) için **sistem üzerinden fatura** oluşturulur ve hizmet sağlayıcıya iletilir.

---

## İlan Türleri

### 1. Müşteri Talep İlanı
Müşteri ihtiyacını tanımlayan bir ilan oluşturur. Hizmet sağlayıcılar bu ilana teklif verir.

**İlan Süresi ve Kapanma Kuralları:**
- Müşteri ilan oluştururken teklif bekleme süresini belirler (örn. 24 saat, 3 gün).
- Belirlenen süre dolduğunda ilan otomatik olarak **"Süresi Doldu"** statüsüne geçer ve yeni teklif kabul edilmez.
- Süre dolmadan önce müşteriye hatırlatma bildirimi gönderilir.
- Hiç teklif gelmemişse veya tüm teklifler reddedilmişse müşteri ilanı **yenileyebilir** (yeni bir teklif süresi başlatır) veya **iptal edebilir**.
- Teklif kabul edildikten sonra ilan kapanır; diğer teklifler otomatik reddedilir.

### 2. Hizmet Sağlayıcı Boş Kapasite İlanı (B2B / B2C)
Hizmet sağlayıcı, belirtilen tarih/güzergah için kapasitesinin boş olduğunu ilan eder.
- Örnek: "İstanbul → Ankara, 5 Nisan, çekici boş."
- Bu ilanlar hem diğer hizmet sağlayıcılar hem de müşteriler tarafından görülebilir.
- İlanda belirtilen tarih geçtiğinde ilan otomatik olarak **"Süresi Doldu"** statüsüne geçer.

### 3. Doğrudan Arama / Yönlendirme
Müşteri ilan açmadan, yakınındaki hizmet sağlayıcıyı harita üzerinde görür ve doğrudan iletişime geçer (abonelik seviyesine göre doğrudan arama veya call center yönlendirmesi).

---

## Müşteri Hizmet Geçmişi

Kayıtlı müşterilerin "Geçmiş" bölümü aşağıdaki etkileşimleri otomatik olarak kaydeder:

| Etkileşim Türü | Geçmişe Düşer mi? |
|---|---|
| Planlı ilan üzerinden teklif kabul edilip hizmet alındı | ✅ |
| Üst plan sağlayıcıyı doğrudan arayarak hizmet alındı | ✅ |
| Call center yönlendirmesi ile hizmet alındı (kayıtlı müşteri) | ✅ |
| Misafir olarak yapılan call center yönlendirmesi | ❌ (hesap olmadığından kaydedilemez) |
| Teklif verildi ama reddedildi / hizmet alınmadı | ❌ |

- Geçmiş kaydı oluşabilmesi için müşterinin **kayıtlı ve giriş yapmış** olması gerekir.
- Yorum ve puanlama yalnızca geçmişe düşmüş (hizmet alınmış) etkileşimler üzerinden yapılabilir.

---

## Senaryolar

### Senaryo 1: Misafir Müşteri – Acil Çekici Çağırma (Alt Plan / Call Center Yönlendirmesi)
1. Kullanıcı uygulamayı açar, üye olmadan "Çekici Bul" seçeneğini seçer.
2. Mobil uygulamada GPS ile konum otomatik alınır; masaüstünde şehir ve ilçe seçimi yapılır. Yakındaki çekici hizmet sağlayıcıları listelenir.
3. Kullanıcı bir sağlayıcının profilini açar; sağlayıcı alt planda olduğundan telefon numarası gizlidir.
4. "Yönlendir" butonuna basar; talep call center sistemine düşer.
5. Call center operatörü müşteriyi arar, şehir ve ilçe bilgisini alır.
6. Operatör dispatch ekranında o bölgeye yakın, seyir halindeki çekicilerin **anlık konumlarını** interaktif harita ve liste üzerinde görür.
7. Uygun çekiciyi seçer; sağlayıcıya bildirim/SMS gönderilir.
8. Müşteri, seçilen sağlayıcı hakkında bilgilendirici SMS ile bilgilendirilir (sağlayıcı adı, tahmini varış süresi).

### Senaryo 2: Kayıtlı Müşteri – Üst Plan Sağlayıcıyı Doğrudan Arama
1. Kullanıcı masaüstü uygulama üzerinden giriş yapar. Şehir olarak "İzmir", ilçe olarak "Bornova" seçer ve forklift hizmeti arar.
2. Üst planda abonesi olan hizmet sağlayıcının profilinde telefon numarası görünür.
3. "Hemen Ara" butonuna basar, doğrudan arama başlar.
4. Sistem bu aramayı tarih/saat kaydıyla hizmet sağlayıcının istatistiklerine işler.


### Senaryo 3: Hizmet Sağlayıcı – Boş Kapasite İlanı Açma
1. Hizmet sağlayıcı paneline giriş yapar.
2. "Boş Kapasite İlanı Oluştur" seçeneğini seçer; güzergah, tarih, araç tipi bilgilerini girer.
3. İlan abonelik kotasından düşülür (kota dolmuşsa ek ilan ücreti ödenir).
4. İlan yayına girer; hem müşteriler hem diğer hizmet sağlayıcılar ilana teklif verebilir.

### Senaryo 4: Hizmet Sağlayıcı – Rapor Görüntüleme
1. Hizmet sağlayıcı panelinde "İstatistikler" bölümüne girer.
2. Belirlenen tarih aralığında kaç kez profilinin görüntülendiğini, kaç kez arandığını (tarih/saat detaylı) görür.
3. Aylık özet raporu PDF olarak indirebilir.

### Senaryo 5: Müşteri – Yorum ve Puanlama
1. Müşteri, daha önce iletişime geçtiği hizmet sağlayıcının profilini açar.
2. Sistem, bu etkileşimi doğruladıktan sonra yorum formunu aktif eder.
3. Müşteri puan ve yorum girer, gönderir.
4. Yorum hizmet sağlayıcının profilinde yayınlanır.

### Senaryo 6: Hizmet Sağlayıcı – Kayıt ve Belge Onayı
1. Hizmet sağlayıcı uygulamaya giriş yapar, kayıt formunu doldurur.
2. Sistem, dinamik olarak tanımlı belge listesini gösterir; sağlayıcı ilgili belgeleri yükler.
3. Abonelik planı seçilir; varsa indirim kodu girilir, tutar güncellenir, ödeme tamamlanır.
4. Profil "Onay Bekliyor" statüsüne düşer.
5. Platform yöneticisi belgeler ve ödeme durumunu inceler, profili "Aktif" olarak onaylar.
6. Hizmet sağlayıcıya onay bildirimi gönderilir, profil platformda yayına girer.

### Senaryo 7: Misafir Müşteri – Misafirden Kayıtlı Üyeliğe Geçiş (Onboarding)
1. Misafir kullanıcı uygulamayı açar ve çekici hizmeti arar; yakındaki sağlayıcılar listelenir.
2. Kullanıcı bir sağlayıcının profilini inceler; yorum yapma veya ilan oluşturma gibi bir işlem yapmak ister.
3. Sistem, bu işlemlerin yalnızca kayıtlı üyelere açık olduğunu belirten bir bilgi ekranı gösterir ve kayıt olmayı önerir.
4. Kullanıcı "Kayıt Ol" butonuna basar; ad soyad, e-posta(opsiyonel), telefon(zorunlu) ve şifre bilgilerini girer.
5. Telefon numarasına OTP (tek kullanımlık kod) gönderilir, kullanıcı doğrular.
6. Hesap oluşturulur, kullanıcı otomatik olarak giriş yapar ve kaldığı sayfaya yönlendirilir.

### Senaryo 8: Kayıtlı Müşteri – Talep İlanı Oluşturma ve Teklif Yönetimi
1. Kayıtlı müşteri giriş yapar ve "İlan Oluştur" bölümüne gider.
2. Hizmet türünü (örn. evden eve nakliyat), tarih/saat aralığını, lokasyonu (nereden-nereye), fotoğraf(opsiyonel) ve açıklama bilgilerini girer.
3. İlan yayına girer; uygun hizmet sağlayıcılar ilana teklif verir. Lokasyona göre hizmet sağlayıcılara bilgilendirici bildirim ve ilan sayfası oluşturulur. 
4. Müşteri gelen teklifleri fiyat, puan ve profil bilgilerine göre karşılaştırır.
5. Uygun teklifi kabul eder; diğer teklifler otomatik olarak reddedilmiş sayılır.
6. Kabul edilen hizmet sağlayıcıya bildirim ve sms gönderilir, müşteriye iletişim bilgisi iletilir.
7. Hizmet tamamlandıktan sonra her iki taraf birbirini değerlendirir (yorum ve puanlama aktif olur).
8. Hizmet sağlayıcıyı sadece hizmet alan müşteriler değerlendirebilir.

### Senaryo 9: Kayıtlı Müşteri – Hizmet Geçmişi ve Şikayet
1. Kayıtlı müşteri profiline girer, "Geçmiş" bölümünden daha önce iletişime geçtiği hizmet sağlayıcıları görür.
2. Bir hizmet sağlayıcıdan memnun kalmadığı bir hizmeti seçer.
3. "Şikayet Oluştur" butonuna basar; şikayet konusunu ve açıklamasını girer, varsa kanıt (fotoğraf, video vb.) ekler.
4. Şikayet platform yöneticisine iletilir; müşteriye başvuru numarası ve bilgilendirme mesajı gönderilir.

### Senaryo 10: Hizmet Sağlayıcı – Abonelik Yenileme ve Plan Yükseltme
1. Hizmet sağlayıcı paneline girer; aboneliğinin bitiş tarihine yaklaştığına dair bildirim almıştır.
2. "Abonelik Yönetimi" sayfasını açar; mevcut planı ve kalan süreyi görür.
3. Mevcut planı yenilemeyi veya üst plana geçmeyi seçer.
4. Varsa indirim kodu girer, güncel fiyatı onaylar ve ödemeyi tamamlar.
5. Yeni dönem için fatura sistem üzerinden oluşturulur ve hizmet sağlayıcıya iletilir.
6. Plan yükseltme anında geçerli olur; üst plana ait özellikler (telefon görünürlüğü vb.) aktif hale gelir.

### Senaryo 11: Hizmet Sağlayıcı – Müşteri Talep İlanına Teklif Verme
1. Hizmet sağlayıcı panelinde "Açık İlanlar" bölümünü görür; kendi hizmet alanına uygun müşteri ilanları listelenir.
2. İlgilendiği ilanı açar; müşterinin talep detaylarını inceler.
3. Teklif fiyatı ve varsa ek notunu girerek teklifi gönderir.
4. Müşteri teklifi kabul ederse hizmet sağlayıcıya bildirim gönderilir ve müşterinin iletişim bilgisi paylaşılır.
5. Müşteri teklifi reddederse veya belirli süre içinde yanıt vermezse hizmet sağlayıcıya bilgilendirme yapılır.

### Senaryo 12: Platform Yöneticisi – Hizmet Sağlayıcı Belge Onayı
1. Yönetici admin paneline girer; "Onay Bekleyenler" listesinde yeni kayıt olmuş hizmet sağlayıcıları görür.
2. Bir sağlayıcının profilini açar; yüklenen belgeleri (ruhsat, sigorta, vergi levhası vb.) inceler.
3. Abonelik ödeme durumunu kontrol eder.
4. Belgeler eksiksiz ve ödeme tamamlanmışsa profili "Aktif" olarak onaylar; hizmet sağlayıcıya bildirim gönderilir.
5. Eksik veya hatalı belge varsa profili "Revizyon Gerekli" statüsüne alır, sağlayıcıya hangi belgenin eksik olduğunu belirten bildirim gönderir.

### Senaryo 13: Platform Yöneticisi – Şikayet İnceleme ve Hesap Askıya Alma
1. Yönetici admin panelinde "Şikayetler" bölümüne girer; bekleyen şikayetleri öncelik sırasına göre listeler.
2. Bir şikayeti açar; müşterinin beyanını, kanıtları ve ilgili hizmet sağlayıcının profilini inceler.
3. Gerekirse hizmet sağlayıcının geçmiş şikayetlerini ve puanını değerlendirir.
4. Şikayet haklı bulunursa hesabı "Askıya Alındı" statüsüne geçirir; sağlayıcı listelerde görünmez, iletişim butonları devre dışı kalır.
5. Askıya alma sebebi yönetici panelinde kayıt altına alınır; şikayeti oluşturan müşteriye sonuç bildirimi gönderilir.

### Senaryo 14: Platform Yöneticisi – Abonelik Planı ve İndirim Kodu Yönetimi
1. Yönetici admin panelinde "Abonelik Planları" bölümüne girer.
2. Mevcut bir planın aylık ilan kotasını günceller; değişiklik kayıt altına alınır, mevcut aboneler etkilenmez.
3. Yeni bir indirim kodu oluşturur: %20 indirim, 30 Nisan'a kadar geçerli, maksimum 50 kullanım, yalnızca Standart plan için geçerli.
4. Kod aktif hale gelir; abonelik satın alma ekranında kullanılabilir duruma geçer.
