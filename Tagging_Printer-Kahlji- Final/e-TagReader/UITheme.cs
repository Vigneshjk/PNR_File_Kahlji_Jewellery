using System.Drawing;

namespace _2CQR
{
    /// <summary>
    /// Centralized UI theme — clean white/gold professional theme.
    /// Larger fonts throughout for better readability.
    /// </summary>
    public static class UITheme
    {
        // ── Palette ──────────────────────────────────────────────────────────
        public static readonly Color FormBack        = Color.FromArgb(245, 246, 250);
        public static readonly Color PanelBack       = Color.White;
        public static readonly Color HeaderBack      = Color.White;
        public static readonly Color GroupBack       = Color.White;
        public static readonly Color FooterBack      = Color.FromArgb(250, 250, 252);

        public static readonly Color AccentGold      = Color.FromArgb(184, 134,  11);
        public static readonly Color AccentGoldLight = Color.FromArgb(212, 175,  55);
        public static readonly Color AccentGoldHover = Color.FromArgb(155,  105,   5);
        public static readonly Color AccentGoldBg    = Color.FromArgb(255, 248, 220);

        public static readonly Color TextDark        = Color.FromArgb( 25,  25,  25);
        public static readonly Color TextMid         = Color.FromArgb( 70,  70,  70);
        public static readonly Color TextMuted       = Color.FromArgb(140, 140, 140);
        public static readonly Color BorderColor     = Color.FromArgb(180, 180, 195);
        public static readonly Color BorderFocus     = Color.FromArgb(184, 134,  11);

        public static readonly Color BtnPrimary      = Color.FromArgb(184, 134,  11);
        public static readonly Color BtnPrimaryText  = Color.White;
        public static readonly Color BtnSecondary    = Color.White;
        public static readonly Color BtnSecondaryText= Color.FromArgb(184, 134,  11);

        public static readonly Color GridHeaderBack  = Color.FromArgb(184, 134,  11);
        public static readonly Color GridHeaderFore  = Color.White;
        public static readonly Color GridRowBack     = Color.White;
        public static readonly Color GridAltRowBack  = Color.FromArgb(255, 252, 240);
        public static readonly Color GridSelBack     = Color.FromArgb(255, 220, 100);
        public static readonly Color GridSelFore     = Color.FromArgb( 25,  25,  25);
        public static readonly Color GridBorder      = Color.FromArgb(220, 215, 200);

        public static readonly Color SuccessGreen    = Color.FromArgb( 39, 174,  96);
        public static readonly Color ErrorRed        = Color.FromArgb(192,  57,  43);

        // ── Typography  (bumped up from 9pt → 11pt base) ─────────────────────
        public static readonly Font FontTitle        = new Font("Segoe UI", 20f, FontStyle.Bold);
        public static readonly Font FontSubtitle     = new Font("Segoe UI", 11f, FontStyle.Regular);
        public static readonly Font FontGroupTitle   = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font FontLabel        = new Font("Segoe UI", 11f, FontStyle.Regular);
        public static readonly Font FontLabelBold    = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font FontInput        = new Font("Segoe UI", 11f, FontStyle.Regular);
        public static readonly Font FontButton       = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font FontSmall        = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font FontGrid         = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font FontGridHeader   = new Font("Segoe UI", 10f, FontStyle.Bold);
    }
}
