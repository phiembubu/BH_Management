using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BLL;
using System.Data.SqlClient;
using System.Collections;
using System.Xml.Linq;
namespace BH_Management
{
    public partial class fPhong : Form
    {
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=QLNT;Integrated Security=True";
        string them = "INSERT INTO ThuePhong (tenPhong, tenKhach, ngayVao,ngayTra,CCCD) VALUES (@tenP, @tenK,@ngayT,@ngayKT, @CCCD)";
        string sua = "UPDATE ThuePhong SET tenPhong=@tenP, tenKhach=@tenK, ngayVao=@ngayT,ngayTra=@ngayKT,CCCD= @CCCD WHERE idThue = @id";
        string xoa = "Delete From ThuePhong WHERE idThue = @id";
        string themP = "INSERT INTO Phong (tenPhong, giaPhong) VALUES (@tenP, @giaP)";

        PhongBLL phongBLL = new PhongBLL();
        PhongDTO phongDTO = new PhongDTO();
        int id;

        public fPhong()
        {
            InitializeComponent();
            guna2Panel1.Hide();
            pnthem.Hide();
            pnXemdanhSachP.Hide();
            pnsua.Hide();
            guna2DataGridView1.SendToBack();
        }

        private void pnADDPhog_Click(object sender, EventArgs e)
        {
            guna2Panel1.Show();
            //phongDTO.TenPhong = comboBox1.Text;
            ////phongDTO.GiaPhong = Convert.ToInt32(guna2TextBox4.Text);
            //phongDTO.TenKhach = guna2TextBox7.Text;
            //phongDTO.TienNo = Convert.ToInt32(guna2TextBox6.Text);
            //phongDTO.NgayThue = guna2DateTimePicker1.Value;
            //phongDTO.NgayTra = guna2DateTimePicker2.Value;
            //phongDTO.Cccd = Convert.ToInt64(guna2TextBox7.Text);
            //string get = phongBLL.suapbll(phongDTO, id);
            //switch (get)
            //{

            //    case "requeid_tenphong":
            //        MessageBox.Show("Ten phong khong duoc trong");
            //        return;
            //    case "requeid_giaphong":
            //        MessageBox.Show("Gia phong khong duoc trong");
            //        return;
            //}
            //MessageBox.Show(get);
            //this.danhSPTableAdapter2.Fill(this.qLNTDataSet17.DanhSP);
        }






        private void fPhong_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'tenphong.Phong' table. You can move, or remove it, as needed.
            this.phongTableAdapter5.Fill(this.tenphong.Phong);
            // TODO: This line of code loads data into the 'qLNTDataSet34.Phong' table. You can move, or remove it, as needed.
            this.phongTableAdapter4.Fill(this.qLNTDataSet34.Phong);
            // TODO: This line of code loads data into the 'qLNTDataSet30.ThuePhong' table. You can move, or remove it, as needed.
            this.thuePhongTableAdapter3.Fill(this.qLNTDataSet30.ThuePhong);
            // TODO: This line of code loads data into the 'qLNTDataSet29.Phong' table. You can move, or remove it, as needed.
            this.phongTableAdapter3.Fill(this.qLNTDataSet29.Phong);



        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            pnXemdanhSachP.Show();
            this.phongTableAdapter3.Fill(this.qLNTDataSet29.Phong);

        }



        private void guna2CircleButton6_Click_1(object sender, EventArgs e)
        {
            pnthem.Hide();
        }

        private void guna2CircleButton2_Click_1(object sender, EventArgs e)
        {
            guna2Panel1.Hide();
        }

        private void btThemPhong_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(themP, connection);
            if (guna2TextBox2.Text == "" || guna2TextBox3.Text == "")
            {
                MessageBox.Show("Thong Tin Khong Duoc Trong");
                return;
            }
            // them cac tham so
            command.Parameters.AddWithValue("@tenP", guna2TextBox2.Text);
            command.Parameters.AddWithValue("@giaP", guna2TextBox3.Text);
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



        }

        private void guna2CircleButton7_Click_1(object sender, EventArgs e)
        {
            pnXemdanhSachP.Hide();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(them, connection);
            if (comboBox1.Text == "" || guna2TextBox7.Text == "" || guna2TextBox4.Text == "" || guna2DateTimePicker1.Text == "" || guna2DateTimePicker2.Text == "")
            {
                MessageBox.Show("Các thông tin không được trống");
                return;
            }
            // Thêm các tham số
            command.Parameters.AddWithValue("@tenP", comboBox1.Text);
            command.Parameters.AddWithValue("@CCCD", guna2TextBox7.Text);
            command.Parameters.AddWithValue("@tenK", guna2TextBox4.Text);
            command.Parameters.AddWithValue("@ngayT", guna2DateTimePicker1.Text);
            command.Parameters.AddWithValue("@ngayKT", guna2DateTimePicker2.Text);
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

            this.thuePhongTableAdapter3.Fill(this.qLNTDataSet30.ThuePhong);




        }

        private void guna2DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                //guna2TextBox5.Text = guna2DataGridView1.SelectedCells[1].Value.ToString();
                //id = Convert.ToInt32(guna2DataGridView1.SelectedCells[0].Value.ToString());
                //guna2TextBox4.Text = guna2DataGridView1.SelectedCells[2].Value.ToString();
                //guna2TextBox7.Text = guna2DataGridView1.SelectedCells[4].Value.ToString();
                //guna2TextBox6.Text = guna2DataGridView1.SelectedCells[3].Value.ToString();

            }
            catch (Exception ex) { }

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string id = guna2DataGridView1.SelectedCells[0].Value.ToString();
            //phongBLL.xoapBLL(id);
            MessageBox.Show("Xoa thanh cong");
            this.danhSPTableAdapter2.Fill(this.qLNTDataSet17.DanhSP);
        }

        private void fillByToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.phongTableAdapter.FillBy(this.qLNTDataSet8.Phong);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void fillByToolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                this.phongTableAdapter.FillBy(this.qLNTDataSet8.Phong);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void fillBy1ToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.phongTableAdapter.FillBy1(this.qLNTDataSet8.Phong);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void fillByToolStripButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                this.phongTableAdapter1.FillBy(this.qLNTDataSet9.Phong);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CircleButton10_Click(object sender, EventArgs e)
        {
            pnsua.Show();

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            pnthem.Show();

        }



        private void guna2DataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow dongdachon = guna2DataGridView1.Rows[e.RowIndex];
            comboBox2.Text = dongdachon.Cells[1].Value.ToString();
            guna2TextBox5.Text = dongdachon.Cells[3].Value.ToString();
            guna2TextBox6.Text = dongdachon.Cells[6].Value.ToString();
            guna2DateTimePicker4.Text = dongdachon.Cells[4].Value.ToString();
            guna2DateTimePicker3.Text = dongdachon.Cells[5].Value.ToString();
            id = Convert.ToInt32(dongdachon.Cells[0].Value.ToString());
        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(sua, connection);
            if (comboBox2.Text == "" || guna2TextBox6.Text == "" || guna2TextBox5.Text == "" || guna2DateTimePicker4.Text == "" || guna2DateTimePicker3.Text == "")
            {
                MessageBox.Show("Các thông tin không được trống");
                return;
            }
            // Thêm các tham số
            command.Parameters.AddWithValue("@tenP", comboBox2.Text);
            command.Parameters.AddWithValue("@CCCD", guna2TextBox6.Text);
            command.Parameters.AddWithValue("@tenK", guna2TextBox5.Text);
            command.Parameters.AddWithValue("@ngayT", guna2DateTimePicker4.Text);
            command.Parameters.AddWithValue("@ngayKT", guna2DateTimePicker3.Text);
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

            this.thuePhongTableAdapter3.Fill(this.qLNTDataSet30.ThuePhong);
        }

        private void guna2CircleButton14_Click(object sender, EventArgs e)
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

            this.thuePhongTableAdapter3.Fill(this.qLNTDataSet30.ThuePhong);
        }

        private void guna2CircleButton13_Click(object sender, EventArgs e)
        {
            pnsua.Hide();
        }
    }
}

