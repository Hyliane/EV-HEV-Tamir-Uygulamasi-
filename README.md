<div align="center">

# ⚡ EV & HEV Stüdyo
### Elektrikli, Hibrit ve Yakıt Hücreli Araçlar İçin İnteraktif Eğitim, Arıza Teşhis Simülatörü & Atölye Rehberi

![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20HTML5%20Web-2563EB?style=for-the-badge)
![Tech](https://img.shields.io/badge/Altyap%C4%B1-C%23%20WinForms%20%2B%20Vanilla%20JS-0D9488?style=for-the-badge)
![Offline](https://img.shields.io/badge/%C3%87al%C4%B1%C5%9Fma-%25100%20%C3%87evrimd%C4%B1%C5%9F%C4%B1%20%26%20Kurulumsuz-059669?style=for-the-badge)
![Theme](https://img.shields.io/badge/Tema-Ayd%C4%B1nl%C4%B1k%20%26%20Gece%20Modu-475569?style=for-the-badge)

**Yüksek gerilim (HV) güvenliğinden canlı 14 blok batarya analizine, tıklanabilir devre şemasından sanal arıza bulma oyununa kadar atölyede ve sınıfta tek ekranda uzmanlaşın.**

[🚀 Hızlı Başlangıç](#-h%C4%B1zl%C4%B1-ba%C5%9Flang%C4%B1%C3%A7) • [🧩 Tüm Modüller](#-neler-var-mod%C3%BCller-ve-veri-kapsam%C4%B1) • [🛡️ SHA-256 & VirusTotal](#%EF%B8%8F-g%C3%BCvenlik-sha-256-do%C4%9Frulama--virustotal) • [🌐 Web Stüdyo](#-github-pages-ile-%C3%BCcretsiz-canl%C4%B1-yay%C4%B1n) • [⚠️ HV Uyarı](#%EF%B8%8F-y%C3%BCksek-gerilim-hv-g%C3%BCvenlik-ve-e%C4%9Fitim-uyar%C4%B1s%C4%B1)

</div>

---

## ✨ Neden EV & HEV Stüdyo?

Elektrikli ve hibrit taşıtların arıza tespiti klasik mekanik araçlardan tamamen farklıdır; yanlış bir sıvı, hatalı bir multimetre kademesi veya atlanan bir HV kilidi ciddi hasara yol açabilir. **EV & HEV Stüdyo** iki ayrı sürümle aynı veritabanını sunar:

- 🖥️ **Windows Masaüstü Uygulaması (`.exe`):** Ekstra runtime veya kurulum gerektirmeden doğrudan çalışır; canlı çizimli DSO osiloskop, animasyonlu eCVT gezegen dişli simülatörü ve gelişmiş laboratuvarlar içerir.
- 🌐 **HTML5 Web Stüdyo (`web_studyo/index.html`):** Hiçbir sunucu kurmadan doğrudan tarayıcıda çevrimdışı çalışır; GitHub Pages üzerinden tek tıkla paylaşılabilir.
- ☀️ **Okuma Dostu Çift Tema:** Uzun teknik okumalar için yorucu olmayan **Sade Aydınlık** ve atölye/akşam kullanımı için **Yumuşak Gece** modu arasında anında geçiş yapar.

---

## 🧩 Neler Var? (Modüller ve Veri Kapsamı)

| Modül | Kapsam | Atölyede / Eğitimde Ne Sağlar? |
| :--- | :---: | :--- |
| **📘 Sistemler Rehberi** | **24 Bölüm** | HV güvenlik, batarya kimyaları (NMC/LFP/LTO/Na-Ion), OBC/DCFC, eCVT, HVAC (POE/R744), UDS (ISO 14229) ve ECE-R100 |
| **⚙️ Parça Kataloğu** | **33 Parça** | Her bileşenin yeri, çalışma prensibi, iç yapısı, normal test değerleri, arıza belirtileri ve değişim adımları |
| **📡 Sensör Haritası** | **30 Sensör** | Tıklanabilir araç röntgen haritası, soket pin-out şeması ve DMM/DSO ölçüm prosedürü |
| **🎮 Sanal Arıza Oyunu** | **18 Vaka** | Süre ve puan kısıtı altında Göz/DTC/PID/DMM/Megohm/DSO ile kanıt toplayarak kök neden bulma |
| **📟 Canlı Tarama & Şema** | **14 Blok + 16 TP** | Yük altında 14 batarya bloğu & MG1/MG2 PID akışı + `TP1–TP16` düğümlerine problu sanal multimetre |
| **🔧 Tamir & 3C Vakalar** | **24 Rehber + 16 Vaka** | Onay kutulu adım adım atölye prosedürleri ve gerçek saha *Şikayet – Neden – Düzeltme* analizleri |
| **🚨 DTC Çözücü** | **25 Kod** | `P0AA6`, `P0A80`, `P0A2F`, `P0A3F`, `P0D58`, `U0100` gibi kodların alt kodları (INF) ve kesin çözümü |
| **📈 DSO & eCVT Sim** | **8 Dalga + 6 Mod** | Resolver, CAN-Bus, IGBT, OCV PWM, SAE J1772 sinyalleri ve animasyonlu eCVT güç akışı |
| **🧮 Hesaplayıcılar** | **8 Araç** | Batarya iç direnç (`ΔV/I`), HP/tork, `120F/p`, NEC `%125` EVSE, UN 3480 (`%30 SoC`), `C-Oranı`, stator mΩ |
| **🛡️ HV & UDS Laboratuvarı** | **2 İstasyon** | 4 adımlı HV güç kesme, Fluke 1587 Megohmmetre, UDS SID terminali ve `2.0 kPa` sızdırmazlık testi |
| **🎓 Sınav & Sözlük** | **60 Soru + 42 Terim** | ASE L3 ve ileri atölye sertifika deneme sınavı + anında açıklamalı teknik terimler sözlüğü |

---

## 📸 Ekran Görüntüleri

> [!TIP]
> GitHub'da bu `README.md` dosyasını **Edit** (kalem) simgesiyle açıp `Win + Shift + S` ile çektiğiniz uygulama ekran görüntülerini aşağıdaki alanlara sürükleyip bırakarak vitrini tamamlayabilirsiniz.

| Aydınlık Okuma & Mimari Şema | Canlı 14 Blok Tarama & HV Devre Şeması |
| :---: | :---: |
| *Buraya 24 Bölüm / Parça ekran görüntüsünü sürükleyin* | *Buraya Canlı Tarama / Tıklanabilir Şema görüntüsünü sürükleyin* |

| 30 Sensör Araç Haritası | Sanal Arıza Bulma Oyunu |
| :---: | :---: |
| *Buraya 30 Sensör Röntgen Haritası görüntüsünü sürükleyin* | *Buraya Sanal Arıza Oyunu görüntüsünü sürükleyin* |

---

## 🚀 Hızlı Başlangıç

### 1) Kurulumsuz Çalıştırma (Windows & Web)
- **Masaüstü:** Depodaki (veya **Releases** bölümündeki) `EV_HEV_Tamir_ve_Egitim_Merkezi.exe` dosyasına çift tıklamanız yeterlidir.
- **Tarayıcı (Web Stüdyo):** `web_studyo/index.html` dosyasını herhangi bir modern tarayıcıda açın.

### 2) Kaynak Koddan Derleme (Visual Studio Gerekmez)<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/4f5425b1-2626-46b5-98f7-5482dc03d368" />

Proje, Windows içinde hazır bulunan .NET Framework C# derleyicisi (`csc.exe`) ile tek komutla derlenir. Kök dizindeki **`Derle_ve_Calistir.bat`** dosyasına çift tıklayabilir veya PowerShell'de şu komutları kullanabilirsiniz:

```powershell
"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /out:"EV_HEV_Tamir_ve_Egitim_Merkezi.exe" /win32manifest:"src\app.manifest" /codepage:65001 /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "src\*.cs"
```

Sistem bütünlük testini ve Web Stüdyo veri (`data.js`) dışa aktarımını çalıştırmak için:

```powershell
.\EV_HEV_Tamir_ve_Egitim_Merkezi.exe --self-test
.\EV_HEV_Tamir_ve_Egitim_Merkezi.exe --export-only
```

### ⌨️ Masaüstü Klavye Kısayolları

| Kısayol | İşlev |
| :--- | :--- |
| `F1` – `F11` | Tüm 11 modül arasında anında geçiş |
| `Ctrl + F` | Tüm kitap, sensör, parça ve DTC kodlarında genel arama |
| `Ctrl + +` / `Ctrl + -` | Okuma alanı yazı boyutunu büyütme / küçültme |

---

## 🛡️ Güvenlik, SHA-256 Doğrulama & VirusTotal

Uygulamanın açık kaynaklı koddan üretilmiş temiz bir masaüstü yazılımı olduğunu doğrulayabilmeniz için **`AssemblyInfo.cs`** dosya kimlik bilgileri ve **`app.manifest`** (`asInvoker` — yönetici yetkisi istemeyen standart kullanıcı izni) derlemeye dahil edilmiştir.

| Doğrulama Alanı | Değer |
| :--- | :--- |
| **Dosya** | `EV_HEV_Tamir_ve_Egitim_Merkezi.exe` (`v1.0.0.0`) |
| **SHA-256 Özeti** | `0e86b2f3f6285a85f9f566f3f6bf4825910be9dc17dd9fc9defdd6031dbc6e33` |
| **VirusTotal Raporu** | [![VirusTotal](https://img.shields.io/badge/VirusTotal-SHA--256%20Raporunu%20G%C3%B6r-394EFF?style=flat-square&logo=virustotal)](https://www.virustotal.com/gui/file/0e86b2f3f6285a85f9f566f3f6bf4825910be9dc17dd9fc9defdd6031dbc6e33) |

İndirdiğiniz `.exe` dosyasının birebir aynı dosya olduğunu Windows PowerShell üzerinden şu komutla doğrulayabilirsiniz:

```powershell
Get-FileHash .\EV_HEV_Tamir_ve_Egitim_Merkezi.exe -Algorithm SHA256
```

> [!NOTE]
> **Windows SmartScreen Hakkında:** Ticari **EV Kod İmzalama (Code Signing)** sertifikası olmayan tüm açık kaynaklı `.exe` dosyalarında Windows Defender SmartScreen ilk açılışta *"Windows bilgisayarınızı korudu / Tanınmayan uygulama"* uyarısı gösterebilir. Şüphe duymadan çalıştırmak için:
> 1. Yukarıdaki **VirusTotal** bağlantısından SHA-256 tarama sonucunu kontrol edin *(ilk yüklemede raporu görünür kılmak için [virustotal.com](https://www.virustotal.com/)'a yeni `.exe` dosyasını bir kez yüklemeniz yeterlidir)*,
> 2. Veya doğrudan **`src/`** içindeki açık kaynak kodları inceleyip **`Derle_ve_Calistir.bat`** ile kendi bilgisayarınızda sıfırdan derleyin,
> 3. Ya da hiçbir `.exe` çalıştırmadan tarayıcı üzerinden **`web_studyo/index.html`** sürümünü kullanın.

---

## 🌐 GitHub Pages ile Ücretsiz Canlı Yayın

Bu deponun web arayüzünü (`web_studyo`) kendi adresinizde canlı demo olarak yayınlamak için:
1. GitHub'da **Settings → Pages** menüsüne gidin.
2. **Source** alanını `Deploy from a branch`, **Branch** seçimini `main` ve `/(root)` olarak kaydedin.
3. Kısa süre içinde canlı adresiniz hazır olur:  
   `https://<kullanici-adin>.github.io/<repo-adin>/web_studyo/`

---

## 📁 Proje Klasör Yapısı

```text
├── src/                                  # C# (.NET Framework 4.0) WinForms kaynak kodları
│   ├── AssemblyInfo.cs & app.manifest    # Sürüm kimliği ve yönetici izni istemeyen Windows manifesti
│   ├── AppTheme.cs                       # Aydınlık/Gece tema motoru, kartlar ve okuyucu tipografisi
│   ├── MainForm.cs                       # Sol navigasyonlu ana pencere ve genel arama
│   ├── ChaptersData*.cs / PartsData.cs   # 24 Bölüm ve 33 Parça veri tabanları
│   ├── SensorsDataAndPanel.cs            # 30 Sensör verisi ve tıklanabilir röntgen haritası
│   ├── RepairsAndCasesData.cs            # 24 Tamir rehberi ve 16 3C saha vakası
│   ├── DtcsAndExamsData.cs               # 25 DTC kodu, 60 sınav sorusu ve 42 terim sözlük
│   ├── FaultFindingGamePanel.cs          # 18 vakalı Sanal Arıza Bulma Oyunu
│   ├── InteractiveScanAndSchematicPanel.cs # 14 Blok Tarama & Tıklanabilir TP1-TP16 HV Şema
│   ├── CalculatorsAndLabPanel.cs         # 8 Mühendislik hesaplayıcı + HV/UDS/Sızdırmazlık Lab
│   ├── SimulatorsPanel.cs                # Vektörel sistem şemaları, DSO osiloskop & eCVT simülatörü
│   └── WebStudioExporter.cs              # Masaüstü verisini web_studyo/data.js olarak dışa aktarır
├── web_studyo/                           # Çevrimdışı HTML5 Web Stüdyo arayüzü ve veri dosyası
├── Derle_ve_Calistir.bat                 # Tek tıkla derleme ve başlatma betiği
└── README.md
```

---

## ⚠️ Yüksek Gerilim (HV) Güvenlik ve Eğitim Uyarısı
<img width="1828" height="1075" alt="image" src="https://github.com/user-attachments/assets/399239cf-6bba-4e31-837b-d815c21bacae" />
<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/3cc5b25c-5953-4148-ac22-ca4ee21e9cb5" />
<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/8a0c4309-843e-4721-a8ae-a84ccf2b28e1" />
<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/f2e51eb7-4276-4984-9fa2-b2d92291bfa6" />





> [!WARNING]
> Bu uygulama yalnızca **eğitim, arıza teşhis mantığı ve referans** amaçlıdır. Elektrikli ve hibrit taşıtlardaki yüksek gerilim sistemleri (`>60V DC` / `>30V AC`) ölümcül elektrik çarpması ve ark parlaması riski taşır. Gerçek araç müdahalelerinde daima üreticinin resmi servis kılavuzu, **Sınıf 0 (1000V)** sertifikalı KKD ekipmanları, **Live-Dead-Live** doğrulaması ve geçerli yetkinlik standartları esas alınmalıdır.
