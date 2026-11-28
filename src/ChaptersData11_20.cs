using System;
using System.Collections.Generic;

namespace EvHevMasterApp
{
    public static class ChaptersData11_20
    {
        public static void Load(List<ChapterInfo> list)
        {
            // BÖLÜM 11
            list.Add(new ChapterInfo
            {
                Number = 11,
                Title = "Bölüm 11: EV ve HEV Motorları, Konvertörleri ve İnvertörler",
                Subtitle = "AC İndüksiyon vs PM Senkron (SPM/IPM), Resolver, Boost/DC-DC Konvertör, 18 Adımlı İnvertör Değişimi ve Stator Testi",
                Category = "Batarya ve Güç Elektroniği",
                DiagramType = "INVERTER_MOTOR_RESOLVER",
                Overview = "Bu bölüm elektrikli tahrik motorlarının çalışma prensiplerini (Sağ El Kuralı, Lenz Yasası, Lorentz Kuvveti), Fırçasız AC İndüksiyon ve Kalıcı Mıknatıslı Senkron motorları, Resolver konum sensörünü, Boost ve DC-DC konvertörleri, 18 adımlı şablonlu termal gres ile invertör değişim prosedürünü ve stator testlerini açıklar.",
                SystemHowItWorks = "İnvertör/Konvertör ünitesi üç ana bileşeni tek gövdede birleştirir: (1) Boost Konvertör: Büyük bir reaktör (indüktör) ve IGBT kullanarak 200V–288V olan HV akü voltajını motor verimliliğini artırmak için 500V–650V DC'ye yükseltir. (2) İnvertör (IPM/PDU): 6 adet IGBT ile yüksek DC voltajı MG1 ve MG2 motorları için 3 fazlı (U, V, W) değişken frekanslı AC'ye dönüştürür. (3) DC-DC Konvertör: Alternatörün yerini alarak HV DC voltajı 14.0V–14.4V DC'ye (maks ~100A) düşürüp 12V yardımcı aküyü ve araç elektroniğini besler.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "11.1 Elektromanyetizma Yasaları ve Fırçasız AC Tahrik Motor Türleri (ACIM vs PM)",
                        Content = "• Temel Yasalar:\n" +
                            "  - Sağ El Kuralı: Başparmak akım yönünü gösterirken kıvrılan parmaklar manyetik alan yönünü gösterir.\n" +
                            "  - Lenz Yasası: İndüklenen akımın oluşturduğu manyetik alan, kendisini oluşturan harekete daima karşı koyar (Rejeneratif frenleme direncinin temelidir).\n" +
                            "  - Lorentz Kuvveti: Manyetik alan içindeki akım taşıyan iletkene etki eden itme kuvvetidir.\n\n" +
                            "• EV ve HEV'lerde Kullanılan 2 Ana Fırçasız (Brushless) 3 Fazlı AC Motor Tipi:\n" +
                            "  1) AC İndüksiyon (Asenkron) Motoru (ACIM): Rotorunda kalıcı mıknatıs veya fırça yoktur; bakır/alüminyum çubuklardan oluşan 'Sincap Kafesli (Squirrel-Cage)' rotora sahiptir. Statorun döner manyetik alanı rotorda akım indükleyerek döndürür. Avantajı: Nadir toprak mıknatısı gerektirmez ve enerji kesildiğinde zıt EMK üretmeden tamamen serbest dönebilir (coasting) (Örn: Tesla Model S/X ana motorları).\n" +
                            "  2) AC Senkron (Kalıcı Mıknatıslı - PM) Motor: Rotorunda çok güçlü Neodim-Demir-Bor (NdFeB) kalıcı mıknatıslar bulunur. Rotor, statorun döner manyetik alanıyla birebir aynı (senkron) hızda döner.\n" +
                            "     Senkron Hız Formülü: RPM = (120 × Frekans [Hz]) ÷ Kutup Sayısı (p).\n" +
                            "     İki tip PM rotor tasarımı vardır:\n" +
                            "     • SPM (Yüzey Kalıcı Mıknatıslı): Mıknatıslar rotorun dış yüzeyine yapıştırılmıştır (Örn: Honda IMA).\n" +
                            "     • IPM (İç Kalıcı Mıknatıslı): Mıknatıslar çelik rotor laminasyonlarının içine V şeklinde gömülmüştür; yüksek devirde merkezkaç kuvvetine çok dayanıklıdır ve hem manyetik hem relüktans torku üretir (Örn: Toyota Prius/Camry, Ford, Nissan Leaf, Chevy Bolt).\n" +
                            "• Tork ve Güç Eğrisi: Elektrik motoru 0 RPM'den 1.500 RPM'e (temel hız) kadar MAKSİMUM SABİT TORK üretir; 1.500 RPM üzerinde ise SABİT GÜÇ (kW/HP) üretir ve tork kademeli olarak azalır.",
                        KeyPoints = new[]
                        {
                            "Senkron Hız Örneği: 8 kutuplu (p=8) bir motora 200 Hz frekans uygulanırsa: RPM = (120 × 200) ÷ 8 = 3.000 RPM.",
                            "IPM (İç Kalıcı Mıknatıslı) motorlar tekerlek döndüğü sürece jeneratör gibi voltaj üretir; AC İndüksiyon motoru ise uyarma kesildiğinde voltaj üretmez."
                        },
                        TechnicalSpecs = "Senkron Hız: RPM = (120 × F) / p | 0-1.500 RPM: Sabit Maks Tork | >1.500 RPM: Sabit Güç"
                    },
                    new ChapterSection
                    {
                        Title = "11.2 Çözücü (Resolver - Motor Hız ve Konum Sensörü) ve Snubber Devreleri",
                        Content = "• Çözücü (Resolver): 3 fazlı AC senkron motorta IGBT'lerin tam doğru anda ateşlenebilmesi için motor kontrol ünitesi rotorun mutlak açısını milimetrik olarak bilmelidir. Bu işi 'Resolver' yapar:\n" +
                            "  - Yapısı: Rotora bağlı oval (yumurta/lob şekilli) bir relüktör tekerleği ve statorda bulunan 3 adet bobinden oluşur:\n" +
                            "    1) Uyarma Bobini (Excitation Coil - Bobin A): ECU tarafından yüksek frekanslı AC referans sinyaliyle beslenir.\n" +
                            "    2) İki Adet Algılama Bobini (Detection Coils - Sinüs [B] ve Kosinüs [C] Bobinleri): Birbirine 90° faz farkıyla yerleştirilmiştir. Oval rotor döndükçe Sinüs ve Kosinüs bobinlerinde genliği değişen iki AC sinyal indüklenir. ECU bu iki sinyalin faz ve genlik oranından rotorun hızını, yönünü ve dururken bile mutlak konumunu hesaplar.\n" +
                            "• Kapasitörler, Farad ve Snubber (Bastırıcı) Devresi:\n" +
                            "  - Kapasitans: C (Farad) = Q (Coulomb yük) ÷ V (Volt). (1 Coulomb = 6.25 × 10^18 elektron).\n" +
                            "  - Snubber Devresi: IGBT'ler yüzlerce amperi mikro saniyede keserken motor bobinlerinde oluşan yüksek voltaj sıçramalarını (inductive kickback) ve elektromanyetik paraziti (EMI) emen direnç-kapasitör (RC) ve diyot devresidir.",
                        KeyPoints = new[]
                        {
                            "Resolver bobin dirençleri DMM ile soket üzerinden ölçülebilir; DSO ile test edilirken 2 ms/div ve 500 mV/div ayarında 90° faz farklı temiz sinüs/kosinüs zarf dalgaları görülmelidir."
                        },
                        TechnicalSpecs = "Resolver: 1 Uyarma (Excitation) + 2 Algılama (Sinüs & Kosinüs, 90° faz farklı) Bobini"
                    },
                    new ChapterSection
                    {
                        Title = "11.3 İnvertör/Konvertör Değişimi (18 Adımlı Termal Gres Prosedürü) ve Stator/DC-DC Testi",
                        Content = "KRİTİK TEKNİK KURAL: Arızalı bir invertörü değiştirmeden önce MUTLAKA elektrik motoru (MG1/MG2) stator sargılarını Miliohm metre ve Megohmmetre ile test edin! Eğer motor sargısında kısa devre veya şasi kaçağı varsa, yeni taktığınız binlerce dolarlık invertör ilk çalıştırmada ANINDA YANAR!\n\n" +
                            "İnvertör/IPM Değişiminde 18 Adımlı Profesyonel Prosedür Özeti:\n" +
                            "1) 4 adımlı HV güç kesme prosedürünü uygulayın ve 0V doğrulaması yapın.\n" +
                            "2) Devre kartının (PCB) üzerine vida/pul düşmesini önlemek için plastik koruyucu şablon/kapak örtün.\n" +
                            "3) Küçük cıvataları düşürmemek için manyetik parmaklı eldiven ve manyetik parça tepsisi kullanın.\n" +
                            "4) Eski IGBT modülünü söktükten sonra soğutucu alüminyum yüzeydeki eski 'Isı İletken Gresi (Thermal Grease / Paste)' plastik kazıyıcı ve solventle tamamen temizleyin.\n" +
                            "5) Soğutucu taban üzerine özel ÇELİK ŞABLONU (Stencil) yerleştirin ve yeni termal gresi metal bir spatula/cetvel (straightedge) ile şablon kalınlığında tamamen eşit ve hava boşluksuz olarak yayın!\n" +
                            "6) Yeni modülü yerleştirip cıvataları fabrika sırasına ve tork değerine göre iki aşamada sıkın.\n" +
                            "7) İnvertör soğutma sıvısını doldurun ve elektrikli su pompasını tarama cihazıyla çalıştırarak sistemdeki tüm havayı boşaltın.\n\n" +
                            "Stator, DC-DC Konvertör ve Soğutma DTC Kodları:\n" +
                            "• P3120: Transaks / MG Stator sargı arızası (U-V-W fazlarını Miliohm metre ve 1000V Megohmmetre ile ölçün; izolasyon >1 MΩ olmalı, kitap örneğinde 1.4 MΩ).\n" +
                            "• P3125 / P0A08 – P0A13: DC-DC Konvertör arızası (READY modunda 12V akü üzerinde ~14.0V–14.4V ve yük altında ~100A akım kapasitesi ölçülmelidir).\n" +
                            "• P0A00 – P0A04: Motor Elektroniği Soğutma Sıvısı Sıcaklık Sensörü devresi arızaları.\n" +
                            "• P0A05 – P0A07: Motor Elektroniği Elektrikli Soğutma Pompası kontrol devresi arızaları.",
                        KeyPoints = new[]
                        {
                            "Termal gres (ısı macunu) çok az sürülürse veya hava kabarcığı kalırsa IGBT'ler ısıyı soğutma suyuna aktaramaz ve aşırı ısınarak patlar!",
                            "İnvertör elektrikli su pompası bozulursa (P0A05-P0A07 veya P0A93) invertör aşırı ısınır, önce gücü kısıtlar sonra aracı kapatır."
                        },
                        TechnicalSpecs = "DC-DC Çıkışı: 14.0-14.4V (~100A) | Boost Voltajı: 500V-650V DC | Stator İzolasyon: >1.0 MΩ (Tipik 1.4-2.2 MΩ)"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Stator sargılarını Miliohm metre ve Megohmmetre ile test etmeden ASLA yeni invertör takmayın!"
                },
                DiagnosticSummary = new[]
                {
                    "P0A93 (İnvertör Soğutma Performansı): İnvertör genleşme kabındaki sıvı türbinini/akışını gözle kontrol edin; akış yoksa elektrikli invertör su pompasını değiştirin."
                }
            });

            // BÖLÜM 12
            list.Add(new ChapterInfo
            {
                Number = 12,
                Title = "Bölüm 12: EV ve PHEV Şarjı",
                Subtitle = "Seviye 1 / 2 / 3 (DCFC) Şarj, Araç İçi Şarj Cihazı (OBC), SAE J1772, CCS, CHAdeMO, NACS ve Şarj Arızaları",
                Category = "Şarj ve Altyapı",
                DiagramType = "CHARGING_J1772",
                Overview = "Bu bölüm PHEV ve BEV araçların batarya kapasitelerini, enerji tüketim hesaplarını, Seviye 1 (120V AC), Seviye 2 (240V AC) ve Seviye 3 (480V DC Hızlı Şarj) sistemlerini, Araç İçi Şarj Cihazını (OBC), dünya konektör standartlarını (SAE J1772, CCS, CHAdeMO, Tesla NACS, GB/T) ve gerçek saha şarj arızalarını inceler.",
                SystemHowItWorks = "Ev ve işyerlerindeki prizlerden gelen elektrik Alternatif Akımdır (AC), ancak bataryalar yalnızca Doğru Akım (DC) ile şarj olabilir. Bu nedenle Seviye 1 ve Seviye 2 şarj sırasında şebekeden gelen AC elektrik, aracın içindeki 'Araç İçi Şarj Cihazı (On-Board Charger - OBC)' tarafından doğrultularak ve batarya voltajına yükseltilerek DC'ye çevrilir. Seviye 3 (DC Hızlı Şarj - DCFC) istasyonlarında ise dev doğrultucu istasyonun içindedir; OBC devre dışı bırakılarak yüksek güçlü DC akım doğrudan HV bataryaya basılır.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "12.1 PHEV/EV Enerji Tüketimi ve Şarj Seviyeleri (Seviye 1, Seviye 2, Seviye 3 DCFC)",
                        Content = "• PHEV Batarya Kapasitesi Örnekleri: Prius PHEV (4.4 kWh), Ford Fusion/C-Max Energi (7.6 kWh), Toyota RAV4 Prime (8.1–18.1 kWh), BMW i8 (11 kWh), Chevrolet Volt (16 kWh - ~40 mil EV menzili; batarya %25–35 SOC'ye inince benzinli jeneratör devreye girer).\n" +
                            "• Ortalama EV Elektrik Tüketimi: Tipik bir elektrikli araç 100 mil (160 km) sürüş için ortalama 30 kWh (Tesla Model 3 ~28 kWh) elektrik harcar. Yılda 13.500 mil yol yapan bir araç yılda ~4.000 kWh elektrik tüketir ($0.11/kWh tarifeyle 96 kWh batarya ~$10.56'ya dolar, mil başına sadece ~4 sent!).\n\n" +
                            "Üç Şarj Seviyesi Karşılaştırması:\n" +
                            "1) Seviye 1 (Level 1 - 110/120V AC): Standart ev prizi, 12A – 16A (1.4 kW – 1.9 kW). Saatte 2 ila 5 mil (RPH - Range Per Hour) menzil ekler. Boş bir EV'yi 16–40 saatte doldurur.\n" +
                            "   • Kurallar: Uzatma kablosu kullanılmaz! Şarj kablosu rulo/bobin halinde sarılıyken şarj edilmez (endüktif ısınma yapıp kabloyu eritir, tamamen açılmalıdır!).\n" +
                            "2) Seviye 2 (Level 2 - 208/240V AC): Ev tipi duvar ünitesi veya halka açık AC istasyon, 16A – 80A (tipik 30A–48A, 3.3 kW – 19.2 kW; 30A×240V = 7.2 kW). Saatte ortalama ~25 mil (12–36 mil RPH) menzil ekler. 3.5 – 8 saatte tam şarj sağlar.\n" +
                            "3) Seviye 3 (Level 3 - 440/480V AC Girişli DC Hızlı Şarj / DCFC / DCQC): 24 kW – 350 kW (125A–500A+ DC). Araç içi şarj cihazını (OBC) atlar, doğrudan HV bataryaya DC basar. 20–30 dakikada %80 şarj sağlar (%80'den sonra hücreleri korumak için hızı düşürür).",
                        KeyPoints = new[]
                        {
                            "VAKA ÇALIŞMASI (Şarj Olmayan Chevrolet Bolt): Müşteri yeni aldığı Bolt'u eski evindeki 120V prize taktığında şarj cihazı kırmızı ışık yakıp şarjı reddediyordu. Priz test cihazıyla bakıldığında eski evin prizinde TOPRAKLAMA HATTININ OLMADIĞI (Open Ground) görüldü. EVSE güvenlik gereği topraklama olmadan çalışmaz! (Not: Taşınabilir benzinli jeneratörle acil şarj yaparken jeneratöre 'nötr-toprak köprüleme fişi' takılması gerekir)."
                        },
                        TechnicalSpecs = "Seviye 1: 120V AC (1.4-1.9 kW, 2-5 mil/saat) | Seviye 2: 240V AC (3.3-19.2 kW, ~25 mil/saat) | Seviye 3: 480V DCFC (%80 <30 dk)"
                    },
                    new ChapterSection
                    {
                        Title = "12.2 Şarj Konektör Standartları (SAE J1772, CCS, CHAdeMO, Tesla NACS, GB/T)",
                        Content = "• SAE J1772 (Tip 1 - 5 Pinli AC Konektör): Kuzey Amerika'daki tüm Seviye 1 ve Seviye 2 şarjların standart fişidir. 5 adet pini vardır:\n" +
                            "  1) AC Line 1 (Faz 1)\n" +
                            "  2) AC Line 2 / Nötr (Faz 2)\n" +
                            "  3) Toprak (Ground - En uzun pindir; ilk temas eden ve son ayrılan pindir).\n" +
                            "  4) Yakınlık Algılama (Proximity Detection - PP): Fişin araca tam oturduğunu ve mandal düğmesine basılıp basılmadığını direnç değişimiyle (örn. 150 Ω / 480 Ω) algılar. Mandala basıldığı anda ana güç kesilerek ark önlenir ve araç fiş takılıyken vitese geçmez!\n" +
                            "  5) Kontrol Pilotu (Control Pilot - CP): EVSE ile araç arasında 1 kHz (±12V -> +9V -> +6V) kare dalga PWM sinyali ile haberleşir; istasyonun kaç amper verebileceğini araca bildirir ve 'el sıkışma (handshake)' tamamlanmadan ana güç rölesini kapatmaz.\n" +
                            "• SAE CCS (Combo 1 / Combo 2): J1772 AC fişinin alt kısmına iki adet büyük yüksek akımlı DC pini eklenmiş birleşik hızlı şarj standardıdır.\n" +
                            "• CHAdeMO: Japon standartlı DC hızlı şarj fişidir (Nissan Leaf, Mitsubishi Outlander PHEV).\n" +
                            "• Tesla Konektörü (NACS - SAE J3400): Hem Seviye 1/2 AC hem de Supercharger DC hızlı şarj için aynı kompakt 2 ana pinli fişi kullanır.\n" +
                            "• GB/T (Guobiao): Çin ulusal AC ve DC şarj standardıdır.",
                        KeyPoints = new[]
                        {
                            "VAKA ÇALIŞMASI (Aralıklı Şarj Olmayan Chevy Volt): Yağmurlu havalarda şarjı kesen Chevrolet Volt'ta J1772 araç giriş soketinin plastik gövdesinde kılcal çatlak bulundu. Çatlağa sızan nem Proximity (Yakınlık) pini direncini değiştirdiği için araç fişin çekildiğini sanıp şarjı durduruyordu. Şarj portu değiştirilerek çözüldü."
                        },
                        TechnicalSpecs = "J1772 5 Pin: L1, L2/N, Ground, Proximity (Direnç/Mandal), Control Pilot (1 kHz PWM Haberleşme)"
                    }
                },
                CriticalWarnings = new[]
                {
                    "J1772 şarj fişinin ucunda şebeke voltajı (120V/240V) normalde YOKTUR; voltaj yalnızca fiş araca takılıp Control Pilot pini üzerinden +6V PWM el sıkışması tamamlandığında devreye girer!"
                },
                DiagnosticSummary = new[]
                {
                    "Araç şarj olmuyorsa: (1) Priz topraklamasını, (2) J1772 mandalındaki Proximity direncini, (3) Araçtaki zamanlayıcı/TOU şarj ayarını, (4) 12V yardımcı akü voltajını kontrol edin."
                }
            });

            // BÖLÜM 13
            list.Add(new ChapterInfo
            {
                Number = 13,
                Title = "Bölüm 13: Elektrikli Araç Şarj Ekipmanları (EVSE)",
                Subtitle = "NEMA Prizleri, NEC %125 Sürekli Yük Kesici Kuralı, UL 2202, Balık Kokusu Tehlikesi, WPT Kablosuz Şarj ve ISO 15118",
                Category = "Şarj ve Altyapı",
                DiagramType = "EVSE_NEMA_NEC",
                Overview = "Bu bölüm ev ve işyerlerine kurulan Elektrikli Araç Şarj Ekipmanlarının (EVSE) elektriksel altyapısını, NEMA 240V priz tiplerini, Ulusal Elektrik Yönetmeliği (NEC) %125 sürekli yük devre kesici tablosunu, aşırı ısınma belirtilerini, kablosuz endüktif şarjı (SAE J2954) ve akıllı şebeke protokollerini açıklar.",
                SystemHowItWorks = "Halk arasında 'şarj cihazı' olarak bilinen duvar ünitesi (EVSE) aslında şarj cihazının kendisi değildir; gerçek şarj cihazı aracın içindeki OBC'dir. EVSE'nin görevi; şebekeden gelen 240V AC elektriği güvenli bir şekilde yönetmek, kaçak akım (GFCI) koruması yapmak, Control Pilot PWM sinyali ile araca maksimum çekebileceği akımı bildirmek ve şarj bittiğinde veya hata olduğunda kontaktörü açmaktır.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "13.1 NEMA 240V Priz Türleri ve NEC %125 Sürekli Yük Devre Kesici Kuralı",
                        Content = "• Seviye 2 EVSE Kurulumunda Kullanılan NEMA Priz Standartları:\n" +
                            "  - NEMA 14-50 (En Çok Önerilen Standart!): 4 uçlu (2 Sıcak Faz, 1 Nötr, 1 Toprak), 50 Amper priz (elektrikli fırın/ocak ve karavan prizi).\n" +
                            "  - NEMA 14-30: 4 uçlu (2 Faz, 1 Nötr, 1 Toprak), 30 Amper çamaşır kurutma makinesi prizi.\n" +
                            "  - NEMA 6-50: 3 uçlu (2 Faz, 1 Toprak - Nötr yoktur, EVSE nötr kullanmadığı için uygundur), 50 Amper kaynak makinesi prizi.\n" +
                            "  - KRİTİK UYARI - NEMA 10-30 YASAKTIR!: Eski tip 3 uçlu NEMA 10-30 kurutucu prizlerinde ayrı bir topraklama hattı yoktur (toprak yerine nötr kullanılır). Araç şasisinde ölümcül voltaj oluşturabileceği için EV şarjında KESİNLİKLE KULLANILMAMALIDIR!\n\n" +
                            "• NEC %125 Sürekli Yük (Continuous Load) Kuralı:\n" +
                            "  Ulusal Elektrik Yönetmeliğine (NEC) göre 3 saatten uzun süren yükler 'Sürekli Yük' sayılır. Sigorta / devre kesici (breaker) ve kablo kapasitesi, EVSE'nin çektiği maksimum akımın en az %125'i olmalıdır (veya EVSE, kesici değerinin %80'ini aşmamalıdır):\n" +
                            "  - 16A EVSE (3.8 kW)  ->  Minimum 20A Devre Kesici (16 × 1.25 = 20A)\n" +
                            "  - 24A EVSE (5.7 kW)  ->  Minimum 30A Devre Kesici (24 × 1.25 = 30A)\n" +
                            "  - 32A EVSE (7.7 kW)  ->  Minimum 40A Devre Kesici (32 × 1.25 = 40A)\n" +
                            "  - 40A EVSE (9.6 kW)  ->  Minimum 50A Devre Kesici (40 × 1.25 = 50A - NEMA 14-50 prizli maksimum sınır)\n" +
                            "  - 48A EVSE (11.5 kW) ->  Minimum 60A Devre Kesici (48 × 1.25 = 60A - Fiş kullanılamaz, doğrudan panoya SABİT KABLOLU / HARDWIRED bağlanmak zorundadır!).",
                        KeyPoints = new[]
                        {
                            "50 Amperlik bir devre kesiciye (NEMA 14-50) bağlanan EVSE en fazla 40 Amper (50A × %80 = 40A) sürekli akım çekebilir!",
                            "40A üzerindeki (örn. 48A veya 80A) tüm EVSE üniteleri fişsiz olarak doğrudan elektrik panosuna sabit kablolu (hardwired) bağlanmalıdır."
                        },
                        TechnicalSpecs = "16A->20A Kesici | 24A->30A | 32A->40A | 40A->50A (NEMA 14-50) | 48A->60A (Sabit Kablolu)"
                    },
                    new ChapterSection
                    {
                        Title = "13.2 Güvenlik Sertifikaları (UL 2202 / ETL), 'Balık Kokusu' Tehlikesi, WPT ve ISO 15118",
                        Content = "• Güvenlik Sertifikaları: Kullanılan tüm EVSE cihazları Ulusal Olarak Tanınan Test Laboratuvarı (NRTL) onaylı, yani UL 2202 (Underwriters Laboratories) veya Intertek ETL sertifikalı olmalıdır.\n" +
                            "• GARAJDA 'BALIK KOKUSU (FISHY SMELL)' UYARISI: Araç şarj olurken garajda veya priz çevresinde çürük balık kokusuna benzer keskin bir koku duyuluyorsa, bu koku aşırı ısınarak erimekte olan bakalit/plastik prizin, gevşek klemensin veya sigorta kutusu yalıtkanının yaydığı kimyasal kokudur! Yangın çıkmadan önce DERHAL şarj kesilmeli ve ucuz priz ağır hizmet tipi (endüstriyel sınıf) NEMA 14-50 prizle değiştirilip klemens vidaları torklanmalıdır.\n" +
                            "• Kablosuz Endüktif Şarj (Wireless Power Transfer - WPT / SAE J2954): Zemindeki birincil bobin ile araç altındaki ikincil bobin arasında yüksek frekanslı manyetik rezonans ile kablosuz şarj sağlar:\n" +
                            "  - WPT 1 = 3.7 kW  |  WPT 2 = 7.7 kW  |  WPT 3 = 11 kW  (WPT 4 = 22 kW).\n" +
                            "• ISO 15118 (Plug & Charge - Tak ve Şarj Et): Kart veya uygulama okutmaya gerek kalmadan, şarj kablosu takıldığı anda aracın istasyonla şifreli kimlik doğrulaması yapıp ödemeyi otomatik gerçekleştirmesi ve Çift Yönlü Şarjı (V2G / V2H - Araçtan Eve/Şebekeye Enerji Verme) desteklemesidir.\n" +
                            "• TOU (Time-of-Use / Gece Tarifesi), ABC (Always Be Charging) ve %80 Şarj Kuralı: Elektrik maliyetini düşürmek için araç gece 23:00–05:00 arası (TOU) şarj edilmek üzere programlanır. Lityum-iyon (NMC/NCA) bataryaların ömrünü uzatmak için günlük kullanımda %80'e kadar, sadece uzun yola çıkılacağı gün %100'e şarj edilmesi önerilir.",
                        KeyPoints = new[]
                        {
                            "Şarj sırasında garajda duyulan 'balık kokusu' eriyen elektrik prizi/devre kesici plastiğinin habercisidir; acil yangın tehlikesidir!"
                        },
                        TechnicalSpecs = "WPT 1/2/3: 3.7 kW / 7 kW / 11 kW | Günlük Li-Ion Hedef Şarj: %80 | Gece Tarifesi (TOU): 23:00 - 05:00"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Ucuz ev tipi NEMA 14-50 prizler saatlerce süren 40A EV şarj yüküne dayanamayıp eriyebilir; daima endüstriyel sınıf (Hubbell/Bryant tipi) priz kullanın ve kabloları tork tornavidasıyla sıkın!"
                },
                DiagnosticSummary = new[]
                {
                    "Şarj fişi aşırı ısınıyorsa veya EVSE hızı düşürüyorsa: Priz kontaklarının gevşekliğini ve klemens oksitlenmesini kontrol edin."
                }
            });

            // BÖLÜM 14
            list.Add(new ChapterInfo
            {
                Number = 14,
                Title = "Bölüm 14: Rejeneratif Frenler",
                Subtitle = "Kinetik Enerji (Hızın Karesi Kuralı), Seri eHB vs Paralel Rejenerasyon, Tek Pedallı Sürüş, Yavaşlama (G) ve Servis Modu",
                Category = "Şasi, Aktarma ve İklimlendirme",
                DiagramType = "REGEN_BRAKES",
                Overview = "Geleneksel araçlarda fren yapıldığında aracın tüm hareket (kinetik) enerjisi balata ve disklerde ısıya dönüşerek havaya atılır. Rejeneratif frenleme ise tahrik motorunu (MG2) bir jeneratör olarak çalıştırıp tekerleklerin dönüş direncini elektriğe çevirerek HV bataryayı şarj eder.",
                SystemHowItWorks = "Sürücü ayağını gazdan çektiğinde veya fren pedalına bastığında Fren Pedalı Konum Sensörü (BPP - çift Hall etkili) ve ana silindir basınç sensörleri sürücünün ne kadar yavaşlamak istediğini elektrohidrolik fren kontrol modülüne (eHB) bildirir. Kontrol modülü önce hidrolik valfleri kapatarak kaliperlere sıvı gitmesini engeller ve istenen frenleme kuvvetini MG2'yi jeneratör moduna sokarak karşılar (Seri Rejenerasyon). Sürücü daha sert basarsa veya hız 10 MPH (16 km/s) altına düşerse mekanik hidrolik frenler pürüzsüzce devreye sokulur (harmanlama / blending). ABS devreye girerse tekerlek kontrolünü kaçırmamak için rejenerasyon anında kesilir.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "14.1 Atalet, Kütle vs Ağırlık ve Kinetik Enerjinin Hızın Karesiyle Artması",
                        Content = "• Atalet (Inertia - Newton'un 1. Yasası): Kütleli bir cismin hareket durumundaki değişime gösterdiği dirençtir (F = m × a). Kütle (Mass) cisimdeki madde miktarıdır (her yerde sabittir); Ağırlık (Weight) ise kütleye etki eden yerçekimi kuvvetidir.\n" +
                            "• KİNETİK ENERJİ VE HIZIN KARESİ KURALI (KE = ½ × m × v²):\n" +
                            "  Kinetik enerji aracın ağırlığıyla doğru orantılı, ancak HIZININ KARESİYLE orantılı olarak artar! Hız 2 katına çıktığında frenlerin sönümlemesi gereken enerji 2 katına değil, 4 KATINA çıkar:\n" +
                            "  - Kitap Hesap Örneği (3.000 lb ağırlığındaki bir araç):\n" +
                            "    • 30 MPH hızda Kinetik Enerji = 90.301 ft-lb.\n" +
                            "    • 60 MPH hızda (hız 2 katına çıktığında) Kinetik Enerji = 361.204 ft-lb (Tam 4 KATI!).\n" +
                            "• Rejeneratif Fren Verimi: Normalde ısı olarak kaybolan fren enerjisinin yaklaşık %20'sini geri kazanır ve şehir içi yakıt ekonomisini %10 ila %25 oranında artırır. Ancak 10 MPH (16 km/s) hızın altında motor yeterince zıt EMK üretemediği için rejenerasyon durur ve aracı tamamen durdurma işini mekanik sürtünme frenleri yapar.",
                        KeyPoints = new[]
                        {
                            "Hız 30 MPH'den 60 MPH'ye (2 katına) çıktığında kinetik enerji ve durma mesafesi 4 katına çıkar (90.301 ft-lb -> 361.204 ft-lb)!",
                            "Rejeneratif frenleme yalnızca tahrik edilen aksta (Önden çekişlide ön tekerleklerde, AWD'de dört tekerlekte) çalışır."
                        },
                        TechnicalSpecs = "30 MPH KE: 90.301 ft-lb | 60 MPH KE: 361.204 ft-lb (4x) | Regen Alt Hız Sınırı: ~10 MPH | Enerji Kazanımı: ~%20"
                    },
                    new ChapterSection
                    {
                        Title = "14.2 Seri vs Paralel Rejenerasyon, Tek Pedallı Sürüş ve Yavaşlama Oranları (G / ft/s²)",
                        Content = "• Seri Rejeneratif Frenleme (Series Regen): Fren pedalı mekanik olarak kaliperlere doğrudan bağlı değildir (Brake-by-Wire / Elektrohidrolik eHB + Pedal Hissi Simülatörü). Önce sadece rejenerasyon yapılır, yetmezse hidrolik basınç eklenir. Çok daha verimlidir (Toyota, Ford, GM, Tesla).\n" +
                            "• Paralel Rejeneratif Frenleme (Parallel Regen): Fren pedalına basıldığında hem mekanik hidrolik frenler hem de rejenerasyon aynı anda devreye girer. Yapısı basittir ancak daha az enerji geri kazanır.\n" +
                            "• Tek Pedallı Sürüş (One-Pedal Driving): Sürücü gaz pedalını bıraktığı anda güçlü rejenerasyon devreye girerek aracı fren pedalına basmadan yavaşlatır; Chevrolet Bolt ('L' modu) ve Nissan Leaf ('e-Pedal') gibi araçlarda aracı 0 MPH'ye kadar tamamen durdurup yokuşta tutabilir.\n" +
                            "  - Fren Lambası Kuralı: Gaz bırakıldığında oluşan yavaşlama ivmesi 0.2 G değerini (yaklaşık 6.4 ft/s²) aşarsa arkadaki sürücüleri uyarmak için fren lambaları otomatik olarak yakılır!\n" +
                            "• Standart Yavaşlama Oranları Tablosu (1 G = 32.2 ft/s² = 9.81 m/s²):\n" +
                            "  - Gaz pedalını bırakma (Coasting): ~0.1 G (3 ft/s²)\n" +
                            "  - Rahat / Konforlu frenleme: 8.5 ft/s² (~3 m/s²)\n" +
                            "  - Koltuktaki sabitlenmemiş eşyaların öne uçması: >11 ft/s² (3.5 m/s²)\n" +
                            "  - Ortalama normal duruş: 15 ft/s² (55 MPH'den ~200 feet mesafede, <4 saniyede duruş)\n" +
                            "  - Maksimum acil frenleme (ABS sınırında): 0.8 G – 1.0+ G (25 – 32 ft/s²).",
                        KeyPoints = new[]
                        {
                            "Tek pedallı sürüşte yavaşlama 0.2 G'yi geçtiğinde fren pedalına basılmasa bile stop lambaları BCM tarafından otomatik yakılır."
                        },
                        TechnicalSpecs = "1 G = 32 ft/s² | Stop Lambası Eşiği: >0.2 G | Rahat Fren: 8.5 ft/s² | Eşya Uçması: >11 ft/s² | Ortalama: 15 ft/s²"
                    },
                    new ChapterSection
                    {
                        Title = "14.3 Fren Servis Önlemleri (Ford Escape / Toyota Kaliper Tehlikesi) ve Vaka Çalışması",
                        Content = "KRİTİK ATÖLYE GÜVENLİK UYARISI (Ford Escape Hybrid / Mercury Mariner / Toyota HSD):\n" +
                            "Elektrohidrolik fren (eHB) sistemine sahip araçlarda yüksek basınçlı hidrolik akümülatör ve elektrikli pompa bulunur. Araç kapalı olsa bile SÜRÜCÜ KAPISI AÇILDIĞINDA (veya fren pedalına dokunulduğunda / akıllı anahtar yaklaştığında) sistem kendi kendine uyanıp öz-test (self-test) yaparak fren kaliper pistonlarına YÜKSEK HİDROLİK BASINÇ uygular! Eğer o sırada kaliper sökülmüşse piston dışarı fırlar ve teknisyenin parmaklarını koparabilir!\n" +
                            "• Balata Değişimi Öncesi Zorunlu Prosedür:\n" +
                            "  1) Tarama cihazıyla ABS/eHB modülüne bağlanıp sistemi 'Pad Service Mode (Balata Servis Modu / Electronically Controlled Brake Disable)' konumuna alın, VEYA\n" +
                            "  2) 12V aküyü sökün, ABS hidrolik kontrol ünitesinin siyah elektrik soketini ayırın (veya ABS pompa rölesini/sigortasını çekin) ve fren pedalına defalarca basarak akümülatör basıncını boşaltın.\n" +
                            "  3) Kaliper pistonunu geri iterken hava alma memesini (bleeder valve) hafifçe açarak kirli sıvıyı dışarı akıtın; sıvıyı ABS aktüatörüne geri basmayın!\n\n" +
                            "VAKA ÇALIŞMASI (Soğuk Havada Azalan Rejeneratif Frenleme): Kış sabahı EV aracında 'Regenerative braking temporarily reduced' uyarısı gören müşteri servise başvurdu. Arıza kodu yoktu. Neden: Çok soğuk Lityum-iyon batarya hücreleri lityum kaplamasını (lithium plating) önlemek için yüksek şarj akımını kabul edemez; BMS batarya ısınana kadar rejenerasyonu sınırlar. Normal çalışma olduğu müşteriye açıklandı.",
                        KeyPoints = new[]
                        {
                            "Batarya %100 dolu olduğunda veya aşırı soğuk olduğunda rejeneratif frenleme geçici olarak devre dışı kalır; bu bir arıza değildir!"
                        },
                        TechnicalSpecs = "Fren Servis Kuralı: Tarama Cihazı 'Pad Service Mode' veya ABS Pompa Rölesi/Soketi Sökümü"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Ford Escape Hybrid ve Toyota Prius/Camry araçlarda sistemi 'Balata Servis Modu'na almadan veya ABS pompa rölesini çekmeden ASLA kaliper sökmeyin; kapı açıldığı anda piston fırlayabilir!"
                },
                DiagnosticSummary = new[]
                {
                    "Fren pedalı sertleşmesi ve C1252/C1256 (Hidro-booster pompa/akümülatör) kodlarında: Elektrikli fren pompası motorunu ve basınç akümülatörünü kontrol edin."
                }
            });

            // BÖLÜM 15
            list.Add(new ChapterInfo
            {
                Number = 15,
                Title = "Bölüm 15: Elektrikli Hidrolik Direksiyon (EPS / EPAS)",
                Subtitle = "C-EPS / P-EPS / R-EPS, Burulma Çubuğu Tork Sensörü, Aktif Geri Dönüş, Pull-Drift Telafisi ve SAS Kalibrasyonu",
                Category = "Şasi, Aktarma ve İklimlendirme",
                DiagramType = "EPS_STEERING",
                Overview = "Hibrit ve elektrikli araçlarda benzinli motor rölantide durduğu için kayış tahrikli geleneksel hidrolik direksiyon pompası kullanılamaz. Bunun yerine tamamen elektrik motoruyla çalışan Elektrikli Destekli Direksiyon (EPS / EPAS) kullanılır; hidrolik yağ, hortum ve pompa kayıplarını ortadan kaldırarak yakıt/enerji tasarrufu sağlar.",
                SystemHowItWorks = "Direksiyon milinin içinde bulunan hassas bir 'Burulma Çubuğu (Torsion Bar)', sürücü direksiyonu çevirdiğinde çok küçük bir açıyla burulur. Tork sensörü bu burulma miktarını ve yönünü ölçerek PSCM'ye (Direksiyon Kontrol Modülü) gönderir. PSCM; tork sinyalini, Direksiyon Açısı Sensörünü (SAS) ve Araç Hız Sinyali (VSS) verisini birleştirerek elektrik motoruna (12V veya 42V) ne kadar akım vereceğini hesaplar: Park manevralarında yüksek destek verirken, otoyol hızlarında direksiyonu sertleştirmek için desteği azaltır.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "15.1 EPS Türleri (C-EPS, P-EPS, R-EPS, EHPS) ve Tork/Açı Sensörleri",
                        Content = "• EPS Montaj Konumuna Göre 4 Tasarım:\n" +
                            "  1) C-EPS (Column-EPS / Kolona Monte): Elektrik motoru ve sonsuz vida redüksiyon dişlisi kabin içindeki direksiyon kolonuna bağlıdır. En yaygın tiptir; motor sıcaklığından ve sudan korunur (Örn: Prius, kompakt HEV'ler).\n" +
                            "  2) P-EPS (Pinion-EPS / Pinyona Monte): Motor kremayer dişlisinin pinyon girişine bağlıdır.\n" +
                            "  3) R-EPS / D-EPS (Rack / Direct-Drive EPS / Kremayere Monte): Elektrik motoru doğrudan kremayer (rack) milini bilyalı somun veya kayışla tahrik eder. Ağır SUV ve kamyonetlerde kullanılır; bazı modellerde (Örn: Toyota Highlander Hybrid, Lexus RX400h) 42 Volt fırçasız DC motor kullanılır (sarı kablo!).\n" +
                            "  4) EHPS (Elektro-Hidrolik Direksiyon): Geleneksel hidrolik kremayeri korur ancak hidrolik pompayı kayış yerine 12V elektrik motoruyla döndürür.\n\n" +
                            "• Çift Kanallı Tork Sensörü: Güvenlik için iki ayrı sinyal üretir (Ana / Main ve Alt / Sub). Direksiyon düz dururken her iki sinyal 2.5V'tur; sağa çevrilince biri 3.5V'a çıkarken diğeri 1.5V'a düşer (toplamları daima 5.0V kalır). Bu sayede sensör arızası anında tespit edilir.",
                        KeyPoints = new[]
                        {
                            "42V ile çalışan R-EPS sistemlerinde (Highlander/RX400h) kablolar SARI renklidir; servis öncesi 42V güç kaynağı kesilmelidir."
                        },
                        TechnicalSpecs = "Voltaj: 12V veya 42V (Sarı Kablo) | Tork Sensörü: Çift Kanallı Hall Etkisi (Toplam = 5.0V)"
                    },
                    new ChapterSection
                    {
                        Title = "15.2 Gelişmiş EPS Fonksiyonları (Pull-Drift, LKA, Park Assist) ve SAS Sıfır Noktası Kalibrasyonu",
                        Content = "• PSCM Tarafından Sağlanan Akıllı Sürüş Fonksiyonları:\n" +
                            "  1) Aktif Geri Dönüş (Active Return): Viraj dönüldükten sonra direksiyonun merkez (düz) konuma pürüzsüzce dönmesine yardım eder.\n" +
                            "  2) Çekme ve Sapma Telafisi (Pull-Drift Compensation): Yolun sağa doğru eğimli (taçlı / crowned road) olması veya sürekli yandan esen şiddetli rüzgar nedeniyle sürücünün sürekli direksiyonu tutma çabasını algılar ve fark ettirmeden hafif karşı tork üreterek aracın düz gitmesini sağlar.\n" +
                            "  3) Şerit Takip Asistanı (LKA) ve Otomatik Park (Self-Parking): ADAS kamerası ve ultrasonik sensörlerden gelen komutlarla direksiyonu sürücü dokunmadan çevirir.\n\n" +
                            "• ZORUNLU SERVİS KALİBRASYONU (SAS Zero-Point & Torque Calibration):\n" +
                            "  Araca dört tekerlek rot ayarı (hizalama) yapıldığında, kremayer/rot başı değiştirildiğinde veya 12V akü söküldüğünde tarama cihazıyla mutlaka 'Direksiyon Açısı Sensörü (SAS) Sıfır Noktası Kalibrasyonu' ve 'Tork Sensörü Sıfırlaması' yapılmalıdır! Yapılmazsa araç rot ayarı düzgün olsa bile bir tarafa çeker veya ESP/LKA arıza lambası yakar.\n" +
                            "• EPS DTC Kodları: C1511 – C1517 (Tork sensörü devre arızaları), C1524 (Motor dönüş açısı/kutup sensörü), C1554 (EPS güç besleme rölesi arızası).",
                        KeyPoints = new[]
                        {
                            "Rot ayarı yapıldıktan sonra SAS (Direksiyon Açısı Sensörü) kalibrasyonu yapılmazsa EPS modülü eski merkezi doğru sanıp aracı kendisi yana çektirir!"
                        },
                        TechnicalSpecs = "Zorunlu İşlem: Rot ayarı sonrası SAS Zero-Point + Tork Sensörü Kalibrasyonu | DTC: C1511-C1554"
                    }
                },
                CriticalWarnings = new[]
                {
                    "EPS tork sensörü ayrı olarak değiştirilemez; arızalandığında (C1511-C1515) genellikle direksiyon kolonu veya kremayer komple değiştirilir ve ardından kalibre edilir."
                },
                DiagnosticSummary = new[]
                {
                    "Araç rot ayarına rağmen çekme yapıyorsa: Tarama cihazıyla Tork Sensörü Sıfır Noktası ve Pull-Drift hafızasını sıfırlayın."
                }
            });

            // BÖLÜM 16
            list.Add(new ChapterInfo
            {
                Number = 16,
                Title = "Bölüm 16: Hibrit ve Elektrikli Araç Şanzımanları ve Transaksları",
                Subtitle = "eCVT Güç Bölüşümlü Planet Dişli (MG1-ICE-MG2), EV Tek Vitesli Redüksiyon, Yardımcı Yağ Pompası ve Yalıtkan ATF WS",
                Category = "Şasi, Aktarma ve İklimlendirme",
                DiagramType = "ECVT_PLANETARY",
                Overview = "Bu bölüm Toyota ve Ford'un kullandığı eCVT Güç Bölüşümlü (Power-Split) planet dişli transaksın mekanik yapısını, MG1/ICE/MG2 etkileşimini, Honda CVT ve GM 2-Mode şanzımanları, tam elektrikli araçlardaki tek vitesli redüksiyon dişlisini, yardımcı elektrikli yağ pompalarını ve elektrik yalıtımlı özel şanzıman sıvılarını açıklar.",
                SystemHowItWorks = "Toyota Hybrid Synergy Drive (HSD) ve Ford eCVT şanzımanlarda vites dişlileri, tork konvertörü, kavramalar veya çelik kayış YOKTUR! Tek bir Gezegen (Planet) Dişli Seti her şeyi birbirine bağlar:\n" +
                    "• Güneş Dişlisi (Sun Gear - Merkezdeki dişli) -> MG1 (Motor-Jeneratör 1)'e bağlıdır.\n" +
                    "• Gezegen Taşıyıcı (Planet Carrier - Ortadaki pinyon dişlilerin taşıyıcısı) -> Burulma damperi üzerinden doğrudan Benzinli Motor (ICE) krank miline bağlıdır.\n" +
                    "• Halka Dişli (Ring Gear - En dıştaki içten dişli çember) -> MG2 (Motor-Jeneratör 2)'ye ve zincir/dişli üzerinden doğrudan diferansiyele (tekerleklere) bağlıdır!\n" +
                    "MG1'in dönüş hızı ve yönü bilgisayar tarafından değiştirilerek ICE ile tekerlekler arasında sonsuz değişken dişli oranı (eCVT) elektronik olarak yaratılır.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "16.1 eCVT Planet Dişli Sisteminin 6 Sürüş Modunda Çalışması (MG1 - ICE - MG2)",
                        Content = "Güç Bölüşümlü (Power-Split) eCVT'de her sürüş modunda dişlilerin durumu:\n" +
                            "1) Durma / Hazır (READY): ICE, MG1 ve MG2 durmaktadır.\n" +
                            "2) Düşük Hızda Kalkış (Sadece EV Modu): MG2 (Halka dişli) ileri döner ve aracı hareket ettirir. ICE (Taşıyıcı) sabit durduğu için pinyon dişliler Güneş dişlisini (MG1) boşta GERİYE doğru döndürür (MG1 elektrik üretmez).\n" +
                            "3) ICE'nin Çalıştırılması (Marş): MG1 ileri yönde motor olarak sürülür; Halka dişli tekerlek hızıyla dönerken Gezegen Taşıyıcı (ICE) ~1.000 RPM'e çıkarılır ve yakıt püskürtülüp ateşlenir.\n" +
                            "4) Normal Sürüş (Seyir): ICE (Taşıyıcı) döner; gücünün bir kısmı Halka dişli üzerinden doğrudan tekerleklere giderken, diğer kısmı Güneş dişlisini (MG1) döndürüp elektrik üretir ve bu elektrik MG2'yi besler.\n" +
                            "5) Tam Gaz Hızlanma (Boost): ICE maksimum güç üretir + HV bataryadan gelen güçle MG2 maksimum tork desteği verir.\n" +
                            "6) GERİ VİTES (Reverse): Şanzımanda mekanik geri vites dişlisi YOKTUR! HV bataryadan gelen akımla MG2 (Halka dişli) TERS YÖNDE döndürülerek araç geriye hareket ettirilir (Eğer akü düşükse ICE ileri dönerken MG1 elektrik üretip MG2'yi yine ters döndürür).",
                        KeyPoints = new[]
                        {
                            "EZBER KURALI: Güneş (Sun) = MG1  |  Taşıyıcı (Carrier) = ICE (Benzinli Motor)  |  Halka (Ring) = MG2 ve Tekerlekler!",
                            "Halka dişli tekerleklere mekanik olarak sabit bağlı olduğu için araç hareket ettiği sürece MG2 DAİMA tekerleklerle orantılı hızda döner!"
                        },
                        TechnicalSpecs = "Güneş Dişlisi: MG1 | Gezegen Taşıyıcı: ICE | Halka Dişli: MG2 & Tekerlekler | Geri Vites: MG2 Ters Dönüş"
                    },
                    new ChapterSection
                    {
                        Title = "16.2 EV Tek Vitesli Redüksiyon Dişlisi, Yardımcı Yağ Pompası ve Yalıtkan Şanzıman Yağları",
                        Content = "• Tam Elektrikli Araç (EV) Tek Vitesli Redüksiyon Ünitesi: Elektrik motoru 0–15.000 RPM devir çevirebildiği için çok vitesli şanzımana gerek yoktur; sabit oranlı bir redüksiyon dişli grubu ve diferansiyel kullanılır (Örn: Chevrolet Bolt 7.05:1, Nissan Leaf 7.94:1, Tesla ~9:1). Böylece motorun yüksek devri düşürülürken tekerleğe iletilen tork 7 ila 9 katına çıkarılır.\n" +
                            "• Yardımcı Elektrikli Şanzıman Yağ Pompası (Auxiliary Transmission Fluid Pump): Geleneksel otomatik veya CVT şanzıman kullanan hibritlerde (GM, Ford, Honda, Hyundai) ICE kırmızı ışıkta durduğunda mekanik yağ pompası da durur. Yeşil yandığında vites geçişinde gecikme ve sarsıntı olmaması için 12V elektrikli yardımcı yağ pompası devreye girerek hidrolik kavrama basıncını ve motor sargı soğutmasını sürdürür.\n" +
                            "• Şanzıman Yağı ve Elektrik İzolasyonu Kuralı:\n" +
                            "  Hibrit transaksların içinde 500V–650V ile çalışan çıplak bakır sargılı MG1 ve MG2 elektrik motorları doğrudan şanzıman yağının (ATF) içinde yüzer ve bu yağla soğutulur! Bu nedenle:\n" +
                            "  - Toyota/Lexus: Yalnızca 'Toyota Genuine ATF WS (World Standard)' kullanılır.\n" +
                            "  - Ford: Yalnızca 'Mercon LV' kullanılır.\n" +
                            "  - Honda: Yalnızca 'Honda HMMF / CVTF' kullanılır.\n" +
                            "  UYARI: Yanlış şanzıman yağı veya piyasadaki şanzıman katkı maddeleri iletkenlik yaptığı veya motor sargı verniğini erittiği için P0AA6 (Yüksek Gerilim İzolasyon Kaybı) arızasına ve transaksın yanmasına neden olur!",
                        KeyPoints = new[]
                        {
                            "Hibrit transaksa ASLA genel amaçlı ATF veya sızıntı önleyici katkı maddesi koymayın; yağ doğrudan 600V motor sargılarıyla temas etmektedir!"
                        },
                        TechnicalSpecs = "EV Redüksiyon Oranı: 7.05:1 - 9.0:1 | Toyota Yağı: ATF WS | Ford Yağı: Mercon LV | Honda: CVTF/HMMF"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Hibrit transaks yağını boşaltırken invertör soğutma sıvısı tapası ile şanzıman yağı tapasını birbirine karıştırmayın; her iki tapa da alt karterde birbirine çok yakındır!"
                },
                DiagnosticSummary = new[]
                {
                    "Stop-Start sonrası kalkışta şanzıman vuruntusu veya P0C27/P0C2A kodları: Yardımcı elektrikli şanzıman yağ pompasını ve sigortasını kontrol edin."
                }
            });

            // BÖLÜM 17
            list.Add(new ChapterInfo
            {
                Number = 17,
                Title = "Bölüm 17: EV ve HEV Isıtma ve Klima (HVAC) Sistemleri",
                Subtitle = "PTC Seramik Isıtıcılar, Tersinir Isı Pompası (Heat Pump), HV Elektrikli Scroll Kompresör (ESCC), POE Yağı ve Batarya Chiller",
                Category = "Şasi, Aktarma ve İklimlendirme",
                DiagramType = "HVAC_HEATPUMP_POE",
                Overview = "EV araçlarda atık motor ısısı hiç yoktur, HEV araçlarda ise motor sık sık kapandığı için kabin ısıtması ve soğutması geleneksel sistemlerden tamamen farklıdır. Bu bölüm; PTC elektrikli ısıtıcıları, enerji tasarruflu Isı Pompası (Heat Pump) çevrimini, yüksek gerilimli elektrikli klima kompresörlerini (ESCC), yalıtkan POE yağ kuralını ve batarya soğutucu Chiller sistemini açıklar.",
                SystemHowItWorks = "EV ve HEV'lerde klima kompresörü kayışla değil, doğrudan HV bataryadan beslenen (200V–400V AC) 3 fazlı fırçasız bir elektrik motoru ve dahili invertörle çalışır (ESCC). Bu sayede benzinli motor kapalıyken veya araç park halinde şarj olurken kabin soğutulabilir (Pre-conditioning). Isıtma için ise yüksek voltajlı PTC dirençli ısıtıcılar veya klimayı tersine çalıştırarak dış havadaki ısıyı kabine taşıyan Isı Pompası (Heat Pump) kullanılır.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "17.1 Kabin Isıtma Teknolojileri: Yardımcı Su Pompası, PTC Isıtıcı ve Isı Pompası (Heat Pump)",
                        Content = "1) HEV Yardımcı Elektrikli Su Pompası: Benzinli motor kırmızı ışıkta durduğunda kabinin soğumaması için 12V elektrikli su pompası sıcak motor suyunu kalorifer peteğine (heater core) devridaim ettirir.\n" +
                            "2) PTC (Pozitif Sıcaklık Katsayılı) Elektrikli Isıtıcılar: Seramik yarı iletken ısıtıcı taşlardan oluşur; ısındıkça elektriksel direnci otomatik olarak artar ve akımı kendi kendine sınırlar (aşırı ısınıp yanmaz). HEV'lerde kalorifer peteğine entegre 12V destek ısıtıcıları bulunurken, EV'lerde 300V–400V HV ile çalışan 5–7 kW gücünde hava veya sıvı ısıtmalı ana PTC ısıtıcılar kullanılır. Dezavantajı: Soğuk kış günlerinde EV menzilini %30–%40 oranında düşürebilir!\n" +
                            "3) Isı Pompası (Heat Pump) Sistemi: Tıpkı ev klimaları gibi bir 'Ters Çevirme Valfi (Reversing Valve)' kullanarak klima çevrimini tersine çevirir; dış ortam soğuk olsa bile dışarıdaki ısı enerjisini soğutucu akışkanla çekip sıkıştırarak kabin içine verir. Harcadığı 1 kW elektrik karşılığında 2.5–3 kW ısı ürettiği için PTC ısıtıcıya göre EV batarya menzilini çok ciddi oranda korur.\n" +
                            "4) Koltuk ve Direksiyon Isıtma Stratejisi: Tüm kabin havasını ısıtmak yerine doğrudan yolcu vücudunu ısıtan koltuk ve direksiyon ısıtıcılarını kullanmak çok daha az watt harcar ve menzili artırır.",
                        KeyPoints = new[]
                        {
                            "Isı pompası (Heat Pump), yüksek voltajlı PTC rezistanslı ısıtıcıya göre %50-%65 daha az enerji tüketerek kışın EV menzilini korur."
                        },
                        TechnicalSpecs = "PTC: Pozitif Sıcaklık Katsayılı Seramik | HV PTC Gücü: 5-7 kW | En Verimli Isıtma: Isı Pompası + Koltuk Isıtma"
                    },
                    new ChapterSection
                    {
                        Title = "17.2 HV Elektrikli Klima Kompresörü (ESCC), Yalıtkan POE Yağı Kuralı ve Batarya Chiller",
                        Content = "• Elektrikli Scroll (Salyangoz) Kompresör (ESCC): Kayış ve kasnağı yoktur; hermetik kapalı gövde içinde 3 fazlı fırçasız HV motor, salyangoz (scroll) sıkıştırma mekanizması ve entegre invertör bulunur. İhtiyaca göre 1.000 RPM ile 8.000+ RPM arasında değişken hızda çalışır. Gövdesinden turuncu HV kablosu çıkar.\n" +
                            "• KRİTİK KOMPRESÖR YAĞI KURALI (POE vs PAG):\n" +
                            "  Soğutucu akışkan ve kompresör yağı, kompresörün içindeki 300V–400V çıplak elektrik motoru sargılarının üzerinden geçerek motoru soğutur!\n" +
                            "  - Bu nedenle YALNIZCA yüksek dielektrik dayanımlı (elektriği İLETMEYEN) sentetik POE (Polyol Ester) yağı (Örn: Toyota ND-OIL 11, Honda SE-10Y) kullanılmalıdır!\n" +
                            "  - Geleneksel araçlarda kullanılan PAG (Polyalkylene Glycol) yağı elektriği İLETİR! Sisteme %1'den az bile (tek bir damla veya ortak kullanılan klima makinesi hortumundan) PAG yağı karışırsa yüksek gerilim şasiye kaçar, P0AA6 (İzolasyon Kaybı) arıza kodu oluşur ve araç çalışmaz!\n" +
                            "• Soğutucu Akışkanlar: R-134a ve yeni nesil düşük küresel ısınma potansiyelli (GWP = 4, R-134a'nın GWP'si 1.430) R-1234yf (hafif yanıcı A2L sınıfı, sol dişli servis portları, SAE J2843 onaylı cihaz gerektirir).\n" +
                            "• Batarya Termal Yönetimi (Chiller / Eşanjör): Hızlı şarj (DCFC) veya sıcak havalarda Lityum-iyon bataryayı soğutmak için klima gazı 'Chiller' adı verilen plaka tipi bir ısı eşanjörüne yönlendirilir ve burada batarya soğutma sıvısını (glikol/su) soğutur.",
                        KeyPoints = new[]
                        {
                            "Klima servis makinesinin hortumlarında PAG yağı kalıntısı varsa HV kompresöre bağlanamaz; POE uyumlu ayrı hortum/makine veya dahili yıkama (flushing) fonksiyonu şarttır!"
                        },
                        TechnicalSpecs = "Zorunlu Yağ: POE (Polyol Ester - ND-OIL 11 / SE-10Y) | Yasaklı Yağ: PAG (İletken!) | Yeni Gaz: R-1234yf (GWP=4)"
                    }
                },
                CriticalWarnings = new[]
                {
                    "HV klima kompresörüne PAG yağı veya UV kaçak tespit boyası (POE onaylı olmayan) basılması P0AA6 yüksek gerilim izolasyon hatasının en yaygın atölye kaynaklı nedenidir!"
                },
                DiagnosticSummary = new[]
                {
                    "Klima çalışmıyor ve P0AA6 izolasyon kodu varsa: HV kompresörün turuncu fişini çekip Megohmmetre ile kompresör pinleri ve gövdesi arasında 500V/1000V izolasyon testi yapın."
                }
            });

            // BÖLÜM 18
            list.Add(new ChapterInfo
            {
                Number = 18,
                Title = "Bölüm 18: Rejeneratif Olmayan Konseptler ve Alternatif Güç Kaynakları",
                Subtitle = "Hidrolik Hibrit Araçlar (HHV), Pnömatik (Hava) Hibritleri ve Karbon Fiber Volan (Flywheel / KERS) Sistemleri",
                Category = "İleri Teknolojiler ve ADAS",
                DiagramType = "HYDRAULIC_FLYWHEEL",
                Overview = "Bataryalı elektrikli hibritlerin dışında, özellikle sürekli dur-kalk yapan ağır ticari araçlar (çöp kamyonları, UPS kargo araçları, şehir otobüsleri) ve yarış araçları için geliştirilen alternatif enerji geri kazanım sistemlerini (Hidrolik Hibrit, Pnömatik Hibrit ve Volan/Flywheel) inceler.",
                SystemHowItWorks = "Bataryalar çok ağır bir kamyonun saniyeler içindeki devasa fren enerjisini yeterince hızlı depolayamaz. Hidrolik Hibrit Araçlar (HHV), frenleme sırasında tekerleklerin döndürdüğü bir hidrolik pompa ile hidrolik sıvıyı içinde sıkıştırılabilir Azot (Nitrojen) gazı bulunan 'Yüksek Basınçlı Akümülatör' tankına basarak gazı sıkıştırır. Kalkış anında sıkışmış azot gazı sıvıyı geri iterek hidrolik motoru döndürür ve ağır kamyonu hareket ettirir.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "18.1 Hidrolik Hibrit Araçlar (HHV), Pnömatik Hibritler ve Volan (Flywheel / KERS)",
                        Content = "1) Hidrolik Hibrit Araçlar (HHV - Paralel ve Seri Hidrolik Hibrit):\n" +
                            "   • Bileşenleri: Düşük basınçlı rezervuar tankı, Yüksek Basınçlı Akümülatör (içinde azot gazı kesesi/köpüğü bulunur), Pompa/Motor ünitesi ve kontrol valfleri.\n" +
                            "   • Verimliliği: Frenleme enerjisinin %70'ine kadarını geri kazanabilir (elektrikli rejenerasyonda bu oran ~%20'dir!) ve çöp kamyonları/teslimat araçlarında %30–%50 yakıt tasarrufu sağlar.\n" +
                            "2) Pnömatik (Sıkıştırılmış Hava) Hibritleri: Frenleme sırasında motor pistonlarını kompresör gibi kullanarak bir tankta basınçlı hava depolar, kalkışta bu basınçlı havayı silindirlere vererek motoru döndürür.\n" +
                            "3) Volan (Flywheel / KERS - Kinetik Enerji Geri Kazanım Sistemi): Frenleme enerjisini elektrik veya sıvı basıncı yerine, hava sürtünmesini önlemek için VAKUM haznesi içinde dakikada 60.000 RPM hızla dönen ultra hafif ve sağlam bir Karbon Fiber Volanda (Flywheel) mekanik dönme enerjisi olarak depolar.",
                        KeyPoints = new[]
                        {
                            "Hidrolik hibrit sistemlerde enerjiyi depolayan şey sıkıştırılamayan hidrolik yağ değil, yağın akümülatör içinde sıkıştırdığı AZOT (NİTROJEN) gazıdır!"
                        },
                        TechnicalSpecs = "HHV Fren Geri Kazanımı: ~%70 | Akümülatör Gazı: Azot (N2) | Volan (Flywheel) Hızı: ~60.000 RPM (Vakumda)"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Hidrolik hibrit akümülatörleri 3.000–5.000 PSI basınç altında çalışır; servis öncesi hidrolik basınç mutlaka tahliye valfiyle sıfırlanmalıdır!"
                },
                DiagnosticSummary = new[]
                {
                    "HHV sisteminde kalkış desteği zayıfsa: Akümülatör azot ön-şarj (pre-charge) gaz basıncını kontrol edin."
                }
            });

            // BÖLÜM 19
            list.Add(new ChapterInfo
            {
                Number = 19,
                Title = "Bölüm 19: Yakıt Hücreleri ve İleri Teknolojiler (FCEV)",
                Subtitle = "PEM Yakıt Hücresi Elektrokimyası, Anot/Katot/Membran, İstif (Stack) Gerilimi ve 10.000 PSI (700 Bar) Hidrojen Güvenliği",
                Category = "İleri Teknolojiler ve ADAS",
                DiagramType = "FUEL_CELL_PEM",
                Overview = "Yakıt Hücreli Elektrikli Araçlar (FCEV - Örn: Toyota Mirai, Hyundai Nexo, Honda Clarity Fuel Cell), elektrik enerjisini büyük bir bataryada depolamak yerine, araç içindeki yüksek basınçlı hidrojen (H2) gazı ile havadaki oksijeni (O2) yakıt hücresi istifinde (stack) elektrokimyasal olarak birleştirerek kendi elektriğini anında üreten Sıfır Emisyonlu Araçlardır (ZEV).",
                SystemHowItWorks = "PEM (Proton Değişim Membranı) yakıt hücresinde YANMA YOKTUR:\n" +
                    "1) Anot (Negatif Elektrot) tarafına tanktan saf Hidrojen gazı (H2) verilir. Platin katalizör yardımıyla hidrojen atomları pozitif yüklü protonlara (H+) ve negatif yüklü elektronlara (e-) ayrılır.\n" +
                    "2) Ortadaki Polimer Elektrolit Membran (PEM) yalnızca pozitif protonların (H+) karşıya (Katoda) geçmesine izin verir, elektronları ise GEÇİRMEZ!\n" +
                    "3) Membranı geçemeyen elektronlar (e-) dış elektrik devresi üzerinden akmak zorunda kalır ve bu elektron akışı aracın elektrik motorunu çalıştıran Doğru Akımı (DC) oluşturur!\n" +
                    "4) Katot (Pozitif Elektrot) tarafında ise dış devreden gelen elektronlar, membrandan geçen protonlar (H+) ve dışarıdan alınan havadaki Oksijen (O2) birleşerek egzozdan yalnızca SAF SU BUHARI (H2O) ve ısı olarak çıkar.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "19.1 PEM Yakıt Hücresi Yapısı, Hücre Gerilimi (0.6-0.7V) ve Yakıt Hücresi İstifi (Stack)",
                        Content = "• Otomotivde Neden PEM (Proton Exchange Membrane) Kullanılır? Diğer yakıt hücresi tiplerine göre çok düşük ve güvenli bir çalışma sıcaklığında (~80°C / 176°F) çalışır, soğukta hızla devreye girer ve katı polimer membran kullandığı için sıvı sızıntısı yapmaz.\n" +
                            "• Tek Hücre Gerilimi ve İstif (Stack): Tek bir yakıt hücresi yüksüz durumda ~1.0V, yük altında ise yalnızca 0.6V – 0.7V DC gerilim üretir. Tahrik motoru için gereken 300V–650V gerilimi elde etmek amacıyla 300 ila 400+ adet tekil hücre seri olarak üst üste dizilerek 'Yakıt Hücresi İstifi (Fuel Cell Stack)' oluşturulur.\n" +
                            "• Yardımcı HV Batarya: FCEV araçlarda ayrıca küçük bir yüksek gerilim bataryası (NiMH veya Li-ion, ~1.2–1.6 kWh) bulunur; bu batarya rejeneratif frenleme enerjisini depolar ve ani hızlanmalarda yakıt hücresine destek verir.\n" +
                            "• Su Yönetimi ve Soğukta Kurutma (Purge): Üretilen saf suyun kışın 0°C altında donarak membran gözeneklerini tıkamasını önlemek için kontak kapatıldığında hava kompresörü çalışarak istif içindeki nemi dışarı üfler.",
                        KeyPoints = new[]
                        {
                            "PEM Membran: Protonları (H+) geçirir, Elektronları (e-) geçirmez! Elektronlar dış devreden dolaşarak DC akımı üretir.",
                            "2H2 (Hidrojen) + O2 (Oksijen) -> Elektrik (DC) + 2H2O (Saf Su) + Isı."
                        },
                        TechnicalSpecs = "Tip: PEM (Proton Değişim Membranı) | Çalışma Sıcaklığı: ~80°C | Tek Hücre: 0.6-0.7V DC | Katalizör: Platin"
                    },
                    new ChapterSection
                    {
                        Title = "19.2 Yüksek Basınçlı Hidrojen Depolama (5.000 / 10.000 PSI) ve Hidrojen Güvenliği",
                        Content = "• Hidrojen Depolama Basınçları: Hidrojen gazı enerji yoğunluğunu artırmak için karbon fiber sarımlı ultra dayanıklı kompozit tanklarda 5.000 PSI (350 Bar / 35 MPa) veya modern binek FCEV araçlarda (Toyota Mirai / Hyundai Nexo) 10.000 PSI (700 Bar / 70 MPa) basınç altında sıkıştırılmış gaz olarak depolanır! (5 dakikada dolum yapılır ve ~350–400 mil menzil sağlar).\n" +
                            "• Hidrojen Gazının (H2) Özellikleri ve Güvenlik Sistemleri:\n" +
                            "  - Hidrojen renksiz, kokusuz, tatsız ve zehirsiz bir gazdır.\n" +
                            "  - HAVADAN 14 KAT DAHA HAFİFTİR! Bu nedenle benzin buharı veya LPG gibi zeminde birikmez; bir sızıntı olduğunda hızla yukarı doğru yükselip atmosferde dağılır.\n" +
                            "  - Araçta birden fazla ultrasonik/katalitik Hidrojen Kaçak Sensörü bulunur; sızıntı veya çarpışma algılandığı anda tankların ağzındaki elektromanyetik kapatma valfleri (shut-off valves) kapatılarak hidrojen akışı kesilir.\n" +
                            "  - Hidrojen alevi neredeyse görünmezdir (soluk mavi) ve duman çıkarmaz; atölyede termal kamera veya özel hidrojen dedektörü kullanılır.",
                        KeyPoints = new[]
                        {
                            "Hidrojen tankları 10.000 PSI (700 Bar) basınçtadır; karbon fiber tank yüzeyinde ezik, kesik veya yangın hasarı varsa tank kesinlikle onarılmaz, değiştirilir."
                        },
                        TechnicalSpecs = "Tank Basıncı: 5.000 PSI (350 bar) veya 10.000 PSI (700 bar) | H2 Yoğunluğu: Havadan 14 kat hafif"
                    }
                },
                CriticalWarnings = new[]
                {
                    "FCEV araçlarda hem Yüksek Gerilim (HV - Turuncu kablolar) hem de Yüksek Basınçlı Hidrojen (10.000 PSI) tehlikesi bir aradadır; kapalı atölyede tavan havalandırması açık olmalıdır!"
                },
                DiagnosticSummary = new[]
                {
                    "FCEV izolasyon kaybı hatasında: Yakıt hücresi soğutma sıvısının özel 'iyon giderilmiş (de-ionized / iletken olmayan) soğutma sıvısı' olduğundan ve iyon filtresinin ömrünün dolmadığından emin olun!"
                }
            });

            // BÖLÜM 20
            list.Add(new ChapterInfo
            {
                Number = 20,
                Title = "Bölüm 20: Otonom ve İleri Sürücü Destek Sistemleri (ADAS)",
                Subtitle = "SAE J3016 Otonom Seviyeleri (0-5), RADAR, LiDAR, SONAR, Kameralar ve Statik/Dinamik ADAS Kalibrasyonu",
                Category = "İleri Teknolojiler ve ADAS",
                DiagramType = "ADAS_SENSORS_LEVELS",
                Overview = "Modern elektrikli ve hibrit araçlar; elektrikli direksiyon (EPS), elektrohidrolik fren (eHB) ve elektronik gaz kontrolü (Drive-by-Wire) altyapısına sahip oldukları için İleri Sürücü Destek Sistemleri (ADAS) ve otonom sürüş teknolojileriyle tam entegre çalışır. Bu bölüm SAE J3016 seviyelerini, sensör teknolojilerini ve servis sonrası zorunlu ADAS kalibrasyonlarını açıklar.",
                SystemHowItWorks = "ADAS sistemi aracın çevresini dört farklı sensör kümesiyle (Kamera, RADAR, LiDAR, Ultrasonik SONAR) 360 derece tarar; 'Sensör Füzyonu (Sensor Fusion)' bilgisayarı bu verileri birleştirerek Adaptif Hız Sabitleyici (ACC), Otomatik Acil Frenleme (AEB), Şerit Takip Asistanı (LKA) ve Kör Nokta Uyarı (BSM) komutlarını doğrudan EPS direksiyon ve eHB rejeneratif/hidrolik fren modüllerine iletir.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "20.1 SAE J3016 Otonom Sürüş Seviyeleri (Seviye 0'dan Seviye 5'e Kadar)",
                        Content = "SAE J3016 standardı araç otomasyonunu 6 seviyeye (0 – 5) ayırır:\n" +
                            "• Seviye 0 (Otomasyon Yok): Sürücü tüm sürüşü yapar; sistem sadece sesli/görsel uyarı verir veya anlık acil müdahale yapar (Örn: FCW Önden Çarpışma Uyarısı, LDW Şeritten Ayrılma Uyarısı, BSM Kör Nokta Uyarısı, AEB).\n" +
                            "• Seviye 1 (Sürücü Desteği / Driver Assistance): Sistem aynı anda YALNIZCA TEK BİR EKSENİ (Sadece hızlanma/frenleme VEYA sadece direksiyonu) kontrol eder (Örn: Sadece Adaptif Hız Sabitleyici ACC veya sadece Şerit Ortalama).\n" +
                            "• Seviye 2 (Kısmi Otomasyon / Partial Automation): Sistem HEM direksiyonu HEM de hızlanma/frenlemeyi AYNI ANDA kontrol eder (ACC + LKA birlikte çalışır; Örn: Tesla Autopilot, GM Super Cruise, Ford BlueCruise). ANCAK sürücü gözlerini yoldan ayırmamalı ve her an devralmaya hazır olmalıdır!\n" +
                            "• Seviye 3 (Koşullu Otomasyon / Conditional Automation): Belirli koşullarda sistem tüm çevreyi izler ve sürüşü üstlenir; ancak sistem 'Devral' uyarısı verdiğinde sürücü müdahale etmek zorundadır.\n" +
                            "• Seviye 4 (Yüksek Otomasyon / High Automation): Belirli coğrafi bölgelerde (geofenced) ve uygun hava koşullarında sürücü müdahalesi gerekmeden tamamen otonom gider (Örn: Waymo sürücüsüz robotaksiler).\n" +
                            "• Seviye 5 (Tam Otomasyon / Full Automation): Her türlü yol ve hava koşulunda direksiyon veya pedal bile gerektirmeden tamamen insansız sürüş.",
                        KeyPoints = new[]
                        {
                            "Seviye 1 = Tek kontrol (Ya hız ya direksiyon) | Seviye 2 = Çift kontrol (Hem hız/fren hem direksiyon aynı anda, sürücü yolu izler)."
                        },
                        TechnicalSpecs = "Seviye 0: Uyarı | Seviye 1: ACC veya LKA | Seviye 2: ACC + LKA | Seviye 3: Koşullu | Seviye 4: Coğrafi Tam | Seviye 5: Tam Otonom"
                    },
                    new ChapterSection
                    {
                        Title = "20.2 ADAS Sensörleri (RADAR, LiDAR, SONAR, Kamera) ve Statik/Dinamik Kalibrasyon",
                        Content = "• ADAS Sensör Türleri ve Görevleri:\n" +
                            "  1) Ultrasonik Sensörler (SONAR): Tamponlara gömülü yuvarlak sensörlerdir; 40–50 kHz ses dalgalarıyla 0.2 – 5 metre yakın mesafedeki engelleri algılar (Park asistanı ve otomatik park).\n" +
                            "  2) RADAR (Radio Detection and Ranging): Ön ızgara/amblem arkasında (77 GHz uzun menzilli, 200+ metre) ve arka tampon köşelerinde (24 GHz kısa/orta menzilli) bulunur. Radyo dalgaları ve Doppler etkisiyle öndeki aracın mesafesini ve hızını ölçer; sis, yağmur ve karanlıkta mükemmel çalışır (ACC, AEB, BSM, RCTA).\n" +
                            "  3) LiDAR (Light Detection and Ranging): Görünmez kızılötesi lazer darbeleri göndererek çevrenin yüksek çözünürlüklü 3 boyutlu (3D) nokta bulutu haritasını çıkarır.\n" +
                            "  4) Kameralar: Ön camın üst kısmında (dikiz aynası arkasında) ve aynalarda bulunur. Şerit çizgilerini, trafik levhalarını, trafik ışıklarını ve yayaları tanıyan TEK sensördür.\n\n" +
                            "• ZORUNLU ADAS KALİBRASYONU (Statik ve Dinamik):\n" +
                            "  Ne Zaman Yapılmalıdır? (1) Ön cam değiştirildiğinde, (2) Ön/arka tampon veya panjur sökülüp takıldığında, (3) Dört tekerlek rot ayarı yapıldığında, (4) Süspansiyon yüksekliği veya lastik ebadı değiştiğinde.\n" +
                            "  - Statik Kalibrasyon: Atölye içinde düz bir zeminde, aracın önüne lazerlerle milimetrik hizalanmış özel hedef panoları (targets/patterns) ve radar reflektörleri yerleştirilerek tarama cihazıyla yapılır.\n" +
                            "  - Dinamik Kalibrasyon: Tarama cihazı kalibrasyon moduna alınır ve araç şerit çizgileri belirgin bir yolda üreticinin belirttiği sabit hızda (örn. 35–65 MPH) 10–30 dakika sürülerek kameraların yolu öğrenmesi sağlanır (Bazı araçlar önce Statik, ardından Dinamik kalibrasyon ister!).",
                        KeyPoints = new[]
                        {
                            "Ön radarı gizleyen özel plastik araç amblemi (logo) üzerine metalik boya sürülmesi, folyo kaplanması veya kalın kir/buz birikmesi radar dalgalarını engelleyerek ACC/AEB sistemini devre dışı bırakır!",
                            "1 derecelik bile bir radar/kamera açı sapması, 100 metre ileride birkaç metrelik yanılma yaratarak yan şeritteki araca gereksiz acil fren yapılmasına neden olur!"
                        },
                        TechnicalSpecs = "SONAR: 40-50 kHz (Park) | RADAR: 24 GHz (Kör Nokta) / 77 GHz (ACC/AEB) | Kalibrasyon: Statik (Pano) & Dinamik (Yol)"
                    }
                },
                CriticalWarnings = new[]
                {
                    "ADAS kalibrasyonuna başlamadan önce mutlaka 4 lastik basıncını fabrika değerine ayarlayın, bagajdaki yükleri boşaltın, yakıt deposunu doldurun ve 4 tekerlek İtme Açısı (Thrust Angle) rot ayarının tam sıfır olduğunu doğrulayın!"
                },
                DiagnosticSummary = new[]
                {
                    "Ön cam veya tampon onarımı sonrası LKA/ACC çalışmıyorsa: Tarama cihazıyla Statik/Dinamik ADAS nişanlama (aiming) kalibrasyonunu tamamlayın."
                }
            });

            // BÖLÜM 21 (2025 Kitabı: Hibrit ve Elektrikli Araç Teknolojisi - Bölüm 3 & 4)
            list.Add(new ChapterInfo
            {
                Number = 21,
                Title = "Bölüm 21: UDS (ISO 14229) Birleşik Tanı Hizmetleri, OBD-II ($01–$0A) ve Araç Ağları",
                Subtitle = "UDS SID (0x10-0x85) Mesaj Çerçeveleri, OBD-II 10 Hizmet Modu, CAN / LIN / FlexRay / MOST ve P0A2F-P0A3F-P3302 Teşhisi",
                Category = "İleri Elektronik, UDS Teşhis ve Güvenlik",
                DiagramType = "UDS_ECER100_RESCUE",
                Overview = "Modern hibrit ve elektrikli araçlarda klasik OBD-II emisyon teşhisinin ötesinde, tüm yüksek gerilim ECU'ları (BMS, İnvertör/MCU, OBC, eHB, VCU) ISO 14229-1 Birleşik Tanı Hizmetleri (UDS - Unified Diagnostic Services) protokolü üzerinden haberleşir. Bu bölümde OSI 7 katmanlı mimari, UDS Servis Kimlikleri (SID), OBD-II $01–$0A modları ve araç içi haberleşme ağları tüm teknik detaylarıyla incelenmektedir.",
                SystemHowItWorks = "Tarama cihazı (Tester) OBD-II DLC soketi üzerinden CAN (ISO 15765-4 / ISO 11898) veya Ethernet (DoIP) hattına bağlanarak İstemci-Sunucu (Client-Server) mantığıyla çalışır. Tester bir Servis Kimliği (SID) ve Alt Fonksiyon / Veri Tanımlayıcı (DID - 2 bayt) içeren İstek (Request) mesajı gönderir; ilgili ECU ise başarılı durumda 'SID + 0x40' (Örn: 0x22 isteğine 0x62 yanıtı) pozitif yanıtını veya '0x7F' Negatif Yanıt Kodunu (NRC) döndürür.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "21.1 OBD-II 10 Hizmet Modu ($01 – $0A) ve DTC Kodu Anatomisi",
                        Content = "• OBD-II Standart Hizmet Modları ($01 – $0A):\n" +
                            "  - Mod $01 (Show Current Data): Anlık canlı sensör verilerini (PID - Parameter ID: RPM, SoC, HV voltajı, sıcaklıklar) okur.\n" +
                            "  - Mod $02 (Show Freeze Frame Data): Bir arıza kodu (DTC) kaydedildiği saniyedeki dondurulmuş çerçeve (Freeze Frame) çalışma koşullarını gösterir.\n" +
                            "  - Mod $03 (Read Stored DTCs): Onaylanmış ve arıza lambasını (MIL) yakmış kayıtlı hata kodlarını okur.\n" +
                            "  - Mod $04 (Clear DTCs and Stored Values): Kayıtlı DTC'leri, Freeze Frame verilerini ve hazırlık (Readiness) monitörlerini sıfırlar.\n" +
                            "  - Mod $05 (O2 Sensor Monitoring Test Results): Oksijen sensörü izleme test sonuçlarını verir.\n" +
                            "  - Mod $06 (On-Board Monitoring Test Results): Sürekli olmayan izleyicilerin (tekleme sayaçları, katalizör eşikleri) ham test sonuçlarını gösterir.\n" +
                            "  - Mod $07 (Show Pending DTCs): Henüz tek sürüş çevriminde görülmüş, MIL yakmamış 'Bekleyen (Pending)' arıza kodlarını okur.\n" +
                            "  - Mod $08 (Control Operation of On-Board Component): Araç üstü aktüatörlerin (pompa, fan, röle) çift yönlü kontrolünü sağlar.\n" +
                            "  - Mod $09 (Request Vehicle Information): Araç Şasi Numarası (VIN), Yazılım Kalibrasyon Kimliği (CAL ID) ve CVN doğrulama numaralarını okur.\n" +
                            "  - Mod $0A (Permanent DTCs - Kalıcı Kodlar): Mod $04 veya 12V akü sökümüyle SİLİNEMEYEN, yalnızca ECU arızanın düzeldiğini kendi sürüş çevriminde doğruladığında silinen kalıcı kodlardır.\n\n" +
                            "• 5 Karakterli DTC Yapısı (Örn: P0A3F / P3302):\n" +
                            "  1. Karakter (Sistem): P = Powertrain (Güç Aktarma/HV), C = Chassis (Şasi/Fren/EPS), B = Body (Gövde/Klima/Airbag), U = Network (CAN/LIN İletişim).\n" +
                            "  2. Karakter (Standart): 0, 2 = SAE/ISO Evrensel Standart Kodlar; 1, 3 = Üreticiye Özgü (OEM) Kodlar (Örn: P3302 1 No'lu Hücre Modülü Aşırı Gerilim, P3061 BMS Açık Devre).",
                        KeyPoints = new[]
                        {
                            "Mod $0A (Kalıcı DTC) tarama cihazıyla silinemez; onarım sonrası doğrulama sürüşü yapılmalıdır.",
                            "Freeze Frame (Mod $02), aralıklı (intermittent) bir HV izolasyon veya aşırı ısınma hatasının hangi hızda, hangi SoC'de ve hangi sıcaklıkta oluştuğunu yakalamanın anahtarıdır."
                        },
                        TechnicalSpecs = "OBD-II Modları: $01 Canlı Veri | $02 Freeze Frame | $03 Kayıtlı DTC | $04 Silme | $06 Monitör | $07 Bekleyen | $09 VIN/CAL-ID | $0A Kalıcı DTC"
                    },
                    new ChapterSection
                    {
                        Title = "21.2 UDS (ISO 14229) Servis Kimlikleri (SID) ve İleri Teşhis Fonksiyonları",
                        Content = "ISO 14229 UDS protokolü OSI modelinin 7. (Uygulama) ve 5. (Oturum) katmanlarında çalışır. Başlıca UDS Servis Kimlikleri (SID):\n" +
                            "• SID 0x10 — DiagnosticSessionControl (Teşhis Oturumu Kontrolü):\n" +
                            "  - 0x01 Default Session (Varsayılan Oturum)\n" +
                            "  - 0x02 Programming Session (ECU Flash/Yazılım Yükleme Oturumu)\n" +
                            "  - 0x03 Extended Diagnostic Session (Genişletilmiş Mühendislik/Kalibrasyon Oturumu)\n" +
                            "• SID 0x3E — TesterPresent (Cihaz Bağlı Bildirimi): ECU'nun genişletilmiş oturumdan zaman aşımıyla (S3 timeout ~5 sn) çıkmasını önlemek için periyodik gönderilen 'buradayım' sinyali.\n" +
                            "• SID 0x27 — SecurityAccess (Güvenlik Erişimi - Seed & Key): HV kontaktör testi, BMS sıfırlama veya yazılım atma öncesi ECU 'Seed (Tohum)' gönderir, cihaz algoritmayla 'Key (Anahtar)' hesaplayıp kilidi açar.\n" +
                            "• SID 0x22 — ReadDataByIdentifier (DID İle Veri Okuma): 2 baytlık Veri Tanımlayıcı (DID) ile tüm hücre voltajlarını, izolasyon direncini veya resolver açısını okur (Pozitif yanıt: 0x62).\n" +
                            "• SID 0x2E — WriteDataByIdentifier (DID İle Veri Yazma): Yeni takılan parça seri numarasını, VIN kodunu veya kalibrasyon değerini ECU'ya yazar (Pozitif yanıt: 0x6E).\n" +
                            "• SID 0x19 — ReadDTCInformation (DTC Bilgisi Okuma): Alt fonksiyonlarıyla (0x02 durum maskesine göre DTC, 0x04 Snapshot/Freeze Frame, 0x06 Genişletilmiş Veri) detaylı arıza kaydı okur.\n" +
                            "• SID 0x14 — ClearDiagnosticInformation (Tanı Bilgilerini Silme): Belirtilen grup maskesindeki tüm DTC ve geçmiş verilerini temizler.\n" +
                            "• SID 0x2F — InputOutputControlByIdentifier (Giriş/Çıkış Aktüatör Kontrolü): Soğutma pompasını, fanı veya valfi anlık olarak istediğin yüzdede sürer.\n" +
                            "• SID 0x31 — RoutineControl (Rutin Kontrolü - Start 0x01 / Stop 0x02 / Result 0x03): Resolver sıfır noktası kalibrasyonu, eHB fren hava alma, BMS hücre dengeleme veya Pyro-Fuse sonrası çarpışma kilidi açma rutinlerini başlatır.\n" +
                            "• SID 0x34 / 0x36 / 0x37 — RequestDownload / TransferData / RequestTransferExit: ECU'ya yeni yazılım (firmware) yükleme dizisi.\n" +
                            "• SID 0x85 — ControlDTCSetting: Yazılım güncelleme sırasında diğer modüllerin sahte iletişim DTC'si kaydetmesini geçici olarak durdurur.",
                        KeyPoints = new[]
                        {
                            "UDS Pozitif Yanıt Kuralı: Yanıt SID = İstek SID + 0x40 (Örn: 0x10 -> 0x50, 0x22 -> 0x62, 0x31 -> 0x71). Negatif yanıt ise her zaman 0x7F ile başlar!",
                            "Rutin başlatmak (0x31) veya veri yazmak (0x2E) için önce 0x10 0x03 (Extended Session) ve gerekiyorsa 0x27 (Security Access) açılmalıdır."
                        },
                        TechnicalSpecs = "SID 0x10: Oturum | 0x14: DTC Sil | 0x19: DTC Oku | 0x22: DID Oku | 0x27: Seed/Key | 0x2E: DID Yaz | 0x2F: I/O | 0x31: Rutin | 0x34/0x36: Flash | 0x3E: TesterPresent"
                    },
                    new ChapterSection
                    {
                        Title = "21.3 Araç İçi İletişim Ağları: CAN, LIN, FlexRay ve MOST Karşılaştırması",
                        Content = "• LIN (Local Interconnect Network): Tek telli (12V), düşük maliyetli, Master-Slave mimarili seri ağdır. Hızı 19.2 – 20 kbps'dir. Akıllı akü sensörü (IBS), klima klape motorları, koltuk/ayna/cam düğmeleri ve aktif panjur (AGS) kontrolünde kullanılır.\n" +
                            "• CAN (Controller Area Network - ISO 11898): Çift bükümlü tel (CAN-H ve CAN-L) üzerinden diferansiyel voltajla çalışan çok yöneticili (Multi-Master) ağdır. Yüksek hızlı CAN (ISO 11898-2) 500 kbps – 1 Mbps (CAN-FD ile 2–8 Mbps) hızında BMS, İnvertör, PCM ve ABS'yi bağlar.\n" +
                            "• FlexRay: deterministik (zaman tetiklemeli TDMA), çift kanallı yedekli yapısıyla 10 Mbps hıza ulaşan yüksek güvenlikli ağdır. Drive-by-Wire (elektronik fren/direksiyon), aktif süspansiyon ve Seviye 3/4 otonom ADAS omurgasında kullanılır.\n" +
                            "• MOST (Media Oriented Systems Transport): Plastik fiber optik kablo (ışık darbeleri) üzerinden 25 – 150 Mbps hızında çalışan halka (Ring) topolojili bilgi-eğlence, dijital gösterge ve kamera ağıdır. Elektromanyetik parazitten (EMI) hiç etkilenmez!",
                        KeyPoints = new[]
                        {
                            "Hız Sıralaması: LIN (20 kbps) < Yüksek Hızlı CAN (500 kbps - 1 Mbps) < FlexRay (10 Mbps) < MOST / Automotive Ethernet (100+ Mbps)."
                        },
                        TechnicalSpecs = "LIN: 20 kbps (Tek Tel) | CAN: 500 kbps-1 Mbps (Çift Tel 60Ω) | FlexRay: 10 Mbps (Deterministik) | MOST: 25-150 Mbps (Fiber Optik)"
                    },
                    new ChapterSection
                    {
                        Title = "21.4 DoIP (ISO 13400 Ethernet) Teşhisi ve SGW / SFD Güvenli Ağ Geçidi Kilidi",
                        Content = "• DoIP (Diagnostics over Internet Protocol — ISO 13400): 2020 sonrası birçok EV platformunda (VW MEB ID serisi, BMW i, Mercedes EQ, Volvo, Togg T10X) büyük batarya/ADAS dosyalarını aktarmak için 500 kbps CAN yetersiz kalır. OBD-II DLC soketinde klasik Pin 6-14 dışında Pin 3 (RX+), Pin 11 (RX-), Pin 12 (TX+) ve Pin 13 (TX-) üzerinden 100 Mbps Ethernet bağlantısı kurulur; Pin 8 (Ethernet Aktivasyon Hattı) 12V ile modülü DoIP moduna uyandırır.\n" +
                            "• SGW / SFD (Secure Gateway / Schutz Fahrzeug Diagnose): UNECE R155 siber güvenlik mevzuatı nedeniyle OBD soketinin arkasına yerleştirilen donanım güvenlik duvarıdır. Yetkisiz cihazların arıza kodu okumasını (Read DTC) serbest bırakır ancak 'DTC Silme, eHB Fren Hava Alma, ADAS Kalibrasyonu ve ECU Kodlama' işlemlerini NRC 0x33 (SecurityAccessDenied) ile engeller. İşlem yapabilmek için VCI cihazının üretici sunucusundan tek kullanımlık kripto yetki anahtarı (Token) alıp kilidi açması şarttır.",
                        KeyPoints = new[]
                        {
                            "Tarama cihazı DTC okuyabildiği halde arıza silemiyor veya kalibrasyon başlatamıyorsa cihaz değil, SGW / SFD güvenlik kilidi engelliyor olabilir.",
                            "DoIP Pinleri: Pin 3-11 (RX+/-), Pin 12-13 (TX+/-) ve Pin 8 (12V Aktivasyon)."
                        },
                        TechnicalSpecs = "DoIP: ISO 13400 (100 Mbps Ethernet, Pin 3/11/12/13 + Pin 8) | SGW/SFD: UNECE R155 Token Kilidi"
                    }
                },
                CriticalWarnings = new[]
                {
                    "UDS SID 0x34/0x36 ile ECU programlama (Re-flashing) yaparken araca mutlaka 13.5V–14.2V sabit gerilim veren en az 50 Amperlik 'Akü Destek / Programlama Güç Kaynağı' bağlayın; voltaj çökmesi ECU'yu kalıcı olarak kilitleyebilir (brick)!"
                },
                DiagnosticSummary = new[]
                {
                    "UDS 0x7F [SID] 0x22 (ConditionsNotCorrect) hatası alıyorsanız: Aracın READY modunda olmadığından (yalnızca IG-ON olması gerekir), el freninin çekili olduğundan ve 0x10 0x03 Extended Session açıldığından emin olun."
                }
            });

            // BÖLÜM 22 (2025 Kitabı: Bölüm 2, 3 & 4 — ECE-R100, Eşpotansiyel Bağlama, BDU ve 2.0 kPa Sızdırmazlık)
            list.Add(new ChapterInfo
            {
                Number = 22,
                Title = "Bölüm 22: ECE-R100 Güvenlik Regülasyonu, Eşpotansiyel Bağlama (<0.1 Ω) ve BDU",
                Subtitle = "BM ECE-R100 Kriterleri, 4 Telli Kelvin Miliohmmetre Testi, Piroteknik Sigorta (Pyro-Fuse) ve 2.0 kPa Hava Sızdırmazlık Testi",
                Category = "İleri Elektronik, UDS Teşhis ve Güvenlik",
                DiagramType = "UDS_ECER100_RESCUE",
                Overview = "Avrupa Ekonomik Komisyonu'nun (BM/AEK) ECE-R100 regülasyonu, elektrikli ve hibrit araçların (ve Şarj Edilebilir Enerji Depolama Sistemlerinin - REESS) hem normal kullanımda hem de çarpışma sonrasında sağlaması gereken zorunlu elektriksel, mekanik ve kimyasal güvenlik şartlarını belirler.",
                SystemHowItWorks = "Yüksek gerilim sistemi araç şasisinden tamamen yalıtılmıştır (IT şebeke yapısı - Yüzen Toprak / Floating Ground). İkinci bir koruma katmanı olarak tüm yüksek gerilim bileşenlerinin (İnvertör, Motor, Kompresör, OBC, Batarya Kasası) metal gövdeleri kalın topraklama şeritleriyle araç şasisine < 0.1 Ω (100 mΩ) dirençle eşpotansiyel olarak bağlanır; böylece hem yalıtım çökse bile gövdeler arasında çarpılmaya yol açacak potansiyel farkı oluşmaz hem de BMS izolasyon izleme devresi kaçağı anında algılayıp BDU kontaktörlerini açar.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "22.1 ECE-R100 Yüksek Gerilim Sınırları, Çarpışma Güvenliği ve İnsan Vücudu Akım Bölgeleri",
                        Content = "• ECE-R100 Yüksek Gerilim Tanımı (Sınıf B): Doğru akımda 60V < U ≤ 1500V DC veya alternatif akımda 30V < U ≤ 1000V AC (RMS) aralığı Yüksek Gerilim kabul edilir ve tüm kabloları TURUNCU olmak zorundadır.\n" +
                            "• Çarpışma Sonrası (Post-Crash) ECE-R100 Zorunlu Kriterleri:\n" +
                            "  1) Gerilim Düşümü / Enerji Kriteri: Çarpışmadan sonraki 5 ila 60 saniye içinde yüksek gerilim baralarındaki voltaj ≤ 30V AC / ≤ 60V DC altına inmeli VEYA barada kalan toplam elektriksel enerji ≤ 0.2 Joule'ün altına düşmelidir.\n" +
                            "  2) Elektrolit Sızıntısı Kriteri: Çarpışma sonrası yolcu kabinine 0 litre (hiç) elektrolit girmemeli; araç dışına sızan sıvı miktarı ise ilk 30 dakikada toplam sıvının %7'sini ve maksimum 5.0 Litreyi aşmamalıdır.\n" +
                            "  3) REESS Mekanik Bütünlük: Batarya paketi montaj ayaklarından kopmamalı ve hücreler yangın/patlama çıkarmamalıdır.\n\n" +
                            "• İnsan Vücudu Üzerinde Elektrik Akımının Fizyolojik Etkileri (IEC 60479):\n" +
                            "  - 0.5 – 2 mA: Algılama eşiği (parmak uçlarında hafif karıncalanma).\n" +
                            "  - 10 – 20 mA: 'Bırakma Eşiği (Let-Go Threshold)' — Kaslar istemsiz kasılır, kişi tuttuğu iletkeni kendi iradesiyle bırakamaz!\n" +
                            "  - > 50 mA: Ventriküler fibrilasyon (kalp kası ritminin bozulması), solunum felci ve ölümcül kalp durması.\n" +
                            "  - 100V üzeri gerilimlerde kuru insan derisinin direnci (1.000–100.000 Ω) hızla delinerek 500 Ω altına düşer ve ölümcül akım geçer!",
                        KeyPoints = new[]
                        {
                            "ECE-R100 sınırları: >60V DC / >30V AC yüksek gerilimdir; kaza sonrası kalan enerji ≤ 0.2 Joule ve dış sızıntı ≤ 5 Litre olmalıdır.",
                            "10–20 mA akım bile kasları kilitleyerek iletkeni bırakmayı imkansız hale getirir (Let-Go eşiği)."
                        },
                        TechnicalSpecs = "HV Sınırı: >60V DC / >30V AC | Kaza Sonrası Enerji: ≤ 0.2 J | Sızıntı: ≤ 5 L | Bırakma Eşiği: 10-20 mA | Fibrilasyon: >50 mA"
                    },
                    new ChapterSection
                    {
                        Title = "22.2 Eşpotansiyel Bağlama (< 0.1 Ω / 100 mΩ) 4 Telli Miliohmmetre Testi ve İzolasyon (≥ 10 MΩ)",
                        Content = "• Eşpotansiyel Bağlama (Equipotential Bonding / Potansiyel Dengeleme) Nedir ve Nasıl Ölçülür?\n" +
                            "  Tüm HV bileşenlerin (İnvertör, MG1/MG2 gövdesi, OBC, PTC ısıtıcı, Klima kompresörü, HV batarya metal muhafazası) açıkta kalan iletken gövdeleri ile araç ana şasisi arasındaki direnç ECE-R100'e göre 0.1 Ω'dan (100 miliohm) DÜŞÜK olmalıdır!\n" +
                            "  - Neden 4 Telli (Kelvin) Miliohmmetre Kullanılır? Standart 2 telli multimetrelerin kendi prob kablosu direnci zaten 0.2 – 0.5 Ω olduğu için 0.1 Ω altını ölçemez. Özel 4 telli Kelvin miliohmmetre (5V test voltajı ve en az 200 mA test akımı ile) kablo direncini sıfırlayarak miliohm (mΩ) hassasiyetinde ölçüm yapar.\n" +
                            "  - Servis İpucu: HV parça sökülüp takılırken şasi bağlantı cıvatasının altındaki yüzeyde boya, pas veya oksit kalırsa eşpotansiyel direnç > 0.1 Ω çıkar ve güvenlik testi başarısız olur!\n\n" +
                            "• İzolasyon Direnci (Yalıtım) Sınırları:\n" +
                            "  - ECE-R100 Yasal Minimum Sınır: DC sistemlerde çalışma voltajı başına ≥ 100 Ω/V, AC sistemlerde ≥ 500 Ω/V (Örn: 400V araçta yasal alt sınır 400 × 500 = 200.000 Ω = 0.2 MΩ).\n" +
                            "  - Atölye Pratik Kabul Sınırı: 500V veya 1000V DC Megohmmetre ile 30 saniye boyunca yapılan ölçümde sağlıklı bir bileşenin izolasyon direnci ≥ 10 MΩ (minimum uyarı eşiği 1 MΩ) olmalıdır.",
                        KeyPoints = new[]
                        {
                            "Eşpotansiyel Bağlama Testi: HV bileşen gövdesi ile şasi arası < 0.1 Ω (100 mΩ) olmalı (5V / ≥200 mA miliohmmetre ile).",
                            "İzolasyon Testi: HV canlı uçlar ile şasi arası 500V/1000V DC'de (30 sn) ≥ 10 MΩ (en az >1 MΩ) olmalı — İki testi birbirine karıştırmayın!"
                        },
                        TechnicalSpecs = "Eşpotansiyel Bağlama: < 0.1 Ω (100 mΩ) @ 5V, ≥200 mA | İzolasyon Direnci: ≥ 10 MΩ @ 500V-1000V DC (30 saniye)"
                    },
                    new ChapterSection
                    {
                        Title = "22.3 Akü Bağlantı Kesme Ünitesi (BDU), Piroteknik Sigorta (Pyro-Fuse) ve 2.0 kPa Hava Sızdırmazlık Testi",
                        Content = "• Akü Bağlantı Kesme Ünitesi (BDU - Battery Disconnect Unit / BJB):\n" +
                            "  HV batarya paketinin çıkışında yer alan akıllı dağıtım kutusudur. İçerisinde Ana Pozitif Kontaktör, Ana Negatif Kontaktör, Ön Şarj (Pre-charge) Kontaktörü ve Direnci, Yüksek Gerilim Ana Sigortası, Şönt/Hall Akım Sensörü ve Piroteknik Sigorta (Pyro-Fuse / PSS) bulunur.\n" +
                            "• Piroteknik Sigorta (Pyro-Fuse / Pyrotechnic Safety Switch):\n" +
                            "  Hava yastığı kontrol ünitesinden (SRS ECU) çarpışma sinyali geldiği anda (veya BMS aşırı kısa devre akımı algıladığında) içindeki küçük barut kapsülünü ateşleyerek bakır yüksek gerilim barasını 1–2 milisaniye içinde fiziksel olarak keser ve batarya voltajını paketin içine hapseder! (Not: Mekanik röle kontakları yüksek kısa devre akımında ark yapıp birbirine kaynayabilir; Pyro-Fuse ise barayı kopararak %100 kesin ayırma sağlar. Patladıktan sonra sıfırlanamaz, yenisiyle değiştirilir).\n\n" +
                            "• Batarya Paketi Hava Sızdırmazlık Testi (2.0 kPa / 0.0204 kg/cm² Leakage Test):\n" +
                            "  IP67/IP69K su ve toz sızdırmazlığına sahip batarya paketlerinde kapak veya modül onarımı yapıldıktan sonra su girmesini önlemek için ZORUNLU sızdırmazlık testi yapılır:\n" +
                            "  1) Servis soketi (Service Plug) yuvasına özel sızdırmazlık test adaptörü ve manometre takılır.\n" +
                            "  2) PTC ısıtıcı soketi ve basınç tahliye/havalandırma deliği (vent hole) tek parça kırışıksız vinil bantla hava kaçırmayacak şekilde kapatılır.\n" +
                            "  3) El pompasıyla batarya içine yavaşça maksimum 2.0 kPa (0.0204 kg/cm² ≈ 0.29 PSI / 20 mbar) hava basılır (Daha yüksek basınç basmak batarya kasasını ve contaları patlatır!).\n" +
                            "  4) Valf kapatılır ve 1 dakika (60 saniye) beklenir; manometrede basınç düşüşü sıfır olmalıdır.",
                        KeyPoints = new[]
                        {
                            "Pyro-Fuse kaza anında SRS/BMS komutuyla bakır barayı patlatarak 1-2 ms'de keser; işlem sonrası parça değişimi ve UDS çarpışma kilidi sıfırlaması gerekir.",
                            "Batarya paketi sızdırmazlık testi: Maksimum 2.0 kPa (0.0204 kg/cm²) basınç, 60 saniye bekleme, 0 basınç kaybı!"
                        },
                        TechnicalSpecs = "BDU: Kontaktörler + Ön Şarj + Akım Sensörü + Pyro-Fuse | Sızdırmazlık Testi: 2.0 kPa (0.0204 kg/cm²) / 60 sn"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Batarya paketi sızdırmazlık testinde ASLA atölye kompresör havası kullanmayın ve 2.0 kPa (0.0204 kg/cm²) basıncı kesinlikle aşmayın; aşırı basınç hücre keselerini ve kasa contalarını deforme eder!"
                },
                DiagnosticSummary = new[]
                {
                    "Hafif bir tampon/tekerlek çarpması sonrası araçta hiçbir fiziksel HV hasarı yokken HV bara voltajı 0V çıkıyorsa: BDU içindeki Piroteknik Sigorta (Pyro-Fuse) ateşlenmiş veya BMS çarpışma kilidine (Crash Latch) girmiştir!"
                }
            });

            // BÖLÜM 23 (2025 Kitabı: Bölüm 2 — İleri Batarya Hücre Kimyaları, C-Oranı, UN 3480 ve Pil Pasaportu)
            list.Add(new ChapterInfo
            {
                Number = 23,
                Title = "Bölüm 23: İleri Batarya Hücre Kimyaları, C-Oranı, UN 3480 ve Dijital Pil Pasaportu",
                Subtitle = "NMC811, LFP Blade, LTO, Sodyum-İyon, Katı Hal, 18650/21700/46800, CTP/CTC, Ragone Eğrisi ve ADR Sınıf 9 Lojistiği",
                Category = "İleri Teknolojiler ve ADAS",
                DiagramType = "HV_BATTERY_BMS",
                Overview = "Elektrikli araç bataryaları yalnızca tek bir 'Lityum-İyon' yapısından ibaret değildir; katot ve anot kimyasına göre voltajları, enerji yoğunlukları, termal kaçış sıcaklıkları ve şarj hızları tamamen değişir. Bu bölümde 2025 kitabındaki tüm modern hücre kimyaları, mekanik hücre/paket formatları, C-Oranı hesaplamaları ve uluslararası UN 3480 lojistik kuralları ele alınmaktadır.",
                SystemHowItWorks = "Şarj sırasında katottaki (örn. NMC, LFP veya Sodyum) pozitif iyonlar elektrolit içinden ve mikro gözenekli ayırıcıdan (separator) geçerek anot katmanları (grafit, silikon veya LTO) arasına yerleşir (İnterkalasyon / Intercalation); deşarj sırasında ise iyonlar tekrar katoda dönerken dış devreden elektron akışı sağlanır.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "23.1 Batarya Hücre Kimyaları: NMC, LFP, LTO, NCA, Sodyum-İyon (Na-Ion), Katı Hal ve Zebra",
                        Content = "• NMC (Lityum Nikel Manganez Kobalt Oksit - NMC111, NMC622, NMC811):\n" +
                            "  Nominal hücre gerilimi 3.6V–3.7V, özgül enerjisi 200–260 Wh/kg'dır. Nikel oranı arttıkça (NMC811 = %80 Nikel, %10 Manganez, %10 Kobalt) enerji yoğunluğu ve menzil artar; ancak termal kararlılık düşer.\n" +
                            "• LFP (Lityum Demir Fosfat - LiFePO4):\n" +
                            "  Nominal hücre gerilimi 3.2V, özgül enerjisi 140–180 Wh/kg'dır. Kobalt ve nikel içermez. Olivin kristal yapısı sayesinde termal kaçışa karşı en güvenli kimyadır (~270°C'ye kadar bozunmaz), 3.000–5.000+ çevrim ömrü sunar ve %100 SoC'ye kadar düzenli şarj edilebilir.\n" +
                            "• NCA (Lityum Nikel Kobalt Alüminyum Oksit): 3.6V nominal gerilim ve çok yüksek enerji yoğunluğu (240–280 Wh/kg) sunar; iyi termal yönetim gerektirir.\n" +
                            "• LTO (Lityum Titanat - Li4Ti5O12 Anotlu):\n" +
                            "  Grafit yerine Titanat anot kullanılır. Nominal gerilimi 2.4V, enerji yoğunluğu düşüktür (70–90 Wh/kg) ANCAK lityum kaplaması (plating) yapmadığı için -30°C soğukta bile 5C–10C ultra hızlı şarj/deşarj olabilir ve 10.000–20.000 çevrim ömrüne sahiptir (Elektrikli otobüsler ve ağır hizmet hibritleri).\n" +
                            "• Sodyum-İyon (Na-Ion) Bataryalar:\n" +
                            "  Lityum, kobalt ve nikel içermez; bol bulunan sodyum tuzları ve sert karbon (hard carbon) kullanır. Nominal gerilimi 2.3V–3.0V, enerji yoğunluğu 120–160 Wh/kg'dır. -20°C soğukta %90 kapasite korur ve taşınırken 0.0V'a kadar tamamen deşarj edilip kısa devre edilerek sıfır yangın riskiyle nakledilebilir!\n" +
                            "• Katı Hal (Solid-State) Bataryalar:\n" +
                            "  Yanıcı sıvı elektrolit yerine katı seramik/sülfür/polimer elektrolit ve saf Lityum Metal anot kullanır; 350–500 Wh/kg enerji yoğunluğu ve yüksek güvenlik hedefler.\n" +
                            "• ZEBRA (NaNiCl2 - Sodyum Nikel Klorür) Erimiş Tuz Bataryası:\n" +
                            "  Çalışması için iç sıcaklığının 270°C – 350°C arasında tutulması gereken yüksek sıcaklıklı (termal izoleli) batarya teknolojisidir.",
                        KeyPoints = new[]
                        {
                            "Hücre Nominal Voltajları: LTO = 2.4V | Sodyum-İyon = 2.3–3.0V | LFP = 3.2V | NMC / NCA = 3.6V–3.7V | NiMH = 1.2V.",
                            "LFP uzun ömür ve güvenlik şampiyonudur; NMC/NCA yüksek menzil şampiyonudur; LTO ise soğuk hava ve 10C ultra hızlı şarj şampiyonudur."
                        },
                        TechnicalSpecs = "NMC811: 3.6V (250 Wh/kg) | LFP: 3.2V (3000+ çevrim) | LTO: 2.4V (10.000+ çevrim, 10C) | Na-Ion: 2.3-3.0V (Lityumsuz)"
                    },
                    new ChapterSection
                    {
                        Title = "23.2 Hücre Formatları (18650, 21700, 46800, Prizmatik, Kese, Blade) ve CTM / CTP / CTC Mimari",
                        Content = "• Silindirik Hücre İsimlendirme Kuralı:\n" +
                            "  - 18650: 18 mm çap × 65.0 mm boy\n" +
                            "  - 21700: 21 mm çap × 70.0 mm boy (%50 daha fazla hacim)\n" +
                            "  - 46800 (4680): 46 mm çap × 80.0 mm boy — 'Sekmesiz (Tabless)' elektrot tasarımıyla elektronların kat ettiği yolu kısaltarak iç direnci ve ısınmayı 5 kat azaltır.\n" +
                            "• Prizmatik (Prismatic) ve Kese (Pouch) Hücreler: Sert alüminyum kutulu prizmatik hücreler mekanik olarak sağlamdır; esnek alüminyum-laminat keseli (pouch) hücreler ise en hafif ve en yüksek paketleme verimine sahip olanlardır ancak şişmeye (swelling) karşı dış baskı plakası gerektirir.\n" +
                            "• Bıçak (Blade) Hücre ve Paketleme Evrimi (CTM ➔ CTP ➔ CTC/CTB):\n" +
                            "  - CTM (Cell-to-Module): Hücreler önce modüllere, modüller batarya paketine konur (Hacimsel verim ~%40).\n" +
                            "  - CTP (Cell-to-Pack / Örn: BYD LFP Blade): Yaklaşık 96 cm uzunluğundaki bıçak hücreler ara modül olmadan doğrudan batarya paketine yapısal kiriş gibi dizilir; hacim kullanımı %50+ artar ve çivi delme (Nail Penetration) testinde duman/alev çıkarmaz.\n" +
                            "  - CTC / CTB (Cell-to-Chassis / Cell-to-Body): Hücreler doğrudan araç şasisinin tabanını oluşturur; batarya üst kapağı aynı zamanda kabin tabanıdır.",
                        KeyPoints = new[]
                        {
                            "46800 hücre = 46 mm çap, 80 mm uzunluk. CTP (Cell-to-Pack) ara modülleri kaldırarak LFP bataryaların hacimsel enerji yoğunluğunu NMC seviyesine yaklaştırır."
                        },
                        TechnicalSpecs = "18650 (18×65mm) | 21700 (21×70mm) | 46800 (46×80mm Tabless) | Mimari: CTM -> CTP (Blade) -> CTC (Yapısal Batarya)"
                    },
                    new ChapterSection
                    {
                        Title = "23.3 Ragone Grafiği, C-Oranı (1C/2C/C5), UN 3480 Lojistiği (%30 SoC) ve AB Dijital Pil Pasaportu",
                        Content = "• Ragone Grafiği (Özgül Enerji vs Özgül Güç):\n" +
                            "  Yatay/dikey eksenlerde Özgül Enerji (Wh/kg - Ne kadar uzağa gider?) ile Özgül Güç (W/kg - Ne kadar hızlı ivmelenir/şarj olur?) ilişkisini gösterir: Süperkapasitörler çok yüksek güç (10.000 W/kg) ama düşük enerji (5–10 Wh/kg) sunarken; Yakıt Hücreleri yüksek enerji ama düşük güç sunar; Li-ion bataryalar ikisinin ortasında yer alır.\n" +
                            "• C-Oranı (C-Rate) Hesaplaması:\n" +
                            "  Batarya kapasitesine (Ah) göre şarj/deşarj akımının oranıdır (I = C × Ah ve Süre = 1 / C saat).\n" +
                            "  Örnek (100 Ah Batarya): 1C = 100A (1 saatte dolar/boşalır) | 2C = 200A (30 dakikada) | 0.2C (C5) = 20A (5 saatte).\n\n" +
                            "• UN 3480 / UN 3481 Tehlikeli Madde Lojistiği ve %30 SoC Kuralı:\n" +
                            "  Lityum-iyon bataryalar uluslararası taşımacılıkta (ADR / IATA / IMDG) 'Sınıf 9 (Class 9) Muhtelif Tehlikeli Maddeler' kapsamındadır (UN 3480 = Tek başına Li-ion batarya; UN 3481 = Ekipmanla birlikte/içinde Li-ion batarya).\n" +
                            "  - ICAO/IATA Havayolu Kuralı: UN 3480 lityum-iyon bataryalar kargo uçağıyla taşınırken Şarj Durumu (SoC) kesinlikle ≤ %30 olmak zorundadır!\n" +
                            "  - Hasarlı veya kusurlu bataryaların havayoluyla taşınması kesinlikle YASAKTIR; karayolunda (ADR) ise özel P908/LP904 yangın korumalı vermikülit dolgulu çelik konteynerlerde taşınır.\n\n" +
                            "• AB 2027 Dijital Pil Pasaportu (EU Battery Regulation 2023/1542):\n" +
                            "  2027'den itibaren 2 kWh üzeri tüm EV bataryalarında üzerindeki QR kod ile okunan 'Dijital Pil Pasaportu' zorunludur. Bu pasaportta bataryanın karbon ayak izi, hammadde kaynağı, geri dönüştürülmüş kobalt/lityum/nikel yüzdesi, hücre kimyası, gerçek zamanlı Sağlık Durumu (SoH), çevrim sayısı ve söküm/tamir şemaları yer alır.",
                        KeyPoints = new[]
                        {
                            "UN 3480 havayolu taşımacılığında batarya SoC değeri maksimum %30 olabilir!",
                            "100 Ah batarya için 1C = 100A (60 dk), 2C = 200A (30 dk), 3C = 300A (20 dk), C5 (0.2C) = 20A (5 saat)."
                        },
                        TechnicalSpecs = "C-Rate: I = C × Kapasite(Ah) | UN 3480/3481: ADR Sınıf 9 (Hava Kargo SoC ≤ %30) | AB 2027: QR Kodlu Dijital Pil Pasaportu (SoH)"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Şişmiş, ezilmiş, su almış veya P3302/P0AA6 iç hatası olan bir HV bataryayı standart kargo kutusuyla göndermek ağır suçtur; ADR Sınıf 9 UN 3480 'Hasarlı/Kusurlu Pil' prosedürü ve yanmaz vermikülit dolgulu metal sandık uygulanmalıdır!"
                },
                DiagnosticSummary = new[]
                {
                    "LFP bataryalı araçlarda voltaj-SoC eğrisi %20 ile %90 arasında neredeyse tamamen düz (3.25V) olduğu için BMS kalibrasyonunun kaymaması adına üreticiler haftada/ayda bir kez %100 SoC tam şarj yapılmasını önerir."
                }
            });

            // BÖLÜM 24 (2025 Kitabı: Bölüm 1, 2, 3 & 4 — V2G/AFE, Akım/Akış Sensörleri, P0A2F/P0A3F/P3302 ve Kaza Kurtarma)
            list.Add(new ChapterInfo
            {
                Number = 24,
                Title = "Bölüm 24: Çift Yönlü Şarj (V2G/AFE), Sensör Teknolojileri, Pin Testleri ve Kurtarma Kartları",
                Subtitle = "V2G/V2H Aktif Ön Uç, Hall/Şönt/Rogowski/Fluxgate Sensörler, P0A2F/P0A3F/P3302 Pin Değerleri ve İtfaiye/Çekici Protokolü",
                Category = "İleri Elektronik, UDS Teşhis ve Güvenlik",
                DiagramType = "UDS_ECER100_RESCUE",
                Overview = "Bu bölümde 2025 kitabında yer alan çift yönlü güç elektroniği (V2G/V2H Aktif Ön Uç doğrultucular), 48V MHEV P0–P4 mimarileri, ileri akım ve akış sensörleri, gerçek atölye pin-out ölçüm tabloları (P0A2F, P0A3F, P3302, P3061) ile kaza kurtarma (Rescue Sheet) ve batarya yangını müdahale protokolleri bir araya getirilmiştir.",
                SystemHowItWorks = "Modern EV'lerde geleneksel tek yönlü diyot köprülü OBC yerine IGBT/SiC MOSFET tabanlı Aktif Ön Uç (AFE - Active Front End) ve Çift Aktif Köprü (DAB) konvertörler kullanılarak hem şebekeden bataryaya (G2V) hem de bataryadan eve/şebekeye (V2H/V2G) çift yönlü enerji akışı sağlanır. Bu güç akışı Fluxgate/Hall akım sensörleri ve termal/ultrasonik soğutma akış sensörleriyle milisaniyelik hassasiyetle denetlenir.",
                Sections = new List<ChapterSection>
                {
                    new ChapterSection
                    {
                        Title = "24.1 Çift Yönlü Güç Elektroniği (V2G / V2H / V2L), AFE Doğrultucu ve P0–P4 Hibrit Topolojileri",
                        Content = "• Çift Yönlü Şarj (Bi-directional Charging — V2G, V2H, V2L):\n" +
                            "  - V2L (Vehicle-to-Load): Araçtan kamp ekipmanı, el aleti veya başka bir EV'yi beslemek için 230V AC (3.6 kW) çıkış verilmesi.\n" +
                            "  - V2H (Vehicle-to-Home): Elektrik kesintisinde veya yüksek tarifeli saatlerde aracın ev tesisatını beslemesi.\n" +
                            "  - V2G (Vehicle-to-Grid): ISO 15118-20 protokolü üzerinden aracın elektrik şebekesine geri enerji satması ve frekans dengelemesi yapması.\n" +
                            "  - Aktif Ön Uç (AFE - Active Front End) Doğrultucu: Klasik pasif diyot doğrultucular akımı yalnızca tek yönde geçirir. V2G/V2H özellikli OBC'lerde ise diyotlar yerine aktif anahtarlanan SiC MOSFET/IGBT köprüsü (AFE) kullanılır; böylece güç faktörü (PFC ≈ 0.99) düzeltilir ve DC batarya enerjisi tekrar senkron 230V/50Hz AC şebeke elektriğine dönüştürülür.\n\n" +
                            "• 48V ve Tam Hibritlerde P0 – P4 Elektrik Motoru Konumlandırma Mimarisi:\n" +
                            "  - P0: Motor aksesuar kayışı üzerinde (BSG / BAS - Kayışlı Marş Jeneratör).\n" +
                            "  - P1: Doğrudan içten yanmalı motor krank milinin üzerinde (Honda IMA, Mercedes ISG) — ayrılma kavraması yoktur.\n" +
                            "  - P2: Motor ayrılma kavraması (K0) ile şanzıman giriş mili arasında (Saf elektrikli sürüş ve yüksek rejenerasyon sağlar).\n" +
                            "  - P3: Şanzıman çıkış milinde.\n" +
                            "  - P4: Arka aksta (e-Axle) mekanik şaft olmadan elektrikli dört çeker (e-AWD) sağlar.",
                        KeyPoints = new[]
                        {
                            "V2G/V2H için pasif diyot doğrultucu yerine çift yönlü Aktif Ön Uç (AFE) doğrultucu ve ISO 15118-20 haberleşmesi şarttır.",
                            "P0 = Kayışta | P1 = Krank milinde | P2 = Kavrama ile şanzıman arasında | P3 = Şanzıman çıkışında | P4 = Arka elektrikli aksta."
                        },
                        TechnicalSpecs = "V2L/V2H/V2G: Aktif Ön Uç (AFE) + Çift Aktif Köprü (DAB) | Hibrit Konumlar: P0, P1, P2, P3, P4"
                    },
                    new ChapterSection
                    {
                        Title = "24.2 Akım Sensörleri (Hall, Şönt, Rogowski, Fluxgate) ve Akış Sensörleri (Termal, Türbin, Ultrasonik)",
                        Content = "• EV/HEV Akım Ölçüm Sensörü Teknolojileri:\n" +
                            "  1) Şönt Direnç (Shunt Resistor): Çok düşük ve sıcaklıkla değişmeyen manganin alaşımlı dirençtir (~50–100 µΩ). Üzerindeki milivolt düşümünden (V=I×R) akım doğrudan ölçülür; maliyetlidir ancak elektriksel izolasyonu yoktur (dijital izolatör çipi gerekir).\n" +
                            "  2) Hall Etkisi (Açık ve Kapalı Çevrim Hall Effect): İletkenden geçen akımın manyetik alanını demir nüve boşluğundaki Hall yarı iletkeniyle temassız (galvanik izoleli) ölçer. Kapalı çevrim (kompanzasyonlu) Hall sensörleri çok daha doğrulukludur.\n" +
                            "  3) Rogowski Bobini (Rogowski Coil): Demir çekirdeksiz (hava çekirdekli) esnek sarmal bobindir. Doyuma (saturation) uğramaz; yalnızca değişen AC akımları ve çok hızlı kısa devre darbe akımlarını (di/dt) ölçmek için idealdir (DC ölçemez).\n" +
                            "  4) Fluxgate (Manyetik Akı Kapısı) Sensörü: Çift doyurulabilir ferromanyetik çekirdek kullanır. Sıcaklık kayması (offset drift) neredeyse sıfırdır; BMS'de %0.1 hassasiyetle Coulomb sayımı (SoC hesabı) ve kaçak akım tespiti için en üst düzey sensördür.\n\n" +
                            "• Batarya ve İnvertör Soğutma Sıvısı Akış (Debi) Sensörleri:\n" +
                            "  1) Termal Kütle Akış Sensörü: Isıtılan elemanın akan sıvı tarafından soğutulma hızından debiyi ölçer (hareketli parçası yoktur).\n" +
                            "  2) Türbin Tipi Akış Sensörü: Sıvı akışıyla dönen kanatçıklı çarkın devrini Hall sensörüyle sayarak L/dk debiyi ölçer.\n" +
                            "  3) Ultrasonik Akış Sensörü: Boru dışından gönderilen ses dalgalarının akış yönü ve tersi arasındaki uçuş süresi farkından (Transit-Time) basınç kaybı yaratmadan debiyi ölçer.",
                        KeyPoints = new[]
                        {
                            "Şönt = Temaslı mV düşümü | Hall = Manyetik alan | Rogowski = Hava çekirdekli yüksek hızlı AC/darbe | Fluxgate = En hassas DC/AC BMS akım sensörü."
                        },
                        TechnicalSpecs = "Akım: Şönt (µΩ), Hall, Rogowski (AC di/dt), Fluxgate (Ultra Hassas) | Debi: Termal Kütle, Türbin, Ultrasonik"
                    },
                    new ChapterSection
                    {
                        Title = "24.3 Hassas Pin Ölçüm Değerleri (P0A2F, P0A3F, P3302, P3061) ve Kaza Kurtarma / Yangın Protokolü",
                        Content = "• Gerçek Atölye Pin-Out ve Direnç Spesifikasyonları (Kitap Bölüm 4):\n" +
                            "  1) P0A2F (Tahrik Motoru Aşırı Isınma — Sıcaklık ≥ 2 sn sınırı aşar):\n" +
                            "     - Doğrulama Sürüşü: 20 dakika sürüş + 10 kez 0–60 km/s tam gaz ivmelenme.\n" +
                            "     - Motor Sıcaklık Sensörü (NTC): Konnektör Pin 44 ve Pin 45 arası direnç sıcaklıkla ters orantılıdır (sıcaklık arttıkça direnç düşer).\n" +
                            "     - Stator İzolasyon Testi: 500V DC Megohmmetre ile 30 saniye testte ≥ 10 MΩ olmalıdır.\n" +
                            "     - Stator Faz-Faz Sargı Direnci: Araç en az 8 saat soğuduktan sonra (20°C'de) 4 telli miliohmmetre ile Faz 1-2, Faz 2-3 ve Faz 1-3 arası 14.1 mΩ – 17.9 mΩ olmalıdır! (Örn: 10 mΩ çıkarsa stator sargılarında iç kısa devre vardır, motor değişir).\n" +
                            "  2) P0A3F (Çözücü / Resolver Konum Sensörü Hatası):\n" +
                            "     - İnvertör F13 ile Motor F14 soketi arası kablo sürekliliği (≤ 1.0 Ω) ve şasiye yalıtımı (≥ 100 kΩ): F13_17 ↔ F14_6, F13_18 ↔ F14_7, F13_19 ↔ F14_5, F13_20 ↔ F14_1, F13_21 ↔ F14_8, F13_27 ↔ F14_2.\n" +
                            "     - Motor F14 Soketinde Resolver Bobin Dirençleri (20°C): Pin 1–8 arası = 20 – 35 Ω | Pin 2–5 arası = 8 – 15 Ω | Pin 6–7 arası = 20 – 35 Ω.\n" +
                            "  3) P3302 (1 No'lu Hücre Modülü Aşırı Gerilim): BMS Pin A ile Bara B arası süreklilik kontrol edilir; modül terminal voltajı 5.0V – 8.5V aralığında olmalıdır.\n" +
                            "  4) P3061 (Batarya Hücre Gerilimi Algılama Hatası): BMS içinde açık devre oluşmuştur, BMS değiştirilir (Montajda yüksek gerilim soketini asla düşük gerilim BMS portuna zorlamayın!).\n\n" +
                            "• Kaza Kurtarma Kartı (Rescue Sheet), Çekici ve Yangın Müdahalesi:\n" +
                            "  - Kurtarma Kartları (Örn: Renault Zoe / Nissan Leaf): Güneşlikte veya QR kodda bulunur; itfaiyenin hidrolik makasla KESMEMESİ gereken ultra yüksek mukavemetli çelik/Airbag tüplerini, turuncu 400V/800V kablo güzergahını, 12V akü kesme noktasını ve Servis Fişini gösterir.\n" +
                            "  - Yol Yardımı / Çekici Kuralı: EV ve HEV araçlar ASLA tahrik tekerlekleri yerde dönecek şekilde halatla çekilmez! Dönen tekerlekler sabit mıknatıslı motoru (PMSM) jeneratör gibi döndürerek invertöre yüksek Zıt-EMK (Back-EMF) basar, aşırı ısı ve yangın çıkarır. Yalnızca Kasa Üstü (Flatbed) çekici veya tekerlek kızakları (dolly) kullanılır!\n" +
                            "  - Termal Kaçış (Thermal Runaway) ve Yangın: 45°C üzerinde pil ömrü kısalır, 60°C üzerinde ekzotermik zincirleme reaksiyon (Termal Kaçış) başlayabilir. Batarya kendi oksijenini ürettiği için CO2/toz söndürücüler iç ısıyı durduramaz; bol su ile soğutma, özel EV yangın battaniyesi (örn. Bridgehill) veya su dolu konteynere daldırma uygulanır ve araç en az 24–48 saat açık alanda karantinada izlenir.",
                        KeyPoints = new[]
                        {
                            "P0A2F Stator faz-faz direnci (20°C, 8 saat soğuma sonrası): 14.1 mΩ – 17.9 mΩ (10 mΩ = kısa devre).",
                            "P0A3F Resolver F14 dirençleri: Pin 1-8 (20–35 Ω), Pin 2-5 (8–15 Ω), Pin 6-7 (20–35 Ω); şasiye yalıtım ≥ 100 kΩ.",
                            "EV/HEV araçlar yalnızca Flatbed (kasa üstü) çekiciyle taşınır; tekerleklerin yerde dönmesi Zıt-EMK (Back-EMF) üretir!"
                        },
                        TechnicalSpecs = "P0A2F Stator: 14.1-17.9 mΩ | P0A3F Resolver: 20-35Ω & 8-15Ω | P3302 Modül: 5.0-8.5V | Termal Kaçış: >60°C | Çekici: Yalnızca Flatbed"
                    },
                    new ChapterSection
                    {
                        Title = "24.4 İleri Atölye Pratiği: EDM Rulmanları, 12V Lityum Akü, TIM Macun, R744 (CO2) ve Tip-B RCD",
                        Content = "• EV Motor Rulman Erozyonu (EDM Fluting) & Şaft Keçesi: İnvertör PWM sinyali rotor milinde voltaj biriktirir; aşınan Şaft Topraklama Fırçası (Shaft Grounding Brush) değiştirilmezse akım rulmandan atlar ve 70–90 km/s hızda 'tramvay uğultusu' yapar. Ayrıca yüksek devirli rotor şaft keçesi kaçırırsa soğutma sıvısı statora/invertöre dolar (P0AA6).\n" +
                            "• 12V/16V Lityum (LiFePO4) Yardımcı Akü & Parazitik Kaçak: Dahili BMS koruma için çıkışı keserse terminalde 0.0V ölçülür; uyandırmak için ASLA kurşun-asit 'Sülfat Giderme (>15.5V)' modu kullanılmaz. Parazitik akım testinde de akü başı sökülmez; 45 dk uyku modundan sonra mini sigorta bacaklarından DC Milivolt (mV) düşümü ölçülerek akü bitiren modül tespit edilir.\n" +
                            "• Batarya Paketi İçi İşçilik (TIM, Bara & BSC Sıvı): Modül değişiminde yeni modül ≤ 10–20 mV ve ≤ 1 mΩ eşitlenmeli, Cold Plate üzerine taze TIM termal macun/ped sürülmeli, kapatmadan önce soğutma plakasına -0.7 Bar vakum testi yapılmalıdır. BSC (Low-Conductivity <5 µS/cm) sıvısı gereken araca kesinlikle normal yeşil/kırmızı antifriz eklenmez.\n" +
                            "• R744 (CO2 — 130 Bar) Isı Pompası & EVSE Tip-B RCD: R744 CO2 ısı pompaları 130 Bar süperkritik basınçta çalıştığı için standart klima manometresi bağlanamaz. Evde/işte şarj almama (P0D58) vakalarında ise binadaki Nötr–Toprak gerilimi (>2–5V AC) ve Tip-B (6 mA DC korumalı) kaçak akım rölesi kontrol edilmelidir.",
                        KeyPoints = new[]
                        {
                            "12V LiFePO4 0V uyandırmada desülfatasyon modu yasaktır; parazitik kaçak sigorta mV düşümü ile aranır.",
                            "R744 (CO2) ısı pompası 130 Bar basınçtadır; özel ekipman gerekir. BSC sıvı sistemine standart antifriz konursa P0AA6 oluşur."
                        },
                        TechnicalSpecs = "R744: 130 Bar CO2 | BSC Sıvısı: <5 µS/cm | 12V Parazitik Uyku: <30 mA (mV sigorta testi) | TIM: ≤20 mV & Vakum Testi"
                    }
                },
                CriticalWarnings = new[]
                {
                    "Sel sularına veya denize batmış bir EV/HEV aracı sudan çıkarırken turuncu HV kablolarına ve şasiye çıplak elle dokunmayın; tuzlu/kirli su elektroliz yaparak hidrojen gazı çıkışı ve gecikmeli batarya yangını (24-72 saat sonra) başlatabilir!"
                },
                DiagnosticSummary = new[]
                {
                    "P0A2F aşırı ısınma kodunda önce soğutma sıvısı akışını ve Pin 44-45 NTC sensörünü, ardından 500V Megohm (≥10 MΩ) ve 4 telli miliohmmetre (14.1–17.9 mΩ) ile stator sargılarını kontrol edin."
                }
            });
        }
    }
}
