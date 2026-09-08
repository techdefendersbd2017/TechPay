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
    public partial class Attendance_Delete_Approval : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Attendance_Delete_Approval(string user_ID)
        {
            InitializeComponent();
            label1.Text = user_ID;
        }

        private void Attendance_Delete_Approval_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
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
                    string query = "SELECT Entry_no,ID_no,Name,Designation,Department,Section,Work_Date,Punch_Time,Operation_Status,User_Name,Posisition,Entry_Datetime FROM View_Manual_Attendance_Data_Delete_History where ID_no in(" + textBox1.Text + ") and [Operation_Status]=0 and [Work_Date] between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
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
                    string query = "SELECT Entry_no,ID_no,Name,Designation,Department,Section,Work_Date,Punch_Time,Operation_Status,User_Name,Posisition,Entry_Datetime FROM View_Manual_Attendance_Data_Delete_History where [Operation_Status]=0 and [Work_Date] between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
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
                    string query = "SELECT Entry_no,ID_no,Name,Designation,Department,Section,Work_Date,Punch_Time,Operation_Status,User_Name,Posisition,Entry_Datetime FROM View_Manual_Attendance_Data_Delete_History where ID_no in(" + textBox1.Text + ") and [Operation_Status]=1 and [Work_Date] between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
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
                    string query = "SELECT Entry_no,ID_no,Name,Designation,Department,Section,Work_Date,Punch_Time,Operation_Status,User_Name,Posisition,Entry_Datetime FROM View_Manual_Attendance_Data_Delete_History where [Operation_Status]=1 and [Work_Date] between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            if (comboBox1.Text == "Delete")
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Entry_no,ID_no,Work_Date,Name,Designation,Department,Section,Punch_Time,Operation_Status,User_Name,Posisition,Entry_Datetime FROM View_Manual_Attendance_Data_Delete_History where ID_no in(" + textBox1.Text + ") and [Operation_Status]=2 and [Work_Date] between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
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
                    string query = "SELECT Entry_no,ID_no,Work_Date,Name,Designation,Department,Section,Punch_Time,Operation_Status,User_Name,Posisition,Entry_Datetime FROM View_Manual_Attendance_Data_Delete_History where [Operation_Status]=2 and [Work_Date] between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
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
                            cmd.CommandText = "Pro_Attendance_Delete_Approval";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@Entry_no", SqlDbType.BigInt);
                            cmd.Parameters["@Entry_no"].Value = Convert.ToInt32(row.Cells[1].Value);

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
                            cmd.CommandText = "Pro_Attendance_Delete_Approval";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@Entry_no", SqlDbType.BigInt);
                            cmd.Parameters["@Entry_no"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@Operation", SqlDbType.VarChar);
                            cmd.Parameters["@Operation"].Value = button3.Text;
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
                            cmd.CommandText = "Pro_Attendance_Delete_Approval";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@Entry_no", SqlDbType.BigInt);
                            cmd.Parameters["@Entry_no"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@Operation", SqlDbType.VarChar);
                            cmd.Parameters["@Operation"].Value = button4.Text;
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
