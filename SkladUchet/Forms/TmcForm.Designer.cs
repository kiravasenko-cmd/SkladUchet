using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SkladUchet.Forms
{
    partial class TmcForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cbFilterField;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Label lblFilterTo;
        private System.Windows.Forms.TextBox txtFilterValueTo;
        private SkladUchet.Forms.RoundedButton btnResetFilter;
        private SkladUchet.Forms.RoundedButton btnAdd;
        private SkladUchet.Forms.RoundedButton btnDelete;
        private SkladUchet.Forms.RoundedButton btnRefresh;
        private SkladUchet.Forms.RoundedButton btnSortInfo;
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
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cbFilterField = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.lblFilterTo = new System.Windows.Forms.Label();
            this.txtFilterValueTo = new System.Windows.Forms.TextBox();
            this.btnResetFilter = new SkladUchet.Forms.RoundedButton();
            this.btnAdd = new SkladUchet.Forms.RoundedButton();
            this.btnDelete = new SkladUchet.Forms.RoundedButton();
            this.btnRefresh = new SkladUchet.Forms.RoundedButton();
            this.btnSortInfo = new SkladUchet.Forms.RoundedButton();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.lblCount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.topPanel.SuspendLayout();
            this.SuspendLayout();

            // topPanel
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(149, 125, 173);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Height = 140;
            this.topPanel.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.topPanel.Controls.Add(this.lblTitle);
            this.topPanel.Controls.Add(this.lblSearch);
            this.topPanel.Controls.Add(this.txtSearch);
            this.topPanel.Controls.Add(this.lblFilter);
            this.topPanel.Controls.Add(this.cbFilterField);
            this.topPanel.Controls.Add(this.txtFilterValue);
            this.topPanel.Controls.Add(this.lblFilterTo);
            this.topPanel.Controls.Add(this.txtFilterValueTo);
            this.topPanel.Controls.Add(this.btnResetFilter);
            this.topPanel.Controls.Add(this.btnAdd);
            this.topPanel.Controls.Add(this.btnDelete);
            this.topPanel.Controls.Add(this.btnRefresh);
            this.topPanel.Controls.Add(this.btnSortInfo);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Text = "Справочник ТМЦ";

            // lblSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSearch.ForeColor = System.Drawing.Color.White;
            this.lblSearch.Location = new System.Drawing.Point(15, 62);
            this.lblSearch.Text = "Поиск:";

            // txtSearch
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(75, 59);
            this.txtSearch.Size = new System.Drawing.Size(200, 25);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            // lblFilter
            this.lblFilter.AutoSize = true;
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFilter.ForeColor = System.Drawing.Color.White;
            this.lblFilter.Location = new System.Drawing.Point(290, 62);
            this.lblFilter.Text = "Фильтр:";

            // cbFilterField
            this.cbFilterField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFilterField.Location = new System.Drawing.Point(350, 59);
            this.cbFilterField.Size = new System.Drawing.Size(150, 25);
            this.cbFilterField.SelectedIndexChanged += new System.EventHandler(this.cbFilterField_SelectedIndexChanged);

            // txtFilterValue
            this.txtFilterValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFilterValue.Location = new System.Drawing.Point(510, 59);
            this.txtFilterValue.Size = new System.Drawing.Size(100, 25);
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);

            // lblFilterTo
            this.lblFilterTo.AutoSize = true;
            this.lblFilterTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFilterTo.ForeColor = System.Drawing.Color.White;
            this.lblFilterTo.Location = new System.Drawing.Point(615, 62);
            this.lblFilterTo.Text = "до:";
            this.lblFilterTo.Visible = false;

            // txtFilterValueTo
            this.txtFilterValueTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFilterValueTo.Location = new System.Drawing.Point(645, 59);
            this.txtFilterValueTo.Size = new System.Drawing.Size(100, 25);
            this.txtFilterValueTo.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValueTo.Visible = false;

            // btnResetFilter
            this.btnResetFilter.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.btnResetFilter.FlatAppearance.BorderSize = 0;
            this.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnResetFilter.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.btnResetFilter.Location = new System.Drawing.Point(760, 58);
            this.btnResetFilter.Size = new System.Drawing.Size(100, 27);
            this.btnResetFilter.Text = "Сбросить";
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);

            // btnAdd
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.btnAdd.Location = new System.Drawing.Point(15, 95);
            this.btnAdd.Size = new System.Drawing.Size(120, 27);
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnDelete
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.btnDelete.Location = new System.Drawing.Point(145, 95);
            this.btnDelete.Size = new System.Drawing.Size(120, 27);
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.btnRefresh.Location = new System.Drawing.Point(275, 95);
            this.btnRefresh.Size = new System.Drawing.Size(120, 27);
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // btnSortInfo
            this.btnSortInfo.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.btnSortInfo.FlatAppearance.BorderSize = 0;
            this.btnSortInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSortInfo.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.btnSortInfo.Location = new System.Drawing.Point(405, 95);
            this.btnSortInfo.Size = new System.Drawing.Size(120, 27);
            this.btnSortInfo.Text = "Сортировка";
            this.btnSortInfo.UseVisualStyleBackColor = false;
            this.btnSortInfo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSortInfo.Click += new System.EventHandler(this.btnSortInfo_Click);

            // dgv
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv.ColumnHeadersHeight = 40;
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(149, 125, 173);
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgv.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgv.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.RowTemplate.Height = 35;
            this.dgv.Location = new System.Drawing.Point(15, 155);
            this.dgv.Size = new System.Drawing.Size(965, 360);

            // lblCount
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblCount.ForeColor = System.Drawing.Color.DimGray;
            this.lblCount.Location = new System.Drawing.Point(880, 525);

            // TmcForm
            this.ClientSize = new System.Drawing.Size(995, 555);
            this.Controls.Add(this.topPanel);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.lblCount);
            this.Name = "TmcForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Справочник ТМЦ";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}