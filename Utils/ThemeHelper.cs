namespace CafeStockManager.Utils;

/// <summary>
/// Centralized cafe-inspired color palette, typography, and WinForms control styling helpers.
/// </summary>
public static class ThemeHelper
{
    // Core Cafe Color Palette
    public static readonly Color EspressoDark = Color.FromArgb(44, 34, 30);        // #2C221E - Sidebar & dark headers
    public static readonly Color EspressoMedium = Color.FromArgb(66, 50, 44);      // #42322C - Hover / secondary dark surface
    public static readonly Color RoastAccent = Color.FromArgb(139, 90, 43);        // #8B5A2B - Primary action accent
    public static readonly Color RoastAccentHover = Color.FromArgb(115, 72, 32);   // #734820 - Primary hover
    public static readonly Color CaramelHighlight = Color.FromArgb(198, 146, 94);  // #C6925E - Active border / badge highlight
    public static readonly Color CreamBackground = Color.FromArgb(247, 244, 240);  // #F7F4F0 - Main content background
    public static readonly Color CardSurface = Color.White;                        // #FFFFFF - Cards & panels
    public static readonly Color SubtleBorder = Color.FromArgb(224, 217, 209);     // #E0D9D1 - Soft dividers
    public static readonly Color TextPrimary = Color.FromArgb(38, 32, 29);         // #26201D - Primary dark text
    public static readonly Color TextSecondary = Color.FromArgb(110, 98, 91);      // #6E625B - Muted captions
    public static readonly Color TextOnDark = Color.FromArgb(248, 245, 242);       // #F8F5F2 - Light text on espresso

    // Semantic Status Colors
    public static readonly Color SuccessGreen = Color.FromArgb(46, 125, 50);
    public static readonly Color WarningAmber = Color.FromArgb(198, 124, 0);
    public static readonly Color DangerRed = Color.FromArgb(183, 28, 28);
    public static readonly Color InfoBlue = Color.FromArgb(33, 97, 140);

    // Typography
    public static readonly Font TitleFont = new("Segoe UI", 16F, FontStyle.Bold);
    public static readonly Font SubtitleFont = new("Segoe UI Semibold", 11F, FontStyle.Regular);
    public static readonly Font BodyFont = new("Segoe UI", 9.5F, FontStyle.Regular);
    public static readonly Font BodyBoldFont = new("Segoe UI", 9.5F, FontStyle.Bold);
    public static readonly Font CaptionFont = new("Segoe UI", 8.5F, FontStyle.Regular);
    public static readonly Font NavButtonFont = new("Segoe UI Semibold", 10F, FontStyle.Regular);

    /// <summary>
    /// Applies standard primary accent styling to a primary action button.
    /// </summary>
    public static void StylePrimaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = RoastAccentHover;
        button.BackColor = RoastAccent;
        button.ForeColor = Color.White;
        button.Font = BodyBoldFont;
        button.Cursor = Cursors.Hand;
    }

    /// <summary>
    /// Applies clean secondary/outline styling to secondary action buttons (e.g., Logout).
    /// </summary>
    public static void StyleSecondaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = SubtleBorder;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 232, 226);
        button.BackColor = CardSurface;
        button.ForeColor = TextPrimary;
        button.Font = BodyBoldFont;
        button.Cursor = Cursors.Hand;
    }

    /// <summary>
    /// Applies red destructive styling for delete buttons.
    /// </summary>
    public static void StyleDangerButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(148, 22, 22);
        button.BackColor = DangerRed;
        button.ForeColor = Color.White;
        button.Font = BodyBoldFont;
        button.Cursor = Cursors.Hand;
    }

    /// <summary>
    /// Styles a sidebar navigation button based on whether it represents the active module.
    /// </summary>
    public static void StyleSidebarButton(Button button, bool isActive)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = isActive ? RoastAccent : EspressoMedium;
        button.BackColor = isActive ? RoastAccent : EspressoDark;
        button.ForeColor = TextOnDark;
        button.Font = NavButtonFont;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(16, 0, 12, 0);
        button.Cursor = Cursors.Hand;
    }

    /// <summary>
    /// Applies consistent card container styling with a light border.
    /// </summary>
    public static void StyleCardPanel(Panel panel)
    {
        panel.BackColor = CardSurface;
        panel.BorderStyle = BorderStyle.FixedSingle;
    }

    /// <summary>
    /// Applies cohesive cafe-themed styling to read-only data grids.
    /// </summary>
    public static void StyleDataGridView(DataGridView grid)
    {
        grid.BackgroundColor = CardSurface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = SubtleBorder;

        grid.ColumnHeadersDefaultCellStyle.BackColor = EspressoDark;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextOnDark;
        grid.ColumnHeadersDefaultCellStyle.Font = BodyBoldFont;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 6, 6, 6);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        grid.DefaultCellStyle.BackColor = CardSurface;
        grid.DefaultCellStyle.ForeColor = TextPrimary;
        grid.DefaultCellStyle.Font = BodyFont;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 224, 212);
        grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
        grid.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);

        grid.RowTemplate.Height = 32;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }
}
