using System;
using System.Drawing;
using System.Windows.Forms;
using Project.BUS;

namespace GUI
{
    public partial class FormDK : Form
    {
        private string generatedOTP;
        private bool otpSent = false;
        private readonly UserService userService = new UserService();

        public FormDK()
        {
            InitializeComponent();

            btnNext.BackColor = Color.FromArgb(238, 77, 45);
            btnNext.ForeColor = Color.White;

            SetPlaceholder(txtPhoneNumber, "Số điện thoại");
            SetPlaceholder(txtOTP, "Nhập mã OTP");

            lblLoginLink.Click += LblLoginLink_Click;
            btnNext.Click += BtnNext_Click;
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (!otpSent)
            {
                MessageBox.Show("Vui lòng nhấn Gửi OTP trước!");
                return;
            }

            if (txtOTP.Text.Trim() == generatedOTP)
            {
                string username = txtUsername.Text.Trim();
                string phone = txtPhoneNumber.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!");
                    return;
                }

                bool success = userService.Register(username, phone, password);
                if (success)
                {
                    MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập.", "Thông báo");
                    new FormLogin
                        ().Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Số điện thoại đã tồn tại!", "Lỗi");
                }
            }
            else
            {
                MessageBox.Show("Sai mã OTP!");
            }
        }

        private void SetPlaceholder(TextBox txt, string placeholder)
        {
            txt.Text = placeholder;
            txt.ForeColor = Color.Gray;

            txt.GotFocus += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };

            txt.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };
        }

        private void LblLoginLink_Click(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Hide();
        }

        private void lblOTP_Click(object sender, EventArgs e)
        {
            string phone = txtPhoneNumber.Text.Trim();
            if (string.IsNullOrEmpty(phone) || phone == "Số điện thoại")
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!");
                return;
            }

            // Sinh mã OTP ngẫu nhiên
            Random rand = new Random();
            generatedOTP = rand.Next(100000, 999999).ToString();

            MessageBox.Show($"Mã OTP của bạn là: {generatedOTP}\n(Giả lập gửi SMS)", "OTP gửi thành công");

            btnNext.Text = "XÁC NHẬN";
            otpSent = true;
        }

        private void btnQL_Click(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Hide();
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {

        }
    }
}
