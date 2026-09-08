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


namespace TechDefenderSbd_HRM
{
    public partial class Probation_Time_Extension : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Probation_Time_Extension(string user)
        {
            InitializeComponent();
            label14.Text = user;
        }

        private void textBox_ID_No_Click(object sender, EventArgs e)
        {
            
        }

        private void Probation_Time_Extension_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Probation_Extention Order by Latter_Number Desc";
                    con = conn.openConnection();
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
                                //item.SubItems.Add(DateTime.Parse(reader[8].ToString()).ToString("dd-MMM-yyyy"));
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
            
            //=====================================Company Load======================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM View_User_wise_Operation where Name='" + label14.Text + "' and Fome_Code=22";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox4.DisplayMember = "Operation_name";
                comboBox4.ValueMember = "Operation_Code";
                comboBox4.DataSource = ds.Tables[0];
                comboBox4.Enabled = true;
                con.Close();
            }
        }

        private void textBox_ID_No_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Employee_View_new where ID_no='" + textBox_ID_No.Text + "'";
                    //if (con.State != ConnectionState.Open)
                    con = conn.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox_ID_No.Text = reader[1].ToString();
                                textBox_Name.Text = reader[2].ToString();
                                dateTime_Joining_Date.Text = reader[4].ToString();
                                textBox_Department.Text = reader[10].ToString();
                                textBox_Section.Text = reader[11].ToString();
                                textBox_Line.Text = reader[12].ToString();
                                textBox_Designation.Text = reader[13].ToString();
                                dateTimePicker1.Text = reader[5].ToString();
                            }
                        }
                        else
                        {
                            MessageBox.Show("This ID- '" + textBox_ID_No.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);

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

        private void button1_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Employee_Probation_Time_Extention";
                    cmd.Parameters.AddWithValue("@ID_No", textBox_ID_No.Text.ToString());
                    cmd.Parameters.AddWithValue("@Extention_Date", dateTimePicker2.Text.ToString());
                    cmd.Parameters.AddWithValue("@operation_Mode", comboBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Print_Date", dateTimePicker3.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Your Operation Sucessful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            /////////=================================================================================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Probation_Extention Order by Latter_Number Desc";
                    con = conn.openConnection();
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
                                //item.SubItems.Add(DateTime.Parse(reader[8].ToString()).ToString("dd-MMM-yyyy"));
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
                    textBox_ID_No.Text = item.SubItems[1].Text;
                }
                else
                {
                    textBox_ID_No.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            //============================================================================================
            {
                try
                {
                    string sql = "Select * from Employee_View_new where ID_no='" + textBox_ID_No.Text + "'";
                    //if (con.State != ConnectionState.Open)
                    con = conn.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox_ID_No.Text = reader[1].ToString();
                                textBox_Name.Text = reader[2].ToString();
                                dateTime_Joining_Date.Text = reader[4].ToString();
                                textBox_Department.Text = reader[10].ToString();
                                textBox_Section.Text = reader[11].ToString();
                                textBox_Line.Text = reader[12].ToString();
                                textBox_Designation.Text = reader[13].ToString();
                                dateTimePicker1.Text = reader[5].ToString();
                            }
                        }
                        else
                        {
                            //MessageBox.Show("This ID- '" + textBox_ID_No.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);

                        }
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            {
                try
                {
                    string sql = "Select * from View_Probation_Extention where ID_no='" + textBox_ID_No.Text + "'";
                    //if (con.State != ConnectionState.Open)
                    con = conn.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                dateTimePicker2.Text = reader[4].ToString();
                                dateTimePicker2.Text = reader[5].ToString();
                            }
                        }
                        else
                        {
                            //MessageBox.Show("This ID- '" + textBox_ID_No.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);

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
}
