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

namespace TechDefenderSbd_HRM.Leave
{
    public partial class Leave_Approved : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Leave_Approved()
        {
            InitializeComponent();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (textBox_ID_No.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Apply_No,ID_no,Name,Designation,Section,Leave_Name,From_Date,Till_Date,Apply_Days,Status_name FROM View_Leave_App where ID_no in(" + textBox_ID_No.Text + ") and Status='" + comboBox1.SelectedValue + "'";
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
                    string query = "SELECT Apply_No,ID_no,Name,Designation,Section,Leave_Name,From_Date,Till_Date,Apply_Days,Status_name FROM View_Leave_App where Status='" + comboBox1.SelectedValue + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void Leave_Approved_Load(object sender, EventArgs e)
        {
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Apply_No,ID_no,Name,Designation,Section,Leave_Name,From_Date,Till_Date,Apply_Days,Status_name FROM View_Leave_App where Status='" + comboBox1.SelectedValue + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Leave_Status where Status_ID in(1,2,3)";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Status_name";
                comboBox1.ValueMember = "Status_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Leave_Status where Status_ID in(2,3,4)";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Status_name";
                comboBox2.ValueMember = "Status_ID";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox_ID_No.Text != "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Apply_No,ID_no,Name,Designation,Section,Leave_Name,From_Date,Till_Date,Apply_Days,Status_name FROM View_Leave_App where ID_no in(" + textBox_ID_No.Text + ") and Status='" + comboBox1.SelectedValue + "' and datepart(Month,From_Date)='" + dateTimePicker1.Value.Month + "' and datepart(Year,From_Date)='" + dateTimePicker1.Value.Year + "'";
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
                string query = "SELECT Apply_No,ID_no,Name,Designation,Section,Leave_Name,From_Date,Till_Date,Apply_Days,Status_name FROM View_Leave_App where Status='" + comboBox1.SelectedValue + "' and datepart(Month,From_Date)='" + dateTimePicker1.Value.Month + "' and datepart(Year,From_Date)='" + dateTimePicker1.Value.Year + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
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
                            cmd.CommandText = "Pro_Leave_Appliction_Confirm";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@Apply_No", SqlDbType.BigInt);
                            cmd.Parameters["@Apply_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@operation_mode", SqlDbType.BigInt);
                            cmd.Parameters["@operation_mode"].Value = comboBox2.SelectedValue;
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
            {
                if (textBox_ID_No.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Apply_No,ID_no,Name,Designation,Section,Leave_Name,From_Date,Till_Date,Apply_Days,Status_name FROM View_Leave_App where ID_no in(" + textBox_ID_No.Text + ") and Status='" + comboBox1.SelectedValue + "'";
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
                    string query = "SELECT Apply_No,ID_no,Name,Designation,Section,Leave_Name,From_Date,Till_Date,Apply_Days,Status_name FROM View_Leave_App where Status='" + comboBox1.SelectedValue + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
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
    }
}
