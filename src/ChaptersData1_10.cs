using System;
using System.Collections.Generic;

namespace EvHevMasterApp
{
    public static class ChaptersData1_10
    {
        public static void Load(List<ChapterInfo> list)
        {
            // BÖLÜM 1
            list.Add(new ChapterInfo
            {
                Number = 1,
                Title = "Bölüm 1: Hibrit ve Elektrikli Araç Güvenliği (HV Safety)",
                Subtitle = "Yüksek Gerilim Tehlikeleri, KKD (PPE), CAT III Aletler, SMR/HVIL ve 4 Adımlı Güç Kesme Prosedürü",
                Category = "Güvenlik ve Temeller",
                DiagramType = "HV_SAFETY",
                Overview = "Hibrit (HEV), Şarj Edilebilir Hibrit (PHEV) ve Tam Elektrikli Araçlar (BEV/EV), geleneksel 12V sistemlerin yanı sıra 36V'tan 800V+ seviyelerine kadar çıkan ölümcül yüksek gerilim (HV) devreleri içerir. Bu bölüm; voltaj sınıflandırmalarını, kablo renk kodlarını, elektrik akımının insan vücudu üzerindeki fizyolojik etkilerini, Sınıf 0 yalıtımlı eldivenleri, CAT III test cihazlarını, güvenlik kilit (interlock) sistemlerini ve 4 adımlı standart güç kesme (de-energizing) prosedürünü noktasına kadar açıklar.",
                SystemHowItWorks = "Yüksek gerilim güvenlik mimarisi üç katmanlı koruma ile çalışır:\n" +
                    "1) Fiziksel ve Görsel İzolasyon: HV batarya ve tüm güç kabloları şasiden tamamen izole edilmiştir (yüzer/floating sistem - şasi topraklaması kullanılmaz) ve 60V üzerindeki tüm kablolar uluslararası standart gereği parlak TURUNCU (Orange) kılıfla kaplanmıştır.\n" +
                    "2) Sistem Ana Röleleri (SMR / Kontaktörler): HV batarya paketinin pozitif ve negatif çıkışlarında bulunan bilgisayar kontrollü ağır hizmet röleleridir. Kontak kapatıldığında, hava yastığı (SRS) açıldığında, araç suya battığında veya izolasyon kaçağı algılandığında SMR'ler açılarak yüksek voltajı batarya kutusunun içine hapseder.\n" +
                    "3) Yerel Güvenlik Kilit Döngüsü (Local Safety Interlock / HVIL): İnvertör kapağı, servis fişi (service plug) ve HV konektörlerden geçen düşük voltajlı (5V/12V) bir sinyal devresidir. Herhangi bir HV kapağı veya konektörü açıldığında bu düşük voltaj döngüsü daha HV pinleri ayrılmadan önce kesilir ve kontrol modülü milisaniyeler içinde SMR kontaktörlerini açarak ark oluşumunu ve çarpılmayı önler.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "1.1 Yüksek Gerilim (HV) Tanımı, Kablo Renkleri ve İnsan Vücuduna Etkileri",
                        Content = "Otomotiv endüstrisinde gerilim seviyeleri tehlike derecesine göre üç ana gruba ayrılır:\n" +
                            "• Düşük Gerilim (12V – 14V DC): Geleneksel kurşun-asit/AGM yardımcı akü devresidir. Elektrik çarpması riski yoktur; ancak kısa devre durumunda yüksek akım nedeniyle ciddi yanık ve yangın tehlikesi vardır.\n" +
                            "• Orta Gerilim (14V – 60V DC/AC): Doğrudan elektrik çarpması tehlikesi oluşturmaz ancak devre yük altındayken konektör ayrılırsa tehlikeli elektrik arkı (arc flash) oluşur. Kablo rengi MAVİ (Örn: GM BAS 36V/42V) veya SARI (Örn: Toyota/Lexus 42V elektrikli direksiyon) olarak kodlanır.\n" +
                            "• Yüksek Gerilim (60V Üzeri DC veya 30V+ AC): Ölümcül elektrik çarpması ve şiddetli ark yanığı tehlikesi vardır. Tüm HEV/EV araçlarda 60V üzerindeki kablolar ve konektörler parlak TURUNCU renktedir.\n\n" +
                            "Elektrik Akımının (Amper) İnsan Vücudu Üzerindeki Etkileri:\n" +
                            "• 1 mA (0.001 A): Hafif karıncalanma hissi (algılama eşiği).\n" +
                            "• 2 – 5 mA: Hafif şok; istemsiz refleksle eli geri çekmeye neden olur.\n" +
                            "• 6 – 25 mA: Ağrılı şok, kas kontrolünün kaybı ve 'kas kilitlenmesi' (kişi tuttuğu kabloyu bırakamaz).\n" +
                            "• 26 – 150 mA: Şiddetli ağrı, solunum durması, ventriküler fibrilasyon (kalp ritminin bozulması), muhtemelen ölümcül.\n" +
                            "• 1.000 mA (1 Amper) ve üzeri: Kalp durması, iç organ ve doku yanıkları, kesin ölümcül.\n\n" +
                            "Tek El Kuralı (One-Hand Rule): Yüksek gerilim devrelerinde ölçüm yaparken veya parça sökerken akımın bir elden girip kalp üzerinden diğer ele geçmesini önlemek için bir el daima cepte veya arkada tutulmalı, işlem yalnızca TEK EL ile yapılmalıdır.",
                        KeyPoints = new[]
                        {
                            "14-60V arası Mavi/Sarı kablo (ark tehlikesi); 60V üzeri Turuncu kablo (ölümcül HV tehlikesi).",
                            "26 mA üzeri akımlar kalp fibrilasyonu ile öldürücüdür; insan vücudu ıslakken direnci 1.000 Ohm altına düşebilir.",
                            "Kalp pili (Pacemaker) veya ICD taşıyan kişiler güçlü elektromanyetik alanlar nedeniyle EV/HEV üzerinde çalışmamalıdır.",
                            "Gösterge panelinde READY (Hazır) ışığı yanıyorsa araç aktiftir; sessiz olması kapalı olduğu anlamına gelmez!"
                        },
                        TechnicalSpecs = "LV: 12-14V | Orta: 14-60V (Mavi/Sarı) | HV: >60V DC (Turuncu) | Ölümcül Akım Eşiği: >26 mA | Kas Kilitlenmesi: 6-25 mA"
                    },
                    new ChapterSection
                    {
                        Title = "1.2 Kişisel Koruyucu Donanım (KKD / PPE) ve HV Eldiven Testi",
                        Content = "Yüksek gerilim sistemlerinde çalışırken kullanılması zorunlu KKD (PPE) ekipmanları:\n" +
                            "1) Yüksek Gerilim Yalıtımlı Eldivenler (HV Gloves): ANSI/ASTM standardına göre 'Sınıf 0 (Class 0)' dereceli, en az 1.000V AC / 1.500V DC çalışma voltajına dayanıklı kauçuk eldivenler kullanılmalıdır. Kauçuk eldivenin delinmesini ve yırtılmasını önlemek için üzerine mutlaka temiz DERİ koruyucu eldiven (leather protector) giyilmelidir. Kauçuk eldivenin manşeti deri eldivenden en az 50 mm (1/2 inç) daha uzun olmalıdır.\n" +
                            "2) Eldivenlerin Muayenesi ve 6 Aylık OSHA Testi: OSHA kuralları gereği HV eldivenler kullanılmasa bile her 6 AYDA BİR yetkili akredite laboratuvarda dielektrik testinden geçirilmeli ve üzerine tarih damgası vurulmalıdır. Ayrıca her kullanımdan önce teknisyen tarafından gözle kontrol edilmeli ve 'Yuvarlama / Şişirme Testi (Roll Test)' yapılmalıdır: Eldiven ağzından tutularak manşetten parmak uçlarına doğru rulo yapılır, havanın sıkıştığı parmak ve avuç kısmında iğne deliği veya hava kaçağı olup olmadığı dinlenir ve hissedilir (veya Salisbury G99 eldiven şişirme aparatı kullanılır).\n" +
                            "3) Göz ve Vücut Koruması: Metal çerçevesiz (plastik çerçeveli), yan korumalı ANSI Z87.1 güvenlik gözlüğü ve tam yüz siperliği (face shield), %100 pamuklu uzun kollu iş kıyafeti, yalıtımlı kauçuk tabanlı ayakkabı.\n" +
                            "4) Atölye Güvenlik Ekipmanları: Yalıtımlı kauçuk yer paspası, C Sınıfı (elektrik yangını) veya ABC kuru kimyevi tozlu yangın söndürücü, 10-foot (3 metre) fiberglas kurtarma kancası (Hot Stick / Çoban Kancası - çarpılan kişiyi çekmek için) ve aracın etrafına/tavanına yerleştirilen 'Yüksek Gerilim Çalışması' uyarı konileri.",
                        KeyPoints = new[]
                        {
                            "KRİTİK UYARI: HV kauçuk eldivenleri şişirmek için ASLA atölye basınçlı havası kullanmayın! Basınçlı hava kauçuğu esnetir ve içindeki yağ/nem eldiveni bozar.",
                            "Petrol türevleri, el kremleri, deterjanlar kauçuk eldivene zarar verir; terlemeyi önlemek için özel eldiven pudrası (glove dust) kullanılır.",
                            "Çalışmaya başlamadan önce yüzük, saat, kolye, kemer tokası ve cepteki metal eşyalar (anahtar, bozuk para) çıkarılmalıdır.",
                            "Eldivenler katlanmadan, güneş ışığından ve kesici aletlerden uzak, havalandırmalı kanvas çantasında saklanmalıdır."
                        },
                        TechnicalSpecs = "Eldiven Sınıfı: Class 0 (1.000V AC / 1.500V DC) | Laboratuvar Test Periyodu: 6 Ay (OSHA) | Yangın Söndürücü: Sınıf C / ABC"
                    },
                    new ChapterSection
                    {
                        Title = "1.3 CAT III 1000V Ölçüm Cihazları, Megohmmetre ve İzoleli El Aletleri",
                        Content = "Uluslararası Elektroteknik Komisyonu (IEC) dijital multimetreleri (DMM) geçici voltaj sıçramalarına (transient spikes) karşı dayanıklılıklarına göre 4 kategoriye ayırır:\n" +
                            "• CAT I: Düşük enerjili elektronik devreler (HEV/EV için KESİNLİKLE YETERSİZDİR).\n" +
                            "• CAT II: Ev içi priz ve küçük ev aletleri.\n" +
                            "• CAT III: Hibrit ve elektrikli araçlarda çalışmak için ZORUNLU MİNİMUM standarttır! Hem multimetre (en az CAT III 600V veya 1.000V) hem de test probları/kabloları CAT III 1.000V sertifikalı olmalıdır.\n" +
                            "• CAT IV: Ana elektrik şebekesi ve dış hat bağlantıları (pens ampermetrelerde sık görülür).\n\n" +
                            "Megohmmetre (İzolasyon Test Cihazı - Örn: Fluke 1587): Standart DMM sadece 1.5V–9V pil voltajıyla direnç ölçtüğü için yüksek voltaj altında oluşan yalıtım kaçaklarını tespit edemez. Megohmmetre, dahili DC-DC yükselticisi ile test uçlarına 500V veya 1.000V DC gerilim uygular ve HV kabloları/motor sargıları ile araç şasisi arasındaki yalıtım direncini Megohm (MΩ = 1.000.000 Ohm) cinsinden ölçer. Sağlam bir sistemde izolasyon direnci 1,0 MΩ üzerinde (genellikle 2,2 MΩ – 22,2 MΩ arası) olmalıdır.",
                        KeyPoints = new[]
                        {
                            "Live-Dead-Live (Canlı-Ölü-Canlı) Kuralı: 0V doğrulaması yapmadan önce DMM'yi bilinen sağlam bir 12V aküde test edin, ardından HV ölçümünü yapın, sonra tekrar 12V aküde DMM'nin hala sağlam olduğunu doğrulayın.",
                            "Tüm lokma, cırcır, pense ve tornavidalar 1.000V IEC 60900 yalıtımlı (çift katmanlı sarı/kırmızı izoleli) olmalıdır."
                        },
                        TechnicalSpecs = "Zorunlu DMM: CAT III 1.000V | İzolasyon Test Gerilimi: 500V / 1.000V DC | Minimum Sağlam İzolasyon: > 1.0 MΩ"
                    },
                    new ChapterSection
                    {
                        Title = "1.4 Yüksek Gerilim Sisteminin Gücünü Kesme (4 Adımlı De-energizing Prosedürü)",
                        Content = "Yağ değişimi, silecek, lastik rotasyonu veya 12V aksesuar bakımı gibi rutin işlemlerde HV gücünü kesmeye gerek yoktur. Ancak HV batarya, invertör/konvertör, elektrik motoru, HV klima kompresörü veya turuncu kablolar üzerinde çalışırken şu 4 ADIMLI PROSEDÜR eksiksiz uygulanmalıdır:\n\n" +
                            "• ADIM 1 (Kontağı Kapatma ve Anahtarı Uzaklaştırma): Gösterge panelindeki READY ışığının söndüğünü doğrulayın, kontağı OFF konumuna alın. Akıllı anahtar (Smart Key / Keyless) veya telefon-anahtar (PAAK) sistemini aracın uyanmasını önlemek için araçtan en az 15 feet (5 metre) uzağa götürün ve kilitli bir kutuya koyun.\n" +
                            "• ADIM 2 (12V Yardımcı Gücü Kesme ve Kapasitör Deşarj Süresi): 12V yardımcı akünün negatif (-) kutup başını sökün (veya HV kontrol sigortasını/rölesini çıkarın) ve kutup başını izole edin. İnvertör içindeki yüksek voltajlı kondansatörlerin (kapasitörlerin) güvenli şekilde deşarj olması için üretici talimatına göre 5 ila 15 dakika (standart olarak EN AZ 10 DAKİKA) bekleyin.\n" +
                            "• ADIM 3 (HV Servis Fişini / Manual Disconnect Sökme): Sınıf 0 HV kauçuk + deri eldivenlerinizi giyin (önce şişirme testi yapın!). HV batarya üzerindeki turuncu Servis Fişini (Service Plug / Manual Service Disconnect - MSD) veya ana HV sigortasını kilidini açarak çıkarın. Çıkarılan fişi başka birinin takmaması için cebinize veya kilitli kutuya koyun (LOTO - Kilitleme/Etiketleme).\n" +
                            "• ADIM 4 (0 Volt Doğrulaması - Live-Dead-Live): HV eldivenleriniz takılıyken CAT III 1.000V DMM'yi DC Volt kademesine alın. Önce 12V aküde cihazın çalıştığını doğrulayın. Ardından invertör kapağını açıp HV pozitif (+), HV negatif (-) terminalleri arasında ve her bir terminal ile şasi topraklaması arasında TEK EL KURALI ile ölçüm yaparak 0.0 Volt (veya < 3V) olduğunu kesin olarak doğrulayın.",
                        KeyPoints = new[]
                        {
                            "Servis fişi (Service Plug) batarya paketini tam ortadan ikiye böler ve içinde ayrıca HVIL güvenlik pimi ile ana yüksek akım sigortasını barındırır.",
                            "Kalıcı mıknatıslı (PM) tahrik motoruna sahip bir aracı HV kabloları sökülüyken atölyede İTMEYİN! Tekerlekler döndüğünde motor jeneratör gibi çalışıp yüksek voltaj üretir. Kablo uçlarını yalıtın ve tekerlekli taşıma arabası (dolly) kullanın.",
                            "AVAS (Akustik Araç Uyarı Sistemi): Eylül 2020'den itibaren üretilen tüm EV/HEV araçlar 19 MPH (30 km/s) altında yayaları uyarmak için dış hoparlörden yapay ses üretmek zorundadır."
                        },
                        TechnicalSpecs = "Anahtar Mesafesi: Min 15 ft (5 m) | Kapasitör Bekleme Süresi: 5-15 dk (Std 10 dk) | Doğrulama: 0V DC (HV+ / HV- / Şasi)"
                    }
                },
                CriticalWarnings = new[]
                {
                    "DİKKAT: 12V yardımcı akü sökülse ve servis fişi çekilse bile HV batarya modüllerinin kendi içinde daima tam voltaj (200V–800V) mevcuttur!",
                    "DİKKAT: HV eldivenleri olmadan servis fişine veya açık invertör terminallerine kesinlikle dokunmayın!",
                    "DİKKAT: Aracı kriko veya liftle kaldırırken alt şasideki turuncu HV kablo kanallarına, batarya soğutma borularına ve batarya taban plakasına asla baskı uygulamayın!"
                },
                DiagnosticSummary = new[]
                {
                    "HVIL açık devre hatası varsa: Önce servis fişinin tam kilitlenip kilitlenmediğini (ikinci hareket/sürgü) ve invertör kapak anahtarını kontrol edin.",
                    "İzolasyon hatası (P0AA6) varsa: Megohmmetre ile sırasıyla HV batarya, invertör, MG1/MG2 statorları ve HV AC kompresörünü ayırarak 500V/1000V altında <1 MΩ düşen bileşeni tespit edin."
                }
            });

            // BÖLÜM 2
            list.Add(new ChapterInfo
            {
                Number = 2,
                Title = "Bölüm 2: Elektrikli ve Hibrit Elektrikli Araçlara Giriş",
                Subtitle = "HEV/PHEV/BEV Sınıflandırması, Hibrit Seviyeleri, Seri/Paralel Mimariler ve Motor Sayıları",
                Category = "Güvenlik ve Temeller",
                DiagramType = "HYBRID_TYPES",
                Overview = "Bu bölüm elektrikli ve hibrit araçların tarihsel gelişimini, içten yanmalı motor (ICE) ile elektrik motorlarının tork/verimlilik karşılaştırmasını, voltaj seviyelerine göre hibrit sınıflandırmalarını (Mikro, Hafif, Orta, Tam), güç aktarma mimarilerini (Seri, Paralel, Seri-Paralel) ve EV çekme/bakım prosedürlerini detaylandırır.",
                SystemHowItWorks = "Hibrit araçlar, benzinli motorun (ICE) en verimsiz olduğu kalkış ve düşük hız anlarında elektrik motorunun 0 RPM'den itibaren ürettiği maksimum torku kullanır; yavaşlama sırasında ise tekerleklerin kinetik enerjisini rejeneratif frenleme ile elektriğe çevirerek bataryada depolar. Elektrik motoru %85–%90+ verimlilikle çalışırken, benzinli motor yalnızca %35 civarında termal verimliliğe sahiptir. Ayrıca HEV'lerdeki motor-jeneratör (MG1), benzinli motoru geleneksel marş motoru gibi 100–300 RPM'de değil, doğrudan ~1.000 RPM devirde sarsıntısızca döndürerek çalıştırır.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "2.1 Tanımlar, Tarihçe ve Elektrik Motoru vs ICE Tork Karakteristiği",
                        Content = "• HEV (Hibrit Elektrikli Araç): Tahrik için hem içten yanmalı motor (ICE) hem de elektrik motoru kullanan araçtır; dışarıdan fişle şarj edilmez.\n" +
                            "• PHEV (Şarj Edilebilir Hibrit): Şebekeden şarj edilebilen daha büyük kapasiteli bataryaya sahip olan, bataryası bitene kadar (~20–50 mil) tam elektrikli gidebilen, sonrasında normal hibrit gibi çalışan araçtır.\n" +
                            "• BEV / EV (Bataryalı Elektrikli Araç): İçten yanmalı motoru olmayan, yalnızca batarya ve elektrik motoruyla çalışan Sıfır Emisyonlu Araçtır (ZEV).\n" +
                            "• PAAK (Phone As A Key): Akıllı telefon veya akıllı saat uygulaması üzerinden Bluetooth/UWB ile aracın kilitlerini açma ve çalıştırma teknolojisidir.\n\n" +
                            "Tarihsel Gelişim:\n" +
                            "• 1900 yılında ABD'de satılan araçların %40'ı buharlı, %38'i elektrikli (Baker Electric 1903, Detroit Electric 1907–1939) ve sadece %22'si benzinliydi.\n" +
                            "• Dünyanın ilk hibrit aracı 1901 yılında Ferdinand Porsche tarafından yapılan 'Lohner-Porsche Mixte Hybrid' modelidir. Bunu Owen Magnetic (1915–1922) ve Woods Dual Power (1915–1918) izlemiştir.\n" +
                            "• Modern seri üretim hibrit çağı 1997'de Japonya'da Toyota Prius, 1999'da ABD'de Honda Insight ve 2001'de ABD'de Toyota Prius satışı ile başlamıştır.",
                        KeyPoints = new[]
                        {
                            "Elektrik motoru 0 RPM'den temel hıza (~1.500 RPM) kadar MAKSİMUM SABİT TORK üretir; bu nedenle çok vitesli şanzımana ve debriyaja ihtiyaç duymaz.",
                            "İçten yanmalı motor (ICE) ise 0 RPM'de tork üretemez, tork üretmek için belirli bir devir bandına (2.500–4.500 RPM) ve çok vitesli şanzımana muhtaçtır."
                        },
                        TechnicalSpecs = "Elektrik Motor Verimi: %85-%90+ | ICE Verimi: ≤%35 | HEV Marş Devri: ~1.000 RPM (Geleneksel: 100-300 RPM)"
                    },
                    new ChapterSection
                    {
                        Title = "2.2 Voltaj ve Yeteneğe Göre Hibrit Seviyeleri (Mikro, Hafif, Orta, Tam)",
                        Content = "1) Mikro Hibrit (Micro Hybrid - 12V Stop-Start): Güçlendirilmiş 12V AGM/EFB akü (veya çift akü / ultrakapasitör) ve ağır hizmet tipi marş motoru kullanır. Araç durduğunda motoru kapatır (rölanti durdurma). Aracı elektrikle hareket ettiremez. Yakıt tasarrufu: ~%3–%5.\n" +
                            "2) Hafif Hibrit (Mild Hybrid - 36V ila 48V): 36V veya 48V batarya (42V şarj voltajı) ve kayış tahrikli entegre marş-jeneratör (BAS / ISG) kullanır. Rölanti durdurma + rejeneratif frenleme + kalkışta sınırlı tork desteği sağlar. Aracı tek başına elektrikle hareket ettiremez. Yakıt tasarrufu: %8 – %15 (Örn: GM Silverado PHT, Saturn VUE BAS, Ram 1500 eTorque 48V).\n" +
                            "3) Orta Hibrit (Medium Hybrid - 144V ila 158V): Krank miline bağlı ince bir motor-jeneratör kullanır. Rölanti durdurma, rejeneratif frenleme ve hızlanmada güçlü motor desteği sağlar ancak aracı durma noktasından tek başına elektrikle kaldıramaz. Yakıt tasarrufu: %20 – %25 (Örn: Honda Insight, Civic Hybrid, Accord IMA). [Not: Mikro, Hafif ve Orta hibritlerin tümüne 'Yardımcı Hibrit (Assist Hybrid)' denir.]\n" +
                            "4) Tam / Güçlü Hibrit (Full / Strong Hybrid - 200V ila 650V+): Aracı yalnızca elektrik motoruyla (EV modunda) hareket ettirebilir. Yakıt tasarrufu: %30 – %50 (Örn: Toyota Prius/Camry/Highlander, Ford Escape Hybrid, GM 2-Mode).",
                        KeyPoints = new[]
                        {
                            "Bir hibrit aracın 'Tam Hibrit (Full Hybrid)' sayılabilmesi için durma noktasından sadece elektrik motoruyla kalkış yapabilmesi şarttır.",
                            "Hafif hibritler (48V) 60V sınırının altında kaldığı için turuncu HV kablosu ve ağır HV güvenlik prosedürleri gerektirmeden %8-%15 tasarruf sunar."
                        },
                        TechnicalSpecs = "Mikro: 12V | Hafif (Mild): 36-48V (%8-15 tasarruf) | Orta: 144-158V (%20-25 tasarruf) | Tam (Full): 200-650V+ (%30-50 tasarruf)"
                    },
                    new ChapterSection
                    {
                        Title = "2.3 Güç Aktarma Konfigürasyonları (Seri, Paralel, Seri-Paralel) ve Motor Sayıları",
                        Content = "• Seri Hibrit (Series Hybrid): İçten yanmalı motor (ICE) tekerleklere mekanik olarak HİÇBİR ZAMAN bağlanmaz; yalnızca jeneratörü döndürerek elektrik üretir. Tekerlekleri sadece elektrik motoru tahrik eder (Örn: Chevrolet Volt düşük/orta hızlarda, BMW i3 REx, dizel-elektrikli lokomotifler). Avantajı: Mekanik şanzıman gerekmez, ICE hep en verimli devirde çalışır. Dezavantajı: Enerji iki kez dönüştürüldüğü (Mekanik -> Elektrik -> Mekanik) için otoyol sabit hızında kayıp oluşur.\n" +
                            "• Paralel Hibrit (Parallel Hybrid): Hem ICE hem de elektrik motoru mekanik olarak şanzımana/tekerleklere bağlıdır ve aracı birlikte veya ayrı ayrı döndürür (Örn: Honda IMA, Hyundai/Kia tek motorlu hibritler).\n" +
                            "• Seri-Paralel Hibrit (Series-Parallel / Power-Split): Gezegen (planet) dişli seti ve iki motor-jeneratör (MG1 ve MG2) kullanarak hem seri hem paralel hibritin avantajlarını birleştirir. Araç dururken bile ICE çalışıp MG1 üzerinden bataryayı şarj edebilir (Örn: Toyota Hybrid Synergy Drive - HSD, Ford Escape/Fusion Hybrid).\n\n" +
                            "Motor Sayısına Göre Sistemler:\n" +
                            "• 1 Motorlu Sistem: Krank mili ile şanzıman arasında tek bir M/G bulunur (Honda IMA).\n" +
                            "• 2 Motorlu Sistem: MG1 (M/G A) benzinli motoru çalıştırır, jeneratör olarak HV aküyü şarj eder ve dişli oranını kontrol eder; MG2 (M/G B) ise doğrudan tekerlekleri tahrik eder ve rejeneratif frenleme yapar.\n" +
                            "• 3 Motorlu Sistem (E-Four / AWD): Önde MG1 ve MG2'ye ek olarak arka aks üzerinde üçüncü bir elektrik motoru (MGR - Motor Generator Rear) bulunur. Mekanik şaft veya arazi şanzımanı olmadan 4 tekerlekten çekiş (AWD) ve arka aks rejenerasyonu sağlar (Örn: Toyota Highlander Hybrid, Lexus RX400h/450h).",
                        KeyPoints = new[]
                        {
                            "Toyota ve Ford güç bölüşümlü sistemlerde MG1 = Marş + Jeneratör + Oran kontrolü; MG2 = Ana çekiş + Rejeneratif frenleme; MGR = Arka aks AWD motorudur."
                        },
                        TechnicalSpecs = "MG1: Marş/Şarj/Sun Gear | MG2: Tahrik/Regen/Ring Gear | MGR: Arka Aks AWD Tahriki"
                    },
                    new ChapterSection
                    {
                        Title = "2.4 EV Çekme (Towing) Prosedürü ve Akustik Köpüklü Lastik Vaka Çalışması",
                        Content = "Elektrikli Araçların Çekilmesi (Örn: Chevrolet Bolt EV Prosedürü):\n" +
                            "EV ve HEV araçları çekmenin en güvenli yolu 4 tekerleğin de yerden kesildiği kayar kasa (flatbed) çekici veya tahrik tekerleklerinin dolly (tekerlekli kızak) üzerine alınmasıdır. Eğer Chevrolet Bolt gibi önden çekişli bir EV arka tekerlekleri yerdeyken çekilecekse, Elektrikli Park Freninin (EPB) kendi kendine devreye girip arka tekerlekleri kilitlemesini önlemek için:\n" +
                            "1) Sürücü kapısı açık tutulmalı,\n" +
                            "2) 12V yardımcı akünün negatif kutup başı sökülmeli,\n" +
                            "3) Çekme öncesinde arka tekerleklerin serbestçe döndüğü doğrulanmalıdır.\n\n" +
                            "VAKA ÇALIŞMASI (Titreşen Tesla Model Y): Otoyol hızlarında direksiyonda şiddetli titreşim şikayetiyle gelen Tesla Model Y'de sağ ön tekerlek 0.25 oz balans ağırlığı isterken sol ön tekerlek 4 oz'dan fazla ağırlık istedi ve balans sonrası titreşim daha da arttı. Lastik söküldüğünde, yol gürültüsünü azaltmak için lastiğin iç yüzeyine yapıştırılmış olan 'akustik sünger/köpük (acoustic foam)' tabakasının kopup bir noktada toplandığı görüldü. Köpük tamamen çıkarılıp lastik yeniden balanslandı ve titreşim tamamen çözüldü.",
                        KeyPoints = new[]
                        {
                            "EV araçlarda motor sesi olmadığı için yol ve lastik rezonans gürültüsü belirgindir; bu nedenle akustik köpüklü lastikler kullanılır.",
                            "Balans makinesinde sürekli değişen veya aşırı yüksek (>4 oz) balans isteyen EV lastiklerinde ilk bakılacak yer iç akustik köpüğün kopmasıdır."
                        },
                        TechnicalSpecs = "Çekme Kuralı: Flatbed veya Dolly | EPB Kilit Önleme: Kapı açık + 12V Akü Negatif Sökümü"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Tahrik tekerlekleri yerdeyken çekilen bir EV/HEV'de kalıcı mıknatıslı motor aşırı ısınıp şanzımanı yağsız bırakabilir ve invertöre yüksek voltaj basarak yangın çıkarabilir!"
                },
                DiagnosticSummary = new[]
                {
                    "Yüksek hızda EV direksiyon titreşimi ve tutarsız balans: Lastik içi akustik köpük ayrılmasını kontrol edin."
                }
            });

            // BÖLÜM 3
            list.Add(new ChapterInfo
            {
                Number = 3,
                Title = "Bölüm 3: Sağlık ve Çevre Konuları",
                Subtitle = "Karbon Kimyası, Sera Gazları, Ozon (Troposfer vs Stratosfer), UV Işınları ve pH / Asit Yağmuru",
                Category = "Güvenlik ve Temeller",
                DiagramType = "ENVIRONMENT_PH",
                Overview = "Bu bölüm hibrit ve elektrikli araçların geliştirilmesinin arkasındaki çevresel ve kimyasal nedenleri; hidrokarbon yakıtların karbon/hidrojen oranlarını, sera gazlarını (GHG), yer seviyesi zararlı ozon ile üst atmosfer koruyucu ozon arasındaki farkı, UV radyasyon türlerini, asit yağmurlarını ve kimyasal pH nötralizasyon prensiplerini açıklar.",
                SystemHowItWorks = "Fosil yakıtların (benzin, dizel, kömür) yanması sonucunda atmosferdeki karbondioksit (CO2) miktarı sanayi devriminden bu yana %25'ten fazla artmıştır. Tipik bir içten yanmalı araç her yıl kendi ağırlığı kadar CO2 gazını atmosfere salar. Atmosferdeki sera gazları güneşten gelen kısa dalgaboylu ışınları geçirir ancak dünyadan yansıyan uzun dalgaboylu kızılötesi (ısı) enerjisini hapsederek küresel ısınmaya yol açar.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "3.1 Yakıtların Karbon/Hidrojen Oranları ve Sera Gazları (GHG)",
                        Content = "Enerji kaynaklarının içeriğindeki Karbon (C) azaldıkça ve Hidrojen (H) arttıkça yanma daha temiz olur:\n" +
                            "• Hidrojen Gazı (H2): %0 Karbon, %100 Hidrojen (Sıfır CO2 emisyonu, sadece su buharı üretir).\n" +
                            "• Metan / Doğalgaz (CH4): %20 Karbon, %80 Hidrojen.\n" +
                            "• Benzin: %31 Karbon, %69 Hidrojen.\n" +
                            "• Ham Petrol: %36 Karbon, %64 Hidrojen.\n" +
                            "• Kömür: %62 Karbon, %36 Hidrojen.\n" +
                            "• Odun / Ahşap: %90 Karbon, %10 Hidrojen.\n\n" +
                            "Başlıca Sera Gazları (GHG): Su buharı (H2O), Karbondioksit (CO2), Metan (CH4), Azot Oksit (N2O) ve Kloroflorokarbonlar (CFC).\n" +
                            "Karbon Tutma (Carbon Sequestration): Endüstriyel tesislerde oluşan CO2 gazının yakalanarak atmosfere salınmak yerine yeraltındaki derin kayaç formasyonlarına veya eski petrol yataklarına geri pompalanması işlemidir.",
                        KeyPoints = new[]
                        {
                            "Bir galon (3.78 litre) benzinin ağırlığı sadece ~6 lb (2.7 kg) olmasına rağmen, yanma sırasında havadaki oksijen atomlarıyla (O2) birleştiği için egzozdan ~19.4 lb (8.8 kg) CO2 çıkar!"
                        },
                        TechnicalSpecs = "Hidrojen: %0 C / %100 H | Metan: %20 C | Benzin: %31 C | Kömür: %62 C | Sanayi Sonrası CO2 Artışı: >%25"
                    },
                    new ChapterSection
                    {
                        Title = "3.2 Ozon (O3), Smog ve Ultraviyole (UV) Radyasyon Türleri",
                        Content = "Ozon (O3), üç oksijen atomundan oluşan bir moleküldür ve bulunduğu atmosfer katmanına göre iki zıt etkiye sahiptir:\n" +
                            "1) Yer Seviyesi Ozon (Troposferik Ozon - 'Kötü Ozon' / Smog): Doğrudan egzozdan çıkmaz; araçlardan çıkan Azot Oksitler (NOx) ile Yanmamış Hidrokarbonların (HC / VOC) güneş ışığı (UV) altında reaksiyona girmesiyle oluşur (NOx + HC + Güneş Işığı = Ozon/Smog). Göz tahrişi, öksürük, astım krizleri, akciğer iltihabı ve solunum yolu hastalıklarına neden olur.\n" +
                            "2) Üst Atmosfer Ozonu (Stratosferik Ozon - 'İyi Ozon'): Yeryüzünden 10–50 km yüksekte bulunur ve dünyayı güneşin zararlı UV ışınlarından korur. Eski klima gazları (CFC / R-12, HCFC), Halonlar ve Metil Bromür gibi Ozon İnceltici Maddeler (ODS) tarafından tahrip edilir.\n\n" +
                            "Ultraviyole (UV) Işın Türleri:\n" +
                            "• UVA: Ozon tabakası tarafından emilmez; cilde ulaşır ancak nispeten daha az zararlıdır.\n" +
                            "• UVB: Ozon tabakası tarafından kısmen emilir. Güneş yanığı, cilt kanseri ve gözde katarakt oluşumunun BİR NUMARALI sorumlusudur!\n" +
                            "• UVC: En yüksek enerjili ışındır ancak üst atmosferdeki ozon ve oksijen tarafından tamamen emilir.",
                        KeyPoints = new[]
                        {
                            "Yüksek rakımlı bölgelerde (1.000 – 5.000+ feet) üzerindeki atmosfer ve sütun ozon tabakası daha ince olduğu için UVB maruziyeti ve güneş yanığı riski çok daha yüksektir."
                        },
                        TechnicalSpecs = "Smog Denklemi: NOx + HC + Güneş Işığı = Troposferik O3 | En Tehlikeli UV: UVB (Cilt kanseri / Katarakt)"
                    },
                    new ChapterSection
                    {
                        Title = "3.3 Asit Yağmuru, pH Ölçeği ve Batarya Elektrolit Nötralizasyonu",
                        Content = "pH ölçeği 0 ile 14 arasında bir çözeltinin asitlik veya bazlık (alkalinlik) derecesini gösterir:\n" +
                            "• pH = 7.0: Tam Nötr (Saf su).\n" +
                            "• pH < 7.0: Asidik (Örn: Normal temiz yağmur suyu atmosferik CO2 nedeniyle pH ~5.5'tir; SO2 ve NOx gazlarının sülfürik ve nitrik aside dönüşmesiyle oluşan Asit Yağmurunun pH değeri 4.3'e kadar düşer. 12V Kurşun-Asit akü elektroliti H2SO4 ise pH ~1.0 kuvvetli asittir).\n" +
                            "• pH > 7.0: Bazik / Alkalin (Örn: Kabartma tozu pH ~8.3; NiMH Yüksek Gerilim Bataryalarında kullanılan Potasyum Hidroksit KOH elektroliti ise pH ~13.5 kuvvetli baz/alkalindir).\n\n" +
                            "VAKA ÇALIŞMASI (1937 Ford Boya Renk Değişimi): Otomobil müzesindeki mavi renkli 1937 Ford'un boyası sprey cila uygulandıktan sonra mora döndü. Yapılan incelemede sprey cilanın Güvenlik Bilgi Formunda (SDS) pH değerinin 5–6 (hafif asidik) olduğu görüldü; eski tip organik boya pigmentleri asitle reaksiyona girmişti. pH 7 (nötr) cila kullanılarak sorun giderildi.\n" +
                            "ATÖLYE KURALI: 12V Kurşun-asit akü sızıntısı bazik karbonat (kabartma tozu + su) ile nötralize edilirken; NiMH HV batarya elektrolit (KOH - bazik) sızıntısı zayıf bir asit olan SİRKE veya BORİK ASİT çözeltisi ile nötralize edilir!",
                        KeyPoints = new[]
                        {
                            "12V Akü (H2SO4 - Asit) -> Karbonat/Kabartma tozu (Baz) ile temizlenir.",
                            "NiMH HV Batarya (KOH - Alkalin/Baz, pH 13.5) -> Borik Asit veya Sirke (Asit) ile nötralize edilir!"
                        },
                        TechnicalSpecs = "Saf Su: pH 7 | Normal Yağmur: pH 5.5 | Asit Yağmuru: pH 4.3 | NiMH KOH Elektrolit: pH 13.5 (Alkalin)"
                    }
                },
                CriticalWarnings = new[]
                {
                    "NiMH yüksek gerilim bataryalarından sızan beyaz kristalli Potasyum Hidroksit (KOH) şiddetli kostik (alkalin) yanıklara ve körlüğe yol açar; üzerine asla kabartma tozu dökmeyin, borik asit veya sirke kullanın!"
                },
                DiagnosticSummary = new[]
                {
                    "Atölyedeki her kimyasalın pH ve ilk yardım bilgisini SDS (Güvenlik Bilgi Formu) üzerinden kontrol edin."
                }
            });

            // BÖLÜM 4
            list.Add(new ChapterInfo
            {
                Number = 4,
                Title = "Bölüm 4: Hibrit Motor Sistemleri (ICE)",
                Subtitle = "Atkinson Çevrimi, Ofset Krank Mili, VVT/OCV Kontrolü, Termos Isı Depolama, Bakım Modu ve Motor Testleri",
                Category = "Motor ve Bakım",
                DiagramType = "ATKINSON_VVT",
                Overview = "Hibrit araçlarda kullanılan içten yanmalı motorlar (ICE), geleneksel motorlardan çok farklı tasarım ve kontrol stratejilerine sahiptir. Bu bölüm; '5 zamanlı' Atkinson çevrimini, pompalama kayıplarının azaltılmasını, ofset krank milini, değişken valf zamanlaması (VVT) ve yağ kontrol valfi (OCV) PWM sinyallerini, soğutma sıvısı ısı depolama (Thermos) sistemini, tarama cihazı olmadan hibrit motoru sürekli çalıştırma (Bakım/Denetim Modu) prosedürlerini ve kompresyon/sızıntı testlerini tüm detaylarıyla açıklar.",
                SystemHowItWorks = "Hibrit ICE motorları maksimum güç yerine maksimum termal verimlilik için tasarlanmıştır. Sıkıştırma stroku başladığında emme valfi normalden çok daha uzun süre (80°–110° krank açısı) açık tutularak silindire alınan havanın bir kısmı emme manifolduna geri itilir (Atkinson çevrimi). Böylece efektif sıkıştırma oranı (~9:1) düşürülerek vuruntu önlenir ve gaz kelebeği daha açık tutularak pompalama kayıpları (pumping losses) azaltılırken; yanma sonrası genleşme (güç) oranı (12.3:1 – 13.5:1) çok yüksek tutularak yakıt enerjisinden %10 daha fazla iş elde edilir. Düşük devirdeki tork kaybı ise elektrik motoru (MG2) tarafından anında telafi edilir.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "4.1 Atkinson Çevrimi ('5 Zamanlı' Çevrim), Ofset Krank Mili ve İndeksli Bujiler",
                        Content = "HEV motorlarını geleneksel motorlardan ayıran 8 temel mühendislik farkı:\n" +
                            "1) Atkinson Çevrimi: Emme valfinin geç kapanmasıyla 'Emme -> Geri Akış (Backflow) -> Sıkıştırma -> Güç (Genleşme) -> Egzoz' olmak üzere 5 aşamalı çalışır. Genleşme oranı sıkıştırma oranından büyüktür (Örn: 9:1 sıkıştırma, 13:1 genleşme). Otto çevrimine göre ~%10 daha verimlidir.\n" +
                            "2) Pompalama Kayıplarının Azaltılması: Geleneksel motorda gaz kelebeği kısmen kapalıyken pistonun vakuma karşı hava çekmesi enerji kaybıdır. HEV'de emme valfi geç kapandığı için gaz kelebeği daha fazla açılır, ayrıca %30'un üzerinde yüksek EGR oranı ve Elektronik Gaz Kelebeği (ETC) kullanılır.\n" +
                            "3) Ofset Krank Mili (Offset Crankshaft): Krank mili ekseni, silindir merkez hattından 1/16 ila 1/2 inç (1.5 – 12 mm) yana kaydırılmıştır. Böylece güç strokunda biyel kolu dikeye yakın durur ve piston eteğinin silindir duvarına yaptığı yan sürtünme azaltılır.\n" +
                            "4) MG1 Harmonik Karşı Tork Sönümleme: Motor çalışırken ve dururken oluşan krank mili burulma titreşimlerini sönümlemek için MG1 elektrik motoru anlık karşı tork (counter-torque) uygular ve aktif motor takozları kullanılır.\n" +
                            "5) İndeksli Bujiler (Indexed Spark Plugs): Doğrudan enjeksiyonlu ve bazı hibrit motorlarda buji dişleri, buji sıkıldığında topraklama elektrodunun açık kısmı doğrudan emme valfine veya enjektöre bakacak şekilde hassas açıyla açılmıştır.\n" +
                            "6) Düşük Viskoziteli Sentetik Yağlar: Soğuk çalıştırmada iç sürtünmeyi en aza indirmek için SAE 0W-20, 0W-16 veya 5W-20 tam sentetik yağ kullanılır.\n" +
                            "7) Geleneksel Marş Motoru ve Alternatör Yoktur: Görevleri MG1 ve DC-DC konvertör üstlenir.",
                        KeyPoints = new[]
                        {
                            "Atkinson çevriminde emme valfi geç kapandığı için kompresyon testi yapıldığında geleneksel motorlara göre daha düşük basınç (Prius nominal 118 PSI, min 90 PSI) okunur; bu bir arıza değildir!"
                        },
                        TechnicalSpecs = "Atkinson Efektif Sıkıştırma: ~9:1 | Genleşme Oranı: 12.3:1 - 13.5:1 | Krank Ofseti: 1/16 - 1/2 inç | Yağ: 0W-16 / 0W-20"
                    },
                    new ChapterSection
                    {
                        Title = "4.2 Değişken Valf Zamanlaması (VVT / VCT) ve Yağ Kontrol Valfi (OCV) PWM Kontrolü",
                        Content = "Hibrit motorlarda Atkinson çevriminden yüksek güç moduna (Otto benzeri çevrime) geçiş yapmak ve harici EGR valfine gerek kalmadan dahili EGR sağlamak için kam mili fazlayıcıları (Spline/Yivli veya Vane/Kanatlı tip) kullanılır.\n\n" +
                            "OCV (Oil Control Valve - Yağ Kontrol Valfi) Solenoidi PWM Görev Döngüsü (Duty Cycle):\n" +
                            "• %0 Duty Cycle: Makaralı valfi bir yöne iter -> Egzoz kamını İLERLETİR (Advance) / Emme kamını GECİKTİRİR (Retard).\n" +
                            "• %50 Duty Cycle (TUTMA / HOLD Konumu): Spool valf merkezde durur, fazlayıcı odacıklarına yağ giriş-çıkışı SIFIRA düşer ve eksantrik mili mevcut açısında kilitli/sabit tutulur.\n" +
                            "• %100 Duty Cycle: Valfi tam diğer yöne iter -> Egzoz kamını GECİKTİRİR / Emme kamını İLERLETİR.\n\n" +
                            "VVT Arıza Kodları ve Teşhis İpucu:\n" +
                            "• P000A / P000B: Eksantrik mili konum tepkisi çok yavaş (En sık neden: kirli yağ, yanlış yağ viskozitesi, düşük yağ seviyesi veya tıkalı OCV süzgeci).\n" +
                            "• P0011 / P0021: Emme kamı zamanlaması aşırı ileride (Bank 1 / Bank 2).\n" +
                            "• P0012 / P0022: Emme kamı zamanlaması aşırı geride.\n" +
                            "• P0013 / P0014: Egzoz kamı aktüatör / aşırı ileri hatası.\n" +
                            "• P0017: Krank mili (CKP) – Eksantrik mili (CMP) korelasyon hatası.\n" +
                            "TEŞHİS İPUCU: Sabit hızda düz yolda giderken tarama cihazında VVT PWM komutuna bakın; %50 civarında olmalıdır. Eğer PCM sürekli %20 veya %80 komut veriyor ama kam açısı değişmiyorsa fazlayıcı mekanik olarak sıkışmıştır veya yağ basıncı/OCV süzgeci tıkalıdır.",
                        KeyPoints = new[]
                        {
                            "VVT arızalarında parça değiştirmeden önce DAİMA motor yağ seviyesini, yağın temizliğini ve OCV solenoidinin küçük tel filtre süzgecini kontrol edin!"
                        },
                        TechnicalSpecs = "OCV %0 PWM: Emme Retard/Egzoz Advance | %50 PWM: Sabit Tutma (Sıfır Akış) | %100 PWM: Emme Advance/Egzoz Retard"
                    },
                    new ChapterSection
                    {
                        Title = "4.3 Soğutma Sistemi, 3 Litrelik Termos Isı Depolama (CHS) ve Aktif Panjurlar (AGS)",
                        Content = "• Optimum ICE Çalışma Sıcaklığı: 195°F – 215°F (90°C – 101°C). Radyatör kapağı basınç testi maksimum 14 PSI (100 kPa) (veya kapak üzerinde yazan değer) ile yapılır.\n" +
                            "• Soğutma Sıvısı Isı Depolama Sistemi (Coolant Heat Storage - CHS / Toyota 2. Nesil Prius): Egzoz emisyonlarının büyük kısmı motor soğukken oluşur. Bunu önlemek için sol ön çamurluk içinde vakum yalıtımlı paslanmaz çelik bir 'Thermos®' tankı bulunur. Bu tank 3 litre sıcak soğutma sıvısını 3 GÜNE KADAR sıcak tutar. Sistemin 4 çalışma modu vardır:\n" +
                            "  1) Ön Isıtma Modu: Sürücü kapıyı açtığında veya Power düğmesine bastığında elektrikli pompa sıcak suyu silindir kapağına basarak motoru çalışmadan önce ısıtır.\n" +
                            "  2) Motor Isınma Modu.\n" +
                            "  3) Sürüş Sırasında Depolama Modu.\n" +
                            "  4) Kontak Kapalıyken Depolama Modu.\n" +
                            "• Aktif Izgara Panjurları (Active Grille Shutters - AGS): Radyatör önündeki motorlu kanatçıklardır. Motor soğukken ve otoyol hızlarında kapanarak hem motorun çabuk ısınmasını sağlar hem de aerodinamik rüzgar direncini azaltır.",
                        KeyPoints = new[]
                        {
                            "Prius CHS termos sisteminde hava kabarcığı kalırsa su pompası ses yapar ve P1121 / P1150 (3 yollu valf / CHS sıcaklık sensörü) arıza kodları oluşur; havası tarama cihazıyla özel modda alınmalıdır."
                        },
                        TechnicalSpecs = "Optimum Sıcaklık: 195-215°F (90-101°C) | CHS Kapasitesi: 3 Litre / 3 Gün Saklama | Basınç Testi: Maks 14 PSI"
                    },
                    new ChapterSection
                    {
                        Title = "4.4 Tarama Cihazı Olmadan Hibrit Motor Bakım/Denetim Moduna (Inspection Mode) Alma",
                        Content = "Hibrit araçlarda rölantide motor kendi kendine durduğu için egzoz emisyon testi, ateşleme kontrolü, soğutma sistemi havası alma veya şarj testi yaparken motoru sürekli çalışır tutmak için 'Bakım / Denetim Modu (Inspection / Maintenance Mode)' kullanılır:\n\n" +
                            "1) TOYOTA / LEXUS Prosedürü (60 saniye içinde tamamlanmalıdır):\n" +
                            "   • Adım 1: Frene basmadan POWER düğmesine 2 kez basarak kontağı IG-ON yapın (READY yanmamalı).\n" +
                            "   • Adım 2: Vites P (Park) konumundayken gaz pedalına 2 kez sonuna kadar basıp bırakın.\n" +
                            "   • Adım 3: Frene basıp vitesi N (Boş) konumuna alın, ardından gaz pedalına 2 kez sonuna kadar basıp bırakın.\n" +
                            "   • Adım 4: Vitesi tekrar P (Park) konumuna alın ve gaz pedalına 2 kez sonuna kadar basıp bırakın (Ekranda 'Maintenance Mode' veya HV uyarı ışığı yanıp söner).\n" +
                            "   • Adım 5: Frene basarak POWER düğmesine basın; motor çalışacak ve yaklaşık 1.000 RPM'de sürekli çalışmaya devam edecektir.\n\n" +
                            "2) FORD / LINCOLN / MERCURY Prosedürü:\n" +
                            "   • Adım 1: El frenini çekin, vitesi P'ye alın, kontağı ON yapın (motoru çalıştırmayın).\n" +
                            "   • Adım 2: 5 saniye içinde gaz pedalına sonuna kadar basın ve 10 saniye basılı tutun.\n" +
                            "   • Adım 3: Gazı bırakın, 5 saniye içinde vitesi D'ye alın ve tekrar gaza tam basıp 10 saniye tutun.\n" +
                            "   • Adım 4: Gazı bırakıp vitesi P'ye alın (Sarı İngiliz anahtarı ışığı yanıp söner), ardından marşa basın.\n\n" +
                            "3) HONDA / ACURA Prosedürü:\n" +
                            "   • El freni çekili, kontak OFF -> Frene basmadan kontağı 2 kez aç -> Vites P'de gaza 2 kez tam bas -> Frene basıp N'ye al, gaza 2 kez tam bas -> P'ye al, gaza 2 kez tam bas -> Frene basıp marşa bas.\n\n" +
                            "4) GM (PHT / 2-Mode / BAS) ve NISSAN:\n" +
                            "   • GM PHT/2-Mode: Motor kaputunu açın ve aracı çalıştırın (kaput açık anahtarı Stop-Start'ı devre dışı bırakır).\n" +
                            "   • Nissan Altima Hybrid: Kontak 2 kez bas (ON) -> P'de gaza 2 kez bas -> N'de gaza 2 kez bas -> P'de gaza 2 kez bas -> Frene basıp çalıştır.",
                        KeyPoints = new[]
                        {
                            "Bakım modundan çıkmak için kontağı kapatıp (OFF) aracı normal şekilde yeniden çalıştırmak yeterlidir.",
                            "POZİTİF TORK İPUCU: Hibrit bir araçta ICE gerçekten buji ateşlemesiyle çalışıyor mu yoksa sadece MG1 tarafından boşta döndürülüyor mu anlamak için tarama cihazında 'Engine Torque (Motor Torku)' verisine bakın: Değer POZİTİF ise motor ateşleme yapıyordur; NEGATİF veya sıfır ise MG1 motoru döndürüyordur!"
                        },
                        TechnicalSpecs = "Toyota/Honda/Nissan Ritmi: P (2x Gaz) -> N (2x Gaz) -> P (2x Gaz) -> Marş | Ford: P (10sn Gaz) -> D (10sn Gaz) -> P"
                    },
                    new ChapterSection
                    {
                        Title = "4.5 Hibrit Motor Kompresyon ve Silindir Sızıntı (Leak-Down) Testi",
                        Content = "• Kompresyon Testi: Geleneksel marş rölesi olmadığı için tüm bujiler sökülür, 12V aküye şarj cihazı bağlanır ve tarama cihazının (Scan Tool) 'Compression Test' fonksiyonu ile MG1'e motoru 250 RPM hızda döndürme komutu verilir. Toyota Prius spesifikasyonu: Nominal 118 PSI, Minimum 90 PSI, silindirler arası maksimum fark 14.5 PSI.\n" +
                            "• Silindir Sızıntı (Leak-Down) Testi: Piston Üst Ölü Noktada (TDC - Sıkıştırma) iken buji deliğinden basınçlı hava verilir ve sızıntı yüzdesi ölçülür:\n" +
                            "  - %10 altı: Mükemmel\n" +
                            "  - %20 altı: Kabul edilebilir\n" +
                            "  - %20 – %30: Zayıf / şüpheli\n" +
                            "  - %30 üzeri: Kesin mekanik arıza!\n" +
                            "  Hava kaçak sesinin geldiği yere göre teşhis:\n" +
                            "  - Yağ doldurma kapağından / çubuğundan hava geliyorsa -> Piston segmanları veya silindir duvarı aşınmış.\n" +
                            "  - Radyatör / genleşme kabında hava kabarcığı varsa -> Silindir kapak contası yanık veya kapak çatlak.\n" +
                            "  - Gaz kelebeğinden (emme manifoldundan) ses geliyorsa -> Emme valfi kaçırıyor.\n" +
                            "  - Egzoz borusundan ses geliyorsa -> Egzoz valfi kaçırıyor.",
                        KeyPoints = new[]
                        {
                            "VAKA ÇALIŞMASI (Prius Aşırı Yağ Tüketimi): 112.000 mildeki Prius'ta sadece sert viraj dönerken kırmızı üçgen ve yağ lambası anlık yanıp sönüyordu. Motorun aşınmış segmanlar yüzünden her 1.200 milde 1 quart yağ yaktığı ve karterde yağ azaldığı için virajda yağ pompasının hava çektiği tespit edildi."
                        },
                        TechnicalSpecs = "Kompresyon Test Devri: 250 RPM | Prius Nominal: 118 PSI (Min 90 PSI, Fark <14.5 PSI) | Leak-Down Sınırı: <%20"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Kompresyon testi sırasında yakıt enjektörleri tarama cihazı tarafından otomatik kesilmiyorsa enjektör sigortasını/soketini mutlaka çekin; aksi halde çiğ yakıt katalitik konvertörü yakar ve HV motorun kontrolsüz çalışmasına neden olabilir!"
                },
                DiagnosticSummary = new[]
                {
                    "Motor çalışıyor gibi ses geliyor ama güç yoksa: Tarama cihazında ICE Pozitif Tork ve yakıt basıncını kontrol edin.",
                    "VVT P0011/P0012/P000A kodlarında: Önce yağ seviyesini/kalitesini ve OCV filtre süzgecini temizleyin."
                }
            });

            // BÖLÜM 5
            list.Add(new ChapterInfo
            {
                Number = 5,
                Title = "Bölüm 5: Hibrit ve Elektrikli Araçların Önleyici Bakımı",
                Subtitle = "Sıvı Bakımları, Aşırı Yağ Tehlikesi, Soğutma Kapakları, Tuz Kuşağı Frenleri, Akü Filtresi ve 8 Adımlı Teşhis",
                Category = "Motor ve Bakım",
                DiagramType = "MAINTENANCE_8STEP",
                Overview = "Hibrit ve elektrikli araçların periyodik bakımı geleneksel araçlara benzese de kritik farklılıklar içerir. Yanlış yağ seviyesi, karıştırılan soğutma kapakları, PAG/POE klima yağı çapraz bulaşması veya tıkalı HV batarya soğutma filtresi binlerce dolarlık arızalara yol açabilir.",
                SystemHowItWorks = "Önleyici bakım; düşük viskoziteli motor yağlarının doğru seviyede tutulmasını, çift devreli (Motor + İnvertör/Batarya) soğutma sistemlerinin havasının alınmasını, rejeneratif frenleme nedeniyle az kullanılan mekanik fren kaliperlerinin yağlanmasını, kabin içi HV batarya soğutma fanı filtresinin temizlenmesini ve 8 adımlı standart arıza teşhis protokolünün uygulanmasını kapsar.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "5.1 Motor Yağı, Soğutma Kapakları ve HV Batarya Hava Filtresi Bakımı",
                        Content = "• VAKA ÇALIŞMASI (Yağ Değişimi Sonrası Çalışmayan Prius): Yağ değişimi yapılan bir Toyota Prius atölyeden çıkarken arıza lambalarını yaktı ve ICE çalışmadı. İncelemede kartere kapasitesinden 1.5 litre fazla yağ konulduğu görüldü! Krank mili fazla yağın içine battığı için köpürme ve yüksek direnç oluştu, MG1 motoru hedef devire döndüremedi ve PCM arıza emniyet moduna geçti. Fazla yağ boşaltılınca sorun düzeldi.\n" +
                            "• Honda Civic Hybrid Yağ Filtresi Notu: Honda Civic Hybrid'de yeni yağ filtresi takılmadan önce içi temiz yağ ile doldurulmazsa ilk çalıştırmada yağ basıncı gecikmesi nedeniyle P1021 (VVT sistem hatası) oluşabilir.\n" +
                            "• Soğutma Sistemi Basınç Kapakları (Chevy Volt Uyarısı): Chevrolet Volt'ta iki ayrı soğutma genleşme kabı vardır: Motor (ICE) soğutma kapağı 20 PSI (140 kPa), Yüksek Gerilim Elektronik/Batarya soğutma kapağı ise sadece 5 PSI (35 kPa) basınçlıdır! Bu iki kapak kesinlikle birbiriyle karıştırılmamalıdır.\n" +
                            "• HV Batarya Kabin Hava Filtresi: Toyota Prius, Camry, Highlander ve Ford Escape gibi araçlarda HV batarya soğutma havası arka koltuk kenarındaki menfezden çekilir. Buradaki filtre tıkanırsa veya arka koltuk üzerine battaniye/eşya konulursa HV batarya aşırı ısınır, fan sürekli yüksek devirde çalışır ve batarya ömrü kısalır.",
                        KeyPoints = new[]
                        {
                            "Kartere aşırı yağ doldurmak hibrit motorlarda MG1 marş devrini düşürerek 'Motor Çalışmıyor (No-Start)' arızası yaratır.",
                            "HV batarya soğutma menfezi ve filtresi her bakımda kontrol edilmeli ve temizlenmelidir."
                        },
                        TechnicalSpecs = "Chevy Volt ICE Kapağı: 20 PSI | Volt Elektronik Kapağı: 5 PSI (35 kPa)"
                    },
                    new ChapterSection
                    {
                        Title = "5.2 Tuz Kuşağı (Salt Belt) Fren Sorunu, Klima POE Yağı ve Akustik Lastik Tamiri",
                        Content = "• Tuz Kuşağı (Salt Belt) Fren Kaliperi Sıkışması: Rejeneratif frenleme yavaşlama işinin büyük kısmını üstlendiği için mekanik diskler ve balatalar çok az kullanılır ve geleneksel araçlar kadar ısınmaz. Bu nedenle kışın yola dökülen tuz ve nem fren kaliperlerinden buharlaşamaz; kaliper kızak pimleri paslanarak sıkışır ve diskler çürür. Her bakımda kaliper pimleri sökülüp yüksek sıcaklık silikon gresiyle yağlanmalıdır.\n" +
                            "• Klima (A/C) POE Yağı Kuralı: Yüksek voltajlı elektrikli klima kompresörlerinde sargı yalıtımını korumak için iletken olmayan POE (Polyol Ester - Örn: ND-OIL 11, SE-10Y) yağı kullanılır. Geleneksel PAG yağı elektriği iletir! Klima servis cihazında PAG kalıntısı olan hortumlar kullanılırsa kompresör şasiye kaçak yapar.\n" +
                            "• Akustik Köpüklü Lastik Tamiri (Kola Şişesi Rezonansı): Lastik içindeki hava boşluğu 130–240 Hz frekansında 'kola şişesi ağzına üfleme' benzeri bir kabin uğultusu (cavity resonance) üretir. Bunu önleyen poliüretan köpüklü lastik patladığında, çivi/vida deliğinin etrafındaki köpük maket bıçağıyla kesilip kaldırılır, lastik karkası zımparalanıp mantar yama (plug-patch) uygulanır ve kesilen köpük parça özel yapıştırıcıyla yerine geri yapıştırılır.",
                        KeyPoints = new[]
                        {
                            "Mekanik fren balataları 100.000+ mil dayanabilir ancak kaliper kızak pimleri paslanmaya karşı yılda bir kez temizlenip yağlanmalıdır."
                        },
                        TechnicalSpecs = "Lastik Boşluk Rezonansı: 130-240 Hz | HV Klima Yağı: POE (Yalıtkan - ND-OIL 11 / SE-10Y)"
                    },
                    new ChapterSection
                    {
                        Title = "5.3 Standart 8 Adımlı Arıza Teşhis Prosedürü ve 3C Kuralı",
                        Content = "Profesyonel hibrit/elektrikli araç teknisyeninin izlemesi gereken 8 adımlı teşhis süreci:\n" +
                            "• Adım 1: Müşteri şikayetini (endişesini) doğrulayın.\n" +
                            "• Adım 2: Tüm modüllerdeki DTC arıza kodlarını, Donmuş Çerçeve (Freeze Frame) verilerini ve özellikle 3 haneli ALT KODLARI (Sub-codes / INF Detail Codes) kaydedin.\n" +
                            "• Adım 3: Kapsamlı gözle kontrol yapın (gevşek soketler, kemirgen/fare ısırığı, sıvı seviyeleri, 12V akü durumu).\n" +
                            "• Adım 4: Teknik Servis Bültenlerini (TSB) ve geri çağırmaları kontrol edin.\n" +
                            "• Adım 5: Fabrika servis bilgilerini ve canlı PID verilerini inceleyin.\n" +
                            "• Adım 6: Arızanın kök nedenini daraltın ve onarımı gerçekleştirin.\n" +
                            "• Adım 7: Onarımı doğrulayın, tüm DTC kodlarını silin ve yol testi yapın.\n" +
                            "• Adım 8: İş emrine 3C kuralına göre rapor yazın: Complaint (Şikayet), Cause (Neden), Correction (Düzeltme).",
                        KeyPoints = new[]
                        {
                            "Genel bir OBD-II okuyucu sadece P0A80 veya P3000 ana kodunu okurken, fabrika seviyesi tarama cihazı 3 haneli alt kodu (INF Code - örn. 123, 350, 612) okuyarak arızanın tam olarak hangi bileşende olduğunu söyler!"
                        },
                        TechnicalSpecs = "8 Adım Teşhis + 3C Raporlama: Complaint (Şikayet), Cause (Neden), Correction (Düzeltme)"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Hibrit araçlarda genel OBD-II okuyucu ile sadece ana DTC'ye bakarak parça değiştirmeyin; mutlaka alt bilgi kodlarını (INF / Sub-codes) okuyabilen bir tarama cihazı kullanın!"
                },
                DiagnosticSummary = new[]
                {
                    "Yağ değişimi sonrası çalışmama: Yağ çubuğundan aşırı dolumu kontrol edin.",
                    "HV batarya fanı sürekli yüksek devirde çalışıyorsa: Arka koltuk yanındaki batarya soğutma filtresini temizleyin."
                }
            });

            // BÖLÜM 6
            list.Add(new ChapterInfo
            {
                Number = 6,
                Title = "Bölüm 6: Dijital Depolamalı Osiloskop (DSO) Testleri",
                Subtitle = "Gratikül, Örnekleme Hızı, V/div ve ms/div Ayarları, AC/DC Kuplaj, PWM, Tetikleme ve Glitch Analizi",
                Category = "Elektrik ve Ölçüm",
                DiagramType = "DSO_WAVEFORMS",
                Overview = "Multimetre (DMM) saniyede yalnızca birkaç kez ortalama voltaj ölçebilirken, Dijital Depolamalı Osiloskop (DSO) saniyede milyonlarca voltaj örneği alarak CAN Bus haberleşme paketlerini, resolver konum sinyallerini, 3 fazlı motor dalgalarını ve milisaniyelik sensör kesintilerini (glitch) ekranda grafik olarak gösterir ve kaydeder.",
                SystemHowItWorks = "DSO ekranı 'Gratikül (Graticule)' adı verilen 8×10 veya 10×10 karelik bir ızgaradan oluşur. Dikey eksen (Y) Gerilimi (Volt/Bölüm - V/div), Yatay eksen (X) ise Zamanı (Zaman Tabanı - ms/div veya µs/div) gösterir. Örneğin 10 yatay bölmesi olan bir ekranda zaman tabanı 2 ms/div olarak ayarlanırsa ekranın tamamı 20 milisaniyelik bir olayı gösterir.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "6.1 EV/HEV Sistemleri İçin Önerilen DSO Ayarları ve Örnekleme Hızı",
                        Content = "Yüksek hızlı arızaları yakalamak için DSO'nun örnekleme hızı (Sample Rate) yüksek olmalıdır (Örn: 25 MS/s = saniyede 25 milyon örnek, 40 nanosaniyelik bir kesintiyi yakalar). Zaman tabanı (süre/div) artırıldığında DSO hafızasını doldurmamak için saniye başına aldığı örnek sayısını azaltır.\n\n" +
                            "Bileşenlere Göre Standart DSO Başlangıç Ayarları:\n" +
                            "• Elektrik Motoru Faz Kontrolü: Zaman = 2 ms/div (20 ms ekran), Gerilim = 1 V/div (20V ekran).\n" +
                            "• CAN Bus (CAN-H / CAN-L): Zaman = 2 ms/div (veya paket detayı için 50 µs/div), Gerilim = 1 V/div.\n" +
                            "• Resolver (Motor Konum Sensörü): Zaman = 2 ms/div, Gerilim = 500 mV/div (toplam 10V).\n" +
                            "• Hibrit Motor Sensörleri (ECT, TPS, MAP): Zaman = 5 ms/div (toplam 50 ms) veya tarama için 500 ms/div.\n" +
                            "• 12V Akü ve DC-DC Konvertör Testi: Gerilim = 2 V/div (toplam 16–20V ekran).",
                        KeyPoints = new[]
                        {
                            "Zaman tabanını çok yavaşlatmak (örn. 5 sn/div) örnekleme hızını düşürerek çok kısa süreli 'glitch' darbelerinin kaçırılmasına yol açabilir."
                        },
                        TechnicalSpecs = "Motor/CAN/Resolver: 2 ms/div | Resolver Genlik: 500 mV/div | DC-DC Konvertör: 2 V/div"
                    },
                    new ChapterSection
                    {
                        Title = "6.2 DC Kuplaj vs AC Kuplaj, Darbe Dizileri (PWM) ve Tetikleme (Trigger)",
                        Content = "• DC Kuplaj (DC Coupling): Sinyalin hem DC seviyesini hem de AC dalgalanmasını olduğu gibi gösterir (Sensörler, CAN Bus, PWM aktüatörler için kullanılır).\n" +
                            "• AC Kuplaj (AC Coupling): Ölçüm girişine seri bir kapasitör devreye sokarak sabit DC voltajı engeller, yalnızca üzerindeki küçük AC dalgalanmayı (Ripple) ekranın ortasında büyütüp gösterir (DC-DC konvertör çıkış dalgalanması, alternatör diyot kaçağı ve manyetik sensörler için kullanılır).\n" +
                            "• Darbe Dizileri (Pulse Trains): Sıfır voltun altına inmeyen kare dalga DC sinyallerdir:\n" +
                            "  - Frekans (Hz): Saniyedeki tam döngü sayısıdır.\n" +
                            "  - Görev Döngüsü (Duty Cycle - %): Sinyalin açık (ON) kalma süresinin toplam döngü süresine yüzdesel oranıdır.\n" +
                            "  - Darbe Genişliği (Pulse Width - ms): Yakıt enjektörü gibi bir bileşenin milisaniye cinsinden gerçek açık kalma süresidir.\n" +
                            "• Tetikleme (Trigger): Dalga formunun ekranda kaymadan sabit durmasını sağlar. Yükselen Kenar (Rising Edge / Pozitif Eğim) voltaj yükselirken; Düşen Kenar (Falling Edge / Negatif Eğim) ise toprak kontrollü enjektör/bobin gibi voltaj düşerken tetikleme başlatır.",
                        KeyPoints = new[]
                        {
                            "Dalga Formu Arıza Analizi: Bir sıcaklık sensörünün (ECT) fiziksel olarak 1 saniyede 90°C'den -40°C'ye düşüp tekrar 90°C'ye çıkması imkansızdır! DSO ekranında sinyal çizgisi aniden dikey olarak 5V referans voltajına sıçrıyorsa AÇIK DEVRE (veya şasi kopukluğu); aniden dikey olarak 0V'a düşüyorsa ŞASİYE KISA DEVRE vardır."
                        },
                        TechnicalSpecs = "Açık Devre: 5V'a dikey sıçrama | Kısa Devre: 0V'a dikey düşüş | AC Kuplaj: DC'yi bloke eder, Ripple gösterir"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Standart osiloskopların BNC şasi uçları birbirine ve toprağa bağlıdır; yüksek gerilim (HV) devresinde ölçüm yaparken mutlaka diferansiyel yüksek gerilim probu veya izole kanallı CAT III osiloskop kullanın!"
                },
                DiagnosticSummary = new[]
                {
                    "Aralıklı tekleme veya stop etme: CKP, CMP ve Resolver sinyallerini DSO ile kaydedip düşen/eksik diş veya genlik kaybı arayın."
                }
            });

            // BÖLÜM 7
            list.Add(new ChapterInfo
            {
                Number = 7,
                Title = "Bölüm 7: Enerji ve Güç",
                Subtitle = "Joule, Tork, İş, Watt, Beygir Gücü (HP/kW) Formülleri, Dinamometre Hesabı ve Yenilenebilir Enerji",
                Category = "Elektrik ve Ölçüm",
                DiagramType = "POWER_ENERGY",
                Overview = "Bu bölüm mekanik ve elektriksel enerji dönüşümlerinin temel fizik yasalarını; Tork, İş, Joule, Watt, Kilowatt (kW), Beygir Gücü (HP), Dinamometre denklemini, Watt Yasasını ve güneş/rüzgar/hidro/jeotermal enerji üretim prensiplerini açıklar.",
                SystemHowItWorks = "Enerji iş yapabilme kapasitesidir (SI birimi Joule). Güç ise birim zamanda yapılan işin hızıdır (SI birimi Watt = Joule/saniye). Elektrikli araçlarda batarya kapasitesi enerji birimi olan Kilowatt-saat (kWh) ile, motor gücü ise Kilowatt (kW) veya Beygir Gücü (HP) ile ifade edilir.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "7.1 Tork, İş, Enerji (Joule), Güç (Watt) ve Beygir Gücü (HP) Formülleri",
                        Content = "• Enerji (Joule - J): 1 Newton'luk kuvvetin bir cismi 1 metre hareket ettirmesiyle yapılan iştir (1 N·m = 1 Joule).\n" +
                            "• Tork (Dönme Kuvveti): Bir döndürme/bükme kuvvetidir; hareket gerçekleşmese bile tork mevcut olabilir.\n" +
                            "  Formül: Tork = Kuvvet × Kol Uzunluğu.\n" +
                            "  Dönüşüm: 1 lb-ft = 1.3558 N·m  |  1 N·m = 0.7376 lb-ft.\n" +
                            "• İş (Work): Uygulanan kuvvet sonucunda hareketin gerçekleşmesidir (İş = Kuvvet × Mesafe).\n" +
                            "• Güç (Power): İşin yapılma hızıdır (Güç = İş ÷ Zaman).\n" +
                            "• Beygir Gücü (Horsepower - HP): James Watt tarafından tanımlanmıştır; 1 dakikada 33.000 ft-lb (veya 1 saniyede 550 ft-lb) iş yapma gücüdür.\n" +
                            "  Elektriksel Karşılığı: 1 HP = 746 Watt = 0.746 kW  |  1 kW = 1.341 HP.\n" +
                            "• Dinamometre Beygir Gücü Formülü:\n" +
                            "  HP = (Tork [lb-ft] × Motor Devri [RPM]) ÷ 5.252\n" +
                            "  (5.252 sabiti, 33.000 rakamının 2π = 6.2832'ye bölünmesinden gelir. Bu nedenle her motorda Tork ve Beygir Gücü eğrileri tam 5.252 RPM'de birbirini keser!).\n" +
                            "• Watt Yasası (Elektriksel Güç): P (Watt) = I (Amper) × E (Volt).\n" +
                            "  Enerji: 1 Wh = 3.600 Joule  |  1 kWh = 1.000 Wh = 3.6 Megajoule (MJ).",
                        KeyPoints = new[]
                        {
                            "Tork ve Beygir Gücü eğrileri grafik üzerinde daima 5.252 RPM noktasında birbirine eşittir!",
                            "100 kW gücündeki bir elektrik motoru: 100 × 1.341 = 134.1 HP güç üretir.",
                            "300V bataryadan 200 Amper akım çeken bir invertörün gücü: 300V × 200A = 60.000 W = 60 kW (~80.5 HP)."
                        },
                        TechnicalSpecs = "1 HP = 746 W = 0.746 kW | 1 kW = 1.341 HP | HP = (Tork × RPM) / 5252 | 1 lb-ft = 1.3558 N·m"
                    },
                    new ChapterSection
                    {
                        Title = "7.2 Yenilenebilir Enerji Kaynakları ve EER (Enerji Verimlilik Oranı)",
                        Content = "Elektrikli araçların şebekeden şarj edilmesinde kullanılan temiz enerji kaynakları:\n" +
                            "• Fotovoltaik (PV) Güneş Panelleri: Güneş ışığını (fotonları) N-tipi ve P-tipi katkılı silikon yarı iletken katmanlar aracılığıyla doğrudan DC elektriğe çevirir.\n" +
                            "• Rüzgar Türbinleri: Yatay eksenli (HAWT) veya dikey sarmal (Gorlov) türbinler; verimli üretim için en az 8 MPH (13 km/s) rüzgar hızı gerekir.\n" +
                            "• Hidroelektrik: Barajlardaki suyun potansiyel enerjisiyle türbinleri döndürür (kWh başına 3–5 sent ile en ucuz kaynaklardan biridir).\n" +
                            "• Jeotermal ve GHP (Jeotermal Isı Pompası): Yerin altındaki sabit sıcaklığı kullanır.\n" +
                            "• EER (Energy Efficiency Ratio - Enerji Verimlilik Oranı): Bir soğutma/ısıtma sisteminin saatlik BTU kapasitesinin harcadığı elektrik gücüne (Watt) oranıdır (EER = BTU/h ÷ Watt). EER ne kadar yüksekse sistem o kadar verimlidir.",
                        KeyPoints = new[]
                        {
                            "Tipik bir EV'nin yıllık elektrik tüketimi (~4.000 kWh), çatıya kurulan 7 ila 9 adet 330W güneş paneli ile tamamen sıfır maliyetle karşılanabilir."
                        },
                        TechnicalSpecs = "Min Rüzgar Hızı: 8 MPH (13 km/s) | EER Formülü: BTU/saat ÷ Watt"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Birim dönüşümlerinde N·m ile lb-ft değerlerini karıştırmayın; 5252 dinamometre formülünde tork birimi mutlaka lb-ft olmalıdır!"
                },
                DiagnosticSummary = new[]
                {
                    "Tarama cihazında HV Akü Gücü (kW) = HV Akü Voltajı (V) × HV Akü Akımı (A) ÷ 1000 denklemiyle sensör doğruluğunu kontrol edin."
                }
            });

            // BÖLÜM 8
            list.Add(new ChapterInfo
            {
                Number = 8,
                Title = "Bölüm 8: İleri Düzey Alternatif Akım (AC) ve Doğru Akım (DC) Elektriği",
                Subtitle = "Kapasitörler, IGBT PDU Kontrolü, Miliohm & Megohm Ölçümleri, CAN Bus (A/B/C) ve SAE J2534 Programlama",
                Category = "Elektrik ve Ölçüm",
                DiagramType = "CAN_AND_IGBT",
                Overview = "Bu bölüm EV ve HEV araçların kalbini oluşturan elektronik ve haberleşme sistemlerini; kapasitörleri, elektromanyetik indüksiyonu, 6 IGBT'li Güç Sürücü Ünitesini (PDU), Miliohm ve Megohm testlerini, CAN Bus ağ mimarisini (OBD-II Pin 6 ve 14) ve SAE J2534 modül yeniden programlama standartlarını açıklar.",
                SystemHowItWorks = "HV batarya Doğru Akım (DC) depolar, ancak tahrik motorları 3 fazlı Alternatif Akım (AC) ile çalışır. İnvertör (PDU) içindeki 6 adet yüksek güçlü IGBT transistörü (3 pozitif/yüksek taraf, 3 negatif/düşük taraf) mikroişlemci tarafından saniyede binlerce kez (PWM) anahtarlanarak U, V, W fazlarını oluşturur. Motorun dönüş HIZI uygulanan AC sinyalin FREKANSI (Hz) değiştirilerek; motorun TORKU ise akım şiddeti ve darbe genişliği (PWM) değiştirilerek kontrol edilir.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "8.1 Kondansatörler (Kapasitörler), PDU ve 6-IGBT İnvertör Köprüsü",
                        Content = "• Kondansatör (Kapasitör): Aralarında yalıtkan bir madde (dielektrik) bulunan iki iletken plakadan oluşur. Doğru akımı (DC) engeller (şarj olduktan sonra geçirmez), alternatif akımı (AC) ise geçirir. İnvertör içinde voltaj dalgalanmalarını (ripple) sönümlemek ve ani güç taleplerini karşılamak için çok büyük kapasitörler kullanılır.\n" +
                            "• IGBT (Yalıtılmış Geçitli Bipolar Transistör): Yüksek voltaj ve yüzlerce amper akımı çok hızlı açıp kapatabilen yarı iletken anahtardır. 3 fazlı bir motoru sürmek için 6 adet IGBT kullanılır.\n" +
                            "• Serbest Akış / Doğrultucu Diyotlar: Her IGBT'ye paralel bağlı bir diyot bulunur. Rejeneratif frenleme sırasında motor jeneratöre dönüştüğünde statordan gelen 3 fazlı AC gerilim bu diyotlar üzerinden doğrultularak (DC'ye çevrilerek) HV bataryayı şarj eder.",
                        KeyPoints = new[]
                        {
                            "Kapasitörler güç kesildikten sonra bile ölümcül yüksek voltajı dakikalarca tutabilir; 0V ölçülene kadar daima dolu kabul edilmelidir!",
                            "AC Senkron motorda: HIZ = Frekans (Hz) ile; TORK = Akım (Amper) / PWM darbe genişliği ile kontrol edilir."
                        },
                        TechnicalSpecs = "3 Fazlı İnvertör: 6 Adet IGBT (U, V, W için 3 High-Side + 3 Low-Side) + 6 Paralel Diyot"
                    },
                    new ChapterSection
                    {
                        Title = "8.2 Miliohm (mΩ) Stator Testi ve Megohm (MΩ) İzolasyon Kaybı (LOI) Testi",
                        Content = "• Miliohm Metre (Milliohm Meter - mΩ = 1/1.000 Ohm): Elektrik motoru stator sargılarının direnci 1 Ohm'un çok altındadır (örn. 0.020 – 0.080 Ω). Standart bir multimetre (DMM) bu kadar düşük direnci ve sargı içi tur kısa devrelerini ölçemez. Özel Miliohm metre ile U-V, V-W ve U-W fazları arasındaki direnç ölçülür; üç ölçüm de birbirine tam eşit olmalıdır.\n" +
                            "• Megohmmetre (Megohmmeter - MΩ = 1.000.000 Ohm): Yüksek voltaj kablosu veya motor sargısı ile araç şasisi arasındaki İzolasyon Kaybını (Loss of Isolation - LOI) ölçer. Cihaz 500V veya 1.000V test gerilimi uygular. Normal değer ~2.2 MΩ ve üzeridir (en az >1.0 MΩ olmalıdır).",
                        KeyPoints = new[]
                        {
                            "Sargılar arası denge testi -> Miliohm metre (çok düşük direnç, mΩ).",
                            "Sargı ile şasi (gövde) arası yalıtım testi -> Megohmmetre (çok yüksek direnç, >1 MΩ)."
                        },
                        TechnicalSpecs = "1 mΩ = 0.001 Ω (Stator sargı testi) | 1 MΩ = 1.000.000 Ω (Şasi izolasyon testi >1 MΩ)"
                    },
                    new ChapterSection
                    {
                        Title = "8.3 CAN Bus (Controller Area Network) İletişim Ağı ve Arıza Teşhisi",
                        Content = "1993'te Bosch tarafından geliştirilen ve 2008'den itibaren tüm araçlarda zorunlu olan CAN Bus sistemi, modüllerin bükümlü çift (twisted-pair) kablo üzerinden paketler halinde haberleşmesini sağlar:\n" +
                            "• CAN Sınıfları:\n" +
                            "  - CAN A (Düşük Hızlı / Tek Kablo - GMLAN): 33.33 kbps (programlama sırasında 83.33 kbps).\n" +
                            "  - CAN B (Orta Hızlı / Konfor Ağı): İki kablo, 95.2 kbps (veya 83.3–125 kbps).\n" +
                            "  - CAN C (Yüksek Hızlı Güç Aktarma ve HV Kontrol Ağı): İki kablo, 500 kbps. OBD-II (SAE J1962) DLC soketinin Pin 6 (CAN-H) ve Pin 14 (CAN-L) uçlarına bağlıdır (Pin 16 = B+ 12V akü voltajı, Pin 4 ve 5 = Şasi/Sinyal Toprak).\n" +
                            "• Sonlandırma Dirençleri (Terminating Resistors): Yüksek hızlı CAN C hattının iki uzak ucundaki ana modüllerin (örn. PCM ve HV ECU/ABS) içinde sinyal yansımasını önlemek için birer adet 120 Ohm direnç paralel bağlıdır. Araç enerjisi kesikken (12V akü sökülüyken) DLC Pin 6 ve Pin 14 arasından ölçülen toplam direnç 60 Ohm olmalıdır!\n" +
                            "• CAN C Voltaj Seviyeleri:\n" +
                            "  - Resesif (Pasif / Dinlenme) Durum (Mantıksal 1): Hem CAN-H hem CAN-L = 2.5V (Fark = 0V).\n" +
                            "  - Dominant (Aktif / Veri İletimi) Durum (Mantıksal 0): CAN-H = 3.5V'a yükselir, CAN-L = 1.5V'a düşer (Diferansiyel voltaj farkı = 2.0V; her zaman CAN-H + CAN-L = 5.0V toplamını verir).",
                        KeyPoints = new[]
                        {
                            "DLC Pin 6 ve 14 arası direnç 60 Ω yerine 120 Ω çıkıyorsa: Ana hat kablolarından biri kopuktur (açık devre) veya uçtaki 120 Ω dirençli modüllerden birinin soketi çıkmıştır!",
                            "DLC Pin 6 ve 14 arası direnç 0 Ω çıkıyorsa: CAN-H ve CAN-L kabloları birbirine kısa devre olmuştur."
                        },
                        TechnicalSpecs = "DLC Pin 6: CAN-H (2.5V->3.5V) | Pin 14: CAN-L (2.5V->1.5V) | Hız: 500 kbps | Direnç: 120Ω // 120Ω = 60Ω"
                    },
                    new ChapterSection
                    {
                        Title = "8.4 SAE J2534 Modül Yeniden Programlama (Pass-Thru) ve NASTF / LSID",
                        Content = "Kontrol modüllerindeki yazılım hatalarını gidermek veya yeni takılan bir modülü araca tanıtmak için SAE J2534 (Sürüm 5.00) evrensel Pass-Thru programlama standardı kullanılır (Örn: DrewTech CarDAQ, Bosch Mastertech, GM MDI, Ford VCM).\n" +
                            "• Programlama Sırasında Altın Kural: Araca mutlaka sabit voltajlı (13.5V – 14.2V) bir 'Akü Destek / Güç Kaynağı (Battery Maintainer)' bağlanmalıdır! Standart akü şarj cihazı kullanılmaz (voltaj dalgalanması modülü çökertebilir / 'brick' yapabilir).\n" +
                            "• NASTF ve LSID: İmmobilizer, akıllı anahtar veya güvenlik modüllerini programlamak için teknisyenin Ulusal Otomotiv Servis Görev Gücü'ne (NASTF) kayıtlı bir Araç Güvenlik Uzmanı (VSP) olması ve Çilingir Kimlik Numarasına (LSID) sahip olması gerekir.",
                        KeyPoints = new[]
                        {
                            "J2534 flaş programlama sırasında 12V sistem voltajı 12.0V altına düşerse programlama yarıda kesilir ve ECU kalıcı olarak hasar görebilir."
                        },
                        TechnicalSpecs = "Standart: SAE J2534-1 / J2534-2 | Güvenlik Yetkisi: NASTF VSP / LSID"
                    }
                },
                CriticalWarnings = new[]
                {
                    "CAN Bus hattında direnç ölçümü yapmadan önce 12V akü negatif kutup başını mutlaka sökün; aksi halde modüllerin iç voltajı ohmmetre ölçümünü yanıltır!"
                },
                DiagnosticSummary = new[]
                {
                    "U0100 / U0293 (İletişim Kaybı) kodlarında: Önce 12V aküyü, modül sigortasını, ardından DLC Pin 6-14 arası 60 Ohm direnci ve DSO ile 3.5V/1.5V ayna görüntüsü kare dalgayı kontrol edin."
                }
            });

            // BÖLÜM 9
            list.Add(new ChapterInfo
            {
                Number = 9,
                Title = "Bölüm 9: Düşük Gerilimli Aküler ve Stop-Start Mikro Hibritler",
                Subtitle = "12V AGM Aküler, SOC/CCA/İletkenlik Testleri, 36V-48V Hafif Hibritler, Ultrakapasitör ve Stop-Start Teşhisi",
                Category = "Batarya ve Güç Elektroniği",
                DiagramType = "BATTERY_12V_48V",
                Overview = "Tüm hibrit ve elektrikli araçlarda yüksek gerilim bataryasının yanı sıra bir adet 12V yardımcı akü bulunur. 12V akü boşalırsa bilgisayarlar uyanamaz, Sistem Ana Röleleri (SMR) kapanamaz ve 400V'luk ana batarya tam dolu olsa bile araç KESİNLİKLE ÇALIŞMAZ!",
                SystemHowItWorks = "HEV ve EV'lerde 12V akü marş motoru çevirmez (mikro/hafif hibritler hariç); görevi kontağı açtığınızda ECU'lara, aydınlatmaya, fren aktüatörüne ve SMR kontaktör bobinlerine güç sağlamaktır. Araç READY moduna geçtiğinde invertör içindeki DC-DC konvertör devreye girerek HV bataryadan aldığı gerilimi ~14.0V–14.4V seviyesine düşürür ve 12V aküyü şarj eder.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "9.1 12V Kurşun-Asit ve VRLA / AGM Akü Kimyası, Derecelendirmeleri ve Testleri",
                        Content = "• Kimyasal Yapı: Tam şarjlı aküde pozitif plakalar Kurşun Dioksit (PbO2), negatif plakalar Süngerimsi Kurşun (Pb), elektrolit ise %36 Sülfürik Asit + %64 Su (H2SO4, özgül ağırlık 1.265–1.280) karışımıdır. Her hücre 2.1V üretir (6 hücre = 12.6V). Tam boşaldığında her iki plaka da Kurşun Sülfata (PbSO4) ve elektrolit suya dönüşür.\n" +
                            "• AGM (Absorbent Glass Mat - Emici Cam Mat) Aküler: Elektrolit cam elyaf matlara emdirilmiştir ve valf ayarlıdır (VRLA). Şarj sırasında oluşan hidrojen ve oksijen gazları içeride %99 oranında yeniden birleşerek suya dönüşür. Bagajda veya arka koltuk altında bulunan HEV aküleri (Örn: Prius) kabin içine patlayıcı/zehirli gaz salmaması için ZORUNLU OLARAK AGM tipidir ve özel havalandırma hortumuna sahiptir!\n" +
                            "• Kapasite Standartları:\n" +
                            "  - CCA (Soğuk Marş Amperi): 0°F (-18°C) sıcaklıkta 30 saniye boyunca voltajı 7.2V altına düşmeden verebildiği akımdır.\n" +
                            "  - CA (Marş Amperi): 32°F (0°C) sıcaklıkta verdiği akımdır.\n" +
                            "  - RC (Reserve Capacity - Yedek Kapasite): 80°F (27°C)'de 25 Amper akım çekilirken voltajın 10.5V altına düşmesine kadar geçen DAKİKA süresidir.\n" +
                            "• Açık Devre Voltajına Göre Şarj Durumu (SOC) Tablosu (Yüzey şarjını almak için farlar 1 dk açılır, kapatılıp 2 dk beklenir):\n" +
                            "  - 12.6V ve üzeri (AGM için 12.8V) = %100 Şarjlı\n" +
                            "  - 12.4V = %75 Şarjlı\n" +
                            "  - 12.2V = %50 Şarjlı\n" +
                            "  - 12.0V = %25 Şarjlı\n" +
                            "  - 11.9V ve altı = Tamamen Boşalmış!\n" +
                            "• Karbon Yığın Yük Testi: Akü en az %75 (12.4V) şarjlı olmalıdır. CCA değerinin YARISI kadar yük (veya Ah değerinin 3 katı) 15 saniye uygulanır; voltaj 9.6V altına düşmemelidir.\n" +
                            "• AGM Akü Şarj Kuralı: AGM aküler aşırı voltaja çok duyarlıdır; şarj voltajı ASLA 14.4V'u ve akü sıcaklığı 125°F (50°C)'yi aşmamalıdır!",
                        KeyPoints = new[]
                        {
                            "Kabin/bagaj içi AGM aküyü değiştirirken havalandırma tüpünü (vent tube) takmayı unutursanız kabin içine hidrojen gazı birikebilir!",
                            "AGM aküleri test etmek için elektronik İletkenlik (Conductance) test cihazı kullanılmalıdır."
                        },
                        TechnicalSpecs = "100% SOC: ≥12.6V | 75%: 12.4V | 50%: 12.2V | Yük Testi: 1/2 CCA, 15 sn, ≥9.6V | AGM Maks Şarj: 14.4V"
                    },
                    new ChapterSection
                    {
                        Title = "9.2 12V Stop-Start (Mikro Hibrit), Ultrakapasitör ve 36V-48V Hafif Hibrit Sistemleri",
                        Content = "• 12V Stop-Start (Mikro Hibrit) Bileşenleri:\n" +
                            "  - Güçlendirilmiş Marş Motoru: Geleneksel marş motoru 50.000 çevrime dayanırken, Stop-Start marş motoru (tandem solenoidli) 300.000+ çevrime dayanacak şekilde üretilir.\n" +
                            "  - Çift 12V Akü veya Ultrakapasitör (GM): Motor yeniden çalışırken radyo, ekran ve modüllerde voltaj düşüşünü (kahverengi kararma / brownout) önlemek için yardımcı bir 12V akü veya marş anında 12V aküye seri bağlanarak voltajı 10V üzerinde tutan bir Ultrakapasitör kullanılır. (UYARI: Çift akülü sistemde test yapmadan önce iki akünün bağlantısı birbirinden ayrılmalıdır!).\n" +
                            "  - Yardımcı Elektrikli Şanzıman Yağ Pompası: Motor durduğunda otomatik şanzıman kavrama basıncını hazır tutar.\n" +
                            "• Stop-Start Devre Dışı Bırakma (Inhibit) Koşulları: Sistem şu durumlarda motoru durdurmaz: (1) 12V akü SOC <%75 ise (en yaygın müşteri şikayeti!), (2) Motor soğuksa, (3) Klima MAX AC veya Ön Cam Buz Çözme (Defrost) modundaysa, (4) Kaput açıksa (B3006), (5) Sürücü kapısı açık veya kemer takılı değilse, (6) Fren vakumu düşükse (P0556).\n" +
                            "• 36V–48V Hafif Hibritler (GM BAS ve Ram eTorque): 48V Li-ion batarya (NMC kimyası), sıvı veya hava soğutmalı Kayış Tahrikli Marş-Jeneratör (BSG/ISG) ve 48V-12V DC-DC dönüştürücü kullanır.\n" +
                            "• VAKA ÇALIŞMASI (2010 Honda Insight 1.3L): Hem IMA hem Check Engine yanıyor, batarya şarj olmuyor ve tarama cihazı DLC'den bağlanamıyordu. İncelemede DLC Pin 16 (B+), tavan/bagaj lambası ve Motor Kontrol Modülünü (MCM) besleyen sigorta kutusunda dahili açık devre olduğu bulundu. Sigorta kutusu değiştirilip anahtarlar kodlanınca tüm arızalar çözüldü.",
                        KeyPoints = new[]
                        {
                            "Müşteri 'Stop-Start sistemim çalışmıyor ama arıza lambası yanmıyor' diyorsa 1 numaralı neden zayıflamış 12V AGM aküdür veya kaput açık anahtarı (hood switch) arızasıdır!"
                        },
                        TechnicalSpecs = "Stop-Start Marş Ömrü: 300.000+ döngü | 48V Sistem: Li-ion NMC + BSG/ISG + DC-DC"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Bir hibrit araca takviye (jump-start) yaparken kaput altındaki özel takviye terminalini kullanın; ancak başka bir içten yanmalı aracı çalıştırmak için hibrit aracın küçük 12V AGM aküsünden ASLA takviye vermeyin (DC-DC konvertörü yakabilirsiniz)!"
                },
                DiagnosticSummary = new[]
                {
                    "Tarama cihazı DLC'ye bağlanmıyorsa: İlk olarak DLC Pin 16'da 12V B+ voltajını ve Pin 4-5'te şasiyi kontrol edin."
                }
            });

            // BÖLÜM 10
            list.Add(new ChapterInfo
            {
                Number = 10,
                Title = "Bölüm 10: Yüksek Gerilim (HV) Aküler",
                Subtitle = "NiMH ve Li-Ion Kimyaları (NMC/NCA/LFP), 18650/2170/4680, SMR Ön Şarj, %40-%80 SOC, İç Direnç ve Hücre Dengeleme",
                Category = "Batarya ve Güç Elektroniği",
                DiagramType = "HV_BATTERY_BMS",
                Overview = "Yüksek gerilim (HV) batarya paketi, seri ve paralel bağlanmış yüzlerce hücreden, Batarya Yönetim Sisteminden (BMS), Sistem Ana Rölelerinden (SMR), Ön Şarj (Pre-charge) devresinden, akım/sıcaklık sensörlerinden ve termal yönetim sisteminden oluşan entegre bir güç merkezidir.",
                SystemHowItWorks = "BMS (Batarya Yönetim Sistemi), her bir akü bloğunun voltajını, akımını (Hall etkisi sensörü ile) ve sıcaklığını sürekli izler. Kontak açıldığında invertör kapasitörlerine aniden yüzlerce amper akım hücum edip ana kontaktörleri eritmesin diye önce 'Ön Şarj SMR'si' ve ona seri bağlı 'Ön Şarj Direnci' üzerinden kapasitörleri yavaşça doldurur; voltaj eşitlenince ana SMR'yi kapatır. HEV araçlarda batarya ömrünü uzatmak için SOC seviyesi hiçbir zaman %100'e çıkarılmaz ve %0'a indirilmez; %40 ile %80 arasındaki güvenli pencerede (hedef %60) tutulur.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "10.1 NiMH (Nikel-Metal Hidrit) ve Lityum-İyon (Li-Ion) Hücre Kimyaları ve Tasarımları",
                        Content = "1) Nikel-Metal Hidrit (NiMH) Aküler (Örn: Toyota Prius, Camry, Ford Escape):\n" +
                            "   • Pozitif Elektrot: Nikel Hidroksit | Negatif Elektrot: Hidrojen emici metal alaşım | Elektrolit: Sulu Potasyum Hidroksit (KOH - pH 13.5 alkalin).\n" +
                            "   • Nominal Hücre Gerilimi: 1.2V DC. Genellikle 6 hücre seri bağlanarak 7.2V (veya 7.5V) prizmatik modüller oluşturulur; 2 modül birleşerek 14.4V'luk bir 'Akü Bloğu (Block)' meydana getirir (Örn: 28 modül = 14 blok × 14.4V = 201.6V).\n\n" +
                            "2) Lityum-İyon (Li-Ion) Aküler (Tüm modern EV, PHEV ve yeni nesil HEV'ler):\n" +
                            "   • Nominal Hücre Gerilimi: 3.2V – 3.6V DC (NiMH'nin 3 katı voltaj ve 2 katı enerji yoğunluğu: ~0.70 kWh/kg vs NiMH 0.36 kWh/kg, Kurşun-asit 0.11 kWh/kg). Tipik bir Tesla Model S bataryasında toplam sadece ~15 lb (7 kg) saf lityum bulunur.\n" +
                            "   • Fiziksel Hücre Tipleri:\n" +
                            "     - Silindirik Hücreler: Tesla 18650 (18 mm çap × 65 mm boy, Model S/X'te 16 modül × 444 hücre = 7.104 adet hücre!), 2170 (21×70 mm, Model 3/Y), 4680 (46×80 mm).\n" +
                            "     - Prizmatik Sert Kutu (Hard Case).\n" +
                            "     - Torba / Kese Tipi (Pouch Cell): %90–95 paketleme verimliliği, çok hafif ancak şarjda şişme/genleşme payı gerektirir (GM Ultium, Ford Mustang Mach-E, Nissan Leaf).\n" +
                            "   • Katot Kimyaları:\n" +
                            "     - LCO (Lityum Kobalt Oksit): Yüksek enerji ancak ısınma/termal kaçak riski yüksek.\n" +
                            "     - NMC (Lityum Nikel Manganez Kobalt): Kararlı ve yüksek yoğunluklu (Birçok EV ve Ram 48V).\n" +
                            "     - NCA (Lityum Nikel Kobalt Alüminyum): Çok yüksek enerji yoğunluğu (Tesla).\n" +
                            "     - LFP (LiFePO4 - Lityum Demir Fosfat): Kobalt içermez, termal kaçak/yangın riskine karşı en güvenli, en uzun ömürlü ve %100 şarja dayanıklı kimya.\n" +
                            "     - Katı Hal (Solid-State): Yanıcı sıvı elektrolit yerine katı seramik/polimer elektrolit kullanır.",
                        KeyPoints = new[]
                        {
                            "NiMH hücre = 1.2V (6 hücreli modül = 7.2V) | Li-ion hücre = 3.2V–3.6V (NiMH'nin 3 katı!).",
                            "LFP (LiFePO4) bataryalar kobalt içermez ve termal olarak en güvenli lityum kimyasıdır."
                        },
                        TechnicalSpecs = "NiMH: 1.2V/hücre (0.36 kWh/kg) | Li-Ion: 3.2-3.6V/hücre (0.70 kWh/kg) | Tesla 18650: 7.104 hücre (1.200 lb)"
                    },
                    new ChapterSection
                    {
                        Title = "10.2 MPGe, WLTP/EPA Menzil, 3 Kuralı, 3 SMR Ön Şarj Sırası ve %40-%80 SOC Yönetimi",
                        Content = "• MPGe (Galon Benzin Eşdeğeri Mil): EPA standardına göre 1 galon benzinin ısı enerjisi eşdeğeri 33.705 kWh elektriktir! (Yani 100 kWh'lik dev bir EV bataryası aslında yaklaşık 3 galon benzinin içerdiği toplam enerjiye eşittir; EV'nin sırrı motorunun %90 verimli olmasıdır!).\n" +
                            "• WLTP ve EPA Menzil Dönüşümü: Avrupa WLTP menzil testi EPA'dan daha iyimserdir: EPA Menzili ≈ WLTP Menzili ÷ 1.12.\n" +
                            "• Teknisyen '3 Kuralı (Rule of 3)': Bir elektrikli aracın gerçek dünya otoyol menzili (mil) ≈ Batarya Kapasitesi (kWh) × 3 (Örn: 75 kWh batarya × 3 = ~225 mil gerçek menzil).\n\n" +
                            "3 SMR'li (Sistem Ana Rölesi) Ön Şarj (Pre-Charge) Çalışma Sırası:\n" +
                            "• SMR 1 (Pozitif), SMR 2 (Negatif) ve SMR 3 (Ön Şarj Rölesi + Seri Ön Şarj Direnci).\n" +
                            "• Kontak açıldığında: (1) Önce SMR 1 (Pozitif) ve SMR 3 (Ön Şarj) kapanır; akım Ön Şarj Direnci üzerinden sınırlanarak invertör kapasitörlerini ark oluşturmadan birkaç yüz milisaniyede doldurur. (2) Kapasitör voltajı batarya voltajının %90–95'ine ulaşınca ana SMR 2 (Negatif) kapanır ve hemen ardından SMR 3 (Ön Şarj) açılır.\n\n" +
                            "HEV Batarya Şarj Durumu (SOC) Penceresi (%40 – %80):\n" +
                            "• Hedef SOC %60'tır (Normal sürüşte %52–%68 arasında gezer).\n" +
                            "• SOC %50'ye düştüğünde: ICE otomatik çalışır ve MG1 üzerinden bataryayı şarj eder.\n" +
                            "• SOC %80'e ulaştığında (örn. uzun yokuş aşağı inişte): Aşırı şarj ve ısınmayı önlemek için rejeneratif frenleme durdurulur ve motor kompresyon frenlemesine geçilir.\n" +
                            "• SOC %40'a düştüğünde: Elektrik motoru gücü sınırlandırılır (kaplumbağa modu).",
                        KeyPoints = new[]
                        {
                            "Eğer Ön Şarj Direnci açık devre (yanık) ise: SMR 1 ve SMR 3 kapandığında invertör voltajı yükselmez, sistem SMR 2'yi kapatmaz, araç READY olmaz ve Ön Şarj Hatası (P0A94 / P3004) verir!"
                        },
                        TechnicalSpecs = "1 Galon Benzin = 33.705 kWh | 3 Kuralı: kWh × 3 = Mil Menzil | HEV SOC Penceresi: %40-%80 (Hedef %60)"
                    },
                    new ChapterSection
                    {
                        Title = "10.3 HV Batarya Teşhisi, İç Direnç (mΩ) Hesabı, P0A80 ve Hücre Dengeleme",
                        Content = "• Blok Gerilim Farkı Sınırı (Delta SOC / Delta V): Tarama cihazında HV Akü Blok Voltajları (Block V1, V2... V14) incelenirken en yüksek blok ile en düşük blok arasındaki fark MAKSİMUM 0.3 Volt (300 mV) olmalıdır! Fark 0.3V'u aşarsa (özellikle hızlanma ve rejenerasyon yükü altında) P0A80 (Replace Hybrid Battery Pack) veya P3006 kodu oluşur.\n" +
                            "• Toyota/Lexus İç Direnç Spesifikasyonu: Tarama cihazında her bir akü bloğunun iç direnci (Internal Resistance R1..R14) normalde 15 mΩ ile 40 mΩ (0.015 – 0.040 Ω) arasında olmalıdır.\n" +
                            "• Araç Dışı (Off-Car) Modül Yük Testi ve İç Direnç Hesaplama Formülü:\n" +
                            "  İç Direnç (R) = (Yüksüz Açık Devre Voltajı [V_açık] - Yük Altındaki Voltaj [V_yük]) ÷ Yük Akımı (I)\n" +
                            "  Örnek: Açık devre voltajı 7.80V olan bir modüle 9.6 Amper yük (örn. 2 adet 55W far ampulü) bağlandığında voltaj 7.51V'a düşüyorsa:\n" +
                            "  ΔV = 7.80 - 7.51 = 0.29V  ->  R = 0.29V ÷ 9.6A = 0.0302 Ω = 30.2 mΩ (Sağlam!).\n" +
                            "  (Not: Bir NiMH modülün voltajı 5.4V altına veya çiftli blok 10.8V altına düşmüşse hücre içinde ters kutuplanma/kısa devre vardır, kurtarılamaz!).\n" +
                            "• Nissan/Infiniti Li-Ion Hücre Değişimi (P3374): Bir hücre voltajı diğerlerinden >100 mV (0.1V) saparsa P3374 verir. Yeni modül takılmadan önce özel modül dengeleyici şarj cihazı ile sağlam modüllerin ortalama voltajına eşitlenmelidir.\n" +
                            "• Pasif vs Aktif Dengeleme: Pasif dengeleme en yüksek voltajlı hücrenin fazla enerjisini şönt direnç üzerinden ısı olarak harcar; Aktif dengeleme ise kapasitör/DC-DC ile yüksek hücreden düşük hücreye enerji aktarır.",
                        KeyPoints = new[]
                        {
                            "NiMH batarya paketlerinde bakır baralar (bus bars) ve voltaj algılama uçları zamanla yeşil potasyum karbonat korozyonu yapar; bu korozyon yüksek iç direnç ve sahte P0A80 koduna neden olur! Baralar sirke/limon suyu ile temizlenip parlatılmalıdır."
                        },
                        TechnicalSpecs = "Maks Blok Farkı: 0.3V | Normal İç Direnç: 15-40 mΩ | Formül: R = (V_açık - V_yük) / I | Nissan Li-Ion Sapma: >100 mV (P3374)"
                    }
                },
                CriticalWarnings = new[]
                {
                    "HV batarya paketinin kapağını açtıktan sonra modüller arasındaki seri baraları sökerken mutlaka Sınıf 0 HV eldiven giyin ve 1000V izoleli lokma kullanın; tek bir lokmanın iki baraya değmesi patlayıcı ark oluşturur!"
                },
                DiagnosticSummary = new[]
                {
                    "P0A80 / P3006 kodunda: Tam gaz hızlanma ve sert rejenerasyon sırasında Blok 1–14 voltajlarını kaydedin; yük altında hızla çöken ve şarjda hızla fırlayan blok arızalıdır."
                }
            });
        }
    }
}
