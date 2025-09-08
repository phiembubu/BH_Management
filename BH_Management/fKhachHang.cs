using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace BH_Management
{
    public partial class fKhachHang : Form
    {
        
        int cccd;
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=QLNT;Integrated Security=True";
        string them = "INSERT INTO KhachThue (CCCD,tenKhach,diaChi, gioiTinh, soDienThoai, ngheNghiep) VALUES (@cccd,@tenK,@diaC,@gioiT,@soDT,@ngheN)";
        string sua = "UPDATE KhachThue SET  tenKhach=@tenK, diaChi=@diaC, gioiTinh=@gioiT, soDienThoai=@soDT, ngheNghiep=@ngheN WHERE CCCD = @cccd";
        string xoa = "Delete From KhachThue WHERE CCCD = @CCCD";
        public fKhachHang()
        {
            InitializeComponent();
            pnThemKH.Hide();
            panel1.Hide();

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            pnThemKH.Show();
        }

        private void guna2CircleButton2_Click(object sender, EventArgs e)
        {
            pnThemKH.Hide();
        }

        private void fKhachHang_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'qLNTDataSet27.KhachThue' table. You can move, or remove it, as needed.
            this.khachThueTableAdapter3.Fill(this.qLNTDataSet27.KhachThue);
            // TODO: This line of code loads data into the 'qLNTDataSet23.KhachThue' table. You can move, or remove it, as needed.
           
            

        }

        private void themK(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(them, connection);

            if (guna2TextBox2.Text == "" || guna2TextBox3.Text == "" || guna2TextBox4.Text == "" || guna2TextBox5.Text == "" || guna2TextBox6.Text == "" || guna2TextBox7.Text == "")
            {
                MessageBox.Show("Các thông tin không được trống");
                return;
            }
            // Thêm các tham số
            command.Parameters.AddWithValue("@tenK", guna2TextBox2.Text);
            command.Parameters.AddWithValue("@gioiT", guna2TextBox3.Text);
            command.Parameters.AddWithValue("@cccd", guna2TextBox4.Text);
            command.Parameters.AddWithValue("@soDT", guna2TextBox5.Text);
            command.Parameters.AddWithValue("@diaC", guna2TextBox6.Text);
            command.Parameters.AddWithValue("@ngheN", guna2TextBox7.Text);
            
            try
            {
                connection.Open();
                int run = command.ExecuteNonQuery();

                if (run > 0)
                {
                    MessageBox.Show("Them thanh cong");
                }
                else MessageBox.Show("Chua duoc them");
            }
            catch (Exception ex) { MessageBox.Show("lỗi" + ex.Message); }

            this.khachThueTableAdapter3.Fill(this.qLNTDataSet27.KhachThue);

        }

        
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string idk =  guna2DataGridView1.SelectedCells[0].Value.ToString();
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(xoa, connection);
            command.Parameters.AddWithValue("@CCCD", idk);
            try
            {
                connection.Open();
                int run = command.ExecuteNonQuery();
                if (run > 0)
                {
                    MessageBox.Show("Xoa thanh cong");
                }
                else MessageBox.Show("Chua duoc xoa");
            }
            catch (Exception ex) { MessageBox.Show("lỗi" + ex.Message); }
            this.khachThueTableAdapter3.Fill(this.qLNTDataSet27.KhachThue);


        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(sua, connection);

            if (guna2TextBox13.Text == "" || guna2TextBox12.Text == "" || guna2TextBox10.Text == "" || guna2TextBox9.Text == "" || guna2TextBox8.Text == "" )
            {
                MessageBox.Show("Các thông tin không được trống");
                return;
            }
            // Thêm các tham số
            command.Parameters.AddWithValue("@tenK", guna2TextBox13.Text);
            command.Parameters.AddWithValue("@gioiT", guna2TextBox12.Text);
            command.Parameters.AddWithValue("@soDT", guna2TextBox10.Text);
            command.Parameters.AddWithValue("@diaC", guna2TextBox9.Text);
            command.Parameters.AddWithValue("@ngheN", guna2TextBox8.Text);
            command.Parameters.AddWithValue("@cccd", cccd);

            try
            {
                connection.Open();
                int run = command.ExecuteNonQuery();

                if (run > 0)
                {
                    MessageBox.Show("Sua thanh cong");
                }
                else MessageBox.Show("Chua duoc sua");
            }
            catch (Exception ex) { MessageBox.Show("lỗi" + ex.Message); }

            this.khachThueTableAdapter3.Fill(this.qLNTDataSet27.KhachThue);
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow dongdachon = guna2DataGridView1.Rows[e.RowIndex];
            guna2TextBox10.Text = dongdachon.Cells[4].Value.ToString();
            guna2TextBox9.Text = dongdachon.Cells[2].Value.ToString();
            guna2TextBox8.Text = dongdachon.Cells[5].Value.ToString();
            guna2TextBox12.Text = dongdachon.Cells[3].Value.ToString();
            guna2TextBox13.Text = dongdachon.Cells[1].Value.ToString();
            cccd = Convert.ToInt32(dongdachon.Cells[0].Value.ToString());
        }

        private void guna2CircleButton6_Click(object sender, EventArgs e)
        {
            panel1.Hide();
        }
    }
}
