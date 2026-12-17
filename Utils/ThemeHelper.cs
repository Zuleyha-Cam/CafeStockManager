namespace CafeStockManager.Utils;

/// <summary>
/// Centralized Rich Pastel color palette, typography, and WinForms styling helpers.
/// </summary>
public static class ThemeHelper
{
    // Rich Pastel Palette
    public static readonly Color EspressoDark = Color.FromArgb(239, 230, 218);       // #EFE6DA - Warm Latte Cream (Sidebar)
    public static readonly Color EspressoDeep = Color.FromArgb(232, 220, 205);       // #E8DCCD - Deeper Latte surface
    public static readonly Color EspressoMedium = Color.FromArgb(228, 216, 200);     // #E4D8C8 - Sidebar hover
    public static readonly Color SidebarActiveBack = Color.FromArgb(99, 151, 120);   // #639778 - Vibrant Sage Green active nav
    public static readonly Color SidebarActiveBorder = Color.FromArgb(80, 128, 99);  // #508063 - Active pill border
    public static readonly Color SidebarActiveAccent = Color.FromArgb(248, 243, 236);// #F8F3EC - Warm cream left accent indicator
    public static readonly Color SidebarText = Color.FromArgb(46, 37, 32);           // #2E2520 - Rich Cocoa-Espresso sidebar text
    public static readonly Color ChampagneGold = Color.FromArgb(216, 153, 108);      // #D8996C - Warm Apricot-Caramel accent
    public static readonly Color ChampagneGoldHover = Color.FromArgb(196, 132, 88);  // #C48458 - Warm Apricot-Caramel hover
    public static readonly Color DustyRose = Color.FromArgb(214, 139, 132);          // #D68B84 - Dusty Rose secondary accent
    public static readonly Color DustyRoseHover = Color.FromArgb(194, 118, 111);     // #C2766F - Dusty Rose hover
    public static readonly Color RoastAccent = Color.FromArgb(92, 145, 114);         // #5C9172 - Rich Pastel Sage (Primary CTA)
    public static readonly Color RoastAccentHover = Color.FromArgb(74, 124, 95);     // #4A7C5F - Rich Pastel Sage hover
    public static readonly Color CaramelHighlight = ChampagneGold;                   // #D8996C - Warm Apricot-Caramel alias
    public static readonly Color CreamBackground = Color.FromArgb(235, 242, 236);    // #EBF2EC - Warm Pastel Sage-Cream canvas
    public static readonly Color CardSurface = Color.White;                          // #FFFFFF - Crisp White cards
    public static readonly Color CardBorder = Color.FromArgb(214, 199, 184);         // #D6C7B8 - Subtle warm card border
    public static readonly Color SoftParchment = Color.FromArgb(239, 230, 218);      // #EFE6DA - Warm Latte secondary button
    public static readonly Color SoftParchmentHover = Color.FromArgb(228, 216, 200); // #E4D8C8 - Warm Latte hover
    public static readonly Color SubtleBorder = CardBorder;                          // #DECBB6 - Warm Sand-Champagne border
    public static readonly Color GridHeaderBack = Color.FromArgb(230, 217, 200);     // #E6D9C8 - Rich Warm Sand grid header
    public static readonly Color GridLineColor = Color.FromArgb(229, 217, 202);      // #E5D9CA - Crisp warm grid divider
    public static readonly Color TextPrimary = Color.FromArgb(46, 37, 32);           // #2E2520 - Deep Espresso text
    public static readonly Color TextSecondary = Color.FromArgb(104, 91, 83);        // #685B53 - Warm Mocha-Taupe muted text
    public static readonly Color TextOnDark = SidebarText;                           // #2E2520 - Cocoa-Espresso on warm sand/latte

    // Semantic, Grid & Chart Colors
    public static readonly Color SuccessGreen = Color.FromArgb(92, 145, 114);        // #5C9172 - Rich Pastel Sage
    public static readonly Color SuccessText = Color.FromArgb(74, 124, 95);          // #4A7C5F - Crisp Sage text
    public static readonly Color WarningAmber = Color.FromArgb(184, 118, 72);        // #B87648 - Warm Apricot-Bronze text
    public static readonly Color DangerRed = Color.FromArgb(201, 106, 98);           // #C96A62 - Vibrant Coral-Rose
    public static readonly Color DangerRedHover = Color.FromArgb(179, 86, 78);       // #B3564E - Coral-Rose hover
    public static readonly Color InfoBlue = Color.FromArgb(109, 158, 168);           // #6D9EA8 - Sky-Teal Pastel
    public static readonly Color LowStockRowBack = Color.FromArgb(247, 220, 216);    // #F7DCD8 - Soft Rose Tint
    public static readonly Color LowStockAlertText = Color.FromArgb(168, 74, 67);    // #A84A43 - Crisp Coral-Rose bold text
    public static readonly Color LowStockSelectionBack = Color.FromArgb(240, 198, 192);
    public static readonly Color AlternatingRowTint = Color.FromArgb(251, 247, 242); // #FBF7F2 - Crisp warm alternating tint
    public static readonly Color RowSelectionBack = Color.FromArgb(239, 229, 216);   // #EFE5D8 - Warm latte selection
    public static readonly Color InputFocusBack = Color.FromArgb(255, 252, 247);     // Subtle warm cream focus tint

    // Category Chart Rich Pastel Tones
    public static readonly Color ChartDustyRose = DustyRose;                         // #D68B84 - Rose-Coral
    public static readonly Color ChartWarmChampagne = ChampagneGold;                 // #D8996C - Apricot Gold
    public static readonly Color ChartPeriwinkle = Color.FromArgb(168, 137, 168);    // #A889A8 - Soft Berry-Mauve
    public static readonly Color ChartPeachSand = InfoBlue;                          // #6D9EA8 - Sky-Teal Pastel

    // Typography
    public static readonly Font TitleFont = new("Segoe UI", 16F, FontStyle.Bold);
    public static readonly Font SubtitleFont = new("Segoe UI Semibold", 11F, FontStyle.Regular);
    public static readonly Font BodyFont = new("Segoe UI", 9.5F, FontStyle.Regular);
    public static readonly Font BodyBoldFont = new("Segoe UI", 9.5F, FontStyle.Bold);
    public static readonly Font InputFont = new("Segoe UI", 10F, FontStyle.Regular);
    public static readonly Font CaptionFont = new("Segoe UI", 8.5F, FontStyle.Regular);
    public static readonly Font NavButtonFont = new("Segoe UI Semibold", 10F, FontStyle.Regular);
    public static readonly Font NavButtonActiveFont = new("Segoe UI", 10F, FontStyle.Bold);

    private const string CardBorderHookTag = "LuxuryCardBorder";

    /// <summary>
    /// Applies Rich Pastel Sage rounded styling to primary action buttons (Save, Add, Login, Export).
    /// </summary>
    public static void StylePrimaryButton(Button button, int cornerRadius = 12)
    {
        button.Font = BodyBoldFont;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;

        if (button is RoundedButton rb)
        {
            rb.CornerRadius = cornerRadius;
            rb.FillColor = RoastAccent;
            rb.HoverColor = RoastAccentHover;
            rb.PressedColor = Color.FromArgb(62, 106, 80);
            rb.BorderColor = RoastAccentHover;
            rb.ShowShadow = true;
            rb.ShowActiveAccentBar = false;
            return;
        }

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = RoastAccentHover;
        button.FlatAppearance.MouseOverBackColor = RoastAccentHover;
        button.BackColor = RoastAccent;
    }

    /// <summary>
    /// Applies Warm Apricot-Caramel rounded styling to accent action buttons (Edit, Quick Shortcuts, Generate).
    /// </summary>
    public static void StyleAccentButton(Button button, int cornerRadius = 12)
    {
        button.Font = BodyBoldFont;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;

        if (button is RoundedButton rb)
        {
            rb.CornerRadius = cornerRadius;
            rb.FillColor = ChampagneGold;
            rb.HoverColor = ChampagneGoldHover;
            rb.PressedColor = Color.FromArgb(178, 115, 73);
            rb.BorderColor = ChampagneGoldHover;
            rb.ShowShadow = true;
            rb.ShowActiveAccentBar = false;
            return;
        }

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = ChampagneGoldHover;
        button.FlatAppearance.MouseOverBackColor = ChampagneGoldHover;
        button.BackColor = ChampagneGold;
    }

    /// <summary>
    /// Applies Dusty Rose rounded styling to refresh / secondary highlight buttons.
    /// </summary>
    public static void StyleRefreshButton(Button button, int cornerRadius = 12)
    {
        button.Font = BodyBoldFont;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;

        if (button is RoundedButton rb)
        {
            rb.CornerRadius = cornerRadius;
            rb.FillColor = DustyRose;
            rb.HoverColor = DustyRoseHover;
            rb.PressedColor = Color.FromArgb(175, 102, 95);
            rb.BorderColor = DustyRoseHover;
            rb.ShowShadow = true;
            rb.ShowActiveAccentBar = false;
            return;
        }

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = DustyRoseHover;
        button.FlatAppearance.MouseOverBackColor = DustyRoseHover;
        button.BackColor = DustyRose;
    }

    /// <summary>
    /// Applies Warm Latte rounded styling to neutral secondary buttons (Clear, Cancel, Logout).
    /// </summary>
    public static void StyleSecondaryButton(Button button, int cornerRadius = 12)
    {
        button.Font = BodyBoldFont;
        button.ForeColor = TextPrimary;
        button.Cursor = Cursors.Hand;

        if (button is RoundedButton rb)
        {
            rb.CornerRadius = cornerRadius;
            rb.FillColor = SoftParchment;
            rb.HoverColor = SoftParchmentHover;
            rb.PressedColor = Color.FromArgb(214, 200, 182);
            rb.BorderColor = CardBorder;
            rb.ShowShadow = true;
            rb.ShowActiveAccentBar = false;
            return;
        }

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = CardBorder;
        button.FlatAppearance.MouseOverBackColor = SoftParchmentHover;
        button.BackColor = SoftParchment;
    }

    /// <summary>
    /// Applies Vibrant Coral-Rose rounded styling to destructive delete buttons.
    /// </summary>
    public static void StyleDangerButton(Button button, int cornerRadius = 12)
    {
        button.Font = BodyBoldFont;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;

        if (button is RoundedButton rb)
        {
            rb.CornerRadius = cornerRadius;
            rb.FillColor = DangerRed;
            rb.HoverColor = DangerRedHover;
            rb.PressedColor = Color.FromArgb(157, 72, 65);
            rb.BorderColor = DangerRedHover;
            rb.ShowShadow = true;
            rb.ShowActiveAccentBar = false;
            return;
        }

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = DangerRedHover;
        button.FlatAppearance.MouseOverBackColor = DangerRedHover;
        button.BackColor = DangerRed;
    }

    /// <summary>
    /// Styles a sidebar navigation button with Warm Latte Cream base, vibrant Sage Green active pill,
    /// and a crisp contrasting cream left indicator bar.
    /// </summary>
    public static void StyleSidebarButton(Button button, bool isActive)
    {
        button.Font = isActive ? NavButtonActiveFont : NavButtonFont;
        button.ForeColor = isActive ? Color.White : SidebarText;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(20, 0, 12, 0);
        button.Cursor = Cursors.Hand;

        if (button is RoundedButton rb)
        {
            rb.CornerRadius = 14;
            rb.FillColor = isActive ? SidebarActiveBack : EspressoDark;
            rb.HoverColor = isActive ? Color.FromArgb(88, 138, 108) : EspressoMedium;
            rb.PressedColor = isActive ? SidebarActiveBorder : Color.FromArgb(216, 202, 185);
            rb.BorderColor = isActive ? SidebarActiveBorder : EspressoDark;
            rb.ShowShadow = false;
            rb.VerticalInset = 2;
            rb.ShowActiveAccentBar = true;
            rb.IsActiveNav = isActive;
            rb.ActiveAccentBarColor = SidebarActiveAccent;
            return;
        }

        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = isActive ? SidebarActiveBack : EspressoMedium;
        button.BackColor = isActive ? SidebarActiveBack : EspressoDark;
    }

    /// <summary>
    /// Applies Crisp White card surface styling with rounded corners and Warm Sand-Champagne border.
    /// </summary>
    public static void StyleCardPanel(Panel panel, int cornerRadius = 14)
    {
        if (panel is RoundedPanel rp)
        {
            rp.CornerRadius = cornerRadius;
            rp.CardBackColor = CardSurface;
            rp.BorderColor = CardBorder;
            rp.ShowShadow = true;
            return;
        }

        panel.BackColor = CardSurface;
        panel.BorderStyle = BorderStyle.None;

        if (panel.Tag as string == CardBorderHookTag)
        {
            panel.Invalidate();
            return;
        }

        panel.Tag = CardBorderHookTag;
        panel.Paint += (_, e) =>
        {
            using var pen = new Pen(CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        };
        panel.Resize += (_, _) => panel.Invalidate();
    }

    /// <summary>
    /// Adds generous sizing, clean framing, and subtle active focus feedback to text, numeric, and combo inputs.
    /// </summary>
    public static void ApplyInputFocusFeedback(Control container)
    {
        foreach (Control child in container.Controls)
        {
            if (child is TextBox tb && !tb.ReadOnly)
            {
                tb.BackColor = CardSurface;
                tb.ForeColor = TextPrimary;
                tb.Font = InputFont;
                tb.Enter += (_, _) => tb.BackColor = InputFocusBack;
                tb.Leave += (_, _) => tb.BackColor = CardSurface;
            }
            else if (child is NumericUpDown nud)
            {
                nud.BackColor = CardSurface;
                nud.ForeColor = TextPrimary;
                nud.Font = InputFont;
                nud.Enter += (_, _) => nud.BackColor = InputFocusBack;
                nud.Leave += (_, _) => nud.BackColor = CardSurface;
            }
            else if (child is ComboBox cmb)
            {
                cmb.BackColor = CardSurface;
                cmb.ForeColor = TextPrimary;
                cmb.Font = InputFont;
            }

            if (child.HasChildren)
            {
                ApplyInputFocusFeedback(child);
            }
        }
    }

    /// <summary>
    /// Applies Rich Pastel styling to read-only data grids with Rich Warm Sand headers and crisp contrast.
    /// </summary>
    public static void StyleDataGridView(DataGridView grid)
    {
        grid.BackgroundColor = CardSurface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = GridLineColor;

        grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBack;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
        grid.ColumnHeadersDefaultCellStyle.Font = BodyBoldFont;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.ColumnHeadersHeight = 38;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        grid.DefaultCellStyle.BackColor = CardSurface;
        grid.DefaultCellStyle.ForeColor = TextPrimary;
        grid.DefaultCellStyle.Font = BodyFont;
        grid.DefaultCellStyle.SelectionBackColor = RowSelectionBack;
        grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
        grid.DefaultCellStyle.Padding = new Padding(10, 6, 10, 6);

        grid.AlternatingRowsDefaultCellStyle.BackColor = AlternatingRowTint;
        grid.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = RowSelectionBack;
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextPrimary;

        grid.RowTemplate.Height = 34;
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
