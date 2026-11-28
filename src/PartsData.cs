using System;
using System.Collections.Generic;

namespace EvHevMasterApp
{
    public static class PartsData
    {
        public static void Load(List<PartInfo> list)
        {
            // 1. HV GÜVENLİK VE BATARYA BİLEŞENLERİ
            list.Add(new PartInfo
            {
                Id = "PART-SMR",
                Name = "Sistem Ana Röleleri (SMR 1, SMR 2, SMR 3 / Kontaktörler)",
                EnglishName = "System Main Relays (SMR / High-Voltage Contactors)",
                SystemCategory = "1. HV Güvenlik ve Batarya Sistemi",
                ChapterNumber = 10,
                Location = "HV Batarya Paketi içerisindeki Elektronik Birim (BJB / Junction Block) üzerinde",
                DiagramType = "HV_BATTERY_BMS",
                WhatItDoes = "Kontak kapatıldığında, kaza/hava yastığı açılması durumunda veya izolasyon kaçağı algılandığında yüksek gerilimi (200V–800V DC) batarya kutusunun içine hapsederek araç gövdesine giden turuncu kabloların enerjisini tamamen keser. Araç çalıştırıldığında (READY) ise Ön Şarj (Pre-charge) sırasıyla güvenli şekilde gücü invertöre bağlar.",
                HowItWorks = "12V yardımcı aküden beslenen elektromanyetik bobinli, vakumlu veya gaz dolgulu ark söndürmeli yüksek akım kontaktörleridir. Sistemde 3 adet SMR bulunur:\n" +
                    "• SMR 1 (SMRB - Pozitif Ana Röle): Pozitif HV hattını açar/kapatır.\n" +
                    "• SMR 2 (SMRG - Negatif Ana Röle): Negatif HV hattını açar/kapatır.\n" +
                    "• SMR 3 (SMRP - Ön Şarj Rölesi): Kendisine seri bağlı bir 'Ön Şarj Direnci (Pre-charge Resistor)' ile birlikte çalışır.\n" +
                    "Çalıştırma Sırası: (1) Önce SMR 1 ve SMR 3 kapanır; akım Ön Şarj Direnci üzerinden yavaşça akarak invertör kapasitörlerini ark oluşturmadan doldurur. (2) İnvertör voltajı batarya voltajının %90-95'ine ulaşınca SMR 2 kapanır ve SMR 3 açılır.",
                InternalStructure = "12V kontrol bobini (~12–30 Ω), yay yüklü gümüş-alaşımlı yüksek akım kontakları, ark söndürme odası ve seri bağlı seramik Ön Şarj Direnci (~20–40 Ω).",
                NormalValues = "• Bobin Direnci: ~12 Ω – 35 Ω (12V uygulandığında net 'KLİK' sesi gelmeli)\n• Kapalı Kontak Direnci: < 0.1 Ω (Miliohm seviyesinde)\n• Açık Kontak İzolasyonu: > 10 MΩ\n• Ön Şarj Direnci: ~20 Ω – 40 Ω (Modeline göre)",
                FailureSymptoms = "• Kontaklar ark nedeniyle birbirine kaynarsa (yapışırsa): Kontak kapatılsa bile HV kesilmez, P0AA1 / P0AA4 (SMR Stuck Closed) kodu verir ve bir sonraki seferde araç READY olmaz.\n• Röle kapanmazsa veya Ön Şarj Direnci yanarsa: Araç kesinlikle READY moduna geçmez, gösterge panelinde 'Check Hybrid System' yazar ve P0A94 / P3004 / P0AA0 / P0AA2 kodu verir.",
                RelatedDtcs = new[] { "P0AA0", "P0AA1", "P0AA2", "P0AA4", "P0A94", "P3004" },
                HowToTest = "1) Tarama cihazıyla 'Active Test' menüsünden SMR rölelerini sırayla açıp kapatarak klik sesini ve invertör voltaj yükselişini (VL/VH) izleyin.\n2) 4 adımlı HV güç kesme prosedürünü uyguladıktan sonra röle uçlarında 12V yokken kontaklar arasında süreklilik (yapışma) testi yapın (Sonsuz Ohm / OL olmalı).\n3) Ön şarj direncinin ohm değerini ölçün; açık devre (OL) ise direnç yanmıştır.",
                HowToRepairOrReplace = "Kaynamış veya kararmış SMR kontaktörü asla zımparalanıp tekrar kullanılmaz! HV batarya bağlantı bloğundaki (Junction Block) SMR grubu ve ön şarj direnci takım olarak değiştirilir."
            });

            list.Add(new PartInfo
            {
                Id = "PART-MSD",
                Name = "HV Servis Fişi (Service Plug / Manual Service Disconnect - MSD)",
                EnglishName = "High-Voltage Service Plug / Manual Service Disconnect (MSD)",
                SystemCategory = "1. HV Güvenlik ve Batarya Sistemi",
                ChapterNumber = 1,
                Location = "HV Batarya Paketi üzerinde (Bagaj tabanı, arka koltuk arkası veya orta konsol/taban altında)",
                DiagramType = "HV_SAFETY",
                WhatItDoes = "Teknisyenin yüksek gerilim sisteminde güvenli çalışabilmesi için HV batarya paketini elektriksel olarak tam ortadan ikiye bölen manuel devre kesicidir. Ayrıca içinde ana yüksek akım HV sigortasını ve HVIL güvenlik kilidi köprüsünü barındırır.",
                HowItWorks = "Servis fişi iki aşamalı (veya üç aşamalı) güvenlik mandalına sahiptir:\n" +
                    "1) Mandal kolu ilk kaldırıldığında HV güç tırnakları henüz ayrılmadan önce içindeki küçük 'HVIL (Güvenlik Kilidi) Kamışı' ayrılır. Bu sayede araç açık unutulmuş olsa bile SMR kontaktörleri anında açılarak teknisyenin elinde yüksek voltaj arkı patlaması engellenir.\n" +
                    "2) Fiş çekildiğinde seri bağlı batarya modül dizisi tam ortadan ayrılır (Örn: 201.6V'luk batarya iki ayrı 100.8V'luk açık devreye bölünür).\n" +
                    "3) Gövdesi içinde ayrıca 125A – 250A'lik ana yüksek gerilim kartuş sigortası bulunur.",
                InternalStructure = "Turuncu yalıtkan gövde, iki adet kalın bakır yüksek akım bıçağı, dahili yüksek akım seramik HV sigortası (125A-250A) ve 2 pinli düşük voltajlı HVIL kısa devre köprüsü.",
                NormalValues = "• Ana HV Bıçakları Arası Direnç (Sigorta sağlamken): < 0.2 Ω (0.0 Ω)\n• HVIL Pinleri Arası Direnç (Mandal tam kilitliyken): < 0.5 Ω",
                FailureSymptoms = "• Bakım sonrası servis fişi takılırken kol tam aşağı sürülüp 'KLİK' sesiyle kilitlenmezse HVIL devresi açık kalır -> Araç kesinlikle READY olmaz, P0A0D (High Voltage System Interlock Circuit High) kodu verir!\n• İçindeki ana HV sigorta atarsa -> Araç tamamen enerjisiz kalır, READY olmaz.",
                RelatedDtcs = new[] { "P0A0D", "P0A0E", "P0A95" },
                HowToTest = "Sınıf 0 HV eldiven giyerek fişi çıkarın. DMM Ohm kademesinde iki ana bakır bıçak arasında süreklilik ölçün (OL çıkarsa içindeki ana HV sigorta atmıştır). Ayrıca mandalı kilitli konuma getirip küçük HVIL pinleri arasında süreklilik ölçün.",
                HowToRepairOrReplace = "Sadece Sınıf 0 HV eldivenle sökülüp takılır! Takarken: (1) Fişi yuvasına oturtun, (2) Kolu 90 derece kapatın, (3) Kolu aşağı/yana doğru sonuna kadar KAYDIRARAK (Slide) kilitlendiğinden emin olun! (En yaygın teknisyen hatası 3. adımı unutmaktır)."
            });

            list.Add(new PartInfo
            {
                Id = "PART-HVIL",
                Name = "Yüksek Gerilim Güvenlik Kilit Döngüsü (HVIL / Safety Interlock Loop)",
                EnglishName = "High-Voltage Interlock Loop (HVIL)",
                SystemCategory = "1. HV Güvenlik ve Batarya Sistemi",
                ChapterNumber = 1,
                Location = "Servis Fişi, İnvertör Kapağı, HV Klima Kompresörü ve Ana HV Konektörler boyunca uzanan seri döngü",
                DiagramType = "HV_SAFETY",
                WhatItDoes = "Yüksek gerilim bileşenlerinin kapaklarının ve turuncu HV soketlerinin tamamının yerinde ve tam kilitli olduğunu denetleyen düşük voltajlı (5V veya 12V / 88 Hz PWM) elektronik emniyet devresidir.",
                HowItWorks = "HV kontrol modülü (ECU) bu ince kablo döngüsünün bir ucundan düşük voltajlı bir sinyal (DC 5V/12V veya kare dalga darbe sinyali) gönderir. Sinyal sırasıyla İnvertör üst kapağındaki mikro-anahtardan, HV Servis Fişinden, HV Klima Kompresörü soketinden ve batarya kapağından geçerek ECU'ya geri döner. Herhangi bir kapak açılırsa veya soket gevşerse döngü kesilir ve ECU milisaniyeler içinde SMR rölelerini açarak yüksek voltajı keser.",
                InternalStructure = "HV soketlerin içine yerleştirilmiş daha kısa boylu (HV pinlerinden önce ayrılan ve sonra birleşen) yardımcı sinyal pinleri ve invertör kapağındaki mekanik basma anahtarı.",
                NormalValues = "• Döngü Sürekliliği (Devre kapalıyken): < 1.0 Ω\n• Sinyal Gerilimi: 5V / 12V DC veya 88 Hz PWM kare dalga",
                FailureSymptoms = "• Araç READY moduna geçmez, gösterge panelinde HV uyarı lambası yanar.\n• Sürüş sırasında sarsıntıyla kesilirse: Araç güvenli duruşa kadar izin verir, durunca tekrar çalışmaz.",
                RelatedDtcs = new[] { "P0A0C", "P0A0D", "P0A0E", "P3125" },
                HowToTest = "1) Tarama cihazında 'Inverter Cover Switch / Interlock Switch' PID durumunun ON/CLOSED olup olmadığını kontrol edin.\n2) İlk olarak Servis Fişinin sürgüsünü ve İnvertör kapağındaki küçük siyah interlock soketini kontrol edin.\n3) Döngü üzerindeki HV konektörleri sırayla kontrol ederek açık devreyi (kopuk pini) bulun.",
                HowToRepairOrReplace = "Eğilmiş HVIL pini varsa düzeltilir veya soket/kapak anahtarı değiştirilir. HVIL devresi ASLA kısa devre edilerek (köprülenerek) iptal edilmemelidir; ölümcül tehlike yaratır!"
            });

            list.Add(new PartInfo
            {
                Id = "PART-BMS",
                Name = "Batarya Yönetim Sistemi (BMS / BCM) ve Akım Sensörü",
                EnglishName = "Battery Management System (BMS) & Hall-Effect Current Sensor",
                SystemCategory = "1. HV Güvenlik ve Batarya Sistemi",
                ChapterNumber = 10,
                Location = "HV Batarya Paketi içinde",
                DiagramType = "HV_BATTERY_BMS",
                WhatItDoes = "HV batarya paketindeki her bir hücre/blok voltajını, bataryaya giren ve çıkan toplam akımı (Amper), modül sıcaklıklarını ve şasiye karşı yalıtım direncini (izolasyon) saniyede yüzlerce kez ölçer; Şarj Durumunu (SOC %40-%80) ve Sağlık Durumunu (SOH) yönetir, soğutma fanını sürer ve hücre dengelemesi (balancing) yapar.",
                HowItWorks = "• Voltaj İzleme: Her akü bloğundan (örn. 14 blok) ince voltaj algılama telleri (sense wires) BMS kartına gelir. BMS bloklar arasındaki voltaj farkını (Delta V) hesaplar.\n" +
                    "• Hall Etkisi Akım Sensörü: Batarya negatif kablosunun etrafına geçirilmiş temassız manyetik halka sensördür; şarj (+) ve deşarj (-) akımını ±200A aralığında 0–5V sinyale çevirir (0 Amper = 2.5V).\n" +
                    "• İzolasyon İzleme (AC Dalga Yöntemi): BMS dahili bir kapasitör üzerinden HV devresine bilinen bir AC sinyal uygular; eğer HV kablosunda şasiye kaçak varsa sinyal genliği düşer ve P0AA6 kodu üretilir.",
                InternalStructure = "Mikroişlemcili elektronik kontrol kartı, voltaj algılama kablo demeti, 3-4 adet NTC termistör sıcaklık sensörü, Hall etkisi akım sensörü ve pasif dengeleme şönt dirençleri.",
                NormalValues = "• Bloklar Arası Maksimum Voltaj Farkı (Delta V): ≤ 0.3V (300 mV)\n• Toyota Blok İç Direnci: 15 mΩ – 40 mΩ\n• Hall Akım Sensörü: 5V besleme, Akım yokken (0A) sinyal = ~2.5V\n• Hedef HEV SOC: %60 (%40–%80 aralığı)",
                FailureSymptoms = "• Voltaj algılama tellerindeki (turuncu ince kablolar) potasyum hidroksit korozyonu nedeniyle pin koparsa BMS o bloğu 0V veya -15V okur, P0A80 / P0AFA / P3000 verir ve soğutma fanını tam hızda çalıştırır!",
                RelatedDtcs = new[] { "P0A80", "P0A7F", "P0AA6", "P0A9B", "P0A1F", "P3000", "P3006" },
                HowToTest = "Tarama cihazında Blok 1..14 voltajlarını ve iç dirençlerini okuyun. Eğer yan yana iki bloktan biri anormal yüksek (örn. 19V) diğeri anormal düşük (örn. 8V) görünüyorsa BMS soketindeki ince voltaj algılama pini oksitlenip kopmuştur!",
                HowToRepairOrReplace = "BMS soketinde yeşil korozyon varsa hem BMS modülü hem de batarya içi voltaj algılama kablo demeti (frame wire harness) birlikte değiştirilmeli ve bakır baralar sirkeyle nötralize edilip temizlenmelidir."
            });

            // 2. İNVERTÖR, KONVERTÖR VE TAHRİK MOTORU BİLEŞENLERİ
            list.Add(new PartInfo
            {
                Id = "PART-INVERTER",
                Name = "İnvertör / Güç Sürücü Ünitesi (PDU) ve IGBT Modülü (IPM)",
                EnglishName = "Inverter / Power Drive Unit (PDU) & IGBT Intelligent Power Module",
                SystemCategory = "2. İnvertör, Konvertör ve Tahrik Motorları",
                ChapterNumber = 11,
                Location = "Motor kaputu altında, transaksın hemen üzerinde (Turuncu kabloların birleştiği sıvı soğutmalı alüminyum gövde)",
                DiagramType = "INVERTER_MOTOR_RESOLVER",
                WhatItDoes = "HV bataryadan gelen Doğru Akımı (DC), tahrik motorlarını (MG1 ve MG2) çalıştırmak için 3 fazlı (U, V, W) değişken frekanslı Alternatif Akıma (AC) dönüştürür. Rejeneratif frenleme ve şarj sırasında ise motorların ürettiği 3 fazlı AC'yi doğrultarak HV bataryayı şarj etmek üzere DC'ye çevirir.",
                HowItWorks = "İçinde her bir 3 fazlı motor için 6 adet IGBT (Yalıtılmış Geçitli Bipolar Transistör) ve 6 adet paralel serbest akış diyodu bulunur. Motor Kontrol ECU'su IGBT'leri PWM sinyaliyle saniyede binlerce kez açıp kapatarak sinüzoidal 3 fazlı AC akım oluşturur:\n" +
                    "• Frekansı (Hz) artırarak -> Motor devrini (RPM) artırır.\n" +
                    "• Akımı / PWM görev döngüsünü artırarak -> Motor torkunu artırır.\n" +
                    "Ayrıca içerisindeki 'Boost Konvertör (Yükseltici)' devresi, büyük bir reaktör bobini yardımıyla 201V–288V olan batarya voltajını 500V–650V DC'ye yükseltir.",
                InternalStructure = "6'lı IGBT güç modülü (IPM), Boost reaktörü (indüktör), büyük yüksek voltajlı film kapasitör (kondansatör) bloğu, Snubber devresi, alüminyum su soğutma kanalları ve kapak HVIL anahtarı.",
                NormalValues = "• Giriş Voltajı (VL): 200V – 400V DC\n• Boost Çıkış Voltajı (VH): 500V – 650V DC\n• Soğutma Suyu Sıcaklığı: < 65°C (150°F)\n• Kapasitör Deşarj Süresi: Güç kesildikten sonra 5–15 dk içinde 0V",
                FailureSymptoms = "• IGBT kısa devre olursa veya aşırı ısınırsa: Araç aniden gücü keser, tüm uyarı ışıkları yanar, READY kapanır ve P0A94 / P0A78 / P0A7A / P3004 kodları oluşur.",
                RelatedDtcs = new[] { "P0A94", "P0A78", "P0A7A", "P0A93", "P3004" },
                HowToTest = "1) ÖNCE MG1 ve MG2 motor stator sargılarını Miliohm ve Megohmmetre ile test edin!\n2) Tarama cihazında VL (Boost öncesi) ve VH (Boost sonrası 500-650V) voltajlarını kontrol edin.\n3) İnvertör elektrikli su pompasının çalışıp genleşme kabında sirkülasyon yaptığını doğrulayın.",
                HowToRepairOrReplace = "4 adımlı HV güç kesme ve 0V doğrulamasından sonra değiştirilir. Sadece alt IPM (IGBT) modülü değiştiriliyorsa soğutucu tabana özel ÇELİK ŞABLON (Stencil) ve düz cetvel kullanılarak homojen kalınlıkta yeni Termal Gres (Isı Macunu) sürülmelidir!"
            });

            list.Add(new PartInfo
            {
                Id = "PART-DCDC",
                Name = "DC-DC Dönüştürücü (Konvertör - Alternatörün Karşılığı)",
                EnglishName = "DC-to-DC Converter",
                SystemCategory = "2. İnvertör, Konvertör ve Tahrik Motorları",
                ChapterNumber = 11,
                Location = "İnvertör gövdesinin alt katmanında (veya Honda IMA'da arka koltuk arkasındaki IPU içinde)",
                DiagramType = "INVERTER_MOTOR_RESOLVER",
                WhatItDoes = "Hibrit ve elektrikli araçlarda geleneksel kayışlı alternatör YOKTUR! DC-DC konvertör, HV bataryadan gelen 200V–800V yüksek DC gerilimi 13.8V–14.4V DC seviyesine düşürerek 12V yardımcı aküyü şarj eder ve farlar, silecekler, ses sistemi ile tüm kontrol modüllerini besler.",
                HowItWorks = "Yüksek voltajlı DC doğrudan 12V'a dirençle düşürülemez (aşırı ısı üretir). Bunun yerine DC-DC konvertör önce HV DC gerilimi yüksek frekanslı transistörlerle (MOSFET/IGBT) AC'ye çevirir, bir düşürücü (step-down) izolasyon trafosundan geçirerek voltajı düşürür, ardından diyotlarla tekrar doğrultup filtreleyerek pürüzsüz 14.0V–14.4V DC (maksimum ~100–130 Amper) üretir.",
                InternalStructure = "Yüksek frekanslı anahtarlama transistörleri, step-down izolasyon trafosu, doğrultucu diyot köprüsü, filtre kapasitörleri ve 12V çıkış sigortası.",
                NormalValues = "• Çıkış Gerilimi (Araç READY modundayken): 13.8V – 14.4V DC\n• Maksimum Akım Kapasitesi: ~80A – 130A (Tipik 100A)\n• AC Dalgalanma (Ripple - DSO AC Kuplajda): < 100 mV",
                FailureSymptoms = "• Gösterge panelinde kırmızı 12V Akü Lambası veya 'Check Charging System' uyarısı yanar.\n• 12V yardımcı akü sürüş sırasında boşalır, silecekler ve farlar zayıflar, sonunda SMR röleleri açılır ve araç yolda kalır.",
                RelatedDtcs = new[] { "P0A08", "P0A09", "P0A10", "P0A11", "P3125" },
                HowToTest = "1) Aracı READY moduna alın.\n2) 12V yardımcı akü kutup başlarında DMM ile voltaj ölçün: 13.8V – 14.4V olmalıdır (Eğer 12.2V gibi akü voltajında kalıyorsa şarj etmiyordur).\n3) Farları ve arka cam rezistansını açıp pens ampermetre ile DC-DC çıkış kablosundan geçen akımı ölçün (Yükle birlikte 30A–80A'e yükselmelidir).\n4) Konvertörü değiştirmeden önce 12V kutup başındaki ana fusible link (100A-125A) sigortayı ve NODD/Sensing sinyal kablosunu kontrol edin.",
                HowToRepairOrReplace = "Genellikle invertör tertibatının bir parçası olarak (veya alt konvertör modülü olarak) soğutma sıvısı boşaltılıp 4 adımlı HV güç kesme uygulandıktan sonra değiştirilir."
            });

            list.Add(new PartInfo
            {
                Id = "PART-MG1-MG2",
                Name = "MG1 ve MG2 Elektrik Motor-Jeneratörleri (3 Fazlı Fırçasız IPM Senkron / ACIM)",
                EnglishName = "Motor-Generator 1 (MG1) & Motor-Generator 2 (MG2 / Traction Motor)",
                SystemCategory = "2. İnvertör, Konvertör ve Tahrik Motorları",
                ChapterNumber = 11,
                Location = "Hibrit Transaks (eCVT) veya EV Tahrik Ünitesi içinde",
                DiagramType = "ECVT_PLANETARY",
                WhatItDoes = "• MG1 (Motor-Jeneratör 1 / Güneş Dişlisi): (1) Benzinli motoru (ICE) ~1.000 RPM'de sarsıntısız çalıştırır (Marş motoru görevi), (2) ICE çalışırken döndürülerek HV bataryayı ve MG2'yi besleyen 3 fazlı AC elektriği üretir (Jeneratör görevi), (3) Hızını değiştirerek eCVT planet dişli oranını kontrol eder.\n" +
                    "• MG2 (Motor-Jeneratör 2 / Halka Dişli - Ana Tahrik Motoru): (1) Tekerlekleri doğrudan döndürerek aracı elektrikle hareket ettirir ve hızlanmada ICE'ye tork desteği verir, (2) Yavaşlama ve frenleme sırasında tekerleklerden aldığı hareketle jeneratöre dönüşerek rejeneratif frenleme yapar ve HV bataryayı şarj eder, (3) Geri viteste ters yönde dönerek aracı geriye hareket ettirir.",
                HowItWorks = "Stator gövdesinde U, V, W olmak üzere 3 fazlı kalın bakır sargılar bulunur. Rotorunda ise güçlü Neodim kalıcı mıknatıslar (IPM - İç Kalıcı Mıknatıslı) veya sincap kafesli çubuklar (ACIM) yer alır. İnvertörden gelen 3 fazlı AC akım statorda döner bir manyetik alan yaratır; rotor bu alanı takip ederek döner (Senkron Hız: RPM = 120×F / p).",
                InternalStructure = "Lamine çelik stator çekirdeği, 3 fazlı (U, V, W) emaye kaplı bakır sargılar, V-dizilimli Neodim kalıcı mıknatıslı rotor, soğutma/yağlama kanalları, NTC stator sıcaklık sensörü ve Resolver konum sensörü.",
                NormalValues = "• Stator Fazlar Arası Direnç (U-V, V-W, U-W - Miliohm Metre ile): ~20 mΩ – 90 mΩ (Üçü de birbirine eşit olmalı!)\n• Stator Sargı – Şasi İzolasyon Direnci (1000V Megohmmetre ile): > 1.0 MΩ (Tipik 1.4 – 10+ MΩ)",
                FailureSymptoms = "• Sargı izolasyonu bozulursa (yanlış ATF yağı veya aşırı ısınma nedeniyle): P0AA6 (İzolasyon Kaybı) veya P3120 verir.\n• Faz sargılarından biri kısa devre/açık devre olursa: Şiddetli sarsıntı, uğultu, güç kaybı ve invertör IGBT yanması.",
                RelatedDtcs = new[] { "P0A2B", "P0A2C", "P0A3F", "P0A78", "P0AA6", "P3120" },
                HowToTest = "1) HV gücünü kesin (0V doğrulayın) ve invertörden MG1/MG2'ye giden 3 fazlı turuncu kabloları ayırın.\n2) Miliohm metre ile U-V, V-W ve U-W fazları arasındaki direnci ölçün.\n3) 500V/1000V Megohmmetre (Fluke 1587) ile U, V, W uçlarının her biri ile transaks alüminyum gövdesi arasında izolasyon direncini ölçün (>1.0 MΩ olmalı).",
                HowToRepairOrReplace = "Stator sargılarında kısa devre veya şasiye izolasyon kaçağı varsa stator grubu veya transaks komple değiştirilir ve yalnızca yalıtkan fabrika şanzıman yağı (Toyota ATF WS / Ford Mercon LV) doldurulur."
            });

            list.Add(new PartInfo
            {
                Id = "PART-RESOLVER",
                Name = "Çözücü (Resolver - Elektrik Motoru Rotor Konum ve Hız Sensörü)",
                EnglishName = "Traction Motor Resolver (Rotor Position & RPM Sensor)",
                SystemCategory = "2. İnvertör, Konvertör ve Tahrik Motorları",
                ChapterNumber = 11,
                Location = "MG1 ve MG2 elektrik motorlarının rotor mili üzerinde (Transaks içinde)",
                DiagramType = "INVERTER_MOTOR_RESOLVER",
                WhatItDoes = "3 fazlı senkron elektrik motorunun rotorundaki kalıcı mıknatısların tam açısını, dönüş yönünü ve devrini (RPM) dururken bile milimetrik hassasiyetle ölçerek Motor Kontrol ECU'suna bildirir.",
                HowItWorks = "Rotora bağlı oval (yumurta/lob biçimli) çelik bir relüktör halkası ve sabit statorda yer alan 3 adet bobinden oluşur:\n" +
                    "• 1 Adet Uyarma Bobini (Excitation Coil - Bobin A): ECU tarafından sabit yüksek frekanslı (~10 kHz) bir AC taşıyıcı sinyalle beslenir.\n" +
                    "• 2 Adet Algılama Bobini (Sinüs [Bobin B] ve Kosinüs [Bobin C]): Birbirine 90° açıyla yerleştirilmiştir. Oval rotor döndükçe hava boşluğu değişir ve Sinüs ile Kosinüs bobinlerinde 90° faz farklı iki modüleli AC dalga indüklenir.",
                InternalStructure = "Oval çelik rotor halkası, Uyarma bobini (A), Sinüs algılama bobini (B) ve Kosinüs algılama bobini (C) - hiçbir fırça veya fiziksel temas içermez.",
                NormalValues = "• Uyarma Bobini Direnci: ~8 Ω – 25 Ω\n• Sinüs ve Kosinüs Bobin Dirençleri: ~15 Ω – 45 Ω (İkisi birbirine eşit olmalı)\n• DSO Ayarı: 2 ms/div, 500 mV/div (90° faz farklı temiz sinüs/kosinüs zarf dalgaları)",
                FailureSymptoms = "• Resolver sinyali kaybolursa veya açısı kayarsa: İnvertör hangi IGBT'yi ateşleyeceğini bilemez, motor sarsılarak kilitlenir, araç kesinlikle hareket etmez ve P0A3F / P0A40 / P0A41 kodu verir.",
                RelatedDtcs = new[] { "P0A3F", "P0A40", "P0A41", "P0A43" },
                HowToTest = "1) Transaks üzerindeki resolver soketini ayırıp DMM ile Uyarma, Sinüs ve Kosinüs bobinlerinin ohm dirençlerini ve şasiye kısa devre olup olmadığını ölçün.\n2) Çift kanallı DSO ile Sinüs ve Kosinüs sinyallerini 2 ms/div ve 500 mV/div ayarında izleyin.\n3) Parça değişimi sonrası tarama cihazıyla 'Resolver Offset Calibration' yapın.",
                HowToRepairOrReplace = "Kablo demeti sağlamsa transaks yan kapağı açılarak resolver stator halkası değiştirilir ve tarama cihazıyla açı kalibrasyonu yapılır."
            });

            // 3. HİBRİT İÇTEN YANMALI MOTOR (ICE) VE SOĞUTMA BİLEŞENLERİ
            list.Add(new PartInfo
            {
                Id = "PART-VVT-OCV",
                Name = "VVT Kam Fazlayıcı (Phaser) ve Yağ Kontrol Valfi (OCV Solenoidi)",
                EnglishName = "Variable Valve Timing (VVT) Cam Phaser & Oil Control Valve (OCV)",
                SystemCategory = "3. Hibrit Motor (ICE) ve Termal Yönetim",
                ChapterNumber = 4,
                Location = "Silindir kapağı ön kısmında, eksantrik mili (kam mili) ucunda",
                DiagramType = "ATKINSON_VVT",
                WhatItDoes = "Hibrit motorun Atkinson çevrimi (emme valfini geç kapatarak sıkıştırma strokunda havayı geri itme ve pompalama kaybını azaltma) ile maksimum güç çevrimi arasında geçiş yapmasını, motoru sarsıntısız durdurup çalıştırmasını ve harici EGR valfi olmadan dahili EGR yapmasını sağlar.",
                HowItWorks = "PCM; CKP, CMP, MAP ve RPM verilerine göre OCV (Yağ Kontrol Valfi) solenoidine PWM (Darbe Genişlik Modülasyonu) sinyali gönderir:\n" +
                    "• %0 PWM Duty Cycle: Yağı geciktirme/ilerletme odacığına yönlendirir.\n" +
                    "• %50 PWM Duty Cycle (Tutma / Hold): Makaralı valf (spool valve) kanalları kapatır, fazlayıcıya yağ akışı SIFIRA düşer ve eksantrik mili mevcut açısında sabit tutulur.\n" +
                    "• %100 PWM Duty Cycle: Yağı tam zıt odacığa yönlendirerek kam milini maksimum ilerletir.",
                InternalStructure = "Kanatlı (Vane) veya Yivli (Spline) hidrolik kam dişlisi, kilitleme pimi (lock pin), PWM bobinli makaralı OCV solenoidi ve giriş yağ filtre süzgeci.",
                NormalValues = "• OCV Bobin Direnci: 6.9 Ω – 7.9 Ω (20°C'de)\n• Sabit Hızda Sürüş PWM Komutu: ~%50 (Tutma konumu)",
                FailureSymptoms = "• Rölantide sarsıntı, güç düşüklüğü, motorun geç çalışması veya stop ederken vuruntu yapması.\n• P000A, P0011, P0012, P0016, P0017 arıza kodları.",
                RelatedDtcs = new[] { "P000A", "P000B", "P0011", "P0012", "P0014", "P0017", "P1021" },
                HowToTest = "1) İlk olarak motor yağ seviyesini ve viskozitesini (0W-16 / 0W-20) kontrol edin.\n2) OCV solenoidini söküp önündeki küçük metal tel filtre süzgecinin tortuyla tıkanıp tıkanmadığını kontrol edin.\n3) Tarama cihazıyla 'VVT Active Test' yaparak kam açısının komuta anında tepki verdiğini doğrulayın.",
                HowToRepairOrReplace = "Süzgeç tıkalıysa temizlenir, motor yağı ve filtresi değiştirilir; OCV makarası sıkışıyorsa OCV solenoidi değiştirilir."
            });

            list.Add(new PartInfo
            {
                Id = "PART-CHS-THERMOS",
                Name = "Soğutma Sıvısı Isı Depolama Tankı (CHS 'Thermos' ve Pompası)",
                EnglishName = "Coolant Heat Storage (CHS) Tank ('Thermos') & Electric Pump",
                SystemCategory = "3. Hibrit Motor (ICE) ve Termal Yönetim",
                ChapterNumber = 4,
                Location = "Sol ön çamurluk / tampon arkasında (Örn: 2. Nesil Toyota Prius)",
                DiagramType = "ATKINSON_VVT",
                WhatItDoes = "Motor çalıştıktan sonra ısınmış olan 3 litre motor soğutma sıvısını vakum yalıtımlı çelik bir termos içinde 3 güne kadar sıcak saklar. Bir sonraki soğuk çalıştırmada motor daha marş basmadan bu sıcak suyu silindir kapağına pompalayarak soğuk çalıştırma egzoz emisyonlarını ve yakıt tüketimini radikal biçimde düşürür.",
                HowItWorks = "4 modda çalışır: (1) Ön Isıtma Modu (Sürücü kapıyı açtığında veya Power tuşuna bastığında elektrikli CHS pompası sıcak suyu motora basar), (2) Motor Isınma Modu, (3) Sürüş Sırasında Depolama Modu, (4) Kontak Kapalıyken Depolama Modu. Akış yönünü 3 yollu bir motorlu kontrol valfi yönetir.",
                InternalStructure = "Çift cidarlı vakum yalıtımlı paslanmaz çelik 3 litrelik termos tank, 12V elektrikli su pompası, 3 yollu yönlendirme valfi ve çıkış sıcaklık sensörü.",
                NormalValues = "• Tank Kapasitesi: 3.0 Litre\n• Isı Saklama Süresi: 72 saate (3 gün) kadar",
                FailureSymptoms = "• Kontak açılırken veya kapatılırken sol ön tekerlek önünden yüksek sesli ciyaklama/uğultu gelmesi (CHS pompası veya sistemde hava olması).\n• P1116, P1121 (3 yollu valf), P1150, P2601 arıza kodları.",
                RelatedDtcs = new[] { "P1116", "P1121", "P1150", "P2601" },
                HowToTest = "Tarama cihazıyla 'Coolant Heat Storage Water Pump' aktif testini çalıştırıp tank çıkış sıcaklığının yükseldiğini ve 3 yollu valfin konum değiştirdiğini doğrulayın.",
                HowToRepairOrReplace = "Parça değişimi sonrası soğutma sıvısı doldurulurken normal yöntemle havası çıkmaz! Mutlaka tarama cihazının 'CHS Air Bleeding (Hava Alma)' servis fonksiyonu çalıştırılmalıdır."
            });

            // 4. ŞARJ, EVSE VE DÜŞÜK GERİLİM BİLEŞENLERİ
            list.Add(new PartInfo
            {
                Id = "PART-OBC",
                Name = "Araç İçi Şarj Cihazı (OBC - On-Board Charger)",
                EnglishName = "On-Board Charger (OBC)",
                SystemCategory = "4. Şarj (EVSE / OBC) ve 12V/48V Sistemler",
                ChapterNumber = 12,
                Location = "Bagaj altında, arka koltuk altında veya motor bölmesinde (PDM/İnvertör ile entegre)",
                DiagramType = "CHARGING_J1772",
                WhatItDoes = "Seviye 1 (120V AC) ve Seviye 2 (240V AC) şarj istasyonlarından (EVSE) gelen Alternatif Akımı (AC), yüksek gerilim bataryasının depolayabileceği Doğru Akıma (DC - 300V–400V+) dönüştüren ve şarj voltajını/akımını BMS komutlarına göre düzenleyen asıl şarj ünitesidir.",
                HowItWorks = "1) J1772 portundan gelen Proximity (Yakınlık) direncini okur ve vitesin P'den çıkmasını kilitler.\n" +
                    "2) EVSE'den gelen 1 kHz Control Pilot (CP) PWM sinyalini okuyarak şebekenin kaç amper verebileceğini öğrenir ve dahili bir direnci devreye sokarak CP voltajını +9V'tan +6V'a düşürüp EVSE'ye 'Kontaktörü Kapat, AC Gücü Ver' komutunu yollar.\n" +
                    "3) Gelen 120V/240V AC elektriği doğrultucu ve güç faktörü düzeltici (PFC) devreden geçirip izoleli DC-DC yükseltici ile HV batarya voltajına çıkarır.",
                InternalStructure = "EMI filtresi, AC/DC doğrultucu köprü, Güç Faktörü Düzeltme (PFC) katı, yüksek frekanslı trafo, Control Pilot / Proximity haberleşme devresi ve sıvı soğutma ceketi.",
                NormalValues = "• Güç Kapasitesi: 3.3 kW, 6.6 kW, 7.2 kW, 11 kW veya 19.2 kW\n• Control Pilot Voltajı: Beklemede +12V, Fiş Takılı +9V, Şarj Aktif +6V (1 kHz PWM)",
                FailureSymptoms = "• Araç Seviye 3 (DC Hızlı Şarj - DCFC) istasyonunda sorunsuz şarj oluyor ANCAK evde Seviye 1 veya Seviye 2 (AC) istasyonda hiç şarj olmuyorsa arıza OBC veya J1772 AC giriş devresindedir! (Çünkü DCFC, OBC'yi atlar).",
                RelatedDtcs = new[] { "P0CF4", "P0D26", "P3170", "U0111" },
                HowToTest = "1) Araç DC hızlı şarjda (Seviye 3) şarj oluyor mu kontrol edin.\n2) J1772 portunda Proximity pini ile Toprak arasındaki direnci ölçün (Mandal serbestken ~150 Ω, mandala basılıyken ~480 Ω olmalı).\n3) Tarama cihazında OBC AC Giriş Voltajı (120V/240V) ve Pilot Sinyali görev döngüsünü (%) okuyun.",
                HowToRepairOrReplace = "4 adımlı HV güç kesme uygulandıktan sonra sıvı soğutmalı OBC ünitesi değiştirilir ve soğutma sistemi havası alınır."
            });

            list.Add(new PartInfo
            {
                Id = "PART-J1772",
                Name = "SAE J1772 (5 Pinli AC) ve CCS Combo Şarj Giriş Portu",
                EnglishName = "SAE J1772 & CCS Combo Charge Port Inlet",
                SystemCategory = "4. Şarj (EVSE / OBC) ve 12V/48V Sistemler",
                ChapterNumber = 12,
                Location = "Ön çamurluk, ön ızgara veya arka çamurluk üzerindeki şarj kapağı altında",
                DiagramType = "CHARGING_J1772",
                WhatItDoes = "Dış şarj istasyonu (EVSE) ile araç arasındaki güvenli fiziksel, elektriksel ve veri iletişim bağlantısını sağlar.",
                HowItWorks = "5 adet AC pini + CCS'de altta 2 adet büyük DC pini bulunur:\n" +
                    "• AC Line 1 & AC Line 2/N: 120V veya 240V AC güç taşır.\n" +
                    "• Toprak (Ground - PE): En uzun pindir; fiş takılırken ilk temas eden, çıkarılırken en son ayrılan güvenlik pinidir.\n" +
                    "• Proximity Pilot (PP - Yakınlık Algılama): Fişin tam oturduğunu ve mandal düğmesine basılıp basılmadığını dirençle algılar; mandala basıldığı an gücü keserek ark oluşumunu önler.\n" +
                    "• Control Pilot (CP - Kontrol Pilotu): En kısa pindir; 1 kHz PWM sinyali ile maksimum akım kapasitesini ve şarj başlatma/durdurma komutlarını iletir.",
                InternalStructure = "Gümüş kaplamalı yüksek akım pinleri, kilit aktüatörü, sıcaklık sensörü (termistör) ve su tahliye kanalı.",
                NormalValues = "• Proximity Direnci (Fiş üzerinde): Mandal bırakılmış = 150 Ω | Mandala basılı = 480 Ω\n• Toprak Pini Direnci (Araç şasisine): < 0.2 Ω",
                FailureSymptoms = "• Plastik gövdede kılcal çatlak ve nem birikmesi (Chevy Volt vaka çalışması) -> Aralıklı şarj kesilmesi.\n• Kilit aktüatörü sıkışırsa -> Şarj başlamaz veya şarj kablosu araçtan çıkarılamaz.",
                RelatedDtcs = new[] { "P0CE0", "P0CF4", "B1090" },
                HowToTest = "Port pinlerinde ark kararması, plastik çatlağı, eğilmiş pin veya su birikintisi olup olmadığını büyüteçle kontrol edin; Proximity devresi voltajını tarama cihazından izleyin.",
                HowToRepairOrReplace = "HV gücü kesildikten sonra şarj portu ve turuncu kablo demeti bütün olarak değiştirilir."
            });

            // 5. ŞANZIMAN (eCVT), FREN, DİREKSİYON VE KLİMA BİLEŞENLERİ
            list.Add(new PartInfo
            {
                Id = "PART-ECVT-GEAR",
                Name = "eCVT Güç Bölüşümlü Gezegen (Planet) Dişli Seti",
                EnglishName = "eCVT Power-Split Planetary Gearset",
                SystemCategory = "5. Aktarma (eCVT), Fren, Direksiyon ve Klima",
                ChapterNumber = 16,
                Location = "Hibrit Transaks içinde (ICE ile MG2 arasında)",
                DiagramType = "ECVT_PLANETARY",
                WhatItDoes = "Benzinli motor (ICE), MG1 (Jeneratör/Marş) ve MG2 (Tahrik Motoru / Tekerlekler) arasındaki mekanik gücü hiçbir debriyaj, vites dişlisi veya kayış kullanmadan kesintisiz olarak böler ve birleştirir.",
                HowItWorks = "Üç elemandan oluşur:\n" +
                    "1) Güneş Dişlisi (Sun Gear - Merkez): MG1'e bağlıdır.\n" +
                    "2) Gezegen Taşıyıcı (Planet Carrier - Ortadaki pinyonlar): Burulma damperi (Torsion Damper) üzerinden doğrudan Benzinli Motor (ICE) krank miline bağlıdır.\n" +
                    "3) Halka Dişli (Ring Gear - Dış Çember): MG2'ye ve diferansiyel üzerinden doğrudan TEKERLEKLERE bağlıdır.\n" +
                    "Bilgisayar MG1'in hızını ve yönünü değiştirerek ICE devrini tekerlek hızından bağımsız olarak en verimli noktada tutar.",
                InternalStructure = "Helisel kesimli çelik Güneş dişlisi, 4 adet Gezegen (Pinyon) dişlisi ve taşıyıcısı, içten dişli Halka dişli ve krank mili burulma sönümleme yaylı diski (damper).",
                NormalValues = "• Yağlama: Yalnızca elektrik yalıtımlı Toyota ATF WS veya Ford Mercon LV\n• Mekanik Geri Vites Dişlisi: Yoktur (MG2 ters döner)",
                FailureSymptoms = "• ICE çalışırken ve dururken metalik şakırtı/vuruntu sesi geliyorsa: ICE ile Gezegen Taşıyıcı arasındaki 'Burulma Damperi (Torsion Damper)' yayları kırılmıştır veya tekleme (misfire) vardır!",
                RelatedDtcs = new[] { "P0A92", "P0711", "P0AA6" },
                HowToTest = "Vuruntu sesinde önce motorda ateşleme teklemesi (P0300-P0304) olup olmadığını kontrol edin (Tekleme planet dişlileri birbirine çarptırarak şanzıman kırılmış gibi ses çıkarır!). Motor sağlamsa damper kontrol edilir.",
                HowToRepairOrReplace = "Sadece fabrika onaylı yalıtkan ATF yağı kullanılır; mekanik hasarda transaks revize edilir veya değiştirilir."
            });

            list.Add(new PartInfo
            {
                Id = "PART-EHB-BPP",
                Name = "Elektrohidrolik Fren Aktüatörü (eHB), Akümülatör ve BPP Sensörü",
                EnglishName = "Electro-Hydraulic Brake (eHB) Actuator, Accumulator & BPP Sensor",
                SystemCategory = "5. Aktarma (eCVT), Fren, Direksiyon ve Klima",
                ChapterNumber = 14,
                Location = "Motor bölmesinde güvenlik duvarı üzerinde ve fren pedalı üstünde",
                DiagramType = "REGEN_BRAKES",
                WhatItDoes = "Sürücünün fren pedalına basma kuvvetini ve hızını elektronik olarak ölçer; önce hidrolik frenleri devreye sokmadan MG2 ile maksimum rejeneratif frenleme yapar, ardından gereken ek fren kuvvetini yüksek basınçlı hidrolik akümülatör ile kaliperlere uygular (Seri Rejenerasyon / Brake-by-Wire).",
                HowItWorks = "• BPP (Fren Pedalı Konum Sensörü): Pedal üzerinde 2 adet temassız Hall etkisi sensörü ve 4 mıknatıs bulunur.\n" +
                    "• Pedal Strok Simülatörü: Kaliperlere sıvı gitmezken sürücünün ayağının altında doğal bir hidrolik pedal sertliği hissetmesini sağlar.\n" +
                    "• Yüksek Basınçlı Akümülatör ve Elektrikli Pompa: Azot gazı dolgulu küresel basınç tüpü ve 12V pompa, motor kapalıyken bile her an acil fren basıncını hazır tutar.",
                InternalStructure = "12V yüksek basınç pompası, azot gazlı akümülatör tüpü, lineer solenoid valfler, ana silindir basınç sensörleri (PMC) ve çift Hall etkili BPP sensörü.",
                NormalValues = "• BPP Sensörü: Çift kanallı zıt/paralel voltaj sinyali (5V referans)\n• Fren Lambası Otomatik Yanma Eşiği (Tek Pedallı Sürüş): > 0.2 G yavaşlama",
                FailureSymptoms = "• Fren pedalına basılmadığı halde motor bölmesinden her 10–20 saniyede bir 'vızzz' diye pompa çalışma sesi gelmesi -> Akümülatör içinden basınç kaçırıyordur (C1256 / C1252)!\n• Gösterge panelinde ABS / VSC / Fren uyarı ışıklarının yanması ve sesli ikaz (buzzer) ötmesi.",
                RelatedDtcs = new[] { "C1252", "C1253", "C1256", "C1391" },
                HowToTest = "Kontak açıkken fren pompası çalıştıktan sonra durup durmadığını dinleyin; pedal basılmadan sürekli çalışıyorsa iç basınç sızıntısı (C1391) vardır. Balata değişiminde mutlaka 'Pad Service Mode' kullanın!",
                HowToRepairOrReplace = "Balata değişimi öncesi tarama cihazıyla 'Balata Servis Modu'na alınır (veya ABS soketi/rölesi çekilir). Fren hidroliği değişimi ve hava alma işlemi YALNIZCA tarama cihazının otomatik hava alma komutuyla yapılabilir!"
            });

            list.Add(new PartInfo
            {
                Id = "PART-ESCC",
                Name = "HV Elektrikli Klima Kompresörü (ESCC - Scroll Tipi) ve POE Yağı",
                EnglishName = "High-Voltage Electric Scroll A/C Compressor (ESCC)",
                SystemCategory = "5. Aktarma (eCVT), Fren, Direksiyon ve Klima",
                ChapterNumber = 17,
                Location = "Motor bölmesi alt kısmında (Üzerinde kasnak/kayış OLMAYAN, turuncu HV kablolu kompresör)",
                DiagramType = "HVAC_HEATPUMP_POE",
                WhatItDoes = "Benzinli motor kapalıyken (Stop-Start veya EV modunda) ve araç park halinde şarj olurken kabini soğutmak, cam buğusunu çözmek ve batarya soğutucu eşanjörünü (Chiller) beslemek için yüksek voltajla (200V–400V) çalışan tam elektrikli klima kompresörüdür.",
                HowItWorks = "Kayış veya elektromanyetik kavrama içermez. Hermetik kapalı alüminyum gövde içinde: (1) Küçük bir dahili invertör, (2) 3 fazlı fırçasız HV elektrik motoru ve (3) Salyangoz (Scroll) sıkıştırma mekanizması bulunur. Klima ECU'su kompresör hızını soğutma ihtiyacına göre 1.000 RPM ile 8.000+ RPM arasında elektronik olarak ayarlar.",
                InternalStructure = "Entegre HV invertör kartı, 3 fazlı fırçasız senkron motor, sabit ve yörüngesel dönen Scroll (salyangoz) spiralleri, yağ ayırıcı ve turuncu HV + HVIL konektörü.",
                NormalValues = "• Çalışma Gerilimi: 200V – 400V DC\n• Kompresör Yağı: YALNIZCA Yalıtkan POE (Polyol Ester - Toyota ND-OIL 11 / Honda SE-10Y)\n• Sargı-Gövde İzolasyon Direnci: > 1.0 MΩ (Tipik > 5 MΩ)",
                FailureSymptoms = "• Sisteme yanlışlıkla iletken PAG yağı karışırsa: P0AA6 (Yüksek Gerilim İzolasyon Kaybı) verir, hem klima hem de aracın tamamı çalışmayı durdurur!\n• Dahili invertör arızalanırsa: Klima soğutmaz, B1479 / P0A7F / U0164 kodları verir.",
                RelatedDtcs = new[] { "P0AA6", "B1479", "B1471", "B1476" },
                HowToTest = "1) 4 adımlı HV güç kesme uygulayın.\n2) Kompresör üzerindeki turuncu HV konektörünü çıkarın.\n3) 500V/1000V Megohmmetre ile kompresörün HV pinleri ve alüminyum gövdesi arasında izolasyon ölçümü yapın (< 1 MΩ ise kompresör içinde kaçak veya PAG yağı bulaşması vardır).",
                HowToRepairOrReplace = "Değişim sırasında yalnızca temiz, ağzı kapalı POE (ND-OIL 11 / SE-10Y) yağı kullanılır ve PAG yağı bulaşmış klima servis hortumları kesinlikle bağlanmaz!"
            });

            list.Add(new PartInfo
            {
                Id = "PART-EPS-TORQUE",
                Name = "EPS Direksiyon Tork Sensörü, Açı Sensörü (SAS) ve Fırçasız Motor",
                EnglishName = "EPS Torque Sensor, Steering Angle Sensor (SAS) & BLDC Motor",
                SystemCategory = "5. Aktarma (eCVT), Fren, Direksiyon ve Klima",
                ChapterNumber = 15,
                Location = "Direksiyon kolonu üzerinde (C-EPS) veya kremayer dişlisi üzerinde (R-EPS)",
                DiagramType = "EPS_STEERING",
                WhatItDoes = "Hidrolik pompa olmadan sürücünün direksiyonu çevirme kuvvetini ölçerek elektrik motoruyla direksiyon desteği sağlar; ayrıca Aktif Geri Dönüş, Yan Rüzgar/Yol Eğimi Telafisi (Pull-Drift) ve Şerit Takip Asistanı (LKA) fonksiyonlarını yürütür.",
                HowItWorks = "Direksiyon mili içindeki 'Burulma Çubuğu (Torsion Bar)' direksiyon çevrildiğinde hafifçe esner. Çift kanallı Hall etkisi tork sensörü bu burulmayı ölçer (Düz konumda Kanal 1 = 2.5V, Kanal 2 = 2.5V; çevrildiğinde biri artarken diğeri azalır, toplamları daima 5.0V'tur). PSCM bu sinyale ve araç hızına (VSS) göre 12V veya 42V elektrik motorunu sürer.",
                InternalStructure = "Burulma çubuğu (torsion bar), çift kanallı Hall etkisi tork sensörü, optik/manyetik Direksiyon Açısı Sensörü (SAS), sonsuz vida (worm gear) redüksiyon dişlisi ve 12V/42V motor.",
                NormalValues = "• Tork Sensörü Nötr Voltajı: Ana = 2.5V, Alt = 2.5V (Toplam = 5.0V)\n• SAS Düz Sürüş Açısı: 0.0° (±1.5°)",
                FailureSymptoms = "• Direksiyonun tamamen ağırlaşması (PS uyarı lambası), sağa ve sola çevirme sertliğinin farklı olması veya rot ayarı düzgün olduğu halde aracın bir tarafa çekmesi.",
                RelatedDtcs = new[] { "C1511", "C1512", "C1513", "C1515", "C1524", "C1554" },
                HowToTest = "Tarama cihazında direksiyon serbestken Tork Sensörü 1 ve 2 voltajlarını ve SAS açısını okuyun. Rot ayarı veya parça değişimi sonrası mutlaka 'Zero-Point Calibration (Sıfır Noktası Kalibrasyonu)' yapın.",
                HowToRepairOrReplace = "Tork sensörü tek başına değiştirilmez (kolonla kalibrelidir); arızalıysa direksiyon kolonu/kremayer değiştirilir ve tarama cihazıyla SAS + Tork kalibrasyonu yapılır."
            });

            // 6. YAKIT HÜCRESİ (FCEV) VE ADAS SENSÖR BİLEŞENLERİ
            list.Add(new PartInfo
            {
                Id = "PART-PEM-STACK",
                Name = "PEM Yakıt Hücresi İstifi (Fuel Cell Stack) ve 10.000 PSI Hidrojen Tankı",
                EnglishName = "PEM Fuel Cell Stack & 10,000 PSI (700 Bar) Hydrogen Tank",
                SystemCategory = "6. Yakıt Hücresi (FCEV) ve ADAS Sistemleri",
                ChapterNumber = 19,
                Location = "Ön kaput altında veya taban ortasında (Tanklar arka koltuk ve bagaj altında)",
                DiagramType = "FUEL_CELL_PEM",
                WhatItDoes = "10.000 PSI basınçlı tanklardan gelen saf Hidrojen (H2) gazı ile dış havadan alınan Oksijeni (O2) yanma olmadan elektrokimyasal olarak birleştirerek aracın elektrik motorunu çalıştıran yüksek gerilimli DC elektriği ve egzozdan çıkan saf suyu (H2O) üretir.",
                HowItWorks = "• Anot (-) tarafına Hidrojen gelir; platin katalizörde protonlara (H+) ve elektronlara (e-) ayrılır.\n" +
                    "• Ortadaki Polimer Elektrolit Membran (PEM) sadece protonları (H+) geçirir, elektronları geçirmez.\n" +
                    "• Elektronlar dış devreden akarak DC elektriği üretir (Hücre başına 0.6V–0.7V; ~370 hücre seri bağlanarak ~250V–350V üretilir ve Boost konvertörle 650V'a çıkarılır).\n" +
                    "• Katot (+) tarafında protonlar, elektronlar ve oksijen birleşip su buharı oluşturur.",
                InternalStructure = "300–400 adet seri dizilmiş Membran Elektrot Grubu (MEA - Platin katalizörlü Anot, PEM membran, Katot, Bipolar plakalar), hava kompresörü, nemlendirici ve karbon fiber sarımlı 700 Bar (10.000 PSI) hidrojen tankları.",
                NormalValues = "• Tek Hücre Gerilimi (Yükte): 0.6V – 0.7V DC (Yüksüz ~1.0V)\n• Çalışma Sıcaklığı: ~80°C (176°F)\n• Hidrojen Tank Basıncı: 5.000 PSI (350 Bar) veya 10.000 PSI (700 Bar)",
                FailureSymptoms = "• Hidrojen kaçak sensörü sızıntı algılarsa tank solenoid valflerini kapatır ve araç çalışmaz.\n• Özel iletken olmayan soğutma sıvısı yerine normal antifriz konulursa yüksek gerilim şasiye kaçar (İzolasyon hatası).",
                RelatedDtcs = new[] { "P0AA6", "P3190", "P1A00" },
                HowToTest = "Ultrasonik/elektronik hidrojen dedektörü ile rekorlarda kaçak kontrolü yapın; yakıt hücresi soğutma sıvısı iletkenliğini ve iyon değiştirici filtreyi kontrol edin.",
                HowToRepairOrReplace = "Yalnızca FCEV sertifikalı teknisyenler tarafından, iyi havalandırılan atölyede HV + Yüksek Basınç prosedürleriyle servis verilir."
            });

            list.Add(new PartInfo
            {
                Id = "PART-ADAS-RADAR-CAM",
                Name = "ADAS Milimetre Dalga Radarı (77 GHz), LiDAR ve Ön Kamera",
                EnglishName = "ADAS Millimeter-Wave RADAR, LiDAR & Forward Recognition Camera",
                SystemCategory = "6. Yakıt Hücresi (FCEV) ve ADAS Sistemleri",
                ChapterNumber = 20,
                Location = "Ön ızgara amblemi arkasında (Radar), Ön cam üst ortasında (Kamera), Tamponlarda (SONAR)",
                DiagramType = "ADAS_SENSORS_LEVELS",
                WhatItDoes = "SAE Seviye 0–5 otonom sürüş ve güvenlik sistemleri (ACC Adaptif Hız Sabitleyici, AEB Otomatik Acil Frenleme, LKA Şerit Takip, BSM Kör Nokta) için aracın çevresindeki araçları, yayaları, mesafeleri ve şerit çizgilerini algılar.",
                HowItWorks = "• RADAR (77 GHz Uzun Menzil / 24 GHz Kısa Menzil): Radyo dalgaları gönderip yansıyan dalganın frekans kaymasından (Doppler) öndeki aracın mesafesini ve bağıl hızını sis ve yağmurda bile ölçer.\n" +
                    "• Kamera: Şerit çizgilerini, hız sınırı tabelalarını ve yayaları optik olarak tanır.\n" +
                    "• LiDAR: Lazer darbeleriyle 3 boyutlu harita çıkarır.\n" +
                    "• SONAR (Ultrasonik): 40–50 kHz ses dalgasıyla tampon yakınındaki (0.2–5 m) park engellerini algılar.",
                InternalStructure = "77 GHz faz dizili radar anteni, CMOS yüksek çözünürlüklü kamera + cam ısıtıcı rezistans ve piezoelektrik ultrasonik tampon sensörleri.",
                NormalValues = "• İtme Açısı (Thrust Angle): 0.00° (Kalibrasyon öncesi 4 tekerlek rot ayarı tam olmalı)\n• Radar Ön Amblem: Metal içermeyen özel geçirgen plastik",
                FailureSymptoms = "• Ön cam değişimi, tampon sökümü veya rot ayarı sonrası kalibrasyon yapılmazsa: 'Pre-Collision System Malfunction / Front Radar Unavailable' uyarısı verir veya araç yan şeritteki araca hatalı fren yapar.",
                RelatedDtcs = new[] { "C1A10", "C1A11", "C1A14", "B2A00" },
                HowToTest = "Amblem üzerinde metalik boya/folyo/kir olup olmadığını, ön cam kamera görüş alanının temizliğini ve braket ayaklarının sağlamlığını kontrol edin.",
                HowToRepairOrReplace = "Herhangi bir ön cam, tampon, sensör veya süspansiyon/rot işleminden sonra mutlaka özel hedef panolarıyla STATİK ve/veya yol sürüşüyle DİNAMİK ADAS Kalibrasyonu yapılmalıdır!"
            });

            list.Add(new PartInfo
            {
                Id = "PART-12V-AGM",
                Name = "12V AGM (Emici Cam Mat) Yardımcı Akü ve Ultrakapasitör",
                EnglishName = "12V AGM Auxiliary Battery & Stop-Start Ultracapacitor",
                SystemCategory = "4. Şarj (EVSE / OBC) ve 12V/48V Sistemler",
                ChapterNumber = 9,
                Location = "Bagaj sağ/sol yan cebinde, arka koltuk altında veya motor bölmesinde",
                DiagramType = "BATTERY_12V_48V",
                WhatItDoes = "Araç kapalıyken tüm elektronik kontrol ünitelerini (PCM, BMS, Fren ECU) uyandırır ve kontak açıldığında yüksek gerilim Sistem Ana Rölelerini (SMR) kapatır. Stop-Start mikro hibritlerde ise Ultrakapasitör marş anında devreye girerek voltaj çökmesini önler.",
                HowItWorks = "AGM aküde sülfürik asit (H2SO4) cam elyaf matlara emdirilmiştir ve valf ayarlıdır (VRLA). Şarj sırasında çıkan hidrojen ve oksijen gazları %99 oranında içeride yeniden birleşir. Araç READY olduktan sonra DC-DC konvertör tarafından 14.0V–14.4V ile şarj edilir.",
                InternalStructure = "Kurşun dioksit (+) ve süngerimsi kurşun (-) plakalar, cam elyaf ayırıcı matlar, basınç tahliye valfi ve dışarıya açılan gaz tahliye hortumu (vent tube).",
                NormalValues = "• %100 SOC: ≥ 12.6V (AGM 12.8V) | %75: 12.4V | %50: 12.2V | %25: 12.0V\n• Yük Testi (1/2 CCA, 15 sn): ≥ 9.6V\n• Maksimum Şarj Voltajı: 14.4V (Sıcaklık < 50°C / 125°F)",
                FailureSymptoms = "• 12V AGM akü zayıfladığında hibrit/elektrikli araçta birbirinden alakasız onlarca sahte DTC kodu (ABS, Hava Yastığı, İletişim U-kodları, P3102) çıkar veya araç hiç READY olmaz!\n• Stop-Start sistemi devreye girmez.",
                RelatedDtcs = new[] { "B1500", "U0100", "P0560", "P0562" },
                HowToTest = "Elektronik İletkenlik (Conductance) test cihazı ile CCA ve iç direnç ölçümü yapın. Çift akülü mikro hibritlerde test öncesi iki aküyü elektriksel olarak mutlaka ayırın!",
                HowToRepairOrReplace = "Kabin/bagaj içi aküleri kesinlikle sıvı sulu aküyle değiştirmeyin; yalnızca VRLA AGM akü takın ve gaz tahliye hortumunu (vent tube) mutlaka bağlayın!"
            });

            list.Add(new PartInfo
            {
                Id = "PART-48V-ISG",
                Name = "36V/48V Kayış Tahrikli Marş-Jeneratör (BAS / BSG / ISG / eTorque)",
                EnglishName = "36V-48V Belt Alternator Starter (BAS / BSG / eTorque ISG)",
                SystemCategory = "4. Şarj (EVSE / OBC) ve 12V/48V Sistemler",
                ChapterNumber = 9,
                Location = "Motor ön kısmında aksesuar kayışı üzerinde (Alternatör konumunda)",
                DiagramType = "BATTERY_12V_48V",
                WhatItDoes = "Hafif hibrit (Mild Hybrid - GM BAS 36V/42V, Ram eTorque 48V, Mercedes EQ Boost) araçlarda özel çift yönlü gergi kasnağı ve kalın V-kanallı kayış üzerinden hem motoru sarsıntısız yeniden çalıştırır, hem kalkışta tork desteği verir, hem de yavaşlamada rejeneratif frenleme yaparak 48V Li-ion bataryayı şarj eder.",
                HowItWorks = "Soğuk ilk çalıştırmada normal 12V marş motoru kullanılırken, motor ısındıktan sonraki tüm Stop-Start çalıştırmalarını 36V/48V sıvı veya hava soğutmalı 3 fazlı ISG ünitesi kayış üzerinden ~600–800 RPM'de anında yapar. %8–%15 yakıt tasarrufu sağlar.",
                InternalStructure = "3 fazlı AC indüksiyon veya PM senkron motor/jeneratör, dahili/harici 48V invertör, çift yönlü (bi-directional) kayış gergi sistemi ve mavi/sarı orta gerilim kabloları.",
                NormalValues = "• Sistem Gerilimi: 36V – 48V DC (Şarj voltajı ~42V – 54V)\n• Kablo Rengi: Mavi veya Sarı (Orta Gerilim 14V–60V)",
                FailureSymptoms = "• Kayış gergisi bozulursa veya kayış esnerse: Stop-Start çalışmaz, kalkışta kayış ciyaklaması ve P0A7E / P0A90 / P16F3 kodları oluşur.",
                RelatedDtcs = new[] { "P0A90", "P0A94", "P0A7F", "U0110" },
                HowToTest = "Çift yönlü kayış gergisinin (dual tensioner) amortisör sönümlemesini, özel ağır hizmet kayışının aşınmasını ve 48V Li-ion batarya SOC seviyesini kontrol edin.",
                HowToRepairOrReplace = "Standart alternatör kayışı takılamaz; yüksek torka dayanıklı özel Kevlar/Aramid takviyeli hibrit kayış ve çift yönlü gergi kullanılmalıdır."
            });

            list.Add(new PartInfo
            {
                Id = "PART-INV-PUMP",
                Name = "İnvertör / Motor Elektroniği Elektrikli Soğutma Suyu Pompası",
                EnglishName = "Inverter / Motor Electronics Electric Coolant Pump",
                SystemCategory = "2. İnvertör, Konvertör ve Tahrik Motorları",
                ChapterNumber = 11,
                Location = "İnvertörün hemen altında veya sol ön far arkasında",
                DiagramType = "INVERTER_MOTOR_RESOLVER",
                WhatItDoes = "İnvertör (IGBT'ler), DC-DC konvertör ve transaks içindeki MG1/MG2 elektrik motorlarını soğutan bağımsız düşük sıcaklıklı soğutma devresinde antifrizi sürekli devridaim ettirir.",
                HowItWorks = "Araç READY veya IG-ON konumuna geçtiği anda 12V fırçasız motoruyla sürekli çalışır. Motor soğutma devresinden ayrı (veya düşük sıcaklıklı radyatör bölümüne bağlı) çalışarak IGBT sıcaklığını 65°C altında tutar.",
                InternalStructure = "12V fırçasız DC motor, manyetik tahrikli santrifüj çark (impeller) ve hız geri bildirim sinyali ucu.",
                NormalValues = "• Besleme: 12V DC\n• Genleşme Kabı Kontrolü: Kontak IG-ON/READY iken invertör rezervuar kapağı açıldığında sıvının güçlü şekilde dalgalanarak aktığı (türbülans) gözle görülmelidir!",
                FailureSymptoms = "• Pompa durursa: İnvertör birkaç dakika içinde aşırı ısınır, P0A93 (Inverter Cooling System Performance) veya P0A05–P0A07 kodu verir, önce klima kapanır, ardından araç gücü keser.",
                RelatedDtcs = new[] { "P0A93", "P0A00", "P0A05", "P0A06", "P0A07" },
                HowToTest = "Aracı READY yapın, invertör soğutma sıvısı genleşme kabının kapağını açıp sıvı akışını gözlemleyin ve elinizle pompa gövdesindeki titreşimi kontrol edin.",
                HowToRepairOrReplace = "Pompa değiştirildikten sonra hava alma tapası açılarak ve pompa çalıştırılarak sistemdeki hava tamamen çıkarılmalıdır (hava kalırsa pompa boşta döner ve P0A93 tekrar yanar)."
            });

            list.Add(new PartInfo
            {
                Id = "PART-AUX-TRANS-PUMP",
                Name = "Yardımcı Elektrikli Şanzıman Yağ Pompası ve PTC / Isı Pompası Valfi",
                EnglishName = "Auxiliary Electric Transmission Fluid Pump & Heat Pump / PTC Heater",
                SystemCategory = "5. Aktarma (eCVT), Fren, Direksiyon ve Klima",
                ChapterNumber = 16,
                Location = "Şanzıman alt karteri üzerinde veya yan gövdesinde (PTC ısıtıcı kalorifer kazanında)",
                DiagramType = "HVAC_HEATPUMP_POE",
                WhatItDoes = "• Yardımcı Elektrikli Yağ Pompası: ICE kırmızı ışıkta durduğunda (Stop-Start / EV modu) şanzıman içindeki hidrolik kavrama basıncını ve MG motor soğutmasını korur.\n• PTC Seramik Isıtıcı & Isı Pompası: Motor ısısı olmadığında kabini ısıtır.",
                HowItWorks = "Motor durduğunda kontrol modülü 12V (veya 3 fazlı düşük voltajlı) elektrikli yağ pompasını çalıştırır; böylece sürücü frenden ayağını çektiği anda kavramalar gecikmesiz ve sarsıntısız kavrar.",
                InternalStructure = "Fırçasız elektrik motoru, trokoid dişli yağ pompası ve dahili sürücü modülü.",
                NormalValues = "• Çalışma: ICE durduğunda otomatik devreye girer\n• PTC Isıtıcı İzolasyon Direnci: > 1.0 MΩ",
                FailureSymptoms = "• Pompa çalışmazsa: Stop-Start devre dışı kalır, kalkışta şanzıman boşa düşer gibi olup sert vuruntuyla kavrar ve P0C27 / P0C29 / P0C2A kodları verir.",
                RelatedDtcs = new[] { "P0C27", "P0C29", "P0C2A", "B1479" },
                HowToTest = "Tarama cihazıyla yardımcı şanzıman yağ pompasını aktif test ile çalıştırıp akım çekişini ve yağ basıncı PID değerini kontrol edin.",
                HowToRepairOrReplace = "Pompa değişimi sonrası yalnızca üreticinin belirttiği yalıtkan şanzıman sıvısı (ATF WS / Mercon LV / HMMF) ile seviye tamamlanır."
            });

            // === 2025 KİTABINDAN EKLENEN İLERİ SEVİYE PARÇALAR ===
            list.Add(new PartInfo
            {
                Id = "PART-BDU-PYRO",
                Name = "Akü Bağlantı Kesme Ünitesi (BDU / BJB) ve Piroteknik Sigorta (Pyro-Fuse)",
                EnglishName = "Battery Disconnect Unit (BDU) & Pyrotechnic Safety Switch (Pyro-Fuse)",
                SystemCategory = "1. Yüksek Gerilim (HV) Güvenlik ve Batarya Sistemi",
                ChapterNumber = 22,
                Location = "Yüksek gerilim batarya paketinin ön/üst çıkış haznesinde (Sızdırmaz kapak altında)",
                DiagramType = "UDS_ECER100_RESCUE",
                WhatItDoes = "HV batarya paketi ile araç arasındaki tüm yüksek gerilim güç akışını yönetir; normal sürüşte ana ve ön-şarj kontaktörleriyle devreyi açıp kapatırken, kaza veya kısa devre anında Piroteknik Sigortayı (Pyro-Fuse) ateşleyerek 1–2 milisaniyede yüksek gerilimi batarya içine hapseder.",
                HowItWorks = "Normal READY başlatmada önce Ön Şarj (Pre-charge) kontaktörü ve direnci üzerinden invertör kapasitörlerini doldurur, ardından Ana Pozitif ve Negatif kontaktörleri kapatır. Hava yastığı (SRS) beyninden çarpışma sinyali veya BMS'den aşırı akım komutu geldiğinde ise Pyro-Fuse içindeki barut kapsülü patlayarak bakır barayı fiziksel olarak koparır ve ECE-R100 gereği 5–60 saniye içinde bara enerjisini ≤ 0.2 Joule (<60V DC) seviyesine indirir.",
                InternalStructure = "Ana (+) ve (-) HV kontaktörler, Ön-şarj rölesi ve taş direnci, ana eriyen HV sigorta, Fluxgate/Şönt akım sensörü, Piroteknik Sigorta (Pyro-Fuse) ve HVIL güvenlik döngüsü pimi.",
                NormalValues = "• Ön Şarj Direnci: 20 Ω – 40 Ω\n• Pyro-Fuse Ateşleyici (Squib) Direnci: 1.8 Ω – 2.5 Ω (ASLA normal ohmmetre ile doğrudan ölçülmez, patlayabilir! Tarama cihazı PID verisinden okunur)\n• Kapalı Kontaktör Gerilim Düşümü: < 0.2V",
                FailureSymptoms = "• Hafif bir kaza/kaldırıma çarpma sonrası araçta fiziksel hasar yokken HV bara voltajının 0V kalması ve aracın READY olmaması\n• BDU kontaktör yapışması (P0AA1 / P0AA4) veya Ön Şarj zaman aşımı (P0A95)",
                RelatedDtcs = new[] { "P0A0A", "P0A0D", "P0AA6", "B1500" },
                HowToTest = "UDS SID 0x22 (ReadDataByIdentifier) ile BMS/SRS üzerinden 'Crash Event / Pyro-Fuse Deployment Status' ve kontaktör geri bildirim voltajlarını okuyun. 4 adımlı güç kesme sonrası Pyro-Fuse barasında süreklilik kontrolü yapın.",
                HowToRepairOrReplace = "Patlamış bir Pyro-Fuse kesinlikle lehimlenemez veya köprülenemez! Yeni Pyro-Fuse / BDU modülü takılır, UDS SID 0x31 (RoutineControl) ile BMS çarpışma kilidi (Crash Latch) sıfırlanır ve batarya kapağı kapatıldıktan sonra 2.0 kPa hava sızdırmazlık testi yapılır."
            });

            list.Add(new PartInfo
            {
                Id = "PART-CURR-SENSORS",
                Name = "İleri HV Akım Sensörleri (Hall Etkisi, Şönt, Rogowski Bobini ve Fluxgate)",
                EnglishName = "HV Current Sensors (Hall Effect, Shunt, Rogowski Coil & Fluxgate)",
                SystemCategory = "1. Yüksek Gerilim (HV) Güvenlik ve Batarya Sistemi",
                ChapterNumber = 24,
                Location = "HV Batarya BDU içinde (Negatif/Pozitif ana bara üzerinde) ve 3 fazlı İnvertör U-V-W çıkış baralarında",
                DiagramType = "UDS_ECER100_RESCUE",
                WhatItDoes = "HV bataryaya giren/çıkan şarj ve deşarj akımını (±500A–1000A) ve elektrik motorunun 3 faz akımını milisaniyelik hassasiyetle ölçerek BMS'nin Şarj Durumu (SoC - Coulomb Sayımı), Sağlık Durumu (SoH) ve aşırı akım korumasını hesaplamasını sağlar.",
                HowItWorks = "• Şönt Direnç (Shunt): Çok düşük dirençli (~50–100 µΩ) manganin bara üzerindeki mV düşümünü (V=I×R) ölçer.\n• Hall Etkisi (Açık/Kapalı Çevrim): Baranın etrafındaki demir çekirdek hava boşluğunda manyetik alanı temassız ölçer.\n• Rogowski Bobini: Demir çekirdeksiz (hava çekirdekli) sarmal bobindir; doyuma ulaşmadan çok yüksek hızlı AC ve kısa devre darbe akımlarını (di/dt) ölçer.\n• Fluxgate Sensörü: Çift doyurulabilir ferromanyetik çekirdek ile sıfır sıcaklık kaymasıyla (zero offset drift) en hassas DC/AC akım ve kaçak ölçümünü yapar.",
                InternalStructure = "Ferromanyetik nüve veya manganin şönt bara, ASIC sinyal işleme çipi, CAN/LIN veya 5V analog/PWM çıkış konnektörü.",
                NormalValues = "• Besleme: 5.0V veya 12V DC\n• 0 Amper (Yüksüz) Çıkış Voltajı: Analog sensörlerde tam 2.50V DC (Deşarjda 2.5V–4.5V, Şarjda 0.5V–2.5V)\n• Fluxgate Sıfır Kayması: < ±10 mA",
                FailureSymptoms = "• Araç park halindeyken (0A) bile tarama cihazında -15A veya +20A hayalet akım görünmesi\n• SoC yüzdesinin aniden %80'den %20'ye atlaması, P0A80 / P0AC0 (Akım Sensörü Devre Arızası) kodları",
                RelatedDtcs = new[] { "P0A80", "P0A1F", "P3061" },
                HowToTest = "Kontak IG-ON (READY değilken, HV akım = 0.0A iken) UDS SID 0x22 / OBD Mod $01 ile 'Battery Pack Current' PID değerini okuyun; 0.0A (±0.2A) göstermelidir. 5V referans ve şasi uçlarını DMM ile doğrulayın.",
                HowToRepairOrReplace = "Akım sensörü veya BDU değiştirildikten sonra tarama cihazıyla (UDS SID 0x31) 'Current Sensor Zero-Point Offset Calibration (Sıfır Noktası Kalibrasyonu)' mutlaka yapılmalıdır."
            });

            list.Add(new PartInfo
            {
                Id = "PART-FLOW-SENSORS",
                Name = "Batarya ve İnvertör Soğutma Akış (Debi) Sensörleri (Termal, Türbin ve Ultrasonik)",
                EnglishName = "Coolant Flow Rate Sensors (Thermal Mass, Turbine & Ultrasonic)",
                SystemCategory = "2. İnvertör, Konvertör ve Tahrik Motorları",
                ChapterNumber = 24,
                Location = "HV Batarya termal yönetim (Chiller) giriş hattında ve İnvertör/Stator sıvı soğutma devresinde",
                DiagramType = "INVERTER_MOTOR_RESOLVER",
                WhatItDoes = "HV batarya, SiC/IGBT invertör ve çekiş motoru soğutma kanallarından dakikada kaç litre (L/dk) soğutma sıvısı geçtiğini gerçek zamanlı ölçerek pompa arızasını, hava kabarcığını (kavitasyon) veya tıkalı soğutma kanalını aşırı ısınma başlamadan önce tespit eder.",
                HowItWorks = "• Termal Kütle Akış Sensörü: Akışkan içindeki ısıtılan sensör elemanının soğuma hızından kütle debisini ölçer (hareketli parçası yoktur).\n• Türbin Akış Sensörü: Sıvı akışıyla dönen manyetik kanatçıklı çarkın frekansını Hall sensörüyle ölçer.\n• Ultrasonik Akış Sensörü: Boru dışından gönderilen ultrasonik ses dalgalarının akış yönü ile ters yönü arasındaki geçiş süresi farkını (Transit-Time) hesaplar; akışa hiçbir mekanik direnç göstermez.",
                InternalStructure = "Sensör gövdesi, NTC sıcaklık probu, ultrasonik piezoelektrik kristaller veya mikro türbin çarkı, 3/4 pinli LIN/PWM konnektörü.",
                NormalValues = "• Normal Soğutma Debisi: Rölantide/normal sürüşte 6 – 12 L/dk, DC Hızlı Şarj (DCFC) veya tam yükte 15 – 25 L/dk\n• Çıkış Sinyali: 5V kare dalga (Frekans/PWM) veya LIN Bus mesajı",
                FailureSymptoms = "• Pompa çalıştığı halde sistemde hava kalması veya kanal tıkanması nedeniyle debinin < 2 L/dk altına düşmesi\n• P0A2F (Çekiş Motoru Aşırı Isınma) ve P0A93 (İnvertör Soğutma Sistemi Performansı) arıza kodları",
                RelatedDtcs = new[] { "P0A93", "P0A2F", "P0A05" },
                HowToTest = "UDS SID 0x2F (I/O Control) ile elektrikli soğutma pompasını %25, %50 ve %100 hızlarda sürerken akış sensörü L/dk PID verisinin doğrusal olarak arttığını ve dalgalanmadığını (hava kabarcığı varsa debi sürekli zıplar!) doğrulayın.",
                HowToRepairOrReplace = "Soğutma hattı açıldığında vakumlu dolum aparatı ile dolum yapın ve tarama cihazının 'Coolant Air Bleeding (Hava Alma) Rutini'ni (SID 0x31) çalıştırın."
            });

            list.Add(new PartInfo
            {
                Id = "PART-CELL-FORMATS",
                Name = "LFP Bıçak (Blade), Sodyum-İyon (Na-Ion), LTO ve 46800 Sekmesiz Hücreler",
                EnglishName = "LFP Blade, Sodium-Ion (Na-Ion), LTO & 46800 Tabless Battery Cells",
                SystemCategory = "1. Yüksek Gerilim (HV) Güvenlik ve Batarya Sistemi",
                ChapterNumber = 23,
                Location = "CTP (Cell-to-Pack) veya CTC (Cell-to-Chassis) yapısal batarya paketi içinde",
                DiagramType = "HV_BATTERY_BMS",
                WhatItDoes = "Aracın kullanım amacına göre (uzun menzil, maksimum yangın güvenliği, dondurucu soğukta çalışma veya 10C ultra hızlı şarj) elektrik enerjisini kimyasal olarak depolar.",
                HowItWorks = "• LFP Blade (3.2V): ~96 cm uzunluğundaki yassı prizmatik hücreler ara modül olmadan doğrudan pakete (CTP) yapısal kiriş gibi dizilir; kobalt içermez ve çivi delme testinde yanmaz.\n• 46800 Silindirik (46×80 mm): Sekmesiz (Tabless) elektrot uçları sayesinde iç direnci ve ısınmayı 5 kat düşürür.\n• Sodyum-İyon (Na-Ion, 2.3V–3.0V): Lityum içermez, -20°C'de %90 kapasite korur ve 0.0V'ta güvenle taşınabilir.\n• LTO (Lityum Titanat, 2.4V): Grafit yerine Titanat anot kullanır; 10C hızında şarj olur ve 15.000+ çevrim dayanır.",
                InternalStructure = "Katot (NMC811 / LFP / Sodyum), Anot (Grafit / Silikon / LTO / Sert Karbon), mikro gözenekli poliolefin ayırıcı (separator), elektrolit ve basınç tahliye ventili.",
                NormalValues = "• Hücre Nominal Voltajları: LTO = 2.4V | Na-Ion = 2.3–3.0V | LFP = 3.20V | NMC/NCA = 3.65V–3.70V\n• Modül Gerilimi Kontrolü (P3302): 5.0V – 8.5V (2S modül yapısı)\n• UN 3480 Hava Kargo Taşıma Sınırı: SoC ≤ %30",
                FailureSymptoms = "• Hücre modülü aşırı gerilimi (P3302) veya BMS voltaj algılama açık devresi (P3061)\n• Kese (Pouch) hücrelerde gaz oluşumu nedeniyle şişme (swelling) ve kapasite kaybı (SoH < %70)",
                RelatedDtcs = new[] { "P3302", "P3061", "P0A80", "P0A7F" },
                HowToTest = "UDS SID 0x22 ile tüm hücrelerin minimum/maksimum voltajlarını, iç dirençlerini (mΩ) ve sıcaklık sensörlerini karşılaştırın. P3302 durumunda BMS Pin A ile Bara B arasındaki sürekliliği ve 5.0V–8.5V modül voltajını ölçün.",
                HowToRepairOrReplace = "Hücre/modül değişimi öncesi yeni modülün voltajı mevcut paket voltajıyla ±0.05V hassasiyetle dengelenmeli; kapak kapatıldıktan sonra 2.0 kPa (0.0204 kg/cm²) hava sızdırmazlık testi yapılmalıdır."
            });

            list.Add(new PartInfo
            {
                Id = "PART-V2G-AFE-OBC",
                Name = "Çift Yönlü (V2G / V2H / V2L) Aktif Ön Uç (AFE) Doğrultucu ve OBC",
                EnglishName = "Bi-Directional V2G/V2H Active Front End (AFE) & Dual Active Bridge OBC",
                SystemCategory = "4. Şarj (EVSE / OBC) ve 12V/48V Sistemler",
                ChapterNumber = 24,
                Location = "Motor bölmesinde veya arka aks üzerinde (J1772 / CCS Combo şarj portuna bağlı)",
                DiagramType = "CHARGING_J1772",
                WhatItDoes = "Şarj sırasında (G2V) şebekeden gelen AC elektriği yüksek güç faktörüyle (PFC ≈ 0.99) HV DC'ye çevirerek bataryayı doldurur; V2L/V2H/V2G modunda ise HV bataryadaki DC enerjiyi tekrar 230V/50Hz (veya 120V/240V 60Hz) saf sinüs AC elektriğe dönüştürerek dış cihazları, evi veya elektrik şebekesini besler.",
                HowItWorks = "Geleneksel tek yönlü OBC'lerde bulunan pasif diyot doğrultucu köprüsü yerine, her iki yönde akım geçirebilen tam kontrollü SiC (Silisyum Karbür) MOSFET tabanlı Aktif Ön Uç (AFE) evirici/doğrultucu ve galvanik izolasyonlu Çift Aktif Köprü (DAB - Dual Active Bridge) DC-DC katı kullanır.",
                InternalStructure = "EMC filtresi, 6'lı SiC MOSFET Aktif Ön Uç (AFE) köprüsü, yüksek frekanslı izoleli ferritin trafo, Çift Aktif Köprü (DAB) DC-DC katı ve ISO 15118 PLC (Power Line Communication) modemi.",
                NormalValues = "• AC Giriş / Çıkış: 110V–240V AC (Tek faz 3.6–7.4 kW) veya 400V AC (3 faz 11–22 kW)\n• V2L Çıkış Gücü: Genellikle 230V AC / 16A (3.68 kW)\n• Güç Faktörü (PFC): ≥ 0.99 | Verimlilik: %94 – %97",
                FailureSymptoms = "• Araç DC hızlı şarjda (DCFC) şarj olurken AC istasyonda şarj olmaması (P0CF4)\n• V2L adaptörü takıldığında 230V AC çıkış vermemesi veya aşırı ısınma nedeniyle gücü düşürmesi",
                RelatedDtcs = new[] { "P0CF4", "P0AA6", "U0100" },
                HowToTest = "Tarama cihazıyla OBC girişindeki AC şebeke voltajını, Control Pilot PWM görev döngüsünü, DC bara voltajını ve V2L deşarj yetkilendirme durumunu kontrol edin.",
                HowToRepairOrReplace = "Sıvı soğutmalı OBC değişimi sonrası soğutma sisteminin havası alınmalı ve HV gövde-şasi eşpotansiyel bağlama direncinin < 0.1 Ω olduğu doğrulanmalıdır."
            });

            list.Add(new PartInfo
            {
                Id = "PART-EQUIPOTENTIAL-BOND",
                Name = "ECE-R100 Eşpotansiyel Bağlama (Potansiyel Dengeleme < 0.1 Ω) Şasi Hatları",
                EnglishName = "ECE-R100 Equipotential Bonding Straps & Chassis Grounding (< 0.1 Ohm)",
                SystemCategory = "1. Yüksek Gerilim (HV) Güvenlik ve Batarya Sistemi",
                ChapterNumber = 22,
                Location = "Tüm HV bileşenlerin (İnvertör, Motor, Kompresör, OBC, Batarya Kasası) metal gövdeleri ile araç ana şasisi arasında",
                DiagramType = "UDS_ECER100_RESCUE",
                WhatItDoes = "Yüksek gerilim bileşenlerinden herhangi birinde iç yalıtım çökmesi (şasiye kaçak) meydana gelirse, metal gövdeler arasında insanı çarpacak bir gerilim farkı (potansiyel farkı) oluşmasını engeller ve BMS izolasyon izleme devresinin hatayı anında yakalamasını sağlar.",
                HowItWorks = "Tüm açıkta kalan iletken HV muhafazalarını kalay kaplı örgülü bakır şeritler veya tırtıklı kilit pullu M6/M8 cıvatalar ile doğrudan araç şasisine < 0.1 Ω (100 mΩ) dirençle bağlayarak tüm metal yüzeyleri aynı elektriksel potansiyele getirir.",
                InternalStructure = "Kalaylı bakır örgü şeritler, ekranlı (shielded) turuncu HV kablosu 360° EMI/topraklama bilezikleri ve boyasız şasi saplamaları.",
                NormalValues = "• ECE-R100 Zorunlu Maksimum Direnç: < 0.1 Ω (< 100 mΩ) — 5V ve en az 200 mA akım uygulayan 4 telli Kelvin miliohmmetre ile ölçülür!\n• İdeal Pratik Değer: 5 mΩ – 45 mΩ",
                FailureSymptoms = "• Eşpotansiyel bağlama koparsa veya cıvata altı boyalı/oksitli kalırsa (> 0.1 Ω): HV bileşen gövdesinde tehlikeli dokunma gerilimi oluşur, ayrıca 360° ekranlama bozulduğu için CAN Bus ve Resolver hatlarında şiddetli elektromanyetik parazit (EMI / U0100 / P0A3F) meydana gelir!",
                RelatedDtcs = new[] { "P0AA6", "P0A3F", "U0100" },
                HowToTest = "Standart 2 telli multimetre kullanmayın! 4 telli (Kelvin) miliohmmetre problarının bir ucunu temiz araç şasisine, diğer ucunu HV bileşeninin metal gövdesine dokundurun; okunan değer < 0.1 Ω (100 mΩ) olmalıdır.",
                HowToRepairOrReplace = "Şasi bağlantı yüzeyindeki boya, pas ve korozyonu metalik parlaklığa kadar temizleyin, cıvatayı fabrika torkuyla sıkın ve ölçümü tekrarlayıp kaydedin."
            });

            list.Add(new PartInfo
            {
                Id = "PART-HV-ORANGE-CABLES",
                Name = "Yüksek Gerilim Turuncu Güç Kabloları, 360° EMI Ekranlama Örgüsü ve Ferit Çekirdekler",
                EnglishName = "High-Voltage Orange Power Cables, 360-Degree EMI Shielding & Ferrite Cores",
                SystemCategory = "1. Yüksek Gerilim (HV) Güvenlik ve Batarya Sistemi",
                ChapterNumber = 1,
                Location = "HV Batarya paketi (arka/taban altı) ile ön kaput altındaki İnvertör, MG1/MG2, OBC, PTC Isıtıcı ve HV Klima Kompresörü arasında taban zırhı boyunca",
                DiagramType = "HV_SAFETY",
                WhatItDoes = "60V DC / 30V AC üzerindeki yüksek gerilimli (200V–800V) ve yüksek akımlı (150A–500A) elektrik enerjisini tüm HV bileşenleri arasında güvenle taşır; dış katmanındaki 360° metal ekranlama örgüsü (Shielding) ve ferit çekirdekler ise IGBT'lerin 10–20 kHz anahtarlama gürültüsünün (EMI/RFI) 12V CAN-Bus ve Resolver sinyallerini bozmasını engeller.",
                HowItWorks = "İçten dışa doğru 5 katmandan oluşur: (1) Çok telli esnek kalaylı bakır veya alüminyum iletken çekirdek, (2) Yüksek dielektrik dayanımlı iç silikon/XLPE yalıtkan, (3) 360° kalaylı bakır ekranlama örgüsü ve alüminyum folyo (her iki uçta metal konnektör gövdesinden şasiye < 0.1 Ω ile topraklanır), (4) Aşınma belirteçli iç kılıf, (5) Uluslararası standart (SAE J1673 / ISO 6469) parlak TURUNCU dış koruyucu kılıf ve zırh borusu.",
                InternalStructure = "Esnek çok telli bakır iletken, XLPE/Silikon çift katmanlı dielektrik yalıtım, 360° EMI bakır örgü kalkan, yüksek frekans sönümleyici Ferit Çekirdek (Ferrite Bead), su geçirmez IP67/IP69K konnektörler ve HVIL güvenlik köprü pinleri.",
                NormalValues = "• Kablo Rengi: Parlak Turuncu (≥ 60V DC / ≥ 30V AC için zorunlu standart)\n• İletken - Şasi (veya İletken - Ekranlama Örgüsü) İzolasyon Direnci: ≥ 10 MΩ – 500 MΩ (500V/1000V Megohmmetre ile)\n• Ekranlama Örgüsü (Shield) - Şasi Eşpotansiyel Direnci: < 0.1 Ω (100 mΩ)\n• Uçtan Uca İletken Direnci: < 5 mΩ – 15 mΩ",
                FailureSymptoms = "• Taban altından taş çarpması, kriko yanlış yere vurulması veya kemirgen ısırması sonucu turuncu kılıfın yırtılıp ekranlama örgüsüne temas etmesi: P0AA6 (İzolasyon Kaçağı) ve aracın READY olmaması.\n• Konnektör ekranlama bileziğinin (Shield Ring) oksitlenmesi: Resolver (P0A3F) ve CAN-Bus (U0100) üzerinde elektromanyetik parazit.",
                RelatedDtcs = new[] { "P0AA6", "P0A0D", "P0A3F", "U0100" },
                HowToTest = "1) Gözle kontrolde taban altı turuncu kablolarda ezilme, sürtünme veya bakır örgünün görünmesi varsa kablo derhal kullanım dışı bırakılır.\n2) 4 adımlı HV güç kesme sonrası her iki ucu ayrılmış turuncu kablonun merkez iletkeni ile dış metal ekranlama halkası arasında 1000V Megohmmetre ile yalıtım testi yapın (≥ 100 MΩ olmalı).",
                HowToRepairOrReplace = "⚠️ KESİN KURAL: Hasarlı bir yüksek gerilim turuncu kablosu ASLA kesilip ek yapılamaz, lehimlenemez veya elektrik bandıyla sarılamaz! Yalnızca uçtan uca komple yeni fabrika kablo demetiyle değiştirilir."
            });

            list.Add(new PartInfo
            {
                Id = "PART-HV-CHILLER-EXV",
                Name = "HV Batarya Plakalı Soğutucu Eşanjörü (Chiller), EXV Valfi ve Çok Yollu Termal Valf (Octovalve)",
                EnglishName = "HV Battery Plate Chiller, Electronic Expansion Valve (EXV) & Multi-Way Thermal Valve (Octovalve)",
                SystemCategory = "5. Aktarma (eCVT), Fren, Direksiyon ve Klima",
                ChapterNumber = 16,
                Location = "Ön kaput altında klima boruları ile batarya soğutma sıvısı (antifriz) borularının kesiştiği termal yönetim manifoldu üzerinde",
                DiagramType = "HVAC_HEATPUMP_POE",
                WhatItDoes = "DC hızlı şarj (DCFC 150–350 kW) veya sıcak havalarda HV batarya paketini dış ortam sıcaklığının da altına soğutmak için klima soğutucu gazının (R134a / R1234yf) soğukluğunu batarya soğutma sıvısına (antifrize) aktarır; çok yollu valf (Octovalve) ise motor/invertör atık ısısını kışın bataryayı ve kabini ısıtmak için yönlendirir.",
                HowItWorks = "Chiller, üst üste dizilmiş lehimli alüminyum plakalardan oluşan kompakt bir ısı eşanjörüdür; bir kanaldan soğuk klima gazı, komşu kanaldan batarya antifrizi birbirine karışmadan ters yönlü akar. Üzerindeki adım motorlu Elektronik Genleşme Valfi (EXV), BMS'in sıcaklık komutuna göre klima gazı akışını %0 ile %100 arasında milimetrik açıp kapatarak bataryayı ideal 20°C–30°C aralığında tutar.",
                InternalStructure = "Çok plakalı alüminyum lehimli eşanjör (Chiller), 4 veya 5 pinli adım motorlu Elektronik Genleşme Valfi (EXV), giriş/çıkış NTC su sıcaklık sensörleri ve 4/5/8 yollu döner termal yönlendirme valfi (Multi-way Coolant Valve / Octovalve).",
                NormalValues = "• Aktif Soğutmada Chiller Su Giriş - Çıkış Sıcaklık Farkı (ΔT): 3°C – 8°C\n• EXV Adım Motoru Bobin Direnci: ~30 Ω – 50 Ω\n• Termal Valf Konum Geri Bildirimi: 0.5V – 4.5V (veya LIN-Bus mesajı)",
                FailureSymptoms = "• EXV valfi kapalı sıkışırsa: Kabin kliması buz gibi soğuttuğu halde DC hızlı şarjda batarya sıcaklığı >45°C–50°C'ye fırlar, şarj gücü 150 kW'tan 25 kW'a düşer (Thermal Throttling).\n• EXV açık sıkışırsa: Kabin soğutmaz, batarya aşırı soğur.\n• Chiller iç plakası delinirse (Çok Tehlikeli!): Klima gazı antifriz kabına basılır veya antifriz klima kompresörüne kaçarak P0AA6 izolasyon hatası yaratır!",
                RelatedDtcs = new[] { "P0A81", "P0A9C", "B1479", "P0AA6" },
                HowToTest = "Tarama cihazı 'Active Test' menüsünden Batarya Chiller EXV valfini %0'dan %100'e açıp HV klima kompresörünü çalıştırın; Chiller çıkış suyu sıcaklığının 1–2 dakika içinde 5°C+ düştüğünü canlı PID'den doğrulayın.",
                HowToRepairOrReplace = "Chiller veya EXV sökülmeden önce klima gazı POE uyumlu istasyonla geri çekilir. Montaj sonrası yeni O-ring contalar POE yağıyla ıslatılarak takılır, hem klima devresi vakumlanır hem de batarya soğutma devresinin havası vakumla alınır."
            });

            list.Add(new PartInfo
            {
                Id = "PART-EDM-SHAFT-SEAL",
                Name = "Tahrik Motoru Mil Topraklama Fırçası (EDM Fırçası), Seramik Rulman & Şaft Keçesi",
                EnglishName = "Drive Motor Shaft Grounding Ring/Brush, Hybrid Ceramic Bearing & Coolant Rotor Seal",
                SystemCategory = "3. Elektrik Motorları, İnvertör (IGBT) ve Güç Elektroniği",
                ChapterNumber = 11,
                Location = "Çekiş motoru (Drive Unit) rotor şaftının çıkışı, inverter bölmesi sınırı ve rotor/stator rulman yuvaları",
                DiagramType = "MOTOR_INVERTER",
                WhatItDoes = "Mil topraklama halkası/fırçası (Shaft Grounding Ring), invertörün yüksek frekanslı PWM anahtarlaması sırasında rotor milinde indüklenen yüksek gerilim ortak mod akımlarını motor bilyelerinden geçmeden güvenle şaseye aktararak rulmanları akım erozyonundan (EDM Fluting) korur. Rotor şaft keçesi ise motor içi soğutma sıvısı veya şanzıman yağının stator sargısına ve invertöre sızmasını önler.",
                HowItWorks = "Karbon mikro-fiber fırça veya iletken grafit bilezik, dönen rotor miline sürekli sıfır dirençle (< 1 Ω) temas ederek milde biriken elektrostatik ve indüktif voltajı motor gövdesine baypas eder. Eğer bu fırça aşınır veya yağlanırsa akım rulman bilyeleri üzerindeki ince yağ filminden ark (kıvılcım) yaparak geçer ve çelik bilezikte mikroskobik 'çamaşır tahtası' oyukları (fluting) açar.",
                InternalStructure = "İletken karbon fiber / gümüş-grafit topraklama halkası, seramik (Silisyum Nitrür Si3N4) yalıtkan bilyalı rulman (bazı modellerde) ve PTFE/Viton yüksek devirli (18.000 RPM) rotor şaft keçesi + tahliye (weep) kanalı.",
                NormalValues = "• Rotor Şaftı – Motor Gövdesi Topraklama Direnci (Düşük akım mΩ): < 0.5 Ω – 2.0 Ω\n• Sağlam Motor Rulmanında 18.000 RPM'e Kadar Ses / Titreşim: Pürüzsüz (< 0.2 g, tramvay/ıslık uğultusu yok)\n• Stator – Gövde İzolasyonu (Keçe sızdırmazsa): ≥ 100 MΩ (500V DC Meger)",
                FailureSymptoms = "• Mil topraklama fırçası biterse (EDM Fluting): 65–95 km/s hızda vites/gaz fark etmeksizin sabit, hız arttıkça frekansı yükselen 'tramvay/türbin uğultusu'.\n• Rotor şaft keçesi kaçırırsa (Tesla LDU / Zoe vb.): Stator sargısına ve invertör kartına soğutma suyu dolması, P0AA6 izolasyon kaçağı ve ani IGBT modülü yanması!",
                RelatedDtcs = new[] { "P0AA6", "P3120", "P0A3F", "P0A2F" },
                HowToTest = "1) Araç lifte kaldırılıp tekerlekler 70–80 km/s döndürülürken elektronik steteskop ile motor rulman yataklarından EDM uğultusu dinlenir.\n2) Şaft keçesi altındaki hız sensörü veya tahliye tapası sökülerek kırmızı/mavi antifriz damlası/buharı olup olmadığı boroskop kamerayla incelenir.\n3) Rotor mili dış ucu açıkta ise mil ile gövde arasında topraklama sürekliliği ölçülür.",
                HowToRepairOrReplace = "EDM hasarlı rulmanlar standart çelik rulmanla değil, fabrika spesifikasyonu Hibrit Seramik (Si3N4 bilyalı) veya yeni mil topraklama halkasıyla birlikte set olarak değiştirilir. Rotor keçesi kaçıran tahrik ünitelerinde keçe + yatak revizyonu (veya uygun modellerde harici soğutma hattı 'Coolant Bypass/Delete' kiti) uygulanır."
            });

            list.Add(new PartInfo
            {
                Id = "PART-12V-LIFEPO4-SGW",
                Name = "12V / 16V Lityum (LiFePO4) Yardımcı Akü, Reset Rölesi & SGW / DoIP Ağ Geçidi",
                EnglishName = "12V/16V LiFePO4 Auxiliary Battery (BMS Integrated) & Secure Gateway (SGW / SFD) DoIP Module",
                SystemCategory = "2. Düşük Gerilim (12V/48V), Şarj (OBC) ve İletişim Ağları",
                ChapterNumber = 9,
                Location = "12V/16V Lityum akü: Ön kaput altı veya arka koltuk altı; SGW (Secure Gateway) Modülü: Torpido altı / OBD-II DLC soketinin hemen arkası",
                DiagramType = "HV_SAFETY",
                WhatItDoes = "Modern EV/HEV'lerde kurşun-asit AGM akünün yerini alan 12V/16V Lityum-İyon (LiFePO4/NMC) yardımcı akü yarı ağırlıkla daha uzun çevrim ömrü sunar ve dahili BMS ile aşırı deşarjda kendi çıkışını keser. SGW (Secure Gateway / SFD) ise OBD-II portundan gelen siber saldırıları ve yetkisiz yazma/kalibrasyon komutlarını filtreler; DoIP (ISO 13400) ise Ethernet üzerinden 100 Mbps yüksek hızlı ECU teşhis/yazılım akışını yönetir.",
                HowItWorks = "• 12V/16V LiFePO4 Akü: İçindeki küçük BMS kartı hücre voltajı 10.5V civarına indiğinde dahili güç MOSFET'lerini açar ve akü dış terminalinde **0.0V** gösterir (yedek enerji içeride kilitlidir; Hyundai/Kia hibritlerde kokpitteki '12V Batt Reset' düğmesi veya uyandırma palsiyle röle geçici kapatılır).\n• SGW & DoIP: OBD-II Pin 6-14 klasik CAN (500 kbps) yanında Pin 3-11-12-13 (TX+/TX-/RX+/RX-) üzerinden 100BASE-TX Ethernet taşır; Pin 8'e 12V aktivasyon uygulandığında DoIP oturumu açılır, ancak yazma/silme için OEM sunucusundan SGW/SFD kripto tokenı doğrulaması şarttır.",
                InternalStructure = "4S LiFePO4 prizmatik hücreler (13.2V nominal) veya 4S NMC (15.5V/16V Tesla), dahili kesme MOSFET kartı, LIN haberleşme pini; SGW içinde yüksek hızlı Ethernet switch, kripto güvenlik çipi ve çoklu CAN-FD portları.",
                NormalValues = "• 12V LiFePO4 Uyku/Koruma Kesik Durumu: Terminallerde 0.0V (Hücreler içeride ~11.2V!)\n• 12V LiFePO4 Normal / DC-DC Şarj Gerilimi: 13.3V – 14.6V | Tesla 16V Li-Ion: 15.5V – 16.0V\n• DoIP (ISO 13400) Ethernet Çiftleri: OBD Pin 3-11 ve Pin 12-13 (100 Ω empedans) | Pin 8 Aktivasyon: ~12V (200-500 Ω üzerinden)",
                FailureSymptoms = "• 12V LiFePO4 üzerine klasik kurşun-asit 'Sülfat Giderme (>15.5V)' şarj cihazı bağlanırsa dahili BMS anında yanar!\n• SGW/SFD kilidi açılmazsa: Tarama cihazı DTC okur ama silemez, eHB fren havası alınamaz ve kalibrasyon 'Security Access Denied' ile reddedilir.\n• 12V parazitik uyku akımı (>50 mA) varsa: 2 günde 12V akü boşalır ve araç kapıları bile açılmaz.",
                RelatedDtcs = new[] { "U0293", "U0100", "P0A09", "U0146" },
                HowToTest = "1) 0.0V ölçen 12V Lityum aküye takviye/uyandırma yaparken SADECE Lityum uyumlu sabit 13.8V–14.2V güç kaynağı kullanın.\n2) Parazitik akım testinde kutup başını sökmeden 30 dk uyku sonrası sigortalar üzerinden mV düşümü ölçün (≤ 0.1–0.2 mV).\n3) DoIP iletişim yoksa OBD Pin 8'de aktivasyon gerilimini ve DoIP Ethernet kablosunun pin 3/11/12/13 sürekliliğini kontrol edin.",
                HowToRepairOrReplace = "12V/16V Li-Ion akü yerine kesinlikle kurşun-asit akü takılmaz (şarj algoritması ve gerilimi farklıdır). SGW arızalarında veya yetkili işlemlerde OEM SGW/AutoAuth oturumu açılır; gerekirse üretici protokolüne uygun SGW modülü kodlanarak değiştirilir."
            });

            list.Add(new PartInfo
            {
                Id = "PART-TIM-COLDPLATE",
                Name = "Batarya Soğutma Plakası (Cold Plate), TIM Termal Ped/Macun & 800V Yıldız-Üçgen Boost",
                EnglishName = "HV Battery Cold Plate, Thermal Interface Material (TIM Gap Pad) & 400V-to-800V Rear Inverter Boost",
                SystemCategory = "1. Yüksek Gerilim (HV) Güvenlik ve Batarya Sistemi",
                ChapterNumber = 23,
                Location = "Batarya modüllerinin alt yüzeyi ile alüminyum taban kasası arasında (Cold Plate + TIM) ve arka tahrik invertörü yüksek voltaj bara switching kontaktörlerinde (e-GMP 800V)",
                DiagramType = "CELL_CHEM_UN3480",
                WhatItDoes = "Batarya soğutma plakası (Cold Plate) ve TIM (Thermal Interface Material — Termal Arayüz Macunu/Pedi), hızlı şarjda hücrelerin ürettiği yoğun ısıyı soğutma sıvısına (glikol/BSC) aktarır. 800V mimarili araçlarda (Hyundai Ioniq 5/6, Kia EV6, Porsche Taycan) 400V DC hızlı şarj istasyonlarına bağlanıldığında ise arka elektrik motoru sargıları ve SiC invertör, yıldız nötr noktası kontaktörü üzerinden 400V'u 800V'a yükselten bir DC-DC Boost Konvertör gibi çalışır.",
                HowItWorks = "• TIM Termal Arayüz: Modül tabanı ile soğutma plakası metal metale dokunursa arada mikronluk hava boşlukları kalır ve ısı iletilmez. Pembe/mavi yüksek ısı iletkenlikli (2.5 – 4.0 W/mK) ve elektrik yalıtkan (>10 kV/mm) gap pad veya dispenser macun aradaki tüm havayı yok eder.\n• BSC Düşük İletkenlikli Sıvı: Soğutma kanalları hücrelere çok yakın olan tasarımlarda olası sızıntıda kısa devre/elektroliz çıkmasını önlemek için iletkenliği < 5 µS/cm olan dielektrik mavi/pembe BSC sıvısı kullanılır.\n• 400V→800V Boost: 400V şarj istasyonu takıldığında BDU Boost kontaktörü 400V+ hattını arka PMSM motorun stator yıldız nötr noktasına verir; arka SiC invertör bu endüktansı kullanarak gerilimi 800V bara seviyesine çıkarır.",
                InternalStructure = "Lehimli kanallı alüminyum soğutma tablası (Cold Plate / Cooling Ribbon), 2–4 mm kalınlığında TIM termal gap fill/pad, dielektrik Mavi BSC soğutma sıvısı, BDU içi 800V/400V seri-paralel / boost kontaktörleri.",
                NormalValues = "• TIM Termal İletkenlik: 2.5 – 5.0 W/mK | Dielektrik Delinme Dayanımı: ≥ 8 – 12 kV/mm\n• Batarya Modülleri Arası Sıcaklık Farkı (ΔT Şarj Sırasında): < 5°C\n• Düşük İletkenlikli Soğutma Sıvısı (BSC): İletkenlik < 5 – 20 µS/cm (Normal antifriz > 2.500 µS/cm!)\n• Batarya Soğutma Plakası Vakum Tutma Testi: -0.6 / -0.8 Bar vakumda sızıntısız 10 dk",
                FailureSymptoms = "• TIM macun unutulursa veya kalın/düzensiz sürülürse: Değiştirilen tek modül 350 kW şarjda 60°C'ye fırlayarak tüm paketi keser.\n• Cold plate üzerinde glikol sızıntısı fark edilmeden paket kapatılırsa: 1 hafta sonra P0AA6 izolasyon hatası ve hücre içi korozyon oluşur.\n• BSC soğutma sistemine normal antifriz konulursa: Birkaç gün içinde elektroliz ve P0AA6 izolasyon arızası görülür.",
                RelatedDtcs = new[] { "P0AA6", "P0C73", "P0A80", "P3374" },
                HowToTest = "1) Batarya paketi açıldığında eski TIM macunu tamamen sıyırın; yeni soğutma plakasına -0.7 Bar vakum pompası bağlayıp manometrenin düşmediğini doğrulayın.\n2) Kızılötesi termal kamera (FLIR) ile yüksek yükte modül yüzey sıcaklık dağılımını kontrol edin (>6°C sıcak ada varsa TIM boşluğu vardır).\n3) BSC sıvısından örnek alıp dijital İletkenlik Ölçer (µS/cm) ile dielektrik temizliğini ölçün.",
                HowToRepairOrReplace = "Sökülen her modülün altına fabrika kalınlık şablonuna göre çift bileşenli taze TIM termal macun veya yeni gap pad uygulanır; modül cıvataları ortadan dışa doğru diyagonal torklanır ve pakete kapatmadan önce soğutma hattına vakum testi, kapattıktan sonra gövdeye 2.0 kPa hava sızdırmazlık testi yapılır."
            });
        }
    }
}
