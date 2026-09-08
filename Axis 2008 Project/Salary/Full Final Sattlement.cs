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
    public partial class Full_Final_Sattlement : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Full_Final_Sattlement()
        {
            InitializeComponent();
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
                comboBox_Catagory.DisplayMember = "Catagory_Name";
                comboBox_Catagory.ValueMember = "Catagory_Code";
                comboBox_Catagory.DataSource = ds.Tables[0];
                comboBox_Catagory.Enabled = true;
                con.Close();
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
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation";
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

        private void button2_Click(object sender, EventArgs e)
        {
            //if (comboBox_Resign_Status.Text == "Active")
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
            //else if (comboBox_Resign_Status.Text == "Termination ")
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
            //else 
            if (textBox1.Text != "")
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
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
            //{
            //    foreach (DataGridViewRow row in dataGridView1.Rows)
            //    {
            //        row.Cells[Column1.Name].Value = true;
            //    }
            //}
        }

        private void Full_Final_Sattlement_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                date_last_month_salary.Enabled = true;
            }
            else 
            {
                date_last_month_salary.Enabled = false;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                date_Anual_Leave_Payment.Enabled = true;
            }
            else
            {
                date_Anual_Leave_Payment.Enabled = false;
            }
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked == true)
            {
                dateTimePicker8.Enabled = true;
            }
            else
            {
                dateTimePicker8.Enabled = false;
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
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
                        cmd.Parameters["@Payment_Date"].Value = dateTimePicker3.Text;

                        //cmd.Parameters.Add("@Last_Month_Salary", SqlDbType.Date);
                        //cmd.Parameters["@Last_Month_Salary"].Value = date_last_month_salary.Text;

                        //cmd.Parameters.Add("@anual_Leave_Payment_month", SqlDbType.Date);
                        //cmd.Parameters["@anual_Leave_Payment_month"].Value = date_Anual_Leave_Payment.Text;

                        //cmd.Parameters.Add("@Festival_Bonus_Payment", SqlDbType.Date);
                        //cmd.Parameters["@Festival_Bonus_Payment"].Value = dateTimePicker8.Text;

                        //cmd.Parameters.Add("@Salary", SqlDbType.Bit);
                        //cmd.Parameters["@Salary"].Value = checkBox1.Checked;

                        //cmd.Parameters.Add("@anual_Leave", SqlDbType.Bit);
                        //cmd.Parameters["@anual_Leave"].Value = checkBox2.Checked;

                        //cmd.Parameters.Add("@Festival", SqlDbType.Bit);
                        //cmd.Parameters["@Festival"].Value = checkBox5.Checked;

                        //cmd.Parameters.Add("@Notice_Pay_Days", SqlDbType.BigInt);
                        //cmd.Parameters["@Notice_Pay_Days"].Value = textBox2.Text;

                        //cmd.Parameters.Add("@In_Word_Bangla", SqlDbType.VarChar);
                        //cmd.Parameters["@In_Word_Bangla"].Value = textBox4.Text;

                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
