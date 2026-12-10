using System.Drawing;
using System.Windows.Forms;

namespace SkladUchet.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Label lblDateFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblDateTo;
        private System.Windows.Forms.DateTimePicker dtpTo;

        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.ComboBox cbReportType;
        private System.Windows.Forms.Label lblTmc;
        private System.Windows.Forms.ComboBox cbTmc;

        private SkladUchet.Forms.RoundedButton btnGenerate;
        private SkladUchet.Forms.RoundedButton btnPrint;
        private SkladUchet.Forms.RoundedButton btnExport;
        private SkladUchet.Forms.RoundedButton btnWord;
        private SkladUchet.Forms.RoundedButton btnCsv;

        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblSummary;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.topPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDateFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblDateTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblReportType = new System.Windows.Forms.Label();
            this.cbReportType = new System.Windows.Forms.ComboBox();
            this.lblTmc = new System.Windows.Forms.Label();
            this.cbTmc = new System.Windows.Forms.ComboBox();
            this.btnGenerate = new SkladUchet.Forms.RoundedButton();
            this.btnPrint = new SkladUchet.Forms.RoundedButton();
            this.btnExport = new SkladUchet.Forms.RoundedButton();
            this.btnWord = new SkladUchet.Forms.RoundedButton();
            this.btnCsv = new SkladUchet.Forms.RoundedButton();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.topPanel.SuspendLayout();
            this.SuspendLayout();

            // topPanel
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(94, 43, 52);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Height = 120;
            this.topPanel.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.topPanel.Controls.Add(this.lblTitle);
            this.topPanel.Controls.Add(this.lblDateFrom);
            this.topPanel.Controls.Add(this.dtpFrom);
            this.topPanel.Controls.Add(this.lblDateTo);
            this.topPanel.Controls.Add(this.dtpTo);
            this.topPanel.Controls.Add(this.lblReportType);
            this.topPanel.Controls.Add(this.cbReportType);
            this.topPanel.Controls.Add(this.lblTmc);
            this.topPanel.Controls.Add(this.cbTmc);
            this.topPanel.Controls.Add(this.btnGenerate);
            this.topPanel.Controls.Add(this.btnPrint);
            this.topPanel.Controls.Add(this.btnExport);
            this.topPanel.Controls.Add(this.btnWord);
            this.topPanel.Controls.Add(this.btnCsv);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Text = "Отчеты";

            // lblDateFrom
            this.lblDateFrom.AutoSize = true; this.lblDateFrom.ForeColor = Color.White; this.lblDateFrom.Location = new Point(15, 55); this.lblDateFrom.Text = "Период с:";
            this.dtpFrom.Format = DateTimePickerFormat.Short; this.dtpFrom.Location = new Point(75, 52); this.dtpFrom.Size = new Size(100, 25);

            // lblDateTo
            this.lblDateTo.AutoSize = true; this.lblDateTo.ForeColor = Color.White; this.lblDateTo.Location = new Point(185, 55); this.lblDateTo.Text = "по:";
            this.dtpTo.Format = DateTimePickerFormat.Short; this.dtpTo.Location = new Point(210, 52); this.dtpTo.Size = new Size(100, 25);

            // lblReportType
            this.lblReportType.AutoSize = true; this.lblReportType.ForeColor = Color.White; this.lblReportType.Location = new Point(330, 55); this.lblReportType.Text = "Тип отчета:";
            this.cbReportType.DropDownStyle = ComboBoxStyle.DropDownList; this.cbReportType.Location = new Point(410, 52); this.cbReportType.Size = new Size(300, 25);
            this.cbReportType.Items.AddRange(new object[] {
                "Отчет по приходу",
                "Отчет по расходу",
                "Оборотно-сальдовая ведомость (Движение)",
                "Остатки на дату по складам",
                "Отчет по кладовщикам",
                "Движения по выбранному ТМЦ"
            });
            this.cbReportType.SelectedIndex = 0;
            this.cbReportType.SelectedIndexChanged += new System.EventHandler(this.cbReportType_SelectedIndexChanged);

            // lblTmc и cbTmc — используются только в отчёте по выбранному ТМЦ
            this.lblTmc.AutoSize = true; this.lblTmc.ForeColor = Color.White; this.lblTmc.Location = new Point(730, 55); this.lblTmc.Text = "ТМЦ:";
            this.cbTmc.DropDownStyle = ComboBoxStyle.DropDownList; this.cbTmc.Location = new Point(765, 52); this.cbTmc.Size = new Size(200, 25);
            this.lblTmc.Visible = false; this.cbTmc.Visible = false;

            // btnGenerate
            this.btnGenerate.BackColor = Color.FromArgb(243, 236, 236); this.btnGenerate.FlatStyle = FlatStyle.Flat; this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.Location = new Point(15, 85); this.btnGenerate.Size = new Size(120, 27); this.btnGenerate.Text = "Сформировать";
            this.btnGenerate.ForeColor = Color.FromArgb(58, 45, 46);
            this.btnGenerate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnGenerate.Cursor = Cursors.Hand; this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            // btnPrint
            this.btnPrint.BackColor = Color.FromArgb(243, 236, 236); this.btnPrint.FlatStyle = FlatStyle.Flat; this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.Location = new Point(145, 85); this.btnPrint.Size = new Size(120, 27); this.btnPrint.Text = "Печать";
            this.btnPrint.ForeColor = Color.FromArgb(58, 45, 46);
            this.btnPrint.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnPrint.Cursor = Cursors.Hand; this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);

            // btnExport
            this.btnExport.BackColor = Color.FromArgb(243, 236, 236); this.btnExport.FlatStyle = FlatStyle.Flat; this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.Location = new Point(275, 85); this.btnExport.Size = new Size(120, 27); this.btnExport.Text = "В Excel";
            this.btnExport.ForeColor = Color.FromArgb(58, 45, 46);
            this.btnExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnExport.Cursor = Cursors.Hand; this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            // btnWord
            this.btnWord.BackColor = Color.FromArgb(243, 236, 236); this.btnWord.FlatStyle = FlatStyle.Flat; this.btnWord.FlatAppearance.BorderSize = 0;
            this.btnWord.Location = new Point(405, 85); this.btnWord.Size = new Size(120, 27); this.btnWord.Text = "В Word";
            this.btnWord.ForeColor = Color.FromArgb(58, 45, 46);
            this.btnWord.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnWord.Cursor = Cursors.Hand; this.btnWord.Click += new System.EventHandler(this.btnWord_Click);

            // btnCsv
            this.btnCsv.BackColor = Color.FromArgb(243, 236, 236); this.btnCsv.FlatStyle = FlatStyle.Flat; this.btnCsv.FlatAppearance.BorderSize = 0;
            this.btnCsv.Location = new Point(535, 85); this.btnCsv.Size = new Size(120, 27); this.btnCsv.Text = "В CSV";
            this.btnCsv.ForeColor = Color.FromArgb(58, 45, 46);
            this.btnCsv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnCsv.Cursor = Cursors.Hand; this.btnCsv.Click += new System.EventHandler(this.btnCsv_Click);

            // dgvReport
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReport.ColumnHeadersHeight = 40;
            this.dgvReport.EnableHeadersVisualStyles = false;
            this.dgvReport.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(94, 43, 52);
            this.dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvReport.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvReport.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.RowTemplate.Height = 35;
            this.dgvReport.Location = new System.Drawing.Point(15, 135);
            this.dgvReport.Size = new System.Drawing.Size(965, 380);

            // lblSummary
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(58, 45, 46);
            this.lblSummary.Location = new System.Drawing.Point(15, 525);

            // ReportsForm
            this.ClientSize = new System.Drawing.Size(995, 555);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.topPanel);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Отчеты";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
