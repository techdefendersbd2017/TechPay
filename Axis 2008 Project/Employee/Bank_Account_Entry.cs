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
using TechDefenderSbd_HRM.View;

namespace TechDefenderSbd_HRM.Employee
{
    public partial class Bank_Account_Entry : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Bank_Account_Entry()
        {
            InitializeComponent();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                {
                    try
                    {
                        string sql = "Select * from [View_Employee_Bank_Account_Entry] where ID_no='" + textBox1.Text + "'";
                        con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader != null && reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox8.Text = reader[0].ToString();
                                    textBox2.Text = reader[1].ToString();
                                    textBox3.Text = reader[2].ToString();
                                    textBox4.Text = reader[3].ToString();
                                    textBox5.Text = reader[4].ToString();
                                    textBox6.Text = reader[5].ToString();
                                    textBox7.Text = reader[6].ToString();
                                    MessageBox.Show("This ID- '" + textBox1.Text + "'Account Number Exists In Database", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                }
                            }
                            else
                            {
                                textBox8.Text = string.Empty;
                                textBox2.Text = string.Empty;
                                textBox3.Text = string.Empty;
                                textBox4.Text = string.Empty;
                                textBox5.Text = string.Empty;
                                textBox6.Text = string.Empty;
                                textBox7.Text = string.Empty;
                            }
                        }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }

                if (textBox8.Text == "")
                {
                    try
                    {
                        string sql = "Select * from Employee_View_By_Code where ID_no='" + textBox1.Text + "'";
                        con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader != null && reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox2.Text = reader[3].ToString();
                                    textBox4.Text = reader[11].ToString();
                                    textBox5.Text = reader[12].ToString();
                                    textBox3.Text = reader[14].ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("This ID- '" + textBox1.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                textBox2.Text = string.Empty;
                                textBox3.Text = string.Empty;
                                textBox4.Text = string.Empty;
                                textBox5.Text = string.Empty;
                            }
                        }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                else
                {
                    textBox6.ReadOnly = true;
                    textBox7.ReadOnly = true;
                }
                textBox6.Focus();
            }
        }

        private void Bank_Account_Entry_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;//========================[Covid19_Vaccine_Status]
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Bank_Name from Bank_Information order By Bank_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox6.AutoCompleteMode = AutoCompleteMode.Suggest;
                textBox6.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox6.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //=======================TB_Department
            {
                DataTable dt = null;
                dt = new DataTable();
                con = Bip.openConnection();
                string query = "SELECT ID_no,Name,Designation,Department,Section,Bank_Name,Account_No FROM View_Employee_Bank_Account_Entry where Status=0 Order By ID_no asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void textBox6_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox7.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Employee_Bank_Account_Entry";
                    //====================Employee Basic Table Start=======================
                    cmd.Parameters.AddWithValue("@id_no", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Bank_Name", textBox6.Text.ToString());
                    cmd.Parameters.AddWithValue("@Account_No", textBox7.Text.ToString());
                    ////====================Employee Official Information Table Start=======================
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    con.Close();
                    MessageBox.Show(ex.ToString());
                }
            }

            //=======================TB_Department
            {
                DataTable dt = null;
                dt = new DataTable();
                con = Bip.openConnection();
                string query = "SELECT ID_no,Name,Designation,Department,Section,Bank_Name,Account_No FROM View_Employee_Bank_Account_Entry where Status=0 Order By ID_no asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Employee_Bank_Account_Update";
                    //====================Employee Basic Table Start=======================
                    cmd.Parameters.AddWithValue("@id_no", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Bank_Name", textBox6.Text.ToString());
                    cmd.Parameters.AddWithValue("@Account_No", textBox7.Text.ToString());
                    ////====================Employee Official Information Table Start=======================
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    con.Close();
                    MessageBox.Show(ex.ToString());
                }
            }

            //=======================TB_Department
            {
                DataTable dt = null;
                dt = new DataTable();
                con = Bip.openConnection();
                string query = "SELECT ID_no,Name,Designation,Department,Section,Bank_Name,Account_No FROM View_Employee_Bank_Account_Entry where Status=0 Order By ID_no asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Employee_Bank_Account_Delete";
                    cmd.Parameters.AddWithValue("@id_no", textBox1.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    con.Close();
                    MessageBox.Show(ex.ToString());
                }
            }

            //=======================TB_Department
            {
                DataTable dt = null;
                dt = new DataTable();
                con = Bip.openConnection();
                string query = "SELECT ID_no,Name,Designation,Department,Section,Bank_Name,Account_No FROM View_Employee_Bank_Account_Entry where Status=0 Order By ID_no asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;          
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox6.Text = string.Empty;
            textBox7.Text = string.Empty;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            prm = "and Employee_Bank_Account_Entry.Status=0";
            reportName = "Employee_Provided_Bank_Account_List";
            Account_List_View rptview = new Account_List_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }
    }
}
