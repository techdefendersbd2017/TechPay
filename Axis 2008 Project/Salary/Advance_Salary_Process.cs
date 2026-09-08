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
    public partial class Advance_Salary_Process : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Advance_Salary_Process()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox_Resign_Status.Text == "All")
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Employee_View", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                    cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                    cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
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
            else if (comboBox_Resign_Status.Text == "Active")
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Employee_View", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                    cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                    cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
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
            else if (comboBox_Resign_Status.Text == "Resign")
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Employee_View_resign", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                    cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                    cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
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
            else if (comboBox_Resign_Status.Text == "Lefty")
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Employee_View_Lefty", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                    cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                    cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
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
            else if (comboBox_Resign_Status.Text == "New")
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Employee_View_New", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                    cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                    cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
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
            else if (comboBox_Resign_Status.Text == "Meternaty")
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Employee_View", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                    cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                    cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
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

        private void button6_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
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

        private void Section_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Section";// where Department_Code='" + comboBox_Department.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                Section.DisplayMember = "Section_Name";
                Section.ValueMember = "Section_Code";
                Section.DataSource = ds.Tables[0];
                Section.Enabled = true;
                con.Close();
            }
        }

        private void comboBox_Line_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Line where Section_Code='" + Section.SelectedValue + "'";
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

        private void comboBox_Catagory_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Catagory";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Catagory.DisplayMember = "Catagory_Name";
                comboBox_Catagory.ValueMember = "Catagory_Code";
                comboBox_Catagory.DataSource = ds.Tables[0];
                comboBox_Catagory.Enabled = true;
                con.Close();
            }
        }

        private void comboBox4_Click(object sender, EventArgs e)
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
                comboBox4.DisplayMember = "Desigation_name";
                comboBox4.ValueMember = "Designation_Code";
                comboBox4.DataSource = ds.Tables[0];
                comboBox4.Enabled = true;
                con.Close();
            }
        }

        private void comboBox7_Click(object sender, EventArgs e)
        {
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

        private void button21_Click(object sender, EventArgs e)
        {
            comboBox_Department.Text = string.Empty;
            Section.Text = string.Empty;
            comboBox_Line.Text = string.Empty;
            comboBox_Catagory.Text = string.Empty;
            comboBox7.Text = string.Empty;
            comboBox4.Text = string.Empty;
        }

        private void Advance_Salary_Process_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Advance_Salary_Policy";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Policy_Name";
                comboBox1.ValueMember = "Policy_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Select")
            {
                MessageBox.Show("Please check '" + label7 .Text+ "'","Message",MessageBoxButtons.OK,MessageBoxIcon.Information);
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
                            cmd.CommandText = "Pro_Advance_Salary";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                            cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@From_Date", SqlDbType.Date);
                            cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@till_Date", SqlDbType.Date);
                            cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;

                            cmd.Parameters.Add("@Policy_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Policy_Code"].Value = comboBox1.SelectedValue;

                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Process Fail", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
           
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            //{
            //    con = conn.openConnection();
            //    string Cmd = "SELECT * FROM Deduction_Catagory";
            //    SqlCommand cmd = new SqlCommand(Cmd, con);
            //    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
            //    DataSet ds = new DataSet();
            //    da.Fill(ds);
            //    cmd.ExecuteNonQuery();
            //    con.Close();
            //    comboBox1.DisplayMember = "Deduct_Name";
            //    comboBox1.ValueMember = "Deduct_Code";
            //    comboBox1.DataSource = ds.Tables[0];
            //    comboBox1.Enabled = true;
            //    con.Close();
            //}
        }

        private void comboBox5_Click(object sender, EventArgs e)
        {

        }
    }
}
