namespace GUI
{
    partial class FormDK
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblOTP = new System.Windows.Forms.Label();
            this.lblTerms = new System.Windows.Forms.Label();
            this.lblLoginPrompt = new System.Windows.Forms.Label();
            this.lblLoginLink = new System.Windows.Forms.LinkLabel();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtOTP = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblTenDN = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnQL = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(281, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(122, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Đăng ký";
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtPhoneNumber.Location = new System.Drawing.Point(232, 184);
            this.txtPhoneNumber.Multiline = true;
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(350, 40);
            this.txtPhoneNumber.TabIndex = 1;
            // 
            // btnNext
            // 
            this.btnNext.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(77)))), ((int)(((byte)(45)))));
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(347, 347);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(174, 41);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "TIẾP THEO";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click_1);
            // 
            // lblOTP
            // 
            this.lblOTP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblOTP.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOTP.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblOTP.Location = new System.Drawing.Point(256, 302);
            this.lblOTP.Name = "lblOTP";
            this.lblOTP.Size = new System.Drawing.Size(175, 26);
            this.lblOTP.TabIndex = 3;
            this.lblOTP.Text = "Gửi Mã OTP";
            this.lblOTP.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblOTP.Click += new System.EventHandler(this.lblOTP_Click);
            // 
            // lblTerms
            // 
            this.lblTerms.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTerms.Location = new System.Drawing.Point(168, 400);
            this.lblTerms.Name = "lblTerms";
            this.lblTerms.Size = new System.Drawing.Size(350, 40);
            this.lblTerms.TabIndex = 6;
            this.lblTerms.Text = "Bằng việc đăng ký, bạn đồng ý với về\r\nĐiều khoản dịch vụ & Chính sách bảo mật";
            this.lblTerms.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLoginPrompt
            // 
            this.lblLoginPrompt.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLoginPrompt.AutoSize = true;
            this.lblLoginPrompt.Location = new System.Drawing.Point(205, 450);
            this.lblLoginPrompt.Name = "lblLoginPrompt";
            this.lblLoginPrompt.Size = new System.Drawing.Size(132, 16);
            this.lblLoginPrompt.TabIndex = 7;
            this.lblLoginPrompt.Text = "Bạn đã có tài khoản?";
            // 
            // lblLoginLink
            // 
            this.lblLoginLink.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLoginLink.AutoSize = true;
            this.lblLoginLink.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblLoginLink.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(77)))), ((int)(((byte)(45)))));
            this.lblLoginLink.Location = new System.Drawing.Point(344, 450);
            this.lblLoginLink.Name = "lblLoginLink";
            this.lblLoginLink.Size = new System.Drawing.Size(72, 16);
            this.lblLoginLink.TabIndex = 8;
            this.lblLoginLink.TabStop = true;
            this.lblLoginLink.Text = "Đăng nhập";
            // 
            // txtUsername
            // 
            this.txtUsername.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtUsername.Location = new System.Drawing.Point(232, 92);
            this.txtUsername.Multiline = true;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(350, 40);
            this.txtUsername.TabIndex = 1;
            // 
            // txtOTP
            // 
            this.txtOTP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtOTP.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtOTP.Location = new System.Drawing.Point(232, 230);
            this.txtOTP.Multiline = true;
            this.txtOTP.Name = "txtOTP";
            this.txtOTP.Size = new System.Drawing.Size(350, 40);
            this.txtOTP.TabIndex = 1;
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.txtPassword.Location = new System.Drawing.Point(232, 138);
            this.txtPassword.Multiline = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(350, 40);
            this.txtPassword.TabIndex = 1;
            // 
            // lblTenDN
            // 
            this.lblTenDN.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTenDN.AutoSize = true;
            this.lblTenDN.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenDN.Location = new System.Drawing.Point(81, 112);
            this.lblTenDN.Name = "lblTenDN";
            this.lblTenDN.Size = new System.Drawing.Size(130, 20);
            this.lblTenDN.TabIndex = 9;
            this.lblTenDN.Text = "Tên Đăng Nhập:";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(135, 250);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Mã OTP:";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(92, 204);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 20);
            this.label3.TabIndex = 9;
            this.label3.Text = "Số Điện Thoại:";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(126, 158);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 20);
            this.label4.TabIndex = 9;
            this.label4.Text = "Mật Khẩu:";
            // 
            // btnQL
            // 
            this.btnQL.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnQL.BackColor = System.Drawing.Color.White;
            this.btnQL.FlatAppearance.BorderSize = 0;
            this.btnQL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQL.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnQL.ForeColor = System.Drawing.Color.Black;
            this.btnQL.Location = new System.Drawing.Point(163, 347);
            this.btnQL.Name = "btnQL";
            this.btnQL.Size = new System.Drawing.Size(174, 41);
            this.btnQL.TabIndex = 2;
            this.btnQL.Text = "QUAY LẠI";
            this.btnQL.UseVisualStyleBackColor = false;
            this.btnQL.Click += new System.EventHandler(this.btnQL_Click);
            // 
            // FormDK
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(657, 502);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblTenDN);
            this.Controls.Add(this.lblLoginLink);
            this.Controls.Add(this.lblLoginPrompt);
            this.Controls.Add(this.lblTerms);
            this.Controls.Add(this.lblOTP);
            this.Controls.Add(this.btnQL);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.txtOTP);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtPhoneNumber);
            this.Controls.Add(this.lblTitle);
            this.Name = "FormDK";
            this.Text = "Đăng ký";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblOTP;
        private System.Windows.Forms.Label lblTerms;
        private System.Windows.Forms.Label lblLoginPrompt;
        private System.Windows.Forms.LinkLabel lblLoginLink;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtOTP;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblTenDN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnQL;
    }
}