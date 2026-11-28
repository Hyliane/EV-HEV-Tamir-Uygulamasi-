using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace EvHevMasterApp
{
    public enum ButtonVariant
    {
        Primary,
        Secondary,
        Ghost,
        Success,
        Danger,
        TabActive,
        TabIdle
    }

    public class CardPanel : Panel
    {
        private Color _borderColor;
        private Color _topAccentColor;

        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; this.Invalidate(); }
        }

        public Color TopAccentColor
        {
            get { return _topAccentColor; }
            set { _topAccentColor = value; this.Invalidate(); }
        }

        public CardPanel()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.BackColor = AppTheme.BgSurface;
            _borderColor = AppTheme.Border;
            _topAccentColor = Color.Empty;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;
            if (w <= 1 || h <= 1) return;

            if (_topAccentColor != Color.Empty)
            {
                using (SolidBrush ab = new SolidBrush(_topAccentColor))
                {
                    g.FillRectangle(ab, 0, 0, w, 3);
                }
            }

            Color border = _borderColor.IsEmpty ? AppTheme.Border : _borderColor;
            using (Pen p = new Pen(border, 1f))
            {
                g.DrawRectangle(p, 0, 0, w - 1, h - 1);
            }
        }
    }

    public static class AppTheme
    {
        public static bool IsDarkMode = false;

        // Core Surfaces
        public static Color BgCanvas
        {
            get { return IsDarkMode ? Color.FromArgb(17, 24, 39) : Color.FromArgb(244, 246, 250); }
        }

        public static Color BgSidebar
        {
            get { return IsDarkMode ? Color.FromArgb(24, 32, 48) : Color.FromArgb(255, 255, 255); }
        }

        public static Color BgSurface
        {
            get { return IsDarkMode ? Color.FromArgb(30, 41, 59) : Color.FromArgb(255, 255, 255); }
        }

        public static Color BgSubtle
        {
            get { return IsDarkMode ? Color.FromArgb(23, 32, 49) : Color.FromArgb(248, 250, 252); }
        }

        public static Color BgHover
        {
            get { return IsDarkMode ? Color.FromArgb(40, 53, 75) : Color.FromArgb(241, 245, 249); }
        }

        public static Color Border
        {
            get { return IsDarkMode ? Color.FromArgb(51, 65, 85) : Color.FromArgb(226, 232, 240); }
        }

        public static Color BorderStrong
        {
            get { return IsDarkMode ? Color.FromArgb(71, 85, 105) : Color.FromArgb(203, 213, 225); }
        }

        // Typography
        public static Color TextPrimary
        {
            get { return IsDarkMode ? Color.FromArgb(241, 245, 249) : Color.FromArgb(24, 34, 48); }
        }

        public static Color TextBody
        {
            get { return IsDarkMode ? Color.FromArgb(216, 224, 236) : Color.FromArgb(45, 58, 75); }
        }

        public static Color TextSecondary
        {
            get { return IsDarkMode ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139); }
        }

        // Accents & Semantic Tones
        public static Color Accent
        {
            get { return IsDarkMode ? Color.FromArgb(96, 165, 250) : Color.FromArgb(37, 99, 235); }
        }

        public static Color AccentDark
        {
            get { return IsDarkMode ? Color.FromArgb(59, 130, 246) : Color.FromArgb(29, 78, 216); }
        }

        public static Color AccentSoft
        {
            get { return IsDarkMode ? Color.FromArgb(30, 58, 100) : Color.FromArgb(239, 246, 255); }
        }

        public static Color AccentText
        {
            get { return IsDarkMode ? Color.FromArgb(191, 219, 254) : Color.FromArgb(30, 64, 175); }
        }

        public static Color Teal
        {
            get { return IsDarkMode ? Color.FromArgb(45, 212, 191) : Color.FromArgb(13, 148, 136); }
        }

        public static Color Success
        {
            get { return IsDarkMode ? Color.FromArgb(52, 211, 153) : Color.FromArgb(5, 150, 105); }
        }

        public static Color SuccessSoft
        {
            get { return IsDarkMode ? Color.FromArgb(20, 55, 45) : Color.FromArgb(236, 253, 245); }
        }

        public static Color SuccessText
        {
            get { return IsDarkMode ? Color.FromArgb(167, 243, 208) : Color.FromArgb(6, 95, 70); }
        }

        public static Color Warning
        {
            get { return IsDarkMode ? Color.FromArgb(251, 191, 36) : Color.FromArgb(217, 119, 6); }
        }

        public static Color WarningSoft
        {
            get { return IsDarkMode ? Color.FromArgb(62, 46, 18) : Color.FromArgb(255, 251, 235); }
        }

        public static Color WarningText
        {
            get { return IsDarkMode ? Color.FromArgb(253, 230, 138) : Color.FromArgb(146, 64, 14); }
        }

        public static Color Danger
        {
            get { return IsDarkMode ? Color.FromArgb(248, 113, 113) : Color.FromArgb(220, 38, 38); }
        }

        public static Color DangerSoft
        {
            get { return IsDarkMode ? Color.FromArgb(68, 28, 34) : Color.FromArgb(254, 242, 242); }
        }

        public static Color DangerText
        {
            get { return IsDarkMode ? Color.FromArgb(254, 202, 202) : Color.FromArgb(153, 27, 27); }
        }

        public static Color HvOrange
        {
            get { return IsDarkMode ? Color.FromArgb(249, 115, 22) : Color.FromArgb(234, 88, 12); }
        }

        // Framed Workshop Instrument Screens
        public static Color InstrumentBg
        {
            get { return IsDarkMode ? Color.FromArgb(13, 19, 31) : Color.FromArgb(22, 30, 46); }
        }

        public static Color InstrumentGrid
        {
            get { return IsDarkMode ? Color.FromArgb(30, 48, 72) : Color.FromArgb(36, 52, 77); }
        }

        public static Color InstrumentText
        {
            get { return Color.FromArgb(134, 239, 172); }
        }

        public static Color LcdBg
        {
            get { return Color.FromArgb(217, 249, 157); }
        }

        public static Color LcdWarnBg
        {
            get { return Color.FromArgb(254, 240, 138); }
        }

        public static Color LcdDangerBg
        {
            get { return Color.FromArgb(254, 202, 202); }
        }

        public static Color LcdText
        {
            get { return Color.FromArgb(15, 23, 42); }
        }

        public static void StyleButton(Button btn, ButtonVariant variant)
        {
            if (btn == null) return;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;

            if (variant == ButtonVariant.Primary || variant == ButtonVariant.TabActive)
            {
                btn.BackColor = Accent;
                btn.ForeColor = IsDarkMode ? Color.FromArgb(15, 23, 42) : Color.White;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Accent;
                btn.FlatAppearance.MouseOverBackColor = AccentDark;
                btn.FlatAppearance.MouseDownBackColor = AccentDark;
            }
            else if (variant == ButtonVariant.Success)
            {
                btn.BackColor = Success;
                btn.ForeColor = IsDarkMode ? Color.FromArgb(15, 23, 42) : Color.White;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Success;
                btn.FlatAppearance.MouseOverBackColor = SuccessText;
                btn.FlatAppearance.MouseDownBackColor = SuccessText;
            }
            else if (variant == ButtonVariant.Danger)
            {
                btn.BackColor = Danger;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Danger;
                btn.FlatAppearance.MouseOverBackColor = DangerText;
                btn.FlatAppearance.MouseDownBackColor = DangerText;
            }
            else if (variant == ButtonVariant.Ghost)
            {
                btn.BackColor = Color.Transparent;
                btn.ForeColor = TextSecondary;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Border;
                btn.FlatAppearance.MouseOverBackColor = BgHover;
                btn.FlatAppearance.MouseDownBackColor = AccentSoft;
            }
            else if (variant == ButtonVariant.TabIdle)
            {
                btn.BackColor = BgSubtle;
                btn.ForeColor = TextBody;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Border;
                btn.FlatAppearance.MouseOverBackColor = AccentSoft;
                btn.FlatAppearance.MouseDownBackColor = AccentSoft;
            }
            else
            {
                // Secondary
                btn.BackColor = BgSubtle;
                btn.ForeColor = TextPrimary;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = BorderStrong;
                btn.FlatAppearance.MouseOverBackColor = BgHover;
                btn.FlatAppearance.MouseDownBackColor = AccentSoft;
            }
        }

        public static void StyleTextBox(TextBox txt)
        {
            if (txt == null) return;
            txt.BackColor = BgSubtle;
            txt.ForeColor = TextPrimary;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 9.5f);
        }

        public static void StyleComboBox(ComboBox cmb)
        {
            if (cmb == null) return;
            cmb.BackColor = BgSurface;
            cmb.ForeColor = TextPrimary;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.Font = new Font("Segoe UI", 9f);
        }

        public static void StyleListBox(ListBox lb, int itemHeight)
        {
            if (lb == null) return;
            lb.DrawMode = DrawMode.OwnerDrawFixed;
            lb.ItemHeight = itemHeight;
            lb.BorderStyle = BorderStyle.None;
            lb.BackColor = BgSurface;
            lb.ForeColor = TextPrimary;
            lb.IntegralHeight = false;

            lb.DrawItem += OnDrawCleanListItem;
        }

        private static void OnDrawCleanListItem(object sender, DrawItemEventArgs e)
        {
            ListBox lb = sender as ListBox;
            if (lb == null || e.Index < 0 || e.Index >= lb.Items.Count) return;

            Graphics g = e.Graphics;
            Rectangle r = e.Bounds;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color bg = selected ? AccentSoft : BgSurface;
            using (SolidBrush bgBrush = new SolidBrush(bg))
            {
                g.FillRectangle(bgBrush, r);
            }

            if (selected)
            {
                using (SolidBrush barBrush = new SolidBrush(Accent))
                {
                    g.FillRectangle(barBrush, r.X, r.Y + 4, 3, Math.Max(4, r.Height - 8));
                }
            }

            using (Pen sepPen = new Pen(Border, 1f))
            {
                g.DrawLine(sepPen, r.X + 10, r.Bottom - 1, r.Right - 10, r.Bottom - 1);
            }

            string text = lb.Items[e.Index] != null ? lb.Items[e.Index].ToString() : "";
            Rectangle textRect = new Rectangle(r.X + 12, r.Y + 2, Math.Max(10, r.Width - 20), Math.Max(10, r.Height - 4));
            Color fg = selected ? AccentText : TextPrimary;
            using (Font itemFont = new Font("Segoe UI", 9.2f, selected ? FontStyle.Bold : FontStyle.Regular))
            {
                TextRenderer.DrawText(
                    g,
                    text,
                    itemFont,
                    textRect,
                    fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }
        }

        public static CardPanel CreateReaderHost(out RichTextBox rtb)
        {
            CardPanel host = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = BgSurface,
                BorderColor = Border,
                Padding = new Padding(22, 16, 22, 16)
            };

            rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = BgSurface,
                ForeColor = TextBody,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                DetectUrls = false,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            host.Controls.Add(rtb);
            return host;
        }

        public static SplitContainer CreateCleanSplit(Orientation orientation, int desiredDistance, int splitterWidth)
        {
            SplitContainer sc = new SplitContainer
            {
                Size = new Size(1100, 680),
                Orientation = orientation,
                Panel1MinSize = 25,
                Panel2MinSize = 25,
                SplitterDistance = desiredDistance,
                SplitterWidth = splitterWidth,
                Dock = DockStyle.Fill,
                BackColor = BgCanvas
            };

            bool userAdjusted = false;
            bool applying = false;
            sc.SplitterMoved += (s, e) =>
            {
                if (!applying) userAdjusted = true;
            };
            sc.SizeChanged += (s, e) =>
            {
                if (userAdjusted) return;
                int total = (sc.Orientation == Orientation.Vertical) ? sc.Width : sc.Height;
                if (total > desiredDistance + 80)
                {
                    try
                    {
                        applying = true;
                        sc.SplitterDistance = desiredDistance;
                    }
                    catch { }
                    finally
                    {
                        applying = false;
                    }
                }
            };
            return sc;
        }

        // RichTextBox Typography Helpers
        public static void AppendTitle(RichTextBox rtb, string text)
        {
            AppendStyled(rtb, text, 15f, FontStyle.Bold, TextPrimary, 0);
        }

        public static void AppendSubtitle(RichTextBox rtb, string text)
        {
            AppendStyled(rtb, text, 9.8f, FontStyle.Regular, TextSecondary, 0);
        }

        public static void AppendBadgeLine(RichTextBox rtb, string text, Color color)
        {
            AppendStyled(rtb, text, 9.2f, FontStyle.Bold, color, 0);
        }

        public static void AppendDivider(RichTextBox rtb)
        {
            AppendStyled(rtb, "────────────────────────────────────────────────────────────────────────\n\n", 8.5f, FontStyle.Regular, BorderStrong, 0);
        }

        public static void AppendSectionHeader(RichTextBox rtb, string text, Color? accent)
        {
            Color col = accent.HasValue ? accent.Value : Accent;
            AppendStyled(rtb, text, 11.2f, FontStyle.Bold, col, 0);
        }

        public static void AppendBody(RichTextBox rtb, string text)
        {
            AppendStyled(rtb, text, 10.3f, FontStyle.Regular, TextBody, 0);
        }

        public static void AppendCallout(RichTextBox rtb, string text, Color textColor, bool bold)
        {
            AppendStyled(rtb, text, 10f, bold ? FontStyle.Bold : FontStyle.Regular, textColor, 14);
        }

        private static void AppendStyled(RichTextBox rtb, string text, float size, FontStyle style, Color color, int indent)
        {
            if (rtb == null || rtb.IsDisposed || string.IsNullOrEmpty(text)) return;
            rtb.SelectionStart = rtb.TextLength;
            rtb.SelectionLength = 0;
            rtb.SelectionIndent = indent;
            using (Font f = new Font("Segoe UI", size, style))
            {
                rtb.SelectionFont = f;
                rtb.SelectionColor = color;
                rtb.AppendText(text);
            }
            rtb.SelectionIndent = 0;
        }

        public static void FinalizeReader(RichTextBox rtb, float zoomFactor)
        {
            if (rtb == null || rtb.IsDisposed) return;

            try
            {
                if (rtb.IsHandleCreated && rtb.TextLength > 0)
                {
                    rtb.SelectAll();
                    PARAFORMAT2 pf = new PARAFORMAT2();
                    pf.cbSize = Marshal.SizeOf(typeof(PARAFORMAT2));
                    pf.dwMask = PFM_LINESPACING;
                    pf.bLineSpacingRule = 5;
                    pf.dyLineSpacing = 27; // ~1.35x-1.38x reading line spacing
                    SendMessage(rtb.Handle, EM_SETPARAFORMAT, IntPtr.Zero, ref pf);
                }
            }
            catch
            {
                // Fallback gracefully if RichEdit version ignores PARAFORMAT2
            }

            rtb.SelectionStart = 0;
            rtb.SelectionLength = 0;
            try { rtb.ScrollToCaret(); } catch { }
            try { rtb.ZoomFactor = zoomFactor; } catch { }
        }

        private const int WM_USER = 0x0400;
        private const int EM_SETPARAFORMAT = WM_USER + 71;
        private const uint PFM_LINESPACING = 0x00000100;

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        private struct PARAFORMAT2
        {
            public int cbSize;
            public uint dwMask;
            public short wNumbering;
            public short wReserved;
            public int dxStartIndent;
            public int dxRightIndent;
            public int dxOffset;
            public short wAlignment;
            public short cTabCount;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public int[] rgxTabs;
            public int dySpaceBefore;
            public int dySpaceAfter;
            public int dyLineSpacing;
            public short sStyle;
            public byte bLineSpacingRule;
            public byte bOutlineLevel;
            public short wShadingWeight;
            public short wShadingStyle;
            public short wNumberingStart;
            public short wNumberingStyle;
            public short wNumberingTab;
            public short wBorderSpace;
            public short wBorderWidth;
            public short wBorders;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref PARAFORMAT2 lParam);
    }
}
