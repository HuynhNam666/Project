using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Configuration; // để đọc chuỗi kết nối từ App.config

namespace GUI
{
    public partial class FormMain : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["QLTC"].ConnectionString;

        public FormMain()
        {
            InitializeComponent();
            KhoiTaoChart();
            NapDuLieuThongTin();
        }

        // ==================== NẠP DỮ LIỆU TỪ SQL ====================
        private void NapDuLieuThongTin()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Lấy dữ liệu mới nhất trong bảng FinanceInfo
                    string query = "SELECT TOP 1 * FROM FinanceInfo ORDER BY LastUpdate DESC";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblUserName.Text = reader["UserName"].ToString();
                        decimal balance = Convert.ToDecimal(reader["Balance"]);
                        decimal income = Convert.ToDecimal(reader["Income"]);
                        decimal expense = Convert.ToDecimal(reader["Expense"]);
                        DateTime lastUpdate = Convert.ToDateTime(reader["LastUpdate"]);

                        txtBalance.Text = $"{balance:N0} VND";
                        txtIncome.Text = $"{income:N0} VND";
                        txtExpense.Text = $"{expense:N0} VND";
                        txtBalanceDiff.Text = $"{(income - expense):N0} VND";
                        txtLastUpdate.Text = lastUpdate.ToString("dd/MM/yyyy HH:mm");
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy dữ liệu tài chính!", "Thông báo");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        // ==================== KHỞI TẠO BIỂU ĐỒ ====================
        private void KhoiTaoChart()
        {
            chartOverview.Series.Clear();
            chartOverview.ChartAreas.Clear();

            ChartArea area = new ChartArea("MainArea");
            area.AxisX.Title = "Tuần";
            area.AxisY.Title = "Số tiền (VND)";
            chartOverview.ChartAreas.Add(area);

            Series seriesIncome = new Series("Thu nhập");
            seriesIncome.ChartType = SeriesChartType.Column;
            seriesIncome.Color = System.Drawing.Color.FromArgb(76, 175, 80);

            Series seriesExpense = new Series("Chi tiêu");
            seriesExpense.ChartType = SeriesChartType.Column;
            seriesExpense.Color = System.Drawing.Color.FromArgb(244, 67, 54);

            // Lấy dữ liệu tuần từ bảng Budgets
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT DATENAME(WEEK, NgayChi) AS Tuan, 
                               SUM(CASE WHEN LoaiKhoan = N'Thu nhập' THEN SoTien ELSE 0 END) AS TongThu,
                               SUM(CASE WHEN LoaiKhoan = N'Chi tiêu' THEN SoTien ELSE 0 END) AS TongChi
                        FROM Budgets
                        GROUP BY DATENAME(WEEK, NgayChi)
                        ORDER BY MIN(NgayChi)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string tuan = "Tuần " + reader["Tuan"].ToString();
                        decimal thu = reader["TongThu"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TongThu"]);
                        decimal chi = reader["TongChi"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["TongChi"]);

                        seriesIncome.Points.AddXY(tuan, thu);
                        seriesExpense.Points.AddXY(tuan, chi);
                    }
                }
            }
            catch
            {
                // Nếu lỗi SQL, vẫn hiển thị dữ liệu mẫu
                seriesIncome.Points.AddXY("Tuần 1", 5000000);
                seriesExpense.Points.AddXY("Tuần 1", 2000000);
            }

            chartOverview.Series.Add(seriesIncome);
            chartOverview.Series.Add(seriesExpense);
            chartOverview.Legends.Add(new Legend("Legend"));
        }

        // ==================== NÚT SỰ KIỆN ====================
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn đăng xuất không?",
                                                  "Xác nhận",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();
                new FormLogin().Show();
            }
        }

        private void btnExpense_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chuyển đến trang Chi tiêu (chưa xử lý).");
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Hide();
        }

        private void btnManage_Click(object sender, EventArgs e)
        {
            new FormBudgetManager().Show();
            this.Hide();
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            new FormUsers().Show();
            this.Hide();
        }
    }
}
