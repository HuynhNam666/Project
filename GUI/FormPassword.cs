using Project.BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class FormPassword : System.Windows.Forms.Form
    {
        private string generatedOTP;
        private bool otpSent = false;
        private readonly UserService userService = new UserService();
        public FormPassword()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            if (!otpSent)
            {
                MessageBox.Show("Vui lòng nhấn Gửi OTP trước!");
                return;
            }

            if (txtOTP.Text.Trim() == generatedOTP)
            {
                string username = txtPhoneNumber.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!");
                    return;
                }

                bool success = userService.Register(username, password, txtPhoneNumber.Text.Trim());
                if (success)
                {
                    MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập.", "Thông báo");
                    new FormLogin().Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!");
                }
            }
            else
            {
                MessageBox.Show("Sai mã OTP!");
            }
           
        }

        private void lblOTP_Click(object sender, EventArgs e)
        {
            string phone = txtPhoneNumber.Text.Trim();
            if (string.IsNullOrEmpty(phone) || phone == "Số điện thoại")
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!");
                return;
            }

            // Sinh mã OTP mới mỗi lần nhấn
            Random rand = new Random();
            generatedOTP = rand.Next(100000, 999999).ToString();

            MessageBox.Show($"Mã OTP của bạn là: {generatedOTP}\n(Giả lập gửi SMS)", "OTP gửi thành công");

            // Chuyển nút sang chế độ xác nhận OTP
            btnNext.Text = "XÁC NHẬN";
            otpSent = true;
        }

        private void btnQL_Click(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Hide();
        }

    }

    }


