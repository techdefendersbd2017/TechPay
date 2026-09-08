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
    public partial class Deduction_or_Earning : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Deduction_or_Earning()
        {
            InitializeComponent();
        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Deduction_Catagory where Mode_Code='" + comboBox1.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Deduct_Name";
                comboBox2.ValueMember = "Deduct_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Deduction_Mode";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Mode_Name";
                comboBox1.ValueMember = "Mode_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation FROM Employee_information_new Where ID_no in(" + textBox1.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        row.Cells[Column1.Name].Value = true;
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label2.Text = "";
            //=====================Lock System========================================
            {
                try
                {
                    string sql = "SELECT * FROM Lock_Months where datepart(Month,Lock_Month) ='" + dateTimePicker1.Value.Month + "' and datepart(Year,Lock_Month) ='" + dateTimePicker1.Value.Year + "'";
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                label2.Text = reader[8].ToString();
                            }
                        }
                        else
                        {
                            
                            //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //=====================Lock System End========================================
            if (label2.Text != "Lock")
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
                            cmd.CommandText = "Pro_Deduction_Information";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);

                            cmd.Parameters.Add("@Advance_Month", SqlDbType.DateTime);
                            cmd.Parameters["@Advance_Month"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@Deduction_Mode", SqlDbType.BigInt);
                            cmd.Parameters["@Deduction_Mode"].Value = comboBox1.SelectedValue;

                            cmd.Parameters.Add("@Deduction_Type", SqlDbType.VarChar);
                            cmd.Parameters["@Deduction_Type"].Value = comboBox2.SelectedValue;

                            cmd.Parameters.Add("@Advance_Amount", SqlDbType.BigInt);
                            cmd.Parameters["@Advance_Amount"].Value = textBox4.Text;

                            cmd.Parameters.Add("@operation_Type", SqlDbType.VarChar);
                            cmd.Parameters["@operation_Type"].Value = button1.Text;

                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Save Successfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ab)
                {
                    MessageBox.Show(ab.Message);
                }
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where Status='Open' and Advance_Month='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[dataGridViewCheckBoxColumn1.Name].Value = true;
            }
        }

        private void textBox5_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (textBox5.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where ID_no in(" + textBox5.Text + ") and Status='" + comboBox4.SelectedValue + "' and Advance_Month='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where Status='" + comboBox4.SelectedValue + "' and Advance_Month='" + dateTimePicker1.Text + "' and Deduct_Name='" + comboBox3 .Text+ "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[dataGridViewCheckBoxColumn1.Name].Value = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dataGridView2.Rows)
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
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Entry_no,ID_no,Name,Mode_Name,Deduct_Name,Advance_Amount FROM View_Deduction_Informations Where Status='" + comboBox4 .SelectedValue+ "' and Advance_Month='" + dateTimePicker1.Text + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
        }

        private void Deduction_or_Earning_Load(object sender, EventArgs e)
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
                comboBox4.DisplayMember = "Status_name";
                comboBox4.ValueMember = "Status_Code";
                comboBox4.DataSource = ds.Tables[0];
                comboBox4.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Deduction_Catagory";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox3.DisplayMember = "Deduct_Name";
                comboBox3.ValueMember = "Deduct_Code";
                comboBox3.DataSource = ds.Tables[0];
                comboBox3.Enabled = true;
                con.Close();
            }
        }
    }
}
