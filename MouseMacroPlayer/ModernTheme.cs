using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MouseMacroPlayer
{
    public static class ModernTheme
    {
        // === Background ===
        public static readonly Color FormBackground = Color.FromArgb(240, 242, 245);
        public static readonly Color CardBackground = Color.White;
        public static readonly Color InputBackground = Color.FromArgb(248, 249, 252);

        // === Accent Colors ===
        public static readonly Color Danger = Color.FromArgb(235, 87, 87);
        public static readonly Color DangerHover = Color.FromArgb(215, 70, 70);
        public static readonly Color Success = Color.FromArgb(76, 175, 130);
        public static readonly Color SuccessHover = Color.FromArgb(62, 158, 115);
        public static readonly Color Primary = Color.FromArgb(91, 110, 245);
        public static readonly Color PrimaryHover = Color.FromArgb(75, 94, 220);
        public static readonly Color Neutral = Color.FromArgb(108, 117, 135);
        public static readonly Color NeutralHover = Color.FromArgb(90, 99, 117);

        // === Text ===
        public static readonly Color TextPrimary = Color.FromArgb(30, 42, 58);
        public static readonly Color TextSecondary = Color.FromArgb(140, 149, 166);
        public static readonly Color TextOnAccent = Color.White;

        // === Borders & List ===
        public static readonly Color Border = Color.FromArgb(226, 230, 237);
        public static readonly Color ListSelected = Color.FromArgb(235, 238, 255);

        // === Event accent bars ===
        public static readonly Color AccentMouse = Color.FromArgb(91, 110, 245);
        public static readonly Color AccentKey = Color.FromArgb(76, 175, 130);
        public static readonly Color AccentDelay = Color.FromArgb(245, 166, 35);

        public static void StyleButton(Button btn, Color bgColor, Color hoverColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hoverColor;
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(hoverColor, 0.05f);
            btn.BackColor = bgColor;
            btn.ForeColor = TextOnAccent;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            ApplyRoundedRegion(btn, 10);
        }

        public static void StyleOutlineButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Border;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 247, 250);
            btn.FlatAppearance.MouseDownBackColor = Border;
            btn.BackColor = CardBackground;
            btn.ForeColor = TextPrimary;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            ApplyRoundedRegion(btn, 10);
        }

        public static void ApplyRoundedRegion(Control ctrl, int radius)
        {
            ctrl.Region = CreateRoundedRegion(ctrl.Width, ctrl.Height, radius);
            ctrl.Resize += (s, e) =>
            {
                ctrl.Region = CreateRoundedRegion(ctrl.Width, ctrl.Height, radius);
            };
        }

        private static Region CreateRoundedRegion(int w, int h, int r)
        {
            if (w <= 0 || h <= 0) return null;
            using (GraphicsPath path = new GraphicsPath())
            {
                int d = r * 2;
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(w - d, 0, d, d, 270, 90);
                path.AddArc(w - d, h - d, d, d, 0, 90);
                path.AddArc(0, h - d, d, d, 90, 90);
                path.CloseFigure();
                return new Region(path);
            }
        }
    }

    public class ModernMenuRenderer : ToolStripProfessionalRenderer
    {
        public ModernMenuRenderer() : base(new ModernColorTable()) { }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            var rc = new Rectangle(Point.Empty, e.Item.Size);
            Color c = (e.Item.Selected || e.Item.Pressed)
                ? Color.FromArgb(245, 247, 250)
                : ModernTheme.CardBackground;
            using (var b = new SolidBrush(c))
                e.Graphics.FillRectangle(b, rc);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = ModernTheme.TextPrimary;
            base.OnRenderItemText(e);
        }
    }

    public class ModernColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(245, 247, 250);
        public override Color MenuItemBorder => Color.Transparent;
        public override Color MenuBorder => ModernTheme.Border;
        public override Color MenuStripGradientBegin => ModernTheme.CardBackground;
        public override Color MenuStripGradientEnd => ModernTheme.CardBackground;
        public override Color MenuItemSelectedGradientBegin => Color.FromArgb(245, 247, 250);
        public override Color MenuItemSelectedGradientEnd => Color.FromArgb(245, 247, 250);
        public override Color MenuItemPressedGradientBegin => ModernTheme.ListSelected;
        public override Color MenuItemPressedGradientEnd => ModernTheme.ListSelected;
        public override Color ImageMarginGradientBegin => ModernTheme.CardBackground;
        public override Color ImageMarginGradientMiddle => ModernTheme.CardBackground;
        public override Color ImageMarginGradientEnd => ModernTheme.CardBackground;
        public override Color ToolStripDropDownBackground => ModernTheme.CardBackground;
        public override Color SeparatorDark => ModernTheme.Border;
        public override Color SeparatorLight => ModernTheme.CardBackground;
    }
}