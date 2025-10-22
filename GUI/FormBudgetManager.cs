using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GUI
{
    public partial class FormBudgetManager : System.Windows.Forms.Form
    {
        // 🔹 Chuỗi kết nối đến SQL Server (chỉnh lại nếu cần)
        private string connectionString =
            @"Data Source=.;Initial Catalog=QLTC;Integrated Security=True";

        public FormBudgetManager()
        {
            InitializeComponent();
        }

        // ================== FORM LOAD ==================
        private void FormBudgetManager_Load(object sender, EventArgs e)
        {
            LoadBudgets();
        }

        // ================== NÚT QUAY LẠI ==================
        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormMain().Show();
            this.Hide();
        }

        // ================== HÀM LOAD DỮ LIỆU ==================
        private void LoadBudgets()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Budgets ORDER BY NgayChi DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvBudgets.DataSource = dt; // dgvBudgets là DataGridView trên form
            }
        }

        // ================== NÚT THÊM ==================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string ten = txtTenKhoan.Text.Trim();
            string loai = cboLoaiKhoan.Text.Trim();
            decimal soTien;
            if (!decimal.TryParse(txtSoTien.Text, out soTien))
            {
                MessageBox.Show("Số tiền không hợp lệ!");
                return;
            }
            DateTime ngayChi = dtpNgayChi.Value;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Budgets (TenKhoan, LoaiKhoan, SoTien, NgayChi) VALUES (@ten, @loai, @soTien, @ngay)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ten", ten);
                cmd.Parameters.AddWithValue("@loai", loai);
                cmd.Parameters.AddWithValue("@soTien", soTien);
                cmd.Parameters.AddWithValue("@ngay", ngayChi);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadBudgets();
            MessageBox.Show("Đã thêm khoản mới!");
        }

        // ================== NÚT XÓA ==================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBudgets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Hãy chọn một dòng để xóa!");
                return;
            }

            int id = Convert.ToInt32(dgvBudgets.SelectedRows[0].Cells["Id"].Value);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Budgets WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadBudgets();
            MessageBox.Show("Đã xóa!");
        }

        // ================== NÚT LÀM MỚI ==================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBudgets();
        }
    }
}
