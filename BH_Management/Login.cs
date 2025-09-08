using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BH_Management
{
    public partial class Login : Form
    {
        // Chuỗi kết nối
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=QLNT;Integrated Security=True";

        public Login()
        {
            InitializeComponent();
        }

        private void btLogin_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu tên tài khoản hoặc mật khẩu trống
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) || string.IsNullOrWhiteSpace(guna2TextBox1.Text))
            {
                MessageBox.Show("Tài khoản và mật khẩu không được trống");
                return;
            }

            // Câu truy vấn kiểm tra tài khoản và mật khẩu
            string query = "SELECT COUNT(*) FROM TaiKhoan WHERE TK = @TK AND MK = @MK";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                // Thêm các tham số cho truy vấn
                cmd.Parameters.AddWithValue("@TK", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@MK", guna2TextBox1.Text);

                try
                {
                    connection.Open();

                    // Thực hiện truy vấn và kiểm tra kết quả
                    int result = (int)cmd.ExecuteScalar();

                    if (result > 0) // Tài khoản và mật khẩu khớp
                    {
                        MessageBox.Show("Đăng nhập thành công!");
                        fTC fTC = new fTC();
                        fTC.Show();
                        this.Hide();
                    }
                    else // Sai tài khoản hoặc mật khẩu
                    {
                        MessageBox.Show("Tài khoản hoặc mật khẩu không đúng");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btThoat_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
