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
    public partial class Attendance_System : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";


        public Attendance_System(string user_ID, string user)
        {
            InitializeComponent();
            label15.Text = user_ID;
            label16.Text = user;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            dataGridView2.Visible = false;
            dataGridView3.Visible = false;
            dataGridView4.Visible = false;
            dataGridView5.Visible = false;
            dataGridView6.Visible = false;
            dataGridView7.Visible = false;
            dataGridView8.Visible = false;
            dataGridView9.Visible = false;
            //=======================TB_Department
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Department_Code,Department_Name FROM TB_Department Order By Department_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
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
                dataGridView3.DataSource = dt;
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
                dataGridView4.DataSource = dt;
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
            //=======================TB_Shift
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Shift_Code,Shift_Name FROM TB_Shift Order By Shift_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView7.DataSource = dt;
            } 
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            //{
            //    con = conn.openConnection();
            //    string Cmd = "SELECT * FROM TB_Department";
            //    SqlCommand cmd = new SqlCommand(Cmd, con);
            //    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
            //    DataSet ds = new DataSet();
            //    da.Fill(ds);
            //    cmd.ExecuteNonQuery();
            //    con.Close();
            //    comboBox_Department.DisplayMember = "Department_Name";
            //    comboBox_Department.ValueMember = "Department_Code";
            //    comboBox_Department.DataSource = ds.Tables[0];
            //    comboBox_Department.Enabled = true;
            //    con.Close();
            //}
        }


        private void comboBox_Department_Click(object sender, EventArgs e)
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
            }
            
        }



        private void C_Section_Click(object sender, EventArgs e)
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
            }
        }



        private void comboBox_Line_Click(object sender, EventArgs e)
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
            }
        }



        private void comboBox_Catagory_Click(object sender, EventArgs e)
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
            }
        }

        private void comboBox_Floor_Click(object sender, EventArgs e)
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
                comboBox_Floor.DisplayMember = "Floor_Name";
                comboBox_Floor.ValueMember = "Foor_code";
                comboBox_Floor.DataSource = ds.Tables[0];
                comboBox_Floor.Enabled = true;
                con.Close();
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //==============Departmenet============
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
                        foreach (DataGridViewRow row in dataGridView2.Rows)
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
                        foreach (DataGridViewRow row in dataGridView3.Rows)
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
                        foreach (DataGridViewRow row in dataGridView3.Rows)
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
                        foreach (DataGridViewRow row in dataGridView4.Rows)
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
                        foreach (DataGridViewRow row in dataGridView4.Rows)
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
            //==============Category============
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
                        foreach (DataGridViewRow row in dataGridView5.Rows)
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
            //==============Shift============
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
                                cmd.CommandText = "Pro_Selected_Shift_Delete";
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
                        foreach (DataGridViewRow row in dataGridView7.Rows)
                        {
                            string s = Convert.ToString(row.Cells[0].Value);
                            if (s == "True")
                            {
                                con = conn.openConnection();
                                String sql = "Select * from Schooldb";
                                cmd = new SqlCommand(sql, con);
                                cmd.CommandText = "Pro_Selected_Shift";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@Shift_Code", SqlDbType.BigInt);
                                cmd.Parameters["@Shift_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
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
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Employee_View_N", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                    cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                    cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView1.DataSource = dt;
                }
                con.Close();
            }


            //if (comboBox_Resign_Status.Text == "All")
            //{
            //    con = conn.openConnection();
            //    {
            //        SqlCommand cmd = new SqlCommand("Pro_Employee_View", con);
            //        cmd.CommandType = CommandType.StoredProcedure;
            //        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Section", C_Section.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Designation", comboBox_Designation.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Floor", comboBox_Floor.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
            //        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
            //        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
            //        DataTable dt = new DataTable();
            //        dt.Load(cmd.ExecuteReader());
            //        dataGridView1.DataSource = dt;
            //    }
            //    con.Close();
            //}
            //else if (comboBox_Resign_Status.Text == "Active")
            //{
            //    con = conn.openConnection();
            //    {
            //        SqlCommand cmd = new SqlCommand("Pro_Employee_View", con);
            //        cmd.CommandType = CommandType.StoredProcedure;
            //        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Section", C_Section.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Designation", comboBox_Designation.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Floor", comboBox_Floor.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
            //        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
            //        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
            //        DataTable dt = new DataTable();
            //        dt.Load(cmd.ExecuteReader());
            //        dataGridView1.DataSource = dt;
            //    }
            //    con.Close();
            //}
            //else if (comboBox_Resign_Status.Text == "Resign")
            //{
            //    con = conn.openConnection();
            //    {
            //        SqlCommand cmd = new SqlCommand("Pro_Employee_View_resign", con);
            //        cmd.CommandType = CommandType.StoredProcedure;
            //        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Section", C_Section.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Designation", comboBox_Designation.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Floor", comboBox_Floor.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
            //        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
            //        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
            //        DataTable dt = new DataTable();
            //        dt.Load(cmd.ExecuteReader());
            //        dataGridView1.DataSource = dt;
            //    }
            //    con.Close();
            //}
            //else if (comboBox_Resign_Status.Text == "Lefty")
            //{
            //    con = conn.openConnection();
            //    {
            //        SqlCommand cmd = new SqlCommand("Pro_Employee_View_Lefty", con);
            //        cmd.CommandType = CommandType.StoredProcedure;
            //        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Section", C_Section.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Designation", comboBox_Designation.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Floor", comboBox_Floor.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
            //        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
            //        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
            //        DataTable dt = new DataTable();
            //        dt.Load(cmd.ExecuteReader());
            //        dataGridView1.DataSource = dt;
            //    }
            //    con.Close();
            //}
            //else if (comboBox_Resign_Status.Text == "New")
            //{
            //    con = conn.openConnection();
            //    {
            //        SqlCommand cmd = new SqlCommand("Pro_Employee_View_New", con);
            //        cmd.CommandType = CommandType.StoredProcedure;
            //        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Section", C_Section.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Designation", comboBox_Designation.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Floor", comboBox_Floor.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
            //        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
            //        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
            //        DataTable dt = new DataTable();
            //        dt.Load(cmd.ExecuteReader());
            //        dataGridView1.DataSource = dt;
            //    }
            //    con.Close();
            //}
            //else if (comboBox_Resign_Status.Text == "Meternaty")
            //{
            //    con = conn.openConnection();
            //    {
            //        SqlCommand cmd = new SqlCommand("Pro_Employee_View", con);
            //        cmd.CommandType = CommandType.StoredProcedure;
            //        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Section", C_Section.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Designation", comboBox_Designation.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Floor", comboBox_Floor.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
            //        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
            //        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
            //        DataTable dt = new DataTable();
            //        dt.Load(cmd.ExecuteReader());
            //        dataGridView1.DataSource = dt;
            //    }
            //    con.Close();
            //}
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

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button94_Click(object sender, EventArgs e)
        {

        }

        private void button95_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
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
            //================================Job Card Original=====================
            //{
            //    try
            //    {
            //        string sql = "SELECT * FROM Attendance_View  where Work_date between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
            //        con = conn.openConnection();
            //        DataTable dt = new DataTable();
            //        SqlDataAdapter adpt = new SqlDataAdapter(sql, con);
            //        adpt.Fill(dt);
            //        Jobcard_Original report = new Jobcard_Original();
            //        report.SetDataSource(dt);
            //        Form_View f2 = new Form_View();
            //        f2.ShowReport(report);
            //        f2.ShowDialog();
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.Message);
            //    }
            //}
        }

        

        private void Attendance_System_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            //=======================TB_Branch
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Branch_Code,Branch_Name FROM TB_Branch Order By Branch_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView9.DataSource = dt;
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
            //=======================TB_Department
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Department_Code,Department_Name FROM TB_Department Order By Department_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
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
                dataGridView3.DataSource = dt;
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
                dataGridView4.DataSource = dt;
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
            //=======================Designation Level
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Designation_Catagory_ID,Designation_Catagory_Name FROM Designation_Catagory Order By Designation_Catagory_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView8.DataSource = dt;
            }
            //=======================TB_Shift
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Shift_Code,Shift_Name FROM TB_Shift Order By Shift_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView7.DataSource = dt;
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
                dataGridView10.DataSource = dt;
            } 
            //==============reports Load==============
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM View_User_Access_Reports where  Menu=2 and user_id='" + label15.Text + "' order by Report_Name Asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox3.DisplayMember = "Report_Name";
                comboBox3.ValueMember = "Report_Code";
                comboBox3.DataSource = ds.Tables[0];
                comboBox3.Enabled = true;
                con.Close();
            }

        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;

            if (dataGridView7.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = true;
                dataGridView8.Visible = false;
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
            }
        }


        private void button19_Click(object sender, EventArgs e)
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
            if (checkBox3.Checked == true)
            {
                //========Absent Report===========================================
                if (comboBox3.Text == "Absent Report")
                {
                    prm = " and att_status='Absent' and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    //prm = " and att_status='Absent' and datepart(month,Work_date) = '" + dateTimePicker1.Value.Month + "' and datepart(Year,Work_date) = '" + dateTimePicker1.Value.Year + "'";
                    reportName = "Absent_List";
                }
                //=============Present List========================
                else if (comboBox3.Text == "Present Report")
                {
                    prm = "and att_status in('Present','Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Present_List";
                }
                //=============Late List========================
                else if (comboBox3.Text == "Late in Report")
                {
                    prm = "and att_status in('Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Late_List";
                }
                //=============Early Out List========================
                else if (comboBox3.Text == "Early Out Report")
                {
                    prm = "and Early_min >0 and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Early_out_List";
                }
                //======================Single Punch Report=================================================
                else if (comboBox3.Text == "Single Punch Report")
                {
                    prm = "and att_status in('Present','Late','WO') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and  Att_Type_Code in(7,8,9)  and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "SinglePunch";
                }
                //=============All Status Report========================
                else if (comboBox3.Text == "All Status Report")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Daily_All_Status";
                }
                //======================Complince Job_Card=================================================
                else if (comboBox3.Text == "Job Card Report")
                {
                    prm = "and Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Jobcard_Complaince";
                }
                else if (comboBox3.Text == "Job Card")
                {
                    prm = "and Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Jobcard_Complaince_4Hours";
                }
                //=============Department Wise Summary Report========================
                else if (comboBox3.Text == "Department Wise Summary Report")
                {
                    prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Department_wise_Summary";
                }
                //=============Designation Wise Summary Report========================
                else if (comboBox3.Text == "Section wise Summary Report")
                {
                    prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Section_wise_Summary";
                }
                //=============Designation Wise Summary Report========================Sub section wise summary
                else if (comboBox3.Text == "Sub section wise summary")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "')and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Sub_Section_wise_Summary";
                }
                //=============Designation Wise Summary Report========================Sub section wise summary
                else if (comboBox3.Text == "Designation Wise Summary Report")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Daily_Attendance_Summary";
                }
                else if (comboBox3.Text == "Monthly Attendance Summary")
                {
                    prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "')and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Monthly_Attendance_Summary";
                }
            }
            else
            {
                //========Absent Report===========================================
                if (comboBox3.Text == "Absent Report")
                {
                    prm = " and att_status='Absent' and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    //prm = " and att_status='Absent' and datepart(month,Work_date) = '" + dateTimePicker1.Value.Month + "' and datepart(Year,Work_date) = '" + dateTimePicker1.Value.Year + "'";
                    reportName = "Absent_List";
                }
                //=============Present List========================
                else if (comboBox3.Text == "Present Report")
                {
                    prm = "and att_status in('Present','Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Present_List";
                }
                //=============Late List========================
                else if (comboBox3.Text == "Late in Report")
                {
                    prm = "and att_status in('Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Late_List";
                }
                //=============Early Out List========================
                else if (comboBox3.Text == "Early Out Report")
                {
                    prm = "and Early_min >0 and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Early_out_List";
                }
                //======================Single Punch Report=================================================
                else if (comboBox3.Text == "Single Punch Report")
                {
                    prm = "and att_status in('Present','Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and   Att_Type_Code in(7,8,9)   and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "SinglePunch";
                }
                //=============All Status Report========================
                else if (comboBox3.Text == "All Status Report")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Daily_All_Status";
                }
                //======================Complince Job_Card=================================================
                else if (comboBox3.Text == "Job Card Report")
                {
                    prm = "and datepart(month,Work_date) = '" + dateTimePicker1.Value.Month + "' and datepart(Year,Work_date) = '" + dateTimePicker1.Value.Year + "' and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Jobcard_Complaince";
                }
                else if (comboBox3.Text == "Job Card")
                {
                    prm = "and datepart(month,Work_date) = '" + dateTimePicker1.Value.Month + "' and datepart(Year,Work_date) = '" + dateTimePicker1.Value.Year + "' and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Jobcard_Complaince_4Hours";
                }
                //=============Department Wise Summary Report========================
                else if (comboBox3.Text == "Department Wise Summary Report")
                {
                    prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Department_wise_Summary";
                }
                //=============Designation Wise Summary Report========================
                else if (comboBox3.Text == "Section wise Summary Report")
                {
                    prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Section_wise_Summary";
                }
                //=============Designation Wise Summary Report========================Sub section wise summary
                else if (comboBox3.Text == "Sub section wise summary")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "')and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Sub_Section_wise_Summary";
                }
                //=============Designation Wise Summary Report========================Sub section wise summary
                else if (comboBox3.Text == "Designation Wise Summary Report")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Daily_Attendance_Summary";
                }
                else if (comboBox3.Text == "Monthly Attendance Summary")
                {
                    prm = "and Month ='" + dateTimePicker1.Value.Month + "'and Yeras ='" + dateTimePicker1.Value.Year + "'  and  User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Monthly_Attendance_Summary";
                }
            }
            
            Form_View rptview = new Form_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;



        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //if (comboBox3.Text == "In Out Monitor")
            //{
            //    label1.Visible = true;
            //    checkBox4.Visible = true;
            //    comboBox1.Visible = true;
            //    dateTimePicker3.Visible = true;
            //    button2.Visible = true;
            //    button6.Visible = true;
            //    button7.Visible = true;
            //}
            //else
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
                
                if (checkBox3.Checked == true)
                {
                    if (comboBox3.Text == "Night Bill Summary")
                    {
                        prm = "and Bill_Status not in(11) and User_ID='" + label15.Text + "' and From_Code=1 and emp_Attendance.Work_Date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                        reportName = "Night_Bill_Summary";
                    }
                    if (comboBox3.Text == "Tiffin Bill Summary")
                    {
                        prm = " and Bill_Status in(11) and User_ID='" + label15.Text + "' and From_Code=1 and emp_Attendance.Work_Date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                        reportName = "Tiffin_Bill_Summary";
                    }
                    if (comboBox3.Text == "Holiday Bill Summary")
                    {
                        prm = " and User_ID='" + label15.Text + "' and From_Code=1 and emp_Attendance.Work_Date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                        reportName = "Holiday_Bill_Summary";
                    }
                    if (comboBox3.Text == "Night Bill")
                    {
                        prm = "and Bill_Status not in(11) and User_ID='" + label15.Text + "' and From_Code=1 and Work_Date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                        reportName = "Night_Bill";
                    }
                    if (comboBox3.Text == "Tiffin Bill")
                    {
                        prm = " and Bill_Status in(11) and User_ID='" + label15.Text + "' and From_Code=1 and Work_Date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                        reportName = "Tiffin_Bill";
                    }
                    if (comboBox3.Text == "Holiday Bill")
                    {
                        prm = " and User_ID='" + label15.Text + "' and From_Code=1 and Work_Date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                        reportName = "Holiday_Bill";
                    }
                    if (comboBox3.Text == "Absent Report")
                    {
                        prm = " and att_status='Absent' and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Absent_List";
                    }
                    if (comboBox3.Text == "Present Report")
                    {
                        prm = "and att_status in ('Present','Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1 ";
                        reportName = "Daily_Present_List_Original";
                    }
                    else if (comboBox3.Text == "Late in Report")
                    {
                        prm = "and att_status in('Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1 ";
                        reportName = "Daily_Late_List_Original";
                    }
                    else if (comboBox3.Text == "Early Out Report")
                    {
                        prm = "and Early_min >0 and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "')and User_ID='" + label15.Text + "' and From_Code=1 ";
                        reportName = "Daily_Early_out_List_Original";
                    }
                    else if (comboBox3.Text == "All Status Report")
                    {
                        prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1 ";
                        reportName = "Daily_All_Status_Original";
                    }
                    else if (comboBox3.Text == "Job Card")
                    {
                        prm = "and Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Jobcard_Original";
                    }
                    else if (comboBox3.Text == "Job Card Report")
                    {
                        prm = "and Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Jobcard_Original";
                    }
                    else if (comboBox3.Text == "Weekly Working Hours")
                    {
                        prm = "and Adjustable_Employee_List.Form_Date = '" + dateTimePicker1.Text + "' and Adjustable_Employee_List.Till_Date='" + dateTimePicker2.Text + "'and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Weekly_Working_Hours_Report";
                    }
                    else if (comboBox3.Text == "Weekly OT sheet")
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
                                    cmd.CommandText = "Pro_Weekly_OT_Hours_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                                    cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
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
                                    cmd.CommandText = "Pro_Weekly_OT_Hours";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                                    cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@From_Date", SqlDbType.DateTime);
                                    cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;
                                    cmd.Parameters.Add("@Till_Date", SqlDbType.DateTime);
                                    cmd.Parameters["@Till_Date"].Value = dateTimePicker2.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                        if (comboBox1.Text == "Equal")
                        {
                            prm = "and Weekly_OT_Hours.From_Date= '" + dateTimePicker1.Text + "' and Weekly_OT_Hours.Till_Date='" + dateTimePicker2.Text + "' and Weekly_OT_Hours.Total_OT ='" + textBox1.Text + "' and User_ID='" + label15.Text + "' and From_Code=1";
                            reportName = "Weekly_OT_sheet";
                        }
                        else if (comboBox1.Text == "Between")
                        {
                            prm = "and Weekly_OT_Hours.From_Date= '" + dateTimePicker1.Text + "' and Weekly_OT_Hours.Till_Date='" + dateTimePicker2.Text + "' and Weekly_OT_Hours.Total_OT between'" + textBox1.Text + "' and '" + textBox3.Text + "' and User_ID='" + label15.Text + "' and From_Code=1";
                            reportName = "Weekly_OT_sheet";
                        }
                        else if (comboBox1.Text == "Greater than")
                        {
                            prm = "and Weekly_OT_Hours.From_Date= '" + dateTimePicker1.Text + "' and Weekly_OT_Hours.Till_Date='" + dateTimePicker2.Text + "' and Weekly_OT_Hours.Total_OT >'" + textBox1.Text + "' and User_ID='" + label15.Text + "' and From_Code=1";
                            reportName = "Weekly_OT_sheet";
                        }
                        else if (comboBox1.Text == "Less Than")
                        {
                            prm = "and Weekly_OT_Hours.From_Date= '" + dateTimePicker1.Text + "' and Weekly_OT_Hours.Till_Date='" + dateTimePicker2.Text + "' and Weekly_OT_Hours.Total_OT <'" + textBox1.Text + "' and User_ID='" + label15.Text + "' and From_Code=1";
                            reportName = "Weekly_OT_sheet";
                        }
                        else
                        {
                            MessageBox.Show("Please check your condition");
                        }
                    }
                    else if (comboBox3.Text == "Single Punch Report")
                    {
                        prm = " and att_status in('Present','Late','WO','FH','GH') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "')  and  Att_Type_Code in(7,8,9) and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "SinglePunch_Original";
                    }
                    else if (comboBox3.Text == "Holiday Present List")
                    {
                        prm = "and org_in_time is Not Null and  att_status in ('WO','H') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Daily_Present_List_Week_Off";
                    }
                    else if (comboBox3.Text == "Monthly Late Reports")
                    {
                        prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and  att_status in ('Late') and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Late_Formate_For_Approved";
                    }
                    else if (comboBox3.Text == "Late Mercy Report")
                    {
                        prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and  att_status in ('Late') and OT_Hour_10PM=0 and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Late_Mercy_Report";
                    }
                    else if (comboBox3.Text == "Attendance Register")
                    {
                        prm = "and Month ='" + dateTimePicker1.Value.Month + "'and Yeras ='" + dateTimePicker1.Value.Year + "'  and  User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Attendance_Register";
                    }
                    else if (comboBox3.Text == "Early Out Deduction List")
                    {
                        prm = "and Lanch_out_Minite>0 and Months ='" + dateTimePicker1.Value.Month + "'and Years ='" + dateTimePicker1.Value.Year + "'  and  User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Lunch_out_Deduct_list";
                    }                    
                    else if (comboBox3.Text == "Monthly Attendance Summary")
                    {
                        prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "')and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Monthly_Attendance_Summary_org";
                    }
                    else if (comboBox3.Text == "Deduction OT Sheet")
                    {
                        prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "')and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Desuction_OT_Sheet_org";
                    }
                    if (comboBox3.Text == "Tiffin / Night Bill")
                    {
                        prm = " and User_ID='" + label15.Text + "' and From_Code=1 and Work_Date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                        reportName = "Tiffin_Bill_By_Date";
                    }
                }
                else
                {
                    if (comboBox3.Text == "Night Bill Summary")
                    {
                        prm = "and Bill_Status not in(11) and User_ID='" + label15.Text + "' and From_Code=1 and emp_Attendance.Work_Date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "'";
                        reportName = "Night_Bill_Summary";
                    }
                    if (comboBox3.Text == "Tiffin Bill Summary")
                    {
                        prm = " and Bill_Status in(11) and User_ID='" + label15.Text + "' and From_Code=1 and emp_Attendance.Work_Date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "'";
                        reportName = "Tiffin_Bill_Summary";
                    }
                    if (comboBox3.Text == "Holiday Bill Summary")
                    {
                        prm = " and User_ID='" + label15.Text + "' and From_Code=1 and emp_Attendance.Work_Date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "'";
                        reportName = "Holiday_Bill_Summary";
                    }
                    if (comboBox3.Text == "Night Bill")
                    {
                        prm = "and Bill_Status not in(11) and User_ID='" + label15.Text + "' and From_Code=1 and emp_Attendance.Work_date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "'";
                        reportName = "Night_Bill";
                    }
                    if (comboBox3.Text == "Tiffin Bill")
                    {
                        prm = " and Bill_Status in(11) and User_ID='" + label15.Text + "' and From_Code=1 and emp_Attendance.Work_date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "'";
                        reportName = "Tiffin_Bill";
                    }
                    if (comboBox3.Text == "Holiday Bill")
                    {
                        prm = " and User_ID='" + label15.Text + "' and From_Code=1 and emp_Attendance.Work_date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "'";
                        reportName = "Holiday_Bill";
                    }
                    if (comboBox3.Text == "Tiffin / Night Bill")
                    {
                        prm = " and User_ID='" + label15.Text + "' and From_Code=1 and Work_Date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                        reportName = "Tiffin_Bill_By_Date";
                    }
                    if (comboBox3.Text == "Absent Report")
                    {
                        prm = " and att_status='Absent' and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Daily_Absent_List";
                    }
                    if (comboBox3.Text == "Present Report")
                    {
                        prm = "and att_status in ('Present','Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1 ";
                        reportName = "Daily_Present_List_Original";
                    }
                    else if (comboBox3.Text == "Late in Report")
                    {
                        prm = "and att_status in('Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1 ";
                        reportName = "Daily_Late_List_Original";
                    }
                    else if (comboBox3.Text == "Early Out Report")
                    {
                        prm = "and Early_min >0 and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "')and User_ID='" + label15.Text + "' and From_Code=1 ";
                        reportName = "Daily_Early_out_List_Original";
                    }
                    else if (comboBox3.Text == "All Status Report")
                    {
                        prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1 ";
                        reportName = "Daily_All_Status_Original";
                    }

                    else if (comboBox3.Text == "Job Card Report")
                    {
                        prm = "and datepart(month,Work_date) = '" + dateTimePicker1.Value.Month + "' and datepart(Year,Work_date) = '" + dateTimePicker1.Value.Year + "'and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Jobcard_Original";
                    }
                    else if (comboBox3.Text == "Single Punch Report")
                    {
                        prm = " and att_status in('Present','Late','WO','FH','GH') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "')  and  Att_Type_Code in(7,8,9)  and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "SinglePunch_Original";
                    }
                    else if (comboBox3.Text == "Holiday Present List")
                    {
                        prm = "and org_in_time is Not Null and  att_status in ('WO','H') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Daily_Present_List_Week_Off";
                    }
                    else if (comboBox3.Text == "Monthly Late Reports")
                    {
                        prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and  att_status in ('Late') and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Late_Formate_For_Approved";
                    }
                    else if (comboBox3.Text == "Late Mercy Report")
                    {
                        prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and  att_status in ('Late') and OT_Hour_10PM=0 and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Late_Mercy_Report";
                    }
                    else if (comboBox3.Text == "Attendance Register")
                    {
                        prm = "and Month ='" + dateTimePicker1.Value.Month + "'and Yeras ='" + dateTimePicker1.Value.Year + "'  and  User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Attendance_Register";
                    }
                    else if (comboBox3.Text == "Early Out Deduction List")
                    {
                        prm = "and Lanch_out_Minite>0 and Months ='" + dateTimePicker1.Value.Month + "'and Years ='" + dateTimePicker1.Value.Year + "'  and  User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Lunch_out_Deduct_list";
                    }
                    else if (comboBox3.Text == "Monthly Attendance Summary")
                    {
                        prm = "and datepart(month,Work_date) = '" + dateTimePicker1.Value.Month + "' and datepart(Year,Work_date) = '" + dateTimePicker1.Value.Year + "'and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Monthly_Attendance_Summary_org";
                    }
                    else if (comboBox3.Text == "Deduction OT Sheet")
                    {
                        prm = "and datepart(month,Work_date) = '" + dateTimePicker1.Value.Month + "' and datepart(Year,Work_date) = '" + dateTimePicker1.Value.Year + "'and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Desuction_OT_Sheet_org";
                    }
                    else if (comboBox3.Text == "Job Card")
                    {
                        prm = "and datepart(month,Work_date) = '" + dateTimePicker1.Value.Month + "' and datepart(Year,Work_date) = '" + dateTimePicker1.Value.Year + "'and User_ID='" + label15.Text + "' and From_Code=1";
                        reportName = "Jobcard_Original";
                    }
                }

                Form_View rptview = new Form_View();
                rptview.Show();
                rptview.WindowState = FormWindowState.Maximized;
                //rptview.Show();
                //rptview.WindowState = FormWindowState.Maximized;
            }

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (comboBox4.Text == "In Out Monitor")
            //{
            //    label19.Visible = true;
            //    dateTimePicker4.Visible = true;
            //    //label18.Visible = true;
            //    dateTimePicker3.Visible = true;
            //}
            //else
            //{
            //    label19.Visible = false;
            //    dateTimePicker4.Visible = false;
            //    //label18.Visible = false;
            //    dateTimePicker3.Visible = false;
            //}
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            if (textBox2.Text != "")
            {
                if (comboBox_Resign_Status.Text!="All")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox2.Text + ") and Resign_Status='" + comboBox_Resign_Status.Text + "'";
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
                    string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox2.Text + ")";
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
                            foreach (DataGridViewRow row in dataGridView9.Rows)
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
                            foreach (DataGridViewRow row in dataGridView9.Rows)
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
                            foreach (DataGridViewRow row in dataGridView2.Rows)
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
                            foreach (DataGridViewRow row in dataGridView2.Rows)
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
                            foreach (DataGridViewRow row in dataGridView3.Rows)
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
                            foreach (DataGridViewRow row in dataGridView3.Rows)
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
                            foreach (DataGridViewRow row in dataGridView4.Rows)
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
                            foreach (DataGridViewRow row in dataGridView4.Rows)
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
                //==============Category============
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
                            foreach (DataGridViewRow row in dataGridView5.Rows)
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
                //==============Shift============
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
                                    cmd.CommandText = "Pro_Selected_Shift_Delete";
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
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Shift";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Shift_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Shift_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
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
                //==============Designation Level============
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
                                    cmd.CommandText = "Pro_Selected_Designation_Delete_Lavel";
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
                            foreach (DataGridViewRow row in dataGridView8.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation_Level";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Designation_Lavel_ID", SqlDbType.BigInt);
                                    cmd.Parameters["@Designation_Lavel_ID"].Value = Convert.ToInt32(row.Cells[1].Value);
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
                //==============Floor============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView10.Rows)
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
                            foreach (DataGridViewRow row in dataGridView10.Rows)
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
                if (comboBox_Resign_Status.Text=="Active")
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
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_All", con);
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

        private void label21_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Attendance_System_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.O)
            {
                if (button1.Visible == false)
                {
                    button1.Visible = true;
                }
                else
                {
                    button1.Visible = false;
                }
            }
            //if (e.Alt && e.KeyCode == Keys.S)
            //{
            //    if (button5.Visible == false)
            //    {
            //        button5.Visible = true;
            //    }
            //    else
            //    {
            //        button5.Visible = false;
            //    }
            //}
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
                    row.Cells[Column5.Name].Value = true;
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
            if (dataGridView7.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView7.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn5.Name].Value = true;
                }
            }
            if (dataGridView8.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView8.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn6.Name].Value = true;
                }
            } 
            if (dataGridView9.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView9.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn7.Name].Value = true;
                }
            }
            if (dataGridView10.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView9.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn8.Name].Value = true;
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
                    row.Cells[Column5.Name].Value = false;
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
            if (dataGridView7.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView7.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn5.Name].Value = false;
                }
            } 
            if (dataGridView8.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView8.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn6.Name].Value = false;
                }
            } 
            if (dataGridView9.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView9.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn7.Name].Value = false;
                }
            } 
            if (dataGridView10.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView9.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn8.Name].Value = false;
                }
            }
        }

        private void comboBox_Department_MouseEnter(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                dateTimePicker2.Enabled = true;
                checkBox3.Text = "From Date";
            }
            else
            {
                dateTimePicker2.Enabled = false;
                checkBox3.Text = "From Month";
            }
        }

        private void button5_Click_1(object sender, EventArgs e)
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
            if (checkBox3.Checked == true)
            {
                //========Absent Report===========================================
                if (comboBox3.Text == "Absent Report")
                {
                    prm = " and att_status='Absent' and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    //prm = " and att_status='Absent' and datepart(month,Work_date) = '" + dateTimePicker1.Value.Month + "' and datepart(Year,Work_date) = '" + dateTimePicker1.Value.Year + "'";
                    reportName = "Absent_List";
                }
                //=============Present List========================
                else if (comboBox3.Text == "Present Report")
                {
                    prm = "and att_status in('Present','Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Present_List2";
                }
                //=============Late List========================
                else if (comboBox3.Text == "Late in Report")
                {
                    prm = "and att_status in('Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Present_List2";
                }
                //=============Early Out List========================
                else if (comboBox3.Text == "Early Out Report")
                {
                    prm = "and Early_min >0 and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Early_out_List";
                }
                //======================Single Punch Report=================================================
                else if (comboBox3.Text == "Single Punch Report")
                {
                    prm = "and att_status in('Present','Late','WO') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and  Att_Type_Code in(7,8,9)  and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "SinglePunch2";
                }
                //=============All Status Report========================
                else if (comboBox3.Text == "All Status Report")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Daily_All_Status2";
                }
                //======================Complince Job_Card=================================================
                else if (comboBox3.Text == "Job Card Report")
                {
                    prm = "and Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Jobcard_Complaince2";
                }
                //=============Department Wise Summary Report========================
                else if (comboBox3.Text == "Department Wise Summary Report")
                {
                    prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Department_wise_Summary";
                }
                //=============Designation Wise Summary Report========================
                else if (comboBox3.Text == "Section wise Summary Report")
                {
                    prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Section_wise_Summary";
                }
                //=============Designation Wise Summary Report========================Sub section wise summary
                else if (comboBox3.Text == "Sub section wise summary")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "')and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Sub_Section_wise_Summary";
                }
                //=============Designation Wise Summary Report========================Sub section wise summary
                else if (comboBox3.Text == "Designation Wise Summary Report")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Daily_Attendance_Summary";
                }
                else if (comboBox3.Text == "Monthly Attendance Summary")
                {
                    prm = "and Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Monthly_Attendance_Summary2";
                }
            }
            else
            {
                //========Absent Report===========================================
                if (comboBox3.Text == "Absent Report")
                {
                    prm = " and att_status='Absent' and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    //prm = " and att_status='Absent' and datepart(month,Work_date) = '" + dateTimePicker1.Value.Month + "' and datepart(Year,Work_date) = '" + dateTimePicker1.Value.Year + "'";
                    reportName = "Absent_List";
                }
                //=============Present List========================
                else if (comboBox3.Text == "Present Report")
                {
                    prm = "and att_status in('Present','Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Present_List2";
                }
                //=============Late List========================
                else if (comboBox3.Text == "Late in Report")
                {
                    prm = "and att_status in('Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Present_List2";
                }
                //=============Early Out List========================
                else if (comboBox3.Text == "Early Out Report")
                {
                    prm = "and Early_min >0 and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "Daily_Early_out_List";
                }
                //======================Single Punch Report=================================================
                else if (comboBox3.Text == "Single Punch Report")
                {
                    prm = "and att_status in('Present','Late') and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and   Att_Type_Code in(7,8,9)   and User_ID='" + label15.Text + "'  and From_Code=1";
                    reportName = "SinglePunch2";
                }
                //=============All Status Report========================
                else if (comboBox3.Text == "All Status Report")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Daily_All_Status2";
                }
                //======================Complince Job_Card=================================================
                else if (comboBox3.Text == "Job Card Report")
                {
                    prm = "and datepart(month,Work_date) = '" + dateTimePicker1.Value.Month + "' and datepart(Year,Work_date) = '" + dateTimePicker1.Value.Year + "' and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Jobcard_Complaince2";
                }
                //=============Department Wise Summary Report========================
                else if (comboBox3.Text == "Department Wise Summary Report")
                {
                    prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Department_wise_Summary";
                }
                //=============Designation Wise Summary Report========================
                else if (comboBox3.Text == "Section wise Summary Report")
                {
                    prm = "and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Section_wise_Summary";
                }
                //=============Designation Wise Summary Report========================Sub section wise summary
                else if (comboBox3.Text == "Sub section wise summary")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "')and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Sub_Section_wise_Summary";
                }
                //=============Designation Wise Summary Report========================Sub section wise summary
                else if (comboBox3.Text == "Designation Wise Summary Report")
                {
                    prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Daily_Attendance_Summary";
                }
                else if (comboBox3.Text == "Monthly Attendance Summary")
                {
                    prm = "and Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and User_ID='" + label15.Text + "' and From_Code=1";
                    reportName = "Monthly_Attendance_Summary2";
                }
            }

            Form_View rptview = new Form_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBox3.Text == "Weekly OT sheet")
            {
                if (comboBox1.Text == "Between")
                {
                    textBox3.Visible = true;
                    label2.Visible = true;
                }
                else
                {
                    textBox3.Visible = false;
                    label2.Visible = false;
                }
            }
            else
            {
                if (comboBox1.Text == "Between")
                {
                    checkBox5.Visible = true;
                    dateTimePicker4.Visible = true;
                }
                else
                {
                    checkBox5.Visible = false;
                    dateTimePicker4.Visible = false;
                }
            }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox3.Text == "In Out Monitor")
            {
                label1.Visible = true;
                checkBox4.Visible = true;
                comboBox1.Visible = true;
                dateTimePicker3.Visible = true;
                button2.Visible = true;
                button6.Visible = true;
                button7.Visible = true;
            }
            if (comboBox3.Text == "Weekly OT sheet")
            {
                label1.Visible = true;
                label2.Visible = true;
                comboBox1.Visible = true;
                textBox1.Visible = true;
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (textBox2.Text != "")
            {
                if (comboBox_Resign_Status.Text != "All")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox2.Text + ") and Resign_Status='" + comboBox_Resign_Status.Text + "'";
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
                    string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            else
            {
                //==============Departmenet============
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
                            foreach (DataGridViewRow row in dataGridView2.Rows)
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
                            foreach (DataGridViewRow row in dataGridView3.Rows)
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
                            foreach (DataGridViewRow row in dataGridView3.Rows)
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
                            foreach (DataGridViewRow row in dataGridView4.Rows)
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
                            foreach (DataGridViewRow row in dataGridView4.Rows)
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
                //==============Category============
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
                            foreach (DataGridViewRow row in dataGridView5.Rows)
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
                //==============Shift============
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
                                    cmd.CommandText = "Pro_Selected_Shift_Delete";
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
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Shift";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Shift_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Shift_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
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
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_In_Out_Monitor", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label19.Text.ToString());
                        cmd.Parameters.AddWithValue("@Condition_Type", comboBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Time", dateTimePicker3.Text.ToString());
                        cmd.Parameters.AddWithValue("@Till_Time", dateTimePicker4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Next_Day_From", checkBox4.Checked.ToString());
                        cmd.Parameters.AddWithValue("@Next_Day_Till", checkBox5.Checked.ToString());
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
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_All", con);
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

        private void button7_Click_1(object sender, EventArgs e)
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
            {
                prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1 ";
                reportName = "Daily_Present_List_Original";
                Form_View rptview = new Form_View();
                rptview.Show();
                rptview.WindowState = FormWindowState.Maximized;
            }
        }

        private void button6_Click_1(object sender, EventArgs e)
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
            {
                prm = " and (Work_date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker1.Text + "') and User_ID='" + label15.Text + "' and From_Code=1 ";
                reportName = "Daily_Tiffin_Employee_Summary";
                Form_View rptview = new Form_View();
                rptview.Show();
                rptview.WindowState = FormWindowState.Maximized;
            }
        }

        private void comboBox4_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;

            if (dataGridView8.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
                dataGridView8.Visible = true;
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
            }
        }

        private void comboBox5_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;

            if (dataGridView9.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
                dataGridView8.Visible = false;
                dataGridView9.Visible = true;
                dataGridView10.Visible = false;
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
            }
        }

        private void comboBox3_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM View_User_Access_Reports where  Menu=2 and user_id='" + label15.Text + "' order by Report_Name Asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox3.DisplayMember = "Report_Name";
                comboBox3.ValueMember = "Report_Code";
                comboBox3.DataSource = ds.Tables[0];
                comboBox3.Enabled = true;
                con.Close();
            }
        }

        private void comboBox6_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;

            if (dataGridView10.Visible == false)
            {
                dataGridView2.Visible = false;
                dataGridView3.Visible = false;
                dataGridView4.Visible = false;
                dataGridView5.Visible = false;
                dataGridView6.Visible = false;
                dataGridView7.Visible = false;
                dataGridView8.Visible = false;
                dataGridView9.Visible = false;
                dataGridView10.Visible = true;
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
                dataGridView9.Visible = false;
                dataGridView10.Visible = false;
            }
        }













    }
}
