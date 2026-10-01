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

namespace TechDefenderSbd_HRM.Employee
{
    public partial class Employee_Seperations : Form
    {
        SqlConnection con;
        Connection_HR conn=new Connection_HR ();
        SqlCommand cmd;

        public Employee_Seperations(string user)
        {
            InitializeComponent();
            label14.Text = user;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT [ID_no],[Name],[Designation],[Joining_Date],[Department],[Section],[Resign_Status],[Resign_Date] FROM Employee_information_new where ID_no in(" + textBox_ID_No.Text + ") and Resign_Status='Active'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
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
                        cmd.CommandText = "Pro_Employee_Seperation_Information";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[2].Value);

                        cmd.Parameters.Add("@Resign_Status", SqlDbType.BigInt);
                        cmd.Parameters["@Resign_Status"].Value = comboBox1.SelectedValue;

                        cmd.Parameters.Add("@Resign_Date", SqlDbType.Date);
                        cmd.Parameters["@Resign_Date"].Value = dateTimePicker2.Text;

                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Save Successfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void Employee_Seperations_Load(object sender, EventArgs e)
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
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Seperation_Status where Seperation_Code<>1";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Seperation_Name";
                comboBox1.ValueMember = "Seperation_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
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
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Section";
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
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Line";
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
            
            //========================TB_Catagory
            //con = conn.openConnection();
            //{
            //    cmd = new SqlCommand("Select Catagory_Name from TB_Catagory order By Catagory_Name asc ", con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        Auto_search.Add(reader.GetString(0));
            //    }
            //    comboBox_Catagory.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //    comboBox_Catagory.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    comboBox_Catagory.AutoCompleteCustomSource = Auto_search;

            //}
            //con.Close();
            ////========================TB_Department
            //con = conn.openConnection();
            //{
            //    cmd = new SqlCommand("Select Department_Name from TB_Department order By Department_Name asc ", con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        Auto_search.Add(reader.GetString(0));
            //    }
            //    comboBox_Department.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //    comboBox_Department.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    comboBox_Department.AutoCompleteCustomSource = Auto_search;

            //}
            //con.Close();
            ////========================TB_Section
            //con = conn.openConnection();
            //{
            //    cmd = new SqlCommand("Select Section_Name from TB_Section order By Section_Name asc ", con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        Auto_search.Add(reader.GetString(0));
            //    }
            //    C_Section.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //    C_Section.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    C_Section.AutoCompleteCustomSource = Auto_search;

            //}
            //con.Close();
            ////========================TB_Line
            //con = conn.openConnection();
            //{
            //    cmd = new SqlCommand("Select Line_Name from TB_Line order By Line_Name asc ", con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        Auto_search.Add(reader.GetString(0));
            //    }
            //    comboBox_Line.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //    comboBox_Line.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    comboBox_Line.AutoCompleteCustomSource = Auto_search;

            //}
            //con.Close();
            ////========================TB_Line
            //con = conn.openConnection();
            //{
            //    cmd = new SqlCommand("Select Desigation_name from TB_Designation order By Desigation_name asc ", con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        Auto_search.Add(reader.GetString(0));
            //    }
            //    comboBox_Designation.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //    comboBox_Designation.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    comboBox_Designation.AutoCompleteCustomSource = Auto_search;

            //}
            //con.Close();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            

        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                 
            }
        }

        private void textBox_ID_No_Click(object sender, EventArgs e)
        {
            if (textBox_ID_No.Text == "Employee ID")
            {
                textBox_ID_No.Text = string.Empty;
            }
            textBox_ID_No.ForeColor = Color.Black;

        }

        private void textBox_ID_No_TextChanged(object sender, EventArgs e)
        {
            textBox_ID_No.ForeColor = Color.Black;
        }

        private void comboBox_Catagory_Click(object sender, EventArgs e)
        {
            if (comboBox_Catagory.Text == "Select Catagory")
            {
                comboBox_Catagory.Text = string.Empty;
            }
            comboBox_Catagory.ForeColor = Color.Black;
        }

        private void comboBox_Department_Click(object sender, EventArgs e)
        {

            if (comboBox_Department.Text == "Select Department")
            {
                comboBox_Department.Text = string.Empty;
            }
            comboBox_Department.ForeColor = Color.Black;
        }

        private void C_Section_Click(object sender, EventArgs e)
        {

            if (C_Section.Text == "Select Section")
            {
                C_Section.Text = string.Empty;
            }
            C_Section.ForeColor = Color.Black;
        }

        private void comboBox_Line_Click(object sender, EventArgs e)
        {
            if (comboBox_Line.Text == "--")
            {
                comboBox_Line.Text = string.Empty;
            }
            comboBox_Line.ForeColor = Color.Black;
        }

        private void comboBox_Designation_Click(object sender, EventArgs e)
        {
            if (comboBox_Designation.Text == "Select Designation")
            {
                comboBox_Designation.Text = string.Empty;
            }
            comboBox_Designation.ForeColor = Color.Black;
        }        

        private void comboBox_Catagory_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            comboBox_Catagory.ForeColor = Color.Black;
        }

        private void comboBox_Department_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox_Department.ForeColor = Color.Black;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (textBox_ID_No.Text == "Employee ID")
            {
                textBox_ID_No.Text = "";
            }

            if (textBox_ID_No.Text !="")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT [ID_no],[Name],[Designation],[Joining_Date],[Department],[Section],[Resign_Status],[Resign_Date] FROM Employee_information_new where ID_no in(" + textBox_ID_No.Text + ") and Resign_Status='Active'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            else
            {                
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Separation_Employee_View", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Emp_Status", comboBox_Resign_Status.Text.ToString());
                    cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
                    cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                    cmd.Parameters.AddWithValue("@Section", C_Section.Text.ToString());
                    cmd.Parameters.AddWithValue("@Sub_Section", comboBox_Line.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation", comboBox_Designation.Text.ToString());
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView1.DataSource = dt;
                }
                con.Close();
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }
    }
}
