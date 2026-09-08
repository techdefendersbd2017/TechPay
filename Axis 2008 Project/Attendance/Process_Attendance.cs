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

namespace TechDefenderSbd_HRM.Attendance
{
    public partial class Process_Attendance : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Process_Attendance(string user_ID, string user)
        {
            InitializeComponent();
            label15.Text = user_ID;
            label19.Text = user;
        }

        struct DataParameter
        {
            public int Process;
            public int Delay;
        }

        private DataParameter _inputparameter;

        private void button_Gate_Click(object sender, EventArgs e)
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
                                label8.Text = reader[5].ToString();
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
                            cmd.CommandText = "Attendance_Sent_to_ZK";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                            cmd.Parameters.Add("@work_date", SqlDbType.DateTime);
                            cmd.Parameters["@work_date"].Value = dateTimePicker1.Text;
                            cmd.Parameters.Add("@till_Date", SqlDbType.DateTime);
                            cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;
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
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //=====================Lock System========================================
            {
                try
                {
                    string sql = "SELECT * FROM Lock_Months where datepart(Month,Lock_Month) ='" + dateTimePicker1.Value.Month + "'";
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                label8.Text = "This Month Lock";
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
            if (label8.Text != "This Month Lock")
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
                            cmd.CommandText = "Pro_Allowance_Sheet";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                            cmd.Parameters.Add("@work_date", SqlDbType.DateTime);
                            cmd.Parameters["@work_date"].Value = dateTimePicker1.Text;
                            cmd.Parameters.Add("@till_Date", SqlDbType.DateTime);
                            cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;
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
            }
        }

        private void button_Select_All_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button_De_Select_All_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void comboBox_Department_Click(object sender, EventArgs e)
        {

        }

        private void C_Section_Click(object sender, EventArgs e)
        {

        }

        private void comboBox_Line_Click(object sender, EventArgs e)
        {

        }

        private void comboBox3_Click(object sender, EventArgs e)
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
                comboBox3.DisplayMember = "Catagory_Name";
                comboBox3.ValueMember = "Catagory_Code";
                comboBox3.DataSource = ds.Tables[0];
                comboBox3.Enabled = true;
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

        private void comboBox2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox2.Text != "")
            {
                if (comboBox_Resign_Status.Text != "All")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no, Name, Designation, Emp_no,Resign_Status,Resign_Date FROM View_Emp where ID_no in(" + textBox2.Text + ") and Resign_Status='" + comboBox_Resign_Status.Text + "'";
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
                    string query = "SELECT ID_no, Name, Designation, Emp_no,Resign_Status,Resign_Date FROM View_Emp where ID_no in(" + textBox2.Text + ")";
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
                                    cmd.Parameters["@From_Code"].Value = label16.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label16.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label16.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label16.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label16.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label16.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label16.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label16.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label16.Text;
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
                                    cmd.Parameters["@From_Code"].Value = label16.Text;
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
                        cmd.Parameters.AddWithValue("@From_Code", label16.Text.ToString());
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
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_New", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label16.Text.ToString());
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
                        cmd.Parameters.AddWithValue("@From_Code", label16.Text.ToString());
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
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_All", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label16.Text.ToString());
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
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_Resign_Lefty_Others", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label16.Text.ToString());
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

            int numRows = dataGridView1.Rows.Count;
            textBox1.Text = numRows.ToString();
            int a = numRows / 300;
            
            if (textBox5.Text != "0")
            {
                if (!string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox4.Text))
                {
                    int res = 0;
                    int b = 1;
                    try
                    {
                        res = ((Convert.ToInt32(textBox1.Text) / Convert.ToInt32(textBox4.Text))*(Convert.ToInt32(textBox5.Text)+b));
                        textBox3.Text = res.ToString();
                    }
                    catch (Exception ex) 
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox4.Text))
                {
                    int res = 0;
                    try
                    {
                        res = ((Convert.ToInt32(textBox1.Text) / Convert.ToInt32(textBox4.Text)));
                        textBox3.Text = res.ToString();
                    }
                    catch (Exception ex) 
                    {
                        ex.ToString();
                    }
                }
            }

        }

        private void button21_Click(object sender, EventArgs e)
        {
            comboBox_Department.Text = string.Empty;
            C_Section.Text = string.Empty;
            comboBox_Line.Text = string.Empty;
            comboBox2.Text = string.Empty;
            comboBox7.Text = string.Empty;
            comboBox3.Text = string.Empty;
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

        private void button3_Click(object sender, EventArgs e)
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
                                label8.Text = reader[5].ToString();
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
                            cmd.CommandText = "Process_attendance_Add_to_Register";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                            cmd.Parameters.Add("@work_date", SqlDbType.DateTime);
                            cmd.Parameters["@work_date"].Value = dateTimePicker1.Text;
                            cmd.Parameters.Add("@till_Date", SqlDbType.DateTime);
                            cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("" + button3.Text + " Sucessfull....!!", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //if (!backgroundWorker1.IsBusy)
            //{
            //    _inputparameter.Delay = 100;
            //    _inputparameter.Process = 1200;
            //    backgroundWorker1.RunWorkerAsync(_inputparameter);
            //}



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
                                label8.Text = reader[5].ToString();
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
                            cmd.CommandText = "Process_attendance_new";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                            cmd.Parameters.Add("@work_date", SqlDbType.DateTime);
                            cmd.Parameters["@work_date"].Value = dateTimePicker1.Text;
                            cmd.Parameters.Add("@till_Date", SqlDbType.DateTime);
                            cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;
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
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Process_Attendance_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false; 
            DateTime inTime = Convert.ToDateTime(dateTimePicker1.Text);
            DateTime outTime = Convert.ToDateTime(dateTimePicker2.Text);
            if (outTime >= inTime)
            {
                textBox5.Text = outTime.Subtract(inTime).Days.ToString();
            }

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



        private void comboBox3_Click_1(object sender, EventArgs e)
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

        private void comboBox_Department_Click_1(object sender, EventArgs e)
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

        private void C_Section_Click_1(object sender, EventArgs e)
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

        private void comboBox_Line_Click_1(object sender, EventArgs e)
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

        private void comboBox2_Click_1(object sender, EventArgs e)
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

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime inTime = Convert.ToDateTime(dateTimePicker1.Text);
            DateTime outTime = Convert.ToDateTime(dateTimePicker2.Text);
            if (outTime >= inTime)
            {
                textBox5.Text = outTime.Subtract(inTime).Days.ToString();
            }

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            DateTime inTime = Convert.ToDateTime(dateTimePicker1.Text);
            DateTime outTime = Convert.ToDateTime(dateTimePicker2.Text);
            if (outTime >= inTime)
            {
                textBox5.Text = outTime.Subtract(inTime).Days.ToString();
            }
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            int Process = ((DataParameter)e.Argument).Process;
            int Delay = ((DataParameter)e.Argument).Delay;
            int index = 1;
            try 
            {
                for(int i=0;i<Process;i++)
                {
                    if(!backgroundWorker1.CancellationPending)
                    {
                        backgroundWorker1.ReportProgress(index++*100/Process,string.Format("Process Data{0}",i));
                        int exex = 0;
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            string s = Convert.ToString(row.Cells[0].Value);
                            if (s == "True")
                            {
                                con = conn.openConnection();
                                String sql = "Select * from HR_PAYROLL_DB";
                                cmd = new SqlCommand(sql, con);
                                cmd.CommandText = "Process_attendance_new";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                                cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                                cmd.Parameters.Add("@work_date", SqlDbType.DateTime);
                                cmd.Parameters["@work_date"].Value = dateTimePicker1.Text;
                                cmd.Parameters.Add("@till_Date", SqlDbType.DateTime);
                                cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;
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
                }
            }
            catch(Exception ex)
            {
                backgroundWorker1.CancelAsync();
                MessageBox.Show(ex.Message,"Tech Defenders BD",MessageBoxButtons.OK,MessageBoxIcon.Stop);
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
            label12.Text = e.ProgressPercentage.ToString() + "%";
        }

        private void button5_Click(object sender, EventArgs e)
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
                                label8.Text = reader[5].ToString();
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
                            cmd.CommandText = "Process_attendance_new_4Hours";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                            cmd.Parameters.Add("@work_date", SqlDbType.DateTime);
                            cmd.Parameters["@work_date"].Value = dateTimePicker1.Text;
                            cmd.Parameters.Add("@till_Date", SqlDbType.DateTime);
                            cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;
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
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Process_Attendance_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.O)
            {
                if (button_Gate.Visible == false)
                {
                    button_Gate.Visible = true;
                }
                else
                {
                    button_Gate.Visible = false;
                }
            }
        }
    }
}
