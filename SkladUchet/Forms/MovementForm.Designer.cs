using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SkladUchet.Forms
{
    partial class MovementForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTmc;
        private System.Windows.Forms.ComboBox cbTmc;
        private System.Windows.Forms.Label lblSklad;
        private System.Windows.Forms.ComboBox cbSklad;
        private System.Windows.Forms.Label lblKlad;
        private System.Windows.Forms.ComboBox cbKlad;
        private System.Windows.Forms.Label lblOper;
        private System.Windows.Forms.ComboBox cbOper;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.TextBox txtQty;
        private SkladUchet.Forms.RoundedButton btnAddMovement;

        private System.Windows.Forms.Panel filterPanel;
        private System.Windows.Forms.Label lblFilterTitle;

        private System.Windows.Forms.Label lblFilterFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblFilterTo;
        private System.Windows.Forms.DateTimePicker dtpTo;

        private System.Windows.Forms.Label lblFilterTmcTitle;
        private System.Windows.Forms.ComboBox cbFilterTmc;

        private System.Windows.Forms.Label lblFilterSkladTitle;
        private System.Windows.Forms.ComboBox cbFilterSklad;

        private System.Windows.Forms.Label lblFilterKladTitle;
        private System.Windows.Forms.ComboBox cbFilterKlad;

        private System.Windows.Forms.Label lblFilterOperTitle;
        private System.Windows.Forms.ComboBox cbFilterOper;

        private SkladUchet.Forms.RoundedButton btnFilter;
        private SkladUchet.Forms.RoundedButton btnResetFilter;
        private SkladUchet.Forms.RoundedButton btnDelete;
        private SkladUchet.Forms.RoundedButton btnRefresh;
        private SkladUchet.Forms.RoundedButton btnExportCsv;

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label lblCount;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.topPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTmc = new System.Windows.Forms.Label();
            this.cbTmc = new System.Windows.Forms.ComboBox();
            this.lblSklad = new System.Windows.Forms.Label();
            this.cbSklad = new System.Windows.Forms.ComboBox();
            this.lblKlad = new System.Windows.Forms.Label();
            this.cbKlad = new System.Windows.Forms.ComboBox();
            this.lblOper = new System.Windows.Forms.Label();
            this.cbOper = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblQty = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.btnAddMovement = new SkladUchet.Forms.RoundedButton();

            this.filterPanel = new System.Windows.Forms.Panel();
            this.lblFilterTitle = new System.Windows.Forms.Label();
            this.lblFilterFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFilterTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblFilterTmcTitle = new System.Windows.Forms.Label();
            this.cbFilterTmc = new System.Windows.Forms.ComboBox();
            this.lblFilterSkladTitle = new System.Windows.Forms.Label();
            this.cbFilterSklad = new System.Windows.Forms.ComboBox();
            this.lblFilterKladTitle = new System.Windows.Forms.Label();
            this.cbFilterKlad = new System.Windows.Forms.ComboBox();
            this.lblFilterOperTitle = new System.Windows.Forms.Label();
            this.cbFilterOper = new System.Windows.Forms.ComboBox();
            this.btnFilter = new SkladUchet.Forms.RoundedButton();
            this.btnResetFilter = new SkladUchet.Forms.RoundedButton();
            this.btnDelete = new SkladUchet.Forms.RoundedButton();
            this.btnRefresh = new SkladUchet.Forms.RoundedButton();
            this.btnExportCsv = new SkladUchet.Forms.RoundedButton();

            this.dgv = new System.Windows.Forms.DataGridView();
            this.lblCount = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.topPanel.SuspendLayout();
            this.filterPanel.SuspendLayout();
            this.SuspendLayout();

            // --- ВЕРХНЯЯ ПАНЕЛЬ (ДОБАВЛЕНИЕ) ---
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(94, 43, 52);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Height = 140;
            this.topPanel.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.topPanel.Controls.Add(this.lblTitle);
            this.topPanel.Controls.Add(this.lblTmc);
            this.topPanel.Controls.Add(this.cbTmc);
            this.topPanel.Controls.Add(this.lblSklad);
            this.topPanel.Controls.Add(this.cbSklad);
            this.topPanel.Controls.Add(this.lblKlad);
            this.topPanel.Controls.Add(this.cbKlad);
            this.topPanel.Controls.Add(this.lblOper);
            this.topPanel.Controls.Add(this.cbOper);
            this.topPanel.Controls.Add(this.lblDate);
            this.topPanel.Controls.Add(this.dtpDate);
            this.topPanel.Controls.Add(this.lblQty);
            this.topPanel.Controls.Add(this.txtQty);
            this.topPanel.Controls.Add(this.btnAddMovement);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Text = "Регистрация движения";

            this.lblTmc.AutoSize = true; this.lblTmc.ForeColor = Color.White; this.lblTmc.Location = new Point(15, 55); this.lblTmc.Text = "ТМЦ:";
            this.cbTmc.DropDownStyle = ComboBoxStyle.DropDownList; this.cbTmc.Location = new Point(50, 52); this.cbTmc.Size = new Size(180, 25);
            this.lblSklad.AutoSize = true; this.lblSklad.ForeColor = Color.White; this.lblSklad.Location = new Point(240, 55); this.lblSklad.Text = "Склад:";
            this.cbSklad.DropDownStyle = ComboBoxStyle.DropDownList; this.cbSklad.Location = new Point(290, 52); this.cbSklad.Size = new Size(120, 25);
            this.lblKlad.AutoSize = true; this.lblKlad.ForeColor = Color.White; this.lblKlad.Location = new Point(420, 55); this.lblKlad.Text = "Кладовщик:";
            this.cbKlad.DropDownStyle = ComboBoxStyle.DropDownList; this.cbKlad.Location = new Point(500, 52); this.cbKlad.Size = new Size(160, 25);
            this.lblOper.AutoSize = true; this.lblOper.ForeColor = Color.White; this.lblOper.Location = new Point(670, 55); this.lblOper.Text = "Операция:";
            this.cbOper.DropDownStyle = ComboBoxStyle.DropDownList; this.cbOper.Location = new Point(740, 52); this.cbOper.Size = new Size(100, 25);
            this.lblDate.AutoSize = true; this.lblDate.ForeColor = Color.White; this.lblDate.Location = new Point(15, 95); this.lblDate.Text = "Дата:";
            this.dtpDate.Format = DateTimePickerFormat.Short; this.dtpDate.Location = new Point(50, 92); this.dtpDate.Size = new Size(100, 25);
            this.lblQty.AutoSize = true; this.lblQty.ForeColor = Color.White; this.lblQty.Location = new Point(170, 95); this.lblQty.Text = "Кол-во:";
            this.txtQty.Location = new Point(225, 92); this.txtQty.Size = new Size(80, 25); this.txtQty.Text = "1";
            this.txtQty.KeyPress += new KeyPressEventHandler(this.txtQty_KeyPress);

            this.btnAddMovement.BackColor = System.Drawing.Color.FromArgb(243, 236, 236);
            this.btnAddMovement.FlatAppearance.BorderSize = 0;
            this.btnAddMovement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddMovement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddMovement.ForeColor = System.Drawing.Color.FromArgb(58, 45, 46);
            this.btnAddMovement.Location = new Point(320, 90);
            this.btnAddMovement.Size = new System.Drawing.Size(120, 27);
            this.btnAddMovement.Text = "Добавить запись";
            this.btnAddMovement.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddMovement.Click += new System.EventHandler(this.btnAddMovement_Click);

            // --- ПАНЕЛЬ ФИЛЬТРОВ ---
            this.filterPanel.BackColor = System.Drawing.Color.FromArgb(243, 236, 236);
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterPanel.Height = 140; // Увеличили высоту для кнопок
            this.filterPanel.Padding = new System.Windows.Forms.Padding(10);
            this.filterPanel.Controls.Add(this.lblFilterTitle);
            this.filterPanel.Controls.Add(this.lblFilterFrom);
            this.filterPanel.Controls.Add(this.dtpFrom);
            this.filterPanel.Controls.Add(this.lblFilterTo);
            this.filterPanel.Controls.Add(this.dtpTo);
            this.filterPanel.Controls.Add(this.lblFilterTmcTitle);
            this.filterPanel.Controls.Add(this.cbFilterTmc);
            this.filterPanel.Controls.Add(this.lblFilterSkladTitle);
            this.filterPanel.Controls.Add(this.cbFilterSklad);
            this.filterPanel.Controls.Add(this.lblFilterKladTitle);
            this.filterPanel.Controls.Add(this.cbFilterKlad);
            this.filterPanel.Controls.Add(this.lblFilterOperTitle);
            this.filterPanel.Controls.Add(this.cbFilterOper);
            this.filterPanel.Controls.Add(this.btnFilter);
            this.filterPanel.Controls.Add(this.btnResetFilter);
            this.filterPanel.Controls.Add(this.btnDelete);
            this.filterPanel.Controls.Add(this.btnRefresh);
            this.filterPanel.Controls.Add(this.btnExportCsv);

            this.lblFilterTitle.AutoSize = true; this.lblFilterTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold); this.lblFilterTitle.Location = new Point(15, 10); this.lblFilterTitle.Text = "Фильтрация данных:";

            this.lblFilterFrom.AutoSize = true; this.lblFilterFrom.Location = new Point(15, 40); this.lblFilterFrom.Text = "Период с:";
            this.dtpFrom.Format = DateTimePickerFormat.Short; this.dtpFrom.Location = new Point(75, 37); this.dtpFrom.Size = new Size(100, 25);
            this.lblFilterTo.AutoSize = true; this.lblFilterTo.Location = new Point(185, 40); this.lblFilterTo.Text = "по:";
            this.dtpTo.Format = DateTimePickerFormat.Short; this.dtpTo.Location = new Point(210, 37); this.dtpTo.Size = new Size(100, 25);

            // ПОДПИСИ ДЛЯ ФИЛЬТРОВ
            this.lblFilterTmcTitle.AutoSize = true; this.lblFilterTmcTitle.Location = new Point(330, 40); this.lblFilterTmcTitle.Text = "ТМЦ:";
            this.cbFilterTmc.DropDownStyle = ComboBoxStyle.DropDownList; this.cbFilterTmc.Location = new Point(330, 60); this.cbFilterTmc.Size = new Size(150, 25);

            this.lblFilterSkladTitle.AutoSize = true; this.lblFilterSkladTitle.Location = new Point(490, 40); this.lblFilterSkladTitle.Text = "Склад:";
            this.cbFilterSklad.DropDownStyle = ComboBoxStyle.DropDownList; this.cbFilterSklad.Location = new Point(490, 60); this.cbFilterSklad.Size = new Size(120, 25);

            this.lblFilterKladTitle.AutoSize = true; this.lblFilterKladTitle.Location = new Point(620, 40); this.lblFilterKladTitle.Text = "Кладовщик:";
            this.cbFilterKlad.DropDownStyle = ComboBoxStyle.DropDownList; this.cbFilterKlad.Location = new Point(620, 60); this.cbFilterKlad.Size = new Size(140, 25);

            this.lblFilterOperTitle.AutoSize = true; this.lblFilterOperTitle.Location = new Point(770, 40); this.lblFilterOperTitle.Text = "Операция:";
            this.cbFilterOper.DropDownStyle = ComboBoxStyle.DropDownList; this.cbFilterOper.Location = new Point(770, 60); this.cbFilterOper.Size = new Size(100, 25);

            // Кнопки (сдвинули вниз)
            this.btnFilter.BackColor = Color.FromArgb(243, 236, 236); this.btnFilter.FlatStyle = FlatStyle.Flat; this.btnFilter.FlatAppearance.BorderSize = 0;
            this.btnFilter.Location = new Point(15, 100); this.btnFilter.Size = new Size(100, 27); this.btnFilter.Text = "Применить";
            this.btnFilter.Cursor = Cursors.Hand; this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);

            this.btnResetFilter.BackColor = Color.FromArgb(243, 236, 236); this.btnResetFilter.FlatStyle = FlatStyle.Flat; this.btnResetFilter.FlatAppearance.BorderSize = 0;
            this.btnResetFilter.Location = new Point(125, 100); this.btnResetFilter.Size = new Size(120, 27); this.btnResetFilter.Text = "Сбросить фильтр";
            this.btnResetFilter.Cursor = Cursors.Hand; this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);

            this.btnDelete.BackColor = Color.FromArgb(243, 236, 236); this.btnDelete.FlatStyle = FlatStyle.Flat; this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Location = new Point(720, 100); this.btnDelete.Size = new Size(120, 27); this.btnDelete.Text = "Удалить запись";
            this.btnDelete.Cursor = Cursors.Hand; this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnRefresh.BackColor = Color.FromArgb(243, 236, 236); this.btnRefresh.FlatStyle = FlatStyle.Flat; this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Location = new Point(850, 100); this.btnRefresh.Size = new Size(100, 27); this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Cursor = Cursors.Hand; this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnExportCsv.BackColor = Color.FromArgb(243, 236, 236); this.btnExportCsv.FlatStyle = FlatStyle.Flat; this.btnExportCsv.FlatAppearance.BorderSize = 0;
            this.btnExportCsv.Location = new Point(255, 100); this.btnExportCsv.Size = new Size(110, 27); this.btnExportCsv.Text = "В CSV";
            this.btnExportCsv.Cursor = Cursors.Hand; this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);

            // --- ТАБЛИЦА ---
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.FromArgb(250, 246, 246);
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv.ColumnHeadersHeight = 40;
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(94, 43, 52);
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgv.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgv.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.RowTemplate.Height = 35;
            this.dgv.Location = new System.Drawing.Point(15, 290); // Сдвинули таблицу ниже
            this.dgv.Size = new System.Drawing.Size(965, 220);

            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblCount.ForeColor = System.Drawing.Color.DimGray;
            this.lblCount.Location = new System.Drawing.Point(880, 525);

            this.ClientSize = new System.Drawing.Size(995, 555);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.filterPanel);
            this.Controls.Add(this.topPanel);
            this.Name = "MovementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Движение ТМЦ";

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.filterPanel.ResumeLayout(false);
            this.filterPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}