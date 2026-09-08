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
    public partial class Process_Salary : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Process_Salary(string user_ID)
        {
            InitializeComponent();
            label15.Text = user_ID;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no, Name, Designation, Emp_no, Joining_Date, Resign_Status, Resign_Date FROM  Employee_information_new where ID_no in(" + textBox1.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            else
            {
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
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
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
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label19.Text.ToString());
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
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_Seperation", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label19.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else if (comboBox_Resign_Status.Text != "Active" || comboBox_Resign_Status.Text != "Seperation")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_Resign_Lefty_Others", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label19.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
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

        private void button1_Click(object sender, EventArgs e)
        {
            label8.Text = "";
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
                                label8.Text = reader[9].ToString();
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
            if (label8.Text != "Lock")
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
                            cmd.CommandText = "Pro_Salary_Process1";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                            cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@From_Date", SqlDbType.Date);
                            cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@till_Date", SqlDbType.Date);
                            cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;

                            cmd.Parameters.Add("@Night_tiffin_Alow", SqlDbType.Bit);
                            cmd.Parameters["@Night_tiffin_Alow"].Value = checkBox1.Checked;

                            cmd.Parameters.Add("@holiday_Allow", SqlDbType.Bit);
                            cmd.Parameters["@holiday_Allow"].Value = checkBox2.Checked;

                            cmd.Parameters.Add("@Full_Cash", SqlDbType.Bit);
                            cmd.Parameters["@Full_Cash"].Value = checkBox5.Checked;

                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("Salary Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Please Select Employee", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button3_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Advance_Salary_Process";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@emp_no", SqlDbType.BigInt);
                        cmd.Parameters["@emp_no"].Value = Convert.ToInt32(row.Cells[4].Value);

                        cmd.Parameters.Add("@From_Date", SqlDbType.Date);
                        cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                        cmd.Parameters.Add("@till_Date", SqlDbType.Date);
                        cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;

                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                if (exex < 0)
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

        private void button4_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    string sql = "SELECT * FROM Salary_Sheet_View ";
            //    con = conn.openConnection();
            //    DataTable dt = new DataTable();
            //    SqlDataAdapter adpt = new SqlDataAdapter(sql, con);
            //    adpt.Fill(dt);
            //    Salary_Sheet_org report = new Salary_Sheet_org();
            //    report.SetDataSource(dt);
            //    Form_View f2 = new Form_View();
            //    f2.ShowReport(report);
            //    f2.ShowDialog();
            //    con.Close();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
        }

        private void button7_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Festival_Bonus";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_no", SqlDbType.BigInt);
                        cmd.Parameters["@ID_no"].Value = Convert.ToInt32(row.Cells[1].Value);
                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                if (exex < 0)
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

        private void Process_Salary_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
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

        private void button8_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Monthly_Attendance";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@id_no", SqlDbType.BigInt);
                        cmd.Parameters["@id_no"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@From_Date", SqlDbType.Date);
                        cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                        cmd.Parameters.Add("@till_Date", SqlDbType.Date);
                        cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;

                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                if (exex < 0)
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

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    {
            //        con = conn.openConnection();
            //        {
            //            SqlCommand cmd = new SqlCommand("Pro_Employee_View", con);
            //            cmd.CommandType = CommandType.StoredProcedure;
            //            cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
            //            cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
            //            cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
            //            cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
            //            cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
            //            cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
            //            cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
            //            cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
            //            cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
            //            cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
            //            DataTable dt = new DataTable();
            //            dt.Load(cmd.ExecuteReader());
            //            dataGridView1.DataSource = dt;
            //        }
            //        con.Close();
            //    }
            //}
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (groupBox1.Visible == true)
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                {
                    groupBox1.Visible = false;
                }
            }
            else
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                {
                    groupBox1.Visible = true;
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Bank_holder_yes_No";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@bank_holder", SqlDbType.VarChar);
                        cmd.Parameters["@bank_holder"].Value = comboBox_Bank.Text;

                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                if (exex < 0)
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

        private void comboBox_Department_Click(object sender, EventArgs e)
        {
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            if (dataGridView3.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = true;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
            }
        }

        private void Section_Click(object sender, EventArgs e)
        {
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            if (dataGridView4.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = true;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
            }
        }

        private void comboBox_Line_Click(object sender, EventArgs e)
        {
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            if (dataGridView5.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = true;
                dataGridView6.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
            }
        }

        private void comboBox_Catagory_Click(object sender, EventArgs e)
        {
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            if (dataGridView2.Visible == false)
            {
                dataGridView2.Visible = true;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
            }
        }

        private void comboBox4_Click(object sender, EventArgs e)
        {
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            if (dataGridView6.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = true;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
            }
        }        

        private void button21_Click(object sender, EventArgs e)
        {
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

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked == true)
            {
                checkBox3.Checked = false;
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

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                checkBox4.Checked = false;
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

        private void button3_Click_1(object sender, EventArgs e)
        {
            label8.Text = "";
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
                                label8.Text = reader[9].ToString();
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
            if (label8.Text != "Lock")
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
                            cmd.CommandText = "Pro_Advance_Salary_Sheet_Information";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                            cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@From_Date", SqlDbType.Date);
                            cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@till_Date", SqlDbType.Date);
                            cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;

                            cmd.Parameters.Add("@Night_tiffin_Alow", SqlDbType.Bit);
                            cmd.Parameters["@Night_tiffin_Alow"].Value = checkBox1.Checked;

                            cmd.Parameters.Add("@holiday_Allow", SqlDbType.Bit);
                            cmd.Parameters["@holiday_Allow"].Value = checkBox2.Checked;

                            cmd.Parameters.Add("@Full_Cash", SqlDbType.Bit);
                            cmd.Parameters["@Full_Cash"].Value = checkBox5.Checked;

                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("Advance Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Advance Select Employee", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            label8.Text = "";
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
                                label8.Text = reader[9].ToString();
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
            if (label8.Text != "Lock")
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
                            cmd.CommandText = "Pro_Full_Final_Sattlement";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                            cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@Payment_Date", SqlDbType.Date);
                            cmd.Parameters["@Payment_Date"].Value = dateTimePicker2.Text;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Process Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Process_Salary_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.E)
            {
                if (button3.Enabled == false)
                {
                    button3.Enabled = true;
                }
                else
                {
                    button3.Enabled = false;
                }
                if (button4.Enabled == false)
                {
                    button4.Enabled = true;
                }
                else
                {
                    button4.Enabled = false;
                }
                if (button7.Enabled == false)
                {
                    button7.Enabled = true;
                }
                else
                {
                    button7.Enabled = false;
                }
                if (button10.Enabled == false)
                {
                    button10.Enabled = true;
                }
                else
                {
                    button10.Enabled = false;
                }
            }
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            label8.Text = "";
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
                                label8.Text = reader[9].ToString();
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
            if (label8.Text != "Lock")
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
                            cmd.CommandText = "Pro_Employee_TDS_Informations";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                            cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@From_Months", SqlDbType.Date);
                            cmd.Parameters["@From_Months"].Value = dateTimePicker1.Text;

                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("TDS Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No Process", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            label8.Text = "";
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
                                label8.Text = reader[9].ToString();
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
            if (label8.Text != "Lock")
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
                            cmd.CommandText = "Pro_Festival_Holiday_Sheet_Information";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                            cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@From_Date", SqlDbType.Date);
                            cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@till_Date", SqlDbType.Date);
                            cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;

                            cmd.Parameters.Add("@Night_tiffin_Alow", SqlDbType.Bit);
                            cmd.Parameters["@Night_tiffin_Alow"].Value = checkBox1.Checked;

                            cmd.Parameters.Add("@holiday_Allow", SqlDbType.Bit);
                            cmd.Parameters["@holiday_Allow"].Value = checkBox2.Checked;

                            cmd.Parameters.Add("@Full_Cash", SqlDbType.Bit);
                            cmd.Parameters["@Full_Cash"].Value = checkBox5.Checked;

                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("Salary Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Please Select Employee", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            label8.Text = "";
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
                                label8.Text = reader[9].ToString();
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
            if (label8.Text != "Lock")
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
                            cmd.CommandText = "Pro_Extra_OT_Holiday_Payment";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                            cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@From_Date", SqlDbType.Date);
                            cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@till_Date", SqlDbType.Date);
                            cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;

                            cmd.Parameters.Add("@Night_tiffin_Alow", SqlDbType.Bit);
                            cmd.Parameters["@Night_tiffin_Alow"].Value = checkBox1.Checked;

                            cmd.Parameters.Add("@holiday_Allow", SqlDbType.Bit);
                            cmd.Parameters["@holiday_Allow"].Value = checkBox2.Checked;

                            cmd.Parameters.Add("@Full_Cash", SqlDbType.Bit);
                            cmd.Parameters["@Full_Cash"].Value = checkBox5.Checked;

                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("Salary Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Please Select Employee", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            label8.Text = "";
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
                                label8.Text = reader[9].ToString();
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
            if (label8.Text != "Lock")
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
                            cmd.CommandText = "Pro_Salary_Process4_hours";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                            cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@From_Date", SqlDbType.Date);
                            cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@till_Date", SqlDbType.Date);
                            cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;

                            cmd.Parameters.Add("@Night_tiffin_Alow", SqlDbType.Bit);
                            cmd.Parameters["@Night_tiffin_Alow"].Value = checkBox1.Checked;

                            cmd.Parameters.Add("@holiday_Allow", SqlDbType.Bit);
                            cmd.Parameters["@holiday_Allow"].Value = checkBox2.Checked;

                            cmd.Parameters.Add("@Full_Cash", SqlDbType.Bit);
                            cmd.Parameters["@Full_Cash"].Value = checkBox5.Checked;

                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("Salary Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Please Select Employee", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
