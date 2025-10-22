using System;
using System.Drawing;
using System.Windows.Forms;
using Project.BUS; // Lớp xử lý nghiệp vụ

namespace GUI
{
    public partial class FormLogin : System.Windows.Forms.Form
    {
        private readonly UserService userService = new UserService();

        public FormLogin()
        {
            InitializeComponent();
            // Cho phép phóng to form
            this.FormBorderStyle = FormBorderStyle.Sizable; // hoặc FormBorderStyle.FixedSingle nếu muốn giới hạn kéo
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            // Giao diện
            this.BackColor = Color.FromArgb(255, 240, 230);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            btnLogin.BackColor = Color.FromArgb(238, 77, 45);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;

            // Sự kiện
            btnLogin.Click += BtnLogin_Click;
            lblRegisterLink.Click += LblRegisterLink_Click;
            pbShowPassword.Click += PbShowPassword_Click;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // Gọi BUS để xác thực
            var user = userService.Login(username, password);
            if (user != null)
            {
                MessageBox.Show($"Xin chào {user.Name}!", "Đăng nhập thành công");
                FormMain main = new FormMain();
                main.Show();
                this.Hide();
            }
            //else
            //{
           //     MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Thông báo");
            //}
        }

        private void PbShowPassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }

        private void LblRegisterLink_Click(object sender, EventArgs e)
        {
            FormDK registerForm = new FormDK();
            registerForm.Show();
            this.Hide();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            new FormMain().Show();
            this.Hide();
        }

        private void lblForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new FormPassword().Show();
            this.Hide();
        }
        private void FormLogin_Resize(object sender, EventArgs e)
        {
            panelContainer.Left = (this.ClientSize.Width - panelContainer.Width) / 2;
            panelContainer.Top = (this.ClientSize.Height - panelContainer.Height) / 2;
        }

    }
}
