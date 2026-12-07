using System.Drawing;
using System.Windows.Forms;
using SkladUchet.Forms;

namespace SkladUchet.Ui
{
    /// <summary>
    /// Единая палитра приложения «Складской учёт».
    /// Палитра построена на приглушённых красных тонах: глубокий винный,
    /// пыльно-розовый и терракотовый. Цвета не чистые и не яркие —
    /// фон и панели остаются мягкими, поэтому текст читается без усталости.
    /// </summary>
    public static class Theme
    {
        // --- Основные цвета ---
        /// <summary>Глубокий винный — шапки окон, заголовки таблиц.</summary>
        public static readonly Color Primary = Color.FromArgb(94, 43, 52);
        /// <summary>Ещё более тёмный винный — нижняя граница шапок.</summary>
        public static readonly Color PrimaryDark = Color.FromArgb(72, 32, 39);
        /// <summary>Пыльно-розовый — основные действия.</summary>
        public static readonly Color Accent = Color.FromArgb(155, 76, 84);
        /// <summary>Тёмный оттенок пыльно-розового — наведение и рамки.</summary>
        public static readonly Color AccentDark = Color.FromArgb(126, 60, 68);
        /// <summary>Слива — дополнительные карточки и акценты.</summary>
        public static readonly Color Plum = Color.FromArgb(108, 76, 106);
        /// <summary>Тёплая охра — предупреждения и третьи карточки.</summary>
        public static readonly Color Amber = Color.FromArgb(176, 128, 78);
        /// <summary>Мягкий шалфейный — приход, успешные действия.</summary>
        public static readonly Color Success = Color.FromArgb(74, 124, 96);
        /// <summary>Приглушённый кирпичный — расход, опасные действия.</summary>
        public static readonly Color Danger = Color.FromArgb(160, 68, 68);

        // --- Фоны и текст ---
        /// <summary>Тёплый светлый фон приложения.</summary>
        public static readonly Color Background = Color.FromArgb(247, 243, 242);
        /// <summary>Фон карточек и панелей.</summary>
        public static readonly Color CardBackground = Color.White;
        /// <summary>Фон вложенных панелей (фильтры, подсказки).</summary>
        public static readonly Color Surface = Color.FromArgb(243, 236, 236);
        /// <summary>Основной текст — тёплый тёмный.</summary>
        public static readonly Color TextDark = Color.FromArgb(58, 45, 46);
        /// <summary>Второстепенный текст.</summary>
        public static readonly Color TextMuted = Color.FromArgb(138, 116, 118);

        // --- Таблицы ---
        public static readonly Color GridHeader = Primary;
        public static readonly Color GridAltRow = Color.FromArgb(250, 244, 244);
        public static readonly Color GridSelection = Accent;

        public static readonly Font TitleFont = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font SubtitleFont = new Font("Segoe UI", 10F);
        public static readonly Font BodyFont = new Font("Segoe UI", 10F);
        public static readonly Font BodyBold = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font CardValueFont = new Font("Segoe UI", 18F, FontStyle.Bold);
        public static readonly Font CardTitleFont = new Font("Segoe UI", 9F, FontStyle.Bold);

        /// <summary>Цвет для операции: Приход — шалфейный, Расход — кирпичный.</summary>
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
            StyleButton(b, Surface);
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
