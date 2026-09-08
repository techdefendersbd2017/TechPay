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

namespace TechDefenderSbd_HRM.Salary
{
    public partial class Increment_Entry_new : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;
        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Increment_Entry_new()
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
                        string sql = "Select * from Employee_View_By_Code where ID_no='" + textBox_ID.Text + "'";
                        con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader != null && reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_Name.Text = reader[3].ToString();
                                    textBox_Department.Text = reader[11].ToString();
                                    textBox_Section.Text = reader[12].ToString();
                                    textBox_Designation.Text = reader[14].ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                textBox_Name.Text = string.Empty;
                                textBox_Department.Text = string.Empty;
                                textBox_Section.Text = string.Empty;
                                textBox_Designation.Text = string.Empty;
                            }
                        }

                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void Increment_Entry_new_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;//========================[Covid19_Vaccine_Information]
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Desigation_name from TB_Designation order By Desigation_name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox_New_Des.AutoCompleteMode = AutoCompleteMode.Suggest;
                textBox_New_Des.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox_New_Des.AutoCompleteCustomSource = Auto_search;
            }
            con.Close();

            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Increment_Entry_By_IE where Effective_Date='" + dateTimePicker1.Text + "' Order by ID_no asc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                listView1.Items.Add(item);
                                listView1.FullRowSelect = true;
                            }
                        }
                        else
                        {
                            MessageBox.Show("HI Jan No Found");
                        }
                    con.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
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
                    cmd.CommandText = "Pro_Increment_Entry_By_IE";
                    //====================Employee Basic Table Start=======================
                    cmd.Parameters.AddWithValue("@ID_no", textBox_ID.Text.ToString());
                    cmd.Parameters.AddWithValue("@Effective_Date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Total_Ince", textBox_Total_Inc.Text.ToString());
                    cmd.Parameters.AddWithValue("@New_Designation_En", textBox_New_Des.Text.ToString());
                    cmd.Parameters.AddWithValue("@Increment_Type",comboBox1.Text.ToString());
                    ////====================Employee Official Information Table Start=======================
                    int a = cmd.ExecuteNonQuery();
                    con.Close();
                    if (a > 0)
                    {
                        MessageBox.Show("Save Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Insert Fail", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    con.Close();
                    MessageBox.Show(ex.ToString());
                }
            }
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Increment_Entry_By_IE where Effective_Date='" + dateTimePicker1.Text + "' Order by ID_no asc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                listView1.Items.Add(item);
                                listView1.FullRowSelect = true;
                            }
                        }
                        else
                        {
                            MessageBox.Show("HI Jan No Found");
                        }
                    con.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //prm = " and Increment_Entry_By_IE.Effective_Date='" + dateTimePicker1.Text + "' and Increment_Entry_By_IE.='" + comboBox1.Text + "'";
            //reportName = "Increment_List_For_IE";
            //Increment_View_By_IE rptview = new Increment_View_By_IE();
            //rptview.Show();
            //rptview.WindowState = FormWindowState.Maximized;

            prm = " and Effective_Date ='" + dateTimePicker1.Text + "'";
            reportName = "Increment_List_For_IE";
            Increment_View_By_IE rptview = new Increment_View_By_IE();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            { //command textbox data load from List view Start
                if (listView1.SelectedItems.Count > 0)
                {
                    ListViewItem item = listView1.SelectedItems[0];
                    textBox_ID.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox_ID.Text = string.Empty;
                }
            }//command textbox data load from List view Start            
            try
            {
                string sql = "Select * from View_Increment_Entry_By_IE where ID_no='" + textBox_ID.Text + "'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        textBox_Name.Text = reader[1].ToString();
                        textBox_Designation.Text = reader[2].ToString();
                        textBox_Department.Text = reader[6].ToString();
                        textBox_Section.Text = reader[7].ToString();
                        textBox_Total_Inc.Text = reader[3].ToString();
                        textBox_New_Des.Text = reader[4].ToString();
                        comboBox1.Text = reader[8].ToString();
                    }
                }
                else
                {
                    textBox_Name.Text = string.Empty;
                    textBox_Designation.Text = string.Empty;
                    textBox_Department.Text = string.Empty;
                    textBox_Section.Text = string.Empty;
                    textBox_Total_Inc.Text = string.Empty;
                    comboBox1.Text = string.Empty;
                    textBox_New_Des.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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
                    cmd.CommandText = "Pro_Increment_Entry_By_IE_Update";
                    //====================Employee Basic Table Start=======================
                    cmd.Parameters.AddWithValue("@ID_no", textBox_ID.Text.ToString());
                    cmd.Parameters.AddWithValue("@Effective_Date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Total_Ince", textBox_Total_Inc.Text.ToString());
                    cmd.Parameters.AddWithValue("@New_Designation_En", textBox_New_Des.Text.ToString());
                    cmd.Parameters.AddWithValue("@Increment_Type", comboBox1.Text.ToString());
                    ////====================Employee Official Information Table Start=======================
                    int a = cmd.ExecuteNonQuery();
                    con.Close();
                    if (a > 0)
                    {
                        MessageBox.Show("Update Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Insert Fail", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    con.Close();
                    MessageBox.Show(ex.ToString());
                }
            }
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Increment_Entry_By_IE where Effective_Date='" + dateTimePicker1.Text + "' Order by ID_no asc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                listView1.Items.Add(item);
                                listView1.FullRowSelect = true;
                            }
                        }
                        else
                        {
                            MessageBox.Show("HI Jan No Found");
                        }
                    con.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Increment_Entry_By_IE where Effective_Date='" + dateTimePicker1.Text + "' Order by ID_no asc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                listView1.Items.Add(item);
                                listView1.FullRowSelect = true;
                            }
                        }
                        else
                        {
                            MessageBox.Show("HI Jan No Found");
                        }
                    con.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }
    }
}
