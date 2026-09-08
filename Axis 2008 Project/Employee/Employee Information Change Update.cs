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
using System.Drawing.Imaging;
using System.IO;
using System.Resources;

namespace TechDefenderSbd_HRM.Employee
{
    public partial class Employee_Information_Change_Update : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Employee_Information_Change_Update(string user)
        {
            InitializeComponent();
            label15.Text = user;
        }

        private void textBox_ID_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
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
                                textBox_Bangla_Name.Text = reader[4].ToString();
                                date_Joining.Text = reader[5].ToString();
                                comboBox_Department.Text = reader[11].ToString();
                                comboBox_Section.Text = reader[12].ToString();
                                comboBox_Line.Text = reader[13].ToString();
                                comboBox_Designation.Text = reader[14].ToString();
                                comboBox_Catagory.Text = reader[15].ToString();

                                comboBox_Department_New.Text= reader[11].ToString();
                                comboBox_Section_New.Text= reader[12].ToString();
                                comboBox_Line_new.Text= reader[13].ToString();
                                comboBox_Designation_New.Text= reader[14].ToString();
                                comboBox_Category_new.Text= reader[15].ToString();
                            }
                        }
                        else
                        {
                            MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            textBox_Name.Text = string.Empty;
                            textBox_Bangla_Name.Text = string.Empty;
                            date_Joining.Text = string.Empty;

                            comboBox_Department.Text = string.Empty;
                            comboBox_Section.Text = string.Empty;
                            comboBox_Line.Text = string.Empty;
                            comboBox_Designation.Text = string.Empty;
                            comboBox_Catagory.Text = string.Empty;

                            comboBox_Department_New.Text = string.Empty;
                            comboBox_Section_New.Text = string.Empty;
                            comboBox_Line_new.Text = string.Empty;
                            comboBox_Designation_New.Text = string.Empty;
                            comboBox_Category_new.Text = string.Empty;
                        }

                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                //===================================TB_Designation
                try
                {
                    string sql = "Select * from TB_Designation where Desigation_name='" + comboBox_Designation.Text + "'";
                    con = Bip.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader != null && reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox1.Text = reader[3].ToString();
                                textBox2.Text = reader[3].ToString();
                                textBox3.Text = reader[8].ToString();
                            }
                        }
                        else
                        {
                            MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            textBox1.Text = string.Empty;
                            textBox2.Text = string.Empty;
                            textBox3.Text = string.Empty;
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

        private void Employee_Information_Change_Update_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Employee_Information_Change_New where [Open_Status]='Open'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[15].ToString());
                                item.SubItems.Add(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[16].ToString());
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

            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Catagory order By Catagory_Name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Category_new.DisplayMember = "Catagory_Name";
                comboBox_Category_new.ValueMember = "Catagory_Code";
                comboBox_Category_new.DataSource = ds.Tables[0];
                comboBox_Category_new.Enabled = true;
                con.Close();
            }
            
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Department order By Department_Name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Department_New.DisplayMember = "Department_Name";
                comboBox_Department_New.ValueMember = "Department_Code";
                comboBox_Department_New.DataSource = ds.Tables[0];
                comboBox_Department_New.Enabled = true;
                con.Close();
            }
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Section order By Section_Name asc";// where Department_Code='" + comboBox_Department.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Section_New.DisplayMember = "Section_Name";
                comboBox_Section_New.ValueMember = "Section_Code";
                comboBox_Section_New.DataSource = ds.Tables[0];
                comboBox_Section_New.Enabled = true;
                con.Close();
            }
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Line order By Line_Name asc";// where Section_Code='" + Section .SelectedValue+ "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Line_new.DisplayMember = "Line_Name";
                comboBox_Line_new.ValueMember = "Line_Code";
                comboBox_Line_new.DataSource = ds.Tables[0];
                comboBox_Line_new.Enabled = true;
                con.Close();
            }
        }

        private void comboBox_Designation_New_Click(object sender, EventArgs e)
        {
            if (comboBox_Category_new.Text == "Worker" || comboBox_Category_new.Text == "Non Management" || comboBox_Category_new.Text == "Finishing Iron")
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Designation where Grade='" + textBox1.Text + "' and Tafsil_Code='" + textBox3.Text + "' order by Desigation_name asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Designation_New.DisplayMember = "Desigation_name";
                comboBox_Designation_New.ValueMember = "Designation_Code";
                comboBox_Designation_New.DataSource = ds.Tables[0];
                comboBox_Designation_New.Enabled = true;
                con.Close();
            }
            else
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Designation where Grade not in(1,2,3,4,5,6,7) order by Desigation_name asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Designation_New.DisplayMember = "Desigation_name";
                comboBox_Designation_New.ValueMember = "Designation_Code";
                comboBox_Designation_New.DataSource = ds.Tables[0];
                comboBox_Designation_New.Enabled = true;
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "Select * from [Employee_Information_Change] where [ID_no]='" + textBox_ID.Text + "' and  datepart(Month,[Effective_Date])='" + dateTimePicker1.Value.Month + "'and  datepart(Year,[Effective_Date])='" + dateTimePicker1.Value.Year + "'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        textBox5.Text = "Exist";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    textBox5.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            if (textBox5.Text == "Exist")
            {
                MessageBox.Show("Your Selected ID Already Exists in This Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                try
                {
                    con = Bip.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "PRo_Employee_Information_Change";
                    cmd.Parameters.AddWithValue("@ID_no", textBox_ID.Text.ToString());
                    cmd.Parameters.AddWithValue("@New_Department", comboBox_Department_New.Text.ToString());
                    cmd.Parameters.AddWithValue("@New_Section", comboBox_Section_New.Text.ToString());
                    cmd.Parameters.AddWithValue("@New_Line", comboBox_Line_new.Text.ToString());
                    cmd.Parameters.AddWithValue("@new_Designation", comboBox_Designation_New.Text.ToString());
                    cmd.Parameters.AddWithValue("@New_Category_Name", comboBox_Category_new.Text.ToString());
                    cmd.Parameters.AddWithValue("@Effective_Date", dateTimePicker1.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Your Operation Successful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Employee_Information_Change_New where [Open_Status]='Open'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[15].ToString());
                                item.SubItems.Add(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[16].ToString());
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

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            { //command textbox data load from List view Start
                if (listView1.SelectedItems.Count > 0)
                {
                    ListViewItem item = listView1.SelectedItems[0];
                    textBox4.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox4.Text = string.Empty;
                }
            }//command textbox data load from List view Start  
            ////============================================================
            {
                try
                {
                    string sql = "Select * from View_Employee_Information_Change_New where Auto_no='" + textBox4.Text + "'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox_ID.Text = reader[0].ToString();
                            textBox_Name.Text = reader[1].ToString();
                            textBox_Bangla_Name.Text = reader[2].ToString();
                            date_Joining.Text = reader[3].ToString();
                            dateTimePicker1.Text = reader[4].ToString();
                            comboBox_Catagory.Text = reader[5].ToString();
                            comboBox_Category_new.Text = reader[6].ToString();
                            comboBox_Designation.Text = reader[7].ToString();
                            comboBox_Designation_New.Text = reader[8].ToString();
                            comboBox_Department.Text = reader[9].ToString();
                            comboBox_Department_New.Text = reader[10].ToString();
                            comboBox_Section.Text = reader[11].ToString();
                            comboBox_Section_New.Text = reader[12].ToString();
                            comboBox_Line.Text = reader[13].ToString();
                            comboBox_Line_new.Text = reader[14].ToString();
                        }
                    }
                    else
                    {
                        //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        textBox_ID.Text = string.Empty;
                        textBox_Name.Text = string.Empty;
                        textBox_Bangla_Name.Text = string.Empty;
                        date_Joining.Text = string.Empty;
                        dateTimePicker1.Text = string.Empty;
                        comboBox_Catagory.Text = string.Empty;
                        comboBox_Category_new.Text = string.Empty;
                        comboBox_Designation.Text = string.Empty;
                        comboBox_Designation_New.Text = string.Empty;
                        comboBox_Department.Text = string.Empty;
                        comboBox_Department_New.Text = string.Empty;
                        comboBox_Section.Text = string.Empty;
                        comboBox_Section_New.Text = string.Empty;
                        comboBox_Line.Text = string.Empty;
                        comboBox_Line_new.Text = string.Empty;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {            
            {
                try
                {
                    con = Bip.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "PRo_Employee_Information_Change_Delete";
                    cmd.Parameters.AddWithValue("@Auto_no", textBox4.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Your Operation Successful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================================================================================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Employee_Information_Change_New where [Open_Status]='Open'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[15].ToString());
                                item.SubItems.Add(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[16].ToString());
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

        private void button4_Click(object sender, EventArgs e)
        {
            textBox_ID.Text = string.Empty;
            textBox_Name.Text = string.Empty;
            textBox_Bangla_Name.Text = string.Empty;
            date_Joining.Text = string.Empty;
            dateTimePicker1.Text = string.Empty;
            comboBox_Catagory.Text = string.Empty;
            comboBox_Category_new.Text = string.Empty;
            comboBox_Designation.Text = string.Empty;
            comboBox_Designation_New.Text = string.Empty;
            comboBox_Department.Text = string.Empty;
            comboBox_Department_New.Text = string.Empty;
            comboBox_Section.Text = string.Empty;
            comboBox_Section_New.Text = string.Empty;
            comboBox_Line.Text = string.Empty;
            comboBox_Line_new.Text = string.Empty;
        }
    }
}
