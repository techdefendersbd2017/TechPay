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
using TechDefenderSbd_HRM.Leave;

namespace TechDefenderSbd_HRM
{
    public partial class Payroll_Information : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Payroll_Information(string user_ID, string user)
        {
            InitializeComponent();
            label15.Text = user_ID;
            label16.Text = user;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {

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
                //==============Floor============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView8.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Floor_Delete";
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
                            foreach (DataGridViewRow row in dataGridView8.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Floor";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Floor_ID", SqlDbType.BigInt);
                                    cmd.Parameters["@Floor_ID"].Value = Convert.ToInt32(row.Cells[1].Value);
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
            if (comboBox2.Text == "Yearly Salary Certificate")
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
            }
            //===============================
            if (comboBox2.Text == "Monthly Confirm Increment List")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "Select ID_no,Name,Designation from View_Increment where Status_Name='Confirm'  and  Efective_Date='" + dateTimePicker1.Text + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            else if (comboBox2.Text == "Increment Letter")
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select ID_no,Name,Designation from View_Increment where Status_Name='Confirm' and Increment_Name='Increment' and  Efective_Date='" + dateTimePicker1.Text + "' and ID_no in(" + textBox1.Text + ")";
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
                    string query = "Select ID_no,Name,Designation from View_Increment where Status_Name='Confirm' and Increment_Name='Increment' and Efective_Date='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            else if (comboBox2.Text == "Promotion Letter")
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select ID_no,Name,Designation from View_Promotion where Status_Name='Confirm' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker1.Text + "' and ID_no in(" + textBox1.Text + ")";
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
                    string query = "Select ID_no,Name,Designation from View_Promotion where Status_Name='Confirm' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;

                }
            }
            else if (comboBox2.Text == "Increment and Promotion Letter")
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select ID_no,Name,Designation from View_Promotion where Status_Name='Confirm' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker1.Text + "' and ID_no in(" + textBox1.Text + ")";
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
                    string query = "Select ID_no,Name,Designation from View_Promotion where Status_Name='Confirm' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            else if (comboBox2.Text == "Festival Bonus Sheet" || comboBox2.Text == "Festival Bank Forwarding")
            {
                if (comboBox_Resign_Status.Text == "Active")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Festival_Bounus_Employee_View_N", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label9.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
            }
            else if (comboBox2.Text == "Advance Salary Sheet" || comboBox2.Text == "Advance Salary Token" || comboBox2.Text == "Advance Salary Summary")
            {
                if (comboBox_Resign_Status.Text == "Active")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Advance_Salary_Sheet_View_N", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label9.Text.ToString());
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

        private void button15_Click(object sender, EventArgs e)
        {
            //////
            {
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        //string s = Convert.ToString(row.Cells[0].Value);
                        //if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_Delete_New";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label15.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label9.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            //===============================Select Employee==================================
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
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_ID_New2";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label15.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label9.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }            
            if (comboBox5.Text == "--Select--")
            {
                if (comboBox2.Text == "Salary Sheet Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_Bangla_Comp";
                }
                if (comboBox2.Text == "Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_Bangla_Comp_4Hours";
                }
                if (comboBox2.Text == "Salary Sheet English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_English_Comp";
                }
                if (comboBox2.Text == "Bank Forwarding")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Bank_Forwording_Comp";
                }
                if (comboBox2.Text == "Pay Slip Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Pay_Slip_Bangla_Comp";
                }
                if (comboBox2.Text == "Pay Slip English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Pay_Slip_English_Comp";
                }
                if (comboBox2.Text == "Monthly Confirm Increment List")
                {
                    prm = " and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2 and Promotion_Catagory not in (2,3)";
                    reportName = "Increment_List";
                }
                if (comboBox2.Text == "Monthly Confirm Increment List Staff")
                {
                    prm = " and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2 and Promotion_Catagory in (2,3)";
                    reportName = "Increment_List";
                }
                if (comboBox2.Text == "Increment Letter")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5  and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2";
                    reportName = "Increment_Letter";
                }
                if (comboBox2.Text == "Promotion Letter")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5  and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2";
                    reportName = "Promotion_Letter";
                }
                if (comboBox2.Text == "Designation Change Letter")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5  and Effective_Date = '" + dateTimePicker1.Text + "'";
                    reportName = "Designation_Change_Letter";
                }
                if (comboBox2.Text == "Increment and Promotion Letter")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5  and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2";
                    reportName = "Increment_Promotion_Letter";
                }
                if (comboBox2.Text == "Festival Bonus Sheet")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5 and Effective_Date = '" + dateTimePicker1.Text + "'";
                    reportName = "Festival_Bonus";
                }
                if (comboBox2.Text == "Festival Bank Forwarding")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5 and Effective_Date = '" + dateTimePicker1.Text + "'";
                    reportName = "Festival_Bank_Forwarding";
                }
                if (comboBox2.Text == "Advance Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Advance_Salary_Sheet_Comp";
                }
                if (comboBox2.Text == "Advance Salary Summary")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Advance_Salary_Summary";
                }
                if (comboBox2.Text == "Advance Salary Token")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Advance_Salary_Token";
                }
                if (comboBox2.Text == "Yearly TDS Information")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and From_Months Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    reportName = "TDS_Information";
                }
                if (comboBox2.Text == "Schedule-C")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Salary_Sheet_Information.Tax_Deduction>0";
                    reportName = "Schedule_C";
                }
                if (comboBox2.Text == "Yearly Salary Certificate")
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
                                cmd.CommandText = "Pro_Yearly_Salary_Information_For_TDS";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                                cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                                cmd.Parameters.Add("@From_Date", SqlDbType.Date);
                                cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                                cmd.Parameters.Add("@till_Date", SqlDbType.Date);
                                cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;

                                exex += cmd.ExecuteNonQuery();
                                con.Close();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }



                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Yearly_Salary_Information_For_TDS.From_Date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    reportName = "YearlySalaryCertificate";
                }
                


            }
            else
            {                
                if (comboBox2.Text == "Salary Sheet Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Salary_Sheet_Bangla_Comp";
                }
                if (comboBox2.Text == "Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Salary_Sheet_Bangla_Comp_4Hours";
                }
                if (comboBox2.Text == "Salary Sheet English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Salary_Sheet_English_Comp";
                }
                if (comboBox2.Text == "Bank Forwarding")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Bank_Forwording_Comp";
                }
                if (comboBox2.Text == "Pay Slip Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Pay_Slip_Bangla_Comp";
                }
                if (comboBox2.Text == "Pay Slip English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Pay_Slip_English_Comp";
                }
                if (comboBox2.Text == "Festival Bonus Sheet")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5 and Festival_Bonus.Effective_Date = '" + dateTimePicker1.Text + "' and Festival_Bonus.Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Festival_Bonus";
                }
                if (comboBox2.Text == "Festival Bank Forwarding")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5 and Festival_Bonus.Effective_Date = '" + dateTimePicker1.Text + "' and Festival_Bonus.Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Festival_Bank_Forwarding";
                }
                if (comboBox2.Text == "Advance Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Advance_Salary_Sheet_Comp";
                }
                if (comboBox2.Text == "Advance Salary Summary")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Advance_Salary_Summary";
                }
                if (comboBox2.Text == "Advance Salary Token")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Advance_Salary_Token";
                }
                if (comboBox2.Text == "Yearly TDS Information")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and From_Months Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    reportName = "TDS_Information";
                }
                if (comboBox2.Text == "Schedule-C")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Salary_Sheet_Information.Tax_Deduction>0";
                    reportName = "Schedule_C";
                }
            }
            if (comboBox2.Text == "Early Out Deduction List")
            {
                prm = "and Lanch_out_Minite>0 and Months ='" + dateTimePicker1.Value.Month + "'and Years ='" + dateTimePicker1.Value.Year + "'and  User_ID='" + label15.Text + "' and From_Code=5";                
                reportName = "Lunch_out_Deduct_list";
            }
            Payroll_Reports_View rptview = new Payroll_Reports_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            {
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        //string s = Convert.ToString(row.Cells[0].Value);
                        //if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_Delete_New";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label15.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label9.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            //===============================Select Employee==================================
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
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_ID_New2";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label15.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label9.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            
            if (comboBox5.Text == "--Select--")
            {
                if (comboBox2.Text == "Salary Sheet Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_Bangla_Org";
                }
                if (comboBox2.Text == "Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_Bangla_Org";
                }
                if (comboBox2.Text == "OT Sheet and Others Payment Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and [Adjust_OT_Amount]+[Adjust_night_Tiffin_Holiday_amount]+[Adjust_OT_Amount_Adjust_night_Tiffin_Holiday_amount]+[Adjust_Holiday_Amount]+[Adjust_Others_Amount_Tiffin_Brackfast_Lunch_Friday]>0 ";
                    reportName = "Adjust_OT_Others_Payment_Sheet";
                }
                if (comboBox2.Text == "OT Sheet and Others Payment English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and [Adjust_OT_Amount]+[Adjust_night_Tiffin_Holiday_amount]+[Adjust_OT_Amount_Adjust_night_Tiffin_Holiday_amount]+[Adjust_Holiday_Amount]+[Adjust_Others_Amount_Tiffin_Brackfast_Lunch_Friday]>0 ";
                    reportName = "Adjust_OT_Others_Payment_Sheet_English";
                }
                if (comboBox2.Text == "Salary Sheet English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_English_Org";
                }
                if (comboBox2.Text == "Unpaid Salary Information")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_Unpaid";
                }
                if (comboBox2.Text == "Pay Slip Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Pay_Slip_Bangla_Org";
                }
                if (comboBox2.Text == "Pay Slip English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Pay_Slip_English_Org";                    
                }
                if (comboBox2.Text == "Advance Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Advance_Salary_Sheet_Org";
                }
                if (comboBox2.Text == "Advance Salary Summary")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Advance_Salary_Summary";
                }
                if (comboBox2.Text == "Salary Token")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Token";
                }
                if (comboBox2.Text == "Schedule-C")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Salary_Sheet_Information.Tax_Deduction>0";
                    reportName = "Schedule_C";
                }
                if (comboBox2.Text == "Extra Payment Check Report")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and [Work_Date] between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    reportName = "Extra_Payment_Check_Report";
                }
                if (comboBox2.Text == "Salary Summary")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                   
                    reportName = "Salary_Summary";
                }
            }
            else
            {
                if (comboBox2.Text == "Salary Sheet Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5 .SelectedValue+ "'";
                    reportName = "Salary_Sheet_Bangla_Org";
                }
                if (comboBox2.Text == "Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Salary_Sheet_Bangla_Org";
                }
                if (comboBox2.Text == "OT Sheet and Others Payment Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "' and [Adjust_OT_Amount]+[Adjust_night_Tiffin_Holiday_amount]+[Adjust_OT_Amount_Adjust_night_Tiffin_Holiday_amount]+[Adjust_Holiday_Amount]+[Adjust_Others_Amount_Tiffin_Brackfast_Lunch_Friday]>0 ";
                    reportName = "Adjust_OT_Others_Payment_Sheet";
                }
                if (comboBox2.Text == "OT Sheet and Others Payment English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "' and [Adjust_OT_Amount]+[Adjust_night_Tiffin_Holiday_amount]+[Adjust_OT_Amount_Adjust_night_Tiffin_Holiday_amount]+[Adjust_Holiday_Amount]+[Adjust_Others_Amount_Tiffin_Brackfast_Lunch_Friday]>0 ";
                    reportName = "Adjust_OT_Others_Payment_Sheet_English";
                }
                if (comboBox2.Text == "Salary Sheet English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Salary_Sheet_English_Org";
                }
                if (comboBox2.Text == "Unpaid Salary Information")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Salary_Sheet_Unpaid";
                }
                if (comboBox2.Text == "Bank Forwarding")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Bank_Forwording_Extra";
                }
                if (comboBox2.Text == "Pay Slip Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Pay_Slip_Bangla_Org";
                }
                if (comboBox2.Text == "Pay Slip English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Pay_Slip_English_Org";
                }
                if (comboBox2.Text == "Advance Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Advance_Salary_Sheet_Org";
                }
                if (comboBox2.Text == "Advance Salary Summary")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Advance_Salary_Summary";
                }
                if (comboBox2.Text == "Salary Token")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Salary_Token";
                }
                if (comboBox2.Text == "Schedule-C")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Salary_Sheet_Information.Tax_Deduction>0";
                    reportName = "Schedule_C";
                }
                if (comboBox2.Text == "Extra Payment Check Report")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and [Work_Date] between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    reportName = "Extra_Payment_Check_Report";
                }
                if (comboBox2.Text == "Salary Summary")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";

                    reportName = "Salary Summary";
                }
                if (comboBox2.Text == "Salary Summary")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Salary_Summary";
                }
            }
            if (comboBox2.Text == "Final Settlement")
            {
                prm = " and User_ID='" + label15.Text + "' and From_Code=5 ";
                reportName = "Full_Final";
            }
            if (comboBox2.Text == "Early Out Deduction List")
            {
                prm = "and Lanch_out_Minite>0 and Months ='" + dateTimePicker1.Value.Month + "'and Years ='" + dateTimePicker1.Value.Year + "'  and  User_ID='" + label15.Text + "' and From_Code=5";
                reportName = "Lunch_out_Deduct_list";
            }
            Payroll_Reports_View rptview = new Payroll_Reports_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
            //========================Original View end            
        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void Payroll_Information_Load(object sender, EventArgs e)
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
            //=======================Bank_Information
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Bank_Information";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox5.DisplayMember = "Bank_Name";
                comboBox5.ValueMember = "Bank_Code";
                comboBox5.DataSource = ds.Tables[0];
                comboBox5.Enabled = true;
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
            //=======================TB_Floor
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Foor_code,Floor_Name FROM TB_Floor Order By Floor_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView8.DataSource = dt;
            } 
            
        }

        private void comboBox5_Click(object sender, EventArgs e)
        {
            {
                //if (con.State != ConnectionState.Open)
                    con = conn.openConnection();
                string Cmd = "SELECT * FROM Bank_Information";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox5.DisplayMember = "Bank_Name";
                comboBox5.ValueMember = "Bank_Code";
                comboBox5.DataSource = ds.Tables[0];
                comboBox5.Enabled = true;
                con.Close();
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (button7.Visible == true)
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                {
                    button7.Visible = false;
                }
            }
            else
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                {
                    button7.Visible = true;
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
           
            
            
        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM View_User_Access_Reports where Menu=4 and user_id='" + label15.Text + "' order by Report_Name Asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Report_Name";
                comboBox2.ValueMember = "Report_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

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
                dataGridView8.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
                dataGridView8.Visible = false;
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
                dataGridView8.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
                dataGridView8.Visible = false;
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
                dataGridView8.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
                dataGridView8.Visible = false;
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
                dataGridView8.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
                dataGridView8.Visible = false;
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
                dataGridView8.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
                dataGridView8.Visible = false;
            }
        }

        private void Payroll_Information_Click(object sender, EventArgs e)
        {
            dataGridView2.Visible = false;
            dataGridView3.Visible = false;
            dataGridView4.Visible = false;
            dataGridView5.Visible = false;
            dataGridView6.Visible = false;
            dataGridView7.Visible = false;
            dataGridView8.Visible = false;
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
            if (dataGridView8.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView6.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn7.Name].Value = true;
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
            if (dataGridView8.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView6.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn7.Name].Value = false;
                }
            }
        }

        private void Payroll_Information_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F12)
            {
                if (button7.Visible == false)
                {
                    button7.Visible = true;
                    button1.Visible = true;
                    button3.Visible = true;                    
                }
                else
                {
                    button7.Visible = false;
                    button1.Visible = false;
                    button3.Visible = false;  
                }
            }
            if (e.KeyCode == Keys.A)
            {
                if (button4.Visible == false)
                {
                    button4.Visible = true;
                }
                else
                {
                    button4.Visible = false;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text=="")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT * FROM View_For_Salary_Sheet_Export where Months='" + dateTimePicker1.Value.Month + "' and Years='" + dateTimePicker1.Value.Year + "' ";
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
                string query = "SELECT * FROM View_For_Salary_Sheet_Export where ID_no in(" + textBox1.Text + ") and Months='" + dateTimePicker1.Value.Month + "' and Years='" + dateTimePicker1.Value.Year + "' ";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                Microsoft.Office.Interop.Excel.ApplicationClass XcelApp = new Microsoft.Office.Interop.Excel.ApplicationClass();
                XcelApp.Application.Workbooks.Add(Type.Missing);
                for (int i = 1; i < dataGridView1.Columns.Count + 1; i++)
                {
                    XcelApp.Cells[1, i] = dataGridView1.Columns[i - 1].HeaderText;
                }
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        XcelApp.Cells[i + 2, j + 1] = dataGridView1.Rows[i].Cells[j].Value.ToString();
                    }
                }
                XcelApp.Columns.AutoFit();
                XcelApp.Visible = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        //string s = Convert.ToString(row.Cells[0].Value);
                        //if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_Delete_New";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label15.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label9.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            //===============================Select Employee==================================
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
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_ID_New2";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label15.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label9.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            if (comboBox5.Text == "--Select--")
            {
                if (comboBox2.Text == "Salary Sheet Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_Bangla_Comp2";
                }
                if (comboBox2.Text == "Salary Sheet English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_English_Comp2";
                }
                if (comboBox2.Text == "Bank Forwarding")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Bank_Forwording_Comp2";
                }
                if (comboBox2.Text == "Pay Slip Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Pay_Slip_Bangla_Comp2";
                }
                if (comboBox2.Text == "Pay Slip English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Pay_Slip_English_Comp2";
                }
                if (comboBox2.Text == "Monthly Confirm Increment List")
                {
                    prm = " and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2";
                    reportName = "Increment_List";
                }
                if (comboBox2.Text == "Increment Letter")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5  and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2";
                    reportName = "Increment_Letter";
                }
                if (comboBox2.Text == "Promotion Letter")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5  and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2";
                    reportName = "Promotion_Letter";
                }
                if (comboBox2.Text == "Increment and Promotion Letter")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5  and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2";
                    reportName = "Increment_Promotion_Letter";
                }

            }
            else
            {
                if (comboBox2.Text == "Salary Sheet Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Salary_Sheet_Bangla_Comp2";
                }
                if (comboBox2.Text == "Salary Sheet English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Salary_Sheet_English_Comp2";
                }
                if (comboBox2.Text == "Bank Forwarding")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Bank_Forwording_Comp2";
                }
                if (comboBox2.Text == "Pay Slip Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Pay_Slip_Bangla_Comp2";
                }
                if (comboBox2.Text == "Pay Slip English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox5.SelectedValue + "'";
                    reportName = "Pay_Slip_English_Comp2";
                }
            }
            if (comboBox2.Text == "Early Out Deduction List")
            {
                prm = "and Lanch_out_Minite>0 and Months ='" + dateTimePicker1.Value.Month + "'and Years ='" + dateTimePicker1.Value.Year + "'  and  User_ID='" + label15.Text + "' and From_Code=5";
                reportName = "Lunch_out_Deduct_list";
            }
            Payroll_Reports_View rptview = new Payroll_Reports_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void comboBox1_Click_1(object sender, EventArgs e)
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
                dataGridView8.Visible = false;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
                dataGridView8.Visible = false;
            }
        }

        private void comboBox4_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            if (dataGridView6.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
                dataGridView8.Visible = true;
            }
            else
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
                dataGridView8.Visible = false;
            }
        }
    }
}
