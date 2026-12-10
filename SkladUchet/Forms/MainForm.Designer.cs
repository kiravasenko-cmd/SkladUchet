namespace SkladUchet.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miSpravochniki;
        private System.Windows.Forms.ToolStripMenuItem miTmc;
        private System.Windows.Forms.ToolStripMenuItem miSklady;
        private System.Windows.Forms.ToolStripMenuItem miKladovshiki;
        private System.Windows.Forms.ToolStripMenuItem miOperacii;
        private System.Windows.Forms.ToolStripMenuItem miDokumenty;
        private System.Windows.Forms.ToolStripMenuItem miPrihod;
        private System.Windows.Forms.ToolStripMenuItem miOthchety;
        private System.Windows.Forms.ToolStripMenuItem miOtchPrihod;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblUserInfo;
        private System.Windows.Forms.Label lblWelcome;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.miSpravochniki = new System.Windows.Forms.ToolStripMenuItem();
            this.miTmc = new System.Windows.Forms.ToolStripMenuItem();
            this.miSklady = new System.Windows.Forms.ToolStripMenuItem();
            this.miKladovshiki = new System.Windows.Forms.ToolStripMenuItem();
            this.miOperacii = new System.Windows.Forms.ToolStripMenuItem();
            this.miDokumenty = new System.Windows.Forms.ToolStripMenuItem();
            this.miPrihod = new System.Windows.Forms.ToolStripMenuItem();
            this.miOthchety = new System.Windows.Forms.ToolStripMenuItem();
            this.miOtchPrihod = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblUserInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblWelcome
            // 
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Dock = System.Windows.Forms.DockStyle.Fill; // Растягиваем на всю форму
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold); // Увеличили шрифт
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(160, 68, 68); // Красный цвет
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Text = "Добро пожаловать!";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; // Выравнивание по центру

            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miSpravochniki,
            this.miDokumenty,
            this.miOthchety});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1000, 28);
            this.menuStrip1.TabIndex = 1;

            // 
            // miSpravochniki
            // 
            this.miSpravochniki.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miTmc,
            this.miSklady,
            this.miKladovshiki,
            this.miOperacii});
            this.miSpravochniki.Name = "miSpravochniki";
            this.miSpravochniki.Size = new System.Drawing.Size(117, 24);
            this.miSpravochniki.Text = "Справочники";

            // 
            // miTmc
            // 
            this.miTmc.Name = "miTmc";
            this.miTmc.Size = new System.Drawing.Size(248, 26);
            this.miTmc.Text = "ТМЦ";
            this.miTmc.Click += new System.EventHandler(this.miTmc_Click);

            // 
            // miSklady
            // 
            this.miSklady.Name = "miSklady";
            this.miSklady.Size = new System.Drawing.Size(248, 26);
            this.miSklady.Text = "Склады";
            this.miSklady.Click += new System.EventHandler(this.miSklady_Click);

            // 
            // miKladovshiki
            // 
            this.miKladovshiki.Name = "miKladovshiki";
            this.miKladovshiki.Size = new System.Drawing.Size(248, 26);
            this.miKladovshiki.Text = "Кладовщики";
            this.miKladovshiki.Click += new System.EventHandler(this.miKladovshiki_Click);

            // 
            // miOperacii
            // 
            this.miOperacii.Name = "miOperacii";
            this.miOperacii.Size = new System.Drawing.Size(248, 26);
            this.miOperacii.Text = "Операции (движения)";
            this.miOperacii.Click += new System.EventHandler(this.miOperacii_Click);

            // 
            // miDokumenty
            // 
            this.miDokumenty.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miPrihod});
            this.miDokumenty.Name = "miDokumenty";
            this.miDokumenty.Size = new System.Drawing.Size(101, 24);
            this.miDokumenty.Text = "Документы";

            // 
            // miPrihod
            // 
            this.miPrihod.Name = "miPrihod";
            this.miPrihod.Size = new System.Drawing.Size(180, 26);
            this.miPrihod.Text = "Приход/Расход";
            this.miPrihod.Click += new System.EventHandler(this.miPrihod_Click);

            // 
            // miOthchety
            // 
            this.miOthchety.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miOtchPrihod});
            this.miOthchety.Name = "miOthchety";
            this.miOthchety.Size = new System.Drawing.Size(73, 24);
            this.miOthchety.Text = "Отчёты";

            // 
            // miOtchPrihod
            // 
            this.miOtchPrihod.Name = "miOtchPrihod";
            this.miOtchPrihod.Size = new System.Drawing.Size(220, 26);
            this.miOtchPrihod.Text = "Сформировать отчёт";
            this.miOtchPrihod.Click += new System.EventHandler(this.miOtchPrihod_Click);

            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblUserInfo});
            this.statusStrip1.Location = new System.Drawing.Point(0, 628);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1000, 22);
            this.statusStrip1.TabIndex = 0;

            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(0, 16);

            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Складской учёт";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}