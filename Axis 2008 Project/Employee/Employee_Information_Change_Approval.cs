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

namespace TechDefenderSbd_HRM.Employee
{
    public partial class Employee_Information_Change_Approval : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Employee_Information_Change_Approval()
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
                string query = "SELECT [ID_no],[Name],[Joining_Date],[Effective_Date],[Catagory_Name],[New_Catagory_Name],[Desigation_name],[New_Desigation_name],[Department_Name],[New_Department_Name],[Section_Name],[New_Section_Name],[Line_Name],[New_Line_Name],[Auto_no],[Open_Status] FROM [View_Employee_Information_Change_New] where ID_no in (" + textBox1.Text + ") and [Open_Status]='Open'order by [Effective_Date] Desc";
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
                string query = "SELECT [ID_no],[Name],[Joining_Date],[Effective_Date],[Catagory_Name],[New_Catagory_Name],[Desigation_name],[New_Desigation_name],[Department_Name],[New_Department_Name],[Section_Name],[New_Section_Name],[Line_Name],[New_Line_Name],[Auto_no],[Open_Status] FROM [View_Employee_Information_Change_New] where  [Open_Status]='Open'  order by [Effective_Date] Desc";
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
                        cmd.CommandText = "PRo_Employee_Information_Change_Confirm";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Employee Information Change Successful.", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT [ID_no],[Name],[Joining_Date],[Effective_Date],[Catagory_Name],[New_Catagory_Name],[Desigation_name],[New_Desigation_name],[Department_Name],[New_Department_Name],[Section_Name],[New_Section_Name],[Line_Name],[New_Line_Name],[Auto_no],[Open_Status] FROM [View_Employee_Information_Change_New] where  [Open_Status]='Open'  order by [Effective_Date] Desc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void button3_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "PRo_Employee_Information_Change_Delete";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Employee Information Change Successful.", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT [ID_no],[Name],[Joining_Date],[Effective_Date],[Catagory_Name],[New_Catagory_Name],[Desigation_name],[New_Desigation_name],[Department_Name],[New_Department_Name],[Section_Name],[New_Section_Name],[Line_Name],[New_Line_Name],[Auto_no],[Open_Status] FROM [View_Employee_Information_Change_New] where  [Open_Status]='Open'  order by [Effective_Date] Desc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void Employee_Information_Change_Approval_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
        }
    }
}
