using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using TechDefenderSbd_HRM.Connection;
using TechDefenderSbd_HRM.View;

namespace TechDefenderSbd_HRM
{
    public partial class Lefty_Letter_Issue : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Lefty_Letter_Issue()
        {
            InitializeComponent();
        }

        private void Lefty_Letter_Issue_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            //============================1st Letter Data Load=================
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation,Section,Absent_Date FROM Employee_View_For_Letter where Resign_Status in('Lefty')and Fast=0";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            //============================2nd Letter Data Load=================
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation,Section,Letter_issue_Date FROM Employee_View_For_Letter where Resign_Status in('Lefty')and Fast=1 and secend not in(1)";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
            //============================3rd Letter Data Load=================
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation,Section,Letter_issue_Date,Secend_Later_Date FROM Employee_View_For_Letter where Resign_Status in('Lefty')and Fast=1 and secend=1 and Thard not in(1)";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView3.DataSource = dt;
            }
            //============================Complet Letter Data Load=================
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation,Section,Letter_issue_Date,Secend_Later_Date,Thard_Date FROM Employee_View_For_Letter where Resign_Status in('Lefty')and Fast=1";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView5.DataSource = dt;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            if (textBox1.Text!="")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation,Section,Absent_Date FROM Employee_View_For_Letter where Resign_Status in('Lefty')and Fast=0 and ID_no in(" + textBox1 .Text+ ")";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void button33_Click(object sender, EventArgs e)
        {
            try
            {
                int exex = 0;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    string s = Convert.ToString(row.Cells[0].Value);
                    if (s == "True")
                    {
                        con = conn.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_B_Later_1st";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@id_no", SqlDbType.BigInt);
                        cmd.Parameters["@id_no"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Letter_issue_Date", SqlDbType.Date);
                        cmd.Parameters["@Letter_issue_Date"].Value = dateTimePicker1.Text;

                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Letter generated successfully.", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }            
        }

        private void button28_Click(object sender, EventArgs e)
        {
            try
            {
                int exex = 0;
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    string s = Convert.ToString(row.Cells[0].Value);
                    if (s == "True")
                    {
                        con = conn.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_B_Later_2nd";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@id_no", SqlDbType.BigInt);
                        cmd.Parameters["@id_no"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Secend_Later_Date", SqlDbType.Date);
                        cmd.Parameters["@Secend_Later_Date"].Value = dateTimePicker1.Text;

                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Letter generated successfully.", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation,Section,Letter_issue_Date FROM Employee_View_For_Letter where Resign_Status in('Lefty')and Fast=1 and secend not in(1)and ID_no in(" + textBox1.Text + ")";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void button30_Click(object sender, EventArgs e)
        {
            try
            {
                int exex = 0;
                foreach (DataGridViewRow row in dataGridView3.Rows)
                {
                    string s = Convert.ToString(row.Cells[0].Value);
                    if (s == "True")
                    {
                        con = conn.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_B_Later_3rd";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@id_no", SqlDbType.BigInt);
                        cmd.Parameters["@id_no"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Thard_Date", SqlDbType.Date);
                        cmd.Parameters["@Thard_Date"].Value = dateTimePicker1.Text;

                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Letter generated successfully.", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            //============================3rd Letter Data Load=================
            if(textBox1.Text!="")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation,Section,Letter_issue_Date,Secend_Later_Date FROM Employee_View_For_Letter where Resign_Status in('Lefty')and Fast=1 and secend=1 and Thard not in(1)and ID_no in(" + textBox1.Text + ")";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView3.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                prm = "and Letter_issue_Date='" + dateTimePicker2.Text + "' and [Fast]=1";
                reportName = "Fast_Latter";
            }
            else
            {
                prm = "and id_no='" + textBox1.Text + "'";
                reportName = "Fast_Latter";
            }
            Latter_View rptview = new Latter_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized; 
        }

        private void button10_Click(object sender, EventArgs e)
        {
            {
                if (textBox2.Text == "")
                {
                    prm = "and Secend_Later_Date='" + dateTimePicker3.Text + "' and [secend]=1";
                    reportName = "Secend_Latter";
                }
                else
                {
                    prm = "and id_no='" + textBox2.Text + "'";
                    reportName = "Secend_Latter";
                }
            }
            Latter_View rptview = new Latter_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized; 
        }

        private void button29_Click(object sender, EventArgs e)
        {
            {
                if (textBox3.Text == "")
                {
                    prm = "and Thard_Date='" + dateTimePicker3.Text + "' and Thard=1";
                    reportName = "Thard_Latter";
                }
                else
                {
                    prm = "and id_no='" + textBox3.Text + "'";
                    reportName = "Thard_Latter";
                }
            }
            Latter_View rptview = new Latter_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized; 
        }

        private void button19_Click(object sender, EventArgs e)
        {

        }
    }
}
