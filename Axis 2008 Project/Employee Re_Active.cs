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

namespace TechDefenderSbd_HRM
{
    public partial class Employee_Re_Active : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Employee_Re_Active()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "Select * FROM View_Seperation_Employee where ID_no in (" + textBox1.Text + ") order by [Resign_Date] Desc";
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
                string query = "Select * FROM View_Seperation_Employee  order by [Resign_Date] Desc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }

        }

        private void Employee_Re_Active_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false; 
            
            DataTable dt = null;
            dt = new DataTable();
            con = conn.openConnection();
            string query = "Select * FROM View_Seperation_Employee where [Separtation_Status] = 'Confirm' order by [Resign_Date] Desc";
            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            adpt.Fill(dt);
            con.Close();
            dataGridView1.DataSource = dt;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            try
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    string s = Convert.ToString(row.Cells[0].Value);
                    if (s == "True")
                    {
                        con = conn.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_Employee_Re_Active";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Re_Active_Date", SqlDbType.Date);
                        cmd.Parameters["@Re_Active_Date"].Value = dateTimePicker1.Text;

                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Save Successfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
