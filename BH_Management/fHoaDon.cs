using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;
using Guna.UI2.WinForms;
using System.Collections;
using System.Data.SqlClient;
namespace BH_Management
{
    public partial class fHoaDon : Form
    {
        int tiendien, tiennuoc, tienwifi,mhd;
        string ngay;
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=QLNT;Integrated Security=True";
        string them = "INSERT INTO HoaDon (tenPhong, ngayLap, tongTien) VALUES (@tenP, @ngayL,@tongT)";
        string sua = "UPDATE HoaDon SET tenPhong=@tenP, ngayLap=@ngayL, tongTien=@tongT WHERE maHoaDon = @id";
        string xoa = "Delete From HoaDon WHERE maHoaDon = @id";
        string themP = "INSERT INTO Phong (tenPhong, giaPhong) VALUES (@tenP, @giaP)";
        int id;
        public fHoaDon()
        {
            InitializeComponent();
            pnAddhoaDon.Hide();
            panel1.Hide();
            ngay = dateTimePicker1.Value.ToLongDateString();

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {


           pnAddhoaDon.Show();
        }

        private void guna2ComboBox1_SelectedValueChanged(object sender, EventArgs e)
        {

            
            //guna2TextBox5.Text = tien[0];
            //guna2TextBox1.Text = tien[1];
            //guna2TextBox2.Text = tien[2];
            //tiendien = Convert.ToInt32(tien[0]);
            //tiennuoc = Convert.ToInt32(tien[1]);
            //tienwifi = Convert.ToInt32(tien[2]);
            int sum = tiendien+tiennuoc+tienwifi;
            guna2TextBox4.Text = sum.ToString();

        }

        private void themHD(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(them, connection);
            if (comboBox1.Text == "" || guna2DateTimePicker1.Text == "" || guna2TextBox1.Text == "" || guna2TextBox2.Text == "" || guna2TextBox3.Text == "" || guna2TextBox4.Text == "")
            {
                MessageBox.Show("Thong Tin Khong Duoc Trong");
                return;
            }
            // them cac tham so
            command.Parameters.AddWithValue("@tenP", comboBox1.Text);
            command.Parameters.AddWithValue("@ngayL", guna2DateTimePicker1.Text);
            int tongT = Convert.ToInt32(guna2TextBox1.Text) + Convert.ToInt32(guna2TextBox2.Text) + Convert.ToInt32(guna2TextBox3.Text) + Convert.ToInt32(guna2TextBox4.Text);
            command.Parameters.AddWithValue("@tongT", tongT);
           
            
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
            this.hoaDonTableAdapter4.Fill(this.hoaDon._HoaDon);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (guna2TextBox4.Text == "")
                guna2TextBox4.Text = "0";
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(xoa, connection);
            command.Parameters.AddWithValue("@id", id);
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
            this.hoaDonTableAdapter4.Fill(this.hoaDon._HoaDon);

        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(sua, connection);
            if (comboBox2.Text == "" || guna2DateTimePicker2.Text == "" || guna2TextBox6.Text == "" )
            {
                MessageBox.Show("Các thông tin không được trống");
                return;
            }
            // them cac tham so
            command.Parameters.AddWithValue("@tenP", comboBox2.Text);
            command.Parameters.AddWithValue("@ngayL", guna2DateTimePicker2.Text);
            command.Parameters.AddWithValue("@tongT", guna2TextBox6.Text);
            command.Parameters.AddWithValue("@id", id);
            try
            {
                connection.Open();
                int run = command.ExecuteNonQuery();
                if (run > 0)
                {
                    MessageBox.Show("sua thanh cong");
                }
                else MessageBox.Show("Chua duoc sua");
            }
            catch (Exception ex) { MessageBox.Show("lỗi" + ex.Message); }

            this.hoaDonTableAdapter4.Fill(this.hoaDon._HoaDon);
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow dongdachon = guna2DataGridView1.Rows[e.RowIndex];
            comboBox2.Text = dongdachon.Cells[0].Value.ToString();
            guna2DateTimePicker2.Text = dongdachon.Cells[1].Value.ToString();
            guna2TextBox6.Text = dongdachon.Cells[2].Value.ToString();
            id = Convert.ToInt32(dongdachon.Cells[4].Value.ToString());
        }

        private void guna2CircleButton6_Click(object sender, EventArgs e)
        {
            panel1.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            panel1.Show();
        }

        private void guna2CircleButton2_Click_1(object sender, EventArgs e)
        {
            pnAddhoaDon.Hide();
        }

        private void fHoaDon_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'qLNTDataSet35.Phong' table. You can move, or remove it, as needed.
            this.phongTableAdapter.Fill(this.qLNTDataSet35.Phong);
            // TODO: This line of code loads data into the 'hoaDon._HoaDon' table. You can move, or remove it, as needed.
            this.hoaDonTableAdapter4.Fill(this.hoaDon._HoaDon);
            

        }
    }
}
