using System;
using System.Collections.Generic;

namespace EvHevMasterApp
{
    public static class RepairsAndCasesData
    {
        public static void Load(List<RepairGuide> repairs, List<CaseStudyInfo> cases)
        {
            // 1. 4 ADIMLI HV GÜÇ KESME PROSEDÜRÜ
            repairs.Add(new RepairGuide
            {
                Id = "REP-01",
                Title = "1. Yüksek Gerilim (HV) Sisteminin Gücünü Kesme (4 Adımlı De-energizing) ve 0V Doğrulama",
                SystemCategory = "HV Güvenlik ve Hazırlık",
                RiskLevel = "KRİTİK ÖLÜMCÜL TEHLİKE (200V - 800V DC)",
                RequiredPpeAndTools = "• Sınıf 0 (1.000V AC / 1.500V DC) HV Kauçuk Eldiven + Deri Koruyucu Eldiven\n• ANSI Z87.1 Yan Korumalı Gözlük / Yüz Siperliği\n• CAT III 1.000V Dijital Multimetre (DMM) ve CAT III Problar\n• Yalıtımlı Kauçuk Paspas, Güvenlik Konileri, Kilitli Anahtar Kutusu (LOTO)",
                Symptoms = "HV batarya, invertör, MG1/MG2 motor kabloları, HV klima kompresörü veya turuncu kablolar üzerinde yapılacak her türlü söküm/onarım öncesi zorunlu hazırlık.",
                RootCauses = "Yüksek gerilim sisteminde kapasitörlerde kalan artık (rezidüel) voltajın veya yanlışlıkla aracın READY moduna geçmesinin teknisyeni çarpmasını önlemek.",
                StepByStepProcedure = new[]
                {
                    "ADIM 0 (KKD ve Eldiven Şişirme Testi): Yüzük, saat ve tüm metal eşyaları çıkarın. Sınıf 0 kauçuk eldivenleri manşetten parmak ucuna doğru yuvarlayarak (Roll Test) hava kaçağı olmadığından emin olun (Asla basınçlı atölye havası kullanmayın!). Üzerine deri koruyucu eldivenleri giyin.",
                    "ADIM 1 (Kontağı Kapatma ve Anahtarı Uzaklaştırma): Gösterge panelindeki READY ışığının tamamen söndüğünü doğrulayın ve kontağı OFF yapın. Akıllı anahtarı (Smart Key) veya PAAK telefonu aracın kendi kendine uyanmasını önlemek için araçtan EN AZ 15 FEET (5 METRE) uzağa götürüp kilitli kutuya koyun.",
                    "ADIM 2 (12V Yardımcı Aküyü Ayırma ve Kapasitör Deşarj Süresi): 12V yardımcı akünün negatif (-) kutup başını sökün ve yanlışlıkla temas etmemesi için ucunu yalıtın. İnvertör içindeki yüksek voltajlı kondansatörlerin boşalması için üretici kılavuzuna göre 5 ila 15 dakika (Standart: EN AZ 10 DAKİKA) bekleyin.",
                    "ADIM 3 (HV Servis Fişini / MSD Çıkarma): Sınıf 0 HV eldivenleriniz takılıyken HV batarya üzerindeki turuncu Servis Fişinin (Service Plug) kilidini kaydırarak açın, kolu kaldırıp fişi çekin. Çıkardığınız servis fişini cebinize veya kilitli LOTO kutusuna koyun.",
                    "ADIM 4 (Live-Dead-Live 0V Doğrulaması): CAT III 1.000V DMM'yi DC Volt kademesine alın. (a) Önce sağlam 12V aküde DMM'nin doğru ölçtüğünü doğrulayın (Live). (b) İnvertör kapağını açın, TEK EL KURALI ile (diğer eliniz cebinizde) HV+ ile HV- arası, HV+ ile Şasi arası ve HV- ile Şasi arasında 0.0 Volt olduğunu doğrulayın (Dead). (c) DMM'yi tekrar 12V aküde test ederek cihazın arızalanmadığını doğrulayın (Live)."
                },
                VerificationAndCalibration = "İşlem bittikten sonra sistemi tekrar devreye alırken: Önce tüm HV kapaklarını kapatın -> Servis fişini takıp sürgüsünü SONUNA KADAR kaydırarak kilitleyin (HVIL kapanmalı!) -> En son 12V aküyü bağlayın.",
                CriticalTechTips = "Servis fişi çıkarıldıktan sonra bile HV batarya kutusunun kendi içindeki modüllerde tam voltaj vardır! Ayrıca aracı tekerlekleri yerdeyken itmeyin; PM motorlar dönerken yüksek voltaj üretir."
            });

            // 2. P0AA6 İZOLASYON KAYBI TEŞHİSİ
            repairs.Add(new RepairGuide
            {
                Id = "REP-02",
                Title = "2. P0AA6 Yüksek Gerilim İzolasyon Kaybı (LOI - Şasiye Kaçak) Adım Adım Arıza Bulma",
                SystemCategory = "HV Güvenlik ve Batarya Sistemi",
                RiskLevel = "YÜKSEK GERİLİM (500V / 1.000V Megohmmetre Testi)",
                RequiredPpeAndTools = "• Sınıf 0 HV Eldivenler\n• Fluke 1587 (veya eşdeğeri) CAT III 1.000V İzolasyon Multimetresi (Megohmmetre)\n• Fabrika Seviyesi Tarama Cihazı (Alt Kod / INF Code okuyabilen)",
                Symptoms = "Gösterge panelinde Kırmızı Üçgen / 'Check Hybrid System / Stop Vehicle Safely' uyarısı, P0AA6 DTC kodu. Araç kapatıldıktan sonra tekrar READY moduna geçmez.",
                RootCauses = "1) HV Klima Kompresörüne yanlışlıkla iletken PAG yağı basılması veya kompresör sargı kaçağı.\n2) MG1 veya MG2 transaks stator sargılarında izolasyon bozulması (veya yanlış ATF yağı).\n3) HV Batarya içinde elektrolit (KOH) sızıntısı veya su girmesi.\n4) Araç altındaki turuncu HV kablo kılıfının sürtünerek şasiye temas etmesi.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Alt Kodu / INF Code Okuma): Tarama cihazıyla P0AA6'nın 3 haneli alt bilgi kodunu (INF Code) okuyun! Örn: Toyota'da INF 526 yalnızca genel bilgi verirken, ikinci alt kod arızayı doğrudan ikiye böler:\n  • INF 611: Kaçak HV Batarya paketi İÇİNDEDİR.\n  • INF 612: Kaçak çerçeve kablosu veya Batarya\n  • INF 613: Kaçak Transaks (MG1/MG2) veya İnvertör içindedir.\n  • INF 614: Kaçak HV AC Klima Kompresörü veya HV kablolarındadır.",
                    "ADIM 2 (HV Güç Kesme): 4 adımlı HV güç kesme prosedürünü uygulayın ve 0V doğrulayın.",
                    "ADIM 3 (Klima Kompresörü İzolasyon Testi): İnvertör üzerinden HV Klima Kompresörüne giden turuncu soketi ayırın. Megohmmetreyi 500V veya 1.000V DC test kademesine alın. Bir probu kompresör HV pinine, diğer probu temiz şasiye değdirip TEST tuşuna basın:\n  • Okunan değer > 1.0 MΩ (genellikle 2.2 – 22 MΩ) ise kompresör SAĞLAMDIR.\n  • Okunan değer < 1.0 MΩ (örn. 0.05 MΩ) ise arıza HV Klima Kompresöründedir!",
                    "ADIM 4 (MG1 ve MG2 Transaks Stator İzolasyon Testi): İnvertör içinden MG1 (U,V,W) ve MG2 (U,V,W) kablolarını ayırın. Megohmmetre (1.000V) ile her bir motor fazı ve transaks alüminyum gövdesi arasında ölçüm yapın. < 1.0 MΩ çıkan motorun statoru şasiye kaçak yapıyordur.",
                    "ADIM 5 (Çerçeve HV Kablosu ve İnvertör Testi): Her iki ucu ayrılmış olan turuncu alt gövde HV kablolarını ve invertör terminallerini şasiye karşı Megohmmetre ile ölçerek < 1.0 MΩ olan bileşeni kesin olarak belirleyin."
                },
                VerificationAndCalibration = "Arızalı parça değiştirildikten sonra DTC'leri silin, aracı READY yapın, klimayı çalıştırın ve tarama cihazında 'Short Wave Highest Value' (İzolasyon sensör voltajı > 4.0V olmalı) değerini doğrulayın.",
                CriticalTechTips = "Standart bir multimetre (DMM) sadece 1.5V–9V pil ile ohm ölçtüğü için P0AA6 izolasyon kaçağını ASLA bulamaz! Kaçak yalnızca 500V/1.000V altında ortaya çıkar; bu yüzden Megohmmetre kullanımı şarttır."
            });

            // 3. 18 ADIMLI İNVERTÖR DEĞİŞİMİ VE TERMAL GRES PROSEDÜRÜ
            repairs.Add(new RepairGuide
            {
                Id = "REP-03",
                Title = "3. 18 Adımlı İnvertör / IGBT Modülü Değişimi, Şablonlu Termal Gres ve Zorunlu Stator Kontrolü",
                SystemCategory = "İnvertör, Konvertör ve Tahrik Motorları",
                RiskLevel = "YÜKSEK GERİLİM + HASSAS ELEKTRONİK",
                RequiredPpeAndTools = "• Sınıf 0 HV Eldivenler, CAT III 1.000V DMM, Miliohm Metre ve Megohmmetre\n• Manyetik Parmaklı Eldiven ve Manyetik Parça Tepsisi\n• Özel Çelik Termal Gres Şablonu (Stencil), Metal Cetvel/Spatula ve Fabrika Termal Gresi\n• Devre Kartı (PCB) Koruyucu Plastik Kapak ve Tork Anahtarı",
                Symptoms = "P0A94, P0A78, P0A7A, P3004 arıza kodları; aracın yolda aniden gücü kesmesi, READY olmaması veya ana HV sigortasını attırması.",
                RootCauses = "İnvertör soğutma sıvısı pompasının bozulması nedeniyle IGBT'lerin aşırı ısınması, stator sargı kısa devresi veya ani yük darbeleri.",
                StepByStepProcedure = new[]
                {
                    "ÖN KURAL (Zorunlu Stator Testi!): Yeni invertörü veya IGBT modülünü takmadan önce MG1 ve MG2 stator sargılarını Miliohm metre (fazlar arası eşit mΩ) ve Megohmmetre (şasiye >1.0 MΩ, tipik 1.4 MΩ) ile test edin! Kısa devre olmuş bir motor, yeni invertörü saniyesinde yakar!",
                    "ADIM 1-4: 4 adımlı HV güç kesme prosedürünü uygulayın (Kontak OFF, anahtar 5m uzağa, 12V sök, 10 dk bekle, Servis Fişini çek, 0V doğrula).",
                    "ADIM 5-7: İnvertör soğutma sıvısını boşaltın. İnvertör üst kapağını sökün. Hassas elektronik devre kartının (PCB) üzerine vida veya pul düşüp kısa devre yapmasını önlemek için özel plastik koruyucu örtüyü kartın üzerine yerleştirin.",
                    "ADIM 8-10: Küçük cıvataları düşürmemek için 'manyetik parmaklı eldiven' ve 'manyetik tepsi' kullanarak iç bara bağlantılarını ve arızalı IGBT (IPM) modülünü sökün.",
                    "ADIM 11-12 (Eski Termal Gresin Temizlenmesi): İnvertörün su soğutmalı alüminyum tabanındaki eski, kurumuş ısı iletken gresi (thermal grease) metal olmayan plastik bir kazıyıcı ve tüy bırakmayan bezle tamamen temizleyin.",
                    "ADIM 13-15 (Çelik Şablon ile Yeni Termal Gres Uygulaması): Alüminyum soğutucu taban üzerine özel ÇELİK ŞABLONU (Stencil) yerleştirin. Yeni termal gresi şablonun üzerine sürün ve düz bir metal cetvel (straightedge) ile çekerek şablon kalınlığında tamamen eşit, pürüzsüz ve hava kabarcıksız bir tabaka oluşturun, ardından şablonu kaldırın.",
                    "ADIM 16-18: Yeni IGBT modülünü gresi bozmadan dik olarak oturtun. Montaj cıvatalarını fabrika sıkma sırasına göre iki aşamalı olarak torklayın. Kapakları kapatın (HVIL soketini unutmayın!), soğutma sıvısını doldurup elektrikli pompayla havasını alın."
                },
                VerificationAndCalibration = "İnvertör genleşme kabında sıvı akışını (türbülansı) gözle doğrulayın, DTC'leri silin ve yol testinde tarama cihazından IGBT / İnvertör sıcaklıklarını izleyin.",
                CriticalTechTips = "Termal gresi parmakla veya göz kararı sürmek hava boşlukları bırakır; boşluk kalan noktalarda IGBT ısısını suya aktaramaz ve birkaç gün içinde tekrar patlar!"
            });

            // 4. HV BATARYA İÇ DİRENÇ VE MODÜL DEĞİŞİMİ / DENGELEME
            repairs.Add(new RepairGuide
            {
                Id = "REP-04",
                Title = "4. P0A80 / P3006 / P3374 HV Batarya İç Direnç (ΔV/I) Testi, Bara Temizliği ve Modül Değişimi",
                SystemCategory = "HV Güvenlik ve Batarya Sistemi",
                RiskLevel = "KRİTİK YÜKSEK GERİLİM + ALKALİN (KOH) KİMYASAL TEHLİKE",
                RequiredPpeAndTools = "• Sınıf 0 HV Eldivenler, Yüz Siperliği, 1.000V İzoleli Lokma Takımı\n• CAT III DMM, Yük Test Cihazı (veya Bilinen Amperli Far Ampulü Yükü), Pens Ampermetre\n• Modül Dengeleyici Şarj Cihazı (Grid/Module Charger) ve Borik Asit / Sirke (KOH nötralizasyonu için)",
                Symptoms = "P0A80 (Replace Hybrid Battery Pack), P3006 (Blok voltaj farkı yüksek) veya Nissan P3374 (>100 mV hücre sapması). SOC göstergesinin bir anda %80'den %40'a düşüp hızla geri çıkması, batarya soğutma fanının sürekli tam devirde çalışması.",
                RootCauses = "1) Bir veya birkaç modülün iç direncinin (>40 mΩ) artması veya bir hücrenin (1.2V) kısa devre olup modülün 7.2V'tan 6.0V'a düşmesi.\n2) Bakır seri baralarda (bus bars) ve BMS voltaj algılama uçlarında yeşil potasyum karbonat korozyonu.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Tarama Cihazıyla Canlı Yük Analizi): Aracı sürerken (veya D viteste ayağınız frende tam gaz 'Stall Test' ve ardından rejenerasyon yaparken) Blok 1..14 voltajlarını kaydedin. Sağlam bloklar birbirinden en fazla 0.3V ayrılır. Hızlanmada voltajı en çok çöken ve rejenerasyonda voltajı en çok fırlayan blok arızalıdır! (Toyota normal iç direnç: 15 – 40 mΩ).",
                    "ADIM 2 (Batarya Sökümü ve KOH Nötralizasyonu): 4 adımlı HV güç kesme uygulayın, bataryayı araçtan indirin. Kapak açıldığında beyaz/mavimsi toz kristaller (KOH sızıntısı - pH 13.5 bazik) varsa üzerine Borik Asit veya Sirke sürerek nötralize edin.",
                    "ADIM 3 (Araç Dışı Modül İç Direnç Hesabı - R = ΔV / I): HV eldivenle seri bakır baraları sökün. Her modülün yüksüz açık devre voltajını (V_açık) ölçün (5.4V altındaki NiMH modül ölüdür!). Ardından modüle bilinen bir yük (örn. 9.6A) bağlayıp yük altındaki voltajı (V_yük) ölçün:\n  • Formül: İç Direnç (Ω) = (V_açık - V_yük) ÷ Akım (A)\n  • Örnek: (7.80V - 7.51V) ÷ 9.6A = 0.29V ÷ 9.6A = 0.0302 Ω = 30.2 mΩ.",
                    "ADIM 4 (Bakır Baraların ve Sensör Tellerinin Onarımı): Tüm bakır baraları sirke+tuz çözeltisinde bekletip oksidini tamamen temizleyin, zımparalayıp kurulayın. BMS voltaj algılama kablolarında kararma varsa kablo demetini değiştirin.",
                    "ADIM 5 (Modül Eşitleme / Dengeleme - Balancing): Yeni takılacak sağlam modülün voltajı, paketteki diğer tüm modüllerin ortalama voltajıyla (±0.05V içinde) mutlaka eşitlenmelidir! Tüm modülleri paralel bağlayarak veya özel dengeleme şarj cihazıyla eşitleyin, ardından modülleri sıkıştırma çerçevesine (clamping frame) torklayarak dizin (Sıkıştırma olmadan şarj edilirse modüller şişer!)."
                },
                VerificationAndCalibration = "Paketi toplayıp araca takın. Tarama cihazında tüm blok voltajlarının birbirine 0.1V–0.2V yakınlıkta olduğunu ve iç dirençlerin 15–40 mΩ arasında olduğunu doğrulayın; ayrıca batarya soğutma fanı filtresini temizleyin.",
                CriticalTechTips = "Prizmatik NiMH ve Pouch (Torba) Li-ion modüller dış metal baskı plakaları sökülüyken ASLA yüksek akımla şarj edilmemelidir; iç gaz basıncıyla balon gibi şişip kullanılmaz hale gelirler!"
            });

            // 5. TARAMA ALETSİZ BAKIM MODU VE KOMPRESYON / LEAK-DOWN TESTİ
            repairs.Add(new RepairGuide
            {
                Id = "REP-05",
                Title = "5. Hibrit Motoru Bakım/Denetim Moduna (Inspection Mode) Alma ve Kompresyon / Sızıntı Testi",
                SystemCategory = "Hibrit Motor (ICE) ve Bakım",
                RiskLevel = "ORTA (Hareketli Parçalar ve Ateşleme Sistemi)",
                RequiredPpeAndTools = "• Kompresyon Test Saati, Silindir Sızıntı (Leak-Down) Test Cihazı\n• Tarama Cihazı (250 RPM marş komutu için) ve 12V Akü Destek Cihazı",
                Symptoms = "Hibrit motorun rölantide durması nedeniyle emisyon/ateşleme testi yapılamaması; veya motorda tekleme (P0300-P0304), güç kaybı, aşırı yağ yakma ve P3190 / P3191 (ICE çalışmıyor / güç yok) kodları.",
                RootCauses = "Emme/egzoz valf kaçakları, aşınmış piston segmanları, yanık silindir kapak contası veya yakıt/ateşleme arızası.",
                StepByStepProcedure = new[]
                {
                    "BÖLÜM A - Tarama Cihazı Olmadan Bakım Moduna (Inspection Mode) Alma:\n" +
                    "  • TOYOTA / LEXUS (60 sn içinde): (1) Frene basmadan POWER tuşuna 2 kez bas (IG-ON). (2) Vites P'de gaza 2 kez tam bas. (3) Frene basıp N'ye al, gaza 2 kez tam bas. (4) Vitesi P'ye al, gaza 2 kez tam bas (Ekranda Maintenance Mode / HV ışığı yanıp söner). (5) Frene basıp POWER tuşuna bas (Motor sürekli ~1.000 RPM çalışır).\n" +
                    "  • FORD HEV: El freni çekili, P'de kontak ON -> 5 sn içinde gaza tam bas ve 10 sn tut -> Gazı bırak, 5 sn içinde D'ye al ve gaza tam basıp 10 sn tut -> Gazı bırak, P'ye al -> Marşa bas.\n" +
                    "  • HONDA HEV: Kontak 2 kez aç -> P'de gaza 2 kez bas -> N'de gaza 2 kez bas -> P'de gaza 2 kez bas -> Çalıştır.\n" +
                    "  • GM PHT/2-Mode: Motor kaputunu aç ve çalıştır.",
                    "BÖLÜM B - Pozitif Tork Doğrulaması: Motor çalışıyormuş gibi ses çıkarırken gerçekten ateşleme yapıp yapmadığını anlamak için tarama cihazında 'Engine Torque (ICE Torku)' PID değerine bakın: Değer POZİTİF ise motor çalışıyordur; NEGATİF veya sıfır ise sadece MG1 tarafından boşta döndürülüyordur!",
                    "BÖLÜM C - 250 RPM Kompresyon Testi: Tüm bujileri ve yakıt enjektör sigortasını sökün. Gaz kelebeğinin tam açık olduğundan emin olun. Tarama cihazının 'Engine Compression Test' fonksiyonu ile MG1'e motoru 250 RPM'de döndürme komutu verin.\n  • Prius Spesifikasyonu: Nominal 118 PSI | Minimum 90 PSI | Silindirler arası fark maks 14.5 PSI (Atkinson çevrimi nedeniyle normal motordan düşük çıkar!).",
                    "BÖLÜM D - Silindir Sızıntı (Leak-Down) Testi: İlgili silindiri Sıkıştırma Üst Ölü Noktasına (TDC) getirin ve buji deliğinden basınçlı hava verin:\n  • <%10 = Mükemmel | <%20 = Kabul Edilebilir | >%30 = Kesin Mekanik Arıza!\n  • Hava Sesi Nereden Geliyor?: Yağ çubuğu/kapağı = Segmanlar | Radyatör kabarcığı = Kapak contası | Gaz kelebeği = Emme valfi | Egzoz = Egzoz valfi."
                },
                VerificationAndCalibration = "Test sonrası bujileri torklayın (İndeksli bujilerde fabrika torkuna tam uyun ki elektrot açısı doğru yöne baksın!), DTC'leri silin ve kontağı kapatıp açarak Bakım Modundan çıkın.",
                CriticalTechTips = "Hibrit motorda tek bir silindirde bile ateşleme teklemesi (misfire) olursa eCVT planet dişlilerindeki burulma damperi şiddetli metalik takırtı sesi çıkarır; şanzımanı sökmeden önce mutlaka buji, bobin ve enjektörleri kontrol edin!"
            });

            // 6. CAN BUS ARIZA TEŞHİSİ
            repairs.Add(new RepairGuide
            {
                Id = "REP-06",
                Title = "6. CAN Bus İletişim Hattı Çökmesi (U0100 / U0293) 60 Ohm ve Osiloskop Teşhis Prosedürü",
                SystemCategory = "Elektrik ve Haberleşme Ağı",
                RiskLevel = "DÜŞÜK GERİLİM (12V / 5V Elektronik)",
                RequiredPpeAndTools = "• Dijital Multimetre (DMM)\n• 2 Kanallı Dijital Depolamalı Osiloskop (DSO)\n• OBD-II (SAE J1962) Breakout Box (Pin Ayırıcı Kutusu)",
                Symptoms = "Gösterge panelinde tüm uyarı ışıklarının yanması, hız/devir göstergesinin düşmesi, aracın READY olmaması, tarama cihazının bazı modüllerle iletişim kuramaması ve U0100 (ECM İletişim Kaybı), U0110 (MG ECU), U0293 (HV ECU) kodları.",
                RootCauses = "1) CAN-H veya CAN-L kablolarında kopukluk (açık devre) veya birbirine/şasiye/12V'a kısa devre.\n2) Uç modüllerdeki 120 Ω sonlandırma direncinin devre dışı kalması.\n3) Hattaki arızalı bir modülün (örn. su almış kör nokta radarı veya ABS modülü) tüm ağı kilitlemesi.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (DLC Besleme Kontrolü): OBD-II DLC soketinde Pin 16'da 12V akü voltajı (B+) ve Pin 4 ile Pin 5'te sağlam şasi (< 0.2 Ω) olduğunu doğrulayın (2010 Honda Insight vaka çalışmasını hatırlayın!).",
                    "ADIM 2 (60 Ohm Sonlandırma Direnci Testi): 12V yardımcı akünün negatif kutup başını SÖKÜN ve 2 dakika bekleyin. DMM Ohm kademesinde DLC Pin 6 (CAN-H) ve Pin 14 (CAN-L) arasındaki direnci ölçün:\n  • 60 Ohm (±2 Ω): Hat fiziksel olarak SAĞLAMDIR (120 Ω // 120 Ω paralel).\n  • 120 Ohm: Ana hat kablolarından biri kopuktur (açık devre) veya uçtaki 120 Ω dirençli ana modüllerden birinin soketi çıkmıştır!\n  • 0 Ohm: CAN-H ve CAN-L kabloları birbirine kısa devredir.",
                    "ADIM 3 (Şasiye ve Artıya Kısa Devre Testi): Pin 6 ile Pin 4 (Şasi) ve Pin 14 ile Pin 4 (Şasi) arasında direnç ölçün; değer kiloohm/megohm seviyesinde (veya OL) olmalıdır. Düşük direnç varsa hat şasiye sürtünmüştür.",
                    "ADIM 4 (DSO Dalga Formu Analizi): 12V aküyü bağlayın, kontağı ON yapın. DSO Kanal 1'i Pin 6 (CAN-H), Kanal 2'yi Pin 14 (CAN-L) ucuna bağlayın (Ayar: 2 ms/div veya 50 µs/div, 1 V/div, DC Kuplaj):\n  • Normal Sinyal: Dinlenme (Resesif) anında her iki hat 2.5V; veri akarken (Dominant) CAN-H 3.5V'a çıkar, CAN-L 1.5V'a iner (Kusursuz ayna görüntüsü ve CAN-H + CAN-L = 5.0V).\n  • Eğer sinyal bozuksa ağdaki modüllerin soketlerini tek tek çekerek sinyali bozan modülü yakalayın."
                },
                VerificationAndCalibration = "Onarım sonrası tüm modüllerdeki geçmiş U-kodlarını (Communication DTCs) silin ve kontak kapatıp açarak tekrar oluşmadığını doğrulayın.",
                CriticalTechTips = "12V akü bağlıyken DLC Pin 6 ve 14 arasında ASLA Ohm ölçümü yapmayın; hatta akan 2.5V–3.5V sinyal multimetreyi yanıltarak yanlış ohm değeri gösterir!"
            });

            // 7. FREN BALATA SERVİS MODU VE REJENERATİF FREN BAKIMI
            repairs.Add(new RepairGuide
            {
                Id = "REP-07",
                Title = "7. Elektrohidrolik Fren (eHB) 'Balata Servis Modu (Pad Service Mode)' ve Kaliper Bakımı",
                SystemCategory = "Şasi, Fren ve Direksiyon",
                RiskLevel = "YÜKSEK MEKANİK/HİDROLİK BASINÇ TEHLİKESİ (Parmak Ezilmesi Riski!)",
                RequiredPpeAndTools = "• Fabrika Seviyesi Tarama Cihazı\n• Fren Kaliper Piston İtme Aparatı, Hortum Kıstırıcı ve Atık Sıvı Şişesi\n• Yüksek Sıcaklık Silikon Kaliper Pim Gresi ve DOT 3 / DOT 4 Fren Hidroliği",
                Symptoms = "Fren balatası/disk değişimi ihtiyacı, Tuz Kuşağında (Salt Belt) kaliper pimlerinin paslanarak sıkışması veya Ford Escape / Toyota Prius araçlarda güvenli fren servisi.",
                RootCauses = "Rejeneratif frenleme nedeniyle mekanik frenlerin az ısınması sonucu nem/tuzun kaliper pimlerini kilitlemesi; eHB sisteminin kapı açıldığında kendi kendine yüksek basınçlı öz-test yapması.",
                StepByStepProcedure = new[]
                {
                    "KRİTİK GÜVENLİK UYARISI: Ford Escape Hybrid, Mercury Mariner ve Toyota/Lexus HSD araçlarda sürücü kapısı açıldığında, frene dokunulduğunda veya akıllı anahtar yaklaştığında eHB pompası çalışıp kaliperlere YÜKSEK BASINÇ basar! Sistem devre dışı bırakılmadan kaliper sökülürse piston fırlar!",
                    "ADIM 1 (Sistemi Balata Servis Moduna Alma):\n  • Yöntem A (Tarama Cihazı ile): Tarama cihazından ABS/VSC/eHB menüsüne girip 'Pad Service Mode / Electronically Controlled Brake Disable' fonksiyonunu aktif edin.\n  • Yöntem B (Tarama Cihazı Yoksa): Kontağı kapatın, akıllı anahtarı 5m uzağa koyun, 12V aküyü sökün, ABS hidrolik aktüatörünün siyah ana elektrik soketini (veya ABS Pompa Rölesi 1 ve 2'yi) çıkarın ve fren pedalına 30 kez basarak akümülatör basıncını boşaltın.",
                    "ADIM 2 (Kaliper Pistonunu Geri İtme Kuralı): Kaliper pistonunu geri iterken kirli hidroliğin hassas eHB selenoid valflerine geri gitmemesi için kaliper üzerindeki hava alma memesini (bleeder screw) bir hortum takarak hafifçe açın ve pistonu iterken fazla sıvıyı dışarı akıtıp memeyi kapatın!",
                    "ADIM 3 (Tuz Kuşağı Kaliper Pim Bakımı): Kaliper kızak pimlerini sökün, pas ve eski gresi temizleyin, lastik körükleri kontrol edin ve pimleri yüksek sıcaklık silikon fren gresiyle yağlayın.",
                    "ADIM 4 (Sistemi Normal Moda Döndürme ve Kalibrasyon): Parçaları monte ettikten sonra henüz röleleri/12V'u bağlamadan önce fren pedalına birkaç kez basarak balataları diske yaklaştırın. Ardından soketleri/12V'u bağlayın, tarama cihazıyla Servis Modundan çıkın ve gerekiyorsa 'Linear Valve Offset Calibration' yapın."
                },
                VerificationAndCalibration = "Fren hidrolik seviyesini MAX çizgisine tamamlayın, uyarı ışığı olmadığını ve pedal hissinin sağlam olduğunu doğrulayın.",
                CriticalTechTips = "eHB sistemli bir araçta kaliper pistonlarını geri iterken ABS rölesi takılıysa geri dönen sıvı basıncı iç basınç sensörlerini yanıltıp C1256 / C1391 arıza kodu yakar!"
            });

            // 8. SEVİYE 1 VE SEVİYE 2 ŞARJ OLMAMA VE EVSE TEŞHİSİ
            repairs.Add(new RepairGuide
            {
                Id = "REP-08",
                Title = "8. EV / PHEV Şarj Olmama (J1772 Proximity & Control Pilot ve EVSE Topraklama) Arıza Teşhisi",
                SystemCategory = "Şarj ve Altyapı (OBC / EVSE)",
                RiskLevel = "ORTA / YÜKSEK GERİLİM (120V/240V AC ve 400V DC)",
                RequiredPpeAndTools = "• Priz Topraklama Test Cihazı (Outlet Tester)\n• Dijital Multimetre (DMM) ve Osiloskop (DSO)\n• J1772 Test Adaptörü ve Termal Kamera",
                Symptoms = "Şarj kablosu takıldığında şarjın hiç başlamaması, EVSE üzerinde kırmızı 'Fault' ışığı yanması, şarjın yağmurlu havada yarıda kesilmesi veya garajda 'balık kokusu' duyulması.",
                RootCauses = "1) Ev prizinde topraklama hattının olmaması (Open Ground).\n2) J1772 fiş mandalındaki Proximity (Yakınlık) direncinin bozulması veya şarj portunda çatlak/nem.\n3) Araç ekranında Gece Tarifesi (TOU / Zamanlayıcı) ayarının açık unutulması.\n4) Araç İçi Şarj Cihazı (OBC) arızası veya 12V yardımcı akünün zayıf olması.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Zamanlayıcı ve 12V Akü Kontrolü): İlk olarak araç multimedya ekranında 'Gecikmeli Şarj / Gece Tarifesi (TOU - 23:00)' ayarının seçili olup olmadığını ve 12V yardımcı akünün >12.4V olduğunu kontrol edin (12V akü boşsa OBC uyanamaz!).",
                    "ADIM 2 (Priz Topraklama ve 'Balık Kokusu' Kontrolü): Müşterinin prizini test cihazıyla ölçün. Topraklama yoksa EVSE güvenlik nedeniyle asla şarj başlatmaz! Eğer priz çevresinde 'balık kokusu (fishy smell)' veya kararma varsa priz aşırı ısınıp erimektedir; derhal NEMA 14-50 endüstriyel prizle değiştirin ve NEC %125 kesici kuralını (40A EVSE -> 50A kesici) uygulayın.",
                    "ADIM 3 (J1772 Proximity Pilot - PP Direnç Testi): Şarj tabancası fişte DEĞİLKEN DMM Ohm kademesinde J1772 tabancasının Proximity (PP) pini ile Toprak (PE) pini arasındaki direnci ölçün:\n  • Mandal düğmesi serbestken: ~150 Ω olmalı.\n  • Mandal düğmesine basılı tutarken: ~480 Ω olmalı.\n  Değerler yanlışsa şarj tabancası mandal anahtarı bozuktur veya araç portunda çatlak/su vardır.",
                    "ADIM 4 (Control Pilot - CP 1 kHz PWM El Sıkışma Testi): DSO ile Control Pilot pinini izleyin:\n  • Fiş takılı değilken: +12V DC\n  • Fiş araca takıldığında (Araç algılandı): +9V (1 kHz PWM kare dalga)\n  • Araç OBC'si şarja hazır olduğunda: +6V (1 kHz PWM) -> Bu anda EVSE kontaktörü 'KLİK' diye kapanır ve 240V AC gücü verir.\n  (Not: PWM görev döngüsü maksimum akımı belirler; örn. %50 Duty Cycle = 30 Amper).",
                    "ADIM 5 (OBC vs DCFC Ayırımı): Araç Seviye 3 (DC Hızlı Şarj) istasyonunda şarj oluyor ama Seviye 1 ve 2'de şarj olmuyorsa arıza kesinlikle Araç İçi Şarj Cihazındadır (OBC)!"
                },
                VerificationAndCalibration = "Onarım sonrası aracı Seviye 2 istasyona bağlayıp tarama cihazında AC Giriş Voltajı (~240V), AC Akımı ve HV Batarya Şarj Gücü (kW) değerlerini doğrulayın.",
                CriticalTechTips = "Taşınabilir benzinli jeneratörle acil durumda EV şarj edilirken jeneratörün nötr ve toprak hattı yüzer (floating) olduğu için EVSE hata verir; jeneratör prizine 'Nötr-Toprak Köprüleme Fişi (Neutral-Ground Bonding Plug)' takılmalıdır."
            });

            // 9. VVT / OCV SOLENOİDİ ARIZA ÇÖZÜM PROSEDÜRÜ
            repairs.Add(new RepairGuide
            {
                Id = "REP-09",
                Title = "9. Hibrit Motor VVT Kam Fazlayıcı ve OCV Solenoidi (%0/%50/%100 PWM) Arıza Çözümü",
                SystemCategory = "Hibrit Motor (ICE) ve Bakım",
                RiskLevel = "DÜŞÜK / ORTA (Mekanik ve Yağ Basıncı)",
                RequiredPpeAndTools = "• Fabrika Tarama Cihazı, Dijital Multimetre (DMM) ve Osiloskop (DSO)\n• SAE 0W-16 / 0W-20 Sentetik Motor Yağı ve Fren Balata Temizleyici Sprey",
                Symptoms = "P000A, P000B (Yavaş tepki), P0011, P0012, P0014, P0017, Honda P1021 kodları; motorun sarsıntılı çalışması, stop ederken vuruntu yapması ve yakıt tüketiminin artması.",
                RootCauses = "Düşük yağ seviyesi, kalın/kirli motor yağı, OCV tel filtre süzgecinin kurumla tıkanması veya kam fazlayıcı kilitleme piminin sıkışması.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Yağ Seviyesi ve Kalitesi Kontrolü): VVT sistemi doğrudan motor yağı basıncıyla çalışır! İlk olarak yağ seviyesini ve viskozitesini (0W-16 / 0W-20) kontrol edin (Honda Civic Hybrid'de yeni yağ filtresi takılırken önceden yağla doldurulmaması P1021 yakar).",
                    "ADIM 2 (Sabit Hız %50 PWM Tutma Testi): Yol testinde sabit hızda giderken tarama cihazında VVT OCV Duty Cycle (%) komutuna bakın: Normalde ~%50 (Tutma / Hold - sıfır yağ akışı) olmalıdır. Eğer PCM sürekli %20 veya %80 komut veriyor ama gerçek kam açısı hedefi yakalayamıyorsa mekanik sıkışma veya yağ tıkanıklığı vardır.",
                    "ADIM 3 (OCV Süzgeci ve Solenoid Testi): OCV solenoidini ve yanındaki küçük tel filtre süzgecini (mesh screen) sökün. Süzgeçteki tortuları temizleyin. OCV bobin direncini ölçün (20°C'de ~6.9 – 7.9 Ω). 12V uygulandığında makaranın takılmadan şak diye hareket ettiğini ve yayla geri döndüğünü doğrulayın.",
                    "ADIM 4 (Tarama Cihazı Aktif Testi): Motor Bakım Modunda çalışırken tarama cihazıyla OCV görev döngüsünü değiştirin; kam açısı değişiyor ve motor rölantisi bozuluyorsa fazlayıcı sağlamdır."
                },
                VerificationAndCalibration = "Motor yağı/filtresi değişimi ve OCV temizliği sonrası DTC'leri silin, soğuk ve sıcak çalıştırmada P0011/P0012 kodunun dönmediğini doğrulayın.",
                CriticalTechTips = "Fazlayıcı dişlisini sökmeden önce mutlaka OCV filtre süzgecini kontrol edin; VVT arızalarının %80'i tıkalı süzgeç ve gecikmiş yağ bakımından kaynaklanır!"
            });

            // 10. EPS DİREKSİYON SAS VE TORK KALİBRASYONU
            repairs.Add(new RepairGuide
            {
                Id = "REP-10",
                Title = "10. EPS Elektrikli Direksiyon Açısı (SAS) ve Tork Sensörü Sıfır Noktası Kalibrasyonu",
                SystemCategory = "Şasi, Fren ve Direksiyon",
                RiskLevel = "ORTA (Sürüş Güvenliği ve Şerit Takip Etkisi)",
                RequiredPpeAndTools = "• 4 Tekerlek Lazer Rot Ayar Cihazı\n• Fabrika Seviyesi Tarama Cihazı ve Direksiyon Terazi Aparatı",
                Symptoms = "Rot ayarı yapıldığı halde aracın sağa/sola çekmesi, sağa ve sola dönüşlerde direksiyon sertliğinin farklı olması, PS / VSC / LKA uyarı lambalarının yanması ve C1511–C1515, C1524 kodları.",
                RootCauses = "Rot ayarı, rot başı/kremayer değişimi veya 12V akü değişimi sonrasında SAS (Direksiyon Açısı Sensörü) ve Tork Sensörü sıfır noktasının tanıtılmaması.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Mekanik Hizalama): Aracı düz zemine alın, 4 lastik basıncını eşitleyin ve 4 tekerlek rot ayarını (özellikle arka İtme Açısı / Thrust Angle = 0.00°) tam fabrika değerine getirin.",
                    "ADIM 2 (Eller Serbest Nötr Konum): Ön tekerlekleri tam düz ileri konuma getirin. Kalibrasyon sırasında direksiyon simidine KESİNLİKLE DOKUNMAYIN (Burulma çubuğunda 0 Nm tork olmalı; Kanal 1 = 2.5V, Kanal 2 = 2.5V).",
                    "ADIM 3 (Torque Sensor & SAS Zero-Point Calibration): Tarama cihazıyla EPS / EMPS modülüne bağlanın. Önce 'Torque Sensor Zero Point Calibration', ardından ABS/VSC menüsünden 'Steering Angle Sensor (SAS) Zero Point Calibration' ve 'Pull-Drift Memory Reset' işlemlerini çalıştırın.",
                    "ADIM 4 (42V R-EPS Kontrolü): Toyota Highlander / Lexus RX400h gibi 42V (sarı kablolu) kremayer tipi EPS kullanan araçlarda C1554 kodu varsa 42V DC-DC besleme rölesini ve sigortasını kontrol edin."
                },
                VerificationAndCalibration = "Düz yolda elleri hafifçe gevşeterek aracın sapmadan düz gittiğini ve viraj sonrası direksiyonun merkeze (Active Return) pürüzsüz döndüğünü doğrulayın.",
                CriticalTechTips = "Kalibrasyon yapılırken teknisyen elini direksiyonun üzerinde tutarsa tork sensörü o el ağırlığını '0 noktası' olarak kaydeder ve araç sürüşte kendi kendine yana çeker!"
            });

            // 11. HV KLİMA KOMPRESÖRÜ VE POE YAĞI SERVİSİ
            repairs.Add(new RepairGuide
            {
                Id = "REP-11",
                Title = "11. HV Elektrikli Klima Kompresörü (ESCC) Değişimi ve POE Yağı (ND-OIL 11) Yalıtım Prosedürü",
                SystemCategory = "İklimlendirme (HVAC) ve Batarya Soğutma",
                RiskLevel = "YÜKSEK GERİLİM (200V-400V AC/DC) + P0AA6 İZOLASYON RİSKİ",
                RequiredPpeAndTools = "• Sınıf 0 HV Eldivenler, CAT III DMM ve 1.000V Megohmmetre\n• POE Yağına Özel (PAG Bulaşmamış!) SAE J2788 / J2843 Klima Servis İstasyonu\n• Yalıtkan POE Kompresör Yağı (Toyota ND-OIL 11 / Honda SE-10Y)",
                Symptoms = "Klimanın soğutmaması, P0AA6 (İzolasyon Kaybı) nedeniyle aracın READY olmaması veya B1479 / HV kompresör invertör hatası.",
                RootCauses = "Geleneksel PAG yağı bulaşmış klima makinesi bağlanması sonucu sargı yalıtımının çökmesi veya kompresör dahili invertör arızası.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Megohmmetre ile İzolasyon Doğrulaması): 4 adımlı HV güç kesme uygulayın. Kompresörün turuncu HV soketini çıkarın. 500V/1.000V Megohmmetre ile kompresör HV pinleri ve gövdesi arasında ölçüm yapın (< 1.0 MΩ ise kompresör yalıtımı çökmüştür).",
                    "ADIM 2 (Hortum ve Yağ Temizliği Kuralı): Klima gazını geri çekerken ve basarken kullanılan makinenin hortumlarında KESİNLİKLE geleneksel PAG yağı kalıntısı olmamalıdır! (%1'den az PAG yağı bile elektriği iletir ve yeni kompresörü anında bozar). Yalnızca 'Internal Hose Flushing (Hortum Yıkama)' özelliği olan veya EV/HEV için ayrılmış POE hortum setini kullanın.",
                    "ADIM 3 (Kompresör Değişimi ve POE Yağ Ekleme): Eski kompresörden çıkan yağ miktarını ölçün ve yeni kompresöre YALNIZCA üreticinin belirttiği dielektrik POE yağını (ND-OIL 11 / SE-10Y) ekleyin (Ağzı açık bekletmeyin, nemi hızla çeker!).",
                    "ADIM 4 (Vakum ve Şarj): Sistemi en az 30–45 dakika derin vakuma alın, sızıntı testi yapın ve gramaj etiketine göre R-134a veya R-1234yf gazı basın."
                },
                VerificationAndCalibration = "Turuncu HV soketi ve HVIL kilidini takın, 12V aküyü bağlayın, klimayı MAX AC'ye alıp tarama cihazından kompresör hedef/gerçek devrini (RPM) ve izolasyon durumunu kontrol edin.",
                CriticalTechTips = "Kaçak tespiti için sisteme genel amaçlı UV fosforlu boya basmayın; yalnızca SAE onaylı POE uyumlu özel hibrit boyası kullanın!"
            });

            // 12. ADAS STATİK VE DİNAMİK KALİBRASYON PROSEDÜRÜ
            repairs.Add(new RepairGuide
            {
                Id = "REP-12",
                Title = "12. Ön Cam / Tampon / Rot Sonrası ADAS Radar ve Kamera (Statik & Dinamik) Kalibrasyonu",
                SystemCategory = "Otonom ve ADAS Sistemleri",
                RiskLevel = "YÜKSEK SÜRÜŞ GÜVENLİĞİ (AEB / ACC / LKA)",
                RequiredPpeAndTools = "• Fabrika Seviyesi Tarama Cihazı\n• ADAS Lazer Hizalama Çerçevesi, Kamera Hedef Panoları (Targets) ve Radar Köşe Reflektörü\n• Şerit Metre, Şakul (Plumb Bob) ve Lastik Basınç Saati",
                Symptoms = "Ön cam değişimi, tampon sökümü veya rot ayarı sonrası 'Pre-Collision / Lane Keep Assist Unavailable' uyarısı ve C1A10, C1A11 kodları.",
                RootCauses = "Kamera veya 77 GHz milimetre dalga radarının optik/elektronik merkez ekseninin aracın geometrik İtme Ekseniyle (Thrust Line) uyuşmaması.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Ön Hazırlık - Çok Kritik!): (a) 4 lastik basıncını kapı etiketine göre ayarlayın. (b) Bagajdaki tüm yükleri boşaltın ve yakıt deposunun dolu olduğundan emin olun (Sürüş yüksekliği açıyı değiştirir!). (c) 4 tekerlek rot ayarının ve İtme Açısının (Thrust Angle = 0.0°) tam olduğunu doğrulayın.",
                    "ADIM 2 (Statik Kalibrasyon - Atölye İçi): Aracı düz ve iyi aydınlatılmış kalibrasyon alanına çekin. Ön ve arka amblem merkezlerinden zemine şakul sarkıtarak aracın merkez hattını bulun. Lazerli ADAS pano sehpasını üreticinin belirttiği tam mesafeye (örn. tampondan 3.000 mm ileriye) ve yüksekliğe yerleştirin. Tarama cihazından 'Camera / Radar Static Aiming' işlemini başlatın.",
                    "ADIM 3 (Dinamik Kalibrasyon - Yol Testi): Tarama cihazını 'Dynamic Calibration' moduna alın. Şerit çizgileri net olan düz bir yolda üreticinin belirttiği hız aralığında (örn. 35 – 65 MPH) öndeki araçla güvenli mesafeyi koruyarak ekranda '%100 Tamamlandı' yazana kadar sürün."
                },
                VerificationAndCalibration = "Kalibrasyon sonrası tüm ADAS modüllerini tarayın, DTC olmadığını doğrulayın ve kalibrasyon sertifika çıktısını iş emrine ekleyin.",
                CriticalTechTips = "Ön ızgaradaki radar ambleminin arkasında böcek/çamur kalıntısı varsa veya amblem yan sanayi metalik boyalı amblemle değiştirilmişse 77 GHz radar kalibrasyonu asla tamamlanmaz!"
            });

            // 13. BATARYA PAKETİ 2.0 kPa HAVA SIZDIRMAZLIK TESTİ (2025 Kitabı Bölüm 4)
            repairs.Add(new RepairGuide
            {
                Id = "REP-13",
                Title = "13. Batarya Paketi 2.0 kPa (0.0204 kg/cm²) Hava Sızdırmazlık (Leakage) Test Prosedürü",
                SystemCategory = "Yüksek Gerilim (HV) Batarya Sistemi",
                RiskLevel = "KRİTİK SU GİRİŞİ VE İZOLASYON (IP67/IP69K) GÜVENLİĞİ",
                RequiredPpeAndTools = "• Sınıf 0 HV Eldivenler ve Tork Anahtarı\n• Özel Batarya Sızdırmazlık Test Adaptörü, Manometre ve El Pompası (0 – 5 kPa hassas göstergeli)\n• Geniş Vinil İzolasyon Bandı ve Sabunlu Köpük Spreyi",
                Symptoms = "Batarya üst kapağı, BDU, hücre modülü veya BMS değişimi sonrası paketin su/toz sızdırmazlığının doğrulanması zorunluluğu (İhmal edilirse yağmurlu havada veya su birikintisinde P0AA6 oluşur!).",
                RootCauses = "Batarya kapağı kauçuk contasının (gasket) ezilmesi, cıvataların yanlış tork sırasıyla sıkılması veya PTC/havalandırma açıklıklarının sızdırması.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Kapak Montajı ve Ön Hazırlık): Batarya üst kapağını yeni sızdırmazlık contasıyla kapatıp tüm çevre cıvatalarını merkezden dışa doğru fabrika torkuyla sıkın. Servis soketi (Service Plug) yuvasının açık olduğundan emin olun.",
                    "ADIM 2 (Açıklıkların Vinil Bantla Kapatılması): Batarya gövdesi üzerindeki PTC ısıtıcı kablo soketini ve basınç dengeleme/havalandırma deliğini (vent hole) TEK PARÇA ve KIRIŞIKSIZ (wrinkle-free) vinil bant yapıştırarak hava kaçırmayacak şekilde tamamen kapatın.",
                    "ADIM 3 (Adaptör Bağlantısı ve 2.0 kPa Hava Basılması): Servis soketi açıklığına özel sızdırmazlık test adaptörünü ve hassas manometreli el pompasını takın. El pompasıyla batarya içine yavaşça MAKSİMUM 2.0 kPa (0.0204 kg/cm² ≈ 20 mbar / 0.29 PSI) hava basın!",
                    "ADIM 4 (60 Saniye Basınç Tutma Testi): Pompa valfini kapatın ve kronometre ile tam 1 DAKİKA (60 saniye) bekleyin. Manometre ibresi 2.0 kPa'da sabit kalmalı, hiçbir basınç düşüşü olmamalıdır. Basınç düşüyorsa kapak birleşim hattına sabunlu su sıkarak kaçak noktasını bulun.",
                    "ADIM 5 (Bantların Sökülmesi - Çok Kritik!): Test başarıyla bittikten sonra adaptörü çıkarın, PTC soketi ve havalandırma deliği üzerindeki vinil bantları MUTLAKA SÖKÜN ve servis fişini takın."
                },
                VerificationAndCalibration = "Manometrede 60 saniye boyunca 2.0 kPa (0.0204 kg/cm²) basıncın hiç düşmediğini doğrulayın ve havalandırma deliğindeki vinil bandın söküldüğünü çift kontrol edin.",
                CriticalTechTips = "ASLA atölye basınçlı hava tabancası bağlamayın ve 2.0 kPa basıncı geçmeyin! Ayrıca test sonrası havalandırma (vent) bandını sökmeyi unutursanız rakım/sıcaklık değişiminde batarya kasası şişer!"
            });

            // 14. ECE-R100 EŞPOTANSİYEL BAĞLAMA (< 0.1 OHM) TEST PROSEDÜRÜ
            repairs.Add(new RepairGuide
            {
                Id = "REP-14",
                Title = "14. ECE-R100 Eşpotansiyel Bağlama (< 0.1 Ω / 100 mΩ) 4 Telli Kelvin Miliohmmetre Testi",
                SystemCategory = "Yüksek Gerilim (HV) Güvenlik ve Batarya Sistemi",
                RiskLevel = "ZORUNLU ECE-R100 DOKUNMA GERİLİMİ KORUMASI",
                RequiredPpeAndTools = "• 4 Telli (Kelvin Problu) Hassas Miliohmmetre (En az 5V test gerilimi ve ≥ 200 mA test akımı verebilen)\n• Tel Fırça / Zımpara, Kontak Spreyi ve Tork Anahtarı",
                Symptoms = "İnvertör, çekiş motoru, HV kompresör veya batarya kasası sökülüp takıldıktan sonra zorunlu güvenlik doğrulaması; veya kötü şasi bağlantısı kaynaklı EMI parazitleri (P0A3F / U0100).",
                RootCauses = "Şasi topraklama cıvatası altındaki korozyon, boya kalıntısı, gevşek pabuç veya kopuk bakır örgü şerit nedeniyle direncin 0.1 Ω (100 mΩ) üzerine çıkması.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Güç Kesme ve Cihaz Hazırlığı): 4 adımlı HV güç kesme prosedürünü uygulayın. Standart 2 telli multimetre KULLANMAYIN (kablo direnci nedeniyle yanlış ölçer). 4 telli Kelvin miliohmmetreyi açın (ECE-R100 standardı: 5V ve minimum 0.2A / 200 mA test akımı).",
                    "ADIM 2 (Referans Şasi Noktası Seçimi): Miliohmmetrenin birinci Kelvin kıskacını araç ana şasisinin boyasız, temiz bir metal noktasına bağlayın.",
                    "ADIM 3 (HV Bileşen Gövdelerinin Ölçümü): İkinci Kelvin probunu sırasıyla İnvertör metal gövdesine, Çekiş Motoru (MG1/MG2) gövdesine, HV Klima Kompresörü gövdesine, OBC gövdesine ve HV Batarya metal kasasına dokundurun.",
                    "ADIM 4 (Değerlendirme ve Yüzey Temizliği): Ölçülen her bir eşpotansiyel bağlama direnci KESİNLİKLE < 0.1 Ω (< 100 mΩ; ideal olarak 10–45 mΩ) olmalıdır! 0.1 Ω veya üzerinde çıkan noktalarda cıvatayı sökün, temas yüzeyini boya/oksitten arındırıp torklayın."
                },
                VerificationAndCalibration = "Tüm HV metal muhafazaları ile araç şasisi arasındaki direncin < 0.1 Ω (100 mΩ) olduğunu iş emri güvenlik formuna miliohm cinsinden kaydedin.",
                CriticalTechTips = "Eşpotansiyel Bağlama Testi (< 0.1 Ω, Gövde ↔ Şasi arası, Miliohmmetre ile) ile İzolasyon Testini (≥ 10 MΩ, Turuncu HV Kablo ↔ Şasi arası, 500V/1000V Megohmmetre ile) asla birbirine karıştırmayın!"
            });

            // 15. P0A2F ÇEKİŞ MOTORU AŞIRI ISINMA VE STATOR MİLİOHM TESTİ
            repairs.Add(new RepairGuide
            {
                Id = "REP-15",
                Title = "15. P0A2F Çekiş Motoru Aşırı Isınma, NTC (Pin 44-45) ve Stator Sargı Miliohm (14.1–17.9 mΩ) Prosedürü",
                SystemCategory = "İnvertör, Konvertör ve Tahrik Motorları",
                RiskLevel = "YÜKSEK GERİLİM + MOTOR YANMA RİSKİ",
                RequiredPpeAndTools = "• Sınıf 0 HV Eldivenler, CAT III 1000V DMM\n• 500V DC Megohmmetre (İzolasyon Test Cihazı)\n• 4 Telli Kelvin Miliohmmetre ve Kızılötesi Termometre",
                Symptoms = "Yokuş çıkarken veya ardışık hızlanmalarda gücün sınırlandırılması (Kaplumbağa modu) ve P0A2F (Drive Motor 'A' Over Temperature — Sıcaklığın ≥ 2 saniye boyunca limiti aşması) kodu.",
                RootCauses = "Soğutma sıvısı akış düşüklüğü, Motor Sıcaklık Sensörü (NTC Pin 44-45) sapması veya stator faz sargılarında kısmi iç kısa devre (< 14.1 mΩ).",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (8 Saat Soğuma Kuralı ve Güvenlik): Doğru stator direnci ölçümü için aracı işlem öncesi en az 8 SAAT oda sıcaklığında (~20°C) soğumaya bırakın. Ardından 4 adımlı HV güç kesme ve 0V doğrulamasını yapın.",
                    "ADIM 2 (Motor NTC Sıcaklık Sensörü Testi - Pin 44 ve 45): Motor sensör konnektörünü ayırın. DMM ile Pin 44 ve Pin 45 arasındaki NTC termistör direncini ölçün ve ortam sıcaklığı tablosuyla karşılaştırın (NTC sıcaklıkla ters orantılıdır: sıcaklık arttıkça direnç düşer). Kablo demetinde kısa/açık devre olmadığını doğrulayın.",
                    "ADIM 3 (Stator 500V DC İzolasyon Testi - 30 Saniye): 3 fazlı motor güç kablosunu invertörden ayırın. Megohmmetre ile 500V DC test voltajını her bir faz ucu (U, V, W) ile motor metal gövdesi arasına 30 SANİYE boyunca uygulayın; izolasyon direnci ≥ 10 MΩ olmalıdır!",
                    "ADIM 4 (Stator Faz-Faz Miliohm Testi - 14.1 ile 17.9 mΩ): 4 telli Kelvin miliohmmetre ile 20°C'de Faz 1–Faz 2, Faz 2–Faz 3 ve Faz 1–Faz 3 arasındaki sargı dirençlerini ölçün. Normal değer: 14.1 mΩ – 17.9 mΩ aralığında ve üç faz birbirine eşit olmalıdır! (Örn: Fazlardan biri 10.0 mΩ çıkarsa sargı içinde kısa devre vardır, çekiş motoru değiştirilmelidir)."
                },
                VerificationAndCalibration = "Onarım sonrası doğrulama sürüşü (Kitap Prosedürü): Aracı 20 dakika normal sürün, ardından güvenli yolda 10 kez 0'dan 60 km/s hıza tam gaz ivmelenme yapıp P0A2F kodunun geri gelmediğini doğrulayın.",
                CriticalTechTips = "Motor sıcakken bakırın direnci artacağı için miliohm testi yanıltıcı olur; kesin karar için 20°C referans sıcaklığı şarttır!"
            });

            // 16. P0A3F RESOLVER F13-F14 PİN EŞLEŞTİRME VE SARGI DİRENCİ PROSEDÜRÜ
            repairs.Add(new RepairGuide
            {
                Id = "REP-16",
                Title = "16. P0A3F Çözücü (Resolver) F13-F14 Kablo Demeti ve Bobin Direnci (20–35 Ω / 8–15 Ω) Teşhisi",
                SystemCategory = "İnvertör, Konvertör ve Tahrik Motorları",
                RiskLevel = "ORTA (Hareketsizlik / Titreme Arızası)",
                RequiredPpeAndTools = "• CAT III Dijital Multimetre (DMM) ve İnce Uçlu Arka Problar (Back-probes)\n• 2 Kanallı Osiloskop (DSO - 2 ms/div, 500 mV/div)\n• UDS Tarama Cihazı (SID 0x31 Resolver Kalibrasyonu için)",
                Symptoms = "Araç READY olduğu halde D veya R vitesinde titreyip hareket etmemesi, hız göstergesi dalgalanması ve P0A3F (Drive Motor 'A' Position Sensor Circuit) arıza kodu.",
                RootCauses = "İnvertör (F13) ile Çekiş Motoru (F14) arasındaki 6 telli resolver kablo demetinde kopukluk/şasiye kaçak veya resolver Uyarma/Sinüs/Kosinüs sargılarında arıza.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (İnvertör F13 ↔ Motor F14 Pin Eşleştirme ve Süreklilik Testi): Kontak OFF iken İnvertör üzerindeki F13 soketini ve Motor üzerindeki F14 soketini ayırın. DMM ile şu 6 hattın uçtan uca direncini ölçün (Her biri ≤ 1.0 Ω olmalıdır):\n  • F13 Pin 17 ↔ F14 Pin 6\n  • F13 Pin 18 ↔ F14 Pin 7\n  • F13 Pin 19 ↔ F14 Pin 5\n  • F13 Pin 20 ↔ F14 Pin 1\n  • F13 Pin 21 ↔ F14 Pin 8\n  • F13 Pin 27 ↔ F14 Pin 2",
                    "ADIM 2 (Kablo Demeti Şasi Yalıtım Kontrolü): F13 ve F14 ayrıkken yukarıdaki 6 pinin her biri ile araç şasisi arasında DMM ile direnç ölçün; tamamı ≥ 100 kΩ (veya OL) olmalıdır.",
                    "ADIM 3 (Motor F14 Soketinde Resolver Bobin Dirençleri - 20°C): Doğrudan motor üzerindeki F14 resolver soketi pinleri arasında bobin dirençlerini ölçün:\n  • Pin 1 ile Pin 8 arası (Algılama Bobini 1): 20 Ω – 35 Ω\n  • Pin 2 ile Pin 5 arası (Uyarma / Excitation Bobini): 8 Ω – 15 Ω\n  • Pin 6 ile Pin 7 arası (Algılama Bobini 2): 20 Ω – 35 Ω\n  • Her bir pin ile motor gövdesi arası: ≥ 100 kΩ",
                    "ADIM 4 (Onarım ve Sıfır Noktası Kalibrasyonu): Değerler sınır dışındaysa resolver sensörünü/motoru, kablo kopuksa F13-F14 demetini onarın. Ardından UDS SID 0x31 (RoutineControl) ile 'Resolver Offset Calibration' işlemini gerçekleştirin."
                },
                VerificationAndCalibration = "DSO (2 ms/div, 500 mV/div) ile Sinüs ve Kosinüs bobin dalgalarının 90° faz farkıyla temiz çıktığını ve canlı PID'de motor devrinin pürüzsüz okunduğunu doğrulayın.",
                CriticalTechTips = "Resolver düşük voltajlı (5V AC modüleli) hassas bir sensördür; F13 veya F14 soketine KESİNLİKLE 500V/1000V Megohmmetre bağlamayın, sargıları yakarsınız!"
            });

            // 17. P3302 VE P3061 BATARYA MODÜLÜ / BMS TEŞHİS PROSEDÜRÜ
            repairs.Add(new RepairGuide
            {
                Id = "REP-17",
                Title = "17. P3302 (1 No'lu Hücre Modülü Aşırı Gerilim 5.0–8.5V) ve P3061 (BMS Açık Devre) Prosedürü",
                SystemCategory = "Yüksek Gerilim (HV) Batarya Sistemi",
                RiskLevel = "YÜKSEK GERİLİM (200V-400V DC) + TERMAL KAÇIŞ RİSKİ",
                RequiredPpeAndTools = "• Sınıf 0 HV Eldivenler, Yüz Siperi ve CAT III 1000V DMM\n• Yalıtımlı Lokma Takımı ve 2.0 kPa Hava Sızdırmazlık Test Ekipmanı",
                Symptoms = "Şarjın aniden kesilmesi, aracın READY olmaması, soğutma fanının tam hızda çalışması ve BMS'de P3302 veya P3061 arıza kodlarının kaydı.",
                RootCauses = "P3302: 1 No'lu hücre modülü aşırı şarj/voltaj hatası veya BMS algılama hattı (Pin A - Bara B) kopukluğu. P3061: BMS iç algılama devresinde kalıcı açık devre.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (UDS Canlı Veri ve Freeze Frame Analizi): Tarama cihazıyla (UDS SID 0x19 / 0x22) P3302 veya P3061 kodunun Freeze Frame verisini ve tüm hücre modüllerinin voltajlarını okuyun.",
                    "ADIM 2 (P3302 İçin BMS Pin A ↔ Bara B ve Modül Voltajı Testi): 4 adımlı HV güç kesme uygulayıp batarya üst kapağını açın. (a) BMS konnektörü Pin A ile 1 No'lu modül Barası B arasındaki algılama kablosunda süreklilik (≤ 1.0 Ω) ölçün. (b) 1 No'lu hücre modülünün kendi kutupları arasındaki gerilimi ölçün; normal modül voltajı 5.0V – 8.5V aralığında olmalıdır! Voltaj > 8.5V veya < 5.0V ise hücre modülünü değiştirin.",
                    "ADIM 3 (P3061 İçin BMS Değişimi ve Soket Güvenlik Uyarısı): Kablo demeti ve modül voltajları sağlam olduğu halde P3061 (Batarya Hücre Gerilimi Algılama Arızası) devam ediyorsa BMS ünitesi içinde açık devre oluşmuştur; BMS'yi değiştirin. (⚠️ KRİTİK UYARI: BMS montajı sırasında yüksek gerilim algılama soketini ASLA düşük gerilim (12V/CAN) BMS portuna takmaya çalışmayın; BMS anında yanar!).",
                    "ADIM 4 (Kapak Kapatma ve 2.0 kPa Sızdırmazlık Testi): Batarya kapağını kapatın ve REP-13 prosedürüne göre 2.0 kPa (0.0204 kg/cm²) 60 saniye hava sızdırmazlık testini uygulayın."
                },
                VerificationAndCalibration = "UDS SID 0x14 ile DTC'leri silin, aracı şarj ve yol testine çıkararak tüm modül voltajlarının eşit hareket ettiğini doğrulayın.",
                CriticalTechTips = "Arızalı çıkan lityum modülü ADR Sınıf 9 (UN 3480) kurallarına göre izole edin ve havayolu taşımacılığında SoC ≤ %30 kuralına uyun."
            });

            // 18. KAZA KURTARMA KARTI, FLATBED ÇEKİCİ VE YANGIN / SUYA BATMA PROSEDÜRÜ
            repairs.Add(new RepairGuide
            {
                Id = "REP-18",
                Title = "18. EV/HEV Kaza Kurtarma Kartı (Rescue Sheet), Flatbed Çekici ve Yangın / Suya Batma Protokolü",
                SystemCategory = "Yüksek Gerilim (HV) Güvenlik ve Batarya Sistemi",
                RiskLevel = "HAYATİ TEHLİKE (TERMAL KAÇIŞ >60°C, ZIT-EMK VE ELEKTROLİZ)",
                RequiredPpeAndTools = "• Araca Özgü Kaza Kurtarma Kartı (Rescue Sheet - QR Kod / Güneşlik)\n• Kasa Üstü (Flatbed) Çekici veya Tekerlek Kızakları (Dolly)\n• Termal Kamera (FLIR), EV Yangın Battaniyesi (Bridgehill) ve Sınıf 0 HV KKD",
                Symptoms = "Trafik kazası, aracın sel/deniz suyuna batması, yolda kalma sonucu çekici çağrılması veya batarya paketinden duman/ısı/ıslık sesi gelmesi.",
                RootCauses = "Çarpışma sonucu hücre ayırıcısının (separator) yırtılması, suya batma sonucu tuzlu su elektrolizi veya aracın tekerlekleri yerde çekilmesi sonucu PMSM motorun Zıt-EMK (Back-EMF) üretmesi.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Yol Yardımı ve Flatbed Çekici Kuralı): Arızalı veya kazalı bir EV/HEV aracı ASLA tahrik tekerlekleri yerde dönecek şekilde halatla veya gözlük çekiciyle çekmeyin! Tekerlekler döndükçe sabit mıknatıslı motor (PMSM) jeneratör gibi yüksek gerilim (Zıt-EMK / Back-EMF) üretir; invertörü patlatır ve yangın çıkarır! Aracı yalnızca Kasa Üstü (Flatbed) çekiciye yükleyin.",
                    "ADIM 2 (Kaza Kurtarma Kartı ve Kesilmez Bölgeler): İtfaiye ve kurtarma ekipleri araç güneşliğindeki veya direklerdeki QR kodlu Kurtarma Kartına (Rescue Sheet - örn. Renault Zoe / Leaf) bakarak turuncu 400V/800V kablo hatlarını, HV batarya kasasını ve airbag gaz tüplerini KESİNLİKLE hidrolik makasla kesmemeli; önce 12V kesme noktasını ve Servis Fişini ayırmalıdır.",
                    "ADIM 3 (Suya Batmış Araç Müdahalesi): Su içindeki araçta şasiye ve turuncu kablolara çıplak elle dokunmayın. Aracı sudan çıkardıktan sonra suyu tahliye edin, 12V ve HV servis fişini sökün; tuzlu su batarya içinde elektroliz ve ark yaparak 24–72 saat sonra bile gecikmeli yangın çıkarabileceği için aracı bina dışındaki açık karantina alanında en az 15 metre uzakta bekletin.",
                    "ADIM 4 (Termal Kaçış >60°C ve Batarya Yangını Müdahalesi): Batarya sıcaklığı >45°C'de bozunmaya başlar, >60°C'de ekzotermik Termal Kaçış (Thermal Runaway) zincirleme reaksiyonuna girer. Li-ion batarya yanarken kendi oksijenini ürettiği için kuru kimyevi toz veya CO2 yangını söndüremez! Bol miktarda su ile batarya kasasını soğutun, özel EV yangın battaniyesi (Bridgehill) ile oksijen/dumanı kesin veya aracı su dolu konteynere daldırın; termal kamerayla sıcaklığın tamamen düştüğünü 24–48 saat izleyin."
                },
                VerificationAndCalibration = "Termal kamera (FLIR) ile batarya kasa sıcaklığının ortam sıcaklığına indiğini ve 24 saat boyunca yeniden yükselmediğini (re-ignition olmadığını) doğrulayın.",
                CriticalTechTips = "Bataryadan gelen tatlı/meyvemsi organik çözücü kokusu veya 'tıslama/ıslık' sesi (venting) termal kaçışın başlamak üzere olduğunun ilk işaretidir; derhal alanı boşaltın!"
            });

            // 19. ELEKTROHİDROLİK FREN DOĞRUSAL SOLENOİD KALİBRASYONU (C1345 / C1368) VE ELEKTRONİK HAVA ALMA
            repairs.Add(new RepairGuide
            {
                Id = "REP-19",
                Title = "19. Elektrohidrolik Fren (ECB / iBooster) Doğrusal Solenoid Sıfırlaması (C1345 / C1368) ve Elektronik Hava Alma",
                SystemCategory = "Şasi, Fren ve Direksiyon",
                RiskLevel = "YÜKSEK SÜRÜŞ GÜVENLİĞİ (Rejeneratif & Hidrolik Fren Harmanlama)",
                RequiredPpeAndTools = "• Fabrika Seviyesi Tarama Cihazı (Techstream / FDRS / GDS / ISTA)\n• 12V 30A+ Sabit Voltaj Akü Destek Cihazı (Battery Maintainer — Çok Kritik!)\n• Basınçlı Fren Hidroliği Dolum Cihazı, Şeffaf Hava Alma Hortumu ve Taze DOT 3 / DOT 4 Hidrolik",
                Symptoms = "Fren hidroliği değişimi, kaliper/aktüatör sökümü veya balata değişimi sonrasında gösterge panelinde ABS, VSC, ((!)) Fren ışıklarının yanması, kabin içinde kesintisiz uyarı düdüğü (Buzzer) ötmesi, C1345 (Linear Solenoid Valve Offset Learning Undone) veya C1368 kodu ve rejeneratif frenlemenin devre dışı kalması.",
                RootCauses = "1) Brake-by-Wire sisteminde geleneksel 'pompala ve basılı tut' yöntemiyle hava alınmaya çalışılması (iç simülatör valfleri kapalı olduğu için hava çıkmaz!).\n2) İşlem sonrası Doğrusal Solenoid Valf Sıfır Noktası Kalibrasyonunun (Linear Valve Offset Learning) yapılmaması veya kalibrasyon sırasında 12V akü voltajının 11.5V altına düşmesi.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (12V Sabit Güç Destek Cihazı Bağlantısı - Şart!): İşleme başlamadan önce 12V yardımcı aküye mutlaka 13.5V–14.0V sabit güç kaynağı (Battery Maintainer) bağlayın. Elektronik hava alma ve solenoid kalibrasyonu sırasında yüksek basınçlı fren pompası 25–35 Amper akım çeker; voltaj 11.5V altına düşerse kalibrasyon yarıda kesilir ve C1345 silinmez!",
                    "ADIM 2 (Tarama Cihazı ile Elektronik Fren Hava Alma - Air Bleeding): (a) Rezervuara MAX çizgisine kadar taze DOT 3/DOT 4 koyun. (b) Tarama cihazından ABS/VSC/TRAC -> 'Air Bleeding (Hava Alma)' menüsüne girin. (c) Ekrandaki sırayı (genellikle Sağ Arka -> Sol Arka -> Sağ Ön -> Sol Ön) takip edin: Arka tekerleklerde fren pedalına basılı tutarken tarama cihazı iç solenoidleri açar ve elektrikli pompa sıvıyı kabarcıksız fışkırtır!",
                    "ADIM 3 (Doğrusal Solenoid Sıfır Noktası Kalibrasyonu - Linear Valve Offset Learning): (a) Aracı düz zemine alın, vites P konumunda, park freni çekili ve kontak IG-ON (READY DEĞİL!) konumunda olsun. (b) Direksiyonu ve fren pedalını tamamen serbest bırakın (Kalibrasyon bitene kadar frene KESİNLİKLE DOKUNMAYIN ve kapıları açıp kapatmayın!). (c) Tarama cihazından 'Reset Memory (Hafıza Sıfırlama)' ve ardından 'Linear Solenoid Valve Offset Learning' rutinini başlatın.",
                    "ADIM 4 (90–120 Saniye Otomatik Basınç Öğrenme Süreci): Bu 2 dakika boyunca ABS/ECB aktüatör pompası kendi kendine çalışacak, solenoid valflere kademeli akım vererek basınç sensörlerinden gerçek basınç eğrisini öğrenecek ve gösterge panelindeki ABS/Fren ışıkları hızlı hızlı yanıp sönecektir. Ekranda 'Calibration Complete' yazana kadar bekleyin.",
                    "ADIM 5 (Pedal Strok Sensörü Sıfırlaması ve Son Doğrulama): İşlem tamamlandıktan sonra kontağı OFF yapıp 15 saniye bekleyin, tekrar READY yapın. Tüm C1345 / C1368 / C1246 kodlarının silindiğini, uyarı düdüğünün sustuğunu ve yol testinde rejeneratif fren geçişinin pürüzsüz olduğunu doğrulayın."
                },
                VerificationAndCalibration = "Tarama cihazı canlı verilerinde frene basılmazken 'Master Cylinder Pressure = 0.0 MPa', 'Wheel Cylinder Pressure = 0.0 MPa' ve 'Linear Valve Offset Learned = Complete (Tamamlandı)' olduğunu doğrulayın.",
                CriticalTechTips = "Eğer Linear Valve Offset kalibrasyonu arka arkaya 'Failed / C1368' hatasıyla başarısız oluyorsa aktüatörün içinde hala mikro hava kabarcığı kalmıştır; Adım 2'deki tarama cihazlı hava alma prosedürünü tekrarlayın!"
            });

            // 20. SGW / SFD GÜVENLİ AĞ GEÇİDİ KİLİT AÇMA VE DoIP (ISO 13400 ETHERNET) TEŞHİS PROSEDÜRÜ
            repairs.Add(new RepairGuide
            {
                Id = "REP-20",
                Title = "20. SGW / SFD Güvenli Ağ Geçidi Kilit Açma ve DoIP (ISO 13400 Ethernet) Teşhis Prosedürü",
                SystemCategory = "İletişim Ağları (CAN-FD / DoIP / SGW)",
                RiskLevel = "TEŞHİS VE YAZILIM GÜVENLİĞİ (ECU Brick Önleme)",
                RequiredPpeAndTools = "• DoIP (ISO 13400) Uyumlu VCI Arayüzü ve İnternet Bağlantılı Tarama Tableti\n• OEM Yetkili Hesap / AutoAuth / SFD Token Erişimi\n• 12V 50A+ Sabit Voltaj Akü Destek Güç Kaynağı (13.6V)\n• Pin-Out Ölçüm Kutusu (Breakout Box) ve Multimetre",
                Symptoms = "2020 ve sonrası EV/HEV araçlarda arıza kodları (DTC) okunabildiği halde 'Arıza Sil (Clear DTC)', 'eHB Fren Hava Alma', 'ADAS Kalibrasyonu' veya 'Aktif Test' yapıldığında cihazın 'Security Access Denied / Conditions Not Correct / NRC 0x33' hatası verip işlemi reddetmesi veya büyük ECU'lara bağlanamaması.",
                RootCauses = "1) Üreticinin siber güvenlik yönetmeliği (UNECE R155) gereği OBD-II portunun hemen arkasına koyduğu Secure Gateway (SGW / VW SFD) kilidinin açık olmaması.\n2) Aracın sadece CAN (Pin 6-14) üzerinden değil, DoIP (Pin 3-11-12-13 Ethernet + Pin 8 Aktivasyon) üzerinden haberleşen modüllerde standart kablo kullanılması.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (12V Güç ve Donanım Teyidi): Aracın 12V (veya 16V Tesla) yardımcı aküsüne sabit 13.6V besleme bağlayın. Standart VCI arayüzünün DoIP desteklediğinden (üzerinde 'DoIP / Ethernet' LED'i yandığından) ve RJ45/USB kablosunun sağlam olduğundan emin olun.",
                    "ADIM 2 (DoIP Fiziksel Hat Ölçümü - Bağlantı Yoksa): Kontak OFF iken OBD-II DLC soketi üzerinde Pin 3-11 (RX+/RX-) ve Pin 12-13 (TX+/TX-) bükülü Ethernet çiftlerini inceleyin; araç IG-ON yapıldığında Pin 8 (Ethernet Activation Line) üzerinde 12V çıkış veya ~510 Ω tetikleme direnci varlığını teyit edin.",
                    "ADIM 3 (SGW / SFD Token Oturumu Açma): (a) Aracı IG-ON (READY DEĞİL!) konumuna alın, el frenini çekin ve bazı modellerde kaputu açık tutun. (b) Tarama cihazında internet bağlantısıyla OEM / AutoAuth / SFD Sunucu Girişi yapıp tek kullanımlık kriptografik yetki anahtarını (Unlock Token) araca indirin.",
                    "ADIM 4 (Güvenli İşlem ve Kilit Süresi): Token açıldıktan sonra (genellikle 90 dakika veya kontak kapatılana kadar geçerlidir) eHB Linear Valve Offset, HV Batarya Çarpışma Kilidi Kaldırma veya DTC silme işlemlerini tamamlayın.",
                    "ADIM 5 (Oturumu Kapatma): İşlem bittikten sonra VCI'yi sökün ve SGW modülünün normal koruma durumuna (Locked) geri dönüp dönmediğini kontrol edin."
                },
                VerificationAndCalibration = "Tüm modüllerde 'SGW Unlocked -> Test Pass' sonucunu alın ve U0293 / U0146 iletişim hatası kalmadığını doğrulayın.",
                CriticalTechTips = "⚠️ ASLA SGW modülünün arkasına bilinçsiz 'Bypass Kablosu' takarak yüksek gerilim veya ADAS sistemini flaşlamayın! Birçok yeni EV'de SGW atlanırsa ECU dijital imzayı reddeder ve sistem kalıcı olarak kilitlenir."
            });

            // 21. EV TAHRİK MOTORU RULMAN AKIM EROZYONU (EDM FLUTING) VE ŞAFT KEÇESİ REVİZYONU
            repairs.Add(new RepairGuide
            {
                Id = "REP-21",
                Title = "21. EV Tahrik Motoru Rulman Uğultusu (EDM Fluting), Topraklama Fırçası & Rotor Keçesi Onarımı",
                SystemCategory = "Elektrik Motorları (MG) ve Redüktör Aktarma",
                RiskLevel = "ORTA–YÜKSEK (HV İzolasyon, Neodim Mıknatıs Çekimi & Şasi Güvenliği)",
                RequiredPpeAndTools = "• 4 Adımlı HV Güç Kesme Ekipmanı (Class 0 Eldiven, CAT III DMM, Megohmmetre)\n• Elektronik Şasi Steteskobu, İç/Dış Rulman Çektirmesi, Hidrolik Pres\n• İletken Şaft Topraklama Halkası (Shaft Grounding Ring) ve Hibrit Seramik Rulman Seti (Si3N4)",
                Symptoms = "1) 65–100 km/s sabit hızda kabine 'tramvay veya jet türbini' gibi mekanik uğultu gelmesi (gazı bıraksanız da ses kesilmez).\n2) Tahrik ünitesi altından kırmızı/mavi soğutma sıvısı sızıntısı ve aniden ortaya çıkan P0AA6 izolasyon hatası / invertör yanması.",
                RootCauses = "1) İnvertör yüksek frekanslı PWM akımlarının rotor milinde oluşturduğu ortak mod voltajının, aşınmış şaft topraklama fırçası nedeniyle rulman bilyeleri üzerinden geçerek 'EDM Fluting' (çamaşır tahtası oyukları) oluşturması.\n2) Yüksek devirli (16.000–18.000 RPM) rotor şaft keçesinin yıpranıp iç soğutma sıvısını stator sargısına basması.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Yolda ve Lifte Ses Ayrımı): Aracı lifte kaldırıp tekerlekler 70–80 km/s hızla dönerken şasi steteskobunu önce tekerlek poryalarına, sonra redüktör kutusuna ve elektrik motoru uç yataklarına tutun. Uğultu doğrudan motor yatağından geliyorsa EDM rulman hasarıdır.",
                    "ADIM 2 (HV LOTO & Keçe Sızıntı Tespiti): Aracın HV gücünü kesip 10 dakika bekleyin. Motor üzerindeki hız/resolver sensörü yuvasını veya soğutma tahliye (weep hole) tapasını açarak boroskop ile rotor/stator içinde soğutma sıvısı nemi/kristalleşmesi olup olmadığını kontrol edin.",
                    "ADIM 3 (Tahrik Ünitesi Demontajı & Neodim Rotor Güvenliği): İnvertörü ve tahrik ünitesini sökün. PMSM rotoru sökülürken aşırı güçlü Neodim mıknatısların parmak sıkıştırmaması veya stator laminasyonuna vurup çatlatmaması için mutlaka manyetik kılavuz çubukları/tahta takozlar kullanın!",
                    "ADIM 4 (Rulman, Şaft Keçesi ve Mil Topraklama Fırçası Değişimi): Yanaklarında EDM dalga izleri görülen çelik rulmanları çıkarıp yerine fabrika spesifikasyonu Hibrit Seramik Rulman (veya izoleli rulman) presleyin; yeni PTFE şaft keçesi ve taze iletken karbon Şaft Topraklama Halkası (Shaft Grounding Brush) takın.",
                    "ADIM 5 (Montaj Sonrası ECE-R100, Megohm & Yağlama): Motor sargılarını 500V DC Megohmmetre ile (≥ 10 MΩ), mil–gövde topraklama direncini (< 1 Ω) ve gövde–şasi eşpotansiyel bağını (< 0.1 Ω) ölçün; redüktör yağını belirtilen spesifikasyonda (örn. 75W / ATF) doldurun ve 80 km/s sessizlik yol testi yapın."
                },
                VerificationAndCalibration = "80 km/s sürüşte tramvay uğultusunun tamamen kesildiğini doğrulayın; UDS SID 0x31 ile 'Resolver Offset Calibration' uygulayın.",
                CriticalTechTips = "⚠️ Rulman yenilenirken şaft topraklama fırçası/halkası değiştirilmezse veya mil yüzeyi zımparalanıp temizlenmezse, takılan yeni rulman 5.000 km içinde tekrar EDM erozyonuyla bozulur!"
            });

            // 22. 12V/16V LİTYUM AKÜ KURTARMA & SİGORTA mV DÜŞÜMÜYLE PARAZİTİK KAÇAK TESPİTİ
            repairs.Add(new RepairGuide
            {
                Id = "REP-22",
                Title = "22. 12V/16V Lityum Akü Uyandırma ve Kutup Başı Sökmeden Sigorta mV Düşümü İle Parazitik Kaçak Testi",
                SystemCategory = "Düşük Gerilim (12V/16V) & Enerji Yönetimi",
                RiskLevel = "ORTA (12V BMS Yanma & HV Modül Uyandırma Riski)",
                RequiredPpeAndTools = "• Lityum (LiFePO4) Uyumlu Sabit Voltajlı Şarj/Destek Cihazı (13.8V–14.4V; 16V Tesla için 15.8V)\n• Yüksek Hassasiyetli mV Kademeli Multimetre (0.1 mV çözünürlük)\n• DC Akım Pensi (mA hassasiyetli), Kapı Mandalı Kilit Klipsi & Sigorta mV-Amper Dönüşüm Tablosu",
                Symptoms = "Araç 2–3 gün park halinde kaldıktan sonra tamamen ölü (kapılar açılmıyor, 12V akü bitik), 12V Lityum (LiFePO4) akü kutuplarında 0.0V okunuyor veya DC-DC normal şarj ettiği halde müşteri sürekli takviye yapmak zorunda kalıyor.",
                RootCauses = "1) 12V/16V Lityum-İyon yardımcı akünün dahili BMS kartının derin deşarj koruması için FET rölesini açması (terminalde 0.0V ölçülür).\n2) Bir ECU'nun (Telematik/T-Box, Şarj Portu Modülü, Dijital Anahtar/Bluetooth veya Kapı Kolu Sensörü) CAN-Bus'ı sürekli uyandırıp (>150 mA – 3.0 A) uyku moduna geçmesine engel olması.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (12V/16V Li-Ion Akü Uyandırma Kuralı): Akü kutuplarında 0.0V görürseniz aküyü çöpe atmadan önce kabinde '12V Batt Reset' butonu varsa basıp marş deneyin; yoksa sadece 'Lityum / Power Supply' modunda 14.0V (Tesla 16V için 15.8V) sınırlı güç vererek dahili BMS rölesini uyandırın. ⚠️ ASLA kurşun-asit 'Sülfat Giderme / Recondition (>15.5V)' modu kullanmayın — BMS kartını yakar!",
                    "ADIM 2 (EV Araçta Doğru Uyku Hazırlığı): Akü kutup başını SÖKMEDEN kaputu açın, kaput sviçine kilit mandalı takın/bantlayın, tüm sigorta kutularının kapağını açın. Akıllı anahtarı araçtan 15 metre uzağa koyup kapıları kilitleyin (bazı EV'ler her 4 saatte bir HV DC-DC uyandırma yaptığı için şarj kablosunun takılı olmadığından emin olun).",
                    "ADIM 3 (30–45 Dakika Uyku Modu Bekleme): CAN veriyolunun ve tüm modüllerin tamamen derin uykuya geçmesi için araca hiç dokunmadan 30–45 dakika bekleyin (bu sürede akım pensi ana (-) kabloda 15–35 mA görmelidir; >50–100 mA görüyorsanız parazitik kaçak vardır!).",
                    "ADIM 4 (Sigorta Bacaklarından mV Voltaj Düşümü Ölçümü): Hiçbir sigortayı yerinden SÖKMEDEN (sökerseniz modül resetlenir!) multimetreyi DC Milivolt (mV) kademesine alın. Her mini/standart sigortanın üstündeki iki metal test ucuna probları dokundurun:\n   • 0.0 mV = Bu devreden akım geçmiyor (Uyuyor).\n   • Örn: 10A Mini Sigortada 0.8 mV okundu = Yaklaşık ~95–110 mA uyku akımı akıyor (KAÇAK BULUNDU!).",
                    "ADIM 5 (Termal Kamera & Şüpheli Modül İzolasyonu): mV düşümü görülen sigortanın beslediği modüle termal kamerayla bakın; uyumayan modül çevreye göre 5°C–10°C daha sıcak (parlak) görünecektir. Şüpheli modülü onarın/güncelleyin."
                },
                VerificationAndCalibration = "Onarım sonrası araç 45 dakika uykuda bırakıldığında ana 12V eksi kablo üzerindeki akımın < 30 mA (0.03 A) seviyesine düştüğünü teyit edin.",
                CriticalTechTips = "⚠️ EV'lerde parazitik akım ararken sigorta veya akü başı çek-tak yaparsanız modüller 10 dakika yeniden CAN uyandırma döngüsüne girer. Daima 'mV Voltaj Düşümü' yöntemiyle dokunmadan ölçüm yapın!"
            });

            // 23. BATARYA MODÜL EŞLEŞTİRME, TIM TERMAL MACUN, BARA TORKU & BRICK (<2V) KURTARMA
            repairs.Add(new RepairGuide
            {
                Id = "REP-23",
                Title = "23. Li-Ion/LFP Modül Eşleştirme (SoC & DCIR), TIM Termal Ped, Bara Torklama & 'Brick' (<2.5V) Kurtarma",
                SystemCategory = "HV Batarya Paketi İç Onarımı (Seviye 4)",
                RiskLevel = "ÇOK YÜKSEK (Canlı HV Batarya İçi Çalışma — HVE Uzmanlığı)",
                RequiredPpeAndTools = "• Sınıf 0 (1000V) Eldiven, Ark Parlama Yüz Siperi, VDE 1000V Yalıtımlı Takım & Tork Anahtarı\n• Modül Dengeleyici Şarj Cihazı (Module Equalizer), 4-Telli AC/DC İç Direnç Ölçer\n• Vakum Dolum & Cold Plate Vakum Test Pompası (-0.8 Bar), Çift Bileşenli TIM Termal Macun/Gap Pad & Şablon",
                Symptoms = "P3374 / P0A80 / P0A1F sonrası yalnızca arızalı 1-2 modül değiştirilecek; ya da uzun süre yatan araçta tüm HV hücreler 1.8V–2.4V ('Brick') altına düşüp BMS kontaktör kilidi attığı için araç şarj kabul etmiyor.",
                RootCauses = "1) Değiştirilen yeni/ikinci el modülün voltaj (SoC) ve iç direnç (mΩ) değerinin paketteki diğer modüllerle eşitlenmemesi.\n2) Paket toplanırken Cold Plate altındaki TIM termal macun/pedin yenilenmemesi veya soğutma plakasında mikro glikol kaçağının kontrol edilmemesi.\n3) Gevşek veya oksitli HV bara somununun yüksek dirençli ark ısınmasına (thermal hotspot) yol açması.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (SoC Voltaj & İç Direnç Eşleştirme Kuralı): Yeni takılacak modül ile araçtaki sağlam modüller arasındaki açık devre voltaj farkı ≤ 10–20 mV (0.02V) ve 1 kHz / DCIR iç direnç farkı ≤ 0.5–1.0 mΩ olmalıdır! Eşit değilse dışarıda Modül Dengeleyici (Equalizer) ile tam aynı mV'a şarj/deşarj edin.",
                    "ADIM 2 (Derin Deşarj 'Brick' Uyandırma): Uzun süre yattığı için hücreleri 2.0V–2.6V arasında kilitlenmiş (ancak şişmemiş ve kısa devre yapmamış!) paketlerde, akım sınırlı HV DC güç kaynağıyla çok düşük akımda (0.5A – 1.5A) hücre voltajını 3.1V+ güvenli bölgeye yükseltin. ⚠️ 1.5V altında bakır dendrit kısa devresi oluşmuş hücreleri ASLA şarj etmeyin!",
                    "ADIM 3 (Cold Plate Temizliği, Vakum Testi & TIM Uygulaması): (a) Sökülen modül yatağındaki eski/kurumuş TIM macununu plastik spatulayla tamamen kazıyıp izopropil alkolle silin. (b) Bataryayı toplamadan soğutma plakası borularına -0.7 Bar vakum bağlayıp 10 dakika hiç basınç artmadığını (glikol kaçağı olmadığını) doğrulayın. (c) Fabrika kalınlığında taze TIM macun şeritleri veya Gap Pad serip yeni modülü bastırarak oturtun.",
                    "ADIM 4 (Bara Oksit Temizliği ve Kademeli Torklama): NiMH/Li-Ion bakır baralarda yeşil/beyaz oksit varsa temizleyin veya yenileyin. HV bara somunlarını (M5/M6/M8) izoleli tork anahtarıyla iki kademede (Örn: NiMH 5.5 Nm, yüksek akım HV bara 8–12 Nm) sıkıp renkli tork işareti (torque stripe) çekin.",
                    "ADIM 5 (BMS Soket Doğrulama, 2.0 kPa Test & ECE-R100): Tüm algılama pinlerini bağladıktan sonra kapağı kapatın, 2.0 kPa (60 sn) gövde sızdırmazlık testini ve ECE-R100 (< 0.1 Ω) eşpotansiyel bağ testini yapıp BMS SoH/kapasite öğrenme sıfırlamasını tamamlayın."
                },
                VerificationAndCalibration = "Tam gaz ve 150A yük testinde bloklar arası sapmanın < 30 mV ve termal kamera altında modül sıcaklık farkının < 4°C olduğunu doğrulayın.",
                CriticalTechTips = "⚠️ Bir Li-Ion modülü diğerlerinden 0.25V farklı takarsanız araç 10 km bile gidemeden P3374 / P0A80 ile tekrar keser; BMS pasif balans devresi sadece ~50–100 mA ile dengelediği için büyük farkı günlerce kapatamaz!"
            });

            // 24. R744 (CO2 130 BAR) ISI POMPASI GÜVENLİĞİ & EVSE TİP-B RCD / NÖTR-TOPRAK ŞARJ ARIZASI AYIRMA
            repairs.Add(new RepairGuide
            {
                Id = "REP-24",
                Title = "24. R744 (CO2 — 130 Bar) Isı Pompası Güvenliği ve EVSE Şebeke Topraklama / Tip-B RCD Arıza Ayırma",
                SystemCategory = "HVAC Isı Pompası & Şarj (OBC / EVSE) Teşhisi",
                RiskLevel = "YÜKSEK BASINÇ (130 Bar CO2) VE ŞEBEKE KAÇAK AKIM GÜVENLİĞİ",
                RequiredPpeAndTools = "• R744 (CO2) Sertifikalı Yüksek Basınçlı (200 Bar dereceli) Manifold & Vakum İstasyonu\n• EVSE Soket Test Simülatörü (CP PWM + Topraklama Empedansı + RCD Tip-B Test Cihazı)\n• True-RMS Multimetre (Nötr–Toprak AC Voltaj ölçümü için) & Dijital İletkenlik Ölçer",
                Symptoms = "1) VW ID / Audi / BMW gibi araçlarda ısı pompası kışın ısıtmıyor veya soğutma gazı servisi gerekiyor.\n2) Müşteri aracı halka açık istasyonda sorunsuz şarj oluyor ama evindeki/işyerindeki AC istasyona (Wallbox) bağladığında şarj başlamadan kesiyor (P0D58).",
                RootCauses = "1) Standart R134a/R1234yf (~15–25 Bar) sistemlerinden farklı olarak R744 (CO2) ısı pompası devresinin 120–130 Bar süperkritik basınçta çalışması.\n2) Bina elektrik tesisatında Nötr–Toprak arası gerilimin >3V–5V olması veya şebeke panosunda Tip-B (30mA AC + 6mA DC) kaçak akım rölesi yerine eski Tip-AC / Tip-A röle kullanılması.",
                StepByStepProcedure = new[]
                {
                    "ADIM 1 (Klima Gazı Etiketini Kontrol Et — Hayati Adım!): Kaput altındaki klima servis etiketinde R134a, R1234yf mi yoksa **R744 (CO2)** mi yazdığını mutlaka okuyun. R744 yazıyorsa standart klima dolum istasyonunu ASLA yaklaştırmayın; 130 Bar basınç R134a hortumlarını ve gözetleme camını patlatır! Yalnızca özel R744 manifold kullanın ve yağ olarak üreticinin özel PAG-CO2 / POE yağını uygulayın.",
                    "ADIM 2 (Şarj Olmuyor Şikayetinde EVSE vs Araç OBC Ayrımı): Aracı bilinen sağlıklı başka bir Tip-2 / J1772 AC istasyona ve bir DC hızlı şarja bağlayın. Araç dışarıda AC şarj alıyorsa araçtaki OBC sağlamdır, sorun evdeki EVSE veya tesisattadır!",
                    "ADIM 3 (Bina Prizi Topraklama & Nötr–Toprak Voltajı Ölçümü): Müşterinin prizinde/panosunda True-RMS multimetre ile Nötr (N) – Toprak (PE) arasını ölçün. Gerilim > 2V–5V AC ise (veya topraklama direnci > 100 Ω ise — örn. Renault Zoe / Togg / BYD / Tesla), OBC güvenlik kilidi açmaz ve P0D58 kaydeder.",
                    "ADIM 4 (Kaçak Akım Rölesi Tip-B vs Tip-A Kontrolü): Wallbox önündeki kaçak akım rölesinin üzerinde dalgalı/düz çizgi sembolü (Tip-B: 30mA AC + 6mA DC veya dahili 6mA DC koruma) olup olmadığını doğrulayın. Eksik DC koruması şarj anında ani açmaya yol açar.",
                    "ADIM 5 (Araç Üzerinde Kilit Aktüatörü & CP/PP Kontrolü): Araç hiçbir istasyonda şarj olmuyorsa OBC arızası veya CP/PP pin direnci / fiş kilit motoru sıkışması açısından test uygulayın."
                },
                VerificationAndCalibration = "R744 sisteminde vakum sonrası CO2 gramajını tam fabrika değerine göre doldurup yüksek basınç sensörünü (<130 Bar) izleyin; AC şarjda hem CP %PWM akımını hem de faz-nötr-toprak dengesini doğrulayın.",
                CriticalTechTips = "⚠️ Türkiye'deki eski binaların çoğunda Nötr–Toprak arası 6V–15V potansiyel çıkabildiği için EV kullanıcıları 'aracım bozuk' diye servise gelir; oysa araçtaki OBC sadece can güvenliği nedeniyle kötü topraklamayı reddetmektedir!"
            });

            // GERÇEK SAHA VAKA ÇALIŞMALARI (3C: Şikayet - Neden - Düzeltme)
            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-01",
                Title = "Vaka 1: Otoyol Hızında Titreyen Tesla Model Y (Akustik Köpük Arızası)",
                Vehicle = "Tesla Model Y Long Range AWD (Bölüm 2 & 5)",
                ChapterNumber = 2,
                Complaint = "Müşteri otoyol hızlarında (60–70 MPH) direksiyon simidinde ve araç tabanında şiddetli titreşim olduğundan şikayet etti.",
                Cause = "Tekerlekler balans makinesine bağlandığında sağ ön tekerlek sadece 0.25 oz ağırlık isterken, sol ön tekerlek 4.0 oz'dan fazla ağırlık istedi ve balans sonrası yol testinde titreşim daha da kötüleşti! Lastik janttan söküldüğünde, yol gürültüsünü (130-240 Hz kola şişesi rezonansını) azaltmak için lastik içine yapıştırılmış olan poliüretan 'akustik sünger/köpük (acoustic foam)' astarının kopup lastik içinde bir topak halinde toplandığı tespit edildi.",
                Correction = "Kopan akustik köpük lastik içinden tamamen çıkarıldı, lastik tekrar janta takılıp sadece 0.50 oz ile kusursuz balanslandı. Yol testinde titreşim tamamen kayboldu ve kabin sesinde hissedilir bir fark oluşmadı.",
                TechnicalLesson = "EV araçlarda kullanılan akustik köpüklü lastiklerde yüksek (>3-4 oz) veya her çevirmede değişen balans değerleri görülürse lastik içindeki ses yalıtım köpüğünün yerinden kopmuş olabileceği unutulmamalıdır."
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-02",
                Title = "Vaka 2: Yağ Değişimi Sonrası Çalışmayan Toyota Prius (Aşırı Yağ Dolumu)",
                Vehicle = "Toyota Prius 1.5L / 1.8L Hybrid (Bölüm 5)",
                ChapterNumber = 5,
                Complaint = "Hızlı yağ değişim servisinde motor yağı değiştirilen Toyota Prius, servisten çıktıktan hemen sonra Kırmızı Üçgen (Master Warning) ve Check Engine lambasını yaktı; benzinli motor çalışmayı reddetti.",
                Cause = "Yağ çubuğu çekildiğinde kartere normal kapasitesinden (~3.9 quart) yaklaşık 1.5 – 2 quart FAZLA yağ doldurulduğu görüldü! Krank mili karterdeki aşırı yağ seviyesinin içine doğrudan çarptığı için yağ köpürdü ve krank milinde yüksek hidrodinamik direnç oluştu. MG1 motoru krank milini hedef devire döndüremediği için ECM P3190 / P0A0F kodu kaydedip sistemi korumaya aldı.",
                Correction = "Fazla motor yağı boşaltılarak seviye tam iki çizgi arasına getirildi, gaz kelebeğine sıçrayan yağ temizlendi ve DTC'ler silindi; araç tek seferde sorunsuz çalıştı.",
                TechnicalLesson = "Hibrit motorların yağ kapasitesi küçüktür (genellikle 3.7–4.4 litre). Aşırı yağ dolumu hibrit araçlarda 'Motor Çalışmıyor (No-Start)' arızasının en yaygın insan kaynaklı nedenlerinden biridir!"
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-03",
                Title = "Vaka 3: Sert Virajlarda Uyarı Işığı Yakan Prius (Piston Segmanı Yağ Tüketimi)",
                Vehicle = "Toyota Prius - 112.000 Mil (Bölüm 4)",
                ChapterNumber = 4,
                Complaint = "Müşteri sadece otoyol yonca kavşaklarına veya sert virajlara hızlı girdiğinde gösterge panelinde kırmızı üçgen ve düşük yağ basıncı uyarısının anlık olarak yanıp söndüğünü bildirdi.",
                Cause = "Motor altında veya contalarda hiçbir dış yağ kaçağı yoktu. Ancak karterden sadece 1.2 litre yağ çıktı! Yapılan silindir sızıntı (Leak-Down) testinde aşınmış ve kurum bağlamış piston yağ segmanları nedeniyle motorun her 1.200 milde 1 quart 0W-20 yağ yaktığı; karterde çok az yağ kaldığı için sert virajda merkezkaç kuvvetiyle yağın karterin yan duvarına toplanıp yağ pompasının boşluk (hava) çektiği anlaşıldı.",
                Correction = "Motor yağı ve filtresi tamamlandı, piston segman temizliği/onarımı yapıldı ve müşteriye her 1.000 milde yağ çubuğunu kontrol etmesi gerektiği gösterildi.",
                TechnicalLesson = "Düşük viskoziteli (0W-20 / 0W-16) yağ kullanan yüksek kilometreli hibrit motorlar dışarıya tek damla yağ damlatmadan segmanlardan yağ tüketebilir."
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-04",
                Title = "Vaka 4: Hem IMA Hem Check Engine Yanan ve DLC Bağlanmayan 2010 Honda Insight",
                Vehicle = "2010 Honda Insight 1.3L IMA Hybrid (Bölüm 9)",
                ChapterNumber = 9,
                Complaint = "Gösterge panelinde hem IMA (Hibrit) hem MIL (Check Engine) hem de 12V Şarj lambası yanıyor, batarya şarj olmuyor, ayrıca tavan lambası ve bagaj lambası çalışmıyordu. Tarama cihazı OBD-II DLC soketine takıldığında hiç açılmadı.",
                Cause = "OBD-II DLC soketinin Pin 16 (B+ 12V sabit besleme) ucunda voltaj olmadığı görüldü. Elektrik şeması incelendiğinde DLC Pin 16, kabin tavan/bagaj lambaları ve IMA Motor Kontrol Modülü (MCM) hafıza beslemesinin tamamının kaput altı sigorta kutusundaki aynı hattan (Backup Fuse) beslendiği; sigorta sağlam olduğu halde sigorta kutusunun içindeki bakır veriyolunda dahili açık devre (kopukluk) oluştuğu tespit edildi.",
                Correction = "Arızalı sigorta kutusu (MICU/Fuse Box) değiştirildi ve immobilizer anahtarları yeniden tanıtıldı; hem şarj hem iletişim sorunu tamamen düzeldi.",
                TechnicalLesson = "Karmaşık bir hibrit arızasında tarama cihazı bağlanmıyorsa önce en temel devre olan DLC Pin 16 (12V B+) ve sigorta beslemeleri kontrol edilmelidir!"
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-05",
                Title = "Vaka 5: Eski Evde Şarjı Reddeden Chevrolet Bolt EV (Açık Topraklama)",
                Vehicle = "Chevrolet Bolt EV (Bölüm 12)",
                ChapterNumber = 12,
                Complaint = "Yeni satın alınan Chevrolet Bolt EV, bayiideki istasyonda şarj olmasına rağmen müşterinin 1950 yapımı evindeki garaj prizinde Seviye 1 şarj cihazı takıldığında kırmızı hata ışığı yakıyor ve şarj olmuyordu.",
                Cause = "Müşterinin garajındaki 3 uçlu 120V priz test cihazıyla kontrol edildiğinde, eski 2 telli tesisata sadece görüntü olarak 3 uçlu priz takıldığı ancak gerçek TOPRAKLAMA KABLOSUNUN (Ground) bağlı olmadığı tespit edildi. EVSE güvenlik devresi topraklama empedansını ölçemediği için şarjı kilitliyordu.",
                Correction = "Lisanslı elektrikçi tarafından ana panodan gerçek topraklama hattı çekilerek NEMA 14-50 Seviye 2 priz kuruldu ve sorun çözüldü.",
                TechnicalLesson = "Hiçbir onaylı EVSE şarj kablosu gerçek topraklama hattı olmadan çalışmaz!"
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-06",
                Title = "Vaka 6: Yağmurlu Havalarda Şarjı Kesen Chevrolet Volt (J1772 Port Çatlağı)",
                Vehicle = "Chevrolet Volt PHEV (Bölüm 12)",
                ChapterNumber = 12,
                Complaint = "Araç kuru havalarda normal şarj olurken, yağmurlu veya nemli gecelerde şarjı yarıda kesiyor ve sabah batarya boş çıkıyordu.",
                Cause = "Araç üzerindeki SAE J1772 şarj giriş soketi büyüteçle incelendiğinde Proximity (Yakınlık) pini çevresindeki plastik yalıtkanda kılcal bir çatlak olduğu görüldü. Nemli havalarda bu çatlağa sızan su, Proximity devresinin direncini (150 Ω -> 480 Ω) değiştirerek OBC'nin 'şarj tabancası mandalına basıldı / fiş çekiliyor' sanmasına ve şarjı durdurmasına yol açıyordu.",
                Correction = "Araç üzerindeki J1772 şarj giriş portu yeni tip sızdırmaz port ile değiştirildi.",
                TechnicalLesson = "Aralıklı şarj kesilmelerinde J1772 portundaki Proximity ve Control Pilot pinleri fiziksel çatlak, korozyon ve nem açısından incelenmelidir."
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-07",
                Title = "Vaka 7: Sprey Cila Sonrası Mora Dönen 1937 Ford Boyası (Kimyasal pH Etkisi)",
                Vehicle = "1937 Ford Klasik Araç / Atölye Kimyasalları (Bölüm 3)",
                ChapterNumber = 3,
                Complaint = "Müzede sergilenen koyu mavi renkli 1937 Ford'un kaportası yeni alınan bir hızlı sprey cila ile silindikten sonra boyanın rengi mora dönüştü.",
                Cause = "Kullanılan sprey cilanın Güvenlik Bilgi Formu (SDS) incelendiğinde pH değerinin 5.0–6.0 (asidik) olduğu görüldü. Eski tip boya pigmentleri asidik çözeltiyle kimyasal reaksiyona girerek renk değiştirmişti.",
                Correction = "Boya yüzeyi pH 7.0 (tam nötr) ürünle temizlenip parlatıldı. Atölyedeki tüm kimyasallar için SDS pH kontrol kuralı getirildi.",
                TechnicalLesson = "Hem boya bakımında hem de batarya sızıntılarında (12V Kurşun-Asit pH ~1 asidik vs HV NiMH KOH pH ~13.5 bazik) doğru pH nötralizasyonu hayati önem taşır."
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-08",
                Title = "Vaka 8: Kış Sabahı 'Rejeneratif Frenleme Azaltıldı' Uyarısı Veren EV",
                Vehicle = "Tam Elektrikli Araç - BEV (Bölüm 14)",
                ChapterNumber = 14,
                Complaint = "Müşteri dondurucu soğuk bir kış sabahı aracını çalıştırdığında ekranda 'Regenerative braking temporarily reduced' uyarısı çıktığını ve gazdan ayağını çektiğinde aracın eskisi kadar yavaşlamadığını bildirdi.",
                Cause = "0°C'nin altındaki dondurucu soğuklarda Lityum-iyon batarya hücrelerine yüksek akımlı şarj (rejenerasyon) basılması anot üzerinde metalik lityum kaplamasına (lithium plating) ve kalıcı iç kısa devreye yol açar. Bu nedenle BMS, batarya sıcaklığı güvenli seviyeye yükselene kadar rejeneratif frenlemeyi bilerek sınırlar.",
                Correction = "Sistemde arıza olmadığı, bataryayı korumak için normal bir güvenlik stratejisi olduğu ve sürüş öncesi şarja takılıyken 'Ön İklimlendirme (Pre-conditioning)' kullanılması müşteriye açıklandı.",
                TechnicalLesson = "Batarya %100 tam doluyken veya çok soğukken rejeneratif frenlemenin azalması arıza değil, BMS koruma stratejisidir."
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-09",
                Title = "Vaka 9: 20 Dakika Sürüş Sonrası P0A2F Veren EV (Stator Faz Sargısında 10 mΩ Kısa Devre)",
                Vehicle = "Elektrikli / Hibrit Araç - Çekiş Motoru Teşhisi (Bölüm 24 / Kitap Bölüm 4)",
                ChapterNumber = 24,
                Complaint = "Müşteri otoyolda yaklaşık 20 dakika sürdükten ve birkaç kez sollama için tam gaz yaptıktan sonra aracın 'Motor Aşırı Isındı' uyarısı vererek gücü kestiğini (P0A2F) bildirdi.",
                Cause = "Soğutma sıvısı seviyesi ve elektrikli pompa akışı (12 L/dk) normaldi. Motor konnektörü Pin 44-45 NTC sıcaklık sensörü direnci doğrulandı. 500V DC Megohmmetre ile 30 saniye yapılan gövde yalıtım testi ≥ 10 MΩ (sağlam) çıktı. ANCAK araç 8 saat soğuduktan sonra (20°C) 4 telli Kelvin miliohmmetre ile stator faz-faz dirençleri ölçüldüğünde; Faz 1-2 = 16.0 mΩ, Faz 2-3 = 16.1 mΩ iken Faz 1-3 = 10.0 mΩ (Spesifikasyon: 14.1 – 17.9 mΩ) çıktı! Faz 1-3 sargı spiralleri arasında kısmi iç kısa devre olduğu için yüksek akım çekip aşırı ısınıyordu.",
                Correction = "Stator sargısında iç kısa devre (10.0 mΩ < 14.1 mΩ) bulunan çekiş motoru değiştirildi; 20 dakika sürüş + 10 kez 0–60 km/s tam gaz doğrulama testinde P0A2F bir daha oluşmadı.",
                TechnicalLesson = "Bir motorun şasiye izolasyonu (Megohm ≥ 10 MΩ) sağlam olsa bile kendi sargıları arasında iç kısa devre olabilir; bunu yalnızca 20°C'de 4 telli Miliohmmetre (14.1–17.9 mΩ) yakalar!"
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-10",
                Title = "Vaka 10: Modül Değişimi Sonrası Yağmurda Yolda Kalan EV (2.0 kPa Sızdırmazlık Testi İhmali)",
                Vehicle = "EV Batarya Paketi Onarımı (Bölüm 22 & 24 / Kitap Bölüm 4)",
                ChapterNumber = 22,
                Complaint = "Başka bir atölyede P3302 (1 No'lu Modül Aşırı Gerilim) nedeniyle batarya paketi açılıp modül değiştirilen araç, ilk şiddetli yağmurda su birikintisinden geçtikten sonra P0AA6 ve P3061 kodlarıyla yolda kaldı.",
                Cause = "Önceki atölyenin batarya üst kapağını kapattıktan sonra zorunlu '2.0 kPa (0.0204 kg/cm²) 60 Saniye Hava Sızdırmazlık Testi'ni yapmadığı ve arka köşe kauçuk contasının katlanarak açık kaldığı tespit edildi. Yağmur suyu bu açıklıktan batarya içine sızarak hem izolasyonu çökertmiş hem de BMS algılama soketini oksitlemişti.",
                Correction = "Batarya paketi kurutuldu, hasarlı BMS ve üst kapak contası değiştirildi. Servis soketinden 2.0 kPa hava basılıp (PTC ve vent deliği vinil bantla kapatılarak) 60 saniye sıfır basınç düşüşü doğrulandıktan sonra bantlar sökülerek araç teslim edildi.",
                TechnicalLesson = "Batarya kapağı açılan her işlem sonrasında 2.0 kPa (0.0204 kg/cm²) 1 dakika hava sızdırmazlık testi hayati bir zorunluluktur!"
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-11",
                Title = "Vaka 11: Ön Tekerlekleri Yerde Halatla Çekilen Elektrikli Araçta İnvertör Patlaması (Zıt-EMK)",
                Vehicle = "PMSM Motorlu Tam Elektrikli Araç (Bölüm 24 / Kitap Bölüm 3)",
                ChapterNumber = 24,
                Complaint = "12V aküsü bittiği için çalışmayan elektrikli araç, bilinçsiz bir kurtarıcı tarafından ön (tahrik) tekerlekleri yerde dönecek şekilde 15 km boyunca 70 km/s hızla çekildikten sonra kaput altından dumanlar yükseldi.",
                Cause = "Sabit Mıknatıslı Senkron Motorun (PMSM) rotorunda güçlü Neodim mıknatıslar bulunur. Araç kapalıyken bile tahrik tekerlekleri yerde döndürüldüğünde motor bir jeneratör gibi davranarak yüksek Zıt-EMK (Back-EMF) gerilimi üretti; soğutma pompası çalışmayan invertör IGBT diyotları üzerinden geçen kontrolsüz akım invertörü yaktı.",
                Correction = "Yanan invertör ve zarar gören motor kablo demeti değiştirildi. Yol yardım ekibine EV/HEV araçların yalnızca Kasa Üstü (Flatbed) çekici veya tekerlek kızaklarıyla (dolly) taşınabileceği bildirildi.",
                TechnicalLesson = "PMSM motorlu elektrikli ve hibrit araçlar ASLA tahrik tekerlekleri yerde dönecek şekilde çekilemez; yalnızca Flatbed çekici kullanılır!"
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-12",
                Title = "Vaka 12: Kaporta Onarımı Sonrası Eşpotansiyel Bağlama Hatası (> 0.1 Ω) ve P0A3F Paraziti",
                Vehicle = "Hibrit / Elektrikli Araç — ECE-R100 Güvenlik Testi (Bölüm 22)",
                ChapterNumber = 22,
                Complaint = "Ön şasi kolu boyanan ve invertörü sökülüp takılan araçta tam gaz hızlanmalarda aralıklı P0A3F (Resolver Konum Sensörü) ve U0100 (CAN İletişim) hataları oluşuyordu.",
                Cause = "F13-F14 resolver kabloları ve bobin dirençleri (28 Ω / 12 Ω / 28 Ω) sağlamdı. Ancak 4 telli Kelvin miliohmmetre (5V / 200 mA) ile ECE-R100 Eşpotansiyel Bağlama testi yapıldığında, invertör gövdesi ile şasi arasındaki direncin < 0.1 Ω (100 mΩ) olması gerekirken yeni sıkılan boya yüzünden 4.8 Ω olduğu görüldü! Gövde topraklaması ve 360° ekranlama çalışmadığı için IGBT anahtarlama gürültüsü (EMI) doğrudan resolver sinyaline biniyordu.",
                Correction = "İnvertör şasi topraklama saplamasının altındaki boya kazınarak metalik parlaklığa getirildi, cıvata torklandı ve 4 telli miliohmmetre ile direncin 0.018 Ω (18 mΩ < 0.1 Ω) olduğu doğrulandı; tüm parazit kodları kayboldu.",
                TechnicalLesson = "ECE-R100 Eşpotansiyel Bağlama (< 0.1 Ω) hem insanı elektrik çarpmasından korur hem de 360° EMI ekranlaması sağlayarak sensör/CAN parazitlerini önler."
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-13",
                Title = "Vaka 13: Kaza Sonrası Çalışmayan ve P1B77 Veren Tesla Model 3 (Pyro-Fuse + Çarpışma Kilidi)",
                Vehicle = "Tesla Model 3 RWD — 2023 (BDU & SRS Güvenlik)",
                ChapterNumber = 22,
                Complaint = "Araç kaldırım taşının alt takıma sürtmesiyle hafif bir darbe aldı (hava yastığı açılmadı), ancak araç anında gücü kesti ve kurtarıcıyla gelen araç hiçbir şekilde READY olmuyor / vitese geçmiyordu.",
                Cause = "Hava yastığı/çarpışma sensörü sarsıntıyı kritik eşik olarak algıladığı için BDU içindeki tek kullanımlık Piroteknik Sigortayı (Pyro-Fuse / PSS) patlatıp HV çıkışı fiziksel olarak kesmişti. BMS içinde ayrıca P1B77 / BMS_a035 kalıcı çarpışma kilidi (Crash Lockout) yazılımsal olarak aktifti.",
                Correction = "Önce 1000V DC Megohmmetre ile taban altındaki HV batarya ve turuncu kablolarda kaçak olmadığı (≥ 50 MΩ) doğrulandı. Patlayan Pyro-Fuse yenisiyle değiştirildi ve SRS/BMS üzerindeki çarpışma kilidi servis yazılımı/UDS rutini ile sıfırlandı; araç sorunsuz çalıştı.",
                TechnicalLesson = "Piroteknik sigorta patladığında asla köprülenmez ve sadece parçayı değiştirmek yetmez; SRS ve BMS üzerindeki yazılım çarpışma kilidinin (Crash Data) de sıfırlanması gerekir."
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-14",
                Title = "Vaka 14: Normal Yeşil Antifriz Konulduktan 1 Hafta Sonra P0AA6 Veren Hyundai Ioniq 5 (BSC Sıvısı)",
                Vehicle = "Hyundai Ioniq 5 / Kia EV6 (800V e-GMP Platformu — Bölüm 23)",
                ChapterNumber = 23,
                Complaint = "Radyatör hortumu değişimi yapan özel bir serviste batarya soğutma devresine normal organik yeşil antifriz eklenen araç, 1 hafta sonra P0AA6 (İzolasyon Kaçağı) ve 'Check Electric Vehicle System' uyarısı verip kendini kilitledi.",
                Cause = "800V e-GMP batarya soğutma devresi, elektriksel kısa devre riskini önlemek için iletkenliği < 5 µS/cm olan özel dielektrik Mavi BSC (Low-Conductivity) sıvısı kullanır. Servisin eklediği normal antifriz (> 2.500 µS/cm iletkenlik!) batarya plakalarındaki mikro sızdırmazlık noktalarında ve sensör uçlarında elektroliz yaratarak HV izolasyonunu 0.3 MΩ seviyesine düşürmüştü.",
                Correction = "Tüm batarya soğutma devresi saf deiyonize su ile 3 kez yıkandı, iletkenlik < 5 µS/cm seviyesine düşene kadar durulandı ve vakum dolum cihazıyla orijinal fabrika Mavi BSC-1 düşük iletkenlikli soğutma sıvısı basıldı; izolasyon > 500 MΩ seviyesine geri döndü.",
                TechnicalLesson = "Düşük iletkenlikli BSC soğutma sıvısı kullanan EV'lere ASLA standart market antifrizi veya çeşme suyu eklenmez!"
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-15",
                Title = "Vaka 15: 2 Günde 12V Aküsü Biten EV'de Uyku Modu İhmali (Sigorta mV Testi ile Şarj Modülü Kaçağı)",
                Vehicle = "Tam Elektrikli SUV — 2024 (12V Enerji Yönetimi & CAN Uyku)",
                ChapterNumber = 9,
                Complaint = "Müşteri 2 kez sıfır 12V akü değiştirmesine rağmen aracın hafta sonu 2 gün yatınca sabah tamamen ölü (kapılar açılmıyor) kaldığından şikayetçiydi.",
                Cause = "Önceki tamirci 12V eksi kutup başını söküp araya ampermetre koyduğu için araç her seferinde 15 dakika boyunca tüm CAN ağını uyandırıp normal akım (2.5A) gösteriyor ve gerçek arızayı saklıyordu. Teknisyen aküyü sökmeden kaputu/kapıları kilitleyip 45 dk bekledikten sonra tüm mini sigortalar üzerinden mV düşümü ölçtü; Charge Port Door / Telematik sigortasında 1.4 mV (~180 mA kaçak) tespit edildi! Su alan şarj kapağı sensörü modüle sürekli 'kapak açıldı' sinyali gönderip aracı uykudan uyandırıyordu.",
                Correction = "Arızalı şarj kapağı switch/modülü değiştirildi; 45 dakika uyku sonrası ana 12V parazitik çekiş 22 mA'e (0.022 A) düştü.",
                TechnicalLesson = "EV'lerde parazitik 12V akım kaçağı ASLA akü kutup başı sökülerek aranmaz; kapılar kilitlenip 45 dk uyku beklenir ve sigortalar üzerinden mV düşümü okunur."
            });

            cases.Add(new CaseStudyInfo
            {
                Id = "CASE-16",
                Title = "Vaka 16: 80 km/s Hızda Tramvay Gibi Öten Tahrik Ünitesi (EDM Rulman Erozyonu & Şaft Keçesi)",
                Vehicle = "Tesla Model S / Renault Zoe Tahrik Motoru (Bölüm 11)",
                ChapterNumber = 11,
                Complaint = "Müşteri 70–90 km/s arasında aracın içini dolduran, elektrikli tramvay veya uçak türbinine benzer tiz bir uğultudan şikayet etti; tekerlek rulmanları değişmesine rağmen ses kesilmedi.",
                Cause = "Steteskopla yapılan kontrolde sesin tekerlek poryasından değil doğrudan tahrik motoru rotor rulmanlarından geldiği görüldü. Sökülen motor incelendiğinde, aşınan şaft topraklama fırçası (Shaft Grounding Brush) yüzünden invertörün yüksek frekanslı PWM ortak mod akımlarının rotor rulmanı bilyelerinden geçerek iç bilezikte 'EDM Fluting (çamaşır tahtası oyukları)' açtığı tespit edildi.",
                Correction = "Arızalı rotor rulmanları hibrit seramik rulmanlarla (Si3N4) değiştirildi, yeni şaft topraklama halkası ve PTFE rotor şaft keçesi takıldı; uğultu tamamen kesildi.",
                TechnicalLesson = "Gazdan ayağı çekince değişmeyen, hıza bağlı tiz elektrik motoru uğultularında tekerlek rulmanı dışında mutlaka EDM mil akımı rulman erozyonu kontrol edilmelidir."
            });
        }
    }
}
