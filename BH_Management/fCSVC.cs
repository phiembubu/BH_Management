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
using Guna.UI2.WinForms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BH_Management
{


    public partial class fCSVC : Form
    {
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=QLNT;Integrated Security=True";
        string them = "INSERT INTO CSVC (tenCSVC,tenPhong,tinhTrangCSVC) VALUES (@tenCSVC,@tenP,@tinhT)";
        string sua = "UPDATE CSVC SET  tenCSVC=@tenCSVC, tenPhong=@tenP, tinhTrangCSVC=@tinhT WHERE IDCSVC = @idcsvc";
        string xoa = "Delete From CSVC WHERE IDCSVC = @idcsvc";
        string idcsvc;
        public object SelectedCells { get; private set; }

        public fCSVC()
        {
            InitializeComponent();
            pnCSVC.Hide();
            panel1.Hide();

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            pnCSVC.Show();
        }

        private void guna2CircleButton2_Click(object sender, EventArgs e)
        {
            pnCSVC.Hide();
        }

        private void fCSVC_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'qLNTDataSet38.ThuePhong' table. You can move, or remove it, as needed.
            this.thuePhongTableAdapter.Fill(this.qLNTDataSet38.ThuePhong);
            // TODO: This line of code loads data into the 'qLNTDataSet32.CSVC' table. You can move, or remove it, as needed.
            this.cSVCTableAdapter5.Fill(this.qLNTDataSet32.CSVC);

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {


            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(them, connection);

            if (guna2TextBox2.Text == "" || guna2TextBox4.Text == "" || comboBox1.Text == "")
            {
                MessageBox.Show("Các thông tin không được trống");
                return;
            }
            // Thêm các tham số
            command.Parameters.AddWithValue("@tenP", comboBox1.Text);
            command.Parameters.AddWithValue("@tenCSVC", guna2TextBox2.Text);
            command.Parameters.AddWithValue("@tinhT", guna2TextBox4.Text);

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
            this.cSVCTableAdapter5.Fill(this.qLNTDataSet32.CSVC);
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            panel1.Show();
            

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(xoa, connection);
            command.Parameters.AddWithValue("@idcsvc", idcsvc);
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
            this.cSVCTableAdapter5.Fill(this.qLNTDataSet32.CSVC);
        }

        private void guna2CircleButton6_Click(object sender, EventArgs e)
        {
            panel1.Hide();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(sua, connection);

            if (comboBox2.Text == "" || guna2TextBox5.Text == "" || guna2TextBox3.Text == "")
            {
                MessageBox.Show("Các thông tin không được trống");
                return;
            }
            
            // Thêm các tham số
            command.Parameters.AddWithValue("@tenP", comboBox2.Text);
            command.Parameters.AddWithValue("@tenCSVC", guna2TextBox5.Text);
            command.Parameters.AddWithValue("@tinhT", guna2TextBox3.Text);
            command.Parameters.AddWithValue("@idcsvc", idcsvc);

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
            this.cSVCTableAdapter5.Fill(this.qLNTDataSet32.CSVC);
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow dongdachon = guna2DataGridView1.Rows[e.RowIndex];
            comboBox2.Text = dongdachon.Cells[2].Value.ToString();
            guna2TextBox5.Text = dongdachon.Cells[1].Value.ToString();
            guna2TextBox3.Text = dongdachon.Cells[3].Value.ToString();
            idcsvc = dongdachon.Cells[0].Value.ToString();
           
            
            
        }
    }
}
