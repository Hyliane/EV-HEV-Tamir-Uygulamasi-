using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EvHevMasterApp
{
    // 1. ÖZEL TEKNİK ŞEMA ÇİZİCİ KONTROL (Tema Uyumlu Vektörel GDI+ Mimari Şema)
    public class TechnicalDiagramControl : Panel
    {
        private string _diagramType = "HV_SAFETY";
        private string _title = "Teknik Sistem Şeması";

        public TechnicalDiagramControl()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.BackColor = AppTheme.BgSurface;
            this.Height = 195;
        }

        public void SetDiagram(string diagramType, string title)
        {
            _diagramType = diagramType ?? "HV_SAFETY";
            _title = title ?? "Teknik Sistem Şeması";
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int w = this.Width;
            int h = this.Height;
            if (w < 40 || h < 40) return;

            using (SolidBrush bg = new SolidBrush(AppTheme.BgSurface))
            {
                g.FillRectangle(bg, 0, 0, w, h);
            }

            // Üst Başlık Şeridi
            using (SolidBrush headerBrush = new SolidBrush(AppTheme.BgSubtle))
            {
                g.FillRectangle(headerBrush, 1, 1, w - 2, 28);
            }
            using (Pen sep = new Pen(AppTheme.Border, 1f))
            {
                g.DrawLine(sep, 1, 29, w - 2, 29);
                g.DrawRectangle(sep, 0, 0, w - 1, h - 1);
            }

            using (Font fHeader = new Font("Segoe UI", 8.8f, FontStyle.Bold))
            using (SolidBrush bAccent = new SolidBrush(AppTheme.Accent))
            using (SolidBrush bText = new SolidBrush(AppTheme.TextPrimary))
            {
                g.DrawString("⚡ TEKNİK MİMARİ ŞEMA:", fHeader, bAccent, 12, 6);
                g.DrawString(_title, fHeader, bText, new RectangleF(195, 6, Math.Max(100, w - 210), 20));
            }

            Rectangle area = new Rectangle(14, 36, Math.Max(600, w - 28), h - 44);
            DrawSchematicByType(g, area, _diagramType);
        }

        private void DrawBox(Graphics g, int x, int y, int w, int h, Color fill, Color border, string title, string sub1, string sub2 = "")
        {
            using (SolidBrush bFill = new SolidBrush(fill))
            using (Pen pBorder = new Pen(border, 1.8f))
            using (SolidBrush topStripe = new SolidBrush(border))
            {
                g.FillRectangle(bFill, x, y, w, h);
                g.FillRectangle(topStripe, x, y, w, 3);
                g.DrawRectangle(pBorder, x, y, w, h);
            }
            using (Font fTitle = new Font("Segoe UI", 8.3f, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 7.6f, FontStyle.Regular))
            using (SolidBrush bTitle = new SolidBrush(AppTheme.TextPrimary))
            using (SolidBrush bSub = new SolidBrush(AppTheme.TextBody))
            {
                g.DrawString(title, fTitle, bTitle, x + 7, y + 6);
                if (!string.IsNullOrEmpty(sub1)) g.DrawString(sub1, fSub, bSub, x + 7, y + 25);
                if (!string.IsNullOrEmpty(sub2)) g.DrawString(sub2, fSub, bSub, x + 7, y + 41);
            }
        }

        private void DrawArrow(Graphics g, int x1, int y1, int x2, int y2, Color c, float width, string label = "")
        {
            using (Pen p = new Pen(c, width))
            {
                p.CustomEndCap = new AdjustableArrowCap(4, 4);
                g.DrawLine(p, x1, y1, x2, y2);
            }
            if (!string.IsNullOrEmpty(label))
            {
                using (Font f = new Font("Segoe UI", 7.3f, FontStyle.Bold))
                using (SolidBrush b = new SolidBrush(c))
                {
                    g.DrawString(label, f, b, (x1 + x2) / 2 - 24, Math.Min(y1, y2) - 16);
                }
            }
        }

        private void DrawSchematicByType(Graphics g, Rectangle r, string type)
        {
            Color hvOrange = AppTheme.HvOrange;
            Color accent = AppTheme.Accent;
            Color teal = AppTheme.Teal;
            Color green = AppTheme.Success;
            Color warn = AppTheme.Warning;
            Color cardBg = AppTheme.BgSubtle;

            int yMid = r.Top + r.Height / 2;

            if (type == "HV_SAFETY" || type == "HV_BATTERY_BMS")
            {
                DrawBox(g, r.Left, r.Top + 10, 155, 122, cardBg, hvOrange, "HV BATARYA PAKETİ", "• 201.6V - 800V DC", "• Servis Fişi (MSD) + Sigorta\n• BMS (SOC %40-%80)\n• Maks Blok Farkı: 0.3V");
                DrawBox(g, r.Left + 185, r.Top + 10, 175, 122, cardBg, warn, "3 SMR ÖN ŞARJ DEVRESİ", "• SMR1 (+): Pozitif Kontaktör", "• SMR3: Ön Şarj + Direnç (30Ω)\n• SMR2 (-): Negatif Kontaktör\n• Kapasitör Ark Koruması");
                DrawBox(g, r.Left + 390, r.Top + 10, 175, 122, cardBg, accent, "İNVERTÖR / KONVERTÖR", "• Kapasitör (10 dk Deşarj!)", "• Boost: 201V -> 650V DC\n• DC-DC: HV -> 14.0V (100A)\n• Kapak HVIL Anahtarı");
                DrawBox(g, r.Left + 595, r.Top + 10, 175, 122, cardBg, green, "CAT III 1000V & LOI TEST", "• Sınıf 0 Eldiven (1000V AC)", "• Live-Dead-Live 0V Testi\n• Fluke 1587 Megohmmetre\n• Şasi İzolasyon: > 1.0 MΩ");

                DrawArrow(g, r.Left + 155, yMid - 14, r.Left + 185, yMid - 14, hvOrange, 2.8f, "HV+");
                DrawArrow(g, r.Left + 360, yMid - 14, r.Left + 390, yMid - 14, hvOrange, 2.8f, "Turuncu");
                DrawArrow(g, r.Left + 565, yMid - 14, r.Left + 595, yMid - 14, green, 2.5f, "Test");
                using (Pen pHvil = new Pen(warn, 1.5f) { DashStyle = DashStyle.Dash })
                {
                    g.DrawLine(pHvil, r.Left + 80, r.Bottom - 8, r.Left + 480, r.Bottom - 8);
                }
                using (Font f = new Font("Segoe UI", 7.6f, FontStyle.Bold))
                using (SolidBrush b = new SolidBrush(AppTheme.WarningText))
                {
                    g.DrawString("HVIL (Güvenlik Kilit Döngüsü - 5V/12V): Servis Fişi veya İnvertör Kapağı açılırsa SMR'leri anında açar!", f, b, r.Left + 85, r.Bottom - 22);
                }
            }
            else if (type == "ECVT_PLANETARY" || type == "HYBRID_TYPES")
            {
                DrawBox(g, r.Left, r.Top + 14, 165, 115, cardBg, warn, "GÜNEŞ DİŞLİSİ (SUN)", "Bağlı: MG1 (Jeneratör)", "• ICE'yi ~1000 RPM başlatır\n• HV Bataryayı şarj eder\n• eCVT dişli oranını ayarlar");
                DrawBox(g, r.Left + 195, r.Top + 14, 175, 115, cardBg, hvOrange, "GEZEGEN TAŞIYICI (CARRIER)", "Bağlı: ICE (Benzinli Motor)", "• Burulma Damperi ile bağlı\n• Atkinson Çevrimi (13:1)\n• Gücü MG1 ve Tekerleğe böler");
                DrawBox(g, r.Left + 400, r.Top + 14, 175, 115, cardBg, accent, "HALKA DİŞLİ (RING GEAR)", "Bağlı: MG2 & TEKERLEKLER", "• Ana Elektrik Tahrik Motoru\n• Rejeneratif Frenleme Yapar\n• Geri Vites: MG2 Ters Döner!");
                DrawBox(g, r.Left + 605, r.Top + 14, 165, 115, cardBg, green, "YAĞLAMA & MGR (AWD)", "Sıvı: Toyota ATF WS", "• Ford: Mercon LV (Yalıtkan!)\n• 3. Motor (MGR): Arka Aks\n• Şaftsız E-Four AWD sağlar");
                DrawArrow(g, r.Left + 165, yMid, r.Left + 195, yMid, warn, 2.5f);
                DrawArrow(g, r.Left + 370, yMid, r.Left + 400, yMid, hvOrange, 2.5f);
                DrawArrow(g, r.Left + 575, yMid, r.Left + 605, yMid, accent, 2.5f);
            }
            else if (type == "CAN_AND_IGBT" || type == "DSO_WAVEFORMS")
            {
                DrawBox(g, r.Left, r.Top + 12, 180, 118, cardBg, accent, "OBD-II DLC (PIN 6 & 14)", "• Pin 6 = CAN-H (Yüksek)", "• Pin 14 = CAN-L (Düşük)\n• Pin 16 = 12V B+ Besleme\n• Pin 4 & 5 = Şasi Toprak");
                DrawBox(g, r.Left + 205, r.Top + 12, 185, 118, cardBg, green, "SONLANDIRMA DİRENÇLERİ", "• Uç 1 (PCM): 120 Ohm", "• Uç 2 (HV ECU): 120 Ohm\n• Paralel Toplam = 60 Ohm!\n• (120 Ω çıkarsa hat kopuk!)");
                DrawBox(g, r.Left + 415, r.Top + 12, 180, 118, cardBg, warn, "CAN C (500 kbps) SİNYALİ", "• Resesif (Pasif): 2.5V / 2.5V", "• Dominant CAN-H = 3.5V\n• Dominant CAN-L = 1.5V\n• Toplam: 3.5V + 1.5V = 5.0V");
                DrawBox(g, r.Left + 620, r.Top + 12, 155, 118, cardBg, hvOrange, "DSO OSİLOSKOP AYARI", "• Motor/CAN/Resolver: 2ms/div", "• Sensörler: 5 ms/div\n• AC Kuplaj: Ripple ölçer\n• 5V Sıçrama = Açık Devre");
                DrawArrow(g, r.Left + 180, yMid, r.Left + 205, yMid, accent, 2.5f);
                DrawArrow(g, r.Left + 390, yMid, r.Left + 415, yMid, green, 2.5f);
                DrawArrow(g, r.Left + 595, yMid, r.Left + 620, yMid, warn, 2.5f);
            }
            else if (type == "CHARGING_J1772" || type == "EVSE_NEMA_NEC")
            {
                DrawBox(g, r.Left, r.Top + 12, 180, 118, cardBg, warn, "EVSE & NEMA PRİZ (NEC %125)", "• NEMA 14-50 (4 Telli 50A)", "• 40A EVSE -> 50A Kesici\n• 48A EVSE -> 60A Sabit Kablo\n• NEMA 10-30 YASAKTIR!");
                DrawBox(g, r.Left + 205, r.Top + 12, 185, 118, cardBg, accent, "SAE J1772 (5 PİNLİ FİŞ)", "• L1, L2/N ve Toprak (En Uzun)", "• Proximity (PP): 150Ω / 480Ω\n• Control Pilot (CP): 1kHz PWM\n• +12V -> +9V -> +6V (Şarj)");
                DrawBox(g, r.Left + 415, r.Top + 12, 180, 118, cardBg, green, "ARAÇ İÇİ ŞARJ (OBC)", "• Seviye 1 (120V): 2-5 mil/sa", "• Seviye 2 (240V): ~25 mil/sa\n• AC'yi HV DC'ye dönüştürür\n• Tüketim: ~30 kWh / 100 mil");
                DrawBox(g, r.Left + 620, r.Top + 12, 155, 118, cardBg, hvOrange, "SEVİYE 3 (DCFC - 480V)", "• CCS Combo / CHAdeMO / NACS", "• OBC'yi tamamen ATLAR!\n• Doğrudan HV Aküye DC basar\n• <30 dakikada %80 Şarj");
                DrawArrow(g, r.Left + 180, yMid, r.Left + 205, yMid, warn, 2.5f, "240V AC");
                DrawArrow(g, r.Left + 390, yMid, r.Left + 415, yMid, accent, 2.5f, "J1772");
                DrawArrow(g, r.Left + 595, yMid, r.Left + 620, yMid, hvOrange, 2.5f, "DCFC");
            }
            else if (type == "INVERTER_MOTOR_RESOLVER")
            {
                DrawBox(g, r.Left, r.Top + 12, 175, 118, cardBg, hvOrange, "BOOST & 6-IGBT İNVERTÖR", "• Boost: 201V -> 650V DC", "• 6 Adet IGBT + 6 Diyot\n• Hız = Frekans (Hz)\n• Şablonla Termal Gres!");
                DrawBox(g, r.Left + 200, r.Top + 12, 185, 118, cardBg, accent, "3 FAZLI MOTOR (IPM / ACIM)", "• U, V, W Stator Sargıları", "• RPM = (120 × F) / p\n• 0-1500 RPM: Sabit Maks Tork\n• Stator: 14.1 - 17.9 mΩ (20°C)");
                DrawBox(g, r.Left + 410, r.Top + 12, 180, 118, cardBg, green, "RESOLVER KONUM SENSÖRÜ", "• F13 ↔ F14 (6 Pin ≤ 1.0 Ω)", "• Pin 2-5 Uyarma: 8 - 15 Ω\n• Pin 1-8 & 6-7: 20 - 35 Ω\n• DSO: 2 ms/div, 500 mV/div");
                DrawBox(g, r.Left + 615, r.Top + 12, 160, 118, cardBg, teal, "DC-DC KONVERTÖR (14V)", "• Alternatörün yerini alır", "• HV DC -> 14.0-14.4V DC\n• Maks Akım: ~100 Amper\n• DTC: P3125 / P0A08-P0A13");
                DrawArrow(g, r.Left + 175, yMid, r.Left + 200, yMid, hvOrange, 2.8f, "U-V-W");
                DrawArrow(g, r.Left + 385, yMid, r.Left + 410, yMid, accent, 2.5f, "Rotor");
                DrawArrow(g, r.Left + 590, yMid, r.Left + 615, yMid, green, 2.5f, "14.2V");
            }
            else if (type == "UDS_ECER100_RESCUE")
            {
                DrawBox(g, r.Left, r.Top + 12, 180, 118, cardBg, accent, "UDS ISO 14229 & OBD-II", "• OBD-II: Mod $01 - $0A", "• SID 0x10 Oturum | 0x27 Güvenlik\n• SID 0x22 DID Oku | 0x31 Rutin\n• SID 0x19 DTC | 0x34/0x36 Flash");
                DrawBox(g, r.Left + 205, r.Top + 12, 185, 118, cardBg, hvOrange, "ECE-R100 & BDU PYRO-FUSE", "• HV: >60V DC / >30V AC", "• Kaza: ≤0.2 Joule & ≤5L Sıvı\n• Eşpotansiyel: <0.1 Ω (100mΩ)\n• Pyro-Fuse: 1-2 ms Bara Kesme");
                DrawBox(g, r.Left + 415, r.Top + 12, 180, 118, cardBg, green, "2.0 kPa SIZDIRMAZLIK & PİN", "• Batarya Testi: 2.0 kPa / 60sn", "• P0A2F Stator: 14.1-17.9 mΩ\n• P0A3F Resolver: 20-35 / 8-15Ω\n• P3302 Modül: 5.0V - 8.5V");
                DrawBox(g, r.Left + 620, r.Top + 12, 155, 118, cardBg, warn, "KURTARMA & YANGIN", "• Yalnızca Flatbed Çekici!", "• Teker dönerse Zıt-EMK üretir!\n• >60°C Termal Kaçış (Runaway)\n• Bol Su + Bridgehill Battaniye");
                DrawArrow(g, r.Left + 180, yMid, r.Left + 205, yMid, accent, 2.5f, "CAN/UDS");
                DrawArrow(g, r.Left + 390, yMid, r.Left + 415, yMid, hvOrange, 2.5f, "<0.1 Ω");
                DrawArrow(g, r.Left + 595, yMid, r.Left + 620, yMid, green, 2.5f, "Güvenlik");
            }
            else
            {
                DrawBox(g, r.Left, r.Top + 12, 180, 118, cardBg, hvOrange, "ATKINSON & VVT SİSTEMİ", "• Emme valfi geç kapanır", "• Sıkıştırma 9:1 / Genleşme 13:1\n• OCV %50 PWM = Sabit Tutma\n• Bakım Modu: 2xP - 2xN - 2xP");
                DrawBox(g, r.Left + 200, r.Top + 12, 185, 118, cardBg, accent, "REJENERATİF FREN & EPS", "• Kinetik Enerji = Hızın Karesi!", "• 30->60 MPH = 4 Kat Enerji\n• >0.2G Fren Lambası Yanar\n• Pad Service Mode & SAS Kalib.");
                DrawBox(g, r.Left + 405, r.Top + 12, 180, 118, cardBg, green, "HV KLİMA (POE) & FCEV", "• Yalnızca Yalıtkan POE Yağı!", "• PAG Yağı İletkendir (P0AA6)\n• PEM Hücre = 0.6-0.7V DC\n• Hidrojen Tankı: 10.000 PSI");
                DrawBox(g, r.Left + 605, r.Top + 12, 170, 118, cardBg, teal, "ADAS & OTONOM (J3016)", "• Seviye 1: Tek Kontrol", "• Seviye 2: ACC + LKA Birlikte\n• 77GHz Radar, LiDAR, Kamera\n• Statik & Dinamik Kalibrasyon");
                DrawArrow(g, r.Left + 180, yMid, r.Left + 200, yMid, hvOrange, 2f);
                DrawArrow(g, r.Left + 385, yMid, r.Left + 405, yMid, accent, 2f);
                DrawArrow(g, r.Left + 585, yMid, r.Left + 605, yMid, green, 2f);
            }
        }
    }

    // 2. CANLI ANİMASYONLU DSO OSİLOSKOP VE eCVT PLANET DİŞLİ SİMÜLATÖRÜ
    public class LiveSimulatorsControl : Panel
    {
        private Timer _timer;
        private double _phase = 0;

        private ComboBox _cmbWaveform;
        private ComboBox _cmbTimeBase;
        private ComboBox _cmbVoltDiv;
        private ComboBox _cmbCoupling;
        private TrackBar _trkDutyOrFreq;
        private Label _lblSliderTitle;
        private Button _btnFreeze;
        private bool _isFrozen = false;

        private ComboBox _cmbDriveMode;
        private double _sunAngle = 0;
        private double _carrierAngle = 0;
        private double _ringAngle = 0;

        private Panel _dsoCanvas;
        private Panel _ecvtCanvas;

        public LiveSimulatorsControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = AppTheme.BgCanvas;
            BuildUi();

            _timer = new Timer();
            _timer.Interval = 35;
            _timer.Tick += (s, e) =>
            {
                if (!this.Visible) return;
                if (!_isFrozen)
                {
                    _phase += 0.14;
                    if (_phase > Math.PI * 200) _phase = 0;
                    _dsoCanvas.Invalidate();
                }
                UpdateGearAngles();
                _ecvtCanvas.Invalidate();
            };
            _timer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
                _timer = null;
            }
            base.Dispose(disposing);
        }

        private void BuildUi()
        {
            TableLayoutPanel split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = AppTheme.BgCanvas,
                Padding = new Padding(0)
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));

            // SOL PANEL: CANLI DSO OSİLOSKOP LABORATUVARI
            CardPanel leftPanel = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = AppTheme.Accent,
                Padding = new Padding(12),
                Margin = new Padding(0, 0, 6, 0)
            };

            Panel dsoControls = new Panel { Dock = DockStyle.Top, Height = 118, BackColor = AppTheme.BgSubtle };
            Label lblDsoTitle = new Label
            {
                Text = "📈 DİJİTAL DEPOLAMALI OSİLOSKOP (DSO) SİMÜLATÖRÜ",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = AppTheme.Accent,
                Location = new Point(10, 8),
                AutoSize = true
            };

            Label l1 = new Label { Text = "Sinyal Seçimi:", ForeColor = AppTheme.TextBody, Location = new Point(10, 35), AutoSize = true, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
            _cmbWaveform = new ComboBox { Location = new Point(98, 32), Width = 285, DropDownStyle = ComboBoxStyle.DropDownList };
            AppTheme.StyleComboBox(_cmbWaveform);
            _cmbWaveform.Items.AddRange(new object[]
            {
                "1. 3 Fazlı Elektrik Motoru Stator Akımı (U - V - W)",
                "2. Resolver Motor Konum Sensörü (Uyarma + Sinüs + Kosinüs)",
                "3. CAN Bus (CAN-H 3.5V & CAN-L 1.5V - Normal)",
                "4. CAN Bus ARIZASI (CAN-H Şasiye Kısa Devre)",
                "5. VVT Yağ Kontrol Valfi (OCV PWM Görev Döngüsü)",
                "6. ECT Sıcaklık Sensörü Kesintisi (Glitch 5V / 0V)",
                "7. DC-DC Konvertör 14.2V Çıkışı ve AC Ripple",
                "8. SAE J1772 Control Pilot (1 kHz PWM El Sıkışma)"
            });
            _cmbWaveform.SelectedIndex = 0;

            _btnFreeze = new Button
            {
                Text = "⏸ DONDUR (HOLD)",
                Location = new Point(392, 30),
                Size = new Size(135, 28),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };
            AppTheme.StyleButton(_btnFreeze, ButtonVariant.Primary);
            _btnFreeze.Click += (s, e) =>
            {
                _isFrozen = !_isFrozen;
                _btnFreeze.Text = _isFrozen ? "▶ DEVAM ET (RUN)" : "⏸ DONDUR (HOLD)";
                AppTheme.StyleButton(_btnFreeze, _isFrozen ? ButtonVariant.Success : ButtonVariant.Primary);
            };

            Label l2 = new Label { Text = "Zaman:", ForeColor = AppTheme.TextSecondary, Location = new Point(10, 68), AutoSize = true, Font = new Font("Segoe UI", 8.2f, FontStyle.Bold) };
            _cmbTimeBase = new ComboBox { Location = new Point(58, 64), Width = 88, DropDownStyle = ComboBoxStyle.DropDownList };
            AppTheme.StyleComboBox(_cmbTimeBase);
            _cmbTimeBase.Items.AddRange(new object[] { "1 ms/div", "2 ms/div", "5 ms/div", "10 ms/div" });
            _cmbTimeBase.SelectedIndex = 1;

            Label l3 = new Label { Text = "Gerilim:", ForeColor = AppTheme.TextSecondary, Location = new Point(154, 68), AutoSize = true, Font = new Font("Segoe UI", 8.2f, FontStyle.Bold) };
            _cmbVoltDiv = new ComboBox { Location = new Point(206, 64), Width = 92, DropDownStyle = ComboBoxStyle.DropDownList };
            AppTheme.StyleComboBox(_cmbVoltDiv);
            _cmbVoltDiv.Items.AddRange(new object[] { "500 mV/div", "1 V/div", "2 V/div", "5 V/div" });
            _cmbVoltDiv.SelectedIndex = 1;

            Label l4 = new Label { Text = "Kuplaj:", ForeColor = AppTheme.TextSecondary, Location = new Point(306, 68), AutoSize = true, Font = new Font("Segoe UI", 8.2f, FontStyle.Bold) };
            _cmbCoupling = new ComboBox { Location = new Point(352, 64), Width = 128, DropDownStyle = ComboBoxStyle.DropDownList };
            AppTheme.StyleComboBox(_cmbCoupling);
            _cmbCoupling.Items.AddRange(new object[] { "DC Kuplaj (Tam)", "AC Kuplaj (Ripple)" });
            _cmbCoupling.SelectedIndex = 0;

            _lblSliderTitle = new Label { Text = "Frekans / PWM Görev Döngüsü (%50):", ForeColor = AppTheme.AccentText, Location = new Point(10, 94), AutoSize = true, Font = new Font("Segoe UI", 8.2f, FontStyle.Bold) };
            _trkDutyOrFreq = new TrackBar { Location = new Point(235, 90), Size = new Size(280, 24), Minimum = 0, Maximum = 100, Value = 50, TickFrequency = 10 };
            _trkDutyOrFreq.ValueChanged += (s, e) =>
            {
                _lblSliderTitle.Text = string.Format("Frekans / PWM Görev Döngüsü (%{0}):", _trkDutyOrFreq.Value);
                _dsoCanvas.Invalidate();
            };

            dsoControls.Controls.AddRange(new Control[] { lblDsoTitle, l1, _cmbWaveform, _btnFreeze, l2, _cmbTimeBase, l3, _cmbVoltDiv, l4, _cmbCoupling, _lblSliderTitle, _trkDutyOrFreq });

            _dsoCanvas = new DoubleBufferedCanvas { Dock = DockStyle.Fill };
            _dsoCanvas.Paint += PaintDsoCanvas;

            leftPanel.Controls.Add(_dsoCanvas);
            leftPanel.Controls.Add(dsoControls);

            // SAĞ PANEL: CANLI eCVT PLANET DİŞLİ VE GÜÇ AKIŞ SİMÜLATÖRÜ
            CardPanel rightPanel = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = AppTheme.Teal,
                Padding = new Padding(12),
                Margin = new Padding(6, 0, 0, 0)
            };

            Panel ecvtControls = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = AppTheme.BgSubtle };
            Label lblEcvtTitle = new Label
            {
                Text = "⚙️ eCVT GEZEGEN (PLANET) DİŞLİ & HİBRİT GÜÇ AKIŞI",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = AppTheme.Teal,
                Location = new Point(10, 8),
                AutoSize = true
            };
            Label lMode = new Label { Text = "Sürüş Modu:", ForeColor = AppTheme.TextBody, Location = new Point(10, 39), AutoSize = true, Font = new Font("Segoe UI", 8.8f, FontStyle.Bold) };
            _cmbDriveMode = new ComboBox { Location = new Point(98, 36), Width = 385, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, DropDownStyle = ComboBoxStyle.DropDownList };
            AppTheme.StyleComboBox(_cmbDriveMode);
            _cmbDriveMode.Items.AddRange(new object[]
            {
                "1. Düşük Hız Kalkış - Sadece Elektrik (EV Modu)",
                "2. Normal Seyir (Seri-Paralel: ICE -> Tekerlek + MG1 -> MG2)",
                "3. Tam Gaz İvmelenme (ICE + HV Batarya -> MG2 Tam Tork)",
                "4. Yavaşlama & Rejeneratif Frenleme (Tekerlek -> MG2 -> HV Akü)",
                "5. Araç Dururken Şarj / Marş (ICE -> MG1 -> HV Akü)",
                "6. GERİ VİTES (Reverse: MG2 Ters Yönde Döner!)"
            });
            _cmbDriveMode.SelectedIndex = 1;
            ecvtControls.Controls.AddRange(new Control[] { lblEcvtTitle, lMode, _cmbDriveMode });

            _ecvtCanvas = new DoubleBufferedCanvas { Dock = DockStyle.Fill };
            _ecvtCanvas.Paint += PaintEcvtCanvas;

            rightPanel.Controls.Add(_ecvtCanvas);
            rightPanel.Controls.Add(ecvtControls);

            split.Controls.Add(leftPanel, 0, 0);
            split.Controls.Add(rightPanel, 1, 0);
            this.Controls.Add(split);
        }

        private void PaintDsoCanvas(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = _dsoCanvas.Width;
            int h = _dsoCanvas.Height;
            g.Clear(AppTheme.BgSurface);

            // Aktif Osiloskop Ekranı (Koyu atölye cihaz ekranı çerçeveli)
            int padX = 10, padY = 10;
            int gw = Math.Max(200, w - 20);
            int gh = Math.Max(160, h - 98);
            Rectangle grid = new Rectangle(padX, padY, gw, gh);

            using (SolidBrush scrBg = new SolidBrush(AppTheme.InstrumentBg))
            {
                g.FillRectangle(scrBg, grid);
            }

            using (Pen pGrid = new Pen(AppTheme.InstrumentGrid, 1f) { DashStyle = DashStyle.Dot })
            using (Pen pAxis = new Pen(Color.FromArgb(65, 95, 130), 1.5f))
            {
                for (int i = 0; i <= 10; i++)
                {
                    int x = grid.Left + (gw * i) / 10;
                    g.DrawLine(i == 5 ? pAxis : pGrid, x, grid.Top, x, grid.Bottom);
                }
                for (int j = 0; j <= 8; j++)
                {
                    int y = grid.Top + (gh * j) / 8;
                    g.DrawLine(j == 4 ? pAxis : pGrid, grid.Left, y, grid.Right, y);
                }
                g.DrawRectangle(pAxis, grid);
            }

            int mode = _cmbWaveform.SelectedIndex;
            int slider = _trkDutyOrFreq.Value;
            double freqFactor = 0.5 + (slider / 50.0);
            bool acCoupling = _cmbCoupling.SelectedIndex == 1;
            string diagNote = "";

            if (mode == 0)
            {
                DrawWave(g, grid, x => Math.Sin(x * 0.04 * freqFactor + _phase) * (gh * 0.35), Color.FromArgb(249, 115, 22), 2.5f);
                DrawWave(g, grid, x => Math.Sin(x * 0.04 * freqFactor + _phase - 2.094) * (gh * 0.35), Color.FromArgb(56, 189, 248), 2.5f);
                DrawWave(g, grid, x => Math.Sin(x * 0.04 * freqFactor + _phase - 4.188) * (gh * 0.35), Color.FromArgb(52, 211, 153), 2.5f);
                diagNote = string.Format("3 Fazlı Stator (U-V-W, 120° Faz Farklı) | Önerilen DSO: 2 ms/div | Frekans: ~{0} Hz | Sağlam Miliohm: 14.1–17.9 mΩ", (int)(50 * freqFactor));
            }
            else if (mode == 1)
            {
                DrawWave(g, grid, x => Math.Sin(x * 0.35 + _phase * 3) * Math.Sin(x * 0.025 + _phase) * (gh * 0.28) - gh * 0.2, Color.FromArgb(56, 189, 248), 2f);
                DrawWave(g, grid, x => Math.Sin(x * 0.35 + _phase * 3) * Math.Cos(x * 0.025 + _phase) * (gh * 0.28) + gh * 0.2, Color.FromArgb(52, 211, 153), 2f);
                diagNote = "Resolver: Mavi = Sinüs Bobini (B), Yeşil = Kosinüs Bobini (C) (90° Faz Farkı) | Önerilen DSO: 2 ms/div, 500 mV/div | DTC: P0A3F";
            }
            else if (mode == 2)
            {
                DrawWave(g, grid, x => (((int)((x + _phase * 25) / 28) % 3 == 0) ? -gh * 0.25 : -gh * 0.05), Color.FromArgb(52, 211, 153), 2.5f);
                DrawWave(g, grid, x => (((int)((x + _phase * 25) / 28) % 3 == 0) ? gh * 0.25 : gh * 0.05), Color.FromArgb(250, 204, 21), 2.5f);
                diagNote = "CAN C (500 kbps) Sağlam: Pasif 2.5V | Dominant CAN-H = 3.5V, CAN-L = 1.5V (Toplam = 5.0V) | Paralel Direnç: 60 Ω";
            }
            else if (mode == 3)
            {
                DrawWave(g, grid, x => gh * 0.32, Color.FromArgb(248, 113, 113), 2.5f);
                DrawWave(g, grid, x => (((int)((x + _phase * 25) / 28) % 3 == 0) ? gh * 0.25 : gh * 0.05), Color.FromArgb(250, 204, 21), 2.0f);
                diagNote = "ARIZA (U0100 / U0293): CAN-H Hattı 0V Şasiye Kısa Devre! (12V aküyü söküp DLC Pin 6 ile Pin 4 arası kısa devreyi ölçün)";
            }
            else if (mode == 4)
            {
                double duty = slider / 100.0;
                DrawWave(g, grid, x => (((x + _phase * 15) % 60) < (60 * duty) ? -gh * 0.3 : gh * 0.3), Color.FromArgb(56, 189, 248), 2.5f);
                string vvtState = slider == 50 ? "TUTMA (HOLD - Kam Sabit!)" : (slider < 50 ? "Geciktirme / İlerletme" : "Maksimum İlerletme");
                diagNote = string.Format("VVT OCV Solenoidi PWM: Görev Döngüsü = %{0} -> Durum: {1}", slider, vvtState);
            }
            else if (mode == 5)
            {
                DrawWave(g, grid, x =>
                {
                    double pos = (x + _phase * 20) % gw;
                    if (pos > 140 && pos < 152) return -gh * 0.42;
                    if (pos > 310 && pos < 322) return gh * 0.42;
                    return 0;
                }, Color.FromArgb(249, 115, 22), 2.5f);
                diagNote = "Sensör Kesinti (Glitch) Analizi: Dikey 5V sıçrama = AÇIK DEVRE | Dikey 0V düşüş = KISA DEVRE!";
            }
            else if (mode == 6)
            {
                DrawWave(g, grid, x =>
                {
                    double ripple = Math.Sin(x * 0.45 + _phase * 4) * (acCoupling ? gh * 0.22 : gh * 0.03);
                    return acCoupling ? ripple : (-gh * 0.30 + ripple);
                }, Color.FromArgb(52, 211, 153), 2.2f);
                diagNote = acCoupling
                    ? "AC KUPLAJ AKTİF: 14.2V DC engellendi, yalnızca DC-DC konvertör AC Ripple (dalgalanması) inceleniyor!"
                    : "DC KUPLAJ: Sabit 14.2V DC görülüyor (AC dalgalanmayı büyütmek için Kuplajı 'AC Kuplaj' seçin).";
            }
            else
            {
                double duty = Math.Max(10, Math.Min(90, slider)) / 100.0;
                DrawWave(g, grid, x => (((x + _phase * 15) % 50) < (50 * duty) ? -gh * 0.28 : gh * 0.28), Color.FromArgb(250, 204, 21), 2.5f);
                diagNote = string.Format("SAE J1772 Control Pilot (1 kHz PWM): +6V Şarj Aktif | Duty: %{0} -> Maks Akım: ~{1:0.0} A", slider, slider * 0.6);
            }

            // Alt Bilgi Kartı (Tema uyumlu okunaklı kutu)
            Rectangle infoRect = new Rectangle(padX, grid.Bottom + 8, gw, Math.Max(40, h - grid.Bottom - 14));
            using (SolidBrush bInfo = new SolidBrush(AppTheme.BgSubtle))
            using (Pen pInfo = new Pen(AppTheme.Border, 1f))
            {
                g.FillRectangle(bInfo, infoRect);
                g.DrawRectangle(pInfo, infoRect);
            }
            using (Font fInfo = new Font("Segoe UI", 8.3f, FontStyle.Bold))
            using (Font fBody = new Font("Segoe UI", 8.4f, FontStyle.Regular))
            using (SolidBrush bAccent = new SolidBrush(AppTheme.Accent))
            using (SolidBrush bText = new SolidBrush(AppTheme.TextPrimary))
            {
                g.DrawString("CANLI DSO TEŞHİS ANALİZİ:", fInfo, bAccent, infoRect.X + 10, infoRect.Y + 6);
                g.DrawString(diagNote, fBody, bText, new RectangleF(infoRect.X + 10, infoRect.Y + 24, infoRect.Width - 20, infoRect.Height - 28));
            }
        }

        private void DrawWave(Graphics g, Rectangle grid, Func<int, double> func, Color c, float width)
        {
            int midY = grid.Top + grid.Height / 2;
            PointF[] pts = new PointF[grid.Width];
            for (int x = 0; x < grid.Width; x++)
            {
                float y = (float)(midY + func(x));
                if (y < grid.Top + 2) y = grid.Top + 2;
                if (y > grid.Bottom - 2) y = grid.Bottom - 2;
                pts[x] = new PointF(grid.Left + x, y);
            }
            using (Pen p = new Pen(c, width))
            {
                g.DrawLines(p, pts);
            }
        }

        private void UpdateGearAngles()
        {
            int mode = _cmbDriveMode != null ? _cmbDriveMode.SelectedIndex : 1;
            if (mode == 0) { _ringAngle += 2.2; _carrierAngle += 0; _sunAngle -= 3.2; }
            else if (mode == 1) { _ringAngle += 3.0; _carrierAngle += 2.4; _sunAngle += 1.8; }
            else if (mode == 2) { _ringAngle += 5.0; _carrierAngle += 4.2; _sunAngle += 3.5; }
            else if (mode == 3) { _ringAngle += 2.5; _carrierAngle += 0; _sunAngle -= 2.5; }
            else if (mode == 4) { _ringAngle += 0; _carrierAngle += 2.5; _sunAngle += 4.0; }
            else if (mode == 5) { _ringAngle -= 2.5; _carrierAngle += 0; _sunAngle += 2.8; }
        }

        private void PaintEcvtCanvas(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            int w = _ecvtCanvas.Width;
            int h = _ecvtCanvas.Height;
            g.Clear(AppTheme.BgSurface);

            int cx = w / 2;
            int cy = 148;

            // Arka plan dişli çalışma alanı
            Rectangle stageRect = new Rectangle(8, 8, Math.Max(100, w - 16), 232);
            using (SolidBrush stBg = new SolidBrush(AppTheme.BgSubtle))
            using (Pen stBrd = new Pen(AppTheme.Border, 1f))
            {
                g.FillRectangle(stBg, stageRect);
                g.DrawRectangle(stBrd, stageRect);
            }

            // 1. HALKA DİŞLİ (RING GEAR = MG2 & TEKERLEKLER)
            int rRing = 86;
            using (Pen pRing = new Pen(AppTheme.Accent, 8f) { DashStyle = DashStyle.Dash })
            {
                g.TranslateTransform(cx, cy);
                g.RotateTransform((float)_ringAngle);
                g.DrawEllipse(pRing, -rRing, -rRing, rRing * 2, rRing * 2);
                g.ResetTransform();
            }

            // 2. GEZEGEN TAŞIYICI VE PİNYONLAR (PLANET CARRIER = ICE)
            int rCarrier = 56;
            for (int i = 0; i < 4; i++)
            {
                double ang = (_carrierAngle + i * 90) * Math.PI / 180.0;
                float px = cx + (float)(Math.Cos(ang) * rCarrier);
                float py = cy + (float)(Math.Sin(ang) * rCarrier);
                using (SolidBrush bPinion = new SolidBrush(AppTheme.HvOrange))
                using (Pen pPinion = new Pen(AppTheme.BgSurface, 2f) { DashStyle = DashStyle.Dot })
                {
                    g.FillEllipse(bPinion, px - 16, py - 16, 32, 32);
                    g.DrawEllipse(pPinion, px - 16, py - 16, 32, 32);
                }
            }

            // 3. GÜNEŞ DİŞLİSİ (SUN GEAR = MG1)
            int rSun = 32;
            using (SolidBrush bSun = new SolidBrush(Color.FromArgb(250, 204, 21)))
            using (Pen pSun = new Pen(Color.FromArgb(30, 41, 59), 2.5f) { DashStyle = DashStyle.Dash })
            {
                g.TranslateTransform(cx, cy);
                g.RotateTransform((float)_sunAngle);
                g.FillEllipse(bSun, -rSun, -rSun, rSun * 2, rSun * 2);
                g.DrawEllipse(pSun, -rSun + 4, -rSun + 4, (rSun - 4) * 2, (rSun - 4) * 2);
                g.ResetTransform();
            }
            using (Font fSun = new Font("Segoe UI", 7.8f, FontStyle.Bold))
            using (SolidBrush bDark = new SolidBrush(Color.FromArgb(15, 23, 42)))
            {
                g.DrawString("MG1\n(Güneş)", fSun, bDark, cx - 21, cy - 13);
            }

            // Açıklama Etiketleri
            using (Font fLeg = new Font("Segoe UI", 8.2f, FontStyle.Bold))
            using (SolidBrush bWarn = new SolidBrush(AppTheme.WarningText))
            using (SolidBrush bHv = new SolidBrush(AppTheme.HvOrange))
            using (SolidBrush bAcc = new SolidBrush(AppTheme.AccentText))
            {
                g.DrawString("● Güneş = MG1 (Marş/Jeneratör)", fLeg, bWarn, 18, 16);
                g.DrawString("● Taşıyıcı = ICE (Benzinli Motor)", fLeg, bHv, 18, 35);
                g.DrawString("● Halka = MG2 & Tekerlekler", fLeg, bAcc, 18, 54);
            }

            int mode = _cmbDriveMode != null ? _cmbDriveMode.SelectedIndex : 1;
            string sunStat = "", iceStat = "", ringStat = "", powerFlow = "";

            if (mode == 0)
            {
                sunStat = "MG1 (Güneş): Boşta GERİ döner (Üretim yok)";
                iceStat = "ICE (Taşıyıcı): 0 RPM (Duruyor - Yakıt Sıfır)";
                ringStat = "MG2 (Halka): İLERİ döner -> Tekerlekleri tahrik eder";
                powerFlow = "GÜÇ AKIŞI: [HV Batarya] ➔ [İnvertör] ➔ [MG2 Motoru] ➔ [Halka Dişli / Tekerlekler]";
            }
            else if (mode == 1)
            {
                sunStat = "MG1 (Güneş): İLERİ döner -> Jeneratör olarak elektrik üretir";
                iceStat = "ICE (Taşıyıcı): ~1.800 RPM (Atkinson verimli devir, POZİTİF TORK)";
                ringStat = "MG2 (Halka): İLERİ döner -> Hem ICE hem MG2 tekerlekleri döndürür";
                powerFlow = "GÜÇ AKIŞI: [ICE] ➔ (1) Doğrudan Halka Dişliye + (2) [MG1 Jeneratör] ➔ [MG2] ➔ [Tekerlekler]";
            }
            else if (mode == 2)
            {
                sunStat = "MG1 (Güneş): İLERİ döner -> Elektrik üretimi + Oran kontrolü";
                iceStat = "ICE (Taşıyıcı): ~4.500 RPM Maksimum Güç (VVT İleri)";
                ringStat = "MG2 (Halka): İLERİ Maksimum Tork Desteği (Boost 650V)";
                powerFlow = "GÜÇ AKIŞI: [ICE Tam Güç] + [HV Batarya Boost] ➔ [MG2] ➔ [Tekerleklere Maksimum Tork!]";
            }
            else if (mode == 3)
            {
                sunStat = "MG1 (Güneş): Boşta döner";
                iceStat = "ICE (Taşıyıcı): 0 RPM (Yakıt kesilir)";
                ringStat = "MG2 (Halka): Tekerlekler MG2'yi döndürür -> JENERATÖR Modu!";
                powerFlow = "GÜÇ AKIŞI: [Tekerlek Kinetik Enerjisi (v²)] ➔ [MG2 Jeneratör] ➔ [İnvertör] ➔ [HV Batarya ŞARJ!]";
            }
            else if (mode == 4)
            {
                sunStat = "MG1 (Güneş): Hızla İLERİ döner -> HV Bataryayı şarj eder";
                iceStat = "ICE (Taşıyıcı): ~1.200 RPM Çalışır (SOC <%50 olduğu için)";
                ringStat = "MG2 (Halka): 0 RPM (Araç P veya D'de frende sabit duruyor)";
                powerFlow = "GÜÇ AKIŞI: [ICE] ➔ [Gezegen Taşıyıcı] ➔ [Güneş Dişlisi (MG1)] ➔ [İnvertör] ➔ [HV Batarya ŞARJ]";
            }
            else
            {
                sunStat = "MG1 (Güneş): Boşta İLERİ döner";
                iceStat = "ICE (Taşıyıcı): 0 RPM (Akü düşükse çalışıp MG1 ile şarj edebilir)";
                ringStat = "MG2 (Halka): TERS YÖNDE (GERİ) DÖNER! (Mekanik geri dişlisi yoktur)";
                powerFlow = "GÜÇ AKIŞI: [HV Batarya] ➔ [İnvertör Faz Sırası Ters] ➔ [MG2 Ters Dönüş] ➔ [Araç Geriye Gider!]";
            }

            int boxY = 250;
            int boxH = Math.Max(120, h - boxY - 10);
            using (SolidBrush bCard = new SolidBrush(AppTheme.BgSubtle))
            using (Pen pBorder = new Pen(AppTheme.Border, 1f))
            {
                g.FillRectangle(bCard, 8, boxY, Math.Max(100, w - 16), boxH);
                g.DrawRectangle(pBorder, 8, boxY, Math.Max(100, w - 16), boxH);
            }
            using (Font fBold = new Font("Segoe UI", 8.6f, FontStyle.Bold))
            using (Font fReg = new Font("Segoe UI", 8.6f, FontStyle.Regular))
            using (SolidBrush bWarn = new SolidBrush(AppTheme.WarningText))
            using (SolidBrush bBody = new SolidBrush(AppTheme.TextBody))
            using (SolidBrush bAcc = new SolidBrush(AppTheme.AccentText))
            using (SolidBrush bSuc = new SolidBrush(AppTheme.SuccessText))
            {
                g.DrawString("• " + sunStat, fReg, bWarn, 18, boxY + 10);
                g.DrawString("• " + iceStat, fReg, bBody, 18, boxY + 34);
                g.DrawString("• " + ringStat, fReg, bAcc, 18, boxY + 58);
                g.DrawString(powerFlow, fBold, bSuc, new RectangleF(18, boxY + 86, Math.Max(80, w - 36), Math.Max(32, boxH - 92)));
            }
        }
    }

    public class DoubleBufferedCanvas : Panel
    {
        public DoubleBufferedCanvas()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
    }
}
