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
using Guna.UI2.WinForms;
using Microsoft.ReportingServices.Diagnostics.Internal;

namespace BH_Management
{
    public partial class fdichVu : Form
    {
        int sodiencu, sodienmoi;
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=QLNT;Integrated Security=True";
        string them = "INSERT INTO ChiTietDV (idThue,tenPhong,chiSoDienCu, chiSoDienMoi, tienDien, tienNuoc,tienWifi,soNguoiSuDung,ngayLap) VALUES (@idT,@tenP,@csdc,@csdm,@tienD,@tienN,@tienWF,@soND,@ngayL)";
        string sua = "UPDATE ChiTietDV SET idThue=@idT, tenPhong=@tenP, chiSoDienCu=@csdc, chiSoDienMoi=@csdm, tienDien=@tienD, tienNuoc=@tienN, tienWifi=@tienWF, soNguoiSuDung=@soND, ngayLap=@ngayL WHERE idDV = @idDV";
        string xoa = "Delete From ChiTietDV WHERE idDV = @idDV";
        string themP = "INSERT INTO Phong (tenPhong, giaPhong) VALUES (@tenP, @giaP)";
        string layID = "SELECT idThue FROM ThuePhong Where tenPhong = @tenP";
        double tiendien;
        int id;
        int idDV;
        public fdichVu()
        {
            InitializeComponent();
            pnThemDV.Hide();
            timer1.Start();
            panel1.Hide();

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            pnThemDV.Show();
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand layid = new SqlCommand(layID, connection);
            connection.Open();
            layid.Parameters.AddWithValue("@tenP", comboBox1.Text);
            object idThue = layid.ExecuteScalar();
            id = Convert.ToInt32(idThue.ToString());
        }

        private void guna2CircleButton2_Click(object sender, EventArgs e)
        {
            pnThemDV.Hide();
        }

        private void fdichVu_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'qLNTDataSet37.ThuePhong' table. You can move, or remove it, as needed.
            this.thuePhongTableAdapter.Fill(this.qLNTDataSet37.ThuePhong);

            // TODO: This line of code loads data into the 'qLNTDataSet36.ChiTietDV' table. You can move, or remove it, as needed.
            this.chiTietDVTableAdapter4.Fill(this.qLNTDataSet36.ChiTietDV);
            // TODO: This line of code loads data into the 'qLNTDataSet31.ChiTietDV' table. You can move, or remove it, as needed.
            this.chiTietDVTableAdapter3.Fill(this.qLNTDataSet31.ChiTietDV);

            // TODO: This line of code loads data into the 'qLNTDataSet5.ChiTietDV' table. You can move, or remove it, as needed.
            //this.chiTietDVTableAdapter.Fill(this.qLNTDataSet5.ChiTietDV);

        }


        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                 sodiencu = Convert.ToInt32(guna2TextBox2.Text);
                 sodienmoi = Convert.ToInt32(guna2TextBox4.Text);
                tiendien = (sodienmoi - sodiencu) * 3.500;
            }
            catch { }
        }
        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {
            try
            {
                 sodiencu = Convert.ToInt32(guna2TextBox2.Text);
                 sodienmoi = Convert.ToInt32(guna2TextBox4.Text);
                tiendien = (sodienmoi - sodiencu) * 3.500;
            }
            catch { }
        }

        private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            layIDThue();
        }
        void layIDThue()
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand layid = new SqlCommand(layID, connection);
            connection.Open();
            layid.Parameters.AddWithValue("@tenP", comboBox1.Text);
            try
            {
                if (comboBox1.Text != "")
                {
                    object idThue = layid.ExecuteScalar();
                    id = Convert.ToInt32(idThue.ToString());

                }
            }catch(Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            panel1.Show();
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow dongdachon = guna2DataGridView1.Rows[e.RowIndex];
            comboBox2.Text = dongdachon.Cells[2].Value.ToString();
            guna2TextBox10.Text = dongdachon.Cells[3].Value.ToString();
            guna2TextBox9.Text = dongdachon.Cells[4].Value.ToString();
            guna2TextBox8.Text = dongdachon.Cells[6].Value.ToString();
            guna2TextBox7.Text =dongdachon.Cells[7].Value.ToString();
            guna2TextBox1.Text =dongdachon.Cells[8].Value.ToString();
            dateTimePicker3.Text = dongdachon.Cells[9].Value.ToString();
            id = Convert.ToInt32(dongdachon.Cells[1].Value.ToString());
            idDV = Convert.ToInt32(dongdachon.Cells[0].Value.ToString());
        }

        private void guna2CircleButton6_Click(object sender, EventArgs e)
        {
            panel1.Hide();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(sua, connection);

            if (comboBox2.Text == "" || guna2TextBox10.Text == "" || guna2TextBox9.Text == ""  || guna2TextBox8.Text == "" || guna2TextBox7.Text == "" || guna2TextBox1.Text == "" || dateTimePicker3.Text == "" )
            {
                MessageBox.Show("Các thông tin không được trống");
                return;
            }
            // Thêm các tham số
            command.Parameters.AddWithValue("@tenP", comboBox2.Text);
            command.Parameters.AddWithValue("@csdc", guna2TextBox10.Text);
            command.Parameters.AddWithValue("@csdm", guna2TextBox9.Text);
            command.Parameters.AddWithValue("@tienD", tiendien);
            command.Parameters.AddWithValue("@tienN", guna2TextBox8.Text);
            command.Parameters.AddWithValue("@tienWF", guna2TextBox7.Text);
            command.Parameters.AddWithValue("@soND", guna2TextBox1.Text);
            command.Parameters.AddWithValue("@ngayL", dateTimePicker3.Text);
            command.Parameters.AddWithValue("@idDV", idDV);
            command.Parameters.AddWithValue("@idT", id);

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

            this.chiTietDVTableAdapter4.Fill(this.qLNTDataSet36.ChiTietDV);
        }

        private void guna2TextBox10_TextChanged(object sender, EventArgs e)
        {
            try
            {
                sodiencu = Convert.ToInt32(guna2TextBox10.Text);
                sodienmoi = Convert.ToInt32(guna2TextBox9.Text);
                tiendien = (sodienmoi - sodiencu) * 3.500;
            }
            catch { }
        }

        private void guna2TextBox9_TextChanged(object sender, EventArgs e)
        {
            try
            {
                sodiencu = Convert.ToInt32(guna2TextBox10.Text);
                sodienmoi = Convert.ToInt32(guna2TextBox9.Text);
                tiendien = (sodienmoi - sodiencu) * 3.500;
            }
            catch { }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(xoa, connection);
            command.Parameters.AddWithValue("@idDV", idDV);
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
            this.chiTietDVTableAdapter4.Fill(this.qLNTDataSet36.ChiTietDV);
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(them, connection);
            
            if (comboBox1.Text == "" || guna2TextBox3.Text == "" || guna2TextBox5.Text == "" || guna2TextBox6.Text == "" || guna2TextBox3.Text == "" || guna2TextBox5.Text == "")
            {
                MessageBox.Show("Các thông tin không được trống");
                return;
            }
            // Thêm các tham số
            command.Parameters.AddWithValue("@tenP", comboBox1.Text);
            command.Parameters.AddWithValue("@csdc", guna2TextBox2.Text);
            command.Parameters.AddWithValue("@csdm", guna2TextBox4.Text);
            command.Parameters.AddWithValue("@tienD", tiendien);
            command.Parameters.AddWithValue("@tienN", guna2TextBox3.Text);
            command.Parameters.AddWithValue("@tienWF", guna2TextBox5.Text);
            command.Parameters.AddWithValue("@soND", guna2TextBox6.Text);
            command.Parameters.AddWithValue("@ngayL", dateTimePicker2.Text);
            command.Parameters.AddWithValue("@idT", id);
            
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

            this.chiTietDVTableAdapter4.Fill(this.qLNTDataSet36.ChiTietDV);
        }
    }
}
