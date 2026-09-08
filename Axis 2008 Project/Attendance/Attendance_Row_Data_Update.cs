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

namespace TechDefenderSbd_HRM.Attendance
{
    public partial class Attendance_Row_Data_Update : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Attendance_Row_Data_Update()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Raw_Data_Upadate";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                        cmd.Parameters.Add("@work_date", SqlDbType.DateTime);
                        cmd.Parameters["@work_date"].Value = dateTimePicker1.Text;
                        cmd.Parameters.Add("@till_Date", SqlDbType.DateTime);
                        cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;
                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                if (exex > 0)
                {
                    MessageBox.Show("Selected Update Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Please Select Employee", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT * FROM View_Row_Data_Update_Date_Wise_List where work_Date Between'" + dateTimePicker1.Text + "'and '" + dateTimePicker2.Text + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            else
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no, Name, Designation, Emp_no,Resign_Status,Resign_Date FROM View_Emp where ID_no in(" + textBox1.Text + ")";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }
    }
}
