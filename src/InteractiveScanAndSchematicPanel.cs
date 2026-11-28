using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EvHevMasterApp
{
    // ANA KONTEYNER: 1) CANLI TARAMA CİHAZI SİMÜLATÖRÜ VE 2) TIKLANABİLİR DEVRE ŞEMASI
    public class ScanAndSchematicContainerControl : Panel
    {
        private Button _btnModeScan;
        private Button _btnModeSchematic;
        private LiveScanToolSimulatorControl _scanControl;
        private ClickableSchematicLabControl _schematicControl;

        public ScanAndSchematicContainerControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = AppTheme.BgCanvas;
            BuildContainerUi();
        }

        public void ShowSubMode(int modeIndex)
        {
            if (modeIndex == 0)
            {
                _scanControl.Visible = true;
                _schematicControl.Visible = false;
                AppTheme.StyleButton(_btnModeScan, ButtonVariant.TabActive);
                AppTheme.StyleButton(_btnModeSchematic, ButtonVariant.TabIdle);
            }
            else
            {
                _scanControl.Visible = false;
                _schematicControl.Visible = true;
                AppTheme.StyleButton(_btnModeSchematic, ButtonVariant.TabActive);
                AppTheme.StyleButton(_btnModeScan, ButtonVariant.TabIdle);
            }
        }

        private void BuildContainerUi()
        {
            TableLayoutPanel topBar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 46,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = AppTheme.BgCanvas,
                Padding = new Padding(0, 0, 0, 8)
            };
            topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            _btnModeScan = new Button
            {
                Text = "📟 1. CANLI TARAMA CİHAZI (14 Blok Voltajı, MG1/MG2 PID & Arıza Bulma)",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 5, 0),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            AppTheme.StyleButton(_btnModeScan, ButtonVariant.TabActive);

            _btnModeSchematic = new Button
            {
                Text = "🔌 2. TIKLANABİLİR HV DEVRE ŞEMASI & SANAL MULTİMETRE (TP1–TP16)",
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 0, 0, 0),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            AppTheme.StyleButton(_btnModeSchematic, ButtonVariant.TabIdle);

            _btnModeScan.Click += (s, e) => ShowSubMode(0);
            _btnModeSchematic.Click += (s, e) => ShowSubMode(1);

            topBar.Controls.Add(_btnModeScan, 0, 0);
            topBar.Controls.Add(_btnModeSchematic, 1, 0);

            Panel host = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.BgCanvas };
            _scanControl = new LiveScanToolSimulatorControl { Dock = DockStyle.Fill, Visible = true };
            _schematicControl = new ClickableSchematicLabControl { Dock = DockStyle.Fill, Visible = false };

            host.Controls.Add(_scanControl);
            host.Controls.Add(_schematicControl);

            this.Controls.Add(host);
            this.Controls.Add(topBar);
        }
    }

    // ========================================================================================================
    // MODÜL 1: TARAMA CİHAZI (CANLI VERİ / PID STREAM) SİMÜLATÖRÜ
    // ========================================================================================================
    public class LiveScanToolSimulatorControl : Panel
    {
        private Timer _timer;
        private Random _rng = new Random();
        private bool _isFrozen = false;
        private int _faultScenario = 1;
        private int _driveLoadMode = 1;
        private int _selectedBlockIndex = 8;
        private int _solvedCount = 0;

        private double[] _blockVolts = new double[14];
        private double[] _blockResMilliOhm = new double[14];
        private Rectangle[] _blockRects = new Rectangle[14];

        private double _soc = 62.0;
        private double _packCurrent = 160.0;
        private double _totalPackVolt = 210.0;
        private double _maxBlockV = 15.2;
        private double _minBlockV = 15.0;
        private double _deltaBlockV = 0.2;
        private int _mg1Rpm = 3200;
        private int _mg1Torque = -42;
        private int _mg2Rpm = 2850;
        private int _mg2Torque = 215;
        private int _iceRpm = 2200;
        private int _iceTorque = 118;
        private double _invTemp = 54.0;
        private double _mg2Temp = 68.0;
        private double _pumpFlowLpm = 14.2;
        private double _isoMegOhm = 22.0;

        private List<double> _histDeltaV = new List<double>();
        private List<double> _histInvTemp = new List<double>();
        private List<double> _histMg2Temp = new List<double>();

        private ComboBox _cmbFaultScenario;
        private Button[] _btnDriveModes = new Button[4];
        private Button _btnFreeze;
        private Panel _canvasBlocks;
        private ListBox _lstLivePids;
        private ComboBox _cmbSuspectChoice;
        private Label _lblFeedback;
        private Label _lblTopSummary;

        public LiveScanToolSimulatorControl()
        {
            this.DoubleBuffered = true;
            this.BackColor = AppTheme.BgCanvas;
            BuildUi();
            ApplyScenarioValues();

            _timer = new Timer { Interval = 220 };
            _timer.Tick += (s, e) =>
            {
                if (!_isFrozen && this.Visible)
                {
                    StepSimulation();
                    _canvasBlocks.Invalidate();
                    UpdatePidListText();
                }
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
            CardPanel topPanel = new CardPanel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                Padding = new Padding(12, 8, 12, 8)
            };

            FlowLayoutPanel row1 = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 36,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = AppTheme.BgSurface
            };

            Label lblScn = new Label
            {
                Text = "Senaryo:",
                ForeColor = AppTheme.AccentText,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(0, 6, 4, 0)
            };

            _cmbFaultScenario = new ComboBox
            {
                Width = 370,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 2, 8, 0)
            };
            AppTheme.StyleComboBox(_cmbFaultScenario);
            _cmbFaultScenario.Items.AddRange(new object[]
            {
                "Senaryo 1: Sağlam Araç (Tüm 14 Blok ve PID Normal)",
                "Senaryo 2: Bozuk Blok #9 (68 mΩ -> Yükte Çöküyor! P0A80)",
                "Senaryo 3: Bozuk Blok #4 (Kısa Devre -> 12.6V! P0A7F)",
                "Senaryo 4: Blok #1 Aşırı Gerilim (18.3V Sınır Dışı! P3302)",
                "Senaryo 5: İnvertör Pompası Durmuş (0 L/dk -> 118°C! P0A93)",
                "Senaryo 6: MG2 Stator Kısa Devresi (148°C! P0A2F)",
                "Senaryo 7: Benzinli Motor Ateşlemesiz (ICE Tork Negatif! P3190)"
            });
            _cmbFaultScenario.SelectedIndex = 1;
            _cmbFaultScenario.SelectedIndexChanged += (s, e) =>
            {
                _faultScenario = _cmbFaultScenario.SelectedIndex;
                ResetHistory();
                ApplyScenarioValues();
                _lblFeedback.Text = "🔍 Yeni senaryo yüklendi! Sürüş modları arasında geçerek 14 blok voltajını ve canlı PID verilerini inceleyin.";
                _lblFeedback.BackColor = AppTheme.WarningSoft;
                _lblFeedback.ForeColor = AppTheme.WarningText;
            };

            Button btnRandom = new Button
            {
                Text = "🎲 Rastgele Arıza",
                Size = new Size(125, 28),
                Margin = new Padding(0, 1, 6, 0),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btnRandom, ButtonVariant.Success);
            btnRandom.Click += (s, e) =>
            {
                _faultScenario = _rng.Next(1, 7);
                _cmbFaultScenario.SelectedIndex = _faultScenario;
                _lblFeedback.Text = "🎲 RASTGELE ARIZA ENJEKTE EDİLDİ! Canlı 14 blok ve PID değerlerine bakarak kök nedeni bulun.";
            };

            _btnFreeze = new Button
            {
                Text = "⏸️ Dondur (Freeze)",
                Size = new Size(135, 28),
                Margin = new Padding(0, 1, 8, 0),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };
            AppTheme.StyleButton(_btnFreeze, ButtonVariant.Secondary);
            _btnFreeze.Click += (s, e) =>
            {
                _isFrozen = !_isFrozen;
                _btnFreeze.Text = _isFrozen ? "▶️ Devam Ettir" : "⏸️ Dondur (Freeze)";
                AppTheme.StyleButton(_btnFreeze, _isFrozen ? ButtonVariant.Danger : ButtonVariant.Secondary);
            };

            _lblTopSummary = new Label
            {
                Text = "🏆 Bulunan: 0",
                AutoSize = true,
                Padding = new Padding(4, 6, 0, 0),
                ForeColor = AppTheme.SuccessText,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            row1.Controls.AddRange(new Control[] { lblScn, _cmbFaultScenario, btnRandom, _btnFreeze, _lblTopSummary });

            TableLayoutPanel row2 = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = AppTheme.BgSurface,
                Padding = new Padding(0, 4, 0, 0)
            };
            row2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110f));
            row2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            row2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            row2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            row2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            Label lblLoad = new Label
            {
                Text = "SÜRÜŞ YÜKÜ:",
                ForeColor = AppTheme.TextSecondary,
                Font = new Font("Segoe UI", 8.4f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            row2.Controls.Add(lblLoad, 0, 0);

            string[] modeTitles = new[]
            {
                "🟢 1. Rölanti (0 A)",
                "🚀 2. Tam Gaz (+165 A)",
                "🔋 3. Rejen (-110 A)",
                "🛣️ 4. Seyir (+38 A)"
            };
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                Button b = new Button
                {
                    Text = modeTitles[i],
                    Dock = DockStyle.Fill,
                    Margin = new Padding(3, 1, 3, 1),
                    Font = new Font("Segoe UI", 8.4f, FontStyle.Bold)
                };
                AppTheme.StyleButton(b, i == _driveLoadMode ? ButtonVariant.TabActive : ButtonVariant.TabIdle);
                b.Click += (s, e) => SetDriveLoadMode(idx);
                _btnDriveModes[i] = b;
                row2.Controls.Add(b, i + 1, 0);
            }

            topPanel.Controls.Add(row2);
            topPanel.Controls.Add(row1);

            TableLayoutPanel mainSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = AppTheme.BgCanvas
            };
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));

            CardPanel leftCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                Padding = new Padding(8),
                Margin = new Padding(0, 0, 6, 0)
            };
            _canvasBlocks = new DoubleBufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.InstrumentBg,
                Cursor = Cursors.Hand
            };
            _canvasBlocks.Paint += OnPaintBlocksAndChart;
            _canvasBlocks.MouseClick += OnCanvasBlocksMouseClick;
            leftCard.Controls.Add(_canvasBlocks);

            CardPanel rightPanel = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = AppTheme.Accent,
                Margin = new Padding(6, 0, 0, 0),
                Padding = new Padding(12)
            };

            Label lblPidHeader = new Label
            {
                Text = "📟 CANLI TARAMA VERİ AKIŞI (PID STREAM):",
                ForeColor = AppTheme.Accent,
                Font = new Font("Segoe UI", 9.1f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 24
            };

            _lstLivePids = new ListBox
            {
                Dock = DockStyle.Top,
                Height = 300,
                BackColor = AppTheme.InstrumentBg,
                ForeColor = AppTheme.InstrumentText,
                Font = new Font("Consolas", 9.4f, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                ItemHeight = 23
            };
            _lstLivePids.SelectedIndexChanged += OnLivePidSelected;

            Panel diagBox = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSubtle,
                Padding = new Padding(10)
            };

            Label lblDiagTitle = new Label
            {
                Text = "🕵️‍♂️ BOZUK BLOĞU VEYA ANORMAL DEĞERİ SEÇİN:",
                ForeColor = AppTheme.TextPrimary,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(10, 8),
                AutoSize = true
            };

            Label lblDiagHelp = new Label
            {
                Text = "Soldaki grafikten bloğa tıklayabilir veya listeden seçip doğrulayabilirsiniz:",
                ForeColor = AppTheme.TextSecondary,
                Font = new Font("Segoe UI", 8.2f),
                Location = new Point(10, 29),
                AutoSize = true
            };

            _cmbSuspectChoice = new ComboBox
            {
                Location = new Point(10, 52),
                Size = new Size(460, 26),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            AppTheme.StyleComboBox(_cmbSuspectChoice);
            _cmbSuspectChoice.Items.AddRange(new object[]
            {
                "0. Sistemde Arıza Yok — Tüm Değerler Normal",
                "1. Blok #1 Aşırı Gerilim Hatası (>18.0V — P3302)",
                "2. Blok #4 İç Hücre Kısa Devresi (~12.6V — P0A7F)",
                "3. Blok #9 Zayıf / 68 mΩ -> Yükte Çöküyor (P0A80)",
                "4. İnvertör Su Pompası Durmuş (0 L/dk, >110°C — P0A93)",
                "5. MG2 Stator Sargı Kısa Devresi (>140°C — P0A2F)",
                "6. Benzinli Motor (ICE) Ateşleme Yok (Negatif Tork — P3190)"
            });
            _cmbSuspectChoice.SelectedIndex = 3;

            Button btnVerify = new Button
            {
                Text = "✅ SEÇİLEN TEŞHİSİ DOĞRULA",
                Location = new Point(10, 86),
                Size = new Size(460, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btnVerify, ButtonVariant.Success);
            btnVerify.Click += OnVerifyDiagnosis;

            _lblFeedback = new Label
            {
                Location = new Point(10, 128),
                Size = new Size(460, 118),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.BgSurface,
                ForeColor = AppTheme.TextBody,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Padding = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "📌 NASIL KULLANILIR? 'Tam Gaz (+165 A)' ve 'Rölanti (0 A)' arasında geçiş yaparak çöken bloğu, sıcaklığı veya debiyi tespit edin."
            };

            diagBox.Controls.AddRange(new Control[] { lblDiagTitle, lblDiagHelp, _cmbSuspectChoice, btnVerify, _lblFeedback });

            rightPanel.Controls.Add(diagBox);
            rightPanel.Controls.Add(_lstLivePids);
            rightPanel.Controls.Add(lblPidHeader);

            mainSplit.Controls.Add(leftCard, 0, 0);
            mainSplit.Controls.Add(rightPanel, 1, 0);

            this.Controls.Add(mainSplit);
            this.Controls.Add(topPanel);
        }

        private void SetDriveLoadMode(int mode)
        {
            _driveLoadMode = mode;
            for (int i = 0; i < 4; i++)
            {
                AppTheme.StyleButton(_btnDriveModes[i], i == mode ? ButtonVariant.TabActive : ButtonVariant.TabIdle);
            }
            StepSimulation();
            _canvasBlocks.Invalidate();
            UpdatePidListText();
        }

        private void ResetHistory()
        {
            _histDeltaV.Clear();
            _histInvTemp.Clear();
            _histMg2Temp.Clear();
        }

        private void ApplyScenarioValues()
        {
            for (int i = 0; i < 14; i++)
                _blockResMilliOhm[i] = 22.0 + (i % 3) * 1.5;

            if (_faultScenario == 1) _blockResMilliOhm[8] = 68.0;
            else if (_faultScenario == 2) _blockResMilliOhm[3] = 48.0;
            else if (_faultScenario == 3) _blockResMilliOhm[0] = 55.0;

            _invTemp = 48.0;
            _mg2Temp = 58.0;
            StepSimulation();
        }

        private void StepSimulation()
        {
            double jitter = (_rng.NextDouble() - 0.5) * 0.04;

            if (_driveLoadMode == 0)
            {
                _packCurrent = 1.8 + (_rng.NextDouble() - 0.5) * 0.4;
                _mg1Rpm = (_faultScenario == 6) ? 1050 : 0;
                _mg1Torque = (_faultScenario == 6) ? -38 : 0;
                _mg2Rpm = 0;
                _mg2Torque = 0;
                _iceRpm = (_faultScenario == 6) ? 1050 : 0;
                _iceTorque = (_faultScenario == 6) ? -25 : 0;
            }
            else if (_driveLoadMode == 1)
            {
                _packCurrent = 165.0 + (_rng.NextDouble() - 0.5) * 4.0;
                _mg1Rpm = (_faultScenario == 6) ? 1080 : 3850 + _rng.Next(-30, 30);
                _mg1Torque = (_faultScenario == 6) ? -45 : -55;
                _mg2Rpm = 3400 + _rng.Next(-25, 25);
                _mg2Torque = 235 + _rng.Next(-4, 5);
                _iceRpm = (_faultScenario == 6) ? 1020 : 3100 + _rng.Next(-20, 20);
                _iceTorque = (_faultScenario == 6) ? -28 : 132 + _rng.Next(-3, 4);
            }
            else if (_driveLoadMode == 2)
            {
                _packCurrent = -110.0 + (_rng.NextDouble() - 0.5) * 3.0;
                _mg1Rpm = -1200 + _rng.Next(-20, 20);
                _mg1Torque = 0;
                _mg2Rpm = 2100 + _rng.Next(-20, 20);
                _mg2Torque = -165 + _rng.Next(-4, 4);
                _iceRpm = 0;
                _iceTorque = 0;
            }
            else
            {
                _packCurrent = 38.0 + (_rng.NextDouble() - 0.5) * 2.0;
                _mg1Rpm = (_faultScenario == 6) ? 1040 : 1850 + _rng.Next(-15, 15);
                _mg1Torque = -22;
                _mg2Rpm = 2250 + _rng.Next(-15, 15);
                _mg2Torque = 68;
                _iceRpm = (_faultScenario == 6) ? 1020 : 1650 + _rng.Next(-10, 10);
                _iceTorque = (_faultScenario == 6) ? -24 : 84;
            }

            double baseVoc = 15.80;
            _totalPackVolt = 0;
            _maxBlockV = -999;
            _minBlockV = 999;

            for (int i = 0; i < 14; i++)
            {
                double voc = baseVoc + ((i % 2 == 0) ? 0.02 : -0.01);
                if (_faultScenario == 2 && i == 3) voc = 13.10;
                else if (_faultScenario == 3 && i == 0) voc = (_driveLoadMode == 2) ? 18.45 : 17.85;
                else if (_faultScenario == 1 && i == 8) voc = (_driveLoadMode == 0) ? 15.68 : 15.10;

                double rOhm = _blockResMilliOhm[i] / 1000.0;
                double v = voc - (_packCurrent * rOhm * 0.14) + jitter * 0.3;

                if (_faultScenario == 1 && i == 8)
                {
                    if (_driveLoadMode == 1) v = 13.15 + jitter;
                    else if (_driveLoadMode == 2) v = 17.65 + jitter;
                }

                _blockVolts[i] = v;
                _totalPackVolt += v;
                if (v > _maxBlockV) _maxBlockV = v;
                if (v < _minBlockV) _minBlockV = v;
            }

            _deltaBlockV = Math.Abs(_maxBlockV - _minBlockV);

            if (_faultScenario == 4)
            {
                _pumpFlowLpm = 0.0;
                double targetInv = (_driveLoadMode == 1) ? 122.0 : 108.0;
                _invTemp = Math.Min(targetInv, _invTemp + 2.4);
                _mg2Temp = 76.0;
            }
            else if (_faultScenario == 5)
            {
                _pumpFlowLpm = 14.0;
                _invTemp = 62.0;
                double targetMg2 = (_driveLoadMode == 1) ? 152.0 : 136.0;
                _mg2Temp = Math.Min(targetMg2, _mg2Temp + 3.1);
            }
            else
            {
                _pumpFlowLpm = (_driveLoadMode == 1) ? 16.5 : 12.4;
                _invTemp = (_driveLoadMode == 1) ? 58.0 + jitter * 5 : 46.0 + jitter * 3;
                _mg2Temp = (_driveLoadMode == 1) ? 74.0 + jitter * 5 : 56.0 + jitter * 3;
            }

            _isoMegOhm = 22.0;

            _histDeltaV.Add(_deltaBlockV);
            _histInvTemp.Add(_invTemp);
            _histMg2Temp.Add(_mg2Temp);
            if (_histDeltaV.Count > 60)
            {
                _histDeltaV.RemoveAt(0);
                _histInvTemp.RemoveAt(0);
                _histMg2Temp.RemoveAt(0);
            }
        }

        private void UpdatePidListText()
        {
            int sel = _lstLivePids.SelectedIndex;
            _lstLivePids.BeginUpdate();
            _lstLivePids.Items.Clear();

            string deltaFlag = _deltaBlockV > 0.30 ? "🚨 [>0.30V!]" : "✅";
            string invFlag = _invTemp > 95.0 ? "🚨 [P0A93!]" : "✅";
            string mg2Flag = _mg2Temp > 120.0 ? "🚨 [P0A2F!]" : "✅";
            string pumpFlag = _pumpFlowLpm < 1.0 ? "🚨 [0 L/dk!]" : "✅";
            string iceFlag = (_faultScenario == 6) ? "🚨 [NEGATİF TORK!]" : "✅";

            _lstLivePids.Items.Add(string.Format("[01] SoC & Toplam Gerilim     : %{0:0.1}  |  {1:0.1} V DC", _soc, _totalPackVolt));
            _lstLivePids.Items.Add(string.Format("[02] Paket Akımı (Amper)      : {0:+0.0;-0.0;0.0} A", _packCurrent));
            _lstLivePids.Items.Add(string.Format("[03] Maks / Min Blok Voltajı  : {0:0.00} V / {1:0.00} V", _maxBlockV, _minBlockV));
            _lstLivePids.Items.Add(string.Format("[04] Blok Farkı (Delta V)     : {0:0.00} V  {1}", _deltaBlockV, deltaFlag));
            _lstLivePids.Items.Add(string.Format("[05] Seçili Blok (#{0})       : {1:0.00} V | {2:0.1} mΩ", _selectedBlockIndex + 1, _blockVolts[_selectedBlockIndex], _blockResMilliOhm[_selectedBlockIndex]));
            _lstLivePids.Items.Add(string.Format("[06] MG1 Devir / Tork         : {0} RPM | {1} Nm", _mg1Rpm, _mg1Torque));
            _lstLivePids.Items.Add(string.Format("[07] MG2 Devir / Tork         : {0} RPM | {1} Nm", _mg2Rpm, _mg2Torque));
            _lstLivePids.Items.Add(string.Format("[08] ICE Devir / Tork         : {0} RPM | {1} Nm {2}", _iceRpm, _iceTorque, iceFlag));
            _lstLivePids.Items.Add(string.Format("[09] İnvertör IGBT Sıcaklığı  : {0:0.1} °C  {1}", _invTemp, invFlag));
            _lstLivePids.Items.Add(string.Format("[10] MG2 Stator Sıcaklığı     : {0:0.1} °C  {1}", _mg2Temp, mg2Flag));
            _lstLivePids.Items.Add(string.Format("[11] Su Pompası Akış Debisi   : {0:0.1} L/dk {1}", _pumpFlowLpm, pumpFlag));
            _lstLivePids.Items.Add(string.Format("[12] HV İzolasyon (LOI)       : > {0:0.0} MΩ ✅", _isoMegOhm));

            if (sel >= 0 && sel < _lstLivePids.Items.Count)
                _lstLivePids.SelectedIndex = sel;
            _lstLivePids.EndUpdate();
        }

        private void OnLivePidSelected(object sender, EventArgs e)
        {
            int idx = _lstLivePids.SelectedIndex;
            if (idx == 8 || idx == 10) _cmbSuspectChoice.SelectedIndex = 4;
            else if (idx == 9) _cmbSuspectChoice.SelectedIndex = 5;
            else if (idx == 7) _cmbSuspectChoice.SelectedIndex = 6;
        }

        private void OnCanvasBlocksMouseClick(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < 14; i++)
            {
                if (_blockRects[i].Contains(e.Location))
                {
                    _selectedBlockIndex = i;
                    if (i == 0) _cmbSuspectChoice.SelectedIndex = 1;
                    else if (i == 3) _cmbSuspectChoice.SelectedIndex = 2;
                    else if (i == 8) _cmbSuspectChoice.SelectedIndex = 3;
                    _canvasBlocks.Invalidate();
                    UpdatePidListText();
                    break;
                }
            }
        }

        private void OnVerifyDiagnosis(object sender, EventArgs e)
        {
            int pick = _cmbSuspectChoice.SelectedIndex;
            int expectedPick = 0;
            if (_faultScenario == 1) expectedPick = 3;
            else if (_faultScenario == 2) expectedPick = 2;
            else if (_faultScenario == 3) expectedPick = 1;
            else if (_faultScenario == 4) expectedPick = 4;
            else if (_faultScenario == 5) expectedPick = 5;
            else if (_faultScenario == 6) expectedPick = 6;

            if (pick == expectedPick)
            {
                _solvedCount++;
                _lblTopSummary.Text = "🏆 Bulunan: " + _solvedCount;
                _lblFeedback.BackColor = AppTheme.SuccessSoft;
                _lblFeedback.ForeColor = AppTheme.SuccessText;

                string exp = "";
                if (_faultScenario == 0) exp = "✅ TEBRİKLER! Tüm 14 blok eşit (Delta V ≤ 0.30V, R_int ~22 mΩ), pompa debisi ve motor sıcaklıkları normal.";
                else if (_faultScenario == 1) exp = "✅ TAM İSABET (BLOK #9 ZAYIF - P0A80)! Blok #9 iç direnci 68 mΩ; Tam Gaz (+165A) yükte 13.1V'a çöküyor, Rejen'de 17.6V'a fırlıyor!";
                else if (_faultScenario == 2) exp = "✅ TAM İSABET (BLOK #4 HÜCRE KISA DEVRESİ - P0A7F)! Yüksüz rölantide bile ~2.5V düşük okuyor!";
                else if (_faultScenario == 3) exp = "✅ TAM İSABET (BLOK #1 AŞIRI GERİLİM - P3302)! Modül #1 gerilimi >18V sınırını aşıyor.";
                else if (_faultScenario == 4) exp = "✅ TAM İSABET (İNVERTÖR POMPASI DURMUŞ - P0A93)! Debi 0.0 L/dk, IGBT sıcaklığı >110°C'ye fırlıyor.";
                else if (_faultScenario == 5) exp = "✅ TAM İSABET (MG2 STATOR KISA DEVRESİ - P0A2F)! Pompa 14 L/dk iken MG2 148°C'ye çıkıyor!";
                else if (_faultScenario == 6) exp = "✅ TAM İSABET (ICE ÇALIŞMIYOR - P3190)! MG1 motoru 1050 RPM çeviriyor ama ICE torku negatif (-25 Nm).";

                _lblFeedback.Text = exp;
            }
            else
            {
                _lblFeedback.BackColor = AppTheme.DangerSoft;
                _lblFeedback.ForeColor = AppTheme.DangerText;
                _lblFeedback.Text = "❌ YANLIŞ TEŞHİS! Üstten 'Tam Gaz (+165 A)' moduna alıp 14 blok Delta V farkına ve sağdaki 🚨 uyarılarına bakın.";
            }
        }

        private void OnPaintBlocksAndChart(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int w = _canvasBlocks.Width;
            int h = _canvasBlocks.Height;
            g.Clear(AppTheme.InstrumentBg);

            int topH = (int)(h * 0.63);
            Rectangle topRect = new Rectangle(8, 8, Math.Max(100, w - 16), Math.Max(100, topH - 12));

            using (SolidBrush bg = new SolidBrush(Color.FromArgb(18, 28, 46)))
            using (Pen border = new Pen(AppTheme.InstrumentGrid, 1f))
            {
                g.FillRectangle(bg, topRect);
                g.DrawRectangle(border, topRect);
            }

            using (Font fTitle = new Font("Segoe UI", 9.2f, FontStyle.Bold))
            using (SolidBrush bCyan = new SolidBrush(Color.FromArgb(56, 189, 248)))
            {
                g.DrawString("🔋 14 BATARYA BLOĞU CANLI GERİLİM (V) & İÇ DİRENÇ (mΩ) — Bloğa Tıklayın", fTitle, bCyan, 18, 14);
            }

            Color deltaColor = _deltaBlockV > 0.30 ? Color.FromArgb(248, 113, 113) : Color.FromArgb(52, 211, 153);
            string summaryLine = string.Format("Paket: {0:0.1}V | Akım: {1:+0.0;-0.0;0.0}A | Maks: {2:0.00}V | Min: {3:0.00}V | ΔV: {4:0.00}V {5}",
                _totalPackVolt, _packCurrent, _maxBlockV, _minBlockV, _deltaBlockV, _deltaBlockV > 0.30 ? "[ARIZA >0.30V!]" : "[NORMAL]");
            using (Font fSum = new Font("Consolas", 9f, FontStyle.Bold))
            using (SolidBrush bDelta = new SolidBrush(deltaColor))
            {
                g.DrawString(summaryLine, fSum, bDelta, 18, 36);
            }

            int chartLeft = 20;
            int chartRight = w - 20;
            int chartTop = 64;
            int chartBottom = topRect.Bottom - 36;
            int chartHeight = Math.Max(80, chartBottom - chartTop);
            int slotW = Math.Max(28, (chartRight - chartLeft) / 14);
            int barW = Math.Max(18, slotW - 10);

            for (int i = 0; i < 14; i++)
            {
                int bx = chartLeft + i * slotW + 4;
                double v = _blockVolts[i];
                double norm = (v - 11.0) / (19.0 - 11.0);
                if (norm < 0.08) norm = 0.08;
                if (norm > 1.0) norm = 1.0;

                int bh = (int)(chartHeight * norm);
                int by = chartBottom - bh;
                _blockRects[i] = new Rectangle(bx - 2, chartTop, barW + 4, chartHeight + 28);

                bool isAbnormal = Math.Abs(v - (_totalPackVolt / 14.0)) > 0.30 || _blockResMilliOhm[i] > 40.0;
                bool isSelected = (i == _selectedBlockIndex);

                Color barColor = isAbnormal ? Color.FromArgb(239, 68, 68) : Color.FromArgb(34, 197, 94);
                if (v > 17.5) barColor = Color.FromArgb(249, 115, 22);

                if (isSelected)
                {
                    using (SolidBrush selBg = new SolidBrush(Color.FromArgb(45, 56, 189, 248)))
                    using (Pen selPen = new Pen(Color.FromArgb(250, 204, 21), 2f))
                    {
                        g.FillRectangle(selBg, _blockRects[i]);
                        g.DrawRectangle(selPen, _blockRects[i]);
                    }
                }

                using (SolidBrush bBar = new SolidBrush(barColor))
                using (Pen pBar = new Pen(Color.White, isSelected ? 1.5f : 0.5f))
                {
                    g.FillRectangle(bBar, bx, by, barW, bh);
                    g.DrawRectangle(pBar, bx, by, barW, bh);
                }

                using (Font fV = new Font("Consolas", 7.8f, FontStyle.Bold))
                using (SolidBrush bV = new SolidBrush(isAbnormal ? Color.FromArgb(250, 204, 21) : Color.White))
                {
                    g.DrawString(v.ToString("0.00") + "V", fV, bV, bx - 2, by - 15);
                }

                using (Font fLbl = new Font("Segoe UI", 7.5f, FontStyle.Bold))
                using (SolidBrush bLbl = new SolidBrush(Color.FromArgb(203, 213, 225)))
                using (SolidBrush bRes = new SolidBrush(_blockResMilliOhm[i] > 40 ? Color.FromArgb(248, 113, 113) : Color.FromArgb(56, 189, 248)))
                {
                    g.DrawString("B" + (i + 1), fLbl, bLbl, bx + 4, chartBottom + 2);
                    g.DrawString(_blockResMilliOhm[i].ToString("0") + "mΩ", fLbl, bRes, bx, chartBottom + 16);
                }
            }

            Rectangle botRect = new Rectangle(8, topH + 2, Math.Max(100, w - 16), Math.Max(60, h - topH - 10));
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(14, 22, 38)))
            using (Pen border = new Pen(AppTheme.InstrumentGrid, 1f))
            {
                g.FillRectangle(bg, botRect);
                g.DrawRectangle(border, botRect);
            }

            using (Font fSub = new Font("Segoe UI", 8.6f, FontStyle.Bold))
            using (SolidBrush bTitle = new SolidBrush(Color.FromArgb(250, 204, 21)))
            {
                string chartLegend = string.Format("📈 CANLI TREND  —  [Yeşil] ΔV: {0:0.00}V  |  [Mavi] İnvertör: {1:0.0}°C  |  [Turuncu] MG2: {2:0.0}°C",
                    _deltaBlockV, _invTemp, _mg2Temp);
                g.DrawString(chartLegend, fSub, bTitle, botRect.Left + 10, botRect.Top + 6);
            }

            Rectangle plotArea = new Rectangle(botRect.Left + 14, botRect.Top + 28, Math.Max(40, botRect.Width - 28), Math.Max(40, botRect.Height - 36));
            using (Pen gridPen = new Pen(AppTheme.InstrumentGrid, 1f) { DashStyle = DashStyle.Dot })
            {
                g.DrawLine(gridPen, plotArea.Left, plotArea.Top + plotArea.Height / 2, plotArea.Right, plotArea.Top + plotArea.Height / 2);
            }

            DrawHistoryCurve(g, plotArea, _histDeltaV, 0.0, 3.0, Color.FromArgb(52, 211, 153));
            DrawHistoryCurve(g, plotArea, _histInvTemp, 20.0, 160.0, Color.FromArgb(56, 189, 248));
            DrawHistoryCurve(g, plotArea, _histMg2Temp, 20.0, 160.0, Color.FromArgb(249, 115, 22));
        }

        private void DrawHistoryCurve(Graphics g, Rectangle area, List<double> data, double minVal, double maxVal, Color color)
        {
            if (data.Count < 2) return;
            PointF[] pts = new PointF[data.Count];
            for (int i = 0; i < data.Count; i++)
            {
                float x = area.Left + (i / 59f) * area.Width;
                double norm = (data[i] - minVal) / Math.Max(0.001, maxVal - minVal);
                if (norm < 0) norm = 0;
                if (norm > 1) norm = 1;
                float y = area.Bottom - (float)(norm * area.Height);
                pts[i] = new PointF(x, y);
            }
            using (Pen p = new Pen(color, 2f))
            {
                g.DrawLines(p, pts);
            }
        }
    }

    // ========================================================================================================
    // MODÜL 2: TIKLANABİLİR YÜKSEK GERİLİM DEVRE ŞEMASI VE SANAL MULTİMETRE LABORATUVARI
    // ========================================================================================================
    public class ClickableSchematicLabControl : Panel
    {
        private class SchematicNode
        {
            public int Id;
            public string Code;
            public string Name;
            public string Group;
            public float RelX;
            public float RelY;
            public Point ScreenPt;
        }

        private List<SchematicNode> _nodes = new List<SchematicNode>();
        private int _redNodeIdx = 0;
        private int _blackNodeIdx = 1;
        private int _activeClickProbe = 0;
        private int _circuitScenario = 0;
        private int _meterMode = 0;
        private bool _powerLiveReady = true;
        private Random _rng = new Random();

        private ComboBox _cmbScenario;
        private Button _btnPowerToggle;
        private Button _btnProbeToggle;
        private Button[] _btnMeterModes = new Button[4];
        private DoubleBufferedPanel _schematicCanvas;
        private ComboBox _cmbRedProbe;
        private ComboBox _cmbBlackProbe;
        private Label _lblLcdHeader;
        private Label _lblLcdValue;
        private RichTextBox _rtbMeterAnalysis;
        private ComboBox _cmbFaultPick;
        private Label _lblFaultVerifyResult;

        public ClickableSchematicLabControl()
        {
            this.DoubleBuffered = true;
            this.BackColor = AppTheme.BgCanvas;
            InitializeNodes();
            BuildUi();
            UpdateMeasurement();
        }

        private void InitializeNodes()
        {
            _nodes.Add(new SchematicNode { Id = 1, Code = "TP1", Name = "TP1: HV Batarya (+) Kutup Çıkışı", Group = "BAT", RelX = 0.09f, RelY = 0.24f });
            _nodes.Add(new SchematicNode { Id = 2, Code = "TP2", Name = "TP2: HV Batarya (-) Kutup Çıkışı", Group = "BAT", RelX = 0.09f, RelY = 0.64f });
            _nodes.Add(new SchematicNode { Id = 3, Code = "TP3", Name = "TP3: Servis Fişi (MSD) & Pyro-Fuse Çıkışı", Group = "BAT", RelX = 0.23f, RelY = 0.24f });

            _nodes.Add(new SchematicNode { Id = 4, Code = "TP4", Name = "TP4: SMR1 Ana (+) Kontaktör Çıkışı (İnvertör HV+)", Group = "BDU", RelX = 0.43f, RelY = 0.24f });
            _nodes.Add(new SchematicNode { Id = 5, Code = "TP5", Name = "TP5: SMR3 Ön-Şarj Direnci (30 Ω) Çıkışı", Group = "BDU", RelX = 0.35f, RelY = 0.41f });
            _nodes.Add(new SchematicNode { Id = 6, Code = "TP6", Name = "TP6: SMR2 Ana (-) Kontaktör Çıkışı (İnvertör HV-)", Group = "BDU", RelX = 0.43f, RelY = 0.64f });

            _nodes.Add(new SchematicNode { Id = 7, Code = "TP7", Name = "TP7: MG2 Stator Faz U Terminali", Group = "MOT", RelX = 0.84f, RelY = 0.19f });
            _nodes.Add(new SchematicNode { Id = 8, Code = "TP8", Name = "TP8: MG2 Stator Faz V Terminali", Group = "MOT", RelX = 0.84f, RelY = 0.34f });
            _nodes.Add(new SchematicNode { Id = 9, Code = "TP9", Name = "TP9: MG2 Stator Faz W Terminali", Group = "MOT", RelX = 0.84f, RelY = 0.49f });

            _nodes.Add(new SchematicNode { Id = 10, Code = "TP10", Name = "TP10: HV Klima Kompresörü (ESCC) HV+ Girişi", Group = "AC", RelX = 0.62f, RelY = 0.64f });
            _nodes.Add(new SchematicNode { Id = 11, Code = "TP11", Name = "TP11: Resolver F14 Pin 2-5 (Uyarma 8-15 Ω)", Group = "RES", RelX = 0.84f, RelY = 0.68f });
            _nodes.Add(new SchematicNode { Id = 12, Code = "TP12", Name = "TP12: Resolver F14 Pin 1-8 (Sinüs 20-35 Ω)", Group = "RES", RelX = 0.84f, RelY = 0.83f });

            _nodes.Add(new SchematicNode { Id = 13, Code = "TP13", Name = "TP13: OBD-II DLC Pin 6 (CAN-H)", Group = "CAN", RelX = 0.20f, RelY = 0.86f });
            _nodes.Add(new SchematicNode { Id = 14, Code = "TP14", Name = "TP14: OBD-II DLC Pin 14 (CAN-L)", Group = "CAN", RelX = 0.38f, RelY = 0.86f });

            _nodes.Add(new SchematicNode { Id = 15, Code = "TP15", Name = "TP15: İnvertör Metal Muhafaza Gövdesi", Group = "GND", RelX = 0.62f, RelY = 0.43f });
            _nodes.Add(new SchematicNode { Id = 16, Code = "TP16", Name = "TP16: Araç Ana Şasi Toprak Noktası (GND)", Group = "GND", RelX = 0.62f, RelY = 0.86f });
        }

        private void BuildUi()
        {
            CardPanel topPanel = new CardPanel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                Padding = new Padding(12, 8, 12, 8)
            };

            FlowLayoutPanel row1 = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 36,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = AppTheme.BgSurface
            };

            Label lblScn = new Label
            {
                Text = "Devre:",
                ForeColor = AppTheme.AccentText,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(0, 6, 4, 0)
            };

            _cmbScenario = new ComboBox
            {
                Width = 310,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 2, 6, 0)
            };
            AppTheme.StyleComboBox(_cmbScenario);
            _cmbScenario.Items.AddRange(new object[]
            {
                "Senaryo 1: Sağlam Devre (Tüm Ölçümler Normal)",
                "Senaryo 2: HV Klima Kaçağı (TP10↔TP16 = 0.04 MΩ! P0AA6)",
                "Senaryo 3: SMR3 Ön-Şarj Direnci Açık (TP3↔TP5 = OL)",
                "Senaryo 4: CAN-Bus Hat Kopukluğu (TP13↔TP14 = 120 Ω)",
                "Senaryo 5: MG2 Stator Kısa Devre (TP7↔TP9 = 9.8 mΩ)",
                "Senaryo 6: Resolver Sinüs Bobini Açık (TP12 = OL)",
                "Senaryo 7: Eşpotansiyel Hatası (TP15↔TP16 = 4.85 Ω)"
            });
            _cmbScenario.SelectedIndex = 0;
            _cmbScenario.SelectedIndexChanged += (s, e) =>
            {
                _circuitScenario = _cmbScenario.SelectedIndex;
                UpdateMeasurement();
                _schematicCanvas.Invalidate();
            };

            Button btnRandScn = new Button
            {
                Text = "🎲 Rastgele",
                Size = new Size(98, 28),
                Margin = new Padding(0, 1, 6, 0),
                Font = new Font("Segoe UI", 8.4f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btnRandScn, ButtonVariant.Success);
            btnRandScn.Click += (s, e) =>
            {
                _circuitScenario = _rng.Next(1, 7);
                _cmbScenario.SelectedIndex = _circuitScenario;
            };

            _btnPowerToggle = new Button
            {
                Text = "⚡ READY (400V) - Gücü Kes",
                Size = new Size(210, 28),
                Margin = new Padding(0, 1, 6, 0),
                Font = new Font("Segoe UI", 8.4f, FontStyle.Bold)
            };
            AppTheme.StyleButton(_btnPowerToggle, ButtonVariant.Danger);
            _btnPowerToggle.Click += (s, e) =>
            {
                _powerLiveReady = !_powerLiveReady;
                _btnPowerToggle.Text = _powerLiveReady ? "⚡ READY (400V) - Gücü Kes" : "🛡️ GÜÇ KESİLDİ (0V Uygun)";
                AppTheme.StyleButton(_btnPowerToggle, _powerLiveReady ? ButtonVariant.Danger : ButtonVariant.Success);
                UpdateMeasurement();
                _schematicCanvas.Invalidate();
            };

            _btnProbeToggle = new Button
            {
                Text = "🖱️ Sol=🔴+  |  Sağ=⚫-",
                Size = new Size(195, 28),
                Margin = new Padding(0, 1, 0, 0),
                Font = new Font("Segoe UI", 8.3f, FontStyle.Bold)
            };
            AppTheme.StyleButton(_btnProbeToggle, ButtonVariant.Secondary);
            _btnProbeToggle.Click += (s, e) =>
            {
                _activeClickProbe = (_activeClickProbe == 0) ? 1 : 0;
                _btnProbeToggle.Text = (_activeClickProbe == 0)
                    ? "🖱️ Sol=🔴+  |  Sağ=⚫-"
                    : "🖱️ Sol Tık ⚫SİYAH Probu Taşır";
            };

            row1.Controls.AddRange(new Control[] { lblScn, _cmbScenario, btnRandScn, _btnPowerToggle, _btnProbeToggle });

            TableLayoutPanel row2 = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = AppTheme.BgSurface,
                Padding = new Padding(0, 4, 0, 0)
            };
            row2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80f));
            row2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            row2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            row2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            row2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            Label lblMeter = new Label
            {
                Text = "KADEME:",
                ForeColor = AppTheme.TextSecondary,
                Font = new Font("Segoe UI", 8.4f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            row2.Controls.Add(lblMeter, 0, 0);

            string[] meterLabels = new[]
            {
                "1. ⚡ DC VOLT (1000V)",
                "2. Ω OHMMETRE (Ω)",
                "3. 🔬 KELVİN mΩ",
                "4. 🛡️ MEGOHMMETRE (MΩ)"
            };
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                Button b = new Button
                {
                    Text = meterLabels[i],
                    Dock = DockStyle.Fill,
                    Margin = new Padding(3, 1, 3, 1),
                    Font = new Font("Segoe UI", 8.4f, FontStyle.Bold)
                };
                AppTheme.StyleButton(b, i == _meterMode ? ButtonVariant.TabActive : ButtonVariant.TabIdle);
                b.Click += (s, e) => SetMeterMode(idx);
                _btnMeterModes[i] = b;
                row2.Controls.Add(b, i + 1, 0);
            }

            topPanel.Controls.Add(row2);
            topPanel.Controls.Add(row1);

            TableLayoutPanel mainSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = AppTheme.BgCanvas
            };
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));

            CardPanel schematicCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                Padding = new Padding(8),
                Margin = new Padding(0, 0, 6, 0)
            };
            _schematicCanvas = new DoubleBufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.InstrumentBg,
                Cursor = Cursors.Cross
            };
            _schematicCanvas.Paint += OnPaintSchematic;
            _schematicCanvas.MouseDown += OnSchematicMouseDown;
            schematicCard.Controls.Add(_schematicCanvas);

            CardPanel rightPanel = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = AppTheme.Warning,
                Margin = new Padding(6, 0, 0, 0),
                Padding = new Padding(12)
            };

            Label lblRightTitle = new Label
            {
                Text = "📟 FLUKE 1587 / CAT III 1000V SANAL ÖLÇÜM CİHAZI",
                ForeColor = AppTheme.TextPrimary,
                Font = new Font("Segoe UI", 9.3f, FontStyle.Bold),
                Location = new Point(12, 10),
                AutoSize = true
            };

            Label lRed = new Label { Text = "🔴 Kırmızı Prob (+):", ForeColor = AppTheme.DangerText, Font = new Font("Segoe UI", 8.6f, FontStyle.Bold), Location = new Point(12, 38), AutoSize = true };
            _cmbRedProbe = new ComboBox
            {
                Location = new Point(140, 35),
                Size = new Size(310, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            AppTheme.StyleComboBox(_cmbRedProbe);

            Label lBlk = new Label { Text = "⚫ Siyah Prob (-):", ForeColor = AppTheme.TextBody, Font = new Font("Segoe UI", 8.6f, FontStyle.Bold), Location = new Point(12, 68), AutoSize = true };
            _cmbBlackProbe = new ComboBox
            {
                Location = new Point(140, 65),
                Size = new Size(310, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            AppTheme.StyleComboBox(_cmbBlackProbe);

            foreach (var n in _nodes)
            {
                _cmbRedProbe.Items.Add(n.Name);
                _cmbBlackProbe.Items.Add(n.Name);
            }
            _cmbRedProbe.SelectedIndex = _redNodeIdx;
            _cmbBlackProbe.SelectedIndex = _blackNodeIdx;

            _cmbRedProbe.SelectedIndexChanged += (s, e) =>
            {
                _redNodeIdx = _cmbRedProbe.SelectedIndex;
                UpdateMeasurement();
                _schematicCanvas.Invalidate();
            };
            _cmbBlackProbe.SelectedIndexChanged += (s, e) =>
            {
                _blackNodeIdx = _cmbBlackProbe.SelectedIndex;
                UpdateMeasurement();
                _schematicCanvas.Invalidate();
            };

            Panel lcdBox = new Panel
            {
                Location = new Point(12, 98),
                Size = new Size(438, 102),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.LcdBg,
                BorderStyle = BorderStyle.FixedSingle
            };

            _lblLcdHeader = new Label
            {
                Text = "MOD: DC VOLT  |  TP1 (+) ↔ TP2 (-)",
                Font = new Font("Consolas", 9f, FontStyle.Bold),
                ForeColor = AppTheme.LcdText,
                Location = new Point(8, 6),
                AutoSize = true
            };

            _lblLcdValue = new Label
            {
                Text = "402.4 V DC",
                Font = new Font("Consolas", 21f, FontStyle.Bold),
                ForeColor = AppTheme.LcdText,
                Location = new Point(6, 30),
                Size = new Size(424, 64),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleCenter
            };

            lcdBox.Controls.Add(_lblLcdHeader);
            lcdBox.Controls.Add(_lblLcdValue);

            _rtbMeterAnalysis = new RichTextBox
            {
                Location = new Point(12, 208),
                Size = new Size(438, 150),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.BgSubtle,
                ForeColor = AppTheme.TextPrimary,
                Font = new Font("Segoe UI", 9.3f),
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblDiag = new Label
            {
                Text = "🛠️ BULDUĞUNUZ DEVRE ARIZASINI ONAYLAYIN:",
                ForeColor = AppTheme.SuccessText,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Location = new Point(12, 368),
                AutoSize = true
            };

            _cmbFaultPick = new ComboBox
            {
                Location = new Point(12, 392),
                Size = new Size(438, 26),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            AppTheme.StyleComboBox(_cmbFaultPick);
            _cmbFaultPick.Items.AddRange(new object[]
            {
                "0. Devre Tamamen Sağlam",
                "1. HV Klima Kompresörü (TP10↔TP16) Kaçak — P0AA6",
                "2. SMR3 Ön-Şarj Direnci (TP3↔TP5) Açık Devre",
                "3. CAN-Bus Hattında (TP13↔TP14) Kopukluk (120 Ω)",
                "4. MG2 Stator Sargısında (TP7↔TP9) Kısa Devre — P0A2F",
                "5. Resolver Sinüs Bobininde (TP12) Açık Devre — P0A3F",
                "6. İnvertör Gövdesi (TP15↔TP16) Eşpotansiyel Hatası"
            });
            _cmbFaultPick.SelectedIndex = 0;

            Button btnCheckFault = new Button
            {
                Text = "✅ DEVRE TEŞHİSİMİ KONTROL ET",
                Location = new Point(12, 424),
                Size = new Size(438, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btnCheckFault, ButtonVariant.Success);
            btnCheckFault.Click += (s, e) =>
            {
                if (_cmbFaultPick.SelectedIndex == _circuitScenario)
                {
                    _lblFaultVerifyResult.BackColor = AppTheme.SuccessSoft;
                    _lblFaultVerifyResult.ForeColor = AppTheme.SuccessText;
                    _lblFaultVerifyResult.Text = "🏆 DOĞRU TEŞHİS! Doğru test noktaları ve kademeyle kök nedeni tespit ettiniz!";
                }
                else
                {
                    _lblFaultVerifyResult.BackColor = AppTheme.DangerSoft;
                    _lblFaultVerifyResult.ForeColor = AppTheme.DangerText;
                    _lblFaultVerifyResult.Text = "❌ YANLIŞ SEÇİM! Uygun kademeye alıp 'Gücü Kes' modunda TP noktalarını ölçün.";
                }
            };

            _lblFaultVerifyResult = new Label
            {
                Location = new Point(12, 464),
                Size = new Size(438, 64),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.BgSubtle,
                ForeColor = AppTheme.TextBody,
                Font = new Font("Segoe UI", 8.6f, FontStyle.Bold),
                Padding = new Padding(8),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "💡 Şema üzerindeki TP1..TP16 düğümlerine SOL tık = 🔴 Kırmızı (+), SAĞ tık = ⚫ Siyah (-) yerleştirir."
            };

            rightPanel.Controls.AddRange(new Control[]
            {
                lblRightTitle, lRed, _cmbRedProbe, lBlk, _cmbBlackProbe,
                lcdBox, _rtbMeterAnalysis, lblDiag, _cmbFaultPick, btnCheckFault, _lblFaultVerifyResult
            });

            mainSplit.Controls.Add(schematicCard, 0, 0);
            mainSplit.Controls.Add(rightPanel, 1, 0);

            this.Controls.Add(mainSplit);
            this.Controls.Add(topPanel);
        }

        private void SetMeterMode(int mode)
        {
            _meterMode = mode;
            for (int i = 0; i < 4; i++)
            {
                AppTheme.StyleButton(_btnMeterModes[i], i == mode ? ButtonVariant.TabActive : ButtonVariant.TabIdle);
            }
            UpdateMeasurement();
            _schematicCanvas.Invalidate();
        }

        private void OnSchematicMouseDown(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                Point pt = _nodes[i].ScreenPt;
                double dist = Math.Sqrt((e.X - pt.X) * (e.X - pt.X) + (e.Y - pt.Y) * (e.Y - pt.Y));
                if (dist <= 22)
                {
                    if (e.Button == MouseButtons.Right || _activeClickProbe == 1)
                    {
                        _blackNodeIdx = i;
                        _cmbBlackProbe.SelectedIndex = i;
                    }
                    else
                    {
                        _redNodeIdx = i;
                        _cmbRedProbe.SelectedIndex = i;
                    }
                    UpdateMeasurement();
                    _schematicCanvas.Invalidate();
                    break;
                }
            }
        }

        private void UpdateMeasurement()
        {
            SchematicNode nRed = _nodes[_redNodeIdx];
            SchematicNode nBlk = _nodes[_blackNodeIdx];

            string[] modeNames = new[] { "DC VOLT (V DC)", "OHMMETRE (Ω)", "4-TELLİ KELVİN (mΩ)", "MEGOHMMETRE (1000V)" };
            _lblLcdHeader.Text = string.Format("MOD: {0}  |  🔴 {1} ↔ ⚫ {2}", modeNames[_meterMode], nRed.Code, nBlk.Code);

            if (_redNodeIdx == _blackNodeIdx)
            {
                _lblLcdValue.Text = (_meterMode == 0) ? "0.00 V DC" : "0.00 Ω";
                _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                _rtbMeterAnalysis.Text = "İki prob da aynı test noktasına (" + nRed.Code + ") temas ediyor. Farklı iki nokta seçin.";
                return;
            }

            if (_powerLiveReady && _meterMode != 0)
            {
                _lblLcdValue.Text = "⚠️ ERR: LIVE HV!";
                _lblLcdValue.Parent.BackColor = AppTheme.LcdDangerBg;
                _rtbMeterAnalysis.Text = "🚨 GÜVENLİK UYARISI: Araç READY (400V Aktif) konumunda!\nEnerjili devrede Ohmmetre/Megohmmetre kullanılamaz.\nÖnce üstteki '⚡ READY (400V) - Gücü Kes' butonuna tıklayın.";
                return;
            }

            int a = Math.Min(nRed.Id, nBlk.Id);
            int b = Math.Max(nRed.Id, nBlk.Id);

            if (_meterMode == 0)
            {
                _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                if (!_powerLiveReady)
                {
                    if (a == 1 && b == 2)
                    {
                        _lblLcdValue.Text = "402.4 V DC";
                        _rtbMeterAnalysis.Text = "⚡ TP1 (+) ile TP2 (-) doğrudan hücre kutupları olduğu için Servis Fişi çekilse bile iç pakette 402.4V DC bulunur.";
                    }
                    else
                    {
                        _lblLcdValue.Text = "0.00 V DC";
                        _rtbMeterAnalysis.Text = "✅ SIFIR VOLT DOĞRULANDI (0.00 V DC): Kontaktörler açık, hatlarda yüksek gerilim yok.";
                    }
                    return;
                }

                bool isPosHv = (nRed.Id == 1 || nRed.Id == 3 || nRed.Id == 4 || nRed.Id == 5 || nRed.Id == 10);
                bool isNegHv = (nBlk.Id == 2 || nBlk.Id == 6);
                bool isRevPos = (nBlk.Id == 1 || nBlk.Id == 3 || nBlk.Id == 4 || nBlk.Id == 5 || nBlk.Id == 10);
                bool isRevNeg = (nRed.Id == 2 || nRed.Id == 6);

                if (_circuitScenario == 2 && (nRed.Id == 5 || nBlk.Id == 5))
                {
                    _lblLcdValue.Text = "0.00 V DC";
                    _lblLcdValue.Parent.BackColor = AppTheme.LcdWarnBg;
                    _rtbMeterAnalysis.Text = "🚨 BULGU: SMR3 Ön-Şarj Direnci (TP5) çıkışında 0.0V okunuyor! Taş direnç açık devre.";
                }
                else if (isPosHv && isNegHv)
                {
                    _lblLcdValue.Text = "+402.4 V DC";
                    _rtbMeterAnalysis.Text = "⚡ HV DC Bara Aktif: +402.4V DC okunuyor.";
                }
                else if (isRevPos && isRevNeg)
                {
                    _lblLcdValue.Text = "-402.4 V DC";
                    _rtbMeterAnalysis.Text = "⚡ Problar ters bağlı olduğu için -402.4V DC okunuyor.";
                }
                else if ((nRed.Id == 13 && nBlk.Id == 16) || (nRed.Id == 16 && nBlk.Id == 13))
                {
                    _lblLcdValue.Text = "2.65 V DC (CAN-H)";
                    _rtbMeterAnalysis.Text = "📡 DLC Pin 6 (CAN-H) ortalama 2.65V DC (2.5V–3.5V).";
                }
                else if ((nRed.Id == 14 && nBlk.Id == 16) || (nRed.Id == 16 && nBlk.Id == 14))
                {
                    _lblLcdValue.Text = "2.35 V DC (CAN-L)";
                    _rtbMeterAnalysis.Text = "📡 DLC Pin 14 (CAN-L) ortalama 2.35V DC (2.5V–1.5V).";
                }
                else if ((isPosHv || isNegHv) && (nRed.Id == 16 || nBlk.Id == 16))
                {
                    if (_circuitScenario == 1)
                    {
                        _lblLcdValue.Text = "185.0 V DC [KAÇAK!]";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdDangerBg;
                        _rtbMeterAnalysis.Text = "🚨 DİKKAT: HV hattından şasiye 185V DC kaçak voltajı okunuyor (P0AA6)!";
                    }
                    else
                    {
                        _lblLcdValue.Text = "0.02 V DC (Yalıtımlı)";
                        _rtbMeterAnalysis.Text = "✅ HV sistemi şasiden (TP16) yalıtılmış (IT Yüzen Toprak).";
                    }
                }
                else
                {
                    _lblLcdValue.Text = "0.00 V DC";
                    _rtbMeterAnalysis.Text = "Seçilen iki nokta arasında DC gerilim farkı yok.";
                }
                return;
            }

            if (_meterMode == 1)
            {
                if (a == 3 && b == 5)
                {
                    if (_circuitScenario == 2)
                    {
                        _lblLcdValue.Text = "OL (AÇIK DEVRE!)";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdDangerBg;
                        _rtbMeterAnalysis.Text = "🚨 ARIZA BULUNDU: SMR3 Ön-Şarj direnci (30 Ω olmalı) 'OL' gösteriyor -> yanmış/kopuk!";
                    }
                    else
                    {
                        _lblLcdValue.Text = "30.2 Ω";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                        _rtbMeterAnalysis.Text = "✅ SAĞLAM: SMR3 Ön-Şarj direnci 30.2 Ω (20–40 Ω aralığında).";
                    }
                }
                else if (a == 13 && b == 14)
                {
                    if (_circuitScenario == 3)
                    {
                        _lblLcdValue.Text = "120.4 Ω [KOPUK!]";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdDangerBg;
                        _rtbMeterAnalysis.Text = "🚨 ARIZA BULUNDU (U0100): 60 Ω yerine 120.4 Ω okunuyor -> CAN sonlandırma hatlarından biri kopuk!";
                    }
                    else
                    {
                        _lblLcdValue.Text = "60.1 Ω";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                        _rtbMeterAnalysis.Text = "✅ SAĞLAM: CAN-H & CAN-L paralel sonlandırma direnci 60.1 Ω.";
                    }
                }
                else if (a == 11 && (b == 12 || b == 16))
                {
                    _lblLcdValue.Text = "11.8 Ω (Uyarma)";
                    _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                    _rtbMeterAnalysis.Text = "✅ SAĞLAM (P0A3F): Resolver Uyarma bobini (Pin 2-5) 11.8 Ω (Spec: 8–15 Ω).";
                }
                else if (a == 9 && b == 12 || (nRed.Id == 12 || nBlk.Id == 12))
                {
                    if (_circuitScenario == 5)
                    {
                        _lblLcdValue.Text = "OL (AÇIK DEVRE!)";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdDangerBg;
                        _rtbMeterAnalysis.Text = "🚨 ARIZA BULUNDU (P0A3F): Resolver Sinüs bobini (Pin 1-8, 20–35 Ω olmalı) 'OL' veriyor!";
                    }
                    else
                    {
                        _lblLcdValue.Text = "27.6 Ω (Sinüs)";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                        _rtbMeterAnalysis.Text = "✅ SAĞLAM (P0A3F): Resolver Sinüs bobini (Pin 1-8) 27.6 Ω (Spec: 20–35 Ω).";
                    }
                }
                else if ((a >= 7 && b <= 9) || (a == 15 && b == 16))
                {
                    _lblLcdValue.Text = "0.2 Ω (Çözünürlük!)";
                    _lblLcdValue.Parent.BackColor = AppTheme.LcdWarnBg;
                    _rtbMeterAnalysis.Text = "⚠️ İPUCU: Standart 2 telli Ohmmetre 0.1 Ω altını hassas ölçemez! Üstten '3. KELVİN mΩ' kademesini seçin.";
                }
                else
                {
                    _lblLcdValue.Text = "OL (Açık / Yalıtık)";
                    _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                    _rtbMeterAnalysis.Text = "Doğrudan düşük dirençli bağlantı yok. HV kaçakları için 1000V Megohmmetre kullanın.";
                }
                return;
            }

            if (_meterMode == 2)
            {
                if (a >= 7 && b <= 9)
                {
                    if (_circuitScenario == 4 && a == 7 && b == 9)
                    {
                        _lblLcdValue.Text = "9.8 mΩ [KISA DEVRE!]";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdDangerBg;
                        _rtbMeterAnalysis.Text = "🚨 ARIZA BULUNDU (P0A2F): Stator Faz U-W direnci 9.8 mΩ (Spec: 14.1–17.9 mΩ) -> Sargı iç kısa devresi!";
                    }
                    else
                    {
                        _lblLcdValue.Text = "16.0 mΩ";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                        _rtbMeterAnalysis.Text = "✅ SAĞLAM (P0A2F): 20°C stator faz-faz sargı direnci 16.0 mΩ (14.1–17.9 mΩ).";
                    }
                }
                else if (a == 15 && b == 16)
                {
                    if (_circuitScenario == 6)
                    {
                        _lblLcdValue.Text = "4850 mΩ (4.85 Ω!)";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdDangerBg;
                        _rtbMeterAnalysis.Text = "🚨 ARIZA BULUNDU (ECE-R100): İnvertör gövdesi ↔ Şasi 4.85 Ω (< 100 mΩ olmalı)! Boya/oksit temizlenmeli.";
                    }
                    else
                    {
                        _lblLcdValue.Text = "18.4 mΩ (<100 mΩ)";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                        _rtbMeterAnalysis.Text = "✅ ECE-R100 UYGUN: Eşpotansiyel bağlama 18.4 mΩ (< 0.1 Ω).";
                    }
                }
                else
                {
                    _lblLcdValue.Text = "> 2000 mΩ (OL)";
                    _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                    _rtbMeterAnalysis.Text = "4 Telli Kelvin Miliohmmetre yalnızca stator fazları (TP7-TP9) ve eşpotansiyel bağlama (TP15-TP16) içindir.";
                }
                return;
            }

            if (_meterMode == 3)
            {
                if (a == 11 || a == 12 || b == 11 || b == 12 || a == 13 || a == 14 || b == 13 || b == 14)
                {
                    _lblLcdValue.Text = "⚠️ DÜŞÜK VOLTAJ HATTI!";
                    _lblLcdValue.Parent.BackColor = AppTheme.LcdWarnBg;
                    _rtbMeterAnalysis.Text = "⚠️ UYARI: 1000V Megohmmetre 5V/12V Resolver (TP11-12) veya CAN-Bus (TP13-14) hatlarına uygulanmaz!";
                    return;
                }

                if ((a == 10 || a == 4) && (b == 15 || b == 16))
                {
                    if (_circuitScenario == 1 && a == 10)
                    {
                        _lblLcdValue.Text = "0.04 MΩ [KAÇAK!]";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdDangerBg;
                        _rtbMeterAnalysis.Text = "🚨 ARIZA BULUNDU (P0AA6): HV Klima Kompresörü (TP10) ↔ Şasi (TP16) = 0.04 MΩ (< 1.0 MΩ) yüksek gerilim kaçağı!";
                    }
                    else
                    {
                        _lblLcdValue.Text = "> 22.0 MΩ (SAĞLAM)";
                        _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                        _rtbMeterAnalysis.Text = "✅ SAĞLAM İZOLASYON: 1000V DC altında yalıtım > 22.0 MΩ.";
                    }
                }
                else if ((a >= 7 && a <= 9) && (b == 15 || b == 16))
                {
                    _lblLcdValue.Text = "18.5 MΩ (SAĞLAM)";
                    _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                    _rtbMeterAnalysis.Text = "✅ MG2 Stator Sargıları ↔ Şasi 500V DC testi: 18.5 MΩ (≥ 10 MΩ sağlam).";
                }
                else
                {
                    _lblLcdValue.Text = "> 20.0 MΩ";
                    _lblLcdValue.Parent.BackColor = AppTheme.LcdBg;
                    _rtbMeterAnalysis.Text = "Bir probu turuncu HV hattına (TP4, TP7, TP10), diğerini Araç Şasisine (TP16) yerleştirin.";
                }
            }
        }

        private void OnPaintSchematic(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int w = _schematicCanvas.Width;
            int h = _schematicCanvas.Height;
            g.Clear(AppTheme.InstrumentBg);

            foreach (var n in _nodes)
            {
                n.ScreenPt = new Point((int)(n.RelX * w), (int)(n.RelY * h));
            }

            using (SolidBrush hdr = new SolidBrush(Color.FromArgb(18, 28, 46)))
            using (Pen hdrSep = new Pen(AppTheme.InstrumentGrid, 1f))
            {
                g.FillRectangle(hdr, 0, 0, w, 30);
                g.DrawLine(hdrSep, 0, 30, w, 30);
            }
            using (Font fHdr = new Font("Segoe UI", 8.6f, FontStyle.Bold))
            using (SolidBrush bText = new SolidBrush(Color.FromArgb(250, 204, 21)))
            {
                g.DrawString("🖱️ Düğümlere (TP1..TP16) SOL Tık = 🔴 Kırmızı Prob (+)  |  SAĞ Tık = ⚫ Siyah Prob (-)", fHdr, bText, 12, 6);
            }

            Color hvOrange = Color.FromArgb(249, 115, 22);
            Color cyan = Color.FromArgb(56, 189, 248);
            Color green = Color.FromArgb(52, 211, 153);
            Color yellow = Color.FromArgb(250, 204, 21);
            Color cardFill = Color.FromArgb(24, 36, 56);

            DrawModuleBox(g, (int)(0.03 * w), (int)(0.12 * h), (int)(0.24 * w), (int)(0.62 * h), cardFill, hvOrange, "1. HV BATARYA (400V DC)", "Servis Fişi (MSD) & Pyro-Fuse");
            DrawModuleBox(g, (int)(0.29 * w), (int)(0.12 * h), (int)(0.20 * w), (int)(0.62 * h), cardFill, yellow, "2. BDU KONTAKTÖRLER", "SMR1 (+), SMR2 (-), SMR3 (30Ω)");
            DrawModuleBox(g, (int)(0.51 * w), (int)(0.12 * h), (int)(0.21 * w), (int)(0.62 * h), cardFill, cyan, "3. İNVERTÖR & HV KLİMA", "6×IGBT + ESCC Kompresör");
            DrawModuleBox(g, (int)(0.75 * w), (int)(0.10 * h), (int)(0.22 * w), (int)(0.82 * h), cardFill, green, "4. MG2 MOTOR & RESOLVER", "Stator U-V-W & F14 Pinler");
            DrawModuleBox(g, (int)(0.03 * w), (int)(0.77 * h), (int)(0.46 * w), (int)(0.18 * h), cardFill, cyan, "5. OBD-II CAN-BUS (Pin 6 & 14 = 2×120Ω = 60Ω)", "");
            DrawModuleBox(g, (int)(0.51 * w), (int)(0.77 * h), (int)(0.21 * w), (int)(0.18 * h), cardFill, green, "6. ARAÇ ANA ŞASİSİ (GND)", "ECE-R100 < 0.1 Ω");

            using (Pen pHv = new Pen(hvOrange, 3f))
            using (Pen pPre = new Pen(yellow, 2.2f) { DashStyle = DashStyle.Dash })
            using (Pen pMot = new Pen(cyan, 2.8f))
            using (Pen pGnd = new Pen(green, 2.2f) { DashStyle = DashStyle.Dot })
            {
                g.DrawLine(pHv, _nodes[0].ScreenPt, _nodes[2].ScreenPt);
                if (_powerLiveReady) g.DrawLine(pHv, _nodes[2].ScreenPt, _nodes[3].ScreenPt);

                g.DrawLine(pPre, _nodes[2].ScreenPt, _nodes[4].ScreenPt);
                g.DrawLine(pPre, _nodes[4].ScreenPt, _nodes[3].ScreenPt);

                if (_powerLiveReady) g.DrawLine(pHv, _nodes[1].ScreenPt, _nodes[5].ScreenPt);

                g.DrawLine(pMot, _nodes[3].ScreenPt, _nodes[6].ScreenPt);
                g.DrawLine(pMot, _nodes[3].ScreenPt, _nodes[7].ScreenPt);
                g.DrawLine(pMot, _nodes[3].ScreenPt, _nodes[8].ScreenPt);

                int starX = (int)(0.94 * w);
                int starY = _nodes[7].ScreenPt.Y;
                g.DrawLine(pMot, _nodes[6].ScreenPt, new Point(starX, starY));
                g.DrawLine(pMot, _nodes[7].ScreenPt, new Point(starX, starY));
                g.DrawLine(pMot, _nodes[8].ScreenPt, new Point(starX, starY));

                g.DrawLine(pHv, _nodes[3].ScreenPt, _nodes[9].ScreenPt);
                g.DrawLine(pGnd, _nodes[14].ScreenPt, _nodes[15].ScreenPt);
                g.DrawLine(pMot, _nodes[12].ScreenPt, _nodes[13].ScreenPt);
            }

            for (int i = 0; i < _nodes.Count; i++)
            {
                var n = _nodes[i];
                bool isRed = (i == _redNodeIdx);
                bool isBlk = (i == _blackNodeIdx);

                Rectangle nr = new Rectangle(n.ScreenPt.X - 13, n.ScreenPt.Y - 13, 26, 26);
                Color fill = isRed ? Color.FromArgb(220, 38, 38) : (isBlk ? Color.FromArgb(51, 65, 85) : Color.FromArgb(15, 23, 42));
                Color ring = isRed ? Color.FromArgb(254, 202, 202) : (isBlk ? Color.White : Color.FromArgb(249, 115, 22));

                using (SolidBrush bFill = new SolidBrush(fill))
                using (Pen pRing = new Pen(ring, (isRed || isBlk) ? 3f : 2f))
                {
                    g.FillEllipse(bFill, nr);
                    g.DrawEllipse(pRing, nr);
                }

                using (Font fCode = new Font("Consolas", 7.6f, FontStyle.Bold))
                using (SolidBrush bCode = new SolidBrush(Color.White))
                {
                    g.DrawString(n.Code, fCode, bCode, n.ScreenPt.X - 11, n.ScreenPt.Y - 6);
                }

                string shortLabel = n.Name.Substring(n.Name.IndexOf(':') + 2);
                if (shortLabel.Length > 22) shortLabel = shortLabel.Substring(0, 22) + "..";
                using (Font fDesc = new Font("Segoe UI", 7.4f, FontStyle.Bold))
                using (SolidBrush bDesc = new SolidBrush(Color.FromArgb(226, 232, 240)))
                {
                    g.DrawString(shortLabel, fDesc, bDesc, n.ScreenPt.X - 36, n.ScreenPt.Y + 15);
                }
            }

            Point redTarget = _nodes[_redNodeIdx].ScreenPt;
            Point blkTarget = _nodes[_blackNodeIdx].ScreenPt;
            Point meterRedOrigin = new Point(w - 6, 120);
            Point meterBlkOrigin = new Point(w - 6, 165);

            using (Pen pRedWire = new Pen(Color.FromArgb(239, 68, 68), 3.2f))
            using (Pen pBlkWire = new Pen(Color.FromArgb(148, 163, 184), 3.2f))
            {
                g.DrawBezier(pRedWire, meterRedOrigin, new Point(w - 90, 90), new Point(redTarget.X + 40, redTarget.Y - 40), redTarget);
                g.DrawBezier(pBlkWire, meterBlkOrigin, new Point(w - 90, 200), new Point(blkTarget.X + 40, blkTarget.Y + 40), blkTarget);
            }

            DrawProbeFlag(g, redTarget.X, redTarget.Y - 30, "🔴 KIRMIZI (+)", Color.FromArgb(220, 38, 38));
            DrawProbeFlag(g, blkTarget.X, blkTarget.Y - 30, "⚫ SİYAH (COM)", Color.FromArgb(51, 65, 85));
        }

        private void DrawModuleBox(Graphics g, int x, int y, int w, int h, Color fill, Color border, string title, string sub)
        {
            using (SolidBrush b = new SolidBrush(fill))
            using (Pen p = new Pen(border, 1.6f))
            {
                g.FillRectangle(b, x, y, w, h);
                g.DrawRectangle(p, x, y, w, h);
            }
            using (Font f1 = new Font("Segoe UI", 8.2f, FontStyle.Bold))
            using (Font f2 = new Font("Segoe UI", 7.4f))
            using (SolidBrush b1 = new SolidBrush(border))
            using (SolidBrush b2 = new SolidBrush(Color.FromArgb(148, 163, 184)))
            {
                g.DrawString(title, f1, b1, x + 6, y + 4);
                if (!string.IsNullOrEmpty(sub))
                    g.DrawString(sub, f2, b2, x + 6, y + 20);
            }
        }

        private void DrawProbeFlag(Graphics g, int x, int y, string text, Color bg)
        {
            Rectangle r = new Rectangle(x - 42, y, 88, 18);
            using (SolidBrush b = new SolidBrush(bg))
            using (Pen p = new Pen(Color.White, 1f))
            using (Font f = new Font("Segoe UI", 7.2f, FontStyle.Bold))
            using (SolidBrush wt = new SolidBrush(Color.White))
            {
                g.FillRectangle(b, r);
                g.DrawRectangle(p, r);
                g.DrawString(text, f, wt, r.X + 4, r.Y + 2);
            }
        }
    }

    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }
    }
}
