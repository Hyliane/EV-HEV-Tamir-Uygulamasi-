using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EvHevMasterApp
{
    public class MainForm : Form
    {
        private Panel _navPanel;
        private Panel _topHeader;
        private Panel _statusBar;
        private Panel _contentHost;
        private Panel[] _sectionPanels = new Panel[11];
        private Button[] _navButtons = new Button[11];
        private Button _btnThemeToggle;
        private int _activeSectionIndex = 0;

        private Label _lblPageTitle;
        private Label _lblPageSubtitle;
        private TextBox _txtGlobalSearch;
        private Label _lblStatusTip;
        private Label _lblZoomState;
        private float _readerZoom = 1.0f;

        // Section 0: Chapters
        private TextBox _txtChapterFilter;
        private ListBox _lstChapters;
        private List<ChapterInfo> _filteredChapters = new List<ChapterInfo>();
        private TechnicalDiagramControl _diagChapter;
        private RichTextBox _rtbChapter;

        // Section 1: Parts
        private ComboBox _cmbPartCat;
        private TextBox _txtPartFilter;
        private ListBox _lstParts;
        private List<PartInfo> _filteredParts = new List<PartInfo>();
        private TechnicalDiagramControl _diagPart;
        private RichTextBox _rtbPart;

        // Section 2: 30 Sensors Encyclopedia & Map
        private SensorsEncyclopediaControl _sensorsControl;

        // Section 3: Repairs & Case Studies
        private TextBox _txtRepairFilter;
        private ListBox _lstRepairs;
        private List<object> _filteredRepairItems = new List<object>();
        private CheckedListBox _chkRepairSteps;
        private RichTextBox _rtbRepair;

        // Section 4: DTCs
        private TextBox _txtDtcFilter;
        private ListBox _lstDtcs;
        private List<DtcInfo> _filteredDtcs = new List<DtcInfo>();
        private RichTextBox _rtbDtc;

        // Section 5: Virtual Fault-Finding Game
        private FaultFindingGameControl _faultGameControl;

        // Section 6: Live Scan Tool & Clickable Schematic
        private ScanAndSchematicContainerControl _scanAndSchematicControl;

        // Section 10: Exam & Glossary
        private ListBox _lstExam;
        private Label _lblExamScore;
        private Label _lblQuestionTitle;
        private Label _lblQuestionBody;
        private Button _btnOptA, _btnOptB, _btnOptC, _btnOptD;
        private RichTextBox _rtbExamExp;
        private int _correctCount = 0;
        private int _answeredCount = 0;
        private HashSet<int> _answeredQuestions = new HashSet<int>();

        private static readonly string[] SectionTitles = new[]
        {
            "24 Bölüm Sistemler Rehberi",
            "Parça ve Bileşen Kataloğu",
            "30 Sensör & Konum Haritası",
            "Tamir Prosedürleri & 3C Vakalar",
            "OBD-II / HV DTC Arıza Kodları",
            "Sanal Arıza Bulma Oyunu",
            "Canlı Tarama Cihazı & HV Devre Şeması",
            "DSO Osiloskop & eCVT Planet Dişli",
            "Mühendislik & Batarya Hesaplayıcıları",
            "HV Güç Kesme, Megohm & UDS Laboratuvarı",
            "Sertifika Sınavı & Teknik Sözlük"
        };

        private static readonly string[] SectionSubtitles = new[]
        {
            "Halderman (2023) & Arslan/Kuş (2025) — Güvenlikten ADAS ve Batarya Kimyasına tüm teorik sistemler",
            "Araç üzerindeki 33 kritik HV/HEV parçasının görevi, iç yapısı, ölçüm değerleri ve onarımı",
            "EV/HEV/FCEV tüm sensörlerin araç üzerindeki konumu, soket pin-out şeması ve DMM/DSO testi",
            "Adım adım onay kutulu atölye tamir prosedürleri ve gerçek saha Şikayet–Neden–Düzeltme vakaları",
            "Alt kodlarıyla (INF) birlikte HV izolasyon, batarya bloğu, şarj, resolver ve şanzıman arıza kodları",
            "18 gerçek saha vakasında ölçüm cihazlarıyla kanıt toplayın ve doğru kök nedeni belirleyin",
            "Canlı 14 batarya bloğu, MG1/MG2 PID veri akışı ve probları yerleştirilebilir HV devre şeması",
            "Anlık DSO dalga formu üreteci ve Toyota/Ford eCVT gezegensel güç akış simülatörü",
            "İç direnç (mΩ), HP/tork, senkron hız (120F/p), EVSE NEC %125, C-oranı ve stator analizörleri",
            "4 adımlı HV güç kesme, Fluke 1587 Megohmmetre, UDS (ISO 14229) ve 2.0 kPa sızdırmazlık istasyonu",
            "60 soruluk ASE L3 & 2025 sertifika deneme sınavı ve kapsamlı teknik terimler sözlüğü"
        };

        private static readonly string[] SectionTips = new[]
        {
            "📘 [F1] 24 Bölüm: Soldan bölüm seçin veya filtreleyin; üstte mimari şema, altta rahat okunan teknik anlatım yer alır.",
            "⚙️ [F2] Parçalar: Kategori seçin veya parça adı yazın; normal test değerleri, arıza belirtileri ve tamir adımları açılır.",
            "📡 [F3] 30 Sensör: Haritadaki numaralı noktalara tıklayarak sensörün pin-out diyagramını ve test değerlerini görüntüleyin.",
            "🔧 [F4] Tamir & 3C: Üst kutudan tamamlanan işlem adımlarını işaretleyin, alttan detaylı teknisyen notlarını okuyun.",
            "🚨 [F5] DTC Çözücü: Arıza kodunu (örn. P0AA6, P0A80, P0A2F, P0D58) yazarak kök neden ve kesin çözüm adımlarına ulaşın.",
            "🎮 [F6] Arıza Oyunu: Gereksiz parça değişimi yapmadan DMM, Megohmmetre, DSO ve PID verileriyle arızayı bulun.",
            "📟 [F7] Canlı & Şema: Üst düğmelerle Tarama Cihazı ve Tıklanabilir HV Şema Laboratuvarı arasında geçiş yapın.",
            "📈 [F8] DSO & eCVT: Osiloskop dalga formlarını dondurup inceleyin; eCVT sürüş modlarında dişli dönüşlerini gözlemleyin.",
            "🧮 [F9] Hesaplayıcılar: Üst sekmelerden Sayfa 1 (Temel) ve Sayfa 2 (2025 İleri Analizörler) arasında geçiş yapın.",
            "🛡️ [F10] HV & UDS: Güvenli enerji kesme sırasını uygulayın, UDS komutlarını ve 2.0 kPa sızdırmazlık testini deneyimleyin.",
            "🎓 [F11] Sınav & Sözlük: Soruları çözüp anında detaylı açıklamayı okuyun veya Teknik Terimler Sözlüğünü açın."
        };

        public MainForm()
        {
            AppDatabase.Initialize();
            WebStudioExporter.EnsureGenerated();

            this.Text = "EV & HEV Eğitim, Teşhis ve Tamir Merkezi";
            this.Size = new Size(1480, 920);
            this.MinimumSize = new Size(1180, 740);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9f);
            this.KeyPreview = true;

            BuildShell();
            SelectSection(0);

            this.KeyDown += OnMainFormKeyDown;
        }

        private void OnMainFormKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F)
            {
                if (_txtGlobalSearch != null)
                {
                    _txtGlobalSearch.Focus();
                    _txtGlobalSearch.SelectAll();
                }
                e.Handled = true;
            }
            else if (e.Control && (e.KeyCode == Keys.Oemplus || e.KeyCode == Keys.Add))
            {
                AdjustZoom(0.1f);
                e.Handled = true;
            }
            else if (e.Control && (e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Subtract))
            {
                AdjustZoom(-0.1f);
                e.Handled = true;
            }
            else if (e.KeyCode >= Keys.F1 && e.KeyCode <= Keys.F11)
            {
                int idx = (int)(e.KeyCode - Keys.F1);
                if (idx >= 0 && idx < _sectionPanels.Length)
                {
                    SelectSection(idx);
                    e.Handled = true;
                }
            }
        }

        private void BuildShell()
        {
            this.BackColor = AppTheme.BgCanvas;
            this.ForeColor = AppTheme.TextPrimary;

            BuildLeftSidebar();
            BuildTopHeader();
            BuildBottomStatusBar();
            BuildContentHost();

            // Strict WinForms Dock order: Fill first, then Bottom, Top, Left (Left added last docks first -> full height)
            this.Controls.Add(_contentHost);
            this.Controls.Add(_statusBar);
            this.Controls.Add(_topHeader);
            this.Controls.Add(_navPanel);
        }

        private void BuildLeftSidebar()
        {
            _navPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 232,
                BackColor = AppTheme.BgSidebar,
                Padding = new Padding(0)
            };
            _navPanel.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Border, 1f))
                {
                    e.Graphics.DrawLine(p, _navPanel.Width - 1, 0, _navPanel.Width - 1, _navPanel.Height);
                }
            };

            // 1. Brand Header
            Panel brandPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = AppTheme.BgSidebar,
                Padding = new Padding(14, 12, 14, 10)
            };
            brandPanel.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Border, 1f))
                {
                    e.Graphics.DrawLine(p, 12, brandPanel.Height - 1, brandPanel.Width - 12, brandPanel.Height - 1);
                }
            };

            Label lblBadge = new Label
            {
                Text = "⚡",
                Location = new Point(14, 14),
                Size = new Size(38, 38),
                BackColor = AppTheme.AccentSoft,
                ForeColor = AppTheme.Accent,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblBrandTitle = new Label
            {
                Text = "EV & HEV Stüdyo",
                Location = new Point(60, 14),
                AutoSize = true,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary
            };

            Label lblBrandSub = new Label
            {
                Text = "Eğitim & Tamir Merkezi",
                Location = new Point(61, 35),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Regular),
                ForeColor = AppTheme.TextSecondary
            };

            brandPanel.Controls.AddRange(new Control[] { lblBadge, lblBrandTitle, lblBrandSub });

            // 2. Bottom Utilities (Web Studio + Theme Toggle)
            Panel footerPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 90,
                BackColor = AppTheme.BgSidebar,
                Padding = new Padding(12, 10, 12, 10)
            };
            footerPanel.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Border, 1f))
                {
                    e.Graphics.DrawLine(p, 12, 0, footerPanel.Width - 12, 0);
                }
            };

            Button btnWebStudio = new Button
            {
                Text = "🌐  Web Stüdyo (Tarayıcı)",
                Location = new Point(12, 10),
                Size = new Size(206, 32),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            AppTheme.StyleButton(btnWebStudio, ButtonVariant.Secondary);
            btnWebStudio.Click += (s, e) => WebStudioExporter.LaunchInBrowser();

            _btnThemeToggle = new Button
            {
                Text = AppTheme.IsDarkMode ? "☀️  Aydınlık Mod" : "🌙  Gece Modu",
                Location = new Point(12, 48),
                Size = new Size(206, 32),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            AppTheme.StyleButton(_btnThemeToggle, ButtonVariant.Ghost);
            _btnThemeToggle.Click += (s, e) => ToggleTheme();

            footerPanel.Controls.Add(btnWebStudio);
            footerPanel.Controls.Add(_btnThemeToggle);

            // 3. Scrollable Grouped Navigation
            Panel navScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = AppTheme.BgSidebar,
                Padding = new Padding(0)
            };

            string[] labels = new[]
            {
                "📘  24 Bölüm Rehberi",
                "⚙️  Parça Kataloğu",
                "📡  30 Sensör Haritası",
                "🔧  Tamir & 3C Vakalar",
                "🚨  DTC Arıza Kodları",
                "🎮  Sanal Arıza Oyunu",
                "📟  Canlı Tarama & Şema",
                "📈  DSO & eCVT Sim",
                "🧮  Hesaplayıcılar",
                "🛡️  HV Güvenlik & UDS",
                "🎓  60 Soru & Sözlük"
            };

            int y = 8;
            AddNavGroupHeader(navScroll, "ÖĞRENİM", ref y);
            AddNavButton(navScroll, 0, labels[0], ref y);
            AddNavButton(navScroll, 1, labels[1], ref y);
            AddNavButton(navScroll, 2, labels[2], ref y);

            y += 6;
            AddNavGroupHeader(navScroll, "ATÖLYE & TAMİR", ref y);
            AddNavButton(navScroll, 3, labels[3], ref y);
            AddNavButton(navScroll, 4, labels[4], ref y);
            AddNavButton(navScroll, 5, labels[5], ref y);

            y += 6;
            AddNavGroupHeader(navScroll, "LABORATUVAR", ref y);
            AddNavButton(navScroll, 6, labels[6], ref y);
            AddNavButton(navScroll, 7, labels[7], ref y);
            AddNavButton(navScroll, 8, labels[8], ref y);
            AddNavButton(navScroll, 9, labels[9], ref y);

            y += 6;
            AddNavGroupHeader(navScroll, "DEĞERLENDİRME", ref y);
            AddNavButton(navScroll, 10, labels[10], ref y);

            _navPanel.Controls.Add(navScroll);
            _navPanel.Controls.Add(footerPanel);
            _navPanel.Controls.Add(brandPanel);
        }

        private void AddNavGroupHeader(Panel parent, string title, ref int y)
        {
            Label lbl = new Label
            {
                Text = title,
                Location = new Point(16, y),
                Size = new Size(198, 20),
                Font = new Font("Segoe UI", 7.6f, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary,
                TextAlign = ContentAlignment.MiddleLeft
            };
            parent.Controls.Add(lbl);
            y += 22;
        }

        private void AddNavButton(Panel parent, int idx, string text, ref int y)
        {
            int capturedIdx = idx;
            Button btn = new Button
            {
                Text = text,
                Location = new Point(10, y),
                Size = new Size(210, 34),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 6, 0),
                Font = new Font("Segoe UI", 9.1f, FontStyle.Regular),
                Cursor = Cursors.Hand,
                Tag = idx
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Paint += (s, e) =>
            {
                int tagIdx = (int)((Button)s).Tag;
                if (tagIdx == _activeSectionIndex)
                {
                    using (SolidBrush br = new SolidBrush(AppTheme.Accent))
                    {
                        e.Graphics.FillRectangle(br, 0, 5, 3, Math.Max(4, btn.Height - 10));
                    }
                }
            };
            btn.Click += (s, e) => SelectSection(capturedIdx);
            _navButtons[idx] = btn;
            parent.Controls.Add(btn);
            y += 36;
        }

        private void BuildTopHeader()
        {
            _topHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = AppTheme.BgSurface,
                Padding = new Padding(18, 8, 16, 8)
            };
            _topHeader.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Border, 1f))
                {
                    e.Graphics.DrawLine(p, 0, _topHeader.Height - 1, _topHeader.Width, _topHeader.Height - 1);
                }
            };

            Panel rightControls = new Panel
            {
                Dock = DockStyle.Right,
                Width = 376,
                BackColor = AppTheme.BgSurface
            };

            Panel searchBoxWrap = new Panel
            {
                Location = new Point(4, 5),
                Size = new Size(226, 30),
                BackColor = AppTheme.BgSubtle,
                Padding = new Padding(8, 5, 6, 4)
            };
            searchBoxWrap.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.BorderStrong, 1f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, searchBoxWrap.Width - 1, searchBoxWrap.Height - 1);
                }
            };

            _txtGlobalSearch = new TextBox
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSubtle,
                ForeColor = AppTheme.TextPrimary,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.2f),
                Text = ""
            };
            _txtGlobalSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) RunGlobalSearch(); };
            searchBoxWrap.Controls.Add(_txtGlobalSearch);

            Button btnSearch = new Button
            {
                Text = "Ara",
                Location = new Point(236, 5),
                Size = new Size(54, 30),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btnSearch, ButtonVariant.Primary);
            btnSearch.Click += (s, e) => RunGlobalSearch();

            Button btnZoomOut = new Button
            {
                Text = "A-",
                Location = new Point(298, 5),
                Size = new Size(34, 30),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btnZoomOut, ButtonVariant.Secondary);
            btnZoomOut.Click += (s, e) => AdjustZoom(-0.1f);

            Button btnZoomIn = new Button
            {
                Text = "A+",
                Location = new Point(336, 5),
                Size = new Size(34, 30),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btnZoomIn, ButtonVariant.Secondary);
            btnZoomIn.Click += (s, e) => AdjustZoom(0.1f);

            rightControls.Controls.AddRange(new Control[] { searchBoxWrap, btnSearch, btnZoomOut, btnZoomIn });

            Panel leftTitles = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface
            };

            _lblPageTitle = new Label
            {
                Text = SectionTitles[0],
                Location = new Point(0, 1),
                AutoSize = true,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary
            };

            _lblPageSubtitle = new Label
            {
                Text = SectionSubtitles[0],
                Location = new Point(1, 24),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.4f, FontStyle.Regular),
                ForeColor = AppTheme.TextSecondary
            };

            leftTitles.Controls.AddRange(new Control[] { _lblPageTitle, _lblPageSubtitle });

            _topHeader.Controls.Add(leftTitles);
            _topHeader.Controls.Add(rightControls);
        }

        private void BuildBottomStatusBar()
        {
            _statusBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                BackColor = AppTheme.BgSurface,
                Padding = new Padding(14, 4, 14, 4)
            };
            _statusBar.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Border, 1f))
                {
                    e.Graphics.DrawLine(p, 0, 0, _statusBar.Width, 0);
                }
            };

            _lblStatusTip = new Label
            {
                Text = SectionTips[0],
                ForeColor = AppTheme.TextSecondary,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Regular),
                Location = new Point(14, 5),
                AutoSize = true
            };

            _lblZoomState = new Label
            {
                Text = FormatStatusStats(),
                ForeColor = AppTheme.AccentText,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                Dock = DockStyle.Right,
                AutoSize = true
            };

            _statusBar.Controls.Add(_lblStatusTip);
            _statusBar.Controls.Add(_lblZoomState);
        }

        private string FormatStatusStats()
        {
            return string.Format("Veri: {0} Bölüm • {1} Parça • {2} Sensör • {3} Vaka • {4} DTC • {5} Soru   |   Yazı: %{6}",
                AppDatabase.Chapters.Count, AppDatabase.Parts.Count, AppDatabase.Sensors.Count,
                AppDatabase.Scenarios.Count, AppDatabase.Dtcs.Count, AppDatabase.Questions.Count,
                (int)Math.Round(_readerZoom * 100));
        }

        private void BuildContentHost()
        {
            _contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgCanvas,
                Padding = new Padding(12)
            };

            for (int i = 0; i < 11; i++)
            {
                Panel sec = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = AppTheme.BgCanvas,
                    Visible = (i == 0)
                };
                _sectionPanels[i] = sec;
                _contentHost.Controls.Add(sec);
            }

            BuildTab1Chapters(_sectionPanels[0]);
            BuildTab2Parts(_sectionPanels[1]);

            _sensorsControl = new SensorsEncyclopediaControl();
            _sectionPanels[2].Controls.Add(_sensorsControl);

            BuildTab3Repairs(_sectionPanels[3]);
            BuildTab4Dtcs(_sectionPanels[4]);

            _faultGameControl = new FaultFindingGameControl();
            _sectionPanels[5].Controls.Add(_faultGameControl);

            _scanAndSchematicControl = new ScanAndSchematicContainerControl();
            _sectionPanels[6].Controls.Add(_scanAndSchematicControl);

            _sectionPanels[7].Controls.Add(new LiveSimulatorsControl());
            _sectionPanels[8].Controls.Add(new EngineeringCalculatorsControl());
            _sectionPanels[9].Controls.Add(new HvSafetyAndMegohmLabControl());
            BuildTab9ExamAndGlossary(_sectionPanels[10]);
        }

        private void SelectSection(int idx)
        {
            if (idx < 0 || idx >= _sectionPanels.Length) return;
            _activeSectionIndex = idx;

            for (int i = 0; i < _sectionPanels.Length; i++)
            {
                if (_sectionPanels[i] != null)
                    _sectionPanels[i].Visible = (i == idx);

                if (_navButtons[i] != null)
                {
                    bool active = (i == idx);
                    _navButtons[i].BackColor = active ? AppTheme.AccentSoft : AppTheme.BgSidebar;
                    _navButtons[i].ForeColor = active ? AppTheme.AccentText : AppTheme.TextBody;
                    _navButtons[i].Font = new Font("Segoe UI", 9.1f, active ? FontStyle.Bold : FontStyle.Regular);
                    _navButtons[i].FlatAppearance.MouseOverBackColor = active ? AppTheme.AccentSoft : AppTheme.BgHover;
                    _navButtons[i].Invalidate();
                }
            }

            if (_lblPageTitle != null) _lblPageTitle.Text = SectionTitles[idx];
            if (_lblPageSubtitle != null) _lblPageSubtitle.Text = SectionSubtitles[idx];
            if (_lblStatusTip != null) _lblStatusTip.Text = SectionTips[idx];
        }

        private void ToggleTheme()
        {
            int prevSection = _activeSectionIndex;
            AppTheme.IsDarkMode = !AppTheme.IsDarkMode;

            this.SuspendLayout();
            try
            {
                while (this.Controls.Count > 0)
                {
                    Control c = this.Controls[0];
                    this.Controls.RemoveAt(0);
                    c.Dispose();
                }
                BuildShell();
                SelectSection(prevSection);
                AdjustZoom(0f);
            }
            finally
            {
                this.ResumeLayout(true);
            }
        }

        private void AdjustZoom(float delta)
        {
            _readerZoom = Math.Max(0.8f, Math.Min(1.6f, _readerZoom + delta));
            ApplyZoomToReader(_rtbChapter);
            ApplyZoomToReader(_rtbPart);
            ApplyZoomToReader(_rtbRepair);
            ApplyZoomToReader(_rtbDtc);
            ApplyZoomToReader(_rtbExamExp);
            if (_sensorsControl != null)
                _sensorsControl.ApplyZoom(_readerZoom);

            if (_lblZoomState != null)
                _lblZoomState.Text = FormatStatusStats();
        }

        private void ApplyZoomToReader(RichTextBox rtb)
        {
            if (rtb != null && !rtb.IsDisposed)
            {
                try { rtb.ZoomFactor = _readerZoom; } catch { }
            }
        }

        // ================= BÖLÜM 1: 24 BÖLÜM SİSTEMLER REHBERİ =================
        private void BuildTab1Chapters(Panel page)
        {
            SplitContainer split = AppTheme.CreateCleanSplit(Orientation.Vertical, 325, 10);

            CardPanel leftCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                Padding = new Padding(1)
            };

            Panel leftHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = AppTheme.BgSubtle,
                Padding = new Padding(12, 8, 12, 8)
            };
            leftHeader.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Border, 1f))
                    e.Graphics.DrawLine(p, 0, leftHeader.Height - 1, leftHeader.Width, leftHeader.Height - 1);
            };

            Label lbl = new Label
            {
                Text = "KİTAP BÖLÜMLERİ (Bölüm 1 – 24)",
                ForeColor = AppTheme.AccentText,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Location = new Point(12, 8),
                AutoSize = true
            };
            _txtChapterFilter = new TextBox
            {
                Location = new Point(12, 31),
                Size = new Size(295, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            AppTheme.StyleTextBox(_txtChapterFilter);
            leftHeader.Controls.AddRange(new Control[] { lbl, _txtChapterFilter });

            _lstChapters = new ListBox { Dock = DockStyle.Fill };
            AppTheme.StyleListBox(_lstChapters, 36);

            leftCard.Controls.Add(_lstChapters);
            leftCard.Controls.Add(leftHeader);
            split.Panel1.Controls.Add(leftCard);

            Panel rightWrap = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.BgCanvas };
            _diagChapter = new TechnicalDiagramControl { Dock = DockStyle.Top, Height = 195 };
            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = AppTheme.BgCanvas };
            CardPanel readerHost = AppTheme.CreateReaderHost(out _rtbChapter);

            rightWrap.Controls.Add(readerHost);
            rightWrap.Controls.Add(spacer);
            rightWrap.Controls.Add(_diagChapter);
            split.Panel2.Controls.Add(rightWrap);

            _txtChapterFilter.TextChanged += (s, e) => PopulateChaptersList();
            _lstChapters.SelectedIndexChanged += (s, e) =>
            {
                int idx = _lstChapters.SelectedIndex;
                if (idx >= 0 && idx < _filteredChapters.Count)
                    RenderChapter(_filteredChapters[idx]);
            };

            PopulateChaptersList();
            page.Controls.Add(split);
        }

        private void PopulateChaptersList()
        {
            _lstChapters.Items.Clear();
            string q = (_txtChapterFilter.Text ?? "").Trim().ToLowerInvariant();
            _filteredChapters = AppDatabase.Chapters.Where(c =>
                string.IsNullOrEmpty(q) ||
                (c.Title + " " + c.Subtitle + " " + c.Category + " " + c.Overview).ToLowerInvariant().Contains(q)).ToList();

            foreach (var ch in _filteredChapters)
                _lstChapters.Items.Add(ch.Title);
            if (_lstChapters.Items.Count > 0) _lstChapters.SelectedIndex = 0;
        }

        private void RenderChapter(ChapterInfo c)
        {
            _diagChapter.SetDiagram(c.DiagramType, c.Title + " — " + c.Subtitle);
            _rtbChapter.Clear();

            AppTheme.AppendTitle(_rtbChapter, c.Title + "\n");
            AppTheme.AppendSubtitle(_rtbChapter, c.Subtitle + "  •  " + c.Category + "\n\n");
            AppTheme.AppendDivider(_rtbChapter);

            AppTheme.AppendSectionHeader(_rtbChapter, "1. SİSTEMİN AMACI VE GENEL BAKIŞ\n", AppTheme.Accent);
            AppTheme.AppendBody(_rtbChapter, c.Overview + "\n\n");

            AppTheme.AppendSectionHeader(_rtbChapter, "2. ÇALIŞMA PRENSİBİ\n", AppTheme.Teal);
            AppTheme.AppendBody(_rtbChapter, c.SystemHowItWorks + "\n\n");

            foreach (var sec in c.Sections)
            {
                AppTheme.AppendSectionHeader(_rtbChapter, sec.Title + "\n", AppTheme.AccentText);
                if (!string.IsNullOrEmpty(sec.TechnicalSpecs))
                {
                    AppTheme.AppendCallout(_rtbChapter, "📐 Teknik Değerler: " + sec.TechnicalSpecs + "\n\n", AppTheme.WarningText, true);
                }
                AppTheme.AppendBody(_rtbChapter, sec.Content + "\n\n");
                if (sec.KeyPoints != null && sec.KeyPoints.Length > 0)
                {
                    AppTheme.AppendBadgeLine(_rtbChapter, "   ✔ Kritik Noktalar:\n", AppTheme.SuccessText);
                    foreach (var pt in sec.KeyPoints)
                        AppTheme.AppendCallout(_rtbChapter, "• " + pt + "\n", AppTheme.SuccessText, false);
                    AppTheme.AppendBody(_rtbChapter, "\n");
                }
            }

            if (c.CriticalWarnings != null && c.CriticalWarnings.Length > 0)
            {
                AppTheme.AppendSectionHeader(_rtbChapter, "🚨 KRİTİK GÜVENLİK VE TEKNİSYEN UYARILARI\n", AppTheme.Danger);
                foreach (var w in c.CriticalWarnings)
                    AppTheme.AppendCallout(_rtbChapter, "⚠ " + w + "\n", AppTheme.DangerText, true);
                AppTheme.AppendBody(_rtbChapter, "\n");
            }

            if (c.DiagnosticSummary != null && c.DiagnosticSummary.Length > 0)
            {
                AppTheme.AppendSectionHeader(_rtbChapter, "🔍 SAHA ARIZA TEŞHİS ÖZETİ\n", AppTheme.Teal);
                foreach (var d in c.DiagnosticSummary)
                    AppTheme.AppendCallout(_rtbChapter, "➔ " + d + "\n", AppTheme.TextBody, false);
            }

            AppTheme.FinalizeReader(_rtbChapter, _readerZoom);
        }

        // ================= BÖLÜM 2: PARÇA VE BİLEŞEN KATALOĞU =================
        private void BuildTab2Parts(Panel page)
        {
            SplitContainer split = AppTheme.CreateCleanSplit(Orientation.Vertical, 335, 10);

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
                Height = 98,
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
                Text = "SİSTEM KATEGORİSİ & PARÇA FİLTRESİ",
                ForeColor = AppTheme.AccentText,
                Location = new Point(12, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold)
            };
            _cmbPartCat = new ComboBox
            {
                Location = new Point(12, 28),
                Width = 305,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            AppTheme.StyleComboBox(_cmbPartCat);
            _cmbPartCat.Items.Add("TÜM SİSTEM PARÇALARI (Tam Katalog)");
            foreach (var cat in AppDatabase.Parts.Select(p => p.SystemCategory).Distinct())
                _cmbPartCat.Items.Add(cat);
            _cmbPartCat.SelectedIndex = 0;

            _txtPartFilter = new TextBox
            {
                Location = new Point(12, 62),
                Width = 305,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            AppTheme.StyleTextBox(_txtPartFilter);

            filterPanel.Controls.AddRange(new Control[] { lblCat, _cmbPartCat, _txtPartFilter });

            _lstParts = new ListBox { Dock = DockStyle.Fill };
            AppTheme.StyleListBox(_lstParts, 36);

            leftCard.Controls.Add(_lstParts);
            leftCard.Controls.Add(filterPanel);
            split.Panel1.Controls.Add(leftCard);

            Panel rightWrap = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.BgCanvas };
            _diagPart = new TechnicalDiagramControl { Dock = DockStyle.Top, Height = 195 };
            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = AppTheme.BgCanvas };
            CardPanel readerHost = AppTheme.CreateReaderHost(out _rtbPart);

            rightWrap.Controls.Add(readerHost);
            rightWrap.Controls.Add(spacer);
            rightWrap.Controls.Add(_diagPart);
            split.Panel2.Controls.Add(rightWrap);

            _cmbPartCat.SelectedIndexChanged += (s, e) => PopulatePartsList();
            _txtPartFilter.TextChanged += (s, e) => PopulatePartsList();
            _lstParts.SelectedIndexChanged += (s, e) =>
            {
                int idx = _lstParts.SelectedIndex;
                if (idx >= 0 && idx < _filteredParts.Count)
                    RenderPart(_filteredParts[idx]);
            };

            PopulatePartsList();
            page.Controls.Add(split);
        }

        private void PopulatePartsList()
        {
            _lstParts.Items.Clear();
            string cat = _cmbPartCat.SelectedIndex <= 0 ? null : _cmbPartCat.SelectedItem.ToString();
            string q = (_txtPartFilter != null ? _txtPartFilter.Text : "").Trim().ToLowerInvariant();
            _filteredParts = AppDatabase.Parts.Where(p =>
                (cat == null || p.SystemCategory == cat) &&
                (string.IsNullOrEmpty(q) || (p.Name + " " + p.EnglishName + " " + p.WhatItDoes).ToLowerInvariant().Contains(q))).ToList();
            foreach (var p in _filteredParts)
                _lstParts.Items.Add("⚙️ " + p.Name);
            if (_lstParts.Items.Count > 0) _lstParts.SelectedIndex = 0;
        }

        private void RenderPart(PartInfo p)
        {
            _diagPart.SetDiagram(p.DiagramType, p.Name + " (" + p.EnglishName + ")");
            _rtbPart.Clear();

            AppTheme.AppendTitle(_rtbPart, "⚙️ " + p.Name + "\n");
            AppTheme.AppendSubtitle(_rtbPart, p.EnglishName + "  •  " + p.SystemCategory + " (Bölüm " + p.ChapterNumber + ")\n");
            AppTheme.AppendBadgeLine(_rtbPart, "📍 Konumu: " + p.Location + "\n\n", AppTheme.AccentText);
            AppTheme.AppendDivider(_rtbPart);

            AppTheme.AppendSectionHeader(_rtbPart, "1. BU PARÇA NE İŞE YARAR?\n", AppTheme.Teal);
            AppTheme.AppendBody(_rtbPart, p.WhatItDoes + "\n\n");

            AppTheme.AppendSectionHeader(_rtbPart, "2. NASIL ÇALIŞIR?\n", AppTheme.Accent);
            AppTheme.AppendBody(_rtbPart, p.HowItWorks + "\n\n");

            AppTheme.AppendSectionHeader(_rtbPart, "3. İÇ YAPISI VE ALT BİLEŞENLERİ\n", AppTheme.AccentText);
            AppTheme.AppendBody(_rtbPart, p.InternalStructure + "\n\n");

            AppTheme.AppendSectionHeader(_rtbPart, "4. NORMAL ÖLÇÜM VE TEST DEĞERLERİ\n", AppTheme.Success);
            AppTheme.AppendCallout(_rtbPart, p.NormalValues + "\n\n", AppTheme.SuccessText, false);

            AppTheme.AppendSectionHeader(_rtbPart, "5. ARIZA BELİRTİLERİ VE İLGİLİ DTC KODLARI\n", AppTheme.Danger);
            AppTheme.AppendBadgeLine(_rtbPart, "   İlgili DTC Kodları: " + string.Join(", ", p.RelatedDtcs ?? new string[0]) + "\n", AppTheme.DangerText);
            AppTheme.AppendCallout(_rtbPart, p.FailureSymptoms + "\n\n", AppTheme.DangerText, false);

            AppTheme.AppendSectionHeader(_rtbPart, "6. NASIL TEST EDİLİR? (ADIM ADIM TEŞHİS)\n", AppTheme.Teal);
            AppTheme.AppendBody(_rtbPart, p.HowToTest + "\n\n");

            AppTheme.AppendSectionHeader(_rtbPart, "7. ONARIM VE DEĞİŞİM PROSEDÜRÜ\n", AppTheme.Accent);
            AppTheme.AppendBody(_rtbPart, p.HowToRepairOrReplace + "\n");

            AppTheme.FinalizeReader(_rtbPart, _readerZoom);
        }

        // ================= BÖLÜM 3: TAMİR PROSEDÜRLERİ VE 3C VAKALARI =================
        private void BuildTab3Repairs(Panel page)
        {
            SplitContainer split = AppTheme.CreateCleanSplit(Orientation.Vertical, 350, 10);

            CardPanel leftCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                Padding = new Padding(1)
            };

            Panel leftHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = AppTheme.BgSubtle,
                Padding = new Padding(12, 8, 12, 8)
            };
            leftHeader.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Border, 1f))
                    e.Graphics.DrawLine(p, 0, leftHeader.Height - 1, leftHeader.Width, leftHeader.Height - 1);
            };

            Label lbl = new Label
            {
                Text = "TAMİR PROSEDÜRLERİ & 3C VAKALAR",
                ForeColor = AppTheme.AccentText,
                Font = new Font("Segoe UI", 8.3f, FontStyle.Bold),
                Location = new Point(12, 8),
                AutoSize = true
            };
            _txtRepairFilter = new TextBox
            {
                Location = new Point(12, 31),
                Width = 320,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            AppTheme.StyleTextBox(_txtRepairFilter);
            leftHeader.Controls.AddRange(new Control[] { lbl, _txtRepairFilter });

            _lstRepairs = new ListBox { Dock = DockStyle.Fill };
            AppTheme.StyleListBox(_lstRepairs, 36);

            leftCard.Controls.Add(_lstRepairs);
            leftCard.Controls.Add(leftHeader);
            split.Panel1.Controls.Add(leftCard);

            Panel rightWrap = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.BgCanvas };

            CardPanel stepPanel = new CardPanel
            {
                Dock = DockStyle.Top,
                Height = 210,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                TopAccentColor = AppTheme.Success,
                Padding = new Padding(16, 10, 16, 10)
            };
            Label lblChecklist = new Label
            {
                Text = "☑️ UYGULAMALI ATÖLYE KONTROL LİSTESİ (Adımları İşaretleyin)",
                ForeColor = AppTheme.SuccessText,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 24
            };
            _chkRepairSteps = new CheckedListBox
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSubtle,
                ForeColor = AppTheme.TextPrimary,
                Font = new Font("Segoe UI", 9.2f),
                BorderStyle = BorderStyle.FixedSingle,
                CheckOnClick = true
            };
            stepPanel.Controls.Add(_chkRepairSteps);
            stepPanel.Controls.Add(lblChecklist);

            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = AppTheme.BgCanvas };
            CardPanel readerHost = AppTheme.CreateReaderHost(out _rtbRepair);

            rightWrap.Controls.Add(readerHost);
            rightWrap.Controls.Add(spacer);
            rightWrap.Controls.Add(stepPanel);
            split.Panel2.Controls.Add(rightWrap);

            _txtRepairFilter.TextChanged += (s, e) => PopulateRepairsList();
            _lstRepairs.SelectedIndexChanged += (s, e) =>
            {
                int idx = _lstRepairs.SelectedIndex;
                if (idx < 0 || idx >= _filteredRepairItems.Count) return;
                object item = _filteredRepairItems[idx];
                if (item is RepairGuide)
                    RenderRepairGuide((RepairGuide)item);
                else if (item is CaseStudyInfo)
                    RenderCaseStudy((CaseStudyInfo)item);
            };

            PopulateRepairsList();
            page.Controls.Add(split);
        }

        private void PopulateRepairsList()
        {
            _lstRepairs.Items.Clear();
            _filteredRepairItems.Clear();
            string q = (_txtRepairFilter != null ? _txtRepairFilter.Text : "").Trim().ToLowerInvariant();

            foreach (var r in AppDatabase.Repairs)
            {
                if (string.IsNullOrEmpty(q) || (r.Title + " " + r.Symptoms + " " + r.SystemCategory).ToLowerInvariant().Contains(q))
                {
                    _filteredRepairItems.Add(r);
                    _lstRepairs.Items.Add("🛠️ " + r.Title);
                }
            }
            foreach (var c in AppDatabase.CaseStudies)
            {
                if (string.IsNullOrEmpty(q) || (c.Title + " " + c.Vehicle + " " + c.Complaint + " " + c.Cause).ToLowerInvariant().Contains(q))
                {
                    _filteredRepairItems.Add(c);
                    _lstRepairs.Items.Add("📋 [3C] " + c.Title);
                }
            }
            if (_lstRepairs.Items.Count > 0) _lstRepairs.SelectedIndex = 0;
        }

        private void RenderRepairGuide(RepairGuide r)
        {
            _chkRepairSteps.Items.Clear();
            foreach (var st in r.StepByStepProcedure)
                _chkRepairSteps.Items.Add(st, false);

            _rtbRepair.Clear();
            AppTheme.AppendTitle(_rtbRepair, "🔧 " + r.Title + "\n");
            AppTheme.AppendBadgeLine(_rtbRepair, "⚠️ Risk Seviyesi: " + r.RiskLevel + "  •  Sistem: " + r.SystemCategory + "\n\n", AppTheme.DangerText);
            AppTheme.AppendDivider(_rtbRepair);

            AppTheme.AppendSectionHeader(_rtbRepair, "🧰 GEREKLİ KKD (PPE) VE ÖZEL TEST CİHAZLARI\n", AppTheme.Warning);
            AppTheme.AppendCallout(_rtbRepair, r.RequiredPpeAndTools + "\n\n", AppTheme.WarningText, false);

            AppTheme.AppendSectionHeader(_rtbRepair, "🔍 ARIZA BELİRTİLERİ VE KÖK NEDENLER\n", AppTheme.Accent);
            AppTheme.AppendBody(_rtbRepair, "• Belirtiler: " + r.Symptoms + "\n• Kök Nedenler:\n" + r.RootCauses + "\n\n");

            AppTheme.AppendSectionHeader(_rtbRepair, "🛠️ ADIM ADIM TAMİR VE ÇÖZÜM PROSEDÜRÜ\n", AppTheme.Success);
            foreach (var st in r.StepByStepProcedure)
                AppTheme.AppendBody(_rtbRepair, "▸ " + st + "\n\n");

            AppTheme.AppendSectionHeader(_rtbRepair, "✅ ONARIM DOĞRULAMA VE KALİBRASYON\n", AppTheme.Teal);
            AppTheme.AppendCallout(_rtbRepair, r.VerificationAndCalibration + "\n\n", AppTheme.SuccessText, false);

            AppTheme.AppendSectionHeader(_rtbRepair, "💡 USTA TEKNİSYEN İPUCU\n", AppTheme.Warning);
            AppTheme.AppendCallout(_rtbRepair, r.CriticalTechTips + "\n", AppTheme.WarningText, true);

            AppTheme.FinalizeReader(_rtbRepair, _readerZoom);
        }

        private void RenderCaseStudy(CaseStudyInfo c)
        {
            _chkRepairSteps.Items.Clear();
            _chkRepairSteps.Items.Add("1. Müşteri Şikayetini (Complaint) Doğrula: " + c.Title, true);
            _chkRepairSteps.Items.Add("2. Kök Nedeni (Cause) Tespit Et", true);
            _chkRepairSteps.Items.Add("3. Onarımı (Correction) Uygula ve İş Emrine 3C Yaz", true);

            _rtbRepair.Clear();
            AppTheme.AppendTitle(_rtbRepair, "📋 3C Saha Vakası: " + c.Title + "\n");
            AppTheme.AppendSubtitle(_rtbRepair, "🚗 Araç: " + c.Vehicle + "\n\n");
            AppTheme.AppendDivider(_rtbRepair);

            AppTheme.AppendSectionHeader(_rtbRepair, "1. ŞİKAYET (COMPLAINT)\n", AppTheme.Danger);
            AppTheme.AppendCallout(_rtbRepair, c.Complaint + "\n\n", AppTheme.DangerText, false);

            AppTheme.AppendSectionHeader(_rtbRepair, "2. KÖK NEDEN (CAUSE)\n", AppTheme.Warning);
            AppTheme.AppendBody(_rtbRepair, c.Cause + "\n\n");

            AppTheme.AppendSectionHeader(_rtbRepair, "3. DÜZELTME / ONARIM (CORRECTION)\n", AppTheme.Success);
            AppTheme.AppendCallout(_rtbRepair, c.Correction + "\n\n", AppTheme.SuccessText, false);

            AppTheme.AppendSectionHeader(_rtbRepair, "📌 ÇIKARILAN TEKNİK DERS\n", AppTheme.Accent);
            AppTheme.AppendCallout(_rtbRepair, c.TechnicalLesson + "\n", AppTheme.AccentText, true);

            AppTheme.FinalizeReader(_rtbRepair, _readerZoom);
        }

        // ================= BÖLÜM 4: OBD-II / HV DTC ARIZA KODLARI ÇÖZÜCÜ =================
        private void BuildTab4Dtcs(Panel page)
        {
            SplitContainer split = AppTheme.CreateCleanSplit(Orientation.Vertical, 340, 10);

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
                Height = 68,
                BackColor = AppTheme.BgSubtle,
                Padding = new Padding(12, 8, 12, 8)
            };
            filterPanel.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Border, 1f))
                    e.Graphics.DrawLine(p, 0, filterPanel.Height - 1, filterPanel.Width, filterPanel.Height - 1);
            };

            Label lbl = new Label
            {
                Text = "DTC KODU ARA (P0AA6, P0A80, C1256)",
                ForeColor = AppTheme.DangerText,
                Location = new Point(12, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.3f, FontStyle.Bold)
            };
            _txtDtcFilter = new TextBox
            {
                Location = new Point(12, 31),
                Width = 310,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            AppTheme.StyleTextBox(_txtDtcFilter);
            filterPanel.Controls.AddRange(new Control[] { lbl, _txtDtcFilter });

            _lstDtcs = new ListBox { Dock = DockStyle.Fill };
            AppTheme.StyleListBox(_lstDtcs, 36);

            leftCard.Controls.Add(_lstDtcs);
            leftCard.Controls.Add(filterPanel);
            split.Panel1.Controls.Add(leftCard);

            CardPanel readerHost = AppTheme.CreateReaderHost(out _rtbDtc);
            split.Panel2.Controls.Add(readerHost);

            _txtDtcFilter.TextChanged += (s, e) => PopulateDtcList();
            _lstDtcs.SelectedIndexChanged += (s, e) =>
            {
                int idx = _lstDtcs.SelectedIndex;
                if (idx >= 0 && idx < _filteredDtcs.Count)
                    RenderDtc(_filteredDtcs[idx]);
            };

            PopulateDtcList();
            page.Controls.Add(split);
        }

        private void PopulateDtcList()
        {
            _lstDtcs.Items.Clear();
            string q = (_txtDtcFilter.Text ?? "").Trim().ToLowerInvariant();
            _filteredDtcs = AppDatabase.Dtcs.Where(d =>
                string.IsNullOrEmpty(q) ||
                (d.Code + " " + d.Title + " " + d.System + " " + d.SubCodesExplanation).ToLowerInvariant().Contains(q)).ToList();

            foreach (var d in _filteredDtcs)
                _lstDtcs.Items.Add("🚨 " + d.Code + " — " + d.Title);
            if (_lstDtcs.Items.Count > 0) _lstDtcs.SelectedIndex = 0;
        }

        private void RenderDtc(DtcInfo d)
        {
            _rtbDtc.Clear();
            AppTheme.AppendTitle(_rtbDtc, "🚨 DTC " + d.Code + " — " + d.Title + "\n");
            AppTheme.AppendSubtitle(_rtbDtc, "İlgili Sistem: " + d.System + "\n\n");
            AppTheme.AppendDivider(_rtbDtc);

            AppTheme.AppendSectionHeader(_rtbDtc, "🔢 ALT BİLGİ KODLARI (INF / SUB-CODES)\n", AppTheme.Warning);
            AppTheme.AppendCallout(_rtbDtc, d.SubCodesInfo + "\n\n", AppTheme.WarningText, false);

            AppTheme.AppendSectionHeader(_rtbDtc, "📖 ARIZA KODUNUN TEKNİK AÇIKLAMASI\n", AppTheme.Accent);
            AppTheme.AppendBody(_rtbDtc, d.DetailedDescription + "\n\n");

            AppTheme.AppendSectionHeader(_rtbDtc, "⚠️ BELİRTİLER VE FAIL-SAFE DAVRANIŞI\n", AppTheme.Danger);
            AppTheme.AppendCallout(_rtbDtc, d.SymptomsAndFailSafe + "\n\n", AppTheme.DangerText, false);

            AppTheme.AppendSectionHeader(_rtbDtc, "🔍 OLASI KÖK NEDENLER\n", AppTheme.AccentText);
            foreach (var c in d.PossibleCauses)
                AppTheme.AppendBody(_rtbDtc, "   • " + c + "\n");
            AppTheme.AppendBody(_rtbDtc, "\n");

            AppTheme.AppendSectionHeader(_rtbDtc, "🛠️ ADIM ADIM TEŞHİS PROSEDÜRÜ\n", AppTheme.Teal);
            foreach (var s in d.DiagnosticSteps)
                AppTheme.AppendBody(_rtbDtc, "   ✔ " + s + "\n");
            AppTheme.AppendBody(_rtbDtc, "\n");

            AppTheme.AppendSectionHeader(_rtbDtc, "✅ KESİN ÇÖZÜM VE ONARIM PROSEDÜRÜ\n", AppTheme.Success);
            AppTheme.AppendCallout(_rtbDtc, d.HowToFix + "\n", AppTheme.SuccessText, true);

            AppTheme.FinalizeReader(_rtbDtc, _readerZoom);
        }

        // ================= BÖLÜM 10: 60 SORULUK SINAV VE TEKNİK SÖZLÜK =================
        private void BuildTab9ExamAndGlossary(Panel page)
        {
            SplitContainer split = AppTheme.CreateCleanSplit(Orientation.Vertical, 320, 10);

            CardPanel leftCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                Padding = new Padding(1)
            };

            Panel topLeft = new Panel
            {
                Dock = DockStyle.Top,
                Height = 78,
                BackColor = AppTheme.BgSubtle,
                Padding = new Padding(12, 8, 12, 8)
            };
            topLeft.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Border, 1f))
                    e.Graphics.DrawLine(p, 0, topLeft.Height - 1, topLeft.Width, topLeft.Height - 1);
            };

            int pct = _answeredCount > 0 ? (_correctCount * 100) / _answeredCount : 0;
            _lblExamScore = new Label
            {
                Text = string.Format("🏆 Puan: {0} / {1} (%{2})", _correctCount, _answeredCount, pct),
                ForeColor = AppTheme.SuccessText,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(12, 8),
                AutoSize = true
            };
            Button btnShowGlossary = new Button
            {
                Text = "📖 Teknik Terimler Sözlüğünü Aç",
                Location = new Point(12, 34),
                Size = new Size(292, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            AppTheme.StyleButton(btnShowGlossary, ButtonVariant.Primary);
            topLeft.Controls.AddRange(new Control[] { _lblExamScore, btnShowGlossary });

            _lstExam = new ListBox { Dock = DockStyle.Fill };
            AppTheme.StyleListBox(_lstExam, 34);
            foreach (var q in AppDatabase.Questions)
                _lstExam.Items.Add(q.Source);

            leftCard.Controls.Add(_lstExam);
            leftCard.Controls.Add(topLeft);
            split.Panel1.Controls.Add(leftCard);

            CardPanel rightPanel = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSurface,
                BorderColor = AppTheme.Border,
                Padding = new Padding(22, 18, 22, 18)
            };
            _lblQuestionTitle = new Label
            {
                Text = "Soru 1",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = AppTheme.Accent,
                Location = new Point(22, 16),
                AutoSize = true
            };
            _lblQuestionBody = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                Location = new Point(22, 46),
                Size = new Size(800, 68),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            _btnOptA = CreateOptionBtn(rightPanel, 122, "A");
            _btnOptB = CreateOptionBtn(rightPanel, 174, "B");
            _btnOptC = CreateOptionBtn(rightPanel, 226, "C");
            _btnOptD = CreateOptionBtn(rightPanel, 278, "D");

            Panel expHost = new Panel
            {
                Location = new Point(22, 336),
                Size = new Size(800, 340),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = AppTheme.BgSubtle,
                Padding = new Padding(16, 12, 16, 12)
            };
            expHost.Paint += (s, e) =>
            {
                using (Pen p = new Pen(AppTheme.Border, 1f))
                    e.Graphics.DrawRectangle(p, 0, 0, expHost.Width - 1, expHost.Height - 1);
            };

            _rtbExamExp = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.BgSubtle,
                ForeColor = AppTheme.TextBody,
                Font = new Font("Segoe UI", 10.2f),
                ReadOnly = true,
                BorderStyle = BorderStyle.None
            };
            expHost.Controls.Add(_rtbExamExp);

            rightPanel.Controls.AddRange(new Control[] { _lblQuestionTitle, _lblQuestionBody, expHost });
            split.Panel2.Controls.Add(rightPanel);

            _lstExam.SelectedIndexChanged += (s, e) =>
            {
                int idx = _lstExam.SelectedIndex;
                if (idx >= 0 && idx < AppDatabase.Questions.Count)
                    RenderQuestion(AppDatabase.Questions[idx]);
            };

            btnShowGlossary.Click += (s, e) => RenderGlossaryInExamBox();

            if (_lstExam.Items.Count > 0) _lstExam.SelectedIndex = 0;
            page.Controls.Add(split);
        }

        private Button CreateOptionBtn(Panel parent, int y, string optLetter)
        {
            Button btn = new Button
            {
                Location = new Point(22, y),
                Size = new Size(800, 44),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 12, 0),
                Font = new Font("Segoe UI", 9.6f, FontStyle.Bold),
                Tag = optLetter
            };
            AppTheme.StyleButton(btn, ButtonVariant.Secondary);
            btn.Click += OnExamOptionClick;
            parent.Controls.Add(btn);
            return btn;
        }

        private void ResetOptionStyle(Button b)
        {
            AppTheme.StyleButton(b, ButtonVariant.Secondary);
        }

        private void RenderQuestion(ExamQuestion q)
        {
            _lblQuestionTitle.Text = "🎓 " + q.Source;
            _lblQuestionBody.Text = q.Question;
            _btnOptA.Text = q.OptionA; ResetOptionStyle(_btnOptA);
            _btnOptB.Text = q.OptionB; ResetOptionStyle(_btnOptB);
            _btnOptC.Text = q.OptionC; ResetOptionStyle(_btnOptC);
            _btnOptD.Text = q.OptionD; ResetOptionStyle(_btnOptD);

            _rtbExamExp.Clear();
            AppTheme.AppendSubtitle(_rtbExamExp, "Yukarıdaki A, B, C veya D seçeneklerinden birine tıklayarak cevabınızı kontrol edin.\n");
            AppTheme.FinalizeReader(_rtbExamExp, _readerZoom);
        }

        private void OnExamOptionClick(object sender, EventArgs e)
        {
            int idx = _lstExam.SelectedIndex;
            if (idx < 0 || idx >= AppDatabase.Questions.Count) return;
            ExamQuestion q = AppDatabase.Questions[idx];
            Button clicked = (Button)sender;
            string chosen = clicked.Tag.ToString();

            bool isCorrect = (chosen == q.CorrectOption);
            if (!isCorrect)
            {
                clicked.BackColor = AppTheme.DangerSoft;
                clicked.ForeColor = AppTheme.DangerText;
                clicked.FlatAppearance.BorderColor = AppTheme.Danger;
            }

            foreach (Button b in new[] { _btnOptA, _btnOptB, _btnOptC, _btnOptD })
            {
                if (b.Tag.ToString() == q.CorrectOption)
                {
                    b.BackColor = AppTheme.SuccessSoft;
                    b.ForeColor = AppTheme.SuccessText;
                    b.FlatAppearance.BorderColor = AppTheme.Success;
                }
            }

            if (!_answeredQuestions.Contains(q.Number))
            {
                _answeredQuestions.Add(q.Number);
                _answeredCount++;
                if (isCorrect) _correctCount++;
                int pct = (_correctCount * 100) / Math.Max(1, _answeredCount);
                _lblExamScore.Text = string.Format("🏆 Puan: {0} / {1} (%{2})", _correctCount, _answeredCount, pct);
            }

            _rtbExamExp.Clear();
            AppTheme.AppendSectionHeader(_rtbExamExp,
                isCorrect ? "✅ TEBRİKLER! DOĞRU CEVAP (" + q.CorrectOption + ")\n\n" : "❌ YANLIŞ SEÇİM! DOĞRU CEVAP: " + q.CorrectOption + "\n\n",
                isCorrect ? AppTheme.Success : AppTheme.Danger);
            AppTheme.AppendSectionHeader(_rtbExamExp, "📘 TEKNİK AÇIKLAMA\n", AppTheme.Accent);
            AppTheme.AppendBody(_rtbExamExp, q.Explanation + "\n");
            AppTheme.FinalizeReader(_rtbExamExp, _readerZoom);
        }

        private void RenderGlossaryInExamBox()
        {
            _rtbExamExp.Clear();
            AppTheme.AppendTitle(_rtbExamExp, "📖 Teknik Terimler ve Kısaltmalar Sözlüğü\n");
            AppTheme.AppendDivider(_rtbExamExp);
            foreach (var g in AppDatabase.Glossary)
            {
                AppTheme.AppendSectionHeader(_rtbExamExp, "• " + g.Term + " — " + g.TurkishTitle + " (" + g.EnglishExpansion + ") [" + g.Category + "]\n", AppTheme.AccentText);
                AppTheme.AppendBody(_rtbExamExp, "  " + g.Definition + "\n\n");
            }
            AppTheme.FinalizeReader(_rtbExamExp, _readerZoom);
        }

        // ================= GENEL VERİTABANI ARAMASI =================
        private void RunGlobalSearch()
        {
            string q = (_txtGlobalSearch.Text ?? "").Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(q)) return;

            Form dlg = new Form
            {
                Text = "Arama Sonuçları: '" + _txtGlobalSearch.Text + "'",
                Size = new Size(980, 680),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = AppTheme.BgCanvas,
                ForeColor = AppTheme.TextPrimary,
                Padding = new Padding(14)
            };

            RichTextBox rtb;
            CardPanel host = AppTheme.CreateReaderHost(out rtb);
            dlg.Controls.Add(host);

            AppTheme.AppendTitle(rtb, "🔍 '" + _txtGlobalSearch.Text + "' Arama Sonuçları\n");
            AppTheme.AppendDivider(rtb);
            int count = 0;

            foreach (var sn in AppDatabase.Sensors.Where(sn => (sn.Id + " " + sn.Name + " " + sn.EnglishName + " " + sn.ExactLocation + " " + sn.WhatItDoes + " " + sn.PinoutAndWiring + " " + sn.HowToTest).ToLowerInvariant().Contains(q)))
            {
                count++;
                AppTheme.AppendSectionHeader(rtb, string.Format("📡 [SENSÖR] [{0}] {1} ({2})\n", sn.Id, sn.Name, sn.VehicleZone), AppTheme.Accent);
                AppTheme.AppendBody(rtb, "📍 Konumu: " + sn.ExactLocation + "\n🎯 Görevi: " + sn.WhatItDoes + "\n🔌 Pin-Out: " + sn.PinoutAndWiring + "\n🛠️ Test: " + sn.HowToTest + "\n\n");
            }
            foreach (var s in AppDatabase.Scenarios.Where(s => (s.Title + s.Vehicle + s.CustomerComplaint + s.ScanDtcResult + s.DetailedExplanation).ToLowerInvariant().Contains(q)))
            {
                count++;
                AppTheme.AppendSectionHeader(rtb, string.Format("🎮 [SANAL VAKA] {0} ({1})\n", s.Title, s.Vehicle), AppTheme.Success);
                AppTheme.AppendBody(rtb, "Şikayet: " + s.CustomerComplaint + "\nKök Neden: " + s.DetailedExplanation + "\n\n");
            }
            foreach (var p in AppDatabase.Parts.Where(p => (p.Name + p.EnglishName + p.WhatItDoes + p.HowItWorks + p.NormalValues).ToLowerInvariant().Contains(q)))
            {
                count++;
                AppTheme.AppendSectionHeader(rtb, string.Format("⚙️ [PARÇA] {0} ({1})\n", p.Name, p.SystemCategory), AppTheme.Teal);
                AppTheme.AppendBody(rtb, "Ne İşe Yarar: " + p.WhatItDoes + "\nNasıl Çalışır: " + p.HowItWorks + "\nTest ve Onarım: " + p.HowToTest + "\n\n");
            }
            foreach (var d in AppDatabase.Dtcs.Where(d => (d.Code + d.Title + d.DetailedDescription + d.HowToFix).ToLowerInvariant().Contains(q)))
            {
                count++;
                AppTheme.AppendSectionHeader(rtb, string.Format("🚨 [DTC] {0} — {1}\n", d.Code, d.Title), AppTheme.Danger);
                AppTheme.AppendBody(rtb, d.DetailedDescription + "\nÇözüm: " + d.HowToFix + "\n\n");
            }
            foreach (var r in AppDatabase.Repairs.Where(r => (r.Title + r.Symptoms + string.Join(" ", r.StepByStepProcedure)).ToLowerInvariant().Contains(q)))
            {
                count++;
                AppTheme.AppendSectionHeader(rtb, "🔧 [TAMİR PROSEDÜRÜ] " + r.Title + "\n", AppTheme.Success);
                AppTheme.AppendBody(rtb, string.Join("\n", r.StepByStepProcedure) + "\n\n");
            }
            foreach (var c in AppDatabase.Chapters.Where(c => (c.Title + c.Overview + c.SystemHowItWorks + string.Join(" ", c.Sections.Select(s => s.Title + s.Content))).ToLowerInvariant().Contains(q)))
            {
                count++;
                AppTheme.AppendSectionHeader(rtb, "📘 [BÖLÜM] " + c.Title + "\n", AppTheme.AccentText);
                AppTheme.AppendBody(rtb, c.Overview + "\n" + c.SystemHowItWorks + "\n\n");
            }

            if (count == 0)
                AppTheme.AppendCallout(rtb, "Eşleşen sonuç bulunamadı. 'P0AA6', 'MG1', 'Atkinson', 'POE', 'J1772', 'Resolver' veya 'CAN' gibi bir kelime deneyin.", AppTheme.WarningText, true);

            AppTheme.FinalizeReader(rtb, _readerZoom);
            dlg.ShowDialog(this);
        }
    }
}
