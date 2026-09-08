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
    public partial class Payment_Status_Setting : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Payment_Status_Setting(string user_ID, string user)
        {
            InitializeComponent();

            label15.Text = user_ID;
            label16.Text = user;
        }

        private void Payment_Status_Setting_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            //=======================Seperation_Status
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Seperation_Status";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Resign_Status.DisplayMember = "Seperation_Name";
                comboBox_Resign_Status.ValueMember = "Seperation_Code";
                comboBox_Resign_Status.DataSource = ds.Tables[0];
                comboBox_Resign_Status.Enabled = true;
                con.Close();
            }
            //=======================Pay_Status
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Pay_Status Order By Pay_Status_ID asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox3.DisplayMember = "Pay_Status_Name";
                comboBox3.ValueMember = "Pay_Status_ID";
                comboBox3.DataSource = ds.Tables[0];
                comboBox3.Enabled = true;
                con.Close();
            }
            //=======================TB_Branch
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Branch_Code,Branch_Name FROM TB_Branch Order By Branch_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView7.DataSource = dt;
            }
            //=======================TB_Catagory
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Catagory_Code,Catagory_Name FROM TB_Catagory Order By Catagory_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
            //=======================TB_Department
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Department_Code,Department_Name FROM TB_Department Order By Department_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView3.DataSource = dt;
            }
            //=======================TB_Section
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Section_Code,Section_Name FROM TB_Section Order By Section_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView4.DataSource = dt;
            }
            //=======================TB_Line
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Line_Code,Line_Name FROM TB_Line Order By Line_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView5.DataSource = dt;
            }

            //=======================TB_Designation
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Designation_Code,Desigation_name FROM TB_Designation Order By Desigation_name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView6.DataSource = dt;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                checkBox2.Checked = false;
            }
            if (dataGridView2.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn5.Name].Value = true;
                }
            }
            if (dataGridView3.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView3.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn1.Name].Value = true;
                }
            }
            if (dataGridView4.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView4.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn2.Name].Value = true;
                }
            }
            if (dataGridView5.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView5.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn3.Name].Value = true;
                }
            }
            if (dataGridView6.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView6.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn4.Name].Value = true;
                }
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                checkBox1.Checked = false;
            }
            if (dataGridView2.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn5.Name].Value = false;
                }
            }
            if (dataGridView3.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView3.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn1.Name].Value = false;
                }
            }
            if (dataGridView4.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView4.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn2.Name].Value = false;
                }
            }
            if (dataGridView5.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView5.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn3.Name].Value = false;
                }
            }
            if (dataGridView6.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView6.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn4.Name].Value = false;
                }
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            if (dataGridView2.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = true;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
            }
        }

        private void comboBox_Catagory_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            if (dataGridView2.Visible == false)
            {
                dataGridView2.Visible = true;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
            }
        }

        private void comboBox_Department_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            if (dataGridView3.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = true;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
            }
        }

        private void C_Section_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            if (dataGridView4.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = true;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
            }
        }

        private void comboBox_Line_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            if (dataGridView5.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = true;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
            }
        }

        private void comboBox_Designation_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            if (dataGridView6.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = true;
                dataGridView7.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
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

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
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
            }
            else
            {
                //==============Branch============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Branch_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Branch";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Branch_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Branch_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Category============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView2.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Category_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView2.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Category";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Category_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Category_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Departmenet============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView3.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Department_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Department_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Department_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView3.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Department";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Department_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Department_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Section============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView4.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Section_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView4.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Section";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Section_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Section_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Sub-Section============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView5.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Sub_Section_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView5.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Sub_Section";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Sub_Section_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Sub_Section_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Designation============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView6.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView6.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Designation_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Designation_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label9.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                if (comboBox_Resign_Status.Text == "Active")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Salary_Employee_View_N", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label9.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Status", comboBox3.SelectedValue.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else if (comboBox_Resign_Status.Text == "Seperation")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Salary_Employee_View_N_Seperation", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label9.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Status", comboBox3.SelectedValue.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else if (comboBox_Resign_Status.Text == "All")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Salary_Employee_View_N_All", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label9.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Status", comboBox3.SelectedValue.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Salary_Employee_View_N_Resign_Lefty_Others", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label9.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Status", comboBox3.SelectedValue.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (comboBox3.Text == "All")
            {
                MessageBox.Show("Please check your status.");
            }
            else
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
                            cmd.CommandText = "Pro_Payment_Setting";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@month_year", SqlDbType.DateTime);
                            cmd.Parameters["@month_year"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@Pay_Status_ID", SqlDbType.BigInt);
                            cmd.Parameters["@Pay_Status_ID"].Value = comboBox3.SelectedValue;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("" + comboBox3.Text + " Set Successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
