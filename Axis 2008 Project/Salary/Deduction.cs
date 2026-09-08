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
    public partial class Deduction : Form
    {
        public Deduction()
        {
            InitializeComponent();
        }
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no='" + textBox1.Text + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            else
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Employee_View", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                    cmd.Parameters.AddWithValue("@Section", C_Section.Text.ToString());
                    cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation", comboBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Catagory", comboBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
                    cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView1.DataSource = dt;
                }
                con.Close();
            }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button26_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox3.Text == "Select")
            {
                MessageBox.Show("Select Deduction Type","Tech Defenders BD",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else if (textBox2.Text == "")
            {
                MessageBox.Show("Type Your Deduction Amount.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            }
            else if (comboBox4.Text != "Open")
            {
                MessageBox.Show("Check Deduction Status", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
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
                            cmd.CommandText = "Pro_Deduction_Information";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                            cmd.Parameters.Add("@Advance_Month", SqlDbType.DateTime);
                            cmd.Parameters["@Advance_Month"].Value = dateTimePicker1.Text;
                            cmd.Parameters.Add("@Advance_Type", SqlDbType.VarChar);
                            cmd.Parameters["@Advance_Type"].Value = comboBox3.Text;
                            cmd.Parameters.Add("@Advance_Amount", SqlDbType.BigInt);
                            cmd.Parameters["@Advance_Amount"].Value = textBox2.Text;
                            cmd.Parameters.Add("@Status", SqlDbType.VarChar);
                            cmd.Parameters["@Status"].Value = comboBox4.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("Selected Process Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                //=========================================================================
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT * FROM Deduction_Information where [Status]='" + comboBox4.Text + "' and Advance_Month='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    //int exex = 0;
                    foreach (DataGridViewRow row in dataGridView2.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Deduction_Information_Confirm";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                            cmd.Parameters.Add("@Advance_Month", SqlDbType.DateTime);
                            cmd.Parameters["@Advance_Month"].Value = dateTimePicker1.Text;
                            cmd.Parameters.Add("@Advance_Type", SqlDbType.VarChar);
                            cmd.Parameters["@Advance_Type"].Value = (row.Cells[3].Value);
                            cmd.Parameters.Add("@Status", SqlDbType.VarChar);
                            cmd.Parameters["@Status"].Value = comboBox4.Text;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Selected Process Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ab)
                {
                    con.Close();
                    MessageBox.Show(ab.Message);
                }
                //=========================================================================
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT * FROM Deduction_Information where [Status]='" + comboBox5.Text + "' and Advance_Month='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT * FROM Deduction_Information where [Status]='" + comboBox5.Text + "' and Advance_Month='" + dateTimePicker1.Text + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
        }

        private void Deduction_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT * FROM Deduction_Information where [Status]='" + comboBox4.Text + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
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

        private void comboBox_Department_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Department";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Department.DisplayMember = "Department_Name";
                comboBox_Department.ValueMember = "Department_Code";
                comboBox_Department.DataSource = ds.Tables[0];
                comboBox_Department.Enabled = true;
                con.Close();
            }
        }

        private void C_Section_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Section where Department_Code='" + comboBox_Department.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                C_Section.DisplayMember = "Section_Name";
                C_Section.ValueMember = "Section_Code";
                C_Section.DataSource = ds.Tables[0];
                C_Section.Enabled = true;
                con.Close();
            }
        }

        private void comboBox_Line_Click(object sender, EventArgs e)
        {
            //============================Line Load=================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Line where Section_Code='" + C_Section.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Line.DisplayMember = "Line_Name";
                comboBox_Line.ValueMember = "Line_Code";
                comboBox_Line.DataSource = ds.Tables[0];
                comboBox_Line.Enabled = true;
                con.Close();
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            //============================Line Load=================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Catagory";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Catagory_Name";
                comboBox1.ValueMember = "Catagory_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void comboBox7_Click(object sender, EventArgs e)
        {
            //=====================Floor Load=========================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Floor";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox7.DisplayMember = "Floor_Name";
                comboBox7.ValueMember = "Foor_code";
                comboBox7.DataSource = ds.Tables[0];
                comboBox7.Enabled = true;
                con.Close();
            }
        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Desigation_name";
                comboBox2.ValueMember = "Designation_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void comboBox3_Click(object sender, EventArgs e)
        {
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

        private void button4_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    //int exex = 0;
                    foreach (DataGridViewRow row in dataGridView2.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Deduction_Information_Revert";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                            cmd.Parameters.Add("@Advance_Month", SqlDbType.DateTime);
                            cmd.Parameters["@Advance_Month"].Value = dateTimePicker1.Text;
                            cmd.Parameters.Add("@Advance_Type", SqlDbType.VarChar);
                            cmd.Parameters["@Advance_Type"].Value = (row.Cells[3].Value);
                            cmd.Parameters.Add("@Status", SqlDbType.VarChar);
                            cmd.Parameters["@Status"].Value = comboBox4.Text;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Selected Process Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ab)
                {
                    con.Close();
                    MessageBox.Show(ab.Message);
                }
                //=========================================================================
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT * FROM Deduction_Information where [Status]='" + comboBox5.Text + "' and Advance_Month='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
        }
    }
}
