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
    public partial class Late_Entry_Approval : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Late_Entry_Approval(string user_ID)
        {
            InitializeComponent();
            label1.Text = user_ID;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Pending")
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation,Department,Section,User_Name,Posisition,Note,Entry_Date_time,org_in_time,org_out_time,Work_Date,Early_Parmition_status FROM View_Late_Permission where ID_no in(" + textBox1.Text + ") and [Early_Parmition_status]=0 and [Work_Date] between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        row.Cells[Column1.Name].Value = true;
                    }
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation,Department,Section,User_Name,Posisition,Note,Entry_Date_time,org_in_time,org_out_time,Work_Date,Early_Parmition_status FROM View_Late_Permission where [Early_Parmition_status]=0 and [Work_Date] between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            if (comboBox1.Text == "Approved")
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation,Department,Section,User_Name,Posisition,Note,Entry_Date_time,org_in_time,org_out_time,Work_Date,Early_Parmition_status FROM View_Late_Permission where ID_no in(" + textBox1.Text + ") and [Early_Parmition_status]=1 and [Work_Date] between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        row.Cells[Column1.Name].Value = true;
                    }
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation,Department,Section,User_Name,Posisition,Note,Entry_Date_time,org_in_time,org_out_time,Work_Date,Early_Parmition_status FROM View_Late_Permission where [Early_Parmition_status]=1 and [Work_Date] between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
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
                            String sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Late_Permission_Approval";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@ID_no", SqlDbType.BigInt);
                            cmd.Parameters["@ID_no"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@Work_Date", SqlDbType.DateTime);
                            cmd.Parameters["@Work_Date"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@Operation", SqlDbType.VarChar);
                            cmd.Parameters["@Operation"].Value = button2.Text;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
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
                            String sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Late_Permission_Approval";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@ID_no", SqlDbType.BigInt);
                            cmd.Parameters["@ID_no"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@Work_Date", SqlDbType.DateTime);
                            cmd.Parameters["@Work_Date"].Value = Convert.ToInt32(row.Cells[2].Value);

                            cmd.Parameters.Add("@Operation", SqlDbType.VarChar);
                            cmd.Parameters["@Operation"].Value = button2.Text;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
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
                            String sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Late_Permission_Approval";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@ID_no", SqlDbType.BigInt);
                            cmd.Parameters["@ID_no"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@Work_Date", SqlDbType.DateTime);
                            cmd.Parameters["@Work_Date"].Value = Convert.ToInt32(row.Cells[2].Value);

                            cmd.Parameters.Add("@Operation", SqlDbType.VarChar);
                            cmd.Parameters["@Operation"].Value = button2.Text;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
