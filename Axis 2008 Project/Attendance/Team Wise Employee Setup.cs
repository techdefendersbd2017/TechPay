using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TechDefenderSbd_HRM.Connection;

namespace TechDefenderSbd_HRM.Attendance
{
    public partial class Team_Wise_Employee_Setup : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;
        public Team_Wise_Employee_Setup()
        {
            InitializeComponent();
        }

        private void Team_Wise_Employee_Setup_Load(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Team_Information";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Team_Name";
                comboBox1.ValueMember = "Team_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox1.Text + ")";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Please Input Employee ID No", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void button2_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Employee_Wise_Team_Information";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);

                        cmd.Parameters.Add("@Team_ID", SqlDbType.BigInt);
                        cmd.Parameters["@Team_ID"].Value = comboBox1.SelectedValue;
                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                if (exex > 0)
                {
                    MessageBox.Show("Add Successful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void button3_Click(object sender, EventArgs e)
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

        private void button5_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Employee_Wise_Team_Information_Remove";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);

                        cmd.Parameters.Add("@Team_ID", SqlDbType.BigInt);
                        cmd.Parameters["@Team_ID"].Value = comboBox1.SelectedValue;
                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                if (exex > 0)
                {
                    MessageBox.Show("Remove Successful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}
