namespace GUI
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.LinkLabel lblForgotPassword;
        private System.Windows.Forms.Label lblLine;
        private System.Windows.Forms.Label lblOr;
        private System.Windows.Forms.Label lblRegisterPrompt;
        private System.Windows.Forms.LinkLabel lblRegisterLink;
        private System.Windows.Forms.PictureBox pbShowPassword;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelContainer = new System.Windows.Forms.Panel();
            this.lblGC = new System.Windows.Forms.Label();
            this.lblMK = new System.Windows.Forms.Label();
            this.lblDN = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.pbShowPassword = new System.Windows.Forms.PictureBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblForgotPassword = new System.Windows.Forms.LinkLabel();
            this.lblLine = new System.Windows.Forms.Label();
            this.lblOr = new System.Windows.Forms.Label();
            this.lblRegisterPrompt = new System.Windows.Forms.Label();
            this.lblRegisterLink = new System.Windows.Forms.LinkLabel();
            this.panelContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbShowPassword)).BeginInit();
            this.SuspendLayout();
            // 
            // panelContainer
            // 
            this.panelContainer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelContainer.BackColor = System.Drawing.Color.White;
            this.panelContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelContainer.Controls.Add(this.lblGC);
            this.panelContainer.Controls.Add(this.lblMK);
            this.panelContainer.Controls.Add(this.lblDN);
            this.panelContainer.Controls.Add(this.lblTitle);
            this.panelContainer.Controls.Add(this.txtUsername);
            this.panelContainer.Controls.Add(this.txtPassword);
            this.panelContainer.Controls.Add(this.pbShowPassword);
            this.panelContainer.Controls.Add(this.btnLogin);
            this.panelContainer.Controls.Add(this.lblForgotPassword);
            this.panelContainer.Controls.Add(this.lblLine);
            this.panelContainer.Controls.Add(this.lblOr);
            this.panelContainer.Controls.Add(this.lblRegisterPrompt);
            this.panelContainer.Controls.Add(this.lblRegisterLink);
            this.panelContainer.Location = new System.Drawing.Point(80, 13);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(557, 470);
            this.panelContainer.TabIndex = 0;
            // 
            // lblGC
            // 
            this.lblGC.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblGC.AutoSize = true;
            this.lblGC.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGC.Location = new System.Drawing.Point(207, 331);
            this.lblGC.Name = "lblGC";
            this.lblGC.Size = new System.Drawing.Size(49, 18);
            this.lblGC.TabIndex = 12;
            this.lblGC.Text = "Bạn bị";
            // 
            // lblMK
            // 
            this.lblMK.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblMK.AutoSize = true;
            this.lblMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMK.Location = new System.Drawing.Point(96, 196);
            this.lblMK.Name = "lblMK";
            this.lblMK.Size = new System.Drawing.Size(85, 20);
            this.lblMK.TabIndex = 12;
            this.lblMK.Text = "Mật Khẩu:";
            // 
            // lblDN
            // 
            this.lblDN.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblDN.AutoSize = true;
            this.lblDN.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDN.Location = new System.Drawing.Point(74, 131);
            this.lblDN.Name = "lblDN";
            this.lblDN.Size = new System.Drawing.Size(130, 20);
            this.lblDN.TabIndex = 12;
            this.lblDN.Text = "Tên Đăng Nhập:";
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblTitle.Location = new System.Drawing.Point(203, 39);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Đăng Nhập";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtUsername
            // 
            this.txtUsername.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsername.Location = new System.Drawing.Point(210, 126);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(300, 30);
            this.txtUsername.TabIndex = 1;
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.Location = new System.Drawing.Point(210, 191);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(300, 30);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // pbShowPassword
            // 
            this.pbShowPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbShowPassword.Location = new System.Drawing.Point(490, 191);
            this.pbShowPassword.Name = "pbShowPassword";
            this.pbShowPassword.Size = new System.Drawing.Size(20, 20);
            this.pbShowPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbShowPassword.TabIndex = 3;
            this.pbShowPassword.TabStop = false;
            // 
            // btnLogin
            // 
            this.btnLogin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLogin.BackColor = System.Drawing.Color.OrangeRed;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(142, 255);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(300, 40);
            this.btnLogin.TabIndex = 4;
            this.btnLogin.Text = "ĐĂNG NHẬP";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click_1);
            // 
            // lblForgotPassword
            // 
            this.lblForgotPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblForgotPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblForgotPassword.LinkColor = System.Drawing.Color.DodgerBlue;
            this.lblForgotPassword.Location = new System.Drawing.Point(259, 330);
            this.lblForgotPassword.Name = "lblForgotPassword";
            this.lblForgotPassword.Size = new System.Drawing.Size(124, 23);
            this.lblForgotPassword.TabIndex = 5;
            this.lblForgotPassword.TabStop = true;
            this.lblForgotPassword.Text = "Quên mật khẩu?";
            this.lblForgotPassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblForgotPassword_LinkClicked);
            // 
            // lblLine
            // 
            this.lblLine.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLine.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblLine.Location = new System.Drawing.Point(142, 319);
            this.lblLine.Name = "lblLine";
            this.lblLine.Size = new System.Drawing.Size(300, 2);
            this.lblLine.TabIndex = 6;
            // 
            // lblOr
            // 
            this.lblOr.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblOr.AutoSize = true;
            this.lblOr.BackColor = System.Drawing.Color.White;
            this.lblOr.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOr.Location = new System.Drawing.Point(248, 356);
            this.lblOr.Name = "lblOr";
            this.lblOr.Size = new System.Drawing.Size(51, 20);
            this.lblOr.TabIndex = 7;
            this.lblOr.Text = "HOẶC";
            // 
            // lblRegisterPrompt
            // 
            this.lblRegisterPrompt.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRegisterPrompt.AutoSize = true;
            this.lblRegisterPrompt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRegisterPrompt.Location = new System.Drawing.Point(188, 376);
            this.lblRegisterPrompt.Name = "lblRegisterPrompt";
            this.lblRegisterPrompt.Size = new System.Drawing.Size(134, 20);
            this.lblRegisterPrompt.TabIndex = 10;
            this.lblRegisterPrompt.Text = "Bạn mới biết đến ?";
            // 
            // lblRegisterLink
            // 
            this.lblRegisterLink.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRegisterLink.AutoSize = true;
            this.lblRegisterLink.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRegisterLink.LinkColor = System.Drawing.Color.OrangeRed;
            this.lblRegisterLink.Location = new System.Drawing.Point(317, 376);
            this.lblRegisterLink.Name = "lblRegisterLink";
            this.lblRegisterLink.Size = new System.Drawing.Size(66, 20);
            this.lblRegisterLink.TabIndex = 11;
            this.lblRegisterLink.TabStop = true;
            this.lblRegisterLink.Text = "Đăng ký";
            // 
            // FormLogin
            // 
            this.ClientSize = new System.Drawing.Size(769, 522);
            this.Controls.Add(this.panelContainer);
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Đăng nhập";
            this.Resize += new System.EventHandler(this.FormLogin_Resize);
            this.panelContainer.ResumeLayout(false);
            this.panelContainer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbShowPassword)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblGC;
        private System.Windows.Forms.Label lblMK;
        private System.Windows.Forms.Label lblDN;
    }
}

