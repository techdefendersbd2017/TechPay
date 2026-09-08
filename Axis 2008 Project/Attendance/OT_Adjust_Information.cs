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
    public partial class OT_Adjust_Information : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public OT_Adjust_Information(string user_ID, string user)
        {
            InitializeComponent();
            label15.Text = user_ID;
            //label16.Text = user;
        }

        private void button1_Click(object sender, EventArgs e)
        {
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
                            cmd.CommandText = "Pro_OT_Adjust_Check";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@From_Date", SqlDbType.DateTime);
                            cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@Till_Date", SqlDbType.DateTime);
                            cmd.Parameters["@Till_Date"].Value = dateTimePicker2.Text;

                            cmd.Parameters.Add("@Conditional_OT", SqlDbType.BigInt);
                            cmd.Parameters["@Conditional_OT"].Value = textBox1.Text;

                            cmd.Parameters.Add("@Week_off", SqlDbType.Bit);
                            cmd.Parameters["@Week_off"].Value = checkBox3.Checked;

                            cmd.Parameters.Add("@Festival_Holiday", SqlDbType.Bit);
                            cmd.Parameters["@Festival_Holiday"].Value = checkBox4.Checked;

                            cmd.Parameters.Add("@General_Holiday", SqlDbType.Bit);
                            cmd.Parameters["@General_Holiday"].Value = checkBox5.Checked;

                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Checked List View");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }           

            if (textBox2.Text != "")
            {
                if (comboBox_Resign_Status.Text != "All")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT * FROM View_OT_Adjust_Employees where ID_no in(" + textBox2.Text + ") and Resign_Status='" + comboBox_Resign_Status.Text + "' and [Form_Date]='" + dateTimePicker1.Text + "'and [Till_Date]='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            else
            {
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
                    //==============Designation============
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
                                foreach (DataGridViewRow row in dataGridView7.Rows)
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
                }
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_OT_Adjust_Emp_View", con);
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

        private void OT_Adjust_Information_Load(object sender, EventArgs e)
        {
            button1.Text = textBox1 .Text+ " Above OT Emp. View";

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
            //=======================Designation Level
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Designation_Catagory_ID,Designation_Catagory_Name FROM Designation_Catagory Order By Designation_Catagory_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView7.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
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

        private void button5_Click(object sender, EventArgs e)
        {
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
                            cmd.CommandText = "Pro_OT_Adjust_Process";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@From_Date", SqlDbType.DateTime);
                            cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@Till_Date", SqlDbType.DateTime);
                            cmd.Parameters["@Till_Date"].Value = dateTimePicker2.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Process Successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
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
                    row.Cells[dataGridViewCheckBoxColumn7.Name].Value = true;
                }
            }
            if (dataGridView3.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView3.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn5.Name].Value = true;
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
                    row.Cells[dataGridViewCheckBoxColumn6.Name].Value = true;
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
                    row.Cells[dataGridViewCheckBoxColumn7.Name].Value = false;
                }
            }
            if (dataGridView3.Visible == true)
            {
                foreach (DataGridViewRow row in dataGridView3.Rows)
                {
                    row.Cells[dataGridViewCheckBoxColumn5.Name].Value = false;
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
                    row.Cells[dataGridViewCheckBoxColumn6.Name].Value = false;
                }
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

        private void comboBox4_Click(object sender, EventArgs e)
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

        private void button6_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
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
                //==============Designation============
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
                            foreach (DataGridViewRow row in dataGridView7.Rows)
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
                else
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_Resign_Lefty_Others_In_OT_Adjusts", con);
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            button1.Text = textBox1.Text + " Above OT Emp. View";
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView7_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView6_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void comboBox_Designation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button26_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void comboBox_Catagory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void comboBox_Line_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox_Department_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void C_Section_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void comboBox_Resign_Status_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView8_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
