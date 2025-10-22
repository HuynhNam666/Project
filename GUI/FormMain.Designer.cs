namespace GUI
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.picAvatar = new System.Windows.Forms.PictureBox();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.txtBalance = new System.Windows.Forms.TextBox();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnManage = new System.Windows.Forms.Button();
            this.btnAccount = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblIncome = new System.Windows.Forms.Label();
            this.lblExpense = new System.Windows.Forms.Label();
            this.lblBalanceDiff = new System.Windows.Forms.Label();
            this.lblLastUpdate = new System.Windows.Forms.Label();
            this.txtIncome = new System.Windows.Forms.TextBox();
            this.txtExpense = new System.Windows.Forms.TextBox();
            this.txtBalanceDiff = new System.Windows.Forms.TextBox();
            this.txtLastUpdate = new System.Windows.Forms.TextBox();
            this.chartOverview = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartOverview)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.Navy;
            this.panelSidebar.Controls.Add(this.picAvatar);
            this.panelSidebar.Controls.Add(this.lblUserName);
            this.panelSidebar.Controls.Add(this.lblBalance);
            this.panelSidebar.Controls.Add(this.txtBalance);
            this.panelSidebar.Controls.Add(this.btnReport);
            this.panelSidebar.Controls.Add(this.btnManage);
            this.panelSidebar.Controls.Add(this.btnAccount);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(230, 700);
            this.panelSidebar.TabIndex = 1;
            // 
            // picAvatar
            // 
            this.picAvatar.BackColor = System.Drawing.Color.LightGray;
            this.picAvatar.Location = new System.Drawing.Point(60, 25);
            this.picAvatar.Name = "picAvatar";
            this.picAvatar.Size = new System.Drawing.Size(100, 100);
            this.picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAvatar.TabIndex = 0;
            this.picAvatar.TabStop = false;
            // 
            // lblUserName
            // 
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(56, 141);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(100, 23);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "Tên người dùng";
            // 
            // lblBalance
            // 
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBalance.ForeColor = System.Drawing.Color.White;
            this.lblBalance.Location = new System.Drawing.Point(20, 178);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(100, 23);
            this.lblBalance.TabIndex = 3;
            this.lblBalance.Text = "Số dư";
            // 
            // txtBalance
            // 
            this.txtBalance.Location = new System.Drawing.Point(24, 204);
            this.txtBalance.Name = "txtBalance";
            this.txtBalance.ReadOnly = true;
            this.txtBalance.Size = new System.Drawing.Size(180, 22);
            this.txtBalance.TabIndex = 4;
            // 
            // btnReport
            // 
            this.btnReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReport.ForeColor = System.Drawing.Color.White;
            this.btnReport.Location = new System.Drawing.Point(45, 280);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(140, 32);
            this.btnReport.TabIndex = 5;
            this.btnReport.Text = "Báo cáo";
            this.btnReport.UseVisualStyleBackColor = false;
            // 
            // btnManage
            // 
            this.btnManage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnManage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnManage.ForeColor = System.Drawing.Color.White;
            this.btnManage.Location = new System.Drawing.Point(45, 325);
            this.btnManage.Name = "btnManage";
            this.btnManage.Size = new System.Drawing.Size(140, 32);
            this.btnManage.TabIndex = 6;
            this.btnManage.Text = "Lịch sử chi tiêu";
            this.btnManage.UseVisualStyleBackColor = false;
            this.btnManage.Click += new System.EventHandler(this.btnManage_Click);
            // 
            // btnAccount
            // 
            this.btnAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAccount.ForeColor = System.Drawing.Color.White;
            this.btnAccount.Location = new System.Drawing.Point(45, 376);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Size = new System.Drawing.Size(140, 32);
            this.btnAccount.TabIndex = 9;
            this.btnAccount.Text = "Tài khoản";
            this.btnAccount.UseVisualStyleBackColor = false;
            this.btnAccount.Click += new System.EventHandler(this.btnAccount_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(45, 430);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(140, 32);
            this.btnLogout.TabIndex = 11;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click_1);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.lblIncome);
            this.panelMain.Controls.Add(this.lblExpense);
            this.panelMain.Controls.Add(this.lblBalanceDiff);
            this.panelMain.Controls.Add(this.lblLastUpdate);
            this.panelMain.Controls.Add(this.txtIncome);
            this.panelMain.Controls.Add(this.txtExpense);
            this.panelMain.Controls.Add(this.txtBalanceDiff);
            this.panelMain.Controls.Add(this.txtLastUpdate);
            this.panelMain.Controls.Add(this.chartOverview);
            this.panelMain.Location = new System.Drawing.Point(230, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(870, 700);
            this.panelMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(380, 40);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(142, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Trang chủ";
            // 
            // lblIncome
            // 
            this.lblIncome.Location = new System.Drawing.Point(300, 120);
            this.lblIncome.Name = "lblIncome";
            this.lblIncome.Size = new System.Drawing.Size(100, 23);
            this.lblIncome.TabIndex = 1;
            this.lblIncome.Text = "Tổng thu nhập tháng này:";
            // 
            // lblExpense
            // 
            this.lblExpense.Location = new System.Drawing.Point(300, 160);
            this.lblExpense.Name = "lblExpense";
            this.lblExpense.Size = new System.Drawing.Size(100, 23);
            this.lblExpense.TabIndex = 2;
            this.lblExpense.Text = "Tổng chi tiêu tháng này:";
            // 
            // lblBalanceDiff
            // 
            this.lblBalanceDiff.Location = new System.Drawing.Point(300, 200);
            this.lblBalanceDiff.Name = "lblBalanceDiff";
            this.lblBalanceDiff.Size = new System.Drawing.Size(100, 23);
            this.lblBalanceDiff.TabIndex = 3;
            this.lblBalanceDiff.Text = "Cân đối (chênh lệch):";
            // 
            // lblLastUpdate
            // 
            this.lblLastUpdate.Location = new System.Drawing.Point(300, 240);
            this.lblLastUpdate.Name = "lblLastUpdate";
            this.lblLastUpdate.Size = new System.Drawing.Size(100, 23);
            this.lblLastUpdate.TabIndex = 4;
            this.lblLastUpdate.Text = "Ngày cập nhật gần nhất:";
            // 
            // txtIncome
            // 
            this.txtIncome.Location = new System.Drawing.Point(550, 120);
            this.txtIncome.Name = "txtIncome";
            this.txtIncome.Size = new System.Drawing.Size(180, 22);
            this.txtIncome.TabIndex = 5;
            // 
            // txtExpense
            // 
            this.txtExpense.Location = new System.Drawing.Point(550, 160);
            this.txtExpense.Name = "txtExpense";
            this.txtExpense.Size = new System.Drawing.Size(180, 22);
            this.txtExpense.TabIndex = 6;
            // 
            // txtBalanceDiff
            // 
            this.txtBalanceDiff.Location = new System.Drawing.Point(550, 200);
            this.txtBalanceDiff.Name = "txtBalanceDiff";
            this.txtBalanceDiff.Size = new System.Drawing.Size(180, 22);
            this.txtBalanceDiff.TabIndex = 7;
            // 
            // txtLastUpdate
            // 
            this.txtLastUpdate.Location = new System.Drawing.Point(550, 240);
            this.txtLastUpdate.Name = "txtLastUpdate";
            this.txtLastUpdate.Size = new System.Drawing.Size(180, 22);
            this.txtLastUpdate.TabIndex = 8;
            // 
            // chartOverview
            // 
            this.chartOverview.Location = new System.Drawing.Point(108, 282);
            this.chartOverview.Name = "chartOverview";
            this.chartOverview.Size = new System.Drawing.Size(700, 300);
            this.chartOverview.TabIndex = 9;
            // 
            // FormMain
            // 
            this.ClientSize = new System.Drawing.Size(1083, 491);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.Name = "FormMain";
            this.Text = "Finance Manager - Trang chủ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartOverview)).EndInit();
            this.ResumeLayout(false);

        }                              +

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.PictureBox picAvatar;
        private System.Windows.Forms.Label lblUserName, lblBalance;
        private System.Windows.Forms.TextBox txtBalance;
        private System.Windows.Forms.Button btnReport, btnManage, btnAccount, btnLogout;

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblTitle, lblIncome, lblExpense, lblBalanceDiff, lblLastUpdate;
        private System.Windows.Forms.TextBox txtIncome, txtExpense, txtBalanceDiff, txtLastUpdate;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOverview;
    }
}
