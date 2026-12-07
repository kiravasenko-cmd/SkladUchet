namespace SkladUchet.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblParol;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtParol;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblDb;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblParol = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.txtParol = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblDb = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(40, 40);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(49, 16);
            this.lblLogin.TabIndex = 0;
            this.lblLogin.Text = "Логин:";
            // 
            // lblParol
            // 
            this.lblParol.AutoSize = true;
            this.lblParol.Location = new System.Drawing.Point(40, 80);
            this.lblParol.Name = "lblParol";
            this.lblParol.Size = new System.Drawing.Size(59, 16);
            this.lblParol.TabIndex = 2;
            this.lblParol.Text = "Пароль:";
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(160, 68, 68);
            this.lblError.Location = new System.Drawing.Point(40, 115);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(0, 16);
            this.lblError.TabIndex = 4;
            this.lblError.Visible = false;
            // 
            // txtLogin
            // 
            this.txtLogin.Location = new System.Drawing.Point(110, 37);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(180, 22);
            this.txtLogin.TabIndex = 1;
            // 
            // txtParol
            // 
            this.txtParol.Location = new System.Drawing.Point(110, 77);
            this.txtParol.Name = "txtParol";
            this.txtParol.PasswordChar = '●';
            this.txtParol.Size = new System.Drawing.Size(180, 22);
            this.txtParol.TabIndex = 3;
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(110, 150);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(85, 30);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Войти";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // chkShowPassword
            //
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new System.Drawing.Point(110, 128);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.TabIndex = 7;
            this.chkShowPassword.Text = "Показать пароль";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);

            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(138, 116, 118);
            this.lblHint.Location = new System.Drawing.Point(40, 185);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 8;
            this.lblHint.Text = "Демонстрационные учётные записи: admin / admin, klad / klad, nabl / nabl";
            this.lblHint.Visible = false;

            //
            // lblDb
            //
            this.lblDb.AutoSize = true;
            this.lblDb.ForeColor = System.Drawing.Color.FromArgb(120, 100, 102);
            this.lblDb.Location = new System.Drawing.Point(40, 205);
            this.lblDb.Name = "lblDb";
            this.lblDb.Size = new System.Drawing.Size(0, 16);
            this.lblDb.TabIndex = 9;
            this.lblDb.Visible = false;

            //
            // btnExit
            //
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Location = new System.Drawing.Point(205, 150);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 30);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnLogin;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(600, 235);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblParol);
            this.Controls.Add(this.txtParol);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lblDb);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Авторизация — Складской учёт";
            
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}