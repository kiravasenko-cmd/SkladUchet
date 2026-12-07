using System.Drawing;
using System.Windows.Forms;
using SkladUchet.Forms;

namespace SkladUchet.Ui
{
    /// <summary>
    /// Единая палитра и стили приложения «Складской учёт».
    /// Все формы используют Theme вместо разрозненных цветов из Designer.
    /// </summary>
    public static class Theme
    {
        // --- Палитра ---
        public static readonly Color Primary = Color.FromArgb(44, 62, 80);      // тёмно-сине-серый
        public static readonly Color PrimaryDark = Color.FromArgb(33, 47, 61);
        public static readonly Color Accent = Color.FromArgb(22, 160, 133);     // бирюзовый — основные действия
        public static readonly Color AccentDark = Color.FromArgb(18, 130, 109);
        public static readonly Color Blue = Color.FromArgb(41, 128, 185);
        public static readonly Color Orange = Color.FromArgb(230, 126, 34);
        public static readonly Color Danger = Color.FromArgb(192, 57, 43);
        public static readonly Color Success = Color.FromArgb(39, 174, 96);
        public static readonly Color Background = Color.FromArgb(236, 240, 241);
        public static readonly Color CardBackground = Color.White;
        public static readonly Color TextDark = Color.FromArgb(44, 62, 80);
        public static readonly Color TextMuted = Color.FromArgb(127, 140, 141);
        public static readonly Color GridHeader = Color.FromArgb(44, 62, 80);
        public static readonly Color GridAltRow = Color.FromArgb(242, 246, 248);
        public static readonly Color GridSelection = Color.FromArgb(41, 128, 185);

        public static readonly Font TitleFont = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font SubtitleFont = new Font("Segoe UI", 10F);
        public static readonly Font BodyFont = new Font("Segoe UI", 10F);
        public static readonly Font BodyBold = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font CardValueFont = new Font("Segoe UI", 18F, FontStyle.Bold);
        public static readonly Font CardTitleFont = new Font("Segoe UI", 9F, FontStyle.Bold);

        /// <summary>Цвет для операции: Приход — зелёный, Расход — красный.</summary>
        public static Color ForOperation(string operation)
        {
            if (operation == "Приход") return Success;
            if (operation == "Расход") return Danger;
            return TextDark;
        }

        /// <summary>Оформление шапки формы (тёмная панель + заголовок).</summary>
        public static void StyleHeaderPanel(Panel panel, Label title)
        {
            panel.BackColor = Primary;
            if (title != null)
            {
                title.Font = TitleFont;
                title.ForeColor = Color.White;
            }
        }

        /// <summary>Оформление кнопки под палитру приложения.</summary>
        public static void StyleButton(Button button, Color backColor)
        {
            button.UseVisualStyleBackColor = false;
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.Font = BodyBold;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            if (button is RoundedButton)
                ((RoundedButton)button).BorderRadius = 8;
        }

        public static RoundedButton PrimaryButton(string text)
        {
            var b = new RoundedButton();
            b.Text = text;
            b.Size = new Size(130, 32);
            StyleButton(b, Accent);
            return b;
        }

        public static RoundedButton SecondaryButton(string text)
        {
            var b = new RoundedButton();
            b.Text = text;
            b.Size = new Size(130, 32);
            StyleButton(b, Color.FromArgb(236, 240, 241));
            b.ForeColor = TextDark;
            return b;
        }

        public static RoundedButton DangerButton(string text)
        {
            var b = new RoundedButton();
            b.Text = text;
            b.Size = new Size(130, 32);
            StyleButton(b, Danger);
            return b;
        }

        /// <summary>Единое оформление DataGridView: шапка, чередование строк, выделение.</summary>
        public static void StyleGrid(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeader;
            dgv.DefaultCellStyle.Font = BodyFont;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.SelectionBackColor = GridSelection;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowTemplate.Height = 32;
            dgv.ReadOnly = true;
        }

        /// <summary>Карточка KPI для дашборда: заголовок + крупное значение.</summary>
        public static Panel CreateCard(string title, string value, Color accent)
        {
            var card = new Panel();
            card.BackColor = CardBackground;
            card.Size = new Size(165, 92);
            card.Margin = new Padding(6);
            card.BorderStyle = BorderStyle.FixedSingle;

            var bar = new Panel();
            bar.BackColor = accent;
            bar.Dock = DockStyle.Top;
            bar.Height = 5;
            card.Controls.Add(bar);

            var lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = CardTitleFont;
            lblTitle.ForeColor = TextMuted;
            lblTitle.AutoSize = false;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 30;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(lblTitle);

            var lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = CardValueFont;
            lblValue.ForeColor = TextDark;
            lblValue.AutoSize = false;
            lblValue.Dock = DockStyle.Fill;
            lblValue.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(lblValue);

            return card;
        }

        /// <summary>Обновить значение карточки (вторая Label внутри).</summary>
        public static void SetCardValue(Panel card, string value)
        {
            foreach (Control c in card.Controls)
            {
                var lbl = c as Label;
                if (lbl != null && lbl.Font == CardValueFont)
                {
                    lbl.Text = value;
                    return;
                }
            }
        }
    }
}
