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
    public partial class Employee_information_Change : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Employee_information_Change(string user)
        {
            InitializeComponent();
            label15.Text = user;
        }

        private void Employee_information_Change_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM View_User_wise_Operation where Name='" + label15.Text + "' and Fome_Code=54";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox9.DisplayMember = "Operation_name";
                comboBox9.ValueMember = "Operation_Code";
                comboBox9.DataSource = ds.Tables[0];
                comboBox9.Enabled = true;
                con.Close();
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Employee_Change";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[13].ToString());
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

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from View_Emplo where ID_no='" + textBox_ID_no.Text + "'";
                    //if (con.State != ConnectionState.Open)
                    con = conn.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox_ID_no.Text = reader[0].ToString();
                                textBox_name.Text = reader[1].ToString();
                            }
                        }
                        else
                        {
                            MessageBox.Show("This ID- '" + textBox_ID_no.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);

                        }
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                //=================================Department Load======================================
                {
                    con = conn.openConnection();
                    string Cmd = "Select * from View_Emplo where ID_no='" + textBox_ID_no.Text + "' ";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox_Department_Old.DisplayMember = "Department_Name";
                    comboBox_Department_Old.ValueMember = "Department_Code";
                    comboBox_Department_Old.DataSource = ds.Tables[0];
                    comboBox_Department_Old.Enabled = true;
                    con.Close();
                }
                //======================================
                {
                    con = conn.openConnection();
                    string Cmd = "Select * from View_Emplo where ID_no='" + textBox_ID_no.Text + "' ";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox_Section_Old.DisplayMember = "Section_Name";
                    comboBox_Section_Old.ValueMember = "Section_Code";
                    comboBox_Section_Old.DataSource = ds.Tables[0];
                    comboBox_Section_Old.Enabled = true;
                    con.Close();
                }
                //============================Line Load=================================
                {
                    con = conn.openConnection();
                    string Cmd = "Select * from View_Emplo where ID_no='" + textBox_ID_no.Text + "' ";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox_Line_old.DisplayMember = "Line_Name";
                    comboBox_Line_old.ValueMember = "Line_Code";
                    comboBox_Line_old.DataSource = ds.Tables[0];
                    comboBox_Line_old.Enabled = true;
                    con.Close();
                }
                //====================Designation Load========================
                {
                    con = conn.openConnection();
                    string Cmd = "Select * from View_Emplo where ID_no='" + textBox_ID_no.Text + "' ";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox_Designation_old.DisplayMember = "Desigation_name";
                    comboBox_Designation_old.ValueMember = "Designation_Code";
                    comboBox_Designation_old.DataSource = ds.Tables[0];
                    comboBox_Designation_old.Enabled = true;
                    con.Close();
                }
                //=====================Floor Load=========================
                {
                    con = conn.openConnection();
                    string Cmd = "Select * from View_Emplo where ID_no='" + textBox_ID_no.Text + "' ";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox10.DisplayMember = "Floor_Name";
                    comboBox10.ValueMember = "Foor_code";
                    comboBox10.DataSource = ds.Tables[0];
                    comboBox10.Enabled = true;
                    con.Close();
                }
            }
        }

        private void comboBox7_Click(object sender, EventArgs e)
        {
            //=================================Department Load======================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Department ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Department_new.DisplayMember = "Department_Name";
                comboBox_Department_new.ValueMember = "Department_Code";
                comboBox_Department_new.DataSource = ds.Tables[0];
                comboBox_Department_new.Enabled = true;
                con.Close();
            }
        }

        private void comboBox6_Click(object sender, EventArgs e)
        {
            //====================================section Load======================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Section";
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
        }

        private void comboBox5_Click(object sender, EventArgs e)
        {
            //============================Line Load=================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Line";// where Section_Code='" + Section .SelectedValue+ "'";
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

        private void comboBox11_Click(object sender, EventArgs e)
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
                comboBox11.DisplayMember = "Floor_Name";
                comboBox11.ValueMember = "Foor_code";
                comboBox11.DataSource = ds.Tables[0];
                comboBox11.Enabled = true;
                con.Close();
            }
        }

        private void comboBox8_Click(object sender, EventArgs e)
        {
            //====================Designation Load========================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation order by Desigation_name asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox8.DisplayMember = "Desigation_name";
                comboBox8.ValueMember = "Designation_Code";
                comboBox8.DataSource = ds.Tables[0];
                comboBox8.Enabled = true;
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "PRo_Employee_Information_Change";
                    cmd.Parameters.AddWithValue("@Latter_no", textBox_latter_no.Text.ToString());
                    cmd.Parameters.AddWithValue("@ID_no", textBox_ID_no.Text.ToString());
                    cmd.Parameters.AddWithValue("@New_Department", comboBox_Department_new.Text.ToString());
                    cmd.Parameters.AddWithValue("@New_Section", comboBox_Section_New.Text.ToString());
                    cmd.Parameters.AddWithValue("@New_Line", comboBox_Line_new.Text.ToString());
                    cmd.Parameters.AddWithValue("@Effective_Date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Print_Date", dateTimePicker2.Text.ToString());
                    cmd.Parameters.AddWithValue("@operation_Mode", comboBox9.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Your Operation Sucessful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    string sql = "Select * from View_Employee_Change";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[13].ToString());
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
                    textBox_latter_no.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox_latter_no.Text = string.Empty;
                }
            }//command textbox data load from List view Start  
            //============================================================
            {
                try
                {
                    string sql = "Select * from View_Employee_Change where Latter_no='" + textBox_latter_no.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox_ID_no.Text = reader[2].ToString();
                            textBox_name.Text = reader[3].ToString();
                            comboBox_Designation_old.Text = reader[4].ToString();
                            comboBox_Department_Old.Text = reader[5].ToString();
                            comboBox_Section_Old.Text = reader[6].ToString();
                            comboBox_Line_old.Text = reader[7].ToString();
                            comboBox_Department_new.Text = reader[8].ToString();
                            comboBox_Section_New.Text = reader[9].ToString();
                            comboBox_Line_new.Text = reader[10].ToString();
                            dateTimePicker1.Text = reader[11].ToString();
                            dateTimePicker2.Text = reader[12].ToString();
                        }
                    }
                    else
                    {
                        //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        textBox_ID_no.Text = string.Empty;
                        textBox_name.Text = string.Empty;
                        comboBox_Designation_old.Text = string.Empty;
                        comboBox_Department_Old.Text = string.Empty;
                        comboBox_Section_Old.Text = string.Empty;
                        comboBox_Line_old.Text = string.Empty;
                        comboBox10.Text = string.Empty;
                        comboBox_Department_new.Text = string.Empty;
                        comboBox_Section_New.Text = string.Empty;
                        comboBox_Line_new.Text = string.Empty;
                        dateTimePicker1.Text = string.Empty;
                        dateTimePicker2.Text = string.Empty;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox_latter_no.Text = string.Empty;
            textBox_ID_no.Text = string.Empty;
            textBox_name.Text = string.Empty;
            comboBox_Designation_old.Text = string.Empty;
            comboBox_Department_Old.Text = string.Empty;
            comboBox_Section_Old.Text = string.Empty;
            comboBox_Line_old.Text = string.Empty;
            comboBox10.Text = string.Empty;
            comboBox_Department_new.Text = string.Empty;
            comboBox_Section_New.Text = string.Empty;
            comboBox_Line_new.Text = string.Empty;
            dateTimePicker1.Text = string.Empty;
            dateTimePicker2.Text = string.Empty;
        }
    }
}
