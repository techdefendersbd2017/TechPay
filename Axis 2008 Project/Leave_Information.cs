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
using TechDefenderSbd_HRM.View;

namespace TechDefenderSbd_HRM
{
    public partial class Leave_Informations_R : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Leave_Informations_R(string user_ID, string user)
        {
            InitializeComponent();
            label15.Text = user_ID;
            label16.Text = user;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            comboBox_Department.Text = string.Empty;
            C_Section.Text = string.Empty;
            comboBox_Line.Text = string.Empty;
            comboBox_Catagory.Text = string.Empty;
            comboBox_Floor.Text = string.Empty;
            comboBox_Designation.Text = string.Empty;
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

        private void comboBox_Line_Enter(object sender, EventArgs e)
        {

            //============================Line Load=================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Line";// where Section_Code='" + C_Section.SelectedValue + "'";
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

        private void C_Section_Click(object sender, EventArgs e)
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
                C_Section.DisplayMember = "Section_Name";
                C_Section.ValueMember = "Section_Code";
                C_Section.DataSource = ds.Tables[0];
                C_Section.Enabled = true;
                con.Close();
            }
        }

        private void comboBox_Designation_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation Order by Desigation_name Asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Designation.DisplayMember = "Desigation_name";
                comboBox_Designation.ValueMember = "Designation_Code";
                comboBox_Designation.DataSource = ds.Tables[0];
                comboBox_Designation.Enabled = true;
                con.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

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
            if (textBox2.Text != "")
            {
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox2.Text + ")";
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
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (comboBox2.Text != "Years Wise Annual Leave")
            {
                //===============================Delete Employee==================================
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
                                cmd.CommandText = "Pro_z_Test_ID_Delete";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                                cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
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
                                cmd.CommandText = "Pro_z_Test_ID";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                                cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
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
            }            
            else
            {
                //===============================Delete Employee==================================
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
                                cmd.Parameters["@Form_Code"].Value = label19.Text;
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
                                cmd.CommandText = "Pro_z_Test_ID_New";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                                cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                                cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                                cmd.Parameters["@User_ID"].Value = label15.Text;
                                cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                                cmd.Parameters["@Form_Code"].Value = label19.Text;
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
            }
            //================Employee_View==========================

            if (comboBox2.Text == "Annual Leave Payment Details")
            {
                //===============================Delete Employee==================================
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
                                cmd.Parameters["@Form_Code"].Value = label19.Text;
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
                                cmd.CommandText = "Pro_z_Test_ID_New";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                                cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                                cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                                cmd.Parameters["@User_ID"].Value = label15.Text;
                                cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                                cmd.Parameters["@Form_Code"].Value = label19.Text;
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
            }


            if (comboBox2.Text == "Employee Wise Leave Details")
            {
                prm = " and Emp_Wise_Dtls.Years ='" + dateTimePicker1.Value.Year + "'";
                reportName = "Employee_Wise_Leave_Report";
            }
            if (comboBox2.Text == "Leave Register")
            {
                prm = " and Leave_Register.Status =2";
                reportName = "Leave_Register";
            }
            if (comboBox2.Text == "Leave Summary")
            {
                prm = " and Emp_Wise_Dtls.Years ='" + dateTimePicker1.Value.Year + "'";
                reportName = "Employee_Wise_Leave_Report";
            }
            if (comboBox2.Text == "Monthly Leave Summary")
            {
                prm = " and Leave_Application.From_Date Between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and [Status]=1 and Catagory_Name in('Finishing Iron','Worker','Non Management')";
                reportName = "Monthly_Leave_Summary";
            }
            if (comboBox2.Text == "Monthly Leave Summary English")
            {
                prm = " and Leave_Application.From_Date Between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and [Status]=1 and Catagory_Name in('Production Staff','Office Staff','Visitor','Staff')";
                reportName = "Monthly_Leave_Summary_English";
            }
            if (comboBox2.Text == "Monthly Leave Summary Confirm")
            {
                prm = " and Leave_Application.From_Date Between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and [Status]=2 and Catagory_Name in('Finishing Iron','Worker','Non Management')";
                reportName = "Monthly_Leave_Summary";
            }
            if (comboBox2.Text == "Monthly Leave Summary English Confirm")
            {
                prm = " and Leave_Application.From_Date Between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and [Status]=2 and Catagory_Name in('Production Staff','Office Staff','Visitor','Staff')";
                reportName = "Monthly_Leave_Summary_English";
            }
            if (comboBox2.Text == "Years Wise Annual Leave")
            {
                prm = "and User_ID='" + label15.Text + "' and From_Code='" + label19.Text + "' ";
                reportName = "YearsWiseAnnulLeaveStatus";
            }
            if (comboBox2.Text == "Annual Leave Payment Details")
            {
                prm = "and User_ID='" + label15.Text + "' and From_Code='" + label19.Text + "' ";
                reportName = "EL_Pament_History";
            }
            Leave_Report_View rptview = new Leave_Report_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox2.Text == "Monthly Leave Summary")
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Apply_No,ID_no,Name,Designation,[Leave_Name] ,[From_Date],[Till_Date],[Apply_Days],[Catagory] FROM View_Leave_Application_For_List_View where ID_no in (" + textBox1.Text + ") and [Status]=1  and Catagory in('Non Management','Worker','Finishing Iron')";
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
                    string query = "SELECT Apply_No,ID_no,Name,Designation,[Leave_Name] ,[From_Date],[Till_Date],[Apply_Days] FROM View_Leave_Application_For_List_View where [Status]=1  and Catagory in('Non Management','Worker','Finishing Iron')";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            else if (comboBox2.Text == "Monthly Leave Summary English")
            {
                if (textBox1.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT Apply_No,ID_no,Name,Designation,[Leave_Name] ,[From_Date],[Till_Date],[Apply_Days] FROM View_Leave_Application_For_List_View where ID_no in (" + textBox1.Text + ") and [Status]=1  and Catagory in('Staff','Top Management','Visitor','Office Staff','Production Staff')";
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
                    string query = "SELECT Apply_No,ID_no,Name,Designation,[Leave_Name] ,[From_Date],[Till_Date],[Apply_Days] FROM View_Leave_Application_For_List_View where [Status]=1  and Catagory in('Staff','Top Management','Visitor','Office Staff','Production Staff')";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            else if (comboBox2.Text == "Monthly Leave Summary Confirm")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Apply_No,ID_no,Name,Designation,[Leave_Name] ,[From_Date],[Till_Date],[Apply_Days] FROM View_Leave_Application_For_List_View where [Status]=2  and Catagory in('Non Management','Worker','Finishing Iron')";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            else if (comboBox2.Text == "Monthly Leave Summary English Confirm")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Apply_No,ID_no,Name,Designation,[Leave_Name] ,[From_Date],[Till_Date],[Apply_Days] FROM View_Leave_Application_For_List_View where [Status]=2  and Catagory in('Staff','Top Management','Visitor','Office Staff','Production Staff')";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            else
            {
                if (textBox1.Text != "")
                {
                    if (comboBox_Resign_Status.Text != "All")
                    {
                        DataTable dt = null;
                        dt = new DataTable();
                        con = conn.openConnection();
                        string query = "SELECT ID_no,Name,Designation,ID_no as Apply_No  FROM View_Emp where ID_no in(" + textBox1.Text + ") and Resign_Status='" + comboBox_Resign_Status.Text + "'";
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
                        string query = "SELECT ID_no,Name,Designation,ID_no as Apply_No FROM View_Emp where ID_no in(" + textBox1.Text + ")";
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
                            SqlCommand cmd = new SqlCommand("Pro_Employee_View_Leave", con);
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
                    else if (comboBox_Resign_Status.Text == "New")
                    {
                        con = conn.openConnection();
                        {
                            SqlCommand cmd = new SqlCommand("Pro_Employee_View_Leave_New", con);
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
                            SqlCommand cmd = new SqlCommand("Pro_Employee_View_Leave_Seperation", con);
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
                    else if (comboBox_Resign_Status.Text == "All")
                    {
                        con = conn.openConnection();
                        {
                            SqlCommand cmd = new SqlCommand("Pro_Employee_View_Leave_All", con);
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
                    else
                    {
                        con = conn.openConnection();
                        {
                            SqlCommand cmd = new SqlCommand("Pro_Employee_View_Leave_Resign_Lefty_Others", con);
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
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void Leave_Informations_R_Load(object sender, EventArgs e)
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
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM View_User_Access_Reports where Menu=3 and user_id='" + label15.Text + "' order by Report_Name Asc ";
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

        private void comboBox_Catagory_Click_1(object sender, EventArgs e)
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

        private void comboBox_Designation_Click_1(object sender, EventArgs e)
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

        private void comboBox2_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM View_User_Access_Reports where Menu=3 and user_id='" + label15.Text + "' order by Report_Name Asc ";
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
    }
}
