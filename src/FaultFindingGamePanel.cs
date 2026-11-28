using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EvHevMasterApp
{
    public static class FaultFindingGameData
    {
        public static void Load(List<FaultScenario> list)
        {
            // SENARYO 1: P0AA6 KLİMA KOMPRESÖRÜ PAG YAĞI İZOLASYON KAÇAĞI
            list.Add(new FaultScenario
            {
                Id = "SCN-01",
                Title = "Vaka 1: Kırmızı Üçgen Yanan ve READY Olmayan Prius (Yüksek Gerilim Kaçağı)",
                Vehicle = "2018 Toyota Prius 1.8L Hybrid",
                Difficulty = "ZOR (Yüksek Gerilim / LOI)",
                SystemCategory = "HV Güvenlik & İklimlendirme (Bölüm 1, 8, 17)",
                CustomerComplaint = "Müşteri dün başka bir tamircide klimasına gaz bastırdığını, bugün ise aracın gösterge panelinde 'Check Hybrid System' ve Kırmızı Üçgen uyarısı çıktığını, aracın bir kez kapatıldıktan sonra bir daha kesinlikle READY moduna geçmediğini belirtiyor.",
                VisualInspectionResult = "Kaput altında sıvı seviyeleri normal. Turuncu HV kablolarında dışarıdan ezilme görünmüyor. Ancak kaput altındaki klima servis etiketinde dün genel amaçlı R-134a + PAG yağı eklendiğine dair bir not var!",
                ScanDtcResult = "• Ana DTC: P0AA6 — Hybrid Battery Voltage System Isolation Fault (Yüksek Gerilim İzolasyon Arızası)\n• Alt Bilgi Kodu (INF Sub-Code): INF 526 ve INF 614 (HV Klima Kompresörü / Aksesuar Bölgesi İzolasyon Kaçağı).",
                ScanPidResult = "• 12V Yardımcı Akü: 12.5V (Normal)\n• HV Batarya SOC: %62 (Normal)\n• İzolasyon Sensörü (Short Wave Highest Value): 0.4V (Normalde > 4.0V olmalı! Şasiye ciddi yüksek voltaj kaçağı var).\n• SMR Durumu: Güvenlik nedeniyle SMR 1, 2, 3 kilitli.",
                DmmResult = "CAT III 1000V DMM (Standart Ohmmetre kademesi - 9V pil ile):\n• 12V Akü = 12.55V\n• HV Klima Kompresörü pinleri ile şasi arası = OL (Sonsuz Ohm! Standart DMM 9V ile ölçtüğü için yüksek voltaj altındaki yalıtım kaçağını göremez!).",
                MegohmResult = "Fluke 1587 Megohmmetre (4 Adımlı HV Güç Kesme sonrası 1.000V DC Test Gerilimi ile):\n• MG1 ve MG2 Transaks Statorları ➔ Şasi: 11.2 MΩ (SAĞLAM > 1.0 MΩ)\n• HV Batarya ve Çerçeve Kablosu ➔ Şasi: > 22.2 MΩ (SAĞLAM)\n• 🚨 HV Elektrikli Klima Kompresörü (ESCC) ➔ Şasi: 0.04 MΩ (40 kΩ - KRİTİK İZOLASYON KAYBI! Normalde > 1.0 MΩ olmalı).",
                DsoResult = "DSO: CAN Bus sinyalleri (3.5V / 1.5V) normal. İzolasyon hatası nedeniyle SMR kapanmadığı için motor fazlarında sinyal yok.",
                MechanicalTestResult = "Klima hat basıncı normal ancak kompresör içinden alınan yağ numunesinde iletken PAG yağı ve nem tespit edildi.",
                TechHint = "İPUCU: P0AA6 yüksek gerilim izolasyon kaçağını standart multimetre bulamaz! Önce Tarama Cihazıyla INF alt koduna bakın, ardından 1.000V Megohmmetre testini çalıştırın.",
                RepairOptions = new[]
                {
                    "A) HV Batarya Paketini (P0A80 kapsamında) komple değiştir",
                    "B) Hibrit Transaksı (MG1 ve MG2 motorlarını) söküp değiştir ve ATF WS yağı doldur",
                    "C) İletken PAG yağı bulaşmış HV Elektrikli Klima Kompresörünü değiştir, sistemi yıkayıp yalnızca yalıtkan POE (ND-OIL 11) yağı kullan",
                    "D) 12V AGM yardımcı aküyü ve DC-DC konvertörü değiştir"
                },
                CorrectOptionIndex = 2,
                DetailedExplanation = "TEBRİKLER! HV elektrikli klima kompresörlerinde (ESCC) sargılar doğrudan yağla temas ettiği için YALNIZCA yalıtkan POE (Polyol Ester - ND-OIL 11 / SE-10Y) yağı kullanılmalıdır. Dün basılan geleneksel PAG yağı elektriği ilettiği için (%1'den az karışsa bile) 300V yüksek gerilimi araç şasisine kaçırmış ve P0AA6 (INF 614) koduyla aracı kilitlemiştir.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) Gözle Kontrol (PAG etiketi) ➔ (2) DTC & INF 614 Okuma ➔ (3) Fluke 1587 Megohmmetre ile 0.04 MΩ kaçağı doğrulama (Toplam 30 dk / -25 Puan)."
            });

            // SENARYO 2: AŞIRI YAĞ DOLUMU SONRASI ÇALIŞMAYAN PRIUS
            list.Add(new FaultScenario
            {
                Id = "SCN-02",
                Title = "Vaka 2: Hızlı Yağ Değişimi Sonrası Benzinli Motoru Çalışmayan Hibrit",
                Vehicle = "2015 Toyota Prius 1.8L (Bölüm 4 & 5)",
                Difficulty = "KOLAY - ORTA (Hibrit ICE & Bakım)",
                SystemCategory = "Hibrit Motor (ICE) & Önleyici Bakım",
                CustomerComplaint = "Müşteri aracına 20 dakika önce hızlı yağ değişim istasyonunda yağ bakım yaptırdığını, dükkandan çıkarken gösterge panelinde tüm uyarı lambalarının yandığını ve benzinli motorun (ICE) çalışmayı reddettiğini söylüyor.",
                VisualInspectionResult = "🚨 KRİTİK BULGU: Motor yağ çubuğu çekildiğinde yağ seviyesinin 'FULL' üst çizgisinin tam 4 cm üzerinde olduğu (kartere yaklaşık 1.8 litre FAZLA yağ doldurulduğu) ve emme boğazına yağ köpüğü sıçradığı görüldü!",
                ScanDtcResult = "• P3190 — Poor Engine Power (Zayıf Motor Gücü)\n• P0A0F — Engine Failed to Start (Motor Çalıştırılamadı)",
                ScanPidResult = "• MG1 Marş Devri: 620 RPM (Hedef ~1.000 RPM olmalıydı, karterde aşırı direnç var!)\n• Engine Torque (ICE Torku): Negatif / 0 Nm (Motor pozitif tork üretemiyor)\n• HV Batarya SOC: %46 (Tehlikeli derecede düşmüş, tekrar tekrar marş denemeyin!).",
                DmmResult = "• 12V AGM Akü: 12.6V (Sağlam)\n• Enjektör ve Ateşleme Bobini Beslemesi: 12.4V (Normal).",
                MegohmResult = "Megohmmetre (1000V): Tüm HV bileşenleri > 20 MΩ (Yüksek gerilim izolasyonunda hiçbir sorun yok; bu test bu arıza için gereksizdi).",
                DsoResult = "DSO: Krank (CKP) ve Eksantrik (CMP) sinyalleri mevcut ancak krank devri normalden yavaş ve düzensiz.",
                MechanicalTestResult = "Gaz kelebeği plakasında yağ birikintisi var; karterde 5.5 litre yağ mevcut (kapasite 3.9 litre).",
                TechHint = "İPUCU: Araç yağ değişiminden hemen sonra bozuldu! Pahalı elektriksel testlere girmeden önce 'Gözle ve Fiziksel Kontrol' ile motor yağ çubuğuna bakın!",
                RepairOptions = new[]
                {
                    "A) MG1 elektrik motorunu ve hibrit transaksı değiştir",
                    "B) Karterdeki fazla motor yağını boşaltarak seviyeyi normale getir, gaz kelebeği/MAF sensörünü temizle ve DTC'leri sil",
                    "C) Yüksek basınçlı yakıt pompasını ve 4 adet enjektörü değiştir",
                    "D) HV batarya paketini söküp hücre dengelemesi yap"
                },
                CorrectOptionIndex = 1,
                DetailedExplanation = "DOĞRU TEŞHİS! Kartere kapasitesinden fazla yağ doldurulduğunda krank mili yağın içine çarparak yağı köpürtür ve büyük bir hidrodinamik direnç oluşturur. MG1 motoru krank milini yeterli devirde döndüremez ve P3190/P0A0F koduyla araç arıza emniyet moduna geçer.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) Gözle Kontrol (Yağ çubuğu) ➔ (2) DTC Okuma (P3190/P0A0F) (Toplam 10 dk / -10 Puan)."
            });

            // SENARYO 3: TESLA MODEL Y AKUSTİK KÖPÜK TİTREŞİMİ
            list.Add(new FaultScenario
            {
                Id = "SCN-03",
                Title = "Vaka 3: Otoyol Hızında Direksiyonu Şiddetle Titreyen Elektrikli SUV",
                Vehicle = "2022 Tesla Model Y Long Range AWD (Bölüm 2 & 5)",
                Difficulty = "ORTA (Şasi, Lastik & NVH)",
                SystemCategory = "EV Bakımı & Şasi Sistemleri",
                CustomerComplaint = "Müşteri şehir içi düşük hızlarda hiçbir sorun olmadığını, ancak otoyola çıkıp 60–70 MPH (100–115 km/s) hıza ulaştığında direksiyon simidinde ve araç tabanında şiddetli bir titreşim başladığını, dün yapılan tekerlek balansından sonra titreşimin daha da arttığını söylüyor.",
                VisualInspectionResult = "Alt takım rot başları, salıncak burçları ve aks kafaları sağlam. Jantlarda eğrilik yok. Lastikler fabrika çıkışlı 'Akustik Ses Yalıtımlı (Noise-Reducing)' özel EV lastikleri.",
                ScanDtcResult = "Tüm modüller tarandı: 0 Arıza Kodu (Hiçbir elektronik DTC yok).",
                ScanPidResult = "Tekerlek hız sensörleri (WSS) 4 tekerlekte eşit hız okuyor; EPS direksiyon tork sensörü normal.",
                DmmResult = "12V/16V Düşük voltaj sistemi ve şasi topraklamaları normal (Bu mekanik şikayet için multimetre testi gereksizdi).",
                MegohmResult = "HV İzolasyon > 22 MΩ (Titreşim şikayeti için Megohmmetre testi gereksizdi!).",
                DsoResult = "Resolver ve stator akım dalgaları pürüzsüz (Elektriksel tork dalgalanması yok).",
                MechanicalTestResult = "🚨 BALANS VE LASTİK SÖKÜM TESTİ: Sağ ön tekerlek sadece 0.25 oz balans isterken, sol ön tekerlek 4.25 oz ağırlık istedi ve her çevirmede balans yeri değişti! Sol ön lastik janttan söküldüğünde, yol rezonansını (130-240 Hz kola şişesi sesini) emmek için lastik içine yapıştırılmış olan 'Poliüretan Akustik Sünger/Köpük (Acoustic Foam)' tabakasının kopup lastik içinde bir topak halinde toplandığı görüldü!",
                TechHint = "İPUCU: Yüksek hızda titreşim ve balans tutmama şikayetinde elektronik testlerle vakit kaybetmeyin; 'Mekanik / Özel Atölye Testi' ile tekerlek balansını ve lastik içini kontrol edin!",
                RepairOptions = new[]
                {
                    "A) Ön elektrik tahrik motorunu (Drive Unit) ve aks millerini değiştir",
                    "B) EPS elektrikli direksiyon kremayerini değiştir ve SAS kalibrasyonu yap",
                    "C) Sol ön lastiğin içinde kopup toplanmış olan akustik ses yalıtım köpüğünü çıkar ve tekerleği yeniden balansla",
                    "D) 4 adet fren diskini ve kaliperlerini değiştir"
                },
                CorrectOptionIndex = 2,
                DetailedExplanation = "MÜKEMMEL! EV araçlarda motor sesi olmadığı için 130–240 Hz lastik boşluk rezonansını bastırmak amacıyla lastik içinde akustik köpük kullanılır. Bu köpük yapışkanından ayrılıp toplandığında 4+ oz dengesizlik ve şiddetli otoyol titreşimi yaratır.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) Gözle Kontrol ➔ (2) Mekanik Balans ve Lastik İçi Kontrolü (Toplam 20 dk / -20 Puan)."
            });

            // SENARYO 4: P0A80 HV BATARYA ZAYIF BLOK VE BARA KOROZYONU
            list.Add(new FaultScenario
            {
                Id = "SCN-04",
                Title = "Vaka 4: Batarya Fanı Son Hızda Çalışan ve SOC Göstergesi Zıplayan Hibrit",
                Vehicle = "2014 Toyota Camry Hybrid 2.5L (Bölüm 10)",
                Difficulty = "ORTA - ZOR (HV Batarya & BMS)",
                SystemCategory = "Yüksek Gerilim (HV) Batarya Sistemi",
                CustomerComplaint = "Arka koltuk kenarından sürekli yüksek sesli fan uğultusu geliyor, gösterge panelindeki batarya şarj çubukları 1 dakika içinde %80 doludan %40 boşa düşüp tekrar çıkıyor ve 'Check Hybrid System' uyarısı yanıyor.",
                VisualInspectionResult = "Arka koltuk yanındaki HV batarya soğutma havası giriş filtresi toz ve tüy ile yarı yarıya tıkanmış. Batarya kapağı açıldığında bakır seri baralarda (bus bars) yeşil/beyaz renkli Potasyum Karbonat/Hidroksit (KOH) korozyonu görüldü.",
                ScanDtcResult = "• P0A80 — Replace Hybrid Battery Pack\n• P3000 (INF 123) — Battery Control System\n• P3017 — Battery Block 7 Becomes Weak (7 Numaralı Akü Bloğu Zayıf).",
                ScanPidResult = "🚨 CANLI YÜK TESTİ (Tam Gaz İvmelenme Altında):\n• Blok 1..6 ve 8..17 Voltajları: 14.8V – 15.0V (İç Dirençler: 22–28 mΩ - Sağlam)\n• 🚨 Blok 7 Voltajı: Yük altında 12.1V'a çöküyor, rejenerasyonda 17.4V'a fırlıyor! (Bloklar arası fark Delta V = 2.8V > 0.3V maksimum sınır! Blok 7 İç Direnci = 85 mΩ > 40 mΩ sınır!).",
                DmmResult = "Araç Dışı (Off-Car) Modül Testi (9.6A yük ile ΔV/I): Blok 7'yi oluşturan iki modülden birinin açık devre voltajı 6.02V (1 hücre kısa devre olmuş, sağlam modül 7.8V olmalı!), ayrıca bakır baralarda yüksek geçiş direnci var.",
                MegohmResult = "Megohmmetre (1000V): Batarya gövde izolasyonu 14.5 MΩ (Şasiye kaçak yok).",
                DsoResult = "DC-DC konvertör çıkışı 14.1V sabit.",
                MechanicalTestResult = "Batarya soğutma fanı motoru sağlam, ancak filtre tıkalı olduğu için paket aşırı ısınmış.",
                TechHint = "İPUCU: Tarama cihazıyla DTC ve Canlı Veri (PID) okuyarak Blok 1..17 voltaj farklarına (>0.3V) ve iç dirençlerine (15-40 mΩ) bakın!",
                RepairOptions = new[]
                {
                    "A) İnvertör/Konvertör ünitesini ve 12V AGM aküyü değiştir",
                    "B) Sadece arıza kodlarını silip müşteriye teslim et",
                    "C) HV bataryadaki korozyonlu bakır baraları sirkeyle temizle, Blok 7'deki arızalı (6.0V) modülü sağlam modülle değiştirip tüm paketi voltaj dengelemesine (balancing) al (veya HV paketi yenile) ve soğutma filtresini temizle",
                    "D) Benzinli motorun bujilerini ve VVT solenoidini değiştir"
                },
                CorrectOptionIndex = 2,
                DetailedExplanation = "HARİKA! Bloklar arasındaki voltaj farkı 0.3V sınırını aştığında ve iç direnç 15–40 mΩ aralığının üzerine çıktığında P0A80 oluşur. 7. bloktaki 6.0V'luk modülün 6 hücresinden biri (1.2V) ölmüştür ve bakır baralar korozyon yapmıştır.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) DTC Okuma (P0A80/P3017) ➔ (2) Canlı PID (Blok 7 voltaj çökmesi ve 85 mΩ iç direnç) ➔ (3) Gözle Kontrol (Bara korozyonu ve filtre)."
            });

            // SENARYO 5: SERVİS FİŞİ (MSD) HVIL KİLİDİ AÇIK UNUTULMASI
            list.Add(new FaultScenario
            {
                Id = "SCN-05",
                Title = "Vaka 5: Batarya Bakımı Sonrası Hiç Tepki Vermeyen ve READY Olmayan Araç",
                Vehicle = "2019 Lexus ES300h Hybrid (Bölüm 1)",
                Difficulty = "KOLAY (HV Güvenlik Kilit Döngüsü - HVIL)",
                SystemCategory = "HV Güvenlik & Interlock (HVIL)",
                CustomerComplaint = "Atölyedeki çırak teknisyen HV batarya soğutma fanını temizlemek için turuncu HV Servis Fişini (Service Plug) söküp tekrar taktı. Ancak şu anda araç READY moduna geçmiyor ve 'Check Hybrid System' uyarısı veriyor.",
                VisualInspectionResult = "🚨 GÖZLE KONTROL BULGUSU: Bagajdaki turuncu HV Servis Fişi (Service Plug / MSD) yuvasına oturtulmuş ve kolu 90° kapatılmış; ANCAK kolun son kilit hareketi olan 'Aşağı/Yana Kaydırma (Slide)' hareketi yapılmamış! HVIL güvenlik pimi açık kalmış!",
                ScanDtcResult = "• P0A0D — High Voltage System Interlock Circuit High (Yüksek Gerilim Güvenlik Kilidi Devresi Açık).",
                ScanPidResult = "• Service Plug Interlock Switch: OFF / OPEN (Açık!)\n• Inverter Cover Interlock Switch: ON / CLOSED (Kapalı - Normal)\n• SMR 1, 2, 3: OFF.",
                DmmResult = "Servis fişi üzerindeki ana HV sigortası 0.1 Ω (Sağlam), ancak sürgü tam itilmediği için küçük HVIL pinleri birleşmiyor.",
                MegohmResult = "İzolasyon testi > 22 MΩ (Gereksiz test).",
                DsoResult = "HVIL 88 Hz kare dalga sinyali servis fişinden geri dönmüyor.",
                MechanicalTestResult = "Mekanik arıza yok.",
                TechHint = "İPUCU: Bakım sonrası oluşan P0A0D kodunda ilk bakılacak yer Servis Fişinin (Service Plug) 3. kilit hareketidir! Gözle kontrol ve DTC okuması yeterlidir.",
                RepairOptions = new[]
                {
                    "A) HV Batarya Yönetim Bilgisayarını (BMS) değiştir",
                    "B) Sınıf 0 HV eldiven giyerek Servis Fişi mandalını aşağı/yana doğru 'KLİK' sesi gelene kadar sonuna kadar kaydırarak kilitle (HVIL devresini kapat) ve P0A0D kodunu sil",
                    "C) Sistem Ana Rölelerini (SMR 1, 2, 3) değiştir",
                    "D) HVIL güvenlik kablolarını kesip birbirine lehimleyerek iptal et"
                },
                CorrectOptionIndex = 1,
                DetailedExplanation = "KESİNLİKLE DOĞRU! Servis fişi takılırken yapılan 1 numaralı teknisyen hatası, kolu 90° kapattıktan sonra sürgüyü aşağı/yana kaydırarak kilitlemeyi unutmaktır. Sürgü kilitlenmezse HVIL pimi birleşmez ve araç güvenlik gereği SMR'leri kapatmaz.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) Gözle Kontrol ➔ (2) DTC Okuma (P0A0D) (Toplam 10 dk / -10 Puan)."
            });

            // SENARYO 6: CAN BUS 120 OHM KOPUK HAT ARIZASI
            list.Add(new FaultScenario
            {
                Id = "SCN-06",
                Title = "Vaka 6: Gösterge Paneli Noel Ağacı Gibi Yanan ve Çalışmayan Hibrit",
                Vehicle = "2017 Ford Fusion Hybrid (Bölüm 8)",
                Difficulty = "ORTA - ZOR (CAN Bus İletişim Ağı)",
                SystemCategory = "CAN Bus Ağı & Elektriksel Ölçüm",
                CustomerComplaint = "Araç sabah çalıştırılmak istendiğinde gösterge panelinde ABS, Hava Yastığı, Anahtar, Motor ve Hibrit uyarı lambalarının tamamı yandı, vites konumu ekranda görünmüyor ve araç çalışmıyor.",
                VisualInspectionResult = "Motor bölmesi alt karter muhafazası üzerinde kemirgen (fare) ayak izleri ve ana kablo demeti koruyucu kılıfında ısırık izi var.",
                ScanDtcResult = "• U0100 — Lost Communication With ECM/PCM 'A'\n• U0110 — Lost Communication With Drive Motor Control Module\n• U0293 — Lost Communication With Hybrid Powertrain Control Module.",
                ScanPidResult = "Tarama cihazı ABS ve Gösterge (IPC) modülüne bağlanabiliyor ancak PCM ve HV ECU ile hiç iletişim kuramıyor.",
                DmmResult = "🚨 DMM ÖLÇÜMÜ:\n• DLC Pin 16 (B+): 12.5V (Sağlam) | Pin 4 ve 5 (Şasi): 0.1 Ω (Sağlam)\n• 🚨 12V Akü Negatif Sökülüyken DLC Pin 6 (CAN-H) ve Pin 14 (CAN-L) Arası Direnç: 120.2 Ohm! (Normalde 120 Ω // 120 Ω = 60 Ohm olmalıydı! 120 Ohm çıkması ana CAN C omurga hattının bir yerden KOPTUĞUNU / AÇIK DEVRE olduğunu kanıtlar!).",
                MegohmResult = "Megohmmetre: CAN Bus 5V elektronik devresinde 1.000V Megohmmetre KULLANILMAZ (Modülleri yakar!).",
                DsoResult = "DSO (DLC Pin 6 ve 14): Sinyal genliği zayıflamış ve yansıma (ringing) bozulması var; PCM sonlandırma direnci ağdan kopmuş.",
                MechanicalTestResult = "Mekanik sorun yok.",
                TechHint = "İPUCU: U-kodlarında (İletişim kaybı) 12V aküyü söküp DMM ile OBD-II DLC Pin 6 ve Pin 14 arasındaki sonlandırma direncini ölçün (Normali 60 Ohm'dur!).",
                RepairOptions = new[]
                {
                    "A) PCM (Motor Beyni) ve HV ECU modüllerinin ikisini birden değiştir",
                    "B) Kemirgen tarafından ısırılarak koparılmış olan CAN-H / CAN-L bükümlü çift (twisted-pair) ana hat kablosunu onar, Pin 6-14 arası direncin 60 Ohm'a düştüğünü doğrula ve U-kodlarını sil",
                    "C) DLC soketine harici bir 60 Ohm direnç lehimle",
                    "D) 12V AGM aküyü değiştir"
                },
                CorrectOptionIndex = 1,
                DetailedExplanation = "TAM İSABET! Yüksek hızlı CAN C hattının iki ucunda 120 Ohm'luk iki sonlandırma direnci paralel bağlıdır ve DLC Pin 6–14 arasında 60 Ohm okunmalıdır. 120 Ohm okunması, iki uç modülden birinin (burada PCM'nin) ana hattan koptuğunu kesin olarak gösterir.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) DTC Okuma (U0100) ➔ (2) DMM ile Pin 6-14 arası 120 Ω ölçümü ➔ (3) Gözle Kontrol (Kemirgen hasarı)."
            });

            // SENARYO 7: CHEVY VOLT ÇATLAK J1772 PORTU YAĞMURLU HAVA ŞARJ KESİLMESİ
            list.Add(new FaultScenario
            {
                Id = "SCN-07",
                Title = "Vaka 7: Sadece Yağmurlu Gecelerde Şarjı Yarıda Kesen PHEV",
                Vehicle = "2016 Chevrolet Volt PHEV (Bölüm 12)",
                Difficulty = "ORTA (EV/PHEV Şarj Sistemi)",
                SystemCategory = "SAE J1772 Şarj & OBC Sistemi",
                CustomerComplaint = "Müşteri aracının güneşli ve kuru günlerde evde sorunsuz tam şarj olduğunu, ancak yağmurlu veya çok nemli gecelerde dışarıda şarja taktığında şarjın gece yarısı kendi kendine durduğunu ve sabah bataryanın boş çıktığını söylüyor.",
                VisualInspectionResult = "🚨 GÖZLE KONTROL (Büyüteç ve Işık ile): Araç üzerindeki 5 pinli SAE J1772 şarj giriş soketi (Charge Port Inlet) incelendiğinde, Proximity (Yakınlık) pini çevresindeki plastik yalıtkanda kılcal bir çatlak ve nem izi görüldü!",
                ScanDtcResult = "• P0CE0 — Hybrid/EV Battery Charger Proximity Detection Circuit Range/Performance (Yakınlık Algılama Devresi Performans Hatası).",
                ScanPidResult = "Kuru iken Proximity Voltajı = 1.5V (Fiş Takılı). Port üzerine hafif su spreyi sıkıldığında Proximity Voltajı aniden 3.2V'a (Mandal Basılı / Fiş Çekiliyor konumuna) sıçrıyor ve OBC şarjı kesiyor!",
                DmmResult = "Müşterinin J1772 şarj tabancası mandal direnci: Serbestken 150 Ω, basılıyken 480 Ω (Tabanca sağlam). Ancak araç portuna nem girdiğinde kaçak direnç oluşuyor.",
                MegohmResult = "HV İzolasyon > 20 MΩ.",
                DsoResult = "DSO: Control Pilot 1 kHz PWM sinyali normal (+6V), ancak Proximity sinyali nemle birlikte dalgalanıyor.",
                MechanicalTestResult = "Ev prizi topraklaması ve NEMA 14-50 priz sağlam.",
                TechHint = "İPUCU: Yağmurla ilişkili şarj kesilmesinde SAE J1772 şarj giriş portunu gözle inceleyin ve DTC / Canlı PID'den Proximity (Yakınlık) devresine bakın!",
                RepairOptions = new[]
                {
                    "A) Müşterinin evindeki Seviye 2 EVSE duvar şarj ünitesini değiştir",
                    "B) Araç İçi Şarj Cihazını (On-Board Charger - OBC) değiştir",
                    "C) Araç üzerindeki çatlak ve nem alan SAE J1772 şarj giriş portunu (Charge Port Inlet) yeni tip sızdırmaz port ile değiştir",
                    "D) HV batarya kontaktörlerini (SMR) değiştir"
                },
                CorrectOptionIndex = 2,
                DetailedExplanation = "DOĞRU! Kitaptaki gerçek vaka çalışmasında olduğu gibi, J1772 araç giriş soketindeki kılcal çatlaktan sızan yağmur suyu Proximity (Yakınlık) pini direncini değiştirdiği için araç şarj mandalına basıldığını sanarak şarjı güvenlik amacıyla durdurmaktadır.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) Gözle Kontrol (J1772 port çatlağı) ➔ (2) DTC (P0CE0) ➔ (3) Canlı PID."
            });

            // SENARYO 8: İNVERTÖR ELEKTRİKLİ SU POMPASI ARIZASI (P0A93)
            list.Add(new FaultScenario
            {
                Id = "SCN-08",
                Title = "Vaka 8: 15 Dakika Sürüş Sonrası Kliması Kapanan ve Güçten Düşen Hibrit",
                Vehicle = "2013 Toyota Highlander Hybrid (Bölüm 11)",
                Difficulty = "KOLAY - ORTA (İnvertör Termal Yönetim)",
                SystemCategory = "İnvertör / Konvertör Soğutma Sistemi",
                CustomerComplaint = "Araç sabah ilk çalıştığında her şey normal, ancak trafikte 15–20 dakika sürdükten sonra önce klima soğutmayı kesiyor, ardından 'Check Hybrid System' uyarısı yanıp aracın çekiş gücü ciddi şekilde düşüyor.",
                VisualInspectionResult = "🚨 GÖZLE KONTROL: Araç READY modundayken invertör soğutma sıvısı genleşme kabının kapağı açılıp içine bakıldığında sıvının HİÇ DALGALANMADIĞI (türbülans/akış olmadığı, suyun tamamen durgun olduğu) görüldü! Pompa gövdesine dokunulduğunda titreşim yok.",
                ScanDtcResult = "• P0A93 — Inverter Cooling System Performance (İnvertör Soğutma Sistemi Performansı Düşük).",
                ScanPidResult = "• Inverter IGBT Temperature: 92°C (Normalde < 65°C olmalı! Aşırı ısınma var)\n• MG1 / MG2 Inverter Temp: 88°C.",
                DmmResult = "İnvertör elektrikli su pompası 2 pinli soketinde: Pin 1 = 12.4V B+ var, Pin 2 = Şasi sağlam (0.1 Ω). Pompaya elektrik geliyor ama pompa motoru dönmüyor!",
                MegohmResult = "HV İzolasyon > 15 MΩ (Sağlam).",
                DsoResult = "Gerekli değil.",
                MechanicalTestResult = "Soğutma sıvısı seviyesi tam, hortumlarda katlanma yok.",
                TechHint = "İPUCU: İnvertör aşırı ısınmasında (P0A93) aracı READY yapıp invertör genleşme kabındaki sıvı türbülansına gözle bakın ve pompa soketinde 12V ölçün!",
                RepairOptions = new[]
                {
                    "A) Komple İnvertör/Konvertör ünitesini değiştir",
                    "B) HV Elektrikli Klima Kompresörünü değiştir",
                    "C) Arızalı 12V Elektrikli İnvertör Soğutma Suyu Pompasını değiştir ve soğutma sisteminin havasını (air bleeding) tam olarak al",
                    "D) Motor termostatını ve radyatör kapağını değiştir"
                },
                CorrectOptionIndex = 2,
                DetailedExplanation = "HARİKA! Elektrikli invertör su pompası durduğunda IGBT transistörleri 15 dakika içinde 85°C+ üzerine çıkar; sistem IGBT'lerin yanmasını önlemek için P0A93 yakar, önce klimayı kapatır, sonra gücü kısıtlar. Pompa değiştirilip havası alındığında sorun tamamen çözülür.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) Gözle Kontrol (Rezervuarda akış yok) ➔ (2) DTC Okuma (P0A93) ➔ (3) DMM ile pompa soketinde 12V doğrulama."
            });

            // SENARYO 9: VVT OCV FİLTRE SÜZGECİ TIKANIKLIĞI (P000A / P0011)
            list.Add(new FaultScenario
            {
                Id = "SCN-09",
                Title = "Vaka 9: Sarsıntılı Çalışan ve Stop Ederken Vuruntu Yapan Hibrit Motor",
                Vehicle = "2018 Hyundai Ioniq Hybrid / Prius 1.8L (Bölüm 4)",
                Difficulty = "ORTA (Hibrit ICE VVT / OCV Sistemi)",
                SystemCategory = "Hibrit Motor (ICE) Değişken Valf Zamanlaması",
                CustomerComplaint = "Müşteri aracın yakıt tüketiminin arttığını, benzinli motor devreye girip çıkarken sarsıntı yaptığını ve Check Engine lambasının yandığını belirtiyor. Yağ bakımının 18.000 mildir yapılmadığını söylüyor.",
                VisualInspectionResult = "Motor yağı çubukta koyu siyah ve kalınlaşmış durumda. OCV (Yağ Kontrol Valfi) solenoidi söküldüğünde girişindeki küçük metal tel filtre süzgecinin (mesh screen) yağ tortusu (sludge) ile %90 tıkandığı görüldü!",
                ScanDtcResult = "• P000A — 'A' Camshaft Position Slow Response (Bank 1) (Emme Eksantrik Mili Tepkisi Çok Yavaş)\n• P0011 — 'A' Camshaft Position Timing Over-Advanced.",
                ScanPidResult = "Sabit hızda seyir sırasında PCM, OCV solenoidine normal %50 (Tutma/Hold) komutu yerine sürekli %82 PWM komutu gönderiyor ancak gerçek kam açısı hedef açının 12° gerisinde kalıyor!",
                DmmResult = "OCV Solenoid Bobin Direnci: 7.3 Ohm (20°C spesifikasyonu 6.9–7.9 Ω - Bobin elektriksel olarak sağlam).",
                MegohmResult = "HV sistemiyle ilgisi yok (Gereksiz test).",
                DsoResult = "DSO: PCM'den OCV solenoidine giden PWM kare dalga sinyali temiz.",
                MechanicalTestResult = "250 RPM Kompresyon testi tüm silindirlerde 115 PSI (Mekanik motor sağlam).",
                TechHint = "İPUCU: P000A/P0011 VVT yavaş tepki kodlarında pahalı kam fazlayıcı dişlisini sökmeden önce motor yağına ve OCV filtre süzgecine bakın!",
                RepairOptions = new[]
                {
                    "A) Zamanlama zincirini ve VVT Kam Fazlayıcı (Phaser) dişlisini söküp değiştir",
                    "B) Tıkalı OCV tel filtre süzgecini ve OCV kanalını temizle, motor yağını ve filtresini fabrika spesifikasyonu 0W-16 / 0W-20 tam sentetik yağ ile değiştir",
                    "C) Hibrit transaks burulma damperini (torsion damper) değiştir",
                    "D) Eksantrik ve krank mili sensörlerini (CMP/CKP) değiştir"
                },
                CorrectOptionIndex = 1,
                DetailedExplanation = "ÇOK DOĞRU! VVT kam fazlayıcıları motor yağı basıncıyla çalışır (%50 PWM = sıfır akış/tutma). Yağ bakımı geciktiğinde OCV önündeki küçük tel filtre süzgeci tıkanır ve fazlayıcıya yağ gidemez; P000A/P0011 oluşur.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) DTC Okuma (P000A) ➔ (2) Gözle/Fiziksel Kontrol (Kirli yağ ve tıkalı OCV süzgeci) ➔ (3) Canlı PID."
            });

            // SENARYO 10: ELEKTROHİDROLİK FREN (eHB) AKÜMÜLATÖR İÇ KAÇAĞI (C1256)
            list.Add(new FaultScenario
            {
                Id = "SCN-10",
                Title = "Vaka 10: Frene Basılmadığı Halde Sürekli Pompa Sesi Gelen Hibrit",
                Vehicle = "2014 Toyota Avalon / Prius Hybrid (Bölüm 14)",
                Difficulty = "ORTA (Rejeneratif & Elektrohidrolik Fren - eHB)",
                SystemCategory = "Rejeneratif ve Elektrohidrolik Fren Sistemi",
                CustomerComplaint = "Araç park halinde READY modunda dururken bile fren pedalına hiç dokunulmadığı halde motor bölmesinden her 8–10 saniyede bir 'vızzzz-tık' diye elektrikli pompa çalışma sesi geliyor; dün akşam ABS, VSC, Fren lambaları yandı ve kabin içinde kesintisiz sesli ikaz (buzzer) ötmeye başladı.",
                VisualInspectionResult = "Fren hidrolik seviyesi normal, tekerlek kaliperlerinde veya borularda dışarıya hiçbir hidrolik sızıntısı yok.",
                ScanDtcResult = "• C1256 — Accumulator Low Pressure (Fren Basınç Akümülatörü Düşük Basınç)\n• C1391 — Abnormal Leak of Accumulator Pressure (Anormal Akümülatör İç Basınç Sızıntısı)\n• C1252 — Hydro-Booster Pump Motor ON Time Abnormally Long.",
                ScanPidResult = "🚨 CANLI PID: Fren pedalına hiç basılmazken Akümülatör Basınç Sensörü voltajı 3.4V'a (Yüksek basınç) çıkıyor, pompa durduktan sonra 8 saniye içinde kendi kendine 1.8V'a düşüyor ve pompa tekrar çalışıyor! (Aktüatör içinde selenoid/akümülatör iç sızıntısı var).",
                DmmResult = "ABS pompa motoru 12V beslemesi ve 60A sigortaları sağlam.",
                MegohmResult = "Gereksiz test.",
                DsoResult = "Fren Pedalı Konum Sensörü (BPP) çift Hall sinyalleri normal.",
                MechanicalTestResult = "Kaliperlerde veya hortumlarda dış kaçak yok.",
                TechHint = "İPUCU: Dışarıya sıvı kaçağı yokken fren pompası kendi kendine sürekli çalışıyorsa DTC (C1256/C1391) ve Canlı PID'den akümülatör basınç düşüşünü izleyin!",
                RepairOptions = new[]
                {
                    "A) 4 tekerlek fren balatasını ve disklerini değiştir",
                    "B) Fren Pedalı Konum Sensörünü (BPP) değiştir",
                    "C) İç basınç sızıntısı yapan Elektrohidrolik Fren (eHB) Aktüatörü ve Azot Basınç Akümülatörü pompa grubunu değiştir, tarama cihazıyla havasını alıp 'Linear Valve Offset' kalibrasyonu yap",
                    "D) MG2 rejeneratif fren motorunu değiştir"
                },
                CorrectOptionIndex = 2,
                DetailedExplanation = "DOĞRU! Elektrohidrolik fren (eHB) sisteminde dışarıya sızıntı olmadığı halde pompa her 10 saniyede bir çalışıyorsa, aktüatör içindeki valfler veya azot akümülatörü basıncı tutamayıp rezervuara geri kaçırıyordur (C1391 / C1256).",
                OptimalPath = "En Verimli Teşhis Yolu: (1) Gözle Kontrol (Dış kaçak yok) ➔ (2) DTC Okuma (C1256/C1391) ➔ (3) Canlı PID (Basınç voltajının hızla düşmesi)."
            });

            // SENARYO 11: SEVİYE 3 DCFC ÇALIŞIYOR AMA SEVİYE 2 AC ŞARJ ÇALIŞMIYOR (OBC ARIZASI)
            list.Add(new FaultScenario
            {
                Id = "SCN-11",
                Title = "Vaka 11: Hızlı Şarjda (DCFC) Dolan Ama Evde (AC) Hiç Şarj Olmayan EV",
                Vehicle = "2020 Nissan Leaf / Chevrolet Bolt EV (Bölüm 12 & 13)",
                Difficulty = "ORTA (OBC vs DCFC Şarj Mimarisi)",
                SystemCategory = "Araç İçi Şarj Cihazı (OBC) & EVSE",
                CustomerComplaint = "Müşteri aracının otoyoldaki Seviye 3 DC Hızlı Şarj (CCS / CHAdeMO) istasyonlarında 30 dakikada sorunsuz şarj olduğunu; ancak evindeki 240V Seviye 2 istasyonda veya 120V Seviye 1 kablosunda şarja taktığında şarjın hiç başlamadığını söylüyor.",
                VisualInspectionResult = "J1772 şarj portu pinleri temiz ve sağlam. Araç ekranında zamanlayıcı (TOU) kapalı. OBC soğutma sıvısı seviyesi tam.",
                ScanDtcResult = "• P0CF4 — Control Pilot Circuit Performance / On-Board Charger Internal Malfunction (Araç İçi Şarj Cihazı OBC Dahili Arızası).",
                ScanPidResult = "• EVSE AC Input Voltage (OBC Girişi): 241V AC (Şebeke elektriği OBC'ye kadar geliyor!)\n• Control Pilot State: +6V PWM (%50 Duty = 30A izin verildi)\n• 🚨 OBC HV DC Output Current: 0.0 Amper! (OBC 240V AC alıyor ama HV bataryaya 0A DC çıkarıyor!).",
                DmmResult = "Evdeki NEMA 14-50 prizde 240V AC ve sağlam topraklama (<0.2 Ω) mevcut; 50A devre kesici (%125 NEC kuralına uygun) açık.",
                MegohmResult = "HV İzolasyon > 20 MΩ.",
                DsoResult = "J1772 Control Pilot 1 kHz PWM el sıkışma sinyali kusursuz.",
                MechanicalTestResult = "Prizde ısınma veya balık kokusu yok.",
                TechHint = "İPUCU: Seviye 3 (DC Hızlı Şarj) hangi parçayı atlayarak doğrudan bataryaya DC basar? Seviye 1 ve 2'de AC'yi DC'ye çeviren parçayı düşünün!",
                RepairOptions = new[]
                {
                    "A) HV Batarya Paketini ve BMS modülünü değiştir",
                    "B) Müşterinin evindeki NEMA 14-50 prizi ve EVSE duvar cihazını değiştir",
                    "C) Seviye 1 ve 2'de AC elektriği HV DC'ye dönüştüren Araç İçi Şarj Cihazını (On-Board Charger - OBC) değiştir",
                    "D) 12V DC-DC konvertörü değiştir"
                },
                CorrectOptionIndex = 2,
                DetailedExplanation = "KESİNLİKLE DOĞRU! Seviye 3 (DC Hızlı Şarj) istasyonları AC->DC dönüşümünü kendi içinde yapar ve Araç İçi Şarj Cihazını (OBC) tamamen ATLAR. Bu nedenle bir araç DC hızlı şarjda şarj oluyor ama Seviye 1 ve 2 AC şarjda (240V giriş olduğu halde) şarj olmuyorsa arıza kesinlikle OBC ünitesindedir!",
                OptimalPath = "En Verimli Teşhis Yolu: (1) DTC Okuma (P0CF4) ➔ (2) Canlı PID (241V AC giriş var ama 0A DC çıkış) (Toplam 15 dk / -15 Puan)."
            });

            // SENARYO 12: RESOLVER SİNÜS BOBİNİ AÇIK DEVRE (P0A3F)
            list.Add(new FaultScenario
            {
                Id = "SCN-12",
                Title = "Vaka 12: Vitese Alındığında Titreyip Hiç Hareket Etmeyen Hibrit",
                Vehicle = "2017 Chevrolet Malibu / Toyota Camry Hybrid (Bölüm 6 & 11)",
                Difficulty = "ZOR (Tahrik Motoru & Resolver Sensörü)",
                SystemCategory = "Tahrik Motoru & Resolver Konum Sensörü",
                CustomerComplaint = "Araç yakın zamanda alt şanzıman kulağı değişimi geçirdi. İşlem sonrası araç READY oluyor ancak vites D veya R'ye alındığında tekerlekler yarım santim titreyip kilitleniyor, araç kesinlikle hareket etmiyor ve arıza lambası yakıyor.",
                VisualInspectionResult = "Şanzıman kulağı yanındaki MG2 Resolver (Motor Konum Sensörü) 6 pinli soketinin kablolarından birinin montaj sırasında sıkışarak gerildiği görüldü.",
                ScanDtcResult = "• P0A3F — Drive Motor 'A' Position Sensor Circuit (Tahrik Motoru Konum Sensörü / Resolver Devre Arızası)\n• P0A41 — Drive Motor Position Sensor Circuit Low.",
                ScanPidResult = "MG2 Devri (RPM): Araç itildiğinde bile -32.768 veya 0 RPM sabit okuyor, rotor açısı değişmiyor.",
                DmmResult = "🚨 DMM RESOLVER BOBİN DİRENCİ TESTİ:\n• Uyarma Bobini (Excitation - A): 14.2 Ω (Sağlam)\n• Kosinüs Algılama Bobini (Cos - C): 28.5 Ω (Sağlam)\n• 🚨 Sinüs Algılama Bobini (Sin - B): OL (Sonsuz Ohm — AÇIK DEVRE! Kablo kopuk!).",
                MegohmResult = "MG2 Stator sargı izolasyonu > 10 MΩ (Dikkat: 1000V Megohmmetre asla düşük voltajlı Resolver sensör pinlerine bağlanmaz!).",
                DsoResult = "🚨 DSO (2 ms/div, 500 mV/div): Kanal 1 (Kosinüs) temiz modüleli sinüs dalgası üretirken, Kanal 2 (Sinüs bobini) 0V düz çizgi (Flatline) gösteriyor!",
                MechanicalTestResult = "Park kilidi (Park Pawl) mekanik olarak serbest.",
                TechHint = "İPUCU: P0A3F Resolver kodunda DMM ile Uyarma, Sinüs ve Kosinüs bobin dirençlerini ölçün ve DSO (2 ms/div, 500 mV/div) ile 90° faz farklı iki dalgayı kontrol edin!",
                RepairOptions = new[]
                {
                    "A) İnvertör IGBT modülünü (IPM) değiştir",
                    "B) MG2 Resolver sensörünün kopan Sinüs bobini kablosunu/soketini (veya resolver statorunu) onar ve tarama cihazıyla 'Resolver Offset Calibration' yap",
                    "C) Hibrit transaksı komple değiştir",
                    "D) 3 fazlı turuncu U, V, W güç kablolarını değiştir"
                },
                CorrectOptionIndex = 1,
                DetailedExplanation = "USTA İŞİ TEŞHİS! 3 fazlı senkron motorun dönebilmesi için invertörün rotor mıknatıs açısını Resolver üzerinden bilmesi şarttır. Resolver'ın 3 bobininden (Uyarma, Sinüs, Kosinüs) Sinüs bobini hattı koptuğu için IGBT ateşleme sırası yapılamamaktadır.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) Gözle Kontrol (Sıkışmış resolver kablosu) ➔ (2) DTC (P0A3F) ➔ (3) DMM veya DSO ile Sinüs bobini açık devresini doğrulama."
            });

            // SENARYO 13 (2025 Kitabı Bölüm 4): P0A2F ÇEKİŞ MOTORU AŞIRI ISINMA VE STATOR 10 mΩ KISA DEVRE
            list.Add(new FaultScenario
            {
                Id = "SCN-13",
                Title = "Vaka 13: 20 Dakika Sürüş Sonrası 'Motor Aşırı Isındı' (P0A2F) Veren EV",
                Vehicle = "2024 Elektrikli / Hibrit Araç — P0A2F Stator Miliohm Teşhisi (Bölüm 24)",
                Difficulty = "ZOR (Stator Sargı Miliohm 14.1–17.9 mΩ vs İzolasyon)",
                SystemCategory = "Tahrik Motoru & Termal Yönetim",
                CustomerComplaint = "Müşteri aracıyla yaklaşık 20 dakika sürdükten ve otoyolda birkaç kez tam gaz hızlandıktan sonra ekranda 'Tahrik Motoru Aşırı Isındı - Güç Azaltıldı' (Kaplumbağa) uyarısı çıktığını belirtiyor.",
                VisualInspectionResult = "İnvertör/motor soğutma sıvısı seviyesi tam, elektrikli su pompası çalışıyor ve radyatör petekleri temiz.",
                ScanDtcResult = "• P0A2F — Drive Motor 'A' Over Temperature (Tahrik Motoru Aşırı Sıcaklık — Sıcaklık ≥ 2 saniye boyunca limiti aştı).",
                ScanPidResult = "• Soğutma Sıvısı Akış Sensörü Debisi: 14.5 L/dk (Normal)\n• Motor NTC Sıcaklığı (Pin 44-45): 20 dk sürüş ve 10×(0-60 km/s) ivmelenmede 148°C'ye fırlıyor!",
                DmmResult = "• Motor Sıcaklık Sensörü (Pin 44 - Pin 45 NTC): 20°C'de direnç spesifikasyona tam uygun (Sıcaklık arttıkça direnç düzgün düşüyor - Sensör sağlam!).",
                MegohmResult = "• 500V DC Megohmmetre (30 saniye test): Faz U, V, W ➔ Motor Gövdesi = 18.5 MΩ (≥ 10 MΩ sınırının üzerinde — Gövdeye kaçak YOK!).",
                DsoResult = "İnvertör 3 faz PWM akım dalgasında Faz-1 ile Faz-3 arasında dengesiz yüksek akım çekişi görülüyor.",
                MechanicalTestResult = "🚨 4 TELLİ KELVİN MİLİOHMMETRE TESTİ (Araç 8 saat 20°C'de soğuduktan sonra):\n• Faz 1 – Faz 2 Sargı Direnci: 16.0 mΩ (Normal: 14.1 – 17.9 mΩ)\n• Faz 2 – Faz 3 Sargı Direnci: 16.1 mΩ (Normal: 14.1 – 17.9 mΩ)\n• 🚨 Faz 1 – Faz 3 Sargı Direnci: 10.0 mΩ! (< 14.1 mΩ sınırının altında — Sargı spiralleri arasında KISMİ İÇ KISA DEVRE var!).",
                TechHint = "İPUCU: P0A2F aşırı ısınma kodunda soğutma ve Pin 44-45 NTC sensörü sağlamsa, motor 8 saat (20°C) soğuduktan sonra 4 telli Miliohmmetre ile stator faz-faz dirençlerini (14.1–17.9 mΩ) ölçün!",
                RepairOptions = new[]
                {
                    "A) Elektrikli soğutma su pompasını ve radyatörü değiştir",
                    "B) Pin 44-45 Motor Sıcaklık Sensörünü (NTC) değiştir",
                    "C) Stator Faz 1-3 sargısında iç kısa devre (10.0 mΩ < 14.1 mΩ) bulunan çekiş motorunu değiştir ve 20 dk sürüş + 10 kez 0-60 km/s ivmelenme testiyle doğrula",
                    "D) 12V yardımcı aküyü ve DC-DC konvertörü değiştir"
                },
                CorrectOptionIndex = 2,
                DetailedExplanation = "MÜKEMMEL TEŞHİS! 2025 kitabı Bölüm 4'teki P0A2F prosedürüne göre, 500V Megohm testi (≥10 MΩ) sadece gövdeye kaçağı gösterir; sargının kendi içindeki spiraller arası kısa devreyi ise yalnızca 8 saat soğuma (20°C) sonrası yapılan 4 telli Miliohmmetre testi yakalar (Normal: 14.1–17.9 mΩ; ölçülen 10.0 mΩ kısa devredir).",
                OptimalPath = "En Verimli Teşhis Yolu: (1) DTC (P0A2F) ➔ (2) DMM (Pin 44-45 NTC sağlam) ➔ (3) Özel Atölye Testi / 4 Telli Miliohmmetre (Faz 1-3 = 10.0 mΩ iç kısa devre)."
            });

            // SENARYO 14 (2025 Kitabı Bölüm 4): P3302 & P3061 VE 2.0 kPa HAVA SIZDIRMAZLIK TESTİ
            list.Add(new FaultScenario
            {
                Id = "SCN-14",
                Title = "Vaka 14: Şarjı Kesen Batarya (P3302) ve Modül Değişimi Sonrası 2.0 kPa Testi",
                Vehicle = "2023 Tam Elektrikli Araç (BEV) — Batarya Paketi & BMS (Bölüm 22 & 24)",
                Difficulty = "ZOR (P3302 Modül 5.0-8.5V Testi & 2.0 kPa Sızdırmazlık)",
                SystemCategory = "HV Batarya Paketi, BMS ve Hava Sızdırmazlık",
                CustomerComplaint = "Araç şarja takıldıktan 10 dakika sonra şarjı aniden kesiyor, batarya soğutma fanı en yüksek devirde çalışmaya başlıyor ve gösterge panelinde HV Sistem Arızası yanıyor.",
                VisualInspectionResult = "Batarya kasasında dış darbe yok. 4 adımlı HV güç kesme sonrası batarya üst kapağı açıldı.",
                ScanDtcResult = "• P3302 — Cell Module 1 Overvoltage (1 No'lu Hücre Modülü Aşırı Gerilim Hatası).",
                ScanPidResult = "• UDS SID 0x22 Hücre Modülü Voltajları: Modül 2..24 = 7.65V (Normal: 5.0V–8.5V) | 🚨 Modül 1 = 9.15V (> 8.5V üst sınırını aşmış!).",
                DmmResult = "🚨 CAT III DMM TESTİ:\n• BMS Pin A ile Modül 1 Barası B arası süreklilik: 0.2 Ω (Algılama kablosu sağlam).\n• Modül 1 Kutup Terminalleri Gerilimi: 9.15V DC! (Kitap spesifikasyonu: 5.0V – 8.5V aralığında olmalı -> 1 No'lu modül bozuk!).",
                MegohmResult = "Batarya izolasyon direnci ≥ 20 MΩ (Sağlam).",
                DsoResult = "CAN haberleşmesi normal.",
                MechanicalTestResult = "🔧 BATARYA KAPATMA VE HAVA SIZDIRMAZLIK TESTİ PROSEDÜRÜ:\nModül değişimi sonrası kapak kapatıldığında servis soketi yuvasından özel adaptörle 2.0 kPa (0.0204 kg/cm²) hava basılıp (PTC ve havalandırma deliği kırışıksız vinil bantla kapatılarak) 60 saniye basınç tutma testi yapılmalıdır!",
                TechHint = "İPUCU: P3302 kodunda BMS Pin A - Bara B sürekliliğini ve Modül 1 voltajını (5.0V–8.5V) ölçün; onarım sonunda ise 2.0 kPa (0.0204 kg/cm²) hava sızdırmazlık testini unutmayın!",
                RepairOptions = new[]
                {
                    "A) BMS modülünü değiştir ve yüksek gerilim fişini düşük gerilim portuna tak",
                    "B) Gerilimi 5.0V–8.5V sınırını aşan (9.15V) 1 No'lu Hücre Modülünü değiştir; kapağı kapattıktan sonra PTC ve havalandırma deliğini vinil bantla kapatıp servis soketinden 2.0 kPa (0.0204 kg/cm²) hava basarak 60 saniye sızdırmazlık testi yap (sonra bantları sök)",
                    "C) Batarya içine atölye kompresörüyle 8 Bar (800 kPa) hava bas",
                    "D) Araç İçi Şarj Cihazını (OBC) değiştir"
                },
                CorrectOptionIndex = 1,
                DetailedExplanation = "HARİKA! 2025 kitabı Bölüm 4'e göre P3302 kodunda Pin A - Bara B sürekliliği sağlamsa ve modül voltajı 5.0V–8.5V dışındaysa 1 No'lu hücre modülü değiştirilir. Batarya kapağı kapatıldıktan sonra su girmesini önlemek için PTC ve vent deliği vinil bantla kapatılıp servis soketinden 2.0 kPa (0.0204 kg/cm²) hava verilerek 1 dakika sıfır basınç kaybı doğrulanır.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) DTC (P3302) ➔ (2) Canlı PID / UDS 0x22 ➔ (3) DMM (Pin A-Bara B sağlam, Modül 1 = 9.15V > 8.5V)."
            });

            // SENARYO 15 (2025 Kitabı Bölüm 2 & 3): ECE-R100 EŞPOTANSİYEL BAĞLAMA (> 0.1 OHM) VE EMI PARAZİTİ
            list.Add(new FaultScenario
            {
                Id = "SCN-15",
                Title = "Vaka 15: Kaporta Boyası Sonrası Tam Gazda P0A3F / U0100 Veren Araç (ECE-R100 < 0.1 Ω)",
                Vehicle = "2023 Hibrit / Elektrikli Araç — ECE-R100 Eşpotansiyel Testi (Bölüm 22)",
                Difficulty = "ORTA (4 Telli Kelvin Miliohmmetre < 0.1 Ω Eşpotansiyel Bağlama)",
                SystemCategory = "ECE-R100 Güvenlik & EMI Ekranlama",
                CustomerComplaint = "Araç ön şasi kolu onarımı ve boyası için kaporta atölyesine girdi; invertör sökülüp tekrar takıldı. O günden beri sürücü ne zaman tam gaz (yüksek akım) yapsa araç tekleme yapıyor ve P0A3F / U0100 arıza kodları kaydediyor.",
                VisualInspectionResult = "İnvertör şasi topraklama kablosunun bağlandığı şasi saplamasının yeni kalın boyayla kaplandığı görülüyor.",
                ScanDtcResult = "• P0A3F — Drive Motor Position Sensor Circuit (Aralıklı)\n• U0100 — Lost Communication With ECM/PCM (Yalnızca yüksek yükte).",
                ScanPidResult = "Rölantide tüm veriler normal; ancak HV akımı 150 Amperi geçtiği anda resolver devri anlık saçmalıyor.",
                DmmResult = "F13-F14 Resolver kablo sürekliliği (0.3 Ω) ve F14 bobin dirençleri (Pin 1-8: 28 Ω, Pin 2-5: 11 Ω, Pin 6-7: 28 Ω) tamamen SAĞLAM. (Not: 2 telli standart DMM şasi direncini doğru ölçemez!).",
                MegohmResult = "HV turuncu kablo izolasyonu ≥ 20 MΩ (Sağlam).",
                DsoResult = "DSO: Tam gaz anında IGBT anahtarlama gürültüsünün (EMI) doğrudan Resolver ve CAN hattına bindiği görülüyor (360° kalkan topraklaması görev yapmıyor!).",
                MechanicalTestResult = "🚨 4 TELLİ KELVİN MİLİOHMMETRE (5V / 200 mA) ECE-R100 EŞPOTANSİYEL BAĞLAMA TESTİ:\n• Motor Gövdesi ↔ Şasi: 18 mΩ (0.018 Ω < 0.1 Ω — Sağlam)\n• Batarya Kasası ↔ Şasi: 22 mΩ (0.022 Ω < 0.1 Ω — Sağlam)\n• 🚨 İnvertör Metal Gövdesi ↔ Araç Şasisi: 4.85 Ω (4.850 mΩ)! (ECE-R100 Sınırı: < 0.1 Ω / 100 mΩ olmalıydı! Boya yüzünden gövde şasiye bağlanmamış!).",
                TechHint = "İPUCU: Kaporta/boya işlemi sonrası hem güvenlik hem de EMI ekranlaması için 4 telli Kelvin Miliohmmetre (5V/200mA) ile HV gövde-şasi Eşpotansiyel Bağlama direncini (< 0.1 Ω) ölçün!",
                RepairOptions = new[]
                {
                    "A) İnvertörü ve çekiş motorunu komple değiştir",
                    "B) İnvertör eşpotansiyel şasi bağlantı noktasındaki boyayı temizleyip metalik parlaklığa getir, cıvatayı torkla ve 4 telli Kelvin miliohmmetre ile direncin < 0.1 Ω (100 mΩ) altına (örn. 18 mΩ) indiğini doğrula",
                    "C) Resolver sensörünü ve CAN Bus modüllerini değiştir",
                    "D) 1000V Megohmmetre ile CAN hattına voltaj ver"
                },
                CorrectOptionIndex = 1,
                DetailedExplanation = "TAM İSABET! ECE-R100 regülasyonuna göre tüm HV bileşen gövdeleri araç şasisine < 0.1 Ω (100 mΩ) dirençle bağlanmalıdır. Bu bağlantı hem dokunma gerilimini önler hem de yüksek frekanslı IGBT elektromanyetik gürültüsünü (EMI) şasiye akıtır.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) Gözle Kontrol (Boyalı şasi saplaması) ➔ (2) Özel Atölye Testi / 4 Telli Miliohmmetre ile Eşpotansiyel Bağlama ölçümü (4.85 Ω > 0.1 Ω)."
            });

            // SENARYO 16 (2025 Kitabı Bölüm 2 & 3): PİROTEKNİK SİGORTA (PYRO-FUSE) VE UDS 0x31 ÇARPIŞMA KİLİDİ
            list.Add(new FaultScenario
            {
                Id = "SCN-16",
                Title = "Vaka 16: Hafif Tampon Çarpması Sonrası HV Voltajı 0V Kalan EV (Pyro-Fuse & UDS)",
                Vehicle = "2024 Tam Elektrikli Araç (BEV) — BDU & UDS Teşhisi (Bölüm 21 & 22)",
                Difficulty = "ORTA (BDU Piroteknik Sigorta & UDS SID 0x22 / 0x31)",
                SystemCategory = "Akü Bağlantı Kesme Ünitesi (BDU) & Piroteknik Sigorta",
                CustomerComplaint = "Araç otoparkta düşük hızda beton mantara çarptı. Ön tamponda sadece küçük bir ezik var, hava yastıkları bile açılmadı; ancak çarpma anında araç kapandı ve bir daha kesinlikle READY olmadı.",
                VisualInspectionResult = "Turuncu HV kablolarında, batarya kasasında veya invertörde hiçbir fiziksel ezilme yok. 12V AGM akü 12.7V sağlam.",
                ScanDtcResult = "• P0A0A — High Voltage System Interlock / Crash Shut-Down Activated (Çarpışma Sonrası HV Kesme Aktif)\n• B1500 — Battery Disconnect Unit (BDU) Pyrotechnic Safety Switch Deployed (Piroteknik Sigorta Ateşlendi).",
                ScanPidResult = "• UDS SID 0x22 (ReadDataByIdentifier): Batarya İç Hücre Toplam Gerilimi = 396.0 V DC (Hücreler dolu!)\n• 🚨 BDU Çıkışı / İnvertör Girişi Gerilimi = 0.0 V DC (ECE-R100 gereği enerji ≤ 0.2 Joule altına indirilmiş!).",
                DmmResult = "4 adımlı güç kesme sonrası BDU içindeki Piroteknik Sigorta (Pyro-Fuse) uçları arasında süreklilik ölçüldü: OL (Sonsuz Ohm — Barut kapsülü ateşlenerek bakır barayı fiziksel olarak kesmiş!).",
                MegohmResult = "Tüm araç HV izolasyon testi ≥ 22 MΩ (Yalıtım tamamen sağlam, kazada kablo ezilmemiş).",
                DsoResult = "Gereksiz test.",
                MechanicalTestResult = "Batarya kasası sızdırmazlığı ve mekanik bağlantı ayakları sağlam.",
                TechHint = "İPUCU: ECE-R100 gereği çarpışma algılandığında BDU içindeki Piroteknik Sigorta (Pyro-Fuse) bakır barayı 1-2 ms'de patlatarak keser! DTC ve UDS SID 0x22 verilerine bakın.",
                RepairOptions = new[]
                {
                    "A) Patlayan Piroteknik Sigortayı kalın bakır kabloyla köprüleyip lehimle",
                    "B) Komple 400V HV Batarya paketini değiştir",
                    "C) Megohmmetre ile araçta kısa devre olmadığını doğruladıktan sonra BDU içindeki ateşlenmiş Piroteknik Sigortayı (Pyro-Fuse) yenisiyle değiştir, UDS SID 0x10 (Extended Session) + SID 0x27 (Security) + SID 0x31 (RoutineControl) ile BMS çarpışma kilidini aç ve SID 0x14 ile DTC'leri sil",
                    "D) 12V aküyü söküp 10 dakika bekle (kendi kendine düzelir)"
                },
                CorrectOptionIndex = 2,
                DetailedExplanation = "USTA İŞİ! Piroteknik sigorta (Pyro-Fuse) çarpışma anında bakır barayı fiziksel olarak kopararak ECE-R100 gereği 5–60 sn içinde bara enerjisini ≤ 0.2 Joule'e düşürür. Patladıktan sonra kendi kendine düzelmez ve asla köprülenemez; yenisi takılır ve UDS SID 0x31 ile çarpışma kilidi sıfırlanır.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) DTC Okuma (P0A0A/B1500) ➔ (2) Canlı PID / UDS 0x22 (İç voltaj 396V, çıkış 0V) ➔ (3) Megohmmetre ile aracın güvenli olduğunu doğrulama."
            });

            // SENARYO 17: BSC DÜŞÜK İLETKENLİKLİ SOĞUTMA SIVISI YERİNE NORMAL ANTİFRİZ + SGW KİLİDİ
            list.Add(new FaultScenario
            {
                Id = "SCN-17",
                Title = "Vaka 17: Soğutma Bakımı Sonrası P0AA6 Veren ve Arıza Kodu Silinemeyen 800V EV (BSC + SGW)",
                Vehicle = "Hyundai Ioniq 5 (800V e-GMP) — Termal & İletişim (Bölüm 21 & 23)",
                Difficulty = "ZOR (Dielektrik Soğutma Sıvısı & SGW Kilidi)",
                SystemCategory = "Batarya Termal Yönetimi & SGW Güvenli Ağ Geçidi",
                CustomerComplaint = "Radyatör hortumu değişen 800V aracın soğutma sıvısı dışarıdaki bir serviste tamamlandı. 5 gün sonra araç P0AA6 (İzolasyon Arızası) uyarısı verdi ve servisteki genel tarama cihazı arızayı kesinlikle silemedi!",
                VisualInspectionResult = "Kaput altında batarya soğutma genleşme kabının üzerinde 'USE ONLY BSC-1/2 LOW CONDUCTIVITY COOLANT (BLUE)' etiketi var; ancak kabın içindeki sıvının sıradan parlak yeşil organik antifrize döndüğü görülüyor!",
                ScanDtcResult = "• P0AA6 — Hybrid/EV Battery Voltage System Isolation Fault (İzolasyon Kaçağı)\n• Tarama cihazından silme komutu gönderildiğinde ECU Yanıtı: NRC 0x33 SecurityAccessDenied (SGW Güvenlik Duvarı Aktif!).",
                ScanPidResult = "• İzolasyon Direnci (IMD PID) = 320 kΩ (0.32 MΩ < Kritik Sınır)\n• SGW Oturumu = Locked (Kilitli — Yetkili OEM Token Gerekli).",
                DmmResult = "Soğutma kabından alınan örnek Dijital İletkenlik Ölçer ile ölçüldü: 2.850 µS/cm! (Orijinal Mavi BSC sıvısı < 5 µS/cm olmalıydı — 500 kat fazla iletken!).",
                MegohmResult = "Batarya çıkış kabloları sökülüp batarya içi 1000V DC Megohmmetre ile test edildi: 0.45 MΩ (Batarya soğutma plakasında elektroliz/iletken sıvı köprüsü oluşmuş).",
                DsoResult = "Gereksiz test.",
                MechanicalTestResult = "Soğutma sıvısı refraktometresi normal antifriz yoğunluğunu doğruladı.",
                TechHint = "İPUCU: Hem gözle kontroldeki genleşme kabı sıvı rengi/iletkenliği hem de DTC ekranındaki NRC 0x33 yanıtı sorunun iki aşamasını birden söylüyor!",
                RepairOptions = new[]
                {
                    "A) Batarya paketini komple çöpe atıp yenisini tak",
                    "B) Soğutma devresini saf deiyonize su ile 3 kez yıkayıp (<5 µS/cm olana dek) vakum altında orijinal Mavi BSC Düşük İletkenlikli sıvıyla doldur, Megohm (>10 MΩ) doğrula ve SGW/SFD yetki oturumunu (Token) açarak DTC'yi sil",
                    "C) Sadece SGW modülünü söküp at",
                    "D) Genleşme kabına biraz daha çeşme suyu ekle"
                },
                CorrectOptionIndex = 1,
                DetailedExplanation = "MÜKEMMEL TEŞHİS! BSC soğutma sıvısı kullanan 800V bataryalarda standart antifriz (>2.500 µS/cm) yüksek voltaj sızıntısı (P0AA6) oluşturur. Ayrıca 2020+ araçlarda onarım sonrası P0AA6'yı silmek için SGW güvenlik kilidinin OEM/AutoAuth tokenı ile açılması gerekir.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) Gözle Kontrol (Yanlış yeşil antifriz + BSC etiketi) ➔ (2) DTC/SGW Okuma ➔ (3) İletkenlik & Megohmmetre Doğrulama."
            });

            // SENARYO 18: 2 GÜNDE 12V LİTYUM AKÜYÜ BİTİREN PARAZİTİK UYKU AKIMI KAÇAĞI
            list.Add(new FaultScenario
            {
                Id = "SCN-18",
                Title = "Vaka 18: 2 Günde 12V Aküsü Biten EV'de Kutup Başı Sökülmeden Parazitik Kaçak Bulma",
                Vehicle = "2024 Tam Elektrikli Crossover (12V LiFePO4 & CAN Uyku)",
                Difficulty = "İLERİ (Sigorta mV Düşümü & CAN Uyku Analizi)",
                SystemCategory = "12V/16V Lityum Yardımcı Akü & CAN Uyku Yönetimi",
                CustomerComplaint = "Müşteri 2 ayda 2 sıfır 12V akü değiştirdi; buna rağmen araç 48 saat park edince tüm elektrik gidiyor ve akü 0.0V ölçülüyor. Önceki servis akü kutup başını söküp ampermetre bağlamış ve 'bir sorun yok' demiş.",
                VisualInspectionResult = "Arka sağ çamurluktaki elektrikli şarj portu kapağının kauçuk contası yırtık ve soket mandalı çevresinde nem izi var. Akü 12V Lityum (LiFePO4 — dahili BMS kesmiş).",
                ScanDtcResult = "• U0146 — Lost Communication With Gateway (Akü 0V'a düşünce tüm modüllerde düşük voltaj kodları kayıtlı)\n• B1842 — Charge Port Door Ajar Switch Implausible (Bekleyen Kayıt).",
                ScanPidResult = "• Araç Lityum uyumlu 14.0V kaynakla uyandırıldıktan sonra canlı veride 'Charge Port Lid Status' park halinde iken kendi kendine 'Closed ↔ Open' gidip geliyor!",
                DmmResult = "Akü kutup başı SÖKÜLMEDEN kapılar kilitlenip 45 dk uyku modunda beklendi:\n• Ana eksi (-) kabloda DC Akım Pensi = 240 mA (Normal sınır: <30 mA!)\n• Sigorta kutusunda 10A Charge Port Modülü Mini Sigortası üzerinde = 1.85 mV voltaj düşümü (~220 mA kaçak bu sigortadan geçiyor!).",
                MegohmResult = "HV sistem tamamen sağlıklı (> 150 MΩ); sorun HV sisteminde değil, 12V uyku akımında.",
                DsoResult = "CAN-Bus uykuya geçtikten 4 dakika sonra 'Charge Port Switch' hatası yüzünden tekrar aktif veri paketleri (3.5V/1.5V) başlıyor!",
                MechanicalTestResult = "Termal kamera ile sigorta kutusundan sonra şarj portu kilit/algılama modülü incelendi: Çevre sıcaklığı 21°C iken modül 34°C sıcak (uyumuyor!).",
                TechHint = "İPUCU: Kutup başını sökmek modülleri yeniden başlatıp gerçeği gizler! 45 dk uyku + Sigorta mV düşümü ve DSO/PID kayıtlarına bakın.",
                RepairOptions = new[]
                {
                    "A) 12V Lityum aküyü söküp yerine standart sulu kurşun-asit akü tak ve sülfat giderme modunda şarj et",
                    "B) 12V Lityum aküyü yalnızca Lityum-uyumlu 14V güç kaynağıyla uyandır, nem alan arızalı Şarj Portu Kapağı Switch/Modülünü değiştir ve 45 dk uyku sonrası sigorta mV düşümü / DC pens ile çekişin <30 mA olduğunu doğrula",
                    "C) Müşteriye her gece 12V akü kutup başını sökmesini söyle",
                    "D) HV batarya soğutma pompasını değiştir"
                },
                CorrectOptionIndex = 1,
                DetailedExplanation = "KUSURSUZ ATÖLYE ÇÖZÜMÜ! EV'lerde kutup başını söküp ampermetre takmak CAN ağını uyandırıp teknisyeni yanıltır. 45 dk uyku sonrası dokunmadan sigorta mV düşümü ölçülerek uyku bozan şarj kapağı modülü yakalanır; ayrıca 12V LiFePO4 akü asla yüksek voltajlı kurşun-asit cihazıyla şarj edilmez.",
                OptimalPath = "En Verimli Teşhis Yolu: (1) Gözle Kontrol (Nemli şarj kapağı) ➔ (2) 45 Dk Uyku + DMM Sigorta mV Düşümü (1.85 mV = 220 mA) ➔ (3) PID ile 'Open/Closed' tetiklemeyi teyit etme."
            });
        }
    }

    // KULLANICI DOSTU SANAL ARIZA BULMA OYUNU (ATÖLYE TEŞHİS SİMÜLATÖRÜ) EKRANI
    public class FaultFindingGameControl : Panel
    {
        private int _currentIndex = 0;
        private int _casePoints = 100;
        private int _elapsedMinutes = 0;
        private int _careerScore = 0;
        private int _solvedCount = 0;
        private bool _caseSolved = false;
        private HashSet<int> _usedTools = new HashSet<int>();
        private HashSet<string> _completedScenarioIds = new HashSet<string>();
        private Random _rng = new Random();

        // UI Bileşenleri
        private ComboBox _cmbScenario;
        private Label _lblCasePoints;
        private Label _lblTimeSpent;
        private Label _lblCareerStats;
        private Label _lblRankBadge;

        private Label _lblVehicleInfo;
        private Label _lblComplaintText;

        private Button[] _toolButtons = new Button[8];
        private string[] _toolBaseLabels = new[]
        {
            "👀 1. Gözle ve Fiziksel Kontrol Yap   [-5 Puan | +5 Dk]",
            "📟 2. Tarama Cihazı: DTC & Alt Kod (INF) Oku   [-5 Puan | +5 Dk]",
            "📊 3. Tarama Cihazı: Canlı Veri (PID) İncele   [-10 Puan | +10 Dk]",
            "⚡ 4. CAT III 1000V Multimetre (DMM) Ölçümü   [-10 Puan | +10 Dk]",
            "🛡️ 5. Fluke 1587 Megohmmetre (1000V İzolasyon)   [-15 Puan | +15 Dk]",
            "📈 6. Osiloskop (DSO) Sinyal & Dalga Analizi   [-15 Puan | +15 Dk]",
            "🔧 7. Mekanik / Özel Atölye Testi Uygula   [-15 Puan | +15 Dk]",
            "💡 8. Usta Teknisyen İpucu Al (Hint)   [-10 Puan]"
        };
        private int[] _toolPointCosts = new[] { 5, 5, 10, 10, 15, 15, 15, 10 };
        private int[] _toolTimeCosts = new[] { 5, 5, 10, 10, 15, 15, 15, 0 };

        private Label _lblActiveToolHeader;
        private RichTextBox _rtbActiveToolOutput;
        private RichTextBox _rtbEvidenceLog;

        private RadioButton[] _radOptions = new RadioButton[4];
        private Button _btnSubmitRepair;
        private Label _lblFinalBanner;

        public FaultFindingGameControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = AppTheme.BgCanvas;
            BuildGameUi();
            LoadScenario(0);
        }

        private void BuildGameUi()
        {
            // 1. ÜST SKOR VE SENARYO SEÇİM PANELİ
            CardPanel topDashboard = new CardPanel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                Padding = new Padding(12, 8, 12, 8)
            };

            Panel leftTop = new Panel { Dock = DockStyle.Left, Width = 520, BackColor = AppTheme.BgSurface };
            Label lblSelect = new Label
            {
                Text = "Arıza Vakası Seçin:",
                ForeColor = AppTheme.AccentText,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Location = new Point(2, 2),
                AutoSize = true
            };

            _cmbScenario = new ComboBox
            {
                Location = new Point(2, 23),
                Width = 345,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            AppTheme.StyleComboBox(_cmbScenario);
            foreach (var s in AppDatabase.Scenarios)
                _cmbScenario.Items.Add(s.Title);
            _cmbScenario.SelectedIndex = 0;
            _cmbScenario.SelectedIndexChanged += (s, e) => LoadScenario(_cmbScenario.SelectedIndex);

            Button btnRandom = new Button
            {
                Text = "🎲 Rastgele Vaka",
                Location = new Point(355, 20),
                Size = new Size(148, 30),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btnRandom, ButtonVariant.Primary);
            btnRandom.Click += (s, e) =>
            {
                int next = _rng.Next(AppDatabase.Scenarios.Count);
                if (next == _currentIndex && AppDatabase.Scenarios.Count > 1)
                    next = (next + 1) % AppDatabase.Scenarios.Count;
                _cmbScenario.SelectedIndex = next;
            };
            leftTop.Controls.AddRange(new Control[] { lblSelect, _cmbScenario, btnRandom });

            FlowLayoutPanel statsFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = AppTheme.BgSurface,
                Padding = new Padding(6, 12, 0, 0)
            };

            _lblCasePoints = CreateStatBadge(statsFlow, "🎯 Vaka: 100", AppTheme.SuccessSoft, AppTheme.SuccessText);
            _lblTimeSpent = CreateStatBadge(statsFlow, "⏱️ Süre: 0 Dk", AppTheme.AccentSoft, AppTheme.AccentText);
            _lblCareerStats = CreateStatBadge(statsFlow, string.Format("🏆 Skor: 0 (0/{0})", AppDatabase.Scenarios.Count), AppTheme.WarningSoft, AppTheme.WarningText);
            _lblRankBadge = CreateStatBadge(statsFlow, "🎖️ Çırak Teknisyen", AppTheme.BgSubtle, AppTheme.TextPrimary);

            topDashboard.Controls.Add(statsFlow);
            topDashboard.Controls.Add(leftTop);

            // 2. ANA GÖVDE
            TableLayoutPanel mainSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = AppTheme.BgCanvas
            };
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43f));
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57f));

            // SOL SÜTUN
            CardPanel leftCol = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                Padding = new Padding(14),
                Margin = new Padding(0, 0, 6, 0)
            };

            Panel complaintBox = new Panel
            {
                Dock = DockStyle.Top,
                Height = 148,
                BackColor = AppTheme.WarningSoft,
                Padding = new Padding(12)
            };
            complaintBox.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Warning, 1f))
                    e.Graphics.DrawRectangle(p, 0, 0, complaintBox.Width - 1, complaintBox.Height - 1);
            };
            _lblVehicleInfo = new Label
            {
                Text = "Araç Bilgisi",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = AppTheme.AccentText,
                Dock = DockStyle.Top,
                Height = 22
            };
            Label lblCompHeader = new Label
            {
                Text = "📋 İŞ EMRİ VE MÜŞTERİ ŞİKAYETİ:",
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = AppTheme.WarningText,
                Dock = DockStyle.Top,
                Height = 22
            };
            _lblComplaintText = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9.3f, FontStyle.Regular),
                ForeColor = AppTheme.TextPrimary,
                Dock = DockStyle.Fill
            };
            complaintBox.Controls.Add(_lblComplaintText);
            complaintBox.Controls.Add(lblCompHeader);
            complaintBox.Controls.Add(_lblVehicleInfo);

            Label lblToolsHeader = new Label
            {
                Text = "🧰 ADIM 1: TEŞHİS ARACI SEÇİN (Gereksiz testler puan/zaman harcar)",
                Font = new Font("Segoe UI", 8.6f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                Location = new Point(14, 170),
                AutoSize = true
            };

            Panel toolsContainer = new Panel
            {
                Location = new Point(14, 196),
                Size = new Size(460, 420),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.BgSurface
            };

            for (int i = 0; i < 8; i++)
            {
                int toolIdx = i;
                Button btn = new Button
                {
                    Text = "  " + _toolBaseLabels[i],
                    Location = new Point(0, i * 44),
                    Size = new Size(460, 38),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 8.9f, FontStyle.Bold)
                };
                AppTheme.StyleButton(btn, ButtonVariant.Secondary);
                btn.Click += (s, e) => OnUseDiagnosticTool(toolIdx);
                _toolButtons[i] = btn;
                toolsContainer.Controls.Add(btn);
            }

            leftCol.Controls.Add(toolsContainer);
            leftCol.Controls.Add(lblToolsHeader);
            leftCol.Controls.Add(complaintBox);

            // SAĞ SÜTUN
            TableLayoutPanel rightCol = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(6, 0, 0, 0),
                BackColor = AppTheme.BgCanvas
            };
            rightCol.RowStyles.Add(new RowStyle(SizeType.Percent, 53f));
            rightCol.RowStyles.Add(new RowStyle(SizeType.Percent, 47f));

            // SAĞ ÜST: CİHAZ ÖLÇÜM EKRANI VE KANIT GÜNLÜĞÜ
            CardPanel screenCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = AppTheme.Accent,
                Padding = new Padding(12),
                Margin = new Padding(0, 0, 0, 5)
            };
            _lblActiveToolHeader = new Label
            {
                Text = "🖥️ ATÖLYE TEST CİHAZI EKRANI & KANIT DEFTERİ",
                Font = new Font("Segoe UI", 9.3f, FontStyle.Bold),
                ForeColor = AppTheme.Accent,
                Dock = DockStyle.Top,
                Height = 24
            };

            SplitContainer screenSplit = AppTheme.CreateCleanSplit(Orientation.Horizontal, 125, 8);
            screenSplit.BackColor = AppTheme.BgSurface;

            _rtbActiveToolOutput = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.InstrumentBg,
                ForeColor = AppTheme.InstrumentText,
                Font = new Font("Consolas", 10f, FontStyle.Bold),
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                Text = "[CİHAZ HAZIR]: Sol taraftaki 8 teşhis aracından birine tıklayarak ölçüm yapın..."
            };

            _rtbEvidenceLog = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSubtle,
                ForeColor = AppTheme.TextBody,
                Font = new Font("Segoe UI", 9.3f),
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            screenSplit.Panel1.Controls.Add(_rtbActiveToolOutput);
            screenSplit.Panel2.Controls.Add(_rtbEvidenceLog);

            screenCard.Controls.Add(screenSplit);
            screenCard.Controls.Add(_lblActiveToolHeader);

            // SAĞ ALT: KÖK NEDEN VE ONARIM SEÇİMİ
            CardPanel repairCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = AppTheme.Success,
                Padding = new Padding(12),
                Margin = new Padding(0, 5, 0, 0)
            };
            Label lblRepairTitle = new Label
            {
                Text = "🛠️ ADIM 2: KÖK NEDENİ VE ONARIMI SEÇİN (Tahmini değişim -25 Puan düşürür)",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = AppTheme.SuccessText,
                Dock = DockStyle.Top,
                Height = 24
            };

            Panel optionsPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4), BackColor = AppTheme.BgSurface };
            for (int i = 0; i < 4; i++)
            {
                RadioButton rb = new RadioButton
                {
                    Text = "Seçenek " + (i + 1),
                    Location = new Point(6, 4 + i * 36),
                    Size = new Size(700, 32),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    ForeColor = AppTheme.TextPrimary,
                    Font = new Font("Segoe UI", 9.1f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                _radOptions[i] = rb;
                optionsPanel.Controls.Add(rb);
            }
            _radOptions[0].Checked = true;

            _btnSubmitRepair = new Button
            {
                Text = "✅ SEÇİLEN ONARIMI UYGULA VE TEST ET",
                Location = new Point(6, 154),
                Size = new Size(315, 38),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };
            AppTheme.StyleButton(_btnSubmitRepair, ButtonVariant.Success);
            _btnSubmitRepair.Click += OnSubmitRepair;

            _lblFinalBanner = new Label
            {
                Text = "Kanıtları topladıktan sonra doğru onarımı seçip onaylayın.",
                Location = new Point(330, 154),
                Size = new Size(375, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.BgSubtle,
                ForeColor = AppTheme.TextSecondary,
                Font = new Font("Segoe UI", 8.7f, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter
            };

            optionsPanel.Controls.Add(_btnSubmitRepair);
            optionsPanel.Controls.Add(_lblFinalBanner);

            repairCard.Controls.Add(optionsPanel);
            repairCard.Controls.Add(lblRepairTitle);

            rightCol.Controls.Add(screenCard, 0, 0);
            rightCol.Controls.Add(repairCard, 0, 1);

            mainSplit.Controls.Add(leftCol, 0, 0);
            mainSplit.Controls.Add(rightCol, 1, 0);

            this.Controls.Add(mainSplit);
            this.Controls.Add(topDashboard);
        }

        private Label CreateStatBadge(Panel parent, string text, Color bg, Color fg)
        {
            Label lbl = new Label
            {
                Text = text,
                AutoSize = true,
                BackColor = bg,
                ForeColor = fg,
                Font = new Font("Segoe UI", 8.6f, FontStyle.Bold),
                Padding = new Padding(9, 6, 9, 6),
                Margin = new Padding(4, 2, 4, 2)
            };
            parent.Controls.Add(lbl);
            return lbl;
        }

        private void LoadScenario(int index)
        {
            if (index < 0 || index >= AppDatabase.Scenarios.Count) return;
            _currentIndex = index;
            FaultScenario s = AppDatabase.Scenarios[index];

            _casePoints = 100;
            _elapsedMinutes = 0;
            _caseSolved = false;
            _usedTools.Clear();

            _lblVehicleInfo.Text = string.Format("🚗 Araç: {0}   •   {1}   •   Zorluk: {2}", s.Vehicle, s.SystemCategory, s.Difficulty);
            _lblComplaintText.Text = s.CustomerComplaint;

            for (int i = 0; i < 8; i++)
            {
                _toolButtons[i].Text = "  " + _toolBaseLabels[i];
                AppTheme.StyleButton(_toolButtons[i], ButtonVariant.Secondary);
            }

            for (int i = 0; i < 4; i++)
            {
                _radOptions[i].Text = s.RepairOptions[i];
                _radOptions[i].ForeColor = AppTheme.TextPrimary;
            }
            _radOptions[0].Checked = true;

            _rtbActiveToolOutput.ForeColor = AppTheme.InstrumentText;
            _rtbActiveToolOutput.Text = string.Format("[YENİ İŞ EMRİ AÇILDI — {0}]\nSoldaki teşhis araçlarından uygun olanları seçerek arızanın kök nedenini araştırın!", s.Vehicle);

            _rtbEvidenceLog.Clear();
            _rtbEvidenceLog.SelectionFont = new Font("Segoe UI", 9.2f, FontStyle.Bold);
            _rtbEvidenceLog.SelectionColor = AppTheme.TextSecondary;
            _rtbEvidenceLog.AppendText("📋 TEŞHİS KANIT DEFTERİ (Yapılan Testler Buraya Kaydedilir)\n────────────────────────────────────────────────────────────\n");

            _lblFinalBanner.BackColor = AppTheme.BgSubtle;
            _lblFinalBanner.ForeColor = AppTheme.TextSecondary;
            _lblFinalBanner.Text = "Kanıtları topladıktan sonra doğru onarımı seçip onaylayın.";

            UpdateTopBadges();
        }

        private void OnUseDiagnosticTool(int toolIdx)
        {
            FaultScenario s = AppDatabase.Scenarios[_currentIndex];
            string toolName = _toolBaseLabels[toolIdx].Split('[')[0].Trim();
            string result = "";

            if (toolIdx == 0) result = s.VisualInspectionResult;
            else if (toolIdx == 1) result = s.ScanDtcResult;
            else if (toolIdx == 2) result = s.ScanPidResult;
            else if (toolIdx == 3) result = s.DmmResult;
            else if (toolIdx == 4) result = s.MegohmResult;
            else if (toolIdx == 5) result = s.DsoResult;
            else if (toolIdx == 6) result = s.MechanicalTestResult;
            else result = s.TechHint;

            if (!_usedTools.Contains(toolIdx) && !_caseSolved)
            {
                _usedTools.Add(toolIdx);
                _casePoints = Math.Max(10, _casePoints - _toolPointCosts[toolIdx]);
                _elapsedMinutes += _toolTimeCosts[toolIdx];
                _toolButtons[toolIdx].BackColor = AppTheme.AccentSoft;
                _toolButtons[toolIdx].ForeColor = AppTheme.AccentText;
                _toolButtons[toolIdx].FlatAppearance.BorderColor = AppTheme.Accent;
                _toolButtons[toolIdx].Text = "  ✔ " + _toolBaseLabels[toolIdx];

                _rtbEvidenceLog.SelectionFont = new Font("Segoe UI", 9.2f, FontStyle.Bold);
                _rtbEvidenceLog.SelectionColor = AppTheme.Accent;
                _rtbEvidenceLog.AppendText("▶ " + toolName + ":\n");

                _rtbEvidenceLog.SelectionFont = new Font("Segoe UI", 9.2f, FontStyle.Regular);
                _rtbEvidenceLog.SelectionColor = AppTheme.TextBody;
                _rtbEvidenceLog.AppendText(result + "\n\n");
                _rtbEvidenceLog.ScrollToCaret();
            }

            _rtbActiveToolOutput.ForeColor = result.Contains("🚨") ? Color.FromArgb(253, 224, 71) : AppTheme.InstrumentText;
            _rtbActiveToolOutput.Text = "[" + toolName.ToUpperInvariant() + " SONUCU]:\n" + result;

            UpdateTopBadges();
        }

        private void OnSubmitRepair(object sender, EventArgs e)
        {
            FaultScenario s = AppDatabase.Scenarios[_currentIndex];
            int chosen = 0;
            for (int i = 0; i < 4; i++)
            {
                if (_radOptions[i].Checked) { chosen = i; break; }
            }

            if (chosen == s.CorrectOptionIndex)
            {
                _radOptions[chosen].ForeColor = AppTheme.SuccessText;
                if (!_caseSolved)
                {
                    _caseSolved = true;
                    int earned = _casePoints + 30;
                    if (!_completedScenarioIds.Contains(s.Id))
                    {
                        _completedScenarioIds.Add(s.Id);
                        _solvedCount++;
                        _careerScore += earned;
                    }
                    _lblFinalBanner.BackColor = AppTheme.SuccessSoft;
                    _lblFinalBanner.ForeColor = AppTheme.SuccessText;
                    _lblFinalBanner.Text = string.Format("🎉 DOĞRU ONARIM! +{0} Puan ({1} Dk)", earned, _elapsedMinutes);
                }

                _rtbActiveToolOutput.ForeColor = AppTheme.InstrumentText;
                _rtbActiveToolOutput.Text = "✅ 3C ONARIM DOĞRULAMASI VE KİTAP AÇIKLAMASI:\n" +
                    s.DetailedExplanation + "\n\n📌 " + s.OptimalPath;
            }
            else
            {
                _radOptions[chosen].ForeColor = AppTheme.DangerText;
                if (!_caseSolved)
                {
                    _casePoints = Math.Max(5, _casePoints - 25);
                    _elapsedMinutes += 45;
                }
                _lblFinalBanner.BackColor = AppTheme.DangerSoft;
                _lblFinalBanner.ForeColor = AppTheme.DangerText;
                _lblFinalBanner.Text = "❌ YANLIŞ SEÇİM! (-25 Puan | +45 Dk)";

                _rtbActiveToolOutput.ForeColor = Color.FromArgb(252, 165, 165);
                _rtbActiveToolOutput.Text = "❌ YANLIŞ ONARIM SEÇİMİ!\nSağlam bir parçayı deneme-yanılma yoluyla değiştirdiniz ve arıza devam ediyor! Lütfen soldaki teşhis araçlarıyla kanıtları tekrar inceleyin.";
            }

            UpdateTopBadges();
        }

        private void UpdateTopBadges()
        {
            _lblCasePoints.Text = string.Format("🎯 Vaka: {0}", _casePoints);
            _lblTimeSpent.Text = string.Format("⏱️ Süre: {0} Dk", _elapsedMinutes);
            _lblCareerStats.Text = string.Format("🏆 Skor: {0} ({1}/{2})", _careerScore, _solvedCount, AppDatabase.Scenarios.Count);

            string rank = "Çırak Teknisyen";
            if (_solvedCount >= 10) rank = "👑 ASE L3 Master";
            else if (_solvedCount >= 6) rank = "⚡ Kıdemli HV Uzmanı";
            else if (_solvedCount >= 3) rank = "🔧 Teşhis Teknisyeni";
            _lblRankBadge.Text = "🎖️ " + rank;
        }
    }
}
