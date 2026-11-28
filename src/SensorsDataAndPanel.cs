using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace EvHevMasterApp
{
    public static class SensorsData
    {
        public static void Load(List<SensorInfo> list)
        {
            list.Clear();

            // ==================== KATEGORİ 1: YÜKSEK GERİLİM (HV) BATARYA VE BMS SENSÖRLERİ ====================
            list.Add(new SensorInfo
            {
                Id = "SNS-01",
                Name = "Hücre / Blok Gerilimi Algılama Hatları (BMS Gerilim Sensörü)",
                EnglishName = "Cell / Module Voltage Sense Lines & ASIC Multiplexer",
                SystemCategory = "1. HV Batarya & BMS Sensörleri",
                VehicleZone = "4. Taban Altı / Arka Aks (HV Batarya Paketi)",
                ExactLocation = "HV batarya paketi içindeki her bir seri hücre/blok barasının (Busbar) ucundaki halka terminallerden çıkıp BMS alt kartına (CMU/CSC) giren ince turuncu/siyah algılama telleri (Örn: Bara B -> BMS Fişi Pin A).",
                SensorType = "Yüksek Empedanslı Diferansiyel Gerilim Bölücü & 16-Bit ADC (BMS ASIC)",
                PinoutAndWiring = "Her hücre grubu için 1 adet Sense teli (Örn: V0, V1, V2 ... V96) -> BMS CMU Soketi (Pin A1..A24). İç koruma sigortası: 100 mA mikro hat sigortası veya 1 kΩ akım sınırlama direnci.",
                WhatItDoes = "Seri bağlı 96 ila 192 hücrenin veya 14-28 modül bloğunun her birinin anlık gerilimini ±1 mV hassasiyetle ölçer. Şarj kesme (4.20V) ve deşarj kesme (2.80V) sınırlarını korur, pasif/aktif hücre dengelemeyi (Cell Balancing) yönetir ve iç direnç (R = dV/dI) hesabına veri sağlar.",
                HowItWorks = "Hücre kutuplarına lehimli veya cıvatalı nikel/bakır şeritler, hücre voltajını BMS üzerindeki çoklayıcı (Multiplexer) anahtarlara taşır. BMS ASIC çipi saniyede 10-100 kez tüm hücreleri tarar ve izole SPI (isoSPI) veya papatya-zinciri (Daisy-Chain) hattı üzerinden ana BMU'ya gönderir.",
                NormalSpecs = "• NMC / NCA Li-Ion Hücre: 3.00 V – 4.20 V (Nominal 3.65 V - 3.70 V)\n• LFP (LiFePO4) Hücre: 2.50 V – 3.65 V (Nominal 3.20 V)\n• NiMH Blok (2x6 hücre = 12 hücre): 14.4 V – 16.8 V\n• Maksimum Hücreler Arası Sapma (Delta V): < 0.03 V (30 mV) Li-Ion, < 0.30 V NiMH\n• Sense Hattı Direnci (Bara B - BMS Pin A): < 1.0 Ω",
                FailureSymptoms = "Sense teli koparsa veya baradaki somun oksitlenirse BMS o hücreyi 0.00 V görür, komşu hücreyi ise ~7.4 V (iki katı) okur. Araç anında 'Hybrid/EV System Fault' verir, READY modunu kapatır ve şarjı reddeder.",
                RelatedDtcs = new[] { "P0A80", "P0AFA", "P3061", "P3011-P3024" },
                HowToTest = "1. Tarama cihazında 'Cell/Block Voltage 1..N' canlı verisini açın; 0.00V olan bir hücre ve hemen yanında normalin 2 katı (~7.4V) okunan komşu hücre varsa %100 sense hattı kopuktur.\n2. MSD (Servis Fişi) sökülüp 0V doğrulandıktan sonra hücre barası (B) ile BMS soketi ilgili pini (A) arasında multimetre Ohm kademesiyle süreklilik ölçün (< 1.0 Ω olmalı).",
                MapX = 0.45f,
                MapY = 0.38f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-02",
                Name = "HV Batarya Modülü Sıcaklık Sensörleri (NTC Termistörler)",
                EnglishName = "HV Battery Module Temperature Sensors (NTC Thermistors)",
                SystemCategory = "1. HV Batarya & BMS Sensörleri",
                VehicleZone = "4. Taban Altı / Arka Aks (HV Batarya Paketi)",
                ExactLocation = "HV batarya modüllerinin alt veya üst yüzeylerine termal ped/klips ile bastırılmış halde (hava/sıvı giriş, orta ve çıkış bölgelerinde paket başına 4 ila 16 adet).",
                SensorType = "NTC (Negative Temperature Coefficient - Negatif Sıcaklık Katsayılı) Yarı İletken Termistör",
                PinoutAndWiring = "2 Pinli Soket: Pin 1 = 5.0 V Referans (BMS içinden Pull-Up dirençli), Pin 2 = Sensör Sinyal Dönüşü / Şasi (SGND).",
                WhatItDoes = "Batarya hücrelerinin sıcaklığını sürekli izleyerek soğutma fanını veya sıvı soğutma chiller valfini devreye sokar, aşırı sıcakta (>45°C) veya aşırı soğukta (<0°C) şarj/deşarj akımını (CCL/DCL) sınırlar ve termal kaçışı (Thermal Runaway) erken tespit eder.",
                HowItWorks = "Sıcaklık arttıkça NTC sensörün iç direnci eksponansiyel olarak düşer. BMS içindeki 5V gerilim bölücü devreden okunan voltaj azaldıkça BMS sıcaklığın yükseldiğini hesaplar.",
                NormalSpecs = "• 0°C'de Direnç: ~27 kΩ – 32 kΩ (~3.8 V)\n• 20°C'de Direnç: ~12.0 kΩ – 12.5 kΩ (~2.7 V)\n• 25°C'de Direnç: ~10.0 kΩ (~2.5 V)\n• 40°C'de Direnç: ~5.3 kΩ (~1.6 V)\n• 60°C'de Direnç: ~2.4 kΩ (~0.9 V)\n• Sensörler arası maksimum fark: < 5°C",
                FailureSymptoms = "Sensör soketi çıkarsa (açık devre = sonsuz direnç) BMS sıcaklığı -40°C okur; kısa devre olursa +120°C okur. Batarya soğutma fanı/pompası sürekli tam devirde çalışır, güç sınırlandırma (Kaplumbağa modu) aktif olur.",
                RelatedDtcs = new[] { "P0A9C", "P0A9D", "P0A9E", "P0A81" },
                HowToTest = "1. Araç 6-8 saat bekledikten sonra (Soak Test) tüm batarya sıcaklık sensörlerini ortam sıcaklığıyla karşılaştırın (fark ±2°C içinde olmalı).\n2. Soketi ayırıp DMM ile 25°C'de ~10 kΩ direnç ölçün; ısıtıldığında direncin düştüğünü doğrulayın.",
                MapX = 0.52f,
                MapY = 0.44f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-03",
                Name = "HV Batarya Akım Sensörü (Hall Etkisi & Manganin Şönt)",
                EnglishName = "HV Battery Pack Current Sensor (Hall-Effect & Precision Shunt)",
                SystemCategory = "1. HV Batarya & BMS Sensörleri",
                VehicleZone = "4. Taban Altı / Arka Aks (HV Batarya Paketi)",
                ExactLocation = "HV batarya paketinin içindeki BDU (Batarya Bağlantı Kutusu) içerisinde, negatif (-) ana yüksek gerilim barasının (Main Busbar) doğrudan üzerinde.",
                SensorType = "Açık/Kapalı Çevrim Hall-Effect Manyetik Sensör + 50-100 Mikro-Ohm (µΩ) Manganin Şönt",
                PinoutAndWiring = "4 Pinli Soket: Pin 1 = +5.0 V Besleme (VC), Pin 2 = Sinyal 1 (Düşük Akım / Hassas Kanal), Pin 3 = Sinyal 2 (Yüksek Akım Kanalı ±500A), Pin 4 = Sensör Şasisi (E2).",
                WhatItDoes = "Bataryadan çekilen (deşarj +A) ve bataryaya basılan (şarj/rejenerasyon -A) akımı milisaniye bazında ölçer. BMS bu akımın zamana göre integralini alarak (Coulomb Counting) Şarj Durumunu (%SoC) hesaplar ve aşırı akımda kontaktörleri açtırır.",
                HowItWorks = "HV barasından geçen DC akım, barayı çevreleyen ferrit nüve içinde akımla orantılı bir manyetik alan (B) oluşturur. Nüve hava aralığındaki Hall kristali bu manyetik alanı 0.5 V – 4.5 V arası doğrusal gerilime çevirir. 0 Amperde tam 2.50 V çıkış verir.",
                NormalSpecs = "• 0 A (Akım Yokken / Kontak Açık): 2.50 V ± 0.03 V\n• Maksimum Deşarj (+300 A): ~4.20 V – 4.50 V\n• Maksimum Rejeneratif Şarj (-200 A): ~0.80 V – 1.20 V\n• Besleme Gerilimi (Pin 1 - Pin 4): 4.90 V – 5.10 V",
                FailureSymptoms = "Sıfır noktası kayması (Zero-Offset Drift: akım yokken +5A veya -8A okuma) nedeniyle %SoC hesabı şaşar, batarya beklenmedik şekilde biter veya aşırı şarj olur. Tam arızada kontaktörler kapanmaz.",
                RelatedDtcs = new[] { "P0A94", "P0AC0", "P0AC1", "P0AC2" },
                HowToTest = "1. Araç READY modunda fakat vites N konumunda ve klima kapalıyken tarama cihazından 'HV Battery Current' PID değerini okuyun (0.0 A ± 0.5 A olmalı).\n2. Sensör sinyal pininden (Pin 2) şasiye DMM ile 2.50 V DC ölçün. Pensampermetre (DC Clamp) ile okunan gerçek akımla PID değerini karşılaştırın.",
                MapX = 0.60f,
                MapY = 0.36f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-04",
                Name = "HV Batarya Fluxgate & Rogowski Bobini Akım Sensörü",
                EnglishName = "Fluxgate & Rogowski Coil High-Speed Current Sensor (Pyro-Fuse Trigger)",
                SystemCategory = "1. HV Batarya & BMS Sensörleri",
                VehicleZone = "4. Taban Altı / Arka Aks (HV Batarya Paketi)",
                ExactLocation = "800V/400V modern BEV araçlarda BDU (Battery Disconnect Unit) içinde, Pyro-Fuse (Piroteknik Sigorta) barasının hemen yanında.",
                SensorType = "Manyetik Doyumlu Fluxgate Çekirdek + Hava Çekirdekli Rogowski di/dt Bobini",
                PinoutAndWiring = "5 Pinli Dijital/CAN veya LIN Soketi: Pin 1 = +12V/5V Besleme, Pin 2 = GND, Pin 3 = CAN-H, Pin 4 = CAN-L, Pin 5 = Pyro-Fuse Hızlı Tetikleme Çıkışı (Hardwired Overcurrent Trigger).",
                WhatItDoes = "Standart Hall sensörlerinden 50 kat daha düşük sıfır kayması (±5 mA) ile hassas SoC takibi yapar; Rogowski bobini ise kısa devre anında akım artış hızını (di/dt > 1000 A/µs) 1 milisaniyede algılayıp Pyro-Fuse'u patlatarak yangını önler.",
                HowItWorks = "Fluxgate sensör, yüksek geçirgenlikli manyetik çekirdeği yüksek frekanslı AC akımla sürekli doyuma (saturation) sürer; dış DC akım bu simetriyi bozar ve geri besleme sargısı bu farkı sıfırlayarak mA hassasiyetinde ölçüm yapar. Rogowski bobini ise demir çekirdeksiz olduğundan doyuma girmeden 10.000 A kısa devre darbesini ölçer.",
                NormalSpecs = "• Ölçüm Çözünürlüğü (Fluxgate): ±5 mA – ±10 mA\n• Kısa Devre Algılama Tepki Süresi (Rogowski): < 0.5 ms – 1.5 ms\n• CAN Mesaj Periyodu: 1 ms – 10 ms",
                FailureSymptoms = "Sensör haberleşmesi kesilirse veya iç öz-test (Self-Test) hatası oluşursa BMS güvenlik nedeniyle ön-şarjı başlatmaz, araç READY olmaz.",
                RelatedDtcs = new[] { "P0AC0", "P0AC4", "U0111" },
                HowToTest = "1. Tarama cihazında BMS canlı verilerinde 'High Precision Pack Current' değerini inceleyin.\n2. Sensörün 5V/12V beslemesini ve CAN-H / CAN-L (60 Ω) iletişim hattını osiloskopla kontrol edin.",
                MapX = 0.64f,
                MapY = 0.42f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-05",
                Name = "Yüksek Gerilim İzolasyon İzleme Sensörü / Devresi (IMD / LOI)",
                EnglishName = "HV Insulation Monitoring Device (IMD) / Loss of Isolation Sensor",
                SystemCategory = "1. HV Batarya & BMS Sensörleri",
                VehicleZone = "4. Taban Altı / Arka Aks (HV Batarya Paketi)",
                ExactLocation = "HV Batarya Yönetim Ünitesi (BMU) anakartı üzerinde entegre devre olarak veya BDU içinde HV+ ve HV- baraları ile 12V araç şasisi (GND) arasına bağlı bağımsız modül.",
                SensorType = "AC Kare Dalga Enjeksiyonlu Kapasitif Kuplaj / Aktif Köprü İzolasyon Sensörü",
                PinoutAndWiring = "Giriş 1 = HV+ Barası (yüksek empedanslı megaohm direnç dizisi üzerinden), Giriş 2 = HV- Barası, Referans = 12V Araç Şasisi (Kasa Toprağı).",
                WhatItDoes = "Turuncu yüksek gerilim kabloları, kompresör, ısıtıcı, motor ve batarya ile araç metal gövdesi arasındaki yalıtım direncini (R_iso) araç çalışırken dahi saniye saniye ölçer. ECE-R100 standardına göre yalıtım 500 Ω/V altına düşerse sürücüyü uyarır ve tehlikeli kaçakta HV kontaktörlerini açar.",
                HowItWorks = "BMS üzerindeki osilatör, bilerek düşük frekanslı (1 Hz – 10 Hz) ve düşük genlikli bir AC kare dalga sinyalini bir kuplaj kapasitörü ve algılama direnci üzerinden HV hattına enjekte eder. Eğer HV hattından şasiye bir kaçak (örn. klima kompresöründe nem) varsa sinyal şasi üzerinden tamamlanır ve gerilim genliği düşer.",
                NormalSpecs = "• Sağlıklı Araç İzolasyon Direnci: > 10 MΩ – 500 MΩ\n• ECE-R100 Minimum Güvenlik Sınırı: ≥ 500 Ω/V (400V sistemde ≥ 200 kΩ, 800V sistemde ≥ 400 kΩ)\n• Sarı Uyarı Eşiği: < 500 kΩ\n• Kırmızı Kesme (Interlock) Eşiği: < 100 kΩ",
                FailureSymptoms = "Gösterge panelinde 'Check Hybrid/EV System' ve kırmızı yüksek gerilim kaçak ikazı yanar; P0AA6 veya P0A0F/B2799 kaydedilir. Aracın kontak kapatıldıktan sonra tekrar READY moduna geçmesi engellenir.",
                RelatedDtcs = new[] { "P0AA6", "P0AA6-526", "P0AA6-612", "P0A1F" },
                HowToTest = "1. Tarama cihazından 'Insulation Resistance' PID değerini okuyun.\n2. Kaçak hangi alt bileşendeyse bulmak için HV enerjisini kesin, MSD'yi çıkarın, 1000V Megohmmetre ile sırasıyla Klima Kompresörü, PTC Isıtıcı, İnvertör ve MG2 Stator sargılarını şasiye karşı ölçün.",
                MapX = 0.56f,
                MapY = 0.50f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-06",
                Name = "Batarya Termal Kaçış Gaz (H2 / CO / VOC) ve İç Basınç Sensörü",
                EnglishName = "Thermal Runaway Gas (H2/CO/VOC) & Pack Internal Pressure Sensor",
                SystemCategory = "1. HV Batarya & BMS Sensörleri",
                VehicleZone = "4. Taban Altı / Arka Aks (HV Batarya Paketi)",
                ExactLocation = "HV batarya paketinin üst kapağı iç yüzeyinde, basınç tahliye ventili (Burst Disc / Breather Valve) yakınına monte edilmiş kombine sensör.",
                SensorType = "MEMS Mutlak Basınç Transdüseri + Elektrokimyasal / MOX Hidrojen (H2) ve Karbonmonoksit (CO) Gaz Algılayıcı",
                PinoutAndWiring = "4 Pinli LIN-Bus / CAN Soketi: Pin 1 = +12V (Sürekli Akü Beslemesi - Wake-Up özellikli), Pin 2 = GND, Pin 3 = LIN / CAN İletişim, Pin 4 = Uyandırma (Wake-Up) Çıkışı.",
                WhatItDoes = "Bir Li-Ion hücrede termal kaçış (Thermal Runaway) başlamadan 5-15 dakika önce hücre emniyet valfinden sızan ilk elektrolit buharını (H2, CO, hidrokarbon gazları) ve paket içi ani basınç artışını algılar. Araç park halinde uyurken bile BMS'i uyandırır, soğutmayı tam devirde açar ve kabinde 'Aracı Derhal Terk Edin!' sesli/görsel alarmını tetikler (ECE-R100 Rev.3 zorunluluğu).",
                HowItWorks = "Hücre içi kısa devrede sıcaklık henüz 80-100°C iken hücre ventili açılır ve H2 gazı yayılır. Sensörün mikro-ısıtıcılı metal-oksit (MOX) yüzeyi H2 moleküllerini yakalayarak direnç değişimi üretir; MEMS diyaframı ise paket içi basıncı (kPa) sürekli izler.",
                NormalSpecs = "• Normal Paket İçi Basınç: Atmosfer basıncı (~100 kPa ± 2 kPa)\n• Hidrojen (H2) Konsantrasyonu: 0 ppm (Alarm eşiği > 400 ppm – 1000 ppm)\n• Karbonmonoksit (CO) Konsantrasyonu: 0 ppm (Alarm eşiği > 100 ppm)",
                FailureSymptoms = "Gaz/basınç eşiği aşılırsa gösterge panelinde Kırmızı Batarya Yangın/Tahliye Uyarısı çalar, kontaktörler derhal açılır, soğutma pompası ve radyatör fanı kontak kapalıyken bile %100 çalışır.",
                RelatedDtcs = new[] { "P0B00", "P0A1F", "B1890" },
                HowToTest = "1. Tarama cihazından 'Pack Internal Pressure (kPa)' ve 'Gas Sensor Status / H2 ppm' değerlerini okuyun.\n2. Batarya sızdırmazlık testi (2.0 kPa hava testi) sırasında bu sensörün basınç artışını doğru okuduğunu doğrulayın.",
                MapX = 0.68f,
                MapY = 0.48f
            });

            // ==================== KATEGORİ 2: ELEKTRİK MOTORU (MG1 / MG2) VE eCVT ŞANZIMAN SENSÖRLERİ ====================
            list.Add(new SensorInfo
            {
                Id = "SNS-07",
                Name = "Çözücü / Elektrik Motoru Rotor Konum Sensörü (Resolver)",
                EnglishName = "Traction Motor / Generator Resolver (Variable Reluctance Rotor Position Sensor)",
                SystemCategory = "2. Elektrik Motoru & eCVT Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "MG1 ve MG2 senkron elektrik motorlarının arka kapağı içinde, rotor milinin tam ucuna eş-merkezli olarak preslenmiş (Stator halkası gövdede, eliptik rotor lobu mil üzerinde).",
                SensorType = "Değişken Relüktanslı (Variable Reluctance) Döner Transformatör (1 Uyartım + 2 Çıkış Sargısı: Sinüs & Kosinüs)",
                PinoutAndWiring = "6 Pinli Korumalı (Blendajlı) Soket (Örn: F14 Soketi):\n• Pin 1 & Pin 8 = R+ / R- (Ref+ / Ref- 10 kHz Uyartım Sargısı)\n• Pin 2 & Pin 5 = S+ / S- (Sinüs Çıkış Sargısı)\n• Pin 6 & Pin 7 = C+ / C- (Kosinüs Çıkış Sargısı)",
                WhatItDoes = "Sabit mıknatıslı senkron motorun (PMSM) rotor mıknatıslarının mutlak açısal konumunu (0.01° hassasiyetle), dönüş yönünü ve devrini (RPM) invertöre bildirir. İnvertör IGBT'leri 3 fazlı (U-V-W) akımı tam doğru açıda basmak için bu sensöre %100 bağımlıdır.",
                HowItWorks = "İnvertör, Resolver'ın uyartım (Reference) sargısına ~10 kHz frekanslı bir AC sinüs sinyali gönderir. Rotor döndükçe eliptik demir çekirdek ile 90° faz farklı yerleştirilmiş Sinüs ve Kosinüs sargıları arasındaki hava aralığı değişir. Çıkan iki genlik modülasyonlu (AM) sinyalin oranı (arctan(Sin/Cos)) rotorun mutlak açısını verir.",
                NormalSpecs = "• Uyartım Sargısı Direnci (Pin 1 - Pin 8 / R): 14 Ω – 22 Ω (20°C)\n• Sinüs Sargısı Direnci (Pin 2 - Pin 5 / S): 30 Ω – 45 Ω (20°C)\n• Kosinüs Sargısı Direnci (Pin 6 - Pin 7 / C): 30 Ω – 45 Ω (20°C)\n• Sargıların Gövdeye (Şasiye) Yalıtımı: > 10 MΩ\n• Uyartım Frekansı: ~8 kHz – 10 kHz AC",
                FailureSymptoms = "Sargılardan biri koparsa veya sokete su/yağ girerse invertör rotor açısını kaybeder (P0A3F / P0A40 / P0A41). Araç kalkışta şiddetli titreme/vuruntu yapar ve milisaniyeler içinde IGBT'leri korumak için READY modunu kapatır.",
                RelatedDtcs = new[] { "P0A3F", "P0A40", "P0A41", "P0A45", "P0A92" },
                HowToTest = "1. F14 soketini ayırıp multimetre Ohm kademesiyle Pin 1-8 (Ref), Pin 2-5 (Sin) ve Pin 6-7 (Cos) dirençlerini ölçün; iki faz sargısı (Sin ve Cos) birbirine çok yakın (±2 Ω) olmalıdır.\n2. Çift kanallı osiloskop ile tekerlek döndürülürken Sinüs ve Kosinüs zarf (envelope) dalgalarının 90° faz farkıyla temiz aktığını doğrulayın.",
                MapX = 0.25f,
                MapY = 0.34f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-08",
                Name = "Çekiş Motoru (MG1 / MG2) Stator Sargı Sıcaklık Sensörü",
                EnglishName = "Motor / Generator Stator Winding Temperature Sensor (NTC)",
                SystemCategory = "2. Elektrik Motoru & eCVT Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "MG1 ve MG2 elektrik motorlarının bakır stator sargılarının (özellikle en çok ısınan U-V-W sargı başlarının - End Windings) arasına epoksi reçine ile gömülü.",
                SensorType = "Yüksek Sıcaklık Dayanımlı NTC Termistör (Poliimid / Kapton İzolasyonlu)",
                PinoutAndWiring = "2 Pinli Soket (Örn: ECU Pin 44 & Pin 45): Pin 44 = 5V Sinyal (THM2), Pin 45 = Sensör Şasisi (ETHM).",
                WhatItDoes = "Elektrik motoru bakır sargılarının ve neodim (NdFeB) rotor mıknatıslarının aşırı ısınmasını (>150°C–180°C) önler. Neodim mıknatıslar aşırı ısıda kalıcı olarak mıknatıslığını kaybedeceği (Demagnetization) için kritik koruma sağlar.",
                HowItWorks = "Stator sargılarından geçen yüzlerce amperlik akım ($I^2R$ kayıpları) sargıyı ısıttıkça gömülü NTC'nin direnci düşer. İnvertör ECU bu gerilimi okuyarak soğutma yağ/su pompasını hızlandırır ve gerekirse motor torkunu kısar.",
                NormalSpecs = "• 20°C'de Direnç (Pin 44 - Pin 45): ~10 kΩ – 12.5 kΩ (Bazı modellerde 50 kΩ NTC tipi: 20°C'de ~55 kΩ)\n• 80°C'de Direnç: ~1.2 kΩ – 1.8 kΩ\n• 140°C'de Direnç: ~0.25 kΩ – 0.40 kΩ\n• Normal Çalışma Sıcaklığı: 60°C – 115°C (Tork kısma sınırı: >145°C)\n• Stator Gövdesine İzolasyon: > 10 MΩ",
                FailureSymptoms = "Açık devre (P0A2D) veya kısa devre (P0A2C) durumunda invertör motor sıcaklığını -40°C veya +200°C varsayar, acil tork sınırlandırmasına (Limp Mode) geçer ve uyarı lambası yakar.",
                RelatedDtcs = new[] { "P0A2B", "P0A2C", "P0A2D", "P0A2F", "P0A37" },
                HowToTest = "1. Araç soğukken tarama cihazından 'MG1 / MG2 Temperature' PID değerini dış ortam sıcaklığıyla karşılaştırın.\n2. Motor sensör soketinde Pin 44 ile 45 arasındaki direnci ölçün ve sıcaklıkla direncin düzgün düştüğünü kontrol edin.",
                MapX = 0.28f,
                MapY = 0.40f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-09",
                Name = "eCVT / Redüktör Şanzıman Yağ Sıcaklık Sensörü (TFT)",
                EnglishName = "Transaxle / Reduction Gear Fluid Temperature Sensor (TFT)",
                SystemCategory = "2. Elektrik Motoru & eCVT Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "Hibrit eCVT şanzıman veya BEV tek kademeli redüktör karterinin alt iç kısmında, yağ banyosu (ATF WS / e-Axle Fluid) içerisine daldırılmış.",
                SensorType = "NTC Yağ Sıcaklık Termistörü",
                PinoutAndWiring = "2 Pinli Soket: Pin 1 = 5V Sinyal (THO), Pin 2 = Sensör Şasisi (E2).",
                WhatItDoes = "Hem dişlileri yağlayan hem de MG1/MG2 stator sargılarını doğrudan soğutan dielektrik şanzıman yağının sıcaklığını ölçer. Yağ çok soğukken veya >130°C üzerine çıktığında elektrikli yağ pompasının devrini ayarlar.",
                HowItWorks = "Yağ sıcaklığı yükseldikçe NTC direnci düşer; şanzıman/hibrit ECU'su bu sinyale göre yağ soğutucu eşanjör akışını ve motor yükünü yönetir.",
                NormalSpecs = "• 20°C'de Direnç: ~2.5 kΩ – 3.5 kΩ (veya 10 kΩ standart NTC)\n• 80°C'de Direnç: ~300 Ω – 450 Ω\n• Normal Çalışma Yağ Sıcaklığı: 65°C – 95°C",
                FailureSymptoms = "Yağ aşırı ısınırsa dielektrik özelliği bozulur ve stator sargılarında izolasyon hatasına (P0AA6) yol açabilir. Sensör arızasında şanzıman aşırı sıcaklık uyarısı verir.",
                RelatedDtcs = new[] { "P0710", "P0711", "P0712", "P0713" },
                HowToTest = "1. Tarama cihazından 'Transaxle Fluid Temp (TFT)' PID değerini okuyun.\n2. Sensör uçlarından 20°C ve 80°C'de Ohm ölçümü yapın.",
                MapX = 0.23f,
                MapY = 0.46f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-10",
                Name = "Elektrikli Yardımcı Şanzıman Yağ Basıncı Sensörü",
                EnglishName = "Electric Oil Pump (EOP) Hydraulic Fluid Pressure Sensor",
                SystemCategory = "2. Elektrik Motoru & eCVT Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "Hibrit/EV şanzıman gövdesi üzerindeki elektrikli yağ pompasının (EOP) basınç çıkış galerisinde veya valf gövdesi üzerinde.",
                SensorType = "Piezo-Rezistif Hidrolik Basınç Transdüseri (3 Pinli 5V Ratiometrik)",
                PinoutAndWiring = "3 Pinli Soket: Pin 1 = +5.0 V Referans, Pin 2 = Basınç Sinyali (0.5V – 4.5V), Pin 3 = Sensör Şasisi.",
                WhatItDoes = "İçten yanmalı motor stop ettiğinde (EV modunda) veya BEV araçlarda yüksek devirde dişli ve motor sargısı yağlamasını sürdüren 12V elektrikli yağ pompasının yeterli hidrolik basınç ürettiğini doğrular.",
                HowItWorks = "Yağ basıncı seramik/silikon diyaframı esnetir; Wheatstone köprüsü bu esnemeyi 0.5V (0 bar) ile 4.5V (maksimum basınç) arasında doğrusal DC voltaja dönüştürür.",
                NormalSpecs = "• Kontak Açık / Pompa Dururken (0 bar): 0.45 V – 0.55 V\n• EV Modunda EOP Çalışırken (2 – 6 bar): 1.20 V – 2.80 V\n• Yüksek Yükte (8 – 15 bar): 3.20 V – 4.30 V",
                FailureSymptoms = "Basınç düşük okunursa şanzıman yataklarını ve kavramaları korumak için EV modu iptal edilir, içten yanmalı motor zorunlu çalıştırılır veya araç durdurulur.",
                RelatedDtcs = new[] { "P0840", "P0841", "P0C27", "P0C28" },
                HowToTest = "1. Tarama cihazı 'Active Test' menüsünden Elektrikli Yağ Pompasını (EOP) çalıştırıp basınç PID değerinin yükseldiğini gözlemleyin.\n2. Mekanik yağ basınç manometresi bağlayarak sensör voltajıyla gerçek basıncı doğrulayın.",
                MapX = 0.27f,
                MapY = 0.52f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-11",
                Name = "Park Kilidi (Park Pawl) Aktüatör Konum Sensörü (Shift-by-Wire)",
                EnglishName = "Park Lock Actuator Position Hall Sensor (Shift-by-Wire)",
                SystemCategory = "2. Elektrik Motoru & eCVT Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "eCVT / EV redüktör şanzımanın üst veya yan kısmında bulunan elektrikli Park Kilidi Aktüatör motorunun içinde.",
                SensorType = "Temassız Çok Kutuplu Hall-Effect Açı ve Konum Sensörü",
                PinoutAndWiring = "6 veya 8 Pinli Soket: +5V Besleme, GND, PA/PB/PC Hall Darbe Sinyalleri (veya PWM mutlak açı çıkışı).",
                WhatItDoes = "Mekanik vites halatı olmayan (Shift-by-Wire) EV/HEV araçlarda sürücü 'P' tuşuna bastığında park mandalının (Park Pawl) park dişlisine tam oturduğunu, 'D/R' seçildiğinde ise tamamen kurtulduğunu milimetrik olarak doğrular.",
                HowItWorks = "Aktüatör içindeki fırçasız DC (BLDC) motor döndükçe rotor üzerindeki mıknatıs halkası 3 adet Hall sensörünün önünden geçer. ECU bu darbeleri sayarak kilit milinin tam konumunu ('Locked' veya 'Unlocked') bilir.",
                NormalSpecs = "• Besleme: 5.0 V DC\n• Hall Sinyal Çıkışları (PA, PB, PC): 0 V (Düşük) ve 4.8 V (Yüksek) kare dalga\n• Tam Kilitleme / Açma Süresi: < 350 ms",
                FailureSymptoms = "12V akü zayıfladığında veya sensör konumunu şaşırdığında ekranda 'P Kilidi Arızası - Aracı Düz Zemine Park Edin' yazar, araç P'den çıkmaz veya P'ye geçmez.",
                RelatedDtcs = new[] { "P0900", "P17D0", "C2300", "C2318" },
                HowToTest = "1. Önce 12V yardımcı akü voltajını (>12.4V) kontrol edin (P kilidi hatalarının %70'i zayıf 12V aküden kaynaklanır).\n2. Tarama cihazından 'Shift Actuator Position' canlı verisini izleyin ve gerektiğinde 'Park Lock Initialization' adaptasyonu yapın.",
                MapX = 0.21f,
                MapY = 0.38f
            });

            // ==================== KATEGORİ 3: İNVERTÖR, BOOST KONVERTÖR VE DC-DC GÜÇ ELEKTRONİĞİ SENSÖRLERİ ====================
            list.Add(new SensorInfo
            {
                Id = "SNS-12",
                Name = "İnvertör IGBT / SiC MOSFET Güç Modülü Sıcaklık Sensörü",
                EnglishName = "Inverter IGBT / SiC Power Module Substrates Temperature Sensor",
                SystemCategory = "3. İnvertör & Güç Elektroniği Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "İnvertör (PCU) kapağı altında, MG1, MG2 ve Boost Konvertör IGBT / SiC MOSFET yarı iletken yongalarının (Die) doğrudan seramik altlığına (Substrate) entegre.",
                SensorType = "Yonga Üstü (On-Chip) Sıcaklığa Duyarlı Diyot (TSD) veya Yüksek Hızlı NTC Termistör",
                PinoutAndWiring = "IPM (Akıllı Güç Modülü) kapı sürücü (Gate Driver) kartı üzerindeki ince pinler (TH1, TH2, THB) üzerinden doğrudan MG-ECU'ya bağlı.",
                WhatItDoes = "Üzerinden 200-600 Amper geçen ve 10-20 kHz hızla anahtarlanan IGBT veya Silisyum Karbür (SiC) transistörlerin bağlantı (Junction) sıcaklığını anlık ölçer. Pompa arızasında transistörlerin 3 saniye içinde yanmasını önler.",
                HowItWorks = "Yarı iletken yonga üzerindeki algılama diyoduna sabit bir mikro-akım verilir; yonga ısındıkça diyotun ileri yön gerilim düşümü ($V_F$) doğrusal olarak (~2 mV/°C) azalır veya NTC direnci düşer.",
                NormalSpecs = "• Normal Çalışma Sıcaklığı: 40°C – 85°C (Soğutma suyu devredeyken)\n• Güç Kısma (Derating) Başlangıcı: > 105°C – 115°C\n• Acil Kapatma (Shutdown) Sınırı: > 135°C – 150°C",
                FailureSymptoms = "İnvertör soğutma pompası durduğunda veya sistemde hava kaldığında sıcaklık hızla >110°C'ye fırlar, P0A93 / P0A78 / P0A3B kodu kaydedilir ve araç güç keser.",
                RelatedDtcs = new[] { "P0A93", "P0A3B", "P0A78", "P0A7A" },
                HowToTest = "1. Tarama cihazından 'Inverter Temp (MG1 / MG2 / Boost)' PID değerlerini tam gaz ivmelenme altında izleyin.\n2. Sıcaklık hızla yükseliyorsa sensörden önce invertör elektrikli su pompasını ve soğutma sıvısı debisini kontrol edin.",
                MapX = 0.24f,
                MapY = 0.27f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-13",
                Name = "Boost Konvertör DC Bara (VL ve VH) Gerilim Sensörleri",
                EnglishName = "Boost Converter Low-Voltage (VL) & High-Voltage DC-Link (VH) Sensors",
                SystemCategory = "3. İnvertör & Güç Elektroniği Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "İnvertör (PCU) içindeki büyük film kondansatör bloğu (Smoothing / DC-Link Capacitor) ve Boost reaktörü terminalleri üzerinde.",
                SensorType = "Optik İzolasyonlu (Optocoupler / AMC) Yüksek Empedanslı Diferansiyel Gerilim Sensörü",
                PinoutAndWiring = "İnvertör iç HV baralarından (VL = Batarya girişi ~201-350V, VH = Boost çıkışı ~500-650V) yüksek dirençli gerilim bölücü ile MG-ECU ADC girişine bağlı.",
                WhatItDoes = "Hem bataryadan invertöre gelen giriş voltajını (VL) hem de Boost Konvertörün yükselttiği DC bara voltajını (VH - 650V'a kadar) ölçer. Ayrıca ön-şarj (Pre-charge) işleminin başarısını ve kontak kapandığında kondansatörün deşarj olduğunu doğrular.",
                HowItWorks = "Yüksek gerilim (650V DC), seri bağlı megaohm seviyesindeki hassas dirençlerle 0–5V seviyesine düşürülür ve optik/kapasitif izolasyon yükselteci üzerinden mikrodenetleyiciye iletilir.",
                NormalSpecs = "• VL (Boost Öncesi Giriş): Batarya paket voltajına eşit (Örn: 201V – 400V, batarya voltajıyla fark < 3V olmalı)\n• VH (Boost Sonrası DC-Link): Rölantide VL'ye eşit, tam yükte 500 V – 650 V DC (800V araçlarda 750V – 850V)\n• Kontak Kapandıktan 5 dk Sonra: < 0.5 V",
                FailureSymptoms = "BMS'in okuduğu batarya voltajı ile invertörün okuduğu VL voltajı arasında >15V fark varsa ön-şarj hatası (P0AA1 / P0A94 / P3004) oluşur ve ana kontaktörler kapanmaz.",
                RelatedDtcs = new[] { "P0A94", "P0A79", "P3004", "P0A1A" },
                HowToTest = "1. Tarama cihazından 'VL Voltage (Before Boost)' ve 'VH Voltage (After Boost)' PID değerlerini karşılaştırın.\n2. Rölantide VL = VH = Batarya Voltajı olmalı; gaza basıldığında VH'nin 500-650V'a yükseldiğini görün.",
                MapX = 0.28f,
                MapY = 0.24f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-14",
                Name = "İnvertör 3 Fazlı (U - V - W) Motor Çıkış Akım Sensörleri",
                EnglishName = "Inverter 3-Phase (U-V-W) Output Hall Current Sensors",
                SystemCategory = "3. İnvertör & Güç Elektroniği Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "İnvertörün içinden çıkıp MG1 ve MG2 motorlarına giden kalın bakır U, V ve W faz baralarının (Busbars) etrafına geçirilmiş halka çekirdekli sensör bloğu.",
                SensorType = "Kapalı Çevrim (Closed-Loop) Yüksek Hızlı Hall-Effect AC Faz Akım Sensörü",
                PinoutAndWiring = "İnvertör kontrol kartına doğrudan lehimli veya 6 pinli iç konnektör (+15V/-15V veya +5V besleme, IU, IV, IW faz akım sinyalleri).",
                WhatItDoes = "Motor sargılarına gönderilen 3 fazlı sinüzoidal AC akımın şiddetini ve faz açısını anlık ölçer. Kirchhoff yasasına göre ($I_U + I_V + I_W = 0$) toplamlarının sıfır olup olmadığını kontrol ederek faz-şasi kısa devresini anında yakalar.",
                HowItWorks = "U, V ve W baralarından geçen yüksek frekanslı PWM kıymalı sinüs akımı, Hall sensörlerinde anlık gerilim üretir. Bazı sistemlerde 2 fazda (V ve W) sensör bulunur, 3. faz ($I_U = -(I_V + I_W)$) yazılımla hesaplanır; tam güvenlikli sistemlerde 3 fazın tümü ölçülür.",
                NormalSpecs = "• Motor Dururken (0 Amper): 2.50 V DC (Sıfır noktası)\n• Sürüşte Çıkış: ±400 A AC'ye karşılık 0.5 V – 4.5 V sinüzoidal dalga\n• 3 Faz Akım Toplamı ($I_U + I_V + I_W$): 0.0 A (Sapma > 5A ise kaçak/sensör hatası)",
                FailureSymptoms = "Faz akım sensörü arızalanırsa motor vektör kontrolü (FOC) bozulur, invertör aşırı akım hatası (P0A78 / P0A60 / P0A63) verip sürüşü keser.",
                RelatedDtcs = new[] { "P0A60", "P0A63", "P0A78", "P0A90" },
                HowToTest = "1. Kontak açık fakat motor dururken (0 RPM) tarama cihazından U, V, W faz akım ofsetlerini okuyun (~0.0 A olmalı).\n2. Fazlardan birinde sürekli sabit yüksek akım okunuyorsa invertör içindeki Hall sensör bloğu arızalıdır.",
                MapX = 0.21f,
                MapY = 0.30f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-15",
                Name = "12V DC-DC Konvertör Çıkış Gerilim ve Akım Sensörü",
                EnglishName = "DC-DC Converter Output Voltage, Current & Temperature Sensor",
                SystemCategory = "3. İnvertör & Güç Elektroniği Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "İnvertör alt katmanındaki (veya OBC ile entegre) DC-DC Konvertörün 12V çıkış terminalinde (B+ saplaması) ve iç kontrol kartında.",
                SensorType = "Şönt Akım Algılayıcı + Gerilim Bölücü + NTC Termistör + NODD (Deşarj Tespit) Hattı",
                PinoutAndWiring = "Kontrol Soketi: S (12V Akü Gerilim Algılama / Sense pini), NODD (Konvertör yük/durum sinyali), CAN/LIN iletişim.",
                WhatItDoes = "Alternatörü olmayan EV/HEV araçlarda HV bataryadan (200-800V) 12V sisteme güç aktaran DC-DC konvertörün çıkış voltajını (13.5V–14.8V) ve akımını (100A–250A) regüle eder.",
                HowItWorks = "Akü kutup başından gelen 'S' (Sense) hattı üzerinden gerçek 12V akü voltajını ölçer; kablo üzerindeki gerilim düşümünü telafi ederek akü sıcaklığına göre şarj voltajını ayarlar.",
                NormalSpecs = "• READY Modunda Çıkış Gerilimi: 13.8 V – 14.7 V DC\n• Düşük Yük / Uzun Yol Modu: 13.1 V – 13.5 V DC\n• Maksimum Çıkış Akımı: 100 A – 220 A",
                FailureSymptoms = "Gösterge panelinde Kırmızı 12V Akü Lambası yanar, 12V voltaj <12.0V'a düşer, kısa süre sonra direksiyon (EPS), fren (eHB) ve HV kontaktörleri enerjisiz kalarak araç stop eder.",
                RelatedDtcs = new[] { "P0A08", "P0A09", "P0A0A", "P3221" },
                HowToTest = "1. Araç READY moduna alındığı anda 12V akü kutup başlarında voltajın 12.4V'tan 14.0V+ seviyesine çıktığını DMM ile doğrulayın.\n2. Çıkmıyorsa DC-DC ana 125A-175A sigortasını ve 'S' (Sense) sigortasını kontrol edin.",
                MapX = 0.31f,
                MapY = 0.28f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-16",
                Name = "Yüksek Gerilim Güvenlik Kilit Döngüsü Algılayıcısı (HVIL)",
                EnglishName = "High-Voltage Interlock Loop (HVIL) Continuity & PWM Sensor",
                SystemCategory = "3. İnvertör & Güç Elektroniği Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "Servis Fişi (MSD), İnvertör kapağı, OBC, Klima Kompresörü, PTC Isıtıcı ve HV Batarya soketlerinin tamamını seri bir zincir (papatya dizilimi) halinde dolaşan ince 5V/12V güvenlik devresi.",
                SensorType = "Seri Süreklilik (Continuity) veya 88 Hz / 500 Hz Sabit Görev Döngülü PWM Sinyal İzleyici",
                PinoutAndWiring = "Her HV soketinin içindeki 2 adet kısa devre köprü pini (Male/Female Interlock Pins). HV güç pinlerinden daha kısa tasarlanmıştır (Soket çekilirken önce HVIL açılır, sonra HV pinleri ayrılır).",
                WhatItDoes = "Teknisyen veya kaza anında herhangi bir yüksek gerilim soketi gevşediğinde, servis fişi (MSD) çekildiğinde veya invertör kapağı açıldığında bunu milisaniyeler içinde algılayıp HV ana kontaktörlerini açarak elektrik çarpmasını ve ark oluşumunu önler.",
                HowItWorks = "BMS veya HV ECU, HVIL zincirinin başlangıç ucundan 5V DC veya 88 Hz (%50 Duty) kare dalga sinyal gönderir. Sinyal tüm HV bileşenlerinin kapak/soket köprülerinden geçip dönüş ucuna ulaşır. Dönüş sinyali kesilirse veya şasiye kısa devre olursa kontaktörler anında bırakılır.",
                NormalSpecs = "• HVIL Döngü Direnci (Başlangıç - Dönüş): < 2.0 Ω – 5.0 Ω\n• DC Tip HVIL Voltajı: 5.0 V veya 12.0 V\n• PWM Tip HVIL Sinyali: ~88 Hz – 500 Hz, %50 Duty Cycle (Şasiye kısa devreyi ayırt etmek için)",
                FailureSymptoms = "Servis fişi (MSD) kolu tam aşağı kilitlenmediğinde veya klima/invertör soketi tırnağı oturmadığında araç kesinlikle READY olmaz, P0A0A / P0A0D / P0AA6 benzeri kilit hatası verir.",
                RelatedDtcs = new[] { "P0A0A", "P0A0C", "P0A0D", "P0A0E" },
                HowToTest = "1. En sık hata noktası olan Servis Fişi (MSD) sürgüsünün son tık sesini duyana kadar aşağı/yana kilitlendiğinden emin olun.\n2. HVIL halkasını bileşen bileşen DMM Ohm kademesiyle ölçerek açık devrenin hangi sokette olduğunu bulun.",
                MapX = 0.34f,
                MapY = 0.34f
            });

            // ==================== KATEGORİ 4: AC / DC ŞARJ PORTU, OBC VE V2G SENSÖRLERİ ====================
            list.Add(new SensorInfo
            {
                Id = "SNS-17",
                Name = "Şarj Portu Yakınlık Algılama Sensörü (Proximity Pilot - PP / CS)",
                EnglishName = "SAE J1772 / IEC 62196 Type-2 Proximity Pilot (PP) Resistor Sensor",
                SystemCategory = "4. Şarj Portu, OBC & V2G Sensörleri",
                VehicleZone = "5. Şasi, Tekerlekler & Şarj Portu",
                ExactLocation = "Araç üzerindeki AC/DC şarj giriş soketinin (Charge Inlet) sağ alt veya sol üst küçük kontrol pini (PP) ve şarj tabancası mandal anahtarı (S3).",
                SensorType = "Direnç Kodlamalı (Resistor-Encoded) Gerilim Bölücü Algılama Devresi",
                PinoutAndWiring = "PP (Proximity Pilot) Pini <-> PE (Koruma Toprağı). Şarj kablosu içinde mandal serbestken 150 Ω, mandala basıldığında 480 Ω direnç (Type-2'de kablo akım kapasitesi direnci: 13A=1.5kΩ, 20A=680Ω, 32A=220Ω, 63A=100Ω).",
                WhatItDoes = "1) Şarj fişinin araca fiziksel olarak takıldığını algılar ve aracın 'D/R' vitesine geçmesini kilitler (İmmobilizer).\n2) Sürücü fişi çekmek için tabanca mandalına bastığı anda (480 Ω değişimi) HV şarj akımını milisaniyede sıfırlayarak fiş çekilirken ark patlamasını önler.\n3) Type-2 kabloda kablonun taşıyabileceği maksimum akımı (13A/20A/32A/63A) OBC'ye bildirir.",
                HowItWorks = "Araç OBC'si PP pinine 5V referans gerilimi uygular. Fiş takıldığında kablo içindeki direnç (150 Ω) üzerinden toprağa (PE) akım akar ve voltaj ~1.5V'a düşer. Mandal basıldığında S3 anahtarı açılır, seri 330 Ω direnç devreye girer (150+330 = 480 Ω) ve voltaj ~2.8V'a çıkar.",
                NormalSpecs = "• Fiş Takılı Değilken (Açık Devre): ~4.5 V – 5.0 V\n• J1772 Fiş Takılı, Mandal Kilitli (PP - PE Arası): 150 Ω (~1.5 V)\n• J1772 Fiş Takılı, Mandala Basılı (PP - PE Arası): 480 Ω (~2.8 V)\n• IEC Type-2 Kablo Akım Kodlama Direnci (PP - PE): 32A Kablo = 220 Ω, 20A Kablo = 680 Ω",
                FailureSymptoms = "Tabanca mandalı içindeki mikro-anahtar veya direnç kırılırsa araç fişin takıldığını hiç görmez, şarj başlamaz veya fiş takılı görünmeye devam ettiği için araç READY / D konumuna geçmez.",
                RelatedDtcs = new[] { "P0CF4", "P3102", "B2271", "P0D58" },
                HowToTest = "1. Şarj kablosu prizden çekiliyken multimetreyi Ohm kademesine alın; tabanca ucundaki PP pini ile PE (Toprak) pini arasını ölçün.\n2. Mandal serbestken ~150 Ω, mandala basılı tutarken ~480 Ω görmelisiniz.",
                MapX = 0.78f,
                MapY = 0.24f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-18",
                Name = "Şarj Kontrol Pilotu Sensörü (Control Pilot - CP 1 kHz PWM & PLC)",
                EnglishName = "Control Pilot (CP) 1 kHz PWM Duty-Cycle & ISO 15118 PLC Sensor",
                SystemCategory = "4. Şarj Portu, OBC & V2G Sensörleri",
                VehicleZone = "5. Şasi, Tekerlekler & Şarj Portu",
                ExactLocation = "Araç şarj portundaki CP pini ile Araç Üstü Şarj Cihazı (OBC / EVCC) içindeki giriş kontrol devresi arasında.",
                SensorType = "1 kHz (±12V) Kare Dalga Görev Döngüsü (Duty Cycle) Ölçer + Yüksek Frekanslı PLC (Power Line Communication) Modem",
                PinoutAndWiring = "CP Pini <-> PE (Toprak). Araç içinde 1 adet seri diyot ve paralel 2.74 kΩ (Durum B: Araç Algılandı) + 1.3 kΩ anahtarlamalı direnç (Durum C: Şarj Başlasın = toplam 882 Ω).",
                WhatItDoes = "Şarj istasyonu (EVSE) ile araç (OBC) arasındaki el sıkışmayı (Handshake) yürütür. İstasyonun verebileceği maksimum akımı (Amper = %Duty × 0.6) okur, araç içindeki 1.3 kΩ direnci devreye sokarak istasyon kontaktörünü kapattırır. CCS DC hızlı şarjda ise aynı tel üzerinden ISO 15118 dijital PLC haberleşmesini yürütür.",
                HowItWorks = "EVSE istasyonu CP hattına +12V DC gönderir (Durum A). Fiş araca takılınca araçtaki 2.74 kΩ direnç voltajı +9V'a düşürür (Durum B) ve istasyon 1 kHz (±12V) PWM sinyali başlatır. Araç şarja hazır olduğunda 1.3 kΩ direnci paralel bağlar, tepe voltajı +6V'a düşer (Durum C) ve şarj başlar.",
                NormalSpecs = "• Durum A (Fiş Takılı Değil): +12.0 V DC\n• Durum B (Araç Bağlandı, Beklemede): +9.0 V / -12 V (1 kHz PWM)\n• Durum C (Şarj Aktif): +6.0 V / -12 V (1 kHz PWM)\n• Akım Formülü (%10–%85 Duty): I_max = %Duty × 0.6 (Örn: %25 Duty = 15A, %50 Duty = 30A, %53.3 Duty = 32A)",
                FailureSymptoms = "CP diyodu delinirse veya 2.74 kΩ / 1.3 kΩ direnç devresi bozulursa şarj istasyonu aracı algılamaz, istasyonda kırmızı hata ışığı yanar ve şarj hiç başlamaz.",
                RelatedDtcs = new[] { "P0CF0", "P0CF1", "P3100", "P0D21" },
                HowToTest = "1. Araç şarj portunda CP pini ile PE (Toprak) pini arasında DMM Diyot kademesiyle tek yönlü ~0.5V-0.7V diyot geçişini ve seri 2.74 kΩ direnci doğrulayın.\n2. Şarj sırasında osiloskop ile CP hattında 1 kHz, +6V / -12V temiz kare dalga görün.",
                MapX = 0.81f,
                MapY = 0.28f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-19",
                Name = "AC / DC Hızlı Şarj (CCS Combo) Portu Pin Sıcaklık Sensörleri",
                EnglishName = "CCS AC/DC Charge Inlet Terminal Pin Temperature Sensors (NTC / PT1000)",
                SystemCategory = "4. Şarj Portu, OBC & V2G Sensörleri",
                VehicleZone = "5. Şasi, Tekerlekler & Şarj Portu",
                ExactLocation = "Araç şarj portunun arka gövdesinde, özellikle DC+ ve DC- kalın hızlı şarj pinlerinin ve L1/L2/L3/N AC pinlerinin tam arkasına termal macunla temas ettirilmiş (2 ila 4 adet).",
                SensorType = "PT1000 Platin Direnç Termometre veya NTC Termistör",
                PinoutAndWiring = "Şarj portu arkasındaki 4-6 pinli yardımcı soketten doğrudan OBC / EVCC (Şarj Kontrol Ünitesi) içine gider.",
                WhatItDoes = "250A – 500A DC hızlı şarj veya 32A AC şarj sırasında şarj portu pinlerinde oksitlenme/gevşeklik kaynaklı aşırı ısınmayı (>85°C–95°C) algılar; şarj akımını düşürerek (Thermal Derating) şarj soketinin erimesini ve yangını engeller.",
                HowItWorks = "Pin sıcaklığı arttıkça PT1000 direnci doğrusal olarak artar (0°C=1000 Ω, 25°C=1097 Ω, 85°C=1328 Ω) veya NTC direnci düşer. Sıcaklık 75°C'yi geçerse şarj gücü kademeli kısılır, 95°C'de şarj tamamen kesilir.",
                NormalSpecs = "• PT1000 Tipi: 20°C'de ~1078 Ω, 25°C'de ~1097 Ω, 80°C'de ~1309 Ω\n• NTC Tipi: 25°C'de ~10 kΩ\n• Normal DC Hızlı Şarj Pin Sıcaklığı: 35°C – 70°C",
                FailureSymptoms = "Sensör bozulursa (veya DC pinleri oksitlenip gerçekten ısınırsa) araç DC hızlı şarja başladıktan 2-3 dakika sonra gücü 150 kW'tan 20 kW'a düşürür veya şarjı tamamen yarıda keser.",
                RelatedDtcs = new[] { "P0D2A", "P0D2B", "P0D2C", "P31E0" },
                HowToTest = "1. Tarama cihazından şarj esnasında 'Charge Inlet Temp DC+ / DC-' canlı verilerini izleyin.\n2. Sıcaklık gerçekten yükseliyorsa şarj portu pinlerinde kararma, ark izi veya pim genişlemesi olup olmadığını mercekle kontrol edin.",
                MapX = 0.83f,
                MapY = 0.34f
            });

            // ==================== KATEGORİ 5: TERMAL YÖNETİM, ISI POMPASI VE SOĞUTMA SENSÖRLERİ ====================
            list.Add(new SensorInfo
            {
                Id = "SNS-20",
                Name = "Soğutma Sıvısı Akış (Debi) ve Sıcaklık Sensörü",
                EnglishName = "Coolant Flow Rate (L/min) & Temperature Sensor (Ultrasonic / Hall Turbine)",
                SystemCategory = "5. Termal Yönetim & Isı Pompası Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "İnvertör, MG1/MG2 motoru ve HV batarya sıvı soğutma devresinin ana gidiş hortumu üzerinde (elektrikli su pompasının ve çok yollu Octovalve/Manifold valfinin çıkışında).",
                SensorType = "Hall Etkili Türbin Çarkı (Frekans Çıkışlı), Termal Kütle Akış veya Ultrasonik Uçuş Süresi (Time-of-Flight) Debi Sensörü",
                PinoutAndWiring = "3 veya 4 Pinli Soket: Pin 1 = +5V / +12V, Pin 2 = GND, Pin 3 = Akış Darbe Sinyali (Hz / LIN), Pin 4 = NTC Sıvı Sıcaklık Sinyali.",
                WhatItDoes = "Soğutma sıvısının borulardan gerçekte kaç Litre/dakika (L/min) hızla aktığını ölçer. Pompa dönüyor görünse bile çarkı kırılmışsa, boru bükülmüşse veya sistemde hava kilidi (Airlock) varsa debi 0 L/min düşeceğinden sistemi erkenden korur.",
                HowItWorks = "Türbin tipinde sıvı akışı mıknatıslı çarkı döndürür; ürettiği kare dalga frekansı (Hz) debiyle doğru orantılıdır. Ultrasonik tipte ise akış yönünde ve ters yönde gönderilen ses dalgalarının hız farkından L/dk debi hesaplanır.",
                NormalSpecs = "• Rölantide / Düşük Yükte Akış: 3.0 – 5.0 L/dk\n• Tam Yükte / Hızlı Şarjda Akış: 8.0 – 14.0 L/dk\n• Minimum Kritik Akış Sınırı: < 1.5 L/dk (Altında P3302 / P0A93 hatası verir)",
                FailureSymptoms = "Soğutma devresinde hava kaldığında veya pompa/sensör bozulduğunda debi < 1.5 L/dk düşer, P3302 / P0A93 arıza kodu oluşur, invertör ve hızlı şarj gücü sınırlandırılır.",
                RelatedDtcs = new[] { "P3302", "P0A93", "P2610", "P0C73" },
                HowToTest = "1. Tarama cihazı 'Active Test' ile Elektrikli Su Pompasını %20, %50 ve %100 devirde sürerken 'Coolant Flow Rate (L/min)' PID değerinin orantılı arttığını doğrulayın.\n2. Pompa %100 dönerken debi < 2 L/dk ise vakumlu dolum cihazıyla soğutma sisteminin havasını alın.",
                MapX = 0.17f,
                MapY = 0.25f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-21",
                Name = "Batarya Chiller (Eşanjör) Giriş/Çıkış Sıcaklık Sensörleri",
                EnglishName = "Battery Chiller Coolant Inlet / Outlet Temperature Sensors",
                SystemCategory = "5. Termal Yönetim & Isı Pompası Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "Klima soğutucu akışkanı (R134a / R1234yf) ile batarya antifrizinin ısı alışverişi yaptığı plaka tipi Chiller eşanjörünün su giriş ve çıkış portlarında.",
                SensorType = "Yüksek Hassasiyetli Hızlı Tepkili NTC Termistör",
                PinoutAndWiring = "2 Pinli Soket: Pin 1 = 5V Sinyal, Pin 2 = Sensör Şasisi (SGND).",
                WhatItDoes = "Chiller'a giren sıcak batarya suyunun ve Chiller'dan çıkan soğutulmuş suyun sıcaklığını ölçerek Elektronik Genleşme Valfinin (EXV) adım motorunu kontrol eder; batarya suyunun aşırı soğuyup yoğuşma yapmasını önler.",
                HowItWorks = "Giriş ve çıkış sensörleri arasındaki sıcaklık farkı (ΔT = T_giriş - T_çıkış, normalde 3°C–8°C) Chiller'ın soğutma kapasitesini gösterir.",
                NormalSpecs = "• 25°C'de Direnç: ~10.0 kΩ\n• Hızlı Şarjda Chiller Çıkış Suyu Sıcaklığı: 12°C – 22°C\n• Giriş - Çıkış Farkı (ΔT): 3°C – 8°C (Chiller EXV valfi açıkken)",
                FailureSymptoms = "Sensör yanlış okursa EXV valfi açılmaz, DC hızlı şarj sırasında batarya 45°C'yi aşar ve şarj hızı yarı yarıya düşer.",
                RelatedDtcs = new[] { "P0CE0", "P0CE1", "B1475" },
                HowToTest = "1. Klima/Chiller aktifken Chiller giriş ve çıkış sıcaklık PID'lerini karşılaştırın; çıkış girişten en az 3-5°C daha soğuk olmalıdır.",
                MapX = 0.35f,
                MapY = 0.22f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-22",
                Name = "Klima / Isı Pompası Soğutucu Akışkan Basınç ve Sıcaklık Sensörleri (PT)",
                EnglishName = "Heat Pump & A/C Refrigerant Pressure-Temperature (P/T) Transducers",
                SystemCategory = "5. Termal Yönetim & Isı Pompası Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "Elektrikli HV klima kompresörünün yüksek basınç (HP) çıkış borusu, alçak basınç (LP) emiş hattı ve ısı pompası akümülatörü üzerinde (modern ısı pompalı EV'lerde 3 ila 5 adet).",
                SensorType = "Kombine MEMS Basınç (0–35 bar) + NTC Sıcaklık Sensörü (3 Pin Analoğ veya 4 Pin LIN-Bus)",
                PinoutAndWiring = "3 Pinli Analog Tip: Pin 1 = +5V, Pin 2 = GND, Pin 3 = Basınç Sinyali (0.5V–4.5V).\n4 Pinli Kombine/LIN Tip: +5V/12V, GND, Basınç/LIN, Sıcaklık.",
                WhatItDoes = "Yüksek gerilimli (200-800V) elektrikli kompresörün devrini (RPM) ve ısı pompası elektronik genleşme valflerini (EXV) yönetir. Gaz bittiğinde (< 2 bar) veya aşırı basınçta (> 30 bar) kompresörü kapatarak kilitlenmesini önler.",
                HowItWorks = "Akışkan basıncı seramik diyaframı iter ve 0.5V–4.5V sinyal üretir. Isı pompası ECU'su aynı noktadaki basınç ve sıcaklığı birlikte okuyarak kızgınlık derecesini (Superheat) ve aşırı soğutmayı (Subcooling) hesaplar.",
                NormalSpecs = "• Sistem Dinlenmede (20°C Dış Sıcaklıkta HP = LP): ~5.0 – 6.0 bar (~1.1 V – 1.3 V)\n• Klima Çalışırken Yüksek Basınç (HP): 12.0 – 22.0 bar (~2.2 V – 3.3 V)\n• Klima Çalışırken Alçak Basınç (LP): 1.8 – 3.2 bar\n• Kompresör Kesme Sınırları: < 1.8 bar (Gaz yok) veya > 31.0 bar (Aşırı basınç)",
                FailureSymptoms = "Gaz kaçağı veya sensör açık devresinde (0 bar okuma) HV elektrikli klima kompresörü hiç devreye girmez; hem kabin soğutmaz hem de batarya Chiller soğutması durur.",
                RelatedDtcs = new[] { "B1423", "P0530", "P0532", "P0533" },
                HowToTest = "1. Kompresör kapalıyken tarama cihazındaki HP ve LP basınçlarının birbirine eşit (~5-6 bar) olduğunu doğrulayın.\n2. Mekanik klima manometresi bağlayarak sensör okumasıyla gerçek basıncı karşılaştırın (Dikkat: Yalnızca ND-OIL 11 / POE yalıtkan yağlı hortum kullanın!).",
                MapX = 0.16f,
                MapY = 0.32f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-23",
                Name = "Kabin İçi Nem, Sıcaklık ve Güneş Radyasyon (Solar) Sensörü",
                EnglishName = "Cabin In-Car Temperature, Humidity & Solar Load Photodiode Sensor",
                SystemCategory = "5. Termal Yönetim & Isı Pompası Sensörleri",
                VehicleZone = "3. Kabin İçi & Kokpit (Pedal, Direksiyon & İklim)",
                ExactLocation = "Nem sensörü dikiz aynası tabanında ön cama yapışık; güneş (Solar) sensörü ön göğüslük (Torpido) üst ortasında; kabin sıcaklık sensörü direksiyon sağ alt ızgarası arkasında.",
                SensorType = "Kapasitif Polimer Nem Algılayıcı + Kızılötesi Cam Sıcaklık Sensörü + Fotodiyot (Solar)",
                PinoutAndWiring = "Nem Sensörü: 3 veya 4 Pinli LIN-Bus Soketi (+12V, GND, LIN).\nSolar Sensör: 2 Pinli Fotodiyot.",
                WhatItDoes = "EV araçlarda menzili en çok düşüren unsur olan PTC kabin ısıtıcısı ve klimanın enerji tüketimini minimize eder. Ön camın çiğlenme noktasını (Dew Point) hesaplayarak cam buğulanmadan sadece gerektiği kadar kompresör çalıştırır.",
                HowItWorks = "Ön cam iç yüzey sıcaklığını ve kabin bağıl nemini (%RH) ölçer; çiğlenme sıcaklığı cam sıcaklığına yaklaştığında otomatik buğu çözmeyi devreye sokar.",
                NormalSpecs = "• Kabin Bağıl Nem Ölçümü: %10 – %95 RH\n• Solar Fotodiyot: Karanlıkta ~4.5V (akım yok), dik güneş ışığında ~0.5V–1.5V",
                FailureSymptoms = "Bozulduğunda klima beyni güvenlik için kompresörü sürekli çalıştırır, kışın menzil %15-20 düşer veya ön cam sürekli buğulanır.",
                RelatedDtcs = new[] { "B1411", "B1421", "B1497" },
                HowToTest = "1. Tarama cihazından HVAC canlı verilerinde 'Cabin Humidity (%)' ve 'Windshield Glass Temp' değerlerini kontrol edin; sensöre nefes üflediğinizde nemin hızla %80+ çıktığını görün.",
                MapX = 0.40f,
                MapY = 0.30f
            });

            // ==================== KATEGORİ 6: REJENERATİF FREN (eHB / iBooster) VE PEDAL SENSÖRLERİ ====================
            list.Add(new SensorInfo
            {
                Id = "SNS-24",
                Name = "Fren Pedalı Konum / Strok Sensörü (Brake Pedal Position - BPP)",
                EnglishName = "Brake Pedal Stroke / Position Dual Hall Sensor (Regen Blending)",
                SystemCategory = "6. Rejeneratif Fren & Şasi Sensörleri",
                VehicleZone = "3. Kabin İçi & Kokpit (Pedal, Direksiyon & İklim)",
                ExactLocation = "Sürücü ayak bölmesinde, fren pedalı kolunun üst mafsalında veya elektro-hidrolik fren ünitesinin (iBooster / e-ACT) giriş çubuğu (Pushrod) üzerinde.",
                SensorType = "Çift Kanallı (Redundant) Temassız Hall-Effect Açı / Doğrusal Strok Sensörü",
                PinoutAndWiring = "6 Pinli Soket: Pin 1 = VC1 (+5V), Pin 2 = Sinyal 1 (VKS1: Artan Voltaj), Pin 3 = GND1, Pin 4 = VC2 (+5V), Pin 5 = Sinyal 2 (VKS2: Ters veya Yarı Voltaj), Pin 6 = GND2.",
                WhatItDoes = "Brake-by-Wire (Telli Fren) sisteminde sürücünün frene ne kadar bastığını ve basma hızını ölçer. İlk %30-50 pedal kursunda balataları hiç sıkmadan MG2 elektrik motoruyla rejeneratif frenleme yaptırır ve bataryayı şarj eder; sert frende ise hidrolik basıncı harmanlar (Regen Blending).",
                HowItWorks = "Pedal basıldıkça mıknatıs iki bağımsız Hall sensörünün önünden geçer. Güvenlik için iki kanal birbirini denetler (Örn: Kanal 1 voltajı yükselirken Kanal 2 voltajı düşer ve toplamları V1 + V2 = 5.0V sabittir).",
                NormalSpecs = "• Pedal Serbestken (Bırakılmış): Sinyal 1 = 0.70 V – 0.90 V, Sinyal 2 = 4.10 V – 4.30 V\n• Pedala Tam Basılıyken: Sinyal 1 = 3.80 V – 4.20 V, Sinyal 2 = 0.80 V – 1.20 V\n• Doğrulama Kuralı: V_S1 + V_S2 ≈ 5.0 V ± 0.15 V",
                FailureSymptoms = "Kanallardan biri bozulursa veya pedal ayarı kaçarsa rejeneratif frenleme tamamen iptal edilir (sadece mekanik fren kalır), ABS/VSC/Fren uyarı ışıkları yanar veya stop lambaları sürekli yanık kalır.",
                RelatedDtcs = new[] { "C1246", "C1247", "C1249", "P0571" },
                HowToTest = "1. Tarama cihazından 'Brake Pedal Stroke Sensor 1 & 2' voltajlarını pedala yavaşça basarken izleyin; kesinti olmadan akıcı değişmeli ve toplamları ~5.0V kalmalıdır.\n2. Sensör sökülüp takıldıysa mutlaka tarama cihazıyla 'Zero Point Calibration' yapın.",
                MapX = 0.36f,
                MapY = 0.44f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-25",
                Name = "Elektro-Hidrolik Fren (eHB) Akümülatör ve Ana Merkez Basınç Sensörleri",
                EnglishName = "Brake Accumulator Pressure & Master Cylinder / Wheel Cylinder Pressure Sensors",
                SystemCategory = "6. Rejeneratif Fren & Şasi Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "Elektro-hidrolik fren aktüatör bloğunun (ABS / eHB / Skid Control ECU) gövdesi içinde (Akümülatör hattı, Ana Merkez hattı ve 4 tekerlek hattında toplam 3 ila 6 adet gömülü sensör).",
                SensorType = "Yüksek Basınçlı (0 – 200 bar) Piezo-Rezistif Metal Diyaframlı Hidrolik Transdüser",
                PinoutAndWiring = "Fren Aktüatörü (Skid Control ECU) iç anakartına altın/alüminyum tel bağlama (Wire-Bonding) ile doğrudan entegre.",
                WhatItDoes = "Motor vakumu olmayan EV/HEV araçlarda 12V elektrikli fren pompasının azot gazlı akümülatör tüpünde 140–180 bar yedek hidrolik basınç depoladığını izler; ayrıca rejeneratif tork azaldıkça kaliperlere gönderilen gerçek hidrolik basıncı milisaniyede dengeler.",
                HowItWorks = "Akümülatör basıncı alt sınıra (~135 bar) düştüğünde sensör ECU'ya haber verir ve pompa çalışıp basıncı ~175 bar'a tamamlar. Sürücü frene bastığında ise ana merkez basıncı (sürücü talebi) ile tekerlek silindiri basıncını karşılaştırır.",
                NormalSpecs = "• Akümülatör Normal Çalışma Basıncı: 135 bar – 185 bar (Yaklaşık 3.2 V – 4.1 V)\n• Pompa Devreye Girme (Cut-in) Eşiği: ~135 bar\n• Pompa Durma (Cut-out) Eşiği: ~175 bar\n• Kritik Düşük Basınç Alarmı (C1256): < 100 bar\n• Ana Merkez Basıncı (Pedal Bırakılmış): 0 bar (~0.50 V)",
                FailureSymptoms = "İç valf kaçağı veya akümülatör diyafram patlağında pompa her 5-10 saniyede bir 'vızzz' diye çalışır, C1256 / C1252 / C1253 kodu verir, kabinde kesintisiz uyarı düdüğü (Buzzer) öter ve fren pedalı sertleşir.",
                RelatedDtcs = new[] { "C1256", "C1252", "C1253", "C1246", "C1391" },
                HowToTest = "1. Araç READY modunda ve frene HİÇ basılmazken 'Accumulator Pressure' PID değerini 2 dakika izleyin.\n2. Basınç frene basılmadığı halde hızla düşüyor ve pompa 30 saniyede bir çalışıyorsa aktüatör iç valfi kaçırıyordur (C1391).",
                MapX = 0.32f,
                MapY = 0.42f
            });

            // ==================== KATEGORİ 7: TEKERLEK HIZ, DİREKSİYON VE GAZ PEDALI SENSÖRLERİ ====================
            list.Add(new SensorInfo
            {
                Id = "SNS-26",
                Name = "Aktif Tekerlek Hız Sensörleri (Active Wheel Speed Sensors - WSS)",
                EnglishName = "Active Magneto-Resistive (AMR) / Hall Wheel Speed Sensors (FL, FR, RL, RR)",
                SystemCategory = "6. Rejeneratif Fren & Şasi Sensörleri",
                VehicleZone = "5. Şasi, Tekerlekler & Şarj Portu",
                ExactLocation = "Her 4 tekerlek poryasının (Hub Bearing) arka kısmında, rulman keçesi içine gömülü çok kutuplu manyetik kodlayıcı halkaya (Magnetic Encoder Ring) 0.5–1.5 mm mesafede bakar.",
                SensorType = "2 Telli Aktif AMR (Anisotropic Magneto-Resistive) / Hall-Effect Akım Modülasyonlu (7 mA / 14 mA) Dijital Sensör",
                PinoutAndWiring = "2 Pinli Soket: Pin 1 = +12V Besleme (ABS ECU'dan), Pin 2 = Akım Darbe Sinyali / Dönüş.",
                WhatItDoes = "Tekerleklerin dönüş hızını **0 km/s'ye kadar** (ve ileri/geri dönüş yönünü) algılar. EV/HEV araçlarda rejeneratif frenleme sırasında ön/arka tekerleklerin kilitlenmesini önler; kaygan zeminde tekerlek kızakladığı an rejenerasyonu 5 ms içinde kesip ABS'yi devreye sokar.",
                HowItWorks = "Eski pasif endüktif sensörlerin aksine ABS beyninden +12V besleme alır. Tekerlek rulmanındaki N-S mıknatıs kutupları döndükçe sensör hattan çektiği akımı **7 mA (Düşük)** ve **14 mA (Yüksek)** arasında kare dalga olarak anahtarlar.",
                NormalSpecs = "• Besleme Gerilimi (Soket Takılıyken): 10.5 V – 12.0 V\n• Çıkış Akım Seviyeleri: 7 mA (Lojik 0) ve 14 mA (Lojik 1)\n• DMM Voltaj Okuması (Sinyal Hattında): ~0.7 V ile ~1.4 V arası kare dalga değişimi\n• UYARI: Aktif sensörlere asla klasik Ohmmetre ile direnç ölçümü yapmayın (iç mikroçip zarar görebilir)!",
                FailureSymptoms = "Arızalandığında sadece ABS/ESP yanmakla kalmaz; EV/HEV araçta **Rejeneratif Frenleme**, **Hız Sabitleyici (ACC)** ve **Yokuş Kalkış Desteği** anında devre dışı kalır.",
                RelatedDtcs = new[] { "C0200", "C0205", "C0210", "C0215", "C1464" },
                HowToTest = "1. Tarama cihazından 4 tekerleğin hızını (FL, FR, RL, RR) 20 km/s hızda karşılaştırın.\n2. Sensör ucuna yapışan metal talaşlarını temizleyin ve rulman manyetik halkasının sağlamlığını manyetik test kartıyla kontrol edin.",
                MapX = 0.22f,
                MapY = 0.14f
            });

            list.Add(new SensorInfo
            {
                Id = "SNS-27",
                Name = "Direksiyon Açısı (SAS), EPS Tork ve Gaz Pedalı Konum (APP) Sensörleri",
                EnglishName = "Steering Angle (SAS), EPS Torque & Accelerator Pedal Position (APP) Sensors",
                SystemCategory = "6. Rejeneratif Fren & Şasi Sensörleri",
                VehicleZone = "3. Kabin İçi & Kokpit (Pedal, Direksiyon & İklim)",
                ExactLocation = "SAS ve Tork sensörü direksiyon kolon mili üzerinde; APP (Gaz Pedalı Konum Sensörü) ise gaz pedalı braketinin üst kısmında.",
                SensorType = "Çok Turlu AMR/Optik Direksiyon Açı Sensörü + Burulma Çubuklu Hall Tork Sensörü + Çift Kanallı Hall Gaz Pedalı Sensörü",
                PinoutAndWiring = "APP Gaz Pedalı (6 Pin): Pin 1=+5V(VC1), Pin 2=VPA1 (Ana Sinyal), Pin 3=EPA1(GND), Pin 4=+5V(VC2), Pin 5=VPA2 (Doğrulama Sinyali = VPA1 + 0.8V), Pin 6=EPA2(GND).",
                WhatItDoes = "Gaz pedalı sensörü (APP) sürücünün istediği torku (veya tek-pedal sürüşte rejenerasyon miktarını) VCU'ya bildirir. Direksiyon açı ve tork sensörleri ise 12V elektrikli direksiyon (EPS) desteğini, virajda tork yönlendirmeyi (Torque Vectoring) ve rejeneratif stabiliteyi yönetir.",
                HowItWorks = "Gaz pedalında 2 bağımsız Hall sensörü vardır: VPA1 0.8V'tan 3.6V'a çıkarken, VPA2 tam 0.8V ofsetli olarak 1.6V'tan 4.4V'a çıkar. EPS tork sensörü ise direksiyon milindeki burulma çubuğunun (Torsion Bar) esneme açısını ölçer.",
                NormalSpecs = "• Gaz Pedalı Serbest (0%): VPA1 = 0.75 V – 0.85 V  |  VPA2 = 1.55 V – 1.65 V\n• Gaz Pedalı Tam Basılı (100%): VPA1 = 3.50 V – 3.80 V  |  VPA2 = 4.30 V – 4.60 V\n• Direksiyon Düz Konum Açısı: 0.0° ± 1.5°",
                FailureSymptoms = "APP kanallarından biri koparsa (P2122/P2127/P2138) araç gaz yemez ve 'Limp Home' (20 km/s sınırlı sürüş) moduna geçer. SAS kalibrasyonu bozulursa VSC/ESP ışığı yanar.",
                RelatedDtcs = new[] { "P2120", "P2122", "P2127", "P2138", "C1231", "C1511" },
                HowToTest = "1. Kontak açık (READY değilken) gaza yavaşça sonuna kadar basıp bırakırken VPA1 ve VPA2 voltajlarının birbirine paralel ve kesintisiz yükseldiğini doğrulayın.",
                MapX = 0.38f,
                MapY = 0.22f
            });

            // ==================== KATEGORİ 8: 12V YARDIMCI AKÜ (IBS) VE 48V MHEV SENSÖRLERİ ====================
            list.Add(new SensorInfo
            {
                Id = "SNS-28",
                Name = "12V AGM Akıllı Akü Sensörü (IBS) ve 48V MHEV Batarya Sensörü",
                EnglishName = "12V AGM Intelligent Battery Sensor (IBS) & 48V MHEV LIN/CAN Sensor",
                SystemCategory = "7. 12V AGM & 48V MHEV Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "12V yardımcı AGM/EFB akünün doğrudan **Negatif (-) Kutup Başı** kelepçesine entegre edilmiş mikroçip modülü (bazı hibritlerde sağ arka bagaj içinde).",
                SensorType = "100 µΩ Hassas Manganin Şönt + 16-Bit ADC + Dahili NTC Sıcaklık Sensörü + LIN-Bus Mikrodenetleyici",
                PinoutAndWiring = "2 Pinli Küçük Soket: Pin 1 = +12V Besleme (Akü + kutbundan 5A sigortalı ince tel), Pin 2 = LIN-Bus İletişim Hattı (Ana Gövde/HV ECU'ya). Şasi bağlantısı doğrudan akü (-) kutup kelepçesidir.",
                WhatItDoes = "EV/HEV araçlarda tüm yüksek gerilim kontaktörlerini kapatan, fren pompasını ve bilgisayarları besleyen hayati 12V akünün voltajını, giriş/çıkış akımını, sıcaklığını, Şarj Durumunu (%SoC) ve Sağlık Durumunu (%SoH) izler. Park halinde 12V akü zayıflarsa HV bataryayı otomatik uyandırıp DC-DC konvertörle 12V aküyü şarj ettirir (Aux Battery Saver).",
                HowItWorks = "Aküden geçen tüm akım kutup başındaki 100 µΩ şönt üzerinden geçer. İçindeki ASIC çip Ohm yasasıyla akımı, kutup sıcaklığını ve iç direnci hesaplayıp LIN-Bus üzerinden VCU ve DC-DC konvertöre bildirir.",
                NormalSpecs = "• Dinlenme Voltajı (Sağlıklı AGM): 12.5 V – 12.8 V\n• Uyku Modu Kaçak Akımı (Parasitic Draw): < 25 mA – 50 mA\n• LIN-Bus Sinyali: 0 V – 12 V Dijital Kare Dalga (19.2 kbps)",
                FailureSymptoms = "IBS soketi kırılır veya yeni 12V akü takıldığında BMS/IBS sıfırlaması yapılmazsa DC-DC konvertör sabit 14.0V acil emniyet (fail-safe) moduna geçer, '12V Battery Charging System Malfunction' uyarısı verir.",
                RelatedDtcs = new[] { "B15A0", "P0516", "P0517", "U1133" },
                HowToTest = "1. Tarama cihazından '12V Aux Battery Voltage / Current / Temp / SoC' değerlerini okuyun.\n2. UYARI: Takviye (Jump-Start) veya şarj cihazı eksi (-) kıskacını doğrudan akü kutbuna değil, IBS sensöründen sonraki şasi saplamasına bağlayın!",
                MapX = 0.18f,
                MapY = 0.44f
            });

            // ==================== KATEGORİ 9: HİBRİT İÇTEN YANMALI MOTOR (ICE - ATKINSON) SENSÖRLERİ ====================
            list.Add(new SensorInfo
            {
                Id = "SNS-29",
                Name = "Hibrit Motor (Atkinson ICE) CKP/CMP, MAF/MAP, Geniş Bant A/F ve VVT Sensörleri",
                EnglishName = "Hybrid ICE Crankshaft (CKP), Camshaft (CMP), MAF, Wideband Air-Fuel (A/F) & VVT-iE Sensors",
                SystemCategory = "8. Hibrit İçten Yanmalı Motor (ICE) Sensörleri",
                VehicleZone = "2. Ön Kaput Altı (İnvertör, Motor & eCVT)",
                ExactLocation = "İçten yanmalı motor bloğu (CKP), üst külbütör kapağı (CMP ve Elektrikli VVT-iE motoru), hava filtre boğazı (MAF) ve egzoz manifoldu (A/F Sensörü).",
                SensorType = "Hall-Effect Krank/Eksantrik Sensörleri + Sıcak Telli (Hot-Wire) MAF + 4 Hücreli Düzlemsel Geniş Bant A/F (Lambda) Sensörü",
                PinoutAndWiring = "CKP/CMP: 3 Pin (+5V, Sinyal, GND)  |  MAF+IAT: 5 Pin  |  Geniş Bant A/F: 4 Pin (AF+ = 3.3V, AF- = 3.0V, Isıtıcı HA, +B).",
                WhatItDoes = "Hibrit araçlarda içten yanmalı motor MG1 tarafından 1000 RPM'de sarsıntısız çalıştırılıp kapatılırken (Start-Stop) pistonların tam konumunu (CKP/CMP), emilen hava kütlesini (MAF) ve Atkinson çevrimi için emme subabının geç kapanma açısını (VVT-iE) kontrol eder.",
                HowItWorks = "MG1 motoru içten yanmalı motoru durdururken sarsıntı olmaması için CKP ve VVT sensörlerini kullanarak emme subaplarını açık bırakır (kompresyonu düşürür) ve krank milini bir sonraki çalıştırmaya en uygun açıda ( ~60° BTDC) park eder!",
                NormalSpecs = "• MAF Rölanti / Bakım Modu (1000 RPM): 1.8 – 3.2 g/sn\n• Geniş Bant A/F Sensörü Stokiyometrik (Lambda = 1.00): AF+ = 3.30 V, AF- = 3.00 V (Fark 0.30 V)\n• CKP / CMP Çıkışı: 0 V – 5.0 V temiz kare dalga",
                FailureSymptoms = "CKP, MAF veya yakıt basıncı bozulursa MG1 içten yanmalı motoru çevirir fakat ateşleme/yanma gerçekleşmez; **P0A0F (Engine Failed to Start)** ve **P3190 (Poor Engine Power)** kodları oluşur ve HV batarya hızla tükenir!",
                RelatedDtcs = new[] { "P0A0F", "P3190", "P3191", "P0101", "P0335", "P0011" },
                HowToTest = "1. P0A0F veya P3190 kodunda sakın hemen HV bataryayı suçlamayın! Aracı 'Maintenance Mode' (Bakım Modu) içine alıp MAF değerini (g/sn), yakıt basıncını (3.5 bar) ve boğaz kelebeği temizliğini kontrol edin.",
                MapX = 0.19f,
                MapY = 0.36f
            });

            // ==================== KATEGORİ 10: ADAS, ÇARPIŞMA (G-SENSÖRÜ), AVAS VE FCEV HİDROJEN SENSÖRLERİ ====================
            list.Add(new SensorInfo
            {
                Id = "SNS-30",
                Name = "ADAS (77 GHz Radar, Kamera, SONAR), Çarpışma (HV Kesme) ve FCEV H2 Kaçak Sensörleri",
                EnglishName = "ADAS 77 GHz Radar / Camera, Crash Impact G-Sensor (HV Shutoff) & FCEV Hydrogen (H2) Sensor",
                SystemCategory = "9. ADAS, Çarpışma Güvenliği & FCEV Sensörleri",
                VehicleZone = "1. Ön Tampon & Panjur (ADAS, Radar & Çarpışma)",
                ExactLocation = "77 GHz Radar ön logo arkasında; Kamera ön cam üstünde; Çarpışma G-Sensörleri ön şasi kolları ve orta tünelde (SRS ECU); FCEV Hidrojen sensörleri ise yakıt hücresi üstü ve 700 bar tank valflerinde.",
                SensorType = "77 GHz FMCW Milimetre Dalga Radar + MEMS İvmeölçer (G-Sensor) + Katalitik Platin Telli Hidrojen (H2) Sensörü",
                PinoutAndWiring = "SRS Çarpışma Çıkışı -> BMS / BDU Pyro-Fuse ve Ana Kontaktör Kesme Hattı (Hardwired + CAN).\n77 GHz Radar / Kamera: Özel CAN-FD / Ethernet + +12V + GND.",
                WhatItDoes = "1) **Çarpışma (SRS G-Sensörü):** Kaza anında hava yastıkları açılmasa bile darbe eşiğini algılayarak 2 milisaniyede Pyro-Fuse'u patlatır ve HV kontaktörlerini açar.\n2) **ADAS Radar/Kamera:** Öndeki araçla mesafeyi ölçüp Akıllı Rejeneratif Frenlemeyi (Smart Regen) otomatik ayarlar.\n3) **FCEV Hidrojen Sensörü:** Havadaki H2 oranını ölçer (%1 H2'de uyarı, %2 H2'de tank solenoidlerini kapatır).",
                HowItWorks = "77 GHz radar elektromanyetik dalga gönderip yansıma süresinden ve Doppler kaymasından öndeki aracın mesafe ve hızını bulur. SRS MEMS ivmeölçer ise ani yavaşlamada (>5G-15G) kapasitif kütle kaymasıyla HV kesme sinyali (Deployment Signal) üretir.",
                NormalSpecs = "• SRS Çarpışma Kaydı Yokken: 'HV Cut-Off / Crash Event = Normal (0)'\n• FCEV Hidrojen Konsantrasyonu: %0.00 H2 (Patlama alt sınırı LEL = %4.0; Araç Kesme Sınırı = %1.5–%2.0 H2)\n• 77 GHz Radar Hizalama Sapması: Yatay/Dikey < ±0.5°",
                FailureSymptoms = "Küçük bir tampon kazasından sonra bile SRS çarpışma sensörü 'Crash Event' kaydettiyse HV batarya kilitlenir (P0A0F / B1650 / P1609) ve tarama cihazıyla 'Crash HV Shut-off Reset' yapılmadan araç çalışmaz.",
                RelatedDtcs = new[] { "B1650", "P1609", "P0A0D", "C1A10", "P3180" },
                HowToTest = "1. Kaza sonrası enerji vermeden önce 1000V Megohmmetre ile HV izolasyonunun sağlam (>10 MΩ) olduğunu doğrulayın.\n2. Ön tampon veya ön cam söküldüğünde ADAS hedef panosu ile statik/dinamik radar-kamera kalibrasyonu yapın.",
                MapX = 0.08f,
                MapY = 0.36f
            });
        }
    }

    public class SensorsEncyclopediaControl : Panel
    {
        private ComboBox _cmbCategory;
        private ComboBox _cmbZone;
        private TextBox _txtSearch;
        private ListBox _lstSensors;
        private List<SensorInfo> _filteredSensors = new List<SensorInfo>();
        private SensorInfo _selectedSensor;
        private SensorInfo _hoveredSensor;
        private DoubleBufferedPanel _mapCanvas;
        private RichTextBox _rtbSensor;
        private Dictionary<string, RectangleF> _sensorHitBoxes = new Dictionary<string, RectangleF>();

        public SensorsEncyclopediaControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = AppTheme.BgCanvas;
            BuildUi();
            PopulateSensors();
        }

        public void ApplyZoom(float zoom)
        {
            if (_rtbSensor != null && !_rtbSensor.IsDisposed)
            {
                try { _rtbSensor.ZoomFactor = zoom; } catch { }
            }
        }

        private void BuildUi()
        {
            SplitContainer split = AppTheme.CreateCleanSplit(Orientation.Vertical, 345, 10);

            CardPanel leftCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                Padding = new Padding(1)
            };

            Panel filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 152,
                BackColor = AppTheme.BgSubtle,
                Padding = new Padding(12, 8, 12, 8)
            };
            filterPanel.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Border, 1f))
                    e.Graphics.DrawLine(p, 0, filterPanel.Height - 1, filterPanel.Width, filterPanel.Height - 1);
            };

            Label lblCat = new Label
            {
                Text = "1. Sistem Kategorisi",
                ForeColor = AppTheme.AccentText,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                Location = new Point(12, 7),
                AutoSize = true
            };

            _cmbCategory = new ComboBox
            {
                Location = new Point(12, 26),
                Width = 318,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            AppTheme.StyleComboBox(_cmbCategory);
            _cmbCategory.Items.Add("TÜM SİSTEM KATEGORİLERİ (30 Sensör)");
            foreach (var cat in AppDatabase.Sensors.Select(s => s.SystemCategory).Distinct())
                _cmbCategory.Items.Add(cat);
            _cmbCategory.SelectedIndex = 0;

            Label lblZone = new Label
            {
                Text = "2. Araç Bölgesi",
                ForeColor = AppTheme.Teal,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                Location = new Point(12, 54),
                AutoSize = true
            };

            _cmbZone = new ComboBox
            {
                Location = new Point(12, 73),
                Width = 318,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            AppTheme.StyleComboBox(_cmbZone);
            _cmbZone.Items.Add("TÜM ARAÇ BÖLGELERİ (Tam Konum Haritası)");
            foreach (var z in AppDatabase.Sensors.Select(s => s.VehicleZone).Distinct())
                _cmbZone.Items.Add(z);
            _cmbZone.SelectedIndex = 0;

            Label lblSearch = new Label
            {
                Text = "Sensör Adı, Pin veya DTC Ara",
                ForeColor = AppTheme.TextSecondary,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                Location = new Point(12, 102),
                AutoSize = true
            };

            _txtSearch = new TextBox
            {
                Location = new Point(12, 121),
                Width = 318,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            AppTheme.StyleTextBox(_txtSearch);

            filterPanel.Controls.AddRange(new Control[] { lblCat, _cmbCategory, lblZone, _cmbZone, lblSearch, _txtSearch });

            _lstSensors = new ListBox { Dock = DockStyle.Fill };
            AppTheme.StyleListBox(_lstSensors, 34);

            leftCard.Controls.Add(_lstSensors);
            leftCard.Controls.Add(filterPanel);
            split.Panel1.Controls.Add(leftCard);

            _mapCanvas = new DoubleBufferedPanel
            {
                Dock = DockStyle.Top,
                Height = 272,
                BackColor = AppTheme.BgCanvas,
                Cursor = Cursors.Hand
            };
            _mapCanvas.Paint += OnMapCanvasPaint;
            _mapCanvas.MouseClick += OnMapCanvasMouseClick;
            _mapCanvas.MouseMove += OnMapCanvasMouseMove;

            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = AppTheme.BgCanvas };
            CardPanel readerHost = AppTheme.CreateReaderHost(out _rtbSensor);

            split.Panel2.Controls.Add(readerHost);
            split.Panel2.Controls.Add(spacer);
            split.Panel2.Controls.Add(_mapCanvas);

            _cmbCategory.SelectedIndexChanged += (s, e) => PopulateSensors();
            _cmbZone.SelectedIndexChanged += (s, e) => PopulateSensors();
            _txtSearch.TextChanged += (s, e) => PopulateSensors();
            _lstSensors.SelectedIndexChanged += (s, e) =>
            {
                int idx = _lstSensors.SelectedIndex;
                if (idx >= 0 && idx < _filteredSensors.Count)
                {
                    _selectedSensor = _filteredSensors[idx];
                    RenderSelectedSensor(_selectedSensor);
                    _mapCanvas.Invalidate();
                }
            };

            this.Controls.Add(split);
        }

        private void PopulateSensors()
        {
            _lstSensors.Items.Clear();
            string cat = _cmbCategory.SelectedIndex <= 0 ? null : _cmbCategory.SelectedItem.ToString();
            string zone = _cmbZone.SelectedIndex <= 0 ? null : _cmbZone.SelectedItem.ToString();
            string q = (_txtSearch.Text ?? "").Trim().ToLowerInvariant();

            _filteredSensors = AppDatabase.Sensors.Where(s =>
                (cat == null || s.SystemCategory == cat) &&
                (zone == null || s.VehicleZone == zone) &&
                (string.IsNullOrEmpty(q) ||
                 (s.Id + " " + s.Name + " " + s.EnglishName + " " + s.ExactLocation + " " + s.WhatItDoes + " " +
                  string.Join(" ", s.RelatedDtcs ?? new string[0])).ToLowerInvariant().Contains(q))
            ).ToList();

            foreach (var s in _filteredSensors)
                _lstSensors.Items.Add("📡 " + s.Id.Replace("SNS-", "#") + " — " + s.Name);

            if (_lstSensors.Items.Count > 0)
            {
                _lstSensors.SelectedIndex = 0;
            }
            else
            {
                _selectedSensor = null;
                _rtbSensor.Clear();
                _mapCanvas.Invalidate();
            }
        }

        private void OnMapCanvasMouseMove(object sender, MouseEventArgs e)
        {
            SensorInfo found = null;
            foreach (var kv in _sensorHitBoxes)
            {
                if (kv.Value.Contains(e.Location))
                {
                    found = AppDatabase.Sensors.FirstOrDefault(x => x.Id == kv.Key);
                    break;
                }
            }
            if (found != _hoveredSensor)
            {
                _hoveredSensor = found;
                _mapCanvas.Invalidate();
            }
        }

        private void OnMapCanvasMouseClick(object sender, MouseEventArgs e)
        {
            foreach (var kv in _sensorHitBoxes)
            {
                if (kv.Value.Contains(e.Location))
                {
                    SensorInfo clicked = AppDatabase.Sensors.FirstOrDefault(x => x.Id == kv.Key);
                    if (clicked != null)
                    {
                        int idx = _filteredSensors.IndexOf(clicked);
                        if (idx >= 0)
                        {
                            _lstSensors.SelectedIndex = idx;
                        }
                        else
                        {
                            _cmbCategory.SelectedIndex = 0;
                            _cmbZone.SelectedIndex = 0;
                            _txtSearch.Text = "";
                            PopulateSensors();
                            int newIdx = _filteredSensors.IndexOf(clicked);
                            if (newIdx >= 0) _lstSensors.SelectedIndex = newIdx;
                        }
                    }
                    break;
                }
            }
        }

        private void OnMapCanvasPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            int w = _mapCanvas.Width;
            int h = _mapCanvas.Height;
            g.Clear(AppTheme.BgCanvas);
            if (w < 120 || h < 100) return;

            _sensorHitBoxes.Clear();

            int mapW = (int)(w * 0.60f);
            int cardX = mapW + 10;
            int cardW = Math.Max(120, w - cardX);

            // Sol Kart: Tıklanabilir Araç Röntgen Sensör Haritası
            Rectangle mapRect = new Rectangle(0, 0, Math.Max(120, mapW), h - 2);
            using (SolidBrush bg = new SolidBrush(AppTheme.BgSurface))
            using (Pen border = new Pen(AppTheme.Border, 1f))
            {
                g.FillRectangle(bg, mapRect);
                g.DrawRectangle(border, mapRect);
            }

            using (Font fHeader = new Font("Segoe UI", 8.8f, FontStyle.Bold))
            using (SolidBrush bHeader = new SolidBrush(AppTheme.Accent))
            {
                g.DrawString("🚗 TIKLANABİLİR ARAÇ SENSÖR HARİTASI (Noktaya Tıklayın)", fHeader, bHeader, mapRect.X + 12, mapRect.Y + 8);
            }

            Rectangle carArea = new Rectangle(mapRect.X + 18, mapRect.Y + 32, Math.Max(100, mapRect.Width - 36), Math.Max(80, mapRect.Height - 58));

            using (Pen gridPen = new Pen(AppTheme.Border, 1f))
            {
                for (int gx = carArea.Left; gx < carArea.Right; gx += 32)
                    g.DrawLine(gridPen, gx, carArea.Top, gx, carArea.Bottom);
                for (int gy = carArea.Top; gy < carArea.Bottom; gy += 32)
                    g.DrawLine(gridPen, carArea.Left, gy, carArea.Right, gy);
            }

            int carX = carArea.X + (int)(carArea.Width * 0.05f);
            int carY = carArea.Y + (int)(carArea.Height * 0.10f);
            int carW = (int)(carArea.Width * 0.90f);
            int carH = (int)(carArea.Height * 0.80f);

            using (SolidBrush wheelBrush = new SolidBrush(AppTheme.BorderStrong))
            using (Pen wheelPen = new Pen(AppTheme.TextSecondary, 1.5f))
            {
                int ww = (int)(carW * 0.13f);
                int wh = (int)(carH * 0.16f);
                Rectangle rFL = new Rectangle(carX + (int)(carW * 0.12f), carY - wh / 2, ww, wh);
                Rectangle rFR = new Rectangle(carX + (int)(carW * 0.12f), carY + carH - wh / 2, ww, wh);
                Rectangle rRL = new Rectangle(carX + (int)(carW * 0.72f), carY - wh / 2, ww, wh);
                Rectangle rRR = new Rectangle(carX + (int)(carW * 0.72f), carY + carH - wh / 2, ww, wh);
                foreach (var wr in new[] { rFL, rFR, rRL, rRR })
                {
                    g.FillRectangle(wheelBrush, wr);
                    g.DrawRectangle(wheelPen, wr);
                }
            }

            using (SolidBrush bodyBrush = new SolidBrush(AppTheme.BgSubtle))
            using (Pen bodyPen = new Pen(AppTheme.Accent, 1.8f))
            {
                g.FillRectangle(bodyBrush, carX, carY, carW, carH);
                g.DrawRectangle(bodyPen, carX, carY, carW, carH);
            }

            Rectangle zFront = new Rectangle(carX + 4, carY + 8, (int)(carW * 0.08f), carH - 16);
            Rectangle zHood = new Rectangle(carX + (int)(carW * 0.10f), carY + 10, (int)(carW * 0.23f), carH - 20);
            Rectangle zCabin = new Rectangle(carX + (int)(carW * 0.34f), carY + 10, (int)(carW * 0.15f), carH - 20);
            Rectangle zPack = new Rectangle(carX + (int)(carW * 0.50f), carY + 14, (int)(carW * 0.28f), carH - 28);
            Rectangle zRear = new Rectangle(carX + (int)(carW * 0.79f), carY + 10, (int)(carW * 0.19f), carH - 20);

            DrawZoneBox(g, zFront, Color.FromArgb(147, 51, 234), "ÖN RADAR");
            DrawZoneBox(g, zHood, AppTheme.Accent, "ÖN KAPUT (PCU/MG/eCVT)");
            DrawZoneBox(g, zCabin, AppTheme.Success, "KABİN/PEDAL");
            DrawZoneBox(g, zPack, AppTheme.HvOrange, "HV BATARYA & BDU");
            DrawZoneBox(g, zRear, AppTheme.Warning, "ŞARJ / ARKA");

            using (Pen hvPen = new Pen(AppTheme.HvOrange, 2.8f))
            {
                int midY = carY + carH / 2;
                g.DrawLine(hvPen, zPack.Left, midY, zHood.Right, midY);
            }

            using (Font fNum = new Font("Segoe UI", 6.8f, FontStyle.Bold))
            {
                foreach (var s in AppDatabase.Sensors)
                {
                    bool isSelected = (_selectedSensor != null && _selectedSensor.Id == s.Id);
                    bool isHovered = (_hoveredSensor != null && _hoveredSensor.Id == s.Id);
                    bool inFilter = _filteredSensors.Contains(s);

                    float px = carArea.X + s.MapX * carArea.Width;
                    float py = carArea.Y + ((s.MapY - 0.10f) / 0.50f) * carArea.Height;
                    py = Math.Max(carArea.Top + 10, Math.Min(carArea.Bottom - 10, py));

                    float rad = isSelected ? 10.5f : (isHovered ? 9.5f : 7.5f);
                    RectangleF hit = new RectangleF(px - rad - 2, py - rad - 2, (rad + 2) * 2, (rad + 2) * 2);
                    _sensorHitBoxes[s.Id] = hit;

                    if (isSelected)
                    {
                        using (Pen glowPen = new Pen(AppTheme.Warning, 2.5f))
                            g.DrawEllipse(glowPen, px - 14, py - 14, 28, 28);
                    }

                    Color dotColor = isSelected
                        ? AppTheme.HvOrange
                        : (isHovered ? AppTheme.Warning : (inFilter ? AppTheme.Accent : AppTheme.TextSecondary));

                    using (SolidBrush sb = new SolidBrush(dotColor))
                        g.FillEllipse(sb, px - rad, py - rad, rad * 2, rad * 2);

                    using (Pen ring = new Pen(Color.White, 1.4f))
                        g.DrawEllipse(ring, px - rad, py - rad, rad * 2, rad * 2);

                    string numStr = s.Id.Replace("SNS-", "");
                    SizeF sz = g.MeasureString(numStr, fNum);
                    using (SolidBrush tb = new SolidBrush(Color.White))
                        g.DrawString(numStr, fNum, tb, px - sz.Width / 2, py - sz.Height / 2);
                }
            }

            SensorInfo active = _hoveredSensor ?? _selectedSensor;
            if (active != null)
            {
                string locBanner = string.Format("📍 [{0}] {1}  ➔  {2}", active.Id, active.Name, active.VehicleZone);
                using (Font fLoc = new Font("Segoe UI", 8.2f, FontStyle.Bold))
                using (SolidBrush bLoc = new SolidBrush(AppTheme.AccentText))
                {
                    g.DrawString(locBanner, fLoc, bLoc, mapRect.X + 12, mapRect.Bottom - 22);
                }
            }

            // Sağ Kart: Soket Pin-Out Kartı
            Rectangle cardRect = new Rectangle(cardX, 0, cardW - 1, h - 2);
            using (SolidBrush bg = new SolidBrush(AppTheme.BgSurface))
            using (SolidBrush topBar = new SolidBrush(AppTheme.Accent))
            using (Pen border = new Pen(AppTheme.Border, 1f))
            {
                g.FillRectangle(bg, cardRect);
                g.FillRectangle(topBar, cardRect.X, cardRect.Y, cardRect.Width, 3);
                g.DrawRectangle(border, cardRect);
            }

            if (_selectedSensor != null)
            {
                DrawPinoutCard(g, cardRect, _selectedSensor);
            }
        }

        private void DrawZoneBox(Graphics g, Rectangle r, Color c, string label)
        {
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(AppTheme.IsDarkMode ? 32 : 24, c)))
                g.FillRectangle(fill, r);
            using (Pen p = new Pen(Color.FromArgb(140, c), 1f))
            {
                p.DashStyle = DashStyle.Dash;
                g.DrawRectangle(p, r);
            }
            using (Font f = new Font("Segoe UI", 6.5f, FontStyle.Bold))
            using (SolidBrush b = new SolidBrush(c))
            {
                g.DrawString(label, f, b, r.X + 3, r.Y + 2);
            }
        }

        private void DrawPinoutCard(Graphics g, Rectangle r, SensorInfo s)
        {
            using (Font fTitle = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 8f, FontStyle.Bold))
            using (Font fBody = new Font("Segoe UI", 8f, FontStyle.Regular))
            using (SolidBrush bAccent = new SolidBrush(AppTheme.Accent))
            using (SolidBrush bTeal = new SolidBrush(AppTheme.Teal))
            using (SolidBrush bGreen = new SolidBrush(AppTheme.SuccessText))
            using (SolidBrush bWarn = new SolidBrush(AppTheme.WarningText))
            using (SolidBrush bText = new SolidBrush(AppTheme.TextBody))
            using (SolidBrush bDanger = new SolidBrush(AppTheme.DangerText))
            {
                g.DrawString("🔌 SOKET PİN-OUT KARTI — [" + s.Id + "]", fTitle, bAccent, r.X + 12, r.Y + 8);
                g.DrawString("Tip: " + s.SensorType, fSub, bTeal, new RectangleF(r.X + 12, r.Y + 27, r.Width - 24, 30));

                Rectangle connBox = new Rectangle(r.X + 12, r.Y + 58, Math.Max(60, r.Width - 24), 52);
                using (SolidBrush cb = new SolidBrush(AppTheme.BgSubtle))
                using (Pen cp = new Pen(AppTheme.BorderStrong, 1.4f))
                using (Pen latchPen = new Pen(AppTheme.Accent, 1.5f))
                {
                    g.FillRectangle(cb, connBox);
                    g.DrawRectangle(cp, connBox);
                    g.DrawRectangle(latchPen, connBox.X + connBox.Width / 2 - 18, connBox.Y - 5, 36, 5);
                }

                int pinCount = s.PinoutAndWiring.Contains("6 Pin") ? 6 : (s.PinoutAndWiring.Contains("4 Pin") ? 4 : (s.PinoutAndWiring.Contains("3 Pin") ? 3 : 2));
                int spacing = Math.Min(54, Math.Max(18, (connBox.Width - 30) / Math.Max(1, pinCount)));
                int startX = connBox.X + (connBox.Width - (pinCount * spacing)) / 2;
                for (int i = 0; i < pinCount; i++)
                {
                    Rectangle pRect = new Rectangle(startX + i * spacing + 4, connBox.Y + 11, Math.Max(12, spacing - 10), 28);
                    using (SolidBrush pb = new SolidBrush(AppTheme.AccentSoft))
                    using (Pen pp = new Pen(AppTheme.Accent, 1.2f))
                    {
                        g.FillRectangle(pb, pRect);
                        g.DrawRectangle(pp, pRect);
                    }
                    g.DrawString("P" + (i + 1), fSub, bAccent, pRect.X + 4, pRect.Y + 6);
                }

                g.DrawString("📌 Pin Bağlantısı:", fSub, bWarn, r.X + 12, r.Y + 116);
                g.DrawString(s.PinoutAndWiring, fBody, bText, new RectangleF(r.X + 12, r.Y + 133, r.Width - 24, 48));

                g.DrawString("✅ Kritik Referans & DTC:", fSub, bGreen, r.X + 12, r.Y + 183);
                string firstSpec = (s.NormalSpecs ?? "").Replace("\n", "  |  ");
                g.DrawString(firstSpec, fBody, bText, new RectangleF(r.X + 12, r.Y + 200, r.Width - 24, 36));

                string dtcText = "🚨 İlgili DTC: " + string.Join(", ", s.RelatedDtcs ?? new string[0]);
                g.DrawString(dtcText, fSub, bDanger, new RectangleF(r.X + 12, r.Bottom - 22, r.Width - 24, 18));
            }
        }

        private void RenderSelectedSensor(SensorInfo s)
        {
            _rtbSensor.Clear();
            if (s == null) return;

            AppTheme.AppendTitle(_rtbSensor, "📡 [" + s.Id + "] " + s.Name + "\n");
            AppTheme.AppendSubtitle(_rtbSensor, s.EnglishName + "  •  " + s.SystemCategory + "  •  " + s.VehicleZone + "\n\n");
            AppTheme.AppendDivider(_rtbSensor);

            AppTheme.AppendSectionHeader(_rtbSensor, "📍 1. ARAÇ ÜZERİNDEKİ KONUMU\n", AppTheme.Warning);
            AppTheme.AppendCallout(_rtbSensor, s.ExactLocation + "\n\n", AppTheme.TextPrimary, true);

            AppTheme.AppendSectionHeader(_rtbSensor, "🎯 2. SİSTEMDEKİ GÖREVİ\n", AppTheme.Success);
            AppTheme.AppendBody(_rtbSensor, s.WhatItDoes + "\n\n");

            AppTheme.AppendSectionHeader(_rtbSensor, "⚙️ 3. ÇALIŞMA PRENSİBİ & SENSÖR TEKNOLOJİSİ\n", AppTheme.Accent);
            AppTheme.AppendBadgeLine(_rtbSensor, "   • Sensör Tipi: " + s.SensorType + "\n", AppTheme.TextSecondary);
            AppTheme.AppendBody(_rtbSensor, s.HowItWorks + "\n\n");

            AppTheme.AppendSectionHeader(_rtbSensor, "🔌 4. SOKET PİN-OUT & TESİSAT\n", AppTheme.AccentText);
            AppTheme.AppendCallout(_rtbSensor, s.PinoutAndWiring + "\n\n", AppTheme.AccentText, false);

            AppTheme.AppendSectionHeader(_rtbSensor, "📏 5. NORMAL ÖLÇÜM DEĞERLERİ\n", AppTheme.Success);
            AppTheme.AppendCallout(_rtbSensor, s.NormalSpecs + "\n\n", AppTheme.SuccessText, false);

            AppTheme.AppendSectionHeader(_rtbSensor, "🚨 6. ARIZA BELİRTİLERİ VE İLGİLİ DTC KODLARI\n", AppTheme.Danger);
            AppTheme.AppendBadgeLine(_rtbSensor, "   • İlgili Kodlar: " + string.Join(", ", s.RelatedDtcs ?? new string[0]) + "\n", AppTheme.DangerText);
            AppTheme.AppendCallout(_rtbSensor, s.FailureSymptoms + "\n\n", AppTheme.DangerText, false);

            AppTheme.AppendSectionHeader(_rtbSensor, "🛠️ 7. ADIM ADIM TEST PROSEDÜRÜ\n", AppTheme.Teal);
            AppTheme.AppendBody(_rtbSensor, s.HowToTest + "\n");

            AppTheme.FinalizeReader(_rtbSensor, _rtbSensor.ZoomFactor);
        }
    }
}
