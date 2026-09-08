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
using TechDefenderSbd_HRM.Report;
using TechDefenderSbd_HRM.View;

namespace TechDefenderSbd_HRM
{
    public partial class Left_Out_list : Form
    {
        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;
        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";



        public Left_Out_list()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Left_Out_list_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            
        }

        private void button8_Click(object sender, EventArgs e)
        {
            

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            


        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox_card_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void Secend_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
                  
            
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    string s = Convert.ToString(row.Cells[0].Value);
                    if (s == "True")
                    {
                        con = Bip.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_lefty_employee_2nd_letter_process";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@2nd_Date", SqlDbType.DateTime);
                        cmd.Parameters["@2nd_Date"].Value = dateTimePicker6.Text;

                        cmd.Parameters.Add("@manual_Date", SqlDbType.Bit);
                        cmd.Parameters["@manual_Date"].Value = checkBox5.Checked;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Selected Employees 2nd Letter Process Success.", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Secend_Latter_Employee", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView1.DataSource = dt;
                }
                con.Close();
            }

        }

        private void button16_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox8.Checked == true)
            {
                dateTimePicker7.Enabled = true;
                button20.Enabled = true;
                checkBox7.Checked = false;
                checkBox6.Checked = false;
            }
            if (checkBox8.Checked == false)
            {
                dateTimePicker7.Enabled = false;
                button20.Enabled = false;
            }
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox7.Checked == true)
            {
                dateTimePicker6.Enabled = true;
                button13.Enabled = true;
                checkBox8.Checked = false;
                checkBox6.Checked = false;
            }
            if (checkBox7.Checked == false)
            {
                dateTimePicker6.Enabled = false;
                button13.Enabled = false;

            }
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox6.Checked == true)
            {
                dateTimePicker5.Enabled = true;
                button10.Enabled = true;
                checkBox7.Checked = false;
                checkBox8.Checked = false;
            }
            if (checkBox6.Checked == false)
            {
                dateTimePicker5.Enabled = false;
                button10.Enabled = false;
            }
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            try
            {                
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    string s = Convert.ToString(row.Cells[0].Value);
                    if (s == "True")
                    {
                        con = Bip.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_lefty_employee_3rd_letter_process";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@3rd_Date", SqlDbType.DateTime);
                        cmd.Parameters["@3rd_Date"].Value = dateTimePicker5.Text;

                        cmd.Parameters.Add("@manual_Date", SqlDbType.Bit);
                        cmd.Parameters["@manual_Date"].Value = checkBox5.Checked;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Selected Employees 3rd Letter Process Success.", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }

        }


        private void button14_Click(object sender, EventArgs e)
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
                            con = Bip.openConnection();
                            String sql = "Select * from HR_PAYROLL_DB";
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
                catch (Exception ab)
                {
                    con.Close();
                    MessageBox.Show(ab.Message);
                }
            }
            {
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = Bip.openConnection();
                            String sql = "Select * from HR_PAYROLL_DB";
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
                catch (Exception ab)
                {
                    con.Close();
                    MessageBox.Show(ab.Message);
                }
            }
            prm = " and B_Later_information.Probation_Time=0";
            reportName = "Fast_Latter";
            Latter_View rptview = new Latter_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized; 
        }

        private void button19_Click(object sender, EventArgs e)
        {
            
        }

        private void button20_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    string s = Convert.ToString(row.Cells[0].Value);
                    if (s == "True")
                    {
                        con = Bip.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_lefty_employee_1st_letter_process";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@1st_Date", SqlDbType.DateTime);
                        cmd.Parameters["@1st_Date"].Value = dateTimePicker7.Text;

                        cmd.Parameters.Add("@manual_Date", SqlDbType.Bit);
                        cmd.Parameters["@manual_Date"].Value = checkBox5.Checked;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Selected Employees 1st Letter Process Success.", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            
        }

         private void button24_Click(object sender, EventArgs e)
        {
            {
                DataTable dt = null;
                dt = new DataTable();
                con = Bip.openConnection();
                string query = "SELECT * FROM View_Lefty_Search where Absent_Date Between'" + dateTimePicker8.Text + "' and '" + dateTimePicker9.Text + "'";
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

         private void button22_Click(object sender, EventArgs e)
         {
             
         }

         private void button23_Click(object sender, EventArgs e)
         {
             
         }

         private void button12_Click(object sender, EventArgs e)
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
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             {
                 try
                 {
                     int exex = 0;
                     foreach (DataGridViewRow row in dataGridView1.Rows)
                     {
                         string s = Convert.ToString(row.Cells[0].Value);
                         if (s == "True")
                         {
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             prm = " and B_Later_information.Probation_Time=0";
             reportName = "Secend_Latter";
             Latter_View rptview = new Latter_View();
             rptview.Show();
             rptview.WindowState = FormWindowState.Maximized; 
         }

         private void button11_Click(object sender, EventArgs e)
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
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             {
                 try
                 {
                     int exex = 0;
                     foreach (DataGridViewRow row in dataGridView1.Rows)
                     {
                         string s = Convert.ToString(row.Cells[0].Value);
                         if (s == "True")
                         {
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             prm = " and B_Later_information.Probation_Time=0";
             reportName = "Thard_Latter";
             Latter_View rptview = new Latter_View();
             rptview.Show();
             rptview.WindowState = FormWindowState.Maximized; 
         }

         private void button25_Click(object sender, EventArgs e)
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
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             {
                 try
                 {
                     int exex = 0;
                     foreach (DataGridViewRow row in dataGridView1.Rows)
                     {
                         string s = Convert.ToString(row.Cells[0].Value);
                         if (s == "True")
                         {
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             prm = " and B_Later_information.Probation_Time=0";
             reportName = "Envlap2";
             Latter_View rptview = new Latter_View();
             rptview.Show();
             rptview.WindowState = FormWindowState.Maximized; 
         }

         private void button26_Click(object sender, EventArgs e)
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
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             {
                 try
                 {
                     int exex = 0;
                     foreach (DataGridViewRow row in dataGridView1.Rows)
                     {
                         string s = Convert.ToString(row.Cells[0].Value);
                         if (s == "True")
                         {
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             reportName = "Envlap";
             Latter_View rptview = new Latter_View();
             rptview.Show();
             rptview.WindowState = FormWindowState.Maximized; 
         }

         private void button19_Click_1(object sender, EventArgs e)
         {
             if (checkBox9.Checked == true)
             {
                 DataTable dt = null;
                 dt = new DataTable();
                 con = Bip.openConnection();
                 string query = "SELECT * FROM View_Lefty_Search where Letter_issue_Date Between'" + dateTimePicker11.Text + "' and '" + dateTimePicker10.Text + "'";
                 SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                 adpt.Fill(dt);
                 con.Close();
                 dataGridView1.DataSource = dt;
             }
             else
             {
                 DataTable dt = null;
                 dt = new DataTable();
                 con = Bip.openConnection();
                 string query = "SELECT * FROM View_Lefty_Search where Letter_issue_Date ='" + dateTimePicker11.Text + "'";
                 SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                 adpt.Fill(dt);
                 con.Close();
                 dataGridView1.DataSource = dt;
             }
         }

         private void button18_Click(object sender, EventArgs e)
         {
             if (checkBox9.Checked == true)
             {
                 DataTable dt = null;
                 dt = new DataTable();
                 con = Bip.openConnection();
                 string query = "SELECT * FROM View_Lefty_Search where Secend_Later_Date Between'" + dateTimePicker11.Text + "' and '" + dateTimePicker10.Text + "'";
                 SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                 adpt.Fill(dt);
                 con.Close();
                 dataGridView1.DataSource = dt;
             }
             else
             {
                 DataTable dt = null;
                 dt = new DataTable();
                 con = Bip.openConnection();
                 string query = "SELECT * FROM View_Lefty_Search where Secend_Later_Date ='" + dateTimePicker11.Text + "'";
                 SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                 adpt.Fill(dt);
                 con.Close();
                 dataGridView1.DataSource = dt;
             }
         }

         private void button15_Click_1(object sender, EventArgs e)
         {
             if (checkBox9.Checked == true)
             {
                 DataTable dt = null;
                 dt = new DataTable();
                 con = Bip.openConnection();
                 string query = "SELECT * FROM View_Lefty_Search where Thard_Date Between'" + dateTimePicker11.Text + "' and '" + dateTimePicker10.Text + "'";
                 SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                 adpt.Fill(dt);
                 con.Close();
                 dataGridView1.DataSource = dt;
             }
             else
             {
                 DataTable dt = null;
                 dt = new DataTable();
                 con = Bip.openConnection();
                 string query = "SELECT * FROM View_Lefty_Search where Thard_Date ='" + dateTimePicker11.Text + "'";
                 SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                 adpt.Fill(dt);
                 con.Close();
                 dataGridView1.DataSource = dt;
             }
         }

         private void checkBox5_CheckedChanged(object sender, EventArgs e)
         {
             if (checkBox5.Checked == true)
             {
                 dateTimePicker5.Visible = true;
                 dateTimePicker6.Visible = true;
                 dateTimePicker7.Visible = true;
             }
             else
             {
                 dateTimePicker5.Visible = false;
                 dateTimePicker6.Visible = false;
                 dateTimePicker7.Visible = false;
             }
         }

         private void button22_Click_1(object sender, EventArgs e)
         {
             if (textBox2.Text != "")
             {
                 {
                     DataTable dt = null;
                     dt = new DataTable();
                     con = Bip.openConnection();
                     string query = "SELECT * FROM View_Lefty_Search where id_no in(" + textBox2.Text + ")";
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
             else
             {
                 MessageBox.Show("Please checked ID No Input Box", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
             }
         }

         private void checkBox9_CheckedChanged(object sender, EventArgs e)
         {
             if (checkBox9.Checked == true)
             {
                 label17.Visible = true;
                 dateTimePicker10.Visible = true;
             }
             else
             {
                 label17.Visible = false;
                 dateTimePicker10.Visible = false;
             }
         }

         private void checkBox4_CheckedChanged(object sender, EventArgs e)
         {

         }

         private void button1_Click_1(object sender, EventArgs e)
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
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             {
                 try
                 {
                     int exex = 0;
                     foreach (DataGridViewRow row in dataGridView1.Rows)
                     {
                         string s = Convert.ToString(row.Cells[0].Value);
                         if (s == "True")
                         {
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             prm = " and B_Later_information.Probation_Time=1";
             reportName = "Probation_Time_Latter";
             Latter_View rptview = new Latter_View();
             rptview.Show();
             rptview.WindowState = FormWindowState.Maximized; 
         }

         private void button2_Click_1(object sender, EventArgs e)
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
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             {
                 try
                 {
                     int exex = 0;
                     foreach (DataGridViewRow row in dataGridView1.Rows)
                     {
                         string s = Convert.ToString(row.Cells[0].Value);
                         if (s == "True")
                         {
                             con = Bip.openConnection();
                             String sql = "Select * from HR_PAYROLL_DB";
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
                 catch (Exception ab)
                 {
                     con.Close();
                     MessageBox.Show(ab.Message);
                 }
             }
             prm = " and B_Later_information.Probation_Time=0";
             reportName = "Fast_Secend_Third_Latter";
             Latter_View rptview = new Latter_View();
             rptview.Show();
             rptview.WindowState = FormWindowState.Maximized; 
         }





































    }
}
