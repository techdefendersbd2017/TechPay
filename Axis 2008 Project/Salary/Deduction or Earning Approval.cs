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

namespace TechDefenderSbd_HRM.Salary
{
    public partial class Deduction_or_Earning_Approval : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Deduction_or_Earning_Approval()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where ID_no in(" + textBox1.Text + ") and Status='" + comboBox1.SelectedValue + "'and datepart(year,Advance_Month)='" + dateTimePicker1.Value.Year + "' and datepart(Month,Advance_Month)='" + dateTimePicker1.Value.Month + "'";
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
                    string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where Status='" + comboBox1.SelectedValue + "' and datepart(year,Advance_Month)='" + dateTimePicker1.Value.Year + "' and datepart(Month,Advance_Month)='" + dateTimePicker1.Value.Month + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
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
                            cmd.CommandText = "Pro_Deduction_Information_Confirm";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@Entry_no", SqlDbType.BigInt);
                            cmd.Parameters["@Entry_no"].Value = (row.Cells[1].Value);
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Confirm Successfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ab)
                {
                    MessageBox.Show(ab.Message);
                }
            }
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where ID_no in(" + textBox1.Text + ") and Status='" + comboBox1.SelectedValue + "' and Advance_Month='" + dateTimePicker1.Text + "'";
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
                    string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where Status='" + comboBox1.SelectedValue + "' and Advance_Month='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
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
                            cmd.CommandText = "Pro_Deduction_Information_Re_Open";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@Entry_no", SqlDbType.BigInt);
                            cmd.Parameters["@Entry_no"].Value = (row.Cells[1].Value);
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Re-Open Successfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ab)
                {
                    MessageBox.Show(ab.Message);
                }
            }
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where ID_no in(" + textBox1.Text + ") and Status='" + comboBox1.SelectedValue + "' and Advance_Month='" + dateTimePicker1.Text + "'";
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
                    string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where Status='" + comboBox1.SelectedValue+ "' and Advance_Month='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void Deduction_or_Earning_Approval_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Statuss";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Status_name";
                comboBox1.ValueMember = "Status_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void button6_Click(object sender, EventArgs e)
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
                            cmd.CommandText = "Pro_Deduction_Information_Delete";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@Entry_no", SqlDbType.BigInt);
                            cmd.Parameters["@Entry_no"].Value = (row.Cells[1].Value);
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Delete Successfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ab)
                {
                    MessageBox.Show(ab.Message);
                }
            }
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where ID_no in(" + textBox1.Text + ") and Status='" + comboBox1.SelectedValue + "' and Advance_Month='" + dateTimePicker1.Text + "'";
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
                    string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where Status='" + comboBox1.SelectedValue + "' and Advance_Month='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
        }
    }
}
