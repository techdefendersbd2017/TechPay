using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using TechDefenderSbd_HRM.Connection;

namespace TechDefenderSbd_HRM.Attendance
{
    public partial class Late_Permition_Entry : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        string User_ID;

        public Late_Permition_Entry(string user)
        {
            InitializeComponent();
            User_ID = user;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker1.Text + "' And att_status='Late' order By Work_date asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Please Check You ID No", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Emp_Late_permition";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_no", SqlDbType.BigInt);
                            cmd.Parameters["@ID_no"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@Work_Date", SqlDbType.DateTime);
                            cmd.Parameters["@Work_Date"].Value = dateTimePicker1.Text;
                            cmd.Parameters.Add("@Note", SqlDbType.VarChar);
                            cmd.Parameters["@Note"].Value = textBox2.Text;
                            cmd.Parameters.Add("@user_ID", SqlDbType.BigInt);
                            cmd.Parameters["@user_ID"].Value = User_ID;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Save Successful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Emp_Late_permition_Delete";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_no", SqlDbType.BigInt);
                            cmd.Parameters["@ID_no"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@Work_Date", SqlDbType.DateTime);
                            cmd.Parameters["@Work_Date"].Value = dateTimePicker1.Text;
                            cmd.Parameters.Add("@Note", SqlDbType.VarChar);
                            cmd.Parameters["@Note"].Value = textBox2.Text;
                            cmd.Parameters.Add("@user_ID", SqlDbType.BigInt);
                            cmd.Parameters["@user_ID"].Value = User_ID;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Delete Successful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
