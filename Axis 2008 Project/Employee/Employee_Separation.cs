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
using CrystalDecisions.CrystalReports.Engine;
using TechDefenderSbd_HRM.View;

namespace TechDefenderSbd_HRM.Employee
{
    public partial class Employee_Separation : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;
        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Employee_Separation()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //if (comboBox1.Text == "Open")
            //{
            //    if (comboBox_Catagory.Text != "")
            //    {
            //        try
            //        {
            //            string sql = "SELECT * FROM Left_out_List_View where Status='Open' and Catagory='" + comboBox_Catagory.Text + "'";

            //            con = conn.openConnection();
            //            DataTable dt = new DataTable();
            //            SqlDataAdapter adpt = new SqlDataAdapter(sql, con);
            //            adpt.Fill(dt);
            //            Left_Out_List report = new Left_Out_List();
            //            report.SetDataSource(dt);
            //            Form_View f2 = new Form_View();
            //            f2.ShowReport(report);
            //            f2.ShowDialog();
            //            con.Close();
            //        }
            //        catch (Exception ex)
            //        {
            //            MessageBox.Show(ex.Message);
            //        }
            //    }
            //    else
            //    {
            //        try
            //        {
            //            string sql = "SELECT * FROM Left_out_List_View where Status='Open'";

            //            con = conn.openConnection();
            //            DataTable dt = new DataTable();
            //            SqlDataAdapter adpt = new SqlDataAdapter(sql, con);
            //            adpt.Fill(dt);
            //            Left_Out_List report = new Left_Out_List();
            //            report.SetDataSource(dt);
            //            Form_View f2 = new Form_View();
            //            f2.ShowReport(report);
            //            f2.ShowDialog();
            //            con.Close();
            //        }
            //        catch (Exception ex)
            //        {
            //            MessageBox.Show(ex.Message);
            //        }
            //    }
            //}
            //else
            //{
            //    {
            //        try
            //        {
            //            string sql = "SELECT * FROM Left_out_List_View where Lefty_Date between'" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and Status not in('Open')";

            //            con = conn.openConnection();
            //            DataTable dt = new DataTable();
            //            SqlDataAdapter adpt = new SqlDataAdapter(sql, con);
            //            adpt.Fill(dt);
            //            Left_Out_List report = new Left_Out_List();
            //            report.SetDataSource(dt);
            //            Form_View f2 = new Form_View();
            //            f2.ShowReport(report);
            //            f2.ShowDialog();
            //            con.Close();
            //        }
            //        catch (Exception ex)
            //        {
            //            MessageBox.Show(ex.Message);
            //        }
            //    }
            //}
        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Lefty", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@work_date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                    cmd.Parameters.AddWithValue("@ab_Days", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                    cmd.Parameters.AddWithValue("@Section", C_Section.Text.ToString());
                    cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation", comboBox_Designation.Text.ToString());
                    cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
                    cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView1.DataSource = dt;
                }
                con.Close();
            }

           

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

        private void button22_Click(object sender, EventArgs e)
        {
            try
            {
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandText = "Pro_Clear_Open_List";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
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
                        cmd.CommandText = "Pro_Lafty_Days";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_no", SqlDbType.BigInt);
                        cmd.Parameters["@ID_no"].Value = (row.Cells[1].Value);
                        cmd.Parameters.Add("@days", SqlDbType.BigInt);
                        cmd.Parameters["@days"].Value = (row.Cells[4].Value);


                        cmd.Parameters.Add("@from_Date", SqlDbType.DateTime);
                        cmd.Parameters["@from_Date"].Value = dateTimePicker1.Text;


                        cmd.Parameters.Add("@till_Date", SqlDbType.DateTime);
                        cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;

                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
            
            {
                prm = " and Status='Open'";
                reportName = "Left_Out_List";
            }
            Lefty_list_View rptview = new Lefty_list_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void button5_Click(object sender, EventArgs e)
        {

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
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Line where Section_Code='" + C_Section.SelectedValue + "'";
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

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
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

        private void comboBox7_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox2_Click(object sender, EventArgs e)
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
                comboBox_Catagory.DisplayMember = "Catagory_Name";
                comboBox_Catagory.ValueMember = "Catagory_Code";
                comboBox_Catagory.DataSource = ds.Tables[0];
                comboBox_Catagory.Enabled = true;
                con.Close();
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            try
            {
               {
                con = conn.openConnection();
                String sql = "Select * from HR_PAYROLL_DB";
                cmd = new SqlCommand(sql, con);
                cmd.CommandText = "Pro_Clear_Open_List";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.ExecuteNonQuery();
                con.Close();
                }
                MessageBox.Show("Lefty Clear Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
        }

        private void Employee_Separation_Load(object sender, EventArgs e)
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
            con = conn.openConnection();
            {
                cmd = new SqlCommand("Select Catagory_Name from TB_Catagory order By Catagory_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Catagory.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Catagory.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Catagory.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================TB_Department
            con = conn.openConnection();
            {
                cmd = new SqlCommand("Select Department_Name from TB_Department order By Department_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Department.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Department.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Department.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================TB_Section
            con = conn.openConnection();
            {
                cmd = new SqlCommand("Select Section_Name from TB_Section order By Section_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                C_Section.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                C_Section.AutoCompleteSource = AutoCompleteSource.CustomSource;
                C_Section.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================TB_Line
            con = conn.openConnection();
            {
                cmd = new SqlCommand("Select Line_Name from TB_Line order By Line_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Line.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Line.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Line.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================TB_Line
            con = conn.openConnection();
            {
                cmd = new SqlCommand("Select Desigation_name from TB_Designation order By Desigation_name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Designation.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Designation.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Designation.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Lefty_Punch_Delete";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_no", SqlDbType.BigInt);
                        cmd.Parameters["@ID_no"].Value = (row.Cells[1].Value);

                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
        }

 
    }
}
