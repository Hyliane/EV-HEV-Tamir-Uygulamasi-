using System;
using System.Drawing;
using System.Windows.Forms;

namespace EvHevMasterApp
{
    // 1. MÜHENDİSLİK, BATARYA, MOTOR VE ŞARJ HESAPLAYICILARI PANELİ (8 İNTERAKTİF HESAPLAYICI KARTI)
    public class EngineeringCalculatorsControl : Panel
    {
        private Panel _page1Grid;
        private Panel _page2Grid;
        private Button _btnPage1;
        private Button _btnPage2;

        public EngineeringCalculatorsControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = AppTheme.BgCanvas;
            BuildCalculators();
        }

        private void BuildCalculators()
        {
            TableLayoutPanel topSwitchBar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 46,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = AppTheme.BgCanvas,
                Padding = new Padding(0, 0, 0, 8)
            };
            topSwitchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            topSwitchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            _btnPage1 = new Button
            {
                Text = "📊 SAYFA 1: İç Direnç (mΩ), Dinamometre (HP), Motor Hızı & EVSE (%125 NEC)",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 5, 0),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            AppTheme.StyleButton(_btnPage1, ButtonVariant.TabActive);

            _btnPage2 = new Button
            {
                Text = "🧪 SAYFA 2 (2025): Hücre Kimyası, UN 3480, C-Oranı, Stator Miliohm & ECE-R100",
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 0, 0, 0),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            AppTheme.StyleButton(_btnPage2, ButtonVariant.TabIdle);

            topSwitchBar.Controls.Add(_btnPage1, 0, 0);
            topSwitchBar.Controls.Add(_btnPage2, 1, 0);

            Panel contentHost = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.BgCanvas };

            TableLayoutPanel grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0),
                BackColor = AppTheme.BgCanvas
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            // KART 1: HV BATARYA İÇ DİRENÇ (mΩ) VE BLOK FARKI (P0A80)
            Panel card1 = CreateCard("🔋 1. HV Batarya İç Direnç (R = ΔV / I) & P0A80 Blok Analizörü", AppTheme.Accent, new Padding(0, 0, 5, 5));
            NumericUpDown numVoc = CreateNum(card1, "Yüksüz Açık Devre Voltajı (V_açık):", 16, 40, 7.80m, 0.1m, 25m, 2);
            NumericUpDown numVload = CreateNum(card1, "Yük Altındaki Voltaj (V_yük):", 16, 70, 7.51m, 0.1m, 25m, 2);
            NumericUpDown numAmp = CreateNum(card1, "Uygulanan Yük Akımı (Amper):", 16, 100, 9.60m, 0.5m, 200m, 2);
            NumericUpDown numBlockMax = CreateNum(card1, "En Yüksek Blok Voltajı (V_max):", 16, 130, 15.20m, 1m, 30m, 2);
            NumericUpDown numBlockMin = CreateNum(card1, "En Düşük Blok Voltajı (V_min):", 16, 160, 14.95m, 1m, 30m, 2);

            Label lblRes1 = CreateResultBox(card1, 16, 194);
            EventHandler calc1 = (s, e) =>
            {
                double voc = (double)numVoc.Value;
                double vload = (double)numVload.Value;
                double amp = (double)numAmp.Value;
                double dv = Math.Max(0, voc - vload);
                double rOhm = dv / Math.Max(0.1, amp);
                double rMilliOhm = rOhm * 1000.0;
                double blockDelta = Math.Abs((double)numBlockMax.Value - (double)numBlockMin.Value);

                string rStatus = (rMilliOhm >= 15 && rMilliOhm <= 40) ? "✅ SAĞLAM (Toyota 15-40 mΩ)" : (rMilliOhm < 15 ? "✅ ÇOK İYİ (<15 mΩ)" : "❌ YÜKSEK İÇ DİRENÇ (>40 mΩ!)");
                string bStatus = blockDelta <= 0.3001 ? "✅ SAĞLAM (Fark ≤ 0.30V)" : "❌ ARIZALI! (Fark > 0.30V -> P0A80)";

                lblRes1.Text = string.Format(
                    "• Gerilim Düşümü (ΔV): {0:0.00} V  |  İç Direnç: {1:0.0000} Ω = {2:0.1} mΩ\n" +
                    "• İç Direnç Durumu: {3}\n" +
                    "• Bloklar Arası Fark (Delta V): {4:0.00} V  ➔  {5}",
                    dv, rOhm, rMilliOhm, rStatus, blockDelta, bStatus);
            };
            numVoc.ValueChanged += calc1; numVload.ValueChanged += calc1; numAmp.ValueChanged += calc1;
            numBlockMax.ValueChanged += calc1; numBlockMin.ValueChanged += calc1;
            calc1(null, null);

            // KART 2: DİNAMOMETRE HP, TORK VE WATT YASASI
            Panel card2 = CreateCard("⚡ 2. Dinamometre Gücü (HP = Tork×RPM/5252) & Watt Yasası", AppTheme.Teal, new Padding(5, 0, 0, 5));
            NumericUpDown numTorque = CreateNum(card2, "Motor Torku (lb-ft):", 16, 40, 250m, 1m, 2000m, 1);
            NumericUpDown numRpm = CreateNum(card2, "Motor Devri (RPM):", 16, 70, 5252m, 100m, 20000m, 0);
            NumericUpDown numHvVolt = CreateNum(card2, "HV Batarya Gerilimi (Volt):", 16, 100, 350m, 12m, 1000m, 1);
            NumericUpDown numHvAmp = CreateNum(card2, "Çekilen HV Akımı (Amper):", 16, 130, 200m, 1m, 1500m, 1);

            Label lblRes2 = CreateResultBox(card2, 16, 194);
            EventHandler calc2 = (s, e) =>
            {
                double tLbFt = (double)numTorque.Value;
                double tNm = tLbFt * 1.3558;
                double rpm = (double)numRpm.Value;
                double hp = (tLbFt * rpm) / 5252.0;
                double kwMech = hp * 0.746;

                double v = (double)numHvVolt.Value;
                double a = (double)numHvAmp.Value;
                double watts = v * a;
                double kwElec = watts / 1000.0;
                double hpElec = kwElec * 1.341;

                lblRes2.Text = string.Format(
                    "• Mekanik Tork: {0:0.0} lb-ft = {1:0.1} N·m\n" +
                    "• Dinamometre Gücü: {2:0.1} HP ({3:0.1} kW)  [5.252 RPM'de HP = Tork!]\n" +
                    "• Elektriksel Güç (P = I × E): {4:N0} W = {5:0.1} kW = {6:0.1} HP",
                    tLbFt, tNm, hp, kwMech, watts, kwElec, hpElec);
            };
            numTorque.ValueChanged += calc2; numRpm.ValueChanged += calc2;
            numHvVolt.ValueChanged += calc2; numHvAmp.ValueChanged += calc2;
            calc2(null, null);

            // KART 3: AC SENKRON MOTOR HIZI & FREN KİNETİK ENERJİ
            Panel card3 = CreateCard("🛞 3. AC Senkron Hız (120F/p) & Kinetik Enerji (v²) Analizörü", AppTheme.Success, new Padding(0, 5, 5, 0));
            NumericUpDown numFreq = CreateNum(card3, "İnvertör AC Frekansı (Hz):", 16, 40, 200m, 1m, 2000m, 0);
            NumericUpDown numPoles = CreateNum(card3, "Motor Kutup Sayısı (p - Çift):", 16, 70, 8m, 2m, 24m, 0);
            NumericUpDown numWeight = CreateNum(card3, "Araç Ağırlığı (lb):", 16, 100, 3000m, 500m, 15000m, 0);
            NumericUpDown numSpeed1 = CreateNum(card3, "Başlangıç Hızı 1 (MPH):", 16, 130, 30m, 5m, 200m, 0);
            NumericUpDown numSpeed2 = CreateNum(card3, "Karşılaştırma Hızı 2 (MPH):", 16, 160, 60m, 5m, 200m, 0);

            Label lblRes3 = CreateResultBox(card3, 16, 194);
            EventHandler calc3 = (s, e) =>
            {
                double f = (double)numFreq.Value;
                double p = Math.Max(2, (double)numPoles.Value);
                double syncRpm = (120.0 * f) / p;

                double w = (double)numWeight.Value;
                double v1 = (double)numSpeed1.Value;
                double v2 = (double)numSpeed2.Value;
                double ke1 = 0.033445 * w * v1 * v1;
                double ke2 = 0.033445 * w * v2 * v2;
                double ratio = ke2 / Math.Max(1.0, ke1);

                lblRes3.Text = string.Format(
                    "• AC Senkron Hızı (120×F/p): {0:N0} RPM  (Rejen ~%20 = {1:N0} ft-lb)\n" +
                    "• {2} MPH: {3:N0} ft-lb  |  {4} MPH: {5:N0} ft-lb\n" +
                    "• Hızın Karesi: Hız {6:0.1}x arttığında Fren Enerjisi {7:0.2} KATINA çıkar!",
                    syncRpm, ke2 * 0.20, v1, ke1, v2, ke2, v2 / Math.Max(1, v1), ratio);
            };
            numFreq.ValueChanged += calc3; numPoles.ValueChanged += calc3;
            numWeight.ValueChanged += calc3; numSpeed1.ValueChanged += calc3; numSpeed2.ValueChanged += calc3;
            calc3(null, null);

            // KART 4: EVSE NEC %125, ŞARJ SÜRESİ & 3 KURALI
            Panel card4 = CreateCard("🔌 4. EVSE (%125 NEC), Şarj Süresi, Maliyet & Menzil Hesaplayıcı", AppTheme.Warning, new Padding(5, 5, 0, 0));
            NumericUpDown numBatKwh = CreateNum(card4, "EV Batarya Kapasitesi (kWh):", 16, 40, 75m, 1m, 250m, 1);
            NumericUpDown numEvseVolt = CreateNum(card4, "EVSE Şebeke Voltajı (V):", 16, 70, 240m, 110m, 480m, 0);
            NumericUpDown numEvseAmp = CreateNum(card4, "EVSE Şarj Akımı (Amper):", 16, 100, 40m, 8m, 80m, 0);
            NumericUpDown numTariff = CreateNum(card4, "Elektrik Birim Fiyatı (kWh):", 16, 130, 0.11m, 0.01m, 50m, 2);
            NumericUpDown numWltp = CreateNum(card4, "WLTP Menzil (Mil/km):", 16, 160, 300m, 20m, 1000m, 0);

            Label lblRes4 = CreateResultBox(card4, 16, 194);
            EventHandler calc4 = (s, e) =>
            {
                double kwh = (double)numBatKwh.Value;
                double v = (double)numEvseVolt.Value;
                double a = (double)numEvseAmp.Value;
                double rate = (double)numTariff.Value;
                double wltp = (double)numWltp.Value;

                double necBreaker = Math.Ceiling(a * 1.25);
                double chargeKw = (v * a) / 1000.0;
                double fullHours = kwh / Math.Max(0.5, chargeKw);
                double cost = kwh * rate;
                double ruleOf3Miles = kwh * 3.0;
                double epaRange = wltp / 1.12;
                double gasGallonEq = kwh / 33.705;
                string wireRule = a > 40 ? "⚠️ ZORUNLU SABİT KABLOLU (>40A fiş yasak!)" : "NEMA 14-50 / 6-50 Priz Uygun";

                lblRes4.Text = string.Format(
                    "• NEC %125 Zorunlu Kesici: En az {0} A ({1})\n" +
                    "• Güç: {2:0.1} kW  |  Tam Şarj: ~{3:0.1} Saat  |  Maliyet: {4:0.00}\n" +
                    "• '3 Kuralı' Menzil: ~{5:0} Mil  |  EPA: {6:0}  |  Benzin Eşd.: {7:0.2} Gal",
                    necBreaker, wireRule, chargeKw, fullHours, cost, ruleOf3Miles, epaRange, gasGallonEq);
            };
            numBatKwh.ValueChanged += calc4; numEvseVolt.ValueChanged += calc4; numEvseAmp.ValueChanged += calc4;
            numTariff.ValueChanged += calc4; numWltp.ValueChanged += calc4;
            calc4(null, null);

            grid.Controls.Add(card1, 0, 0);
            grid.Controls.Add(card2, 1, 0);
            grid.Controls.Add(card3, 0, 1);
            grid.Controls.Add(card4, 1, 1);
            _page1Grid = grid;

            // ================= SAYFA 2 =================
            TableLayoutPanel grid2 = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0),
                BackColor = AppTheme.BgCanvas,
                Visible = false
            };
            grid2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            grid2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            grid2.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            grid2.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            // KART 5: HÜCRE KİMYASI VE UN 3480
            Panel card5 = CreateCard("🧪 5. Hücre Kimyası (NMC811/LFP/LTO/Na-Ion) & UN 3480", AppTheme.Accent, new Padding(0, 0, 5, 5));
            Label lChem = new Label { Text = "Hücre Kimyası:", ForeColor = AppTheme.TextBody, Location = new Point(16, 43), Size = new Size(140, 20), Font = new Font("Segoe UI", 8.5f) };
            ComboBox cmbChem = new ComboBox
            {
                Location = new Point(160, 40),
                Size = new Size(295, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            AppTheme.StyleComboBox(cmbChem);
            cmbChem.Items.AddRange(new object[]
            {
                "NMC811 (3.65V | 250 Wh/kg | Yüksek Menzil)",
                "LFP - LiFePO4 Blade (3.20V | 160 Wh/kg | Güvenli)",
                "LTO - Lityum Titanat (2.40V | 80 Wh/kg | 15.000 Çevrim)",
                "Sodyum-İyon Na-Ion (2.50V | 140 Wh/kg | 0V Taşıma)",
                "Katı Hal Solid-State (3.80V | 400 Wh/kg | Yeni Nesil)"
            });
            cmbChem.SelectedIndex = 0;
            card5.Controls.Add(lChem);
            card5.Controls.Add(cmbChem);

            NumericUpDown numSeries = CreateNum(card5, "Seri Hücre Sayısı (S):", 16, 70, 108m, 10m, 300m, 0);
            NumericUpDown numCellAh = CreateNum(card5, "Hücre / Paket Kapasitesi (Ah):", 16, 100, 150m, 5m, 1000m, 1);
            NumericUpDown numCurrSoc = CreateNum(card5, "Mevcut Şarj Durumu (SoC %):", 16, 130, 65m, 0m, 100m, 0);
            NumericUpDown numPackTemp = CreateNum(card5, "Batarya Sıcaklığı (°C):", 16, 160, 28m, -30m, 120m, 0);

            Label lblRes5 = CreateResultBox(card5, 16, 194);
            EventHandler calc5 = (s, e) =>
            {
                int idx = cmbChem.SelectedIndex;
                double vCell = idx == 0 ? 3.65 : (idx == 1 ? 3.20 : (idx == 2 ? 2.40 : (idx == 3 ? 2.50 : 3.80)));
                double whPerKg = idx == 0 ? 250.0 : (idx == 1 ? 160.0 : (idx == 2 ? 80.0 : (idx == 3 ? 140.0 : 400.0)));
                string cycles = idx == 0 ? "1.500-2.000" : (idx == 1 ? "3.500-5.000+" : (idx == 2 ? "15.000+" : (idx == 3 ? "3.000+" : "2.500+")));

                double sCount = (double)numSeries.Value;
                double ah = (double)numCellAh.Value;
                double soc = (double)numCurrSoc.Value;
                double temp = (double)numPackTemp.Value;

                double packV = vCell * sCount;
                double packKwh = (packV * ah) / 1000.0;
                double cellMassKg = (packKwh * 1000.0) / whPerKg;

                string un3480 = soc <= 30.0
                    ? "✅ UYGUN (SoC ≤ %30 — UN 3480 Hava Kargo İle Taşınabilir)"
                    : string.Format("❌ YASAK! (SoC %{0} > %30! {1:0.1} kWh deşarj edilmeli)", soc, packKwh * ((soc - 30.0) / 100.0));
                string tempWarn = temp >= 60 ? "🚨 KRİTİK (>60°C TERMAL KAÇIŞ RİSKİ!)" : (temp > 45 ? "⚠️ DİKKAT (>45°C Ömür Kısalır)" : "✅ Normal (<45°C)");

                lblRes5.Text = string.Format(
                    "• Paket: {0:0.1} V DC | {1:0.1} kWh | Kütle: ~{2:0} kg | Ömür: {3}\n" +
                    "• UN 3480 Lojistik: {4}\n" +
                    "• Termal Durum ({5}°C): {6}",
                    packV, packKwh, cellMassKg, cycles, un3480, temp, tempWarn);
            };
            cmbChem.SelectedIndexChanged += calc5;
            numSeries.ValueChanged += calc5; numCellAh.ValueChanged += calc5;
            numCurrSoc.ValueChanged += calc5; numPackTemp.ValueChanged += calc5;
            calc5(null, null);

            // KART 6: C-ORANI ANALİZÖRÜ
            Panel card6 = CreateCard("⚡ 6. Batarya C-Oranı (1C / 2C / C5) Akım ve Süre Analizörü", AppTheme.Teal, new Padding(5, 0, 0, 5));
            NumericUpDown numCapAh = CreateNum(card6, "Nominal Kapasite (Ah):", 16, 40, 120m, 5m, 1000m, 1);
            NumericUpDown numCRate = CreateNum(card6, "Uygulanan C-Oranı (Örn: 1.5):", 16, 70, 1.50m, 0.1m, 10m, 2);
            NumericUpDown numNomV = CreateNum(card6, "Çalışma Gerilimi (V):", 16, 100, 400m, 48m, 900m, 0);
            NumericUpDown numSocStart = CreateNum(card6, "Başlangıç SoC (%):", 16, 130, 10m, 0m, 95m, 0);
            NumericUpDown numSocTarget = CreateNum(card6, "Hedef SoC (%):", 16, 160, 80m, 10m, 100m, 0);

            Label lblRes6 = CreateResultBox(card6, 16, 194);
            EventHandler calc6 = (s, e) =>
            {
                double ah = (double)numCapAh.Value;
                double cRate = (double)numCRate.Value;
                double v = (double)numNomV.Value;
                double s1 = (double)numSocStart.Value;
                double s2 = Math.Max(s1 + 1, (double)numSocTarget.Value);

                double amp1C = ah * 1.0;
                double amp2C = ah * 2.0;
                double ampC5 = ah * 0.2;
                double selectedAmp = ah * cRate;
                double powerKw = (v * selectedAmp) / 1000.0;
                double fullMin = 60.0 / Math.Max(0.05, cRate);
                double windowMin = fullMin * ((s2 - s1) / 100.0);

                lblRes6.Text = string.Format(
                    "• Referanslar: 1C={0:0}A (60dk) | 2C={1:0}A (30dk) | C5={2:0.1}A (5 sa)\n" +
                    "• Seçilen {3:0.2}C Akımı: {4:0.1} A  |  Şarj Gücü: {5:0.1} kW\n" +
                    "• Tam (0-100%) Süre: {6:0.0} dk  |  %{7}-% {8} Süresi: ~{9:0.1} dk",
                    amp1C, amp2C, ampC5, cRate, selectedAmp, powerKw, fullMin, s1, s2, windowMin);
            };
            numCapAh.ValueChanged += calc6; numCRate.ValueChanged += calc6; numNomV.ValueChanged += calc6;
            numSocStart.ValueChanged += calc6; numSocTarget.ValueChanged += calc6;
            calc6(null, null);

            // KART 7: P0A2F STATOR MİLİOHM
            Panel card7 = CreateCard("🔍 7. P0A2F Stator Miliohm (14.1–17.9 mΩ) & 500V İzolasyon", AppTheme.Success, new Padding(0, 5, 5, 0));
            NumericUpDown numPh12 = CreateNum(card7, "Stator Faz 1 - Faz 2 (mΩ):", 16, 40, 16.0m, 1m, 100m, 1);
            NumericUpDown numPh23 = CreateNum(card7, "Stator Faz 2 - Faz 3 (mΩ):", 16, 70, 16.1m, 1m, 100m, 1);
            NumericUpDown numPh13 = CreateNum(card7, "Stator Faz 1 - Faz 3 (mΩ):", 16, 100, 10.0m, 1m, 100m, 1);
            NumericUpDown numStatorMeg = CreateNum(card7, "500V DC (30 sn) Yalıtım (MΩ):", 16, 130, 15.0m, 0.01m, 500m, 2);
            NumericUpDown numCoolHours = CreateNum(card7, "Soğuma Süresi (Saat):", 16, 160, 8m, 0m, 48m, 0);

            Label lblRes7 = CreateResultBox(card7, 16, 194);
            EventHandler calc7 = (s, e) =>
            {
                double p12 = (double)numPh12.Value;
                double p23 = (double)numPh23.Value;
                double p13 = (double)numPh13.Value;
                double meg = (double)numStatorMeg.Value;
                double hrs = (double)numCoolHours.Value;

                bool ok12 = (p12 >= 14.1 && p12 <= 17.9);
                bool ok23 = (p23 >= 14.1 && p23 <= 17.9);
                bool ok13 = (p13 >= 14.1 && p13 <= 17.9);

                string coolMsg = hrs >= 8 ? "✅ Uygun (≥8 saat, 20°C)" : "⚠️ En az 8 saat soğumalı!";
                string megMsg = meg >= 10.0 ? "✅ SAĞLAM (≥10 MΩ)" : "❌ ÇÖKMÜŞ (<10 MΩ!)";
                string windingMsg = (ok12 && ok23 && ok13)
                    ? "✅ TÜM FAZLAR SAĞLAM (14.1–17.9 mΩ)"
                    : (p12 < 14.1 || p23 < 14.1 || p13 < 14.1
                        ? "❌ ARIZALI! (<14.1 mΩ -> Sargıda İÇ KISA DEVRE!)"
                        : "❌ ARIZALI! (>17.9 mΩ -> Gevşek terminal / kopuk!)");

                lblRes7.Text = string.Format(
                    "• Soğuma: {0}  |  500V Yalıtım: {1}\n" +
                    "• Fazlar: F1-2={2:0.1}, F2-3={3:0.1}, F1-3={4:0.1} mΩ\n" +
                    "• Karar: {5}",
                    coolMsg, megMsg, p12, p23, p13, windingMsg);
            };
            numPh12.ValueChanged += calc7; numPh23.ValueChanged += calc7; numPh13.ValueChanged += calc7;
            numStatorMeg.ValueChanged += calc7; numCoolHours.ValueChanged += calc7;
            calc7(null, null);

            // KART 8: P0A3F RESOLVER, P3302 & ECE-R100
            Panel card8 = CreateCard("🛠️ 8. P0A3F Resolver, P3302 Modül & ECE-R100 (<0.1 Ω)", AppTheme.Warning, new Padding(5, 5, 0, 0));
            NumericUpDown numRes18 = CreateNum(card8, "Resolver F14 Pin 1-8 (Ω):", 16, 40, 27.5m, 0m, 200m, 1);
            NumericUpDown numRes25 = CreateNum(card8, "Resolver F14 Pin 2-5 (Ω):", 16, 70, 11.5m, 0m, 200m, 1);
            NumericUpDown numRes67 = CreateNum(card8, "Resolver F14 Pin 6-7 (Ω):", 16, 100, 28.0m, 0m, 200m, 1);
            NumericUpDown numMod1V = CreateNum(card8, "P3302 Modül 1 Voltajı (V):", 16, 130, 7.60m, 0m, 20m, 2);
            NumericUpDown numEqBond = CreateNum(card8, "ECE-R100 Eşpotansiyel (mΩ):", 16, 160, 24.0m, 1m, 5000m, 1);

            Label lblRes8 = CreateResultBox(card8, 16, 194);
            EventHandler calc8 = (s, e) =>
            {
                double r18 = (double)numRes18.Value;
                double r25 = (double)numRes25.Value;
                double r67 = (double)numRes67.Value;
                double modV = (double)numMod1V.Value;
                double eqMilli = (double)numEqBond.Value;

                bool resOk = (r18 >= 20 && r18 <= 35) && (r25 >= 8 && r25 <= 15) && (r67 >= 20 && r67 <= 35);
                string resStatus = resOk ? "✅ Resolver Sağlam" : "❌ P0A3F ARIZASI! (Sınır dışı)";
                string modStatus = (modV >= 5.0 && modV <= 8.5) ? "✅ Modül 1 Sağlam (5.0–8.5V)" : "❌ P3302 ARIZASI! (<5V / >8.5V)";
                string eqStatus = eqMilli < 100.0
                    ? string.Format("✅ ECE-R100 UYGUN ({0:0.1} mΩ < 100 mΩ)", eqMilli)
                    : string.Format("❌ ECE-R100 HATASI! ({0:0.1} mΩ ≥ 100 mΩ)", eqMilli);

                lblRes8.Text = string.Format(
                    "• Resolver (P0A3F): {0}\n" +
                    "• Hücre Modülü (P3302): {1}\n" +
                    "• Eşpotansiyel (@5V/200mA): {2}",
                    resStatus, modStatus, eqStatus);
            };
            numRes18.ValueChanged += calc8; numRes25.ValueChanged += calc8; numRes67.ValueChanged += calc8;
            numMod1V.ValueChanged += calc8; numEqBond.ValueChanged += calc8;
            calc8(null, null);

            grid2.Controls.Add(card5, 0, 0);
            grid2.Controls.Add(card6, 1, 0);
            grid2.Controls.Add(card7, 0, 1);
            grid2.Controls.Add(card8, 1, 1);
            _page2Grid = grid2;

            _btnPage1.Click += (s, e) =>
            {
                _page1Grid.Visible = true;
                _page2Grid.Visible = false;
                AppTheme.StyleButton(_btnPage1, ButtonVariant.TabActive);
                AppTheme.StyleButton(_btnPage2, ButtonVariant.TabIdle);
            };
            _btnPage2.Click += (s, e) =>
            {
                _page1Grid.Visible = false;
                _page2Grid.Visible = true;
                AppTheme.StyleButton(_btnPage2, ButtonVariant.TabActive);
                AppTheme.StyleButton(_btnPage1, ButtonVariant.TabIdle);
            };

            contentHost.Controls.Add(_page1Grid);
            contentHost.Controls.Add(_page2Grid);
            this.Controls.Add(contentHost);
            this.Controls.Add(topSwitchBar);
        }

        private CardPanel CreateCard(string title, Color accent, Padding margin)
        {
            CardPanel p = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = accent,
                Margin = margin,
                Padding = new Padding(12)
            };
            Label lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9.3f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                Location = new Point(14, 10),
                AutoSize = true
            };
            p.Controls.Add(lbl);
            return p;
        }

        private NumericUpDown CreateNum(Panel parent, string labelText, int x, int y, decimal val, decimal min, decimal max, int decimals)
        {
            Label l = new Label
            {
                Text = labelText,
                ForeColor = AppTheme.TextBody,
                Location = new Point(x, y + 3),
                Size = new Size(220, 20),
                Font = new Font("Segoe UI", 8.6f)
            };
            NumericUpDown num = new NumericUpDown
            {
                Location = new Point(x + 225, y),
                Size = new Size(110, 24),
                Minimum = min,
                Maximum = max,
                DecimalPlaces = decimals,
                Value = val,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                BackColor = AppTheme.BgSubtle,
                ForeColor = AppTheme.TextPrimary
            };
            parent.Controls.Add(l);
            parent.Controls.Add(num);
            return num;
        }

        private Label CreateResultBox(Panel parent, int x, int y)
        {
            Label lbl = new Label
            {
                Location = new Point(x, y),
                Size = new Size(440, 72),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                BackColor = AppTheme.BgSubtle,
                ForeColor = AppTheme.AccentText,
                Font = new Font("Segoe UI", 8.6f, FontStyle.Bold),
                Padding = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(lbl);
            return lbl;
        }
    }

    // 2. İNTERAKTİF 4 ADIMLI HV GÜÇ KESME, MEGOHMMETRE VE UDS / SIZDIRMAZLIK LABORATUVARI
    public class HvSafetyAndMegohmLabControl : Panel
    {
        private bool _step0Gloves = false;
        private bool _step1KeyOff = false;
        private bool _step2Aux12V = false;
        private bool _step2Waited10Min = false;
        private bool _step3ServicePlug = false;
        private bool _step4Verified0V = false;

        private Label _lblHvStatus;
        private RichTextBox _rtbLabLog;
        private Label _lblMeterDisplay;

        private bool _udsExtendedSession = false;
        private bool _udsSecurityUnlocked = false;
        private bool _leakTapeSealed = false;
        private bool _leakPumped2kPa = false;

        public HvSafetyAndMegohmLabControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = AppTheme.BgCanvas;
            BuildLabUi();
        }

        private void BuildLabUi()
        {
            TableLayoutPanel topLabBar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 46,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = AppTheme.BgCanvas,
                Padding = new Padding(0, 0, 0, 8)
            };
            topLabBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            topLabBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            Button btnLab1 = new Button
            {
                Text = "🛡️ LAB 1: 4 Adımlı HV Güç Kesme & Fluke 1587 Megohmmetre (P0AA6)",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 5, 0),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btnLab1, ButtonVariant.TabActive);

            Button btnLab2 = new Button
            {
                Text = "📟 LAB 2 (2025): UDS (ISO 14229) + 2.0 kPa Sızdırmazlık & ECE-R100",
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 0, 0, 0),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btnLab2, ButtonVariant.TabIdle);

            topLabBar.Controls.Add(btnLab1, 0, 0);
            topLabBar.Controls.Add(btnLab2, 1, 0);

            Panel labHost = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.BgCanvas };

            TableLayoutPanel split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0),
                BackColor = AppTheme.BgCanvas
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            // LAB 1 SOL: HV GÜÇ KESME
            CardPanel left = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = AppTheme.Danger,
                Margin = new Padding(0, 0, 6, 0),
                Padding = new Padding(14)
            };
            Label lTitle1 = new Label
            {
                Text = "🛡️ 4 ADIMLI YÜKSEK GERİLİM GÜÇ KESME SİMÜLATÖRÜ",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                Location = new Point(14, 12),
                AutoSize = true
            };

            _lblHvStatus = new Label
            {
                Text = "⚡ MEVCUT SİSTEM GERİLİMİ: 650.0 V DC (TEHLİKELİ - AKTİF)",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = AppTheme.DangerText,
                BackColor = AppTheme.DangerSoft,
                Location = new Point(14, 40),
                Size = new Size(440, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter
            };

            int by = 84;
            Button b0 = CreateStepBtn(left, "ADIM 0: Sınıf 0 (1000V) HV Eldivenleri Roll Test ile Kontrol Et & Giy", by);
            Button b1 = CreateStepBtn(left, "ADIM 1: Kontağı OFF Yap ve Akıllı Anahtarı 5 m Uzağa Kilitle", by += 42);
            Button b2a = CreateStepBtn(left, "ADIM 2A: 12V Yardımcı Akü Negatif (-) Kutup Başını Sök & İzole Et", by += 42);
            Button b2b = CreateStepBtn(left, "ADIM 2B: Kapasitörlerin Boşalması İçin 10 Dakika Bekle", by += 42);
            Button b3 = CreateStepBtn(left, "ADIM 3: HV Eldivenle Turuncu Servis Fişini (MSD) Çek", by += 42);
            Button b4 = CreateStepBtn(left, "ADIM 4: CAT III 1000V DMM ile 'Live-Dead-Live' (0V) Doğrula", by += 42);
            Button bReset = CreateStepBtn(left, "🔄 Simülasyonu Sıfırla (Tekrar Enerjilendir)", by += 42);
            AppTheme.StyleButton(bReset, ButtonVariant.Ghost);

            _rtbLabLog = new RichTextBox
            {
                Location = new Point(14, by + 44),
                Size = new Size(440, 145),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.InstrumentBg,
                ForeColor = AppTheme.InstrumentText,
                Font = new Font("Consolas", 9f),
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                Text = "[ATÖLYE GÜNLÜĞÜ]: Araç şu anda 650V yüksek gerilim altında. Kapağı açmadan önce adımları sırayla uygulayın!\n"
            };

            b0.Click += (s, e) =>
            {
                _step0Gloves = true;
                MarkStepDone(b0);
                Log("✅ ADIM 0 TAMAM: Sınıf 0 kauçuk eldivenler elle yuvarlanarak test edildi ve deri koruyucu ile giyildi.");
            };
            b1.Click += (s, e) =>
            {
                if (!_step0Gloves) { Log("⚠️ UYARI: Önce Adım 0'da KKD ve Sınıf 0 eldiven hazırlığını tamamlayın!"); return; }
                _step1KeyOff = true;
                MarkStepDone(b1);
                UpdateStatus("⚡ İNVERTÖR GERİLİMİ: 201.6 V DC (SMR Açıldı Ama Kapasitörler Dolu!)", AppTheme.WarningSoft, AppTheme.WarningText);
                Log("✅ ADIM 1 TAMAM: Kontak kapatıldı (READY söndü). Akıllı anahtar 5 metre uzağa konuldu.");
            };
            b2a.Click += (s, e) =>
            {
                if (!_step1KeyOff) { Log("❌ HATA: Önce Adım 1'de kontağı kapatıp anahtarı uzaklaştırın!"); return; }
                _step2Aux12V = true;
                MarkStepDone(b2a);
                Log("✅ ADIM 2A TAMAM: 12V akü negatif kutbu söküldü. Artık SMR kontaktörleri kazara kapanamaz.");
            };
            b2b.Click += (s, e) =>
            {
                if (!_step2Aux12V) { Log("❌ HATA: Önce 12V yardımcı aküyü sökün (Adım 2A)!"); return; }
                _step2Waited10Min = true;
                MarkStepDone(b2b);
                UpdateStatus("⚡ KAPASİTÖR GERİLİMİ: 0.4 V DC (Deşarj Oldu - Servis Fişini Çekin)", AppTheme.WarningSoft, AppTheme.WarningText);
                Log("✅ ADIM 2B TAMAM: 10 dakika beklendi; kapasitörler deşarj dirençleri üzerinden boşaldı.");
            };
            b3.Click += (s, e) =>
            {
                if (!_step0Gloves || !_step1KeyOff || !_step2Aux12V) { Log("❌ ÖLÜMCÜL HATA: Eldiven ve 12V kesme olmadan Servis Fişi çekilemez!"); return; }
                _step3ServicePlug = true;
                MarkStepDone(b3);
                Log("✅ ADIM 3 TAMAM: Sınıf 0 HV eldivenlerle turuncu Servis Fişi (MSD) çekildi.");
            };
            b4.Click += (s, e) =>
            {
                if (!_step3ServicePlug || !_step2Waited10Min) { Log("❌ HATA: Önce 10 dk kapasitör deşarjını ve Servis Fişi sökümünü tamamlayın!"); return; }
                _step4Verified0V = true;
                MarkStepDone(b4);
                UpdateStatus("✅ SİSTEM GÜVENLİ: 0.0 V DC DOĞRULANDI (ÇALIŞILABİLİR)", AppTheme.SuccessSoft, AppTheme.SuccessText);
                Log("🏆 ADIM 4 TAMAM (LIVE-DEAD-LIVE): 12V -> HV Uçları 0.0V -> 12V doğrulaması yapıldı!");
            };
            bReset.Click += (s, e) =>
            {
                _step0Gloves = _step1KeyOff = _step2Aux12V = _step2Waited10Min = _step3ServicePlug = _step4Verified0V = false;
                foreach (Button btn in new[] { b0, b1, b2a, b2b, b3, b4 })
                    AppTheme.StyleButton(btn, ButtonVariant.Secondary);
                UpdateStatus("⚡ MEVCUT SİSTEM GERİLİMİ: 650.0 V DC (TEHLİKELİ - AKTİF)", AppTheme.DangerSoft, AppTheme.DangerText);
                _rtbLabLog.Text = "[SİMÜLASYON SIFIRLANDI]: Araç tekrar READY / Yüksek Gerilim konumunda.\n";
            };

            left.Controls.AddRange(new Control[] { lTitle1, _lblHvStatus, b0, b1, b2a, b2b, b3, b4, bReset, _rtbLabLog });

            // LAB 1 SAĞ: FLUKE 1587 MEGOHMMETRE
            CardPanel right = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = AppTheme.Accent,
                Margin = new Padding(6, 0, 0, 0),
                Padding = new Padding(14)
            };
            Label lTitle2 = new Label
            {
                Text = "🔍 FLUKE 1587 MEGOHMMETRE (1000V) İLE P0AA6 KAÇAK BULMA",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = AppTheme.Accent,
                Location = new Point(14, 12),
                AutoSize = true
            };
            Label lScenario = new Label
            {
                Text = "SENARYO: Araçta P0AA6 (INF 614) izolasyon arızası var ve READY olmuyor.\n1.000V Megohmmetre ile bileşenleri şasiye karşı test ederek kaçağı bulun:",
                ForeColor = AppTheme.TextBody,
                Location = new Point(14, 38),
                Size = new Size(440, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 8.6f)
            };

            _lblMeterDisplay = new Label
            {
                Text = "FLUKE 1587 INSULATION TESTER (1000V DC)\n[ TEST BEKLENİYOR - BİLEŞEN SEÇİN ]",
                Font = new Font("Consolas", 10.5f, FontStyle.Bold),
                ForeColor = AppTheme.LcdText,
                BackColor = AppTheme.LcdBg,
                Location = new Point(14, 82),
                Size = new Size(440, 62),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };

            int my = 154;
            Button m1 = CreateStepBtn(right, "1. MG1 Jeneratör Stator Sargıları (U-V-W) ➔ Şasi (1000V)", my);
            Button m2 = CreateStepBtn(right, "2. MG2 Tahrik Motoru Stator Sargıları (U-V-W) ➔ Şasi (1000V)", my += 42);
            Button m3 = CreateStepBtn(right, "3. Alt Gövde Turuncu HV Çerçeve Kablosu ➔ Şasi (1000V)", my += 42);
            Button m4 = CreateStepBtn(right, "4. HV Elektrikli Klima Kompresörü (ESCC) ➔ Şasi (1000V)", my += 42);
            Button m5 = CreateStepBtn(right, "5. Neden Standart Multimetre (Ohmmetre) Bu Arızayı Bulamadı?", my += 42);

            RichTextBox rtbMegInfo = new RichTextBox
            {
                Location = new Point(14, my + 44),
                Size = new Size(440, 125),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.BgSubtle,
                ForeColor = AppTheme.TextPrimary,
                Font = new Font("Segoe UI", 9.3f),
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                Text = "İPUCU: Megohmmetre uçlara 500V/1.000V DC uygular. Sağlam izolasyon değeri > 1.0 MΩ (genellikle 1.4 – 22.2 MΩ) olmalıdır."
            };

            m1.Click += (s, e) =>
            {
                string safePrefix = _step4Verified0V ? "[0V Doğrulaması Tamam] " : "[Uyarı: Önce Soldaki Güç Kesmeyi Tamamlayın!] ";
                _lblMeterDisplay.BackColor = AppTheme.LcdBg;
                _lblMeterDisplay.Text = "TEST GERİLİMİ: 1052V DC  |  ÖLÇÜM: 11.4 MΩ\nSONUÇ: SAĞLAM (> 1.0 MΩ)";
                rtbMegInfo.Text = safePrefix + "✅ MG1 Stator Sargısı Sağlam: 11.4 Megohm (>1.0 MΩ). Miliohm ile U-V-W arası 32 mΩ eşit ölçüldü.";
            };
            m2.Click += (s, e) =>
            {
                _lblMeterDisplay.BackColor = AppTheme.LcdBg;
                _lblMeterDisplay.Text = "TEST GERİLİMİ: 1048V DC  |  ÖLÇÜM: 2.20 MΩ\nSONUÇ: SAĞLAM (> 1.0 MΩ)";
                rtbMegInfo.Text = "✅ MG2 Tahrik Motoru Sağlam: 2.20 Megohm (>1.0 MΩ). Transaks içindeki Toyota ATF WS yağı temiz ve yalıtkan.";
            };
            m3.Click += (s, e) =>
            {
                _lblMeterDisplay.BackColor = AppTheme.LcdBg;
                _lblMeterDisplay.Text = "TEST GERİLİMİ: 1055V DC  |  ÖLÇÜM: > 22.2 MΩ (OL)\nSONUÇ: KUSURSUZ YALITIM";
                rtbMegInfo.Text = "✅ Turuncu HV Kablo Demeti Sağlam: 22.2 Megohm üzeri tam yalıtım. Kablo kılıfında hasar veya nem yok.";
            };
            m4.Click += (s, e) =>
            {
                _lblMeterDisplay.BackColor = AppTheme.LcdDangerBg;
                _lblMeterDisplay.Text = "⚠️ ALARM! TEST: 520V DC  |  ÖLÇÜM: 0.04 MΩ (40 kΩ)!\nSONUÇ: İZOLASYON KAYBI (P0AA6 KÖK NEDENİ!)";
                rtbMegInfo.Text = "🚨 ARIZA BULUNDU (0.04 MΩ < 1.0 MΩ): HV Klima Kompresörü şasiye yüksek gerilim kaçırıyor!\nKÖK NEDEN: Yalıtkan POE yağı (ND-OIL 11) yerine yanlışlıkla iletken PAG yağı bulaşmış! Kompresör değişmeli ve sistem yıkanmalıdır.";
            };
            m5.Click += (s, e) =>
            {
                rtbMegInfo.Text = "📘 TEKNİK AÇIKLAMA: Standart bir multimetre direnç ölçerken yalnızca 1.5V–9V pil voltajı kullanır. 9V altında PAG yağı veya kılcal sargı çatlağından akım geçmez ve 'OL' görünür. Megohmmetre 500V/1000V DC uygulayarak kaçağı ortaya çıkarır!";
            };

            right.Controls.AddRange(new Control[] { lTitle2, lScenario, _lblMeterDisplay, m1, m2, m3, m4, m5, rtbMegInfo });

            split.Controls.Add(left, 0, 0);
            split.Controls.Add(right, 1, 0);

            // ================= LABORATUVAR 2: UDS + 2.0 kPa SIZDIRMAZLIK & ECE-R100 =================
            TableLayoutPanel split2 = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0),
                BackColor = AppTheme.BgCanvas,
                Visible = false
            };
            split2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            split2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            CardPanel udsPanel = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = AppTheme.Accent,
                Margin = new Padding(0, 0, 6, 0),
                Padding = new Padding(14)
            };
            Label lUdsTitle = new Label
            {
                Text = "📟 UDS (ISO 14229) & OBD-II ($01–$0A) PROTOKOL TERMİNALİ",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = AppTheme.Accent,
                Location = new Point(14, 12),
                AutoSize = true
            };
            Label lUdsStatus = new Label
            {
                Text = "ECU OTURUMU: 0x01 Default  |  GÜVENLİK: KİLİTLİ 🔒  |  0x7E4 ➔ 0x7EC",
                Font = new Font("Consolas", 8.8f, FontStyle.Bold),
                ForeColor = AppTheme.WarningText,
                BackColor = AppTheme.WarningSoft,
                Location = new Point(14, 38),
                Size = new Size(440, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };

            int uy = 74;
            Button u1 = CreateStepBtn(udsPanel, "1. [SID 0x10 0x03] Extended Diagnostic Session (Oturum Aç)", uy);
            Button u2 = CreateStepBtn(udsPanel, "2. [SID 0x27 0x01/0x02] SecurityAccess (Seed & Key Kilidini Aç)", uy += 38);
            Button u3 = CreateStepBtn(udsPanel, "3. [SID 0x19 0x02 / Mod $03 & $0A] ReadDTCInformation", uy += 38);
            Button u4 = CreateStepBtn(udsPanel, "4. [SID 0x22 F1 90 / 01 14] ReadDataByIdentifier (Modül & Pyro)", uy += 38);
            Button u5 = CreateStepBtn(udsPanel, "5. [SID 0x2F 03 10] InputOutputControl (Pompa %100 Aktif Sür)", uy += 38);
            Button u6 = CreateStepBtn(udsPanel, "6. [SID 0x31 0x01] RoutineControl (Resolver & Crash Reset)", uy += 38);
            Button u7 = CreateStepBtn(udsPanel, "7. [SID 0x14 FF FF FF / 0x3E] ClearDTC & TesterPresent", uy += 38);

            RichTextBox rtbUds = new RichTextBox
            {
                Location = new Point(14, uy + 42),
                Size = new Size(440, 150),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.InstrumentBg,
                ForeColor = AppTheme.InstrumentText,
                Font = new Font("Consolas", 8.8f),
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                Text = "[UDS ISO 14229 CAN-BUS İZLEYİCİ HAZIR]\nPozitif yanıt = İstek SID + 0x40 (0x10 -> 0x50). Negatif yanıt = 0x7F.\n────────────────────────────────────────────────────────────\n"
            };

            Action<string> logUds = (txt) =>
            {
                rtbUds.AppendText(txt + "\n\n");
                rtbUds.SelectionStart = rtbUds.Text.Length;
                rtbUds.ScrollToCaret();
            };

            u1.Click += (s, e) =>
            {
                _udsExtendedSession = true;
                MarkStepDone(u1);
                lUdsStatus.Text = "ECU OTURUMU: 0x03 Extended ✅  |  GÜVENLİK: " + (_udsSecurityUnlocked ? "AÇIK 🔓" : "KİLİTLİ 🔒");
                logUds("TX (0x7E4): [02 10 03 00 00 00 00 00]\nRX (0x7EC): [06 50 03 00 32 01 F4 00] -> ✅ Pozitif Yanıt (0x50): Genişletilmiş Oturum Açıldı!");
            };
            u2.Click += (s, e) =>
            {
                if (!_udsExtendedSession)
                {
                    logUds("TX (0x7E4): [02 27 01]\nRX (0x7EC): [03 7F 27 7F] -> ❌ NRC 0x7F! Önce 1. butonla SID 0x10 0x03 açın!");
                    return;
                }
                _udsSecurityUnlocked = true;
                MarkStepDone(u2);
                lUdsStatus.BackColor = AppTheme.SuccessSoft;
                lUdsStatus.ForeColor = AppTheme.SuccessText;
                lUdsStatus.Text = "ECU OTURUMU: 0x03 Extended ✅  |  GÜVENLİK: AÇIK 🔓";
                logUds("TX (0x7E4): [02 27 01] -> RX: [04 67 01 9A C4]\nTX (0x7E4): [04 27 02 65 3B] -> RX: [02 67 02] -> ✅ ECU Güvenlik Kilidi Açıldı!");
            };
            u3.Click += (s, e) =>
            {
                logUds("TX (0x7E4): [03 19 02 08] & OBD Mod $03/$0A\nRX (0x7EC): [10 0D 59 02 FF P3302 P0A2F P0A3F] -> ✅ P3302 | P0A2F | P0A3F okundu.");
            };
            u4.Click += (s, e) =>
            {
                logUds("TX (0x7E4): [03 22 01 14]\nRX (0x7EC): [10 12 62 01 14 ...] -> ✅ DID 0x0114 Modül 1: 7.62V | Pyro-Fuse: Sağlam | Akış: 12.4 L/dk");
            };
            u5.Click += (s, e) =>
            {
                if (!_udsExtendedSession)
                {
                    logUds("RX (0x7EC): [03 7F 2F 22] -> ❌ Önce SID 0x10 0x03 oturumu açın!");
                    return;
                }
                logUds("TX (0x7E4): [05 2F 03 10 03 64]\nRX (0x7EC): [04 6F 03 10 03] -> ✅ Pompa %100 sürüldü; Akış = 18.6 L/dk.");
            };
            u6.Click += (s, e) =>
            {
                if (!_udsExtendedSession || !_udsSecurityUnlocked)
                {
                    logUds("RX (0x7EC): [03 7F 31 33] -> ❌ SecurityAccessDenied! Önce 0x10 ve 0x27 açın!");
                    return;
                }
                logUds("TX (0x7E4): [04 31 01 02 05]\nRX (0x7EC): [05 71 01 02 05 00] -> ✅ Resolver kalibrasyonu ve çarpışma kilidi sıfırlandı!");
            };
            u7.Click += (s, e) =>
            {
                logUds("TX (0x7E4): [04 14 FF FF FF] & [02 3E 00]\nRX (0x7EC): [01 54] & [02 7E 00] -> ✅ DTC'ler temizlendi ve TesterPresent gönderildi.");
            };

            udsPanel.Controls.AddRange(new Control[] { lUdsTitle, lUdsStatus, u1, u2, u3, u4, u5, u6, u7, rtbUds });

            // LAB 2 SAĞ: 2.0 kPa SIZDIRMAZLIK & ECE-R100
            CardPanel leakAndEqPanel = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = AppTheme.Success,
                Margin = new Padding(6, 0, 0, 0),
                Padding = new Padding(14)
            };
            Label lLeakTitle = new Label
            {
                Text = "🔬 2.0 kPa BATARYA SIZDIRMAZLIK & ECE-R100 (<0.1 Ω) LAB",
                Font = new Font("Segoe UI", 9.3f, FontStyle.Bold),
                ForeColor = AppTheme.Teal,
                Location = new Point(14, 12),
                AutoSize = true
            };
            Label lManometer = new Label
            {
                Text = "MANOMETRE: 0.00 kPa  |  KELVİN MİLİOHMMETRE (5V / 200mA): HAZIR",
                Font = new Font("Consolas", 9.2f, FontStyle.Bold),
                ForeColor = AppTheme.LcdText,
                BackColor = AppTheme.LcdBg,
                Location = new Point(14, 38),
                Size = new Size(440, 42),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };

            int ly = 88;
            Button lk1 = CreateStepBtn(leakAndEqPanel, "SIZDIRMAZLIK 1: PTC Soketi ve Vent Deliğini Vinil Bantla Kapat", ly);
            Button lk2 = CreateStepBtn(leakAndEqPanel, "SIZDIRMAZLIK 2: Servis Portundan 2.0 kPa (0.0204 kg/cm²) Hava Bas", ly += 38);
            Button lk3 = CreateStepBtn(leakAndEqPanel, "SIZDIRMAZLIK 3: 60 Saniye Bekle (Sıfır Kayıp) ve Bantları Sök", ly += 38);
            Button eq1 = CreateStepBtn(leakAndEqPanel, "ECE-R100 TEST 1: 4 Telli Kelvin (5V/200mA) Motor/Batarya ↔ Şasi", ly += 38);
            Button eq2 = CreateStepBtn(leakAndEqPanel, "ECE-R100 TEST 2: Boyalı Gövde (4.8 Ω) Zımparala & Onar (<0.1 Ω)", ly += 38);
            Button st1 = CreateStepBtn(leakAndEqPanel, "P0A2F STATOR TESTİ: 8 Saat Soğuma Sonrası Miliohm (14.1–17.9 mΩ)", ly += 38);

            RichTextBox rtbLeakEq = new RichTextBox
            {
                Location = new Point(14, ly + 42),
                Size = new Size(440, 150),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.BgSubtle,
                ForeColor = AppTheme.TextPrimary,
                Font = new Font("Segoe UI", 9.2f),
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                Text = "[ATÖLYE İSTASYONU]:\n• Batarya Sızdırmazlık: Maks 2.0 kPa, 60 sn bekleme.\n• ECE-R100 Eşpotansiyel: HV Gövde ↔ Şasi < 0.1 Ω (<100 mΩ).\n• P0A2F Stator (20°C): 14.1 – 17.9 mΩ."
            };

            lk1.Click += (s, e) =>
            {
                _leakTapeSealed = true;
                MarkStepDone(lk1);
                lManometer.BackColor = AppTheme.LcdBg;
                lManometer.Text = "PTC & VENT DELİĞİ KAPATILDI | BASINÇ: 0.00 kPa";
                rtbLeakEq.Text = "✅ ADIM 1 TAMAM: PTC ısıtıcı soketi ve vent deliği kırışıksız vinil bantla kapatıldı.";
            };
            lk2.Click += (s, e) =>
            {
                if (!_leakTapeSealed) { rtbLeakEq.Text = "❌ HATA: Önce Adım 1'de PTC ve vent deliğini kapatın!"; return; }
                _leakPumped2kPa = true;
                MarkStepDone(lk2);
                lManometer.Text = "BASINÇ: 2.00 kPa (0.0204 kg/cm²) — VALF KAPALI";
                rtbLeakEq.Text = "✅ ADIM 2 TAMAM: Tam 2.0 kPa hava basıldı (üzerine çıkmayın, contalar zarar görür).";
            };
            lk3.Click += (s, e) =>
            {
                if (!_leakPumped2kPa) { rtbLeakEq.Text = "❌ HATA: Önce Adım 2'de 2.0 kPa hava basın!"; return; }
                MarkStepDone(lk3);
                lManometer.Text = "✅ 60 SN SONUÇ: 2.00 kPa (KAYIP: 0.00 kPa) — BAŞARILI!";
                rtbLeakEq.Text = "🏆 ADIM 3 TAMAM: 60 saniyede sıfır basınç kaybı! IP67 sızdırmazlık tam; bantlar söküldü.";
            };
            eq1.Click += (s, e) =>
            {
                lManometer.BackColor = AppTheme.LcdBg;
                lManometer.Text = "4 TELLİ KELVİN: MOTOR=18.2 mΩ | BATARYA=21.5 mΩ (< 100 mΩ ✅)";
                rtbLeakEq.Text = "✅ ECE-R100 SAĞLAM: Çekiş Motoru 18.2 mΩ, Batarya kasası 21.5 mΩ (< 0.1 Ω yasal sınırı altında).";
            };
            eq2.Click += (s, e) =>
            {
                lManometer.BackColor = AppTheme.LcdWarnBg;
                lManometer.Text = "ÖNCE: 4850 mΩ (4.85 Ω ❌) ➔ TEMİZLİK SONRASI: 16.4 mΩ (< 0.1 Ω ✅)";
                rtbLeakEq.Text = "🔧 ECE-R100 ONARIMI: Kaporta boyası yüzünden 4.85 Ω çıkan şasi saplaması kazınıp torklandı; 16.4 mΩ'a düştü!";
            };
            st1.Click += (s, e) =>
            {
                lManometer.BackColor = AppTheme.LcdDangerBg;
                lManometer.Text = "P0A2F STATOR (20°C): F1-2=16.0 | F2-3=16.1 | 🚨 F1-3=10.0 mΩ";
                rtbLeakEq.Text = "🚨 P0A2F KÖK NEDENİ: 500V DC izolasyon sağlam (18.5 MΩ) ama Faz 1-3 direnci 10.0 mΩ (<14.1 mΩ) -> Sargı iç kısa devresi!";
            };

            leakAndEqPanel.Controls.AddRange(new Control[] { lLeakTitle, lManometer, lk1, lk2, lk3, eq1, eq2, st1, rtbLeakEq });

            split2.Controls.Add(udsPanel, 0, 0);
            split2.Controls.Add(leakAndEqPanel, 1, 0);

            btnLab1.Click += (s, e) =>
            {
                split.Visible = true;
                split2.Visible = false;
                AppTheme.StyleButton(btnLab1, ButtonVariant.TabActive);
                AppTheme.StyleButton(btnLab2, ButtonVariant.TabIdle);
            };
            btnLab2.Click += (s, e) =>
            {
                split.Visible = false;
                split2.Visible = true;
                AppTheme.StyleButton(btnLab2, ButtonVariant.TabActive);
                AppTheme.StyleButton(btnLab1, ButtonVariant.TabIdle);
            };

            labHost.Controls.Add(split);
            labHost.Controls.Add(split2);
            this.Controls.Add(labHost);
            this.Controls.Add(topLabBar);
        }

        private Button CreateStepBtn(Panel parent, string text, int y)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(14, y),
                Size = new Size(440, 35),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 6, 0),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btn, ButtonVariant.Secondary);
            parent.Controls.Add(btn);
            return btn;
        }

        private void MarkStepDone(Button btn)
        {
            btn.BackColor = AppTheme.SuccessSoft;
            btn.ForeColor = AppTheme.SuccessText;
            btn.FlatAppearance.BorderColor = AppTheme.Success;
            btn.FlatAppearance.MouseOverBackColor = AppTheme.SuccessSoft;
        }

        private void UpdateStatus(string text, Color bg, Color fg)
        {
            _lblHvStatus.Text = text;
            _lblHvStatus.BackColor = bg;
            _lblHvStatus.ForeColor = fg;
        }

        private void Log(string msg)
        {
            _rtbLabLog.AppendText(msg + "\n\n");
            _rtbLabLog.SelectionStart = _rtbLabLog.Text.Length;
            _rtbLabLog.ScrollToCaret();
        }
    }
}
