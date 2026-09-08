using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TechDefenderSbd_HRM.Connection;
using System.Data.SqlClient;


namespace TechDefenderSbd_HRM.Settings
{
    public partial class Lock : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Lock()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            //=========================================================================
            if (label2.Text != "This Month Lock")
            {
                {
                    try
                    {
                        con = conn.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Pro_Lock_Months";
                        cmd.Parameters.AddWithValue("@Lock_Month", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Employee_Entry", comboBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Employee_Update", comboBox2.Text.ToString());
                        cmd.Parameters.AddWithValue("@Attendance", comboBox3.Text.ToString());
                        cmd.Parameters.AddWithValue("@Leave", comboBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Allowance", comboBox5.Text.ToString());
                        cmd.Parameters.AddWithValue("@Earning_Deduction", comboBox6.Text.ToString());
                        cmd.Parameters.AddWithValue("@Salary", comboBox7.Text.ToString());
                        cmd.ExecuteNonQuery();
                        con.Close();
                        MessageBox.Show("Save Sucessful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }

                {
                    Connection_HR Con = new Connection_HR();
                    listView1.Items.Clear();
                    try
                    {
                        string sql = "SELECT * FROM Lock_Months  order by Lock_Month Desc";
                        con = conn.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                            if (reader.HasRows)
                            {
                                {
                                    ListViewItem item = new ListViewItem(reader[0].ToString());
                                    item.SubItems.Add(reader[1].ToString());
                                    item.SubItems.Add(reader[3].ToString());
                                    item.SubItems.Add(reader[4].ToString());
                                    item.SubItems.Add(reader[5].ToString());
                                    item.SubItems.Add(reader[6].ToString());
                                    item.SubItems.Add(reader[7].ToString());
                                    item.SubItems.Add(reader[8].ToString());
                                    item.SubItems.Add(reader[9].ToString());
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

        private void Lock_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "SELECT * FROM Lock_Months  order by Lock_Month Desc";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[8].ToString());
                                item.SubItems.Add(reader[9].ToString());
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
                    label2.Text = item.SubItems[0].Text;
                }
                else
                {
                    label2.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            //================================================================================================================
            {
                try
                {
                    string sql = "Select * from Lock_Months where Lock_ID='" + label2.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                dateTimePicker1.Text = reader[1].ToString();
                                comboBox1.Text = reader[3].ToString();
                                comboBox2.Text = reader[4].ToString();
                                comboBox3.Text = reader[5].ToString();
                                comboBox4.Text = reader[6].ToString();
                                comboBox5.Text = reader[7].ToString();
                                comboBox6.Text = reader[8].ToString();
                                comboBox7.Text = reader[9].ToString();
                            }
                        }
                        else
                        {
                            dateTimePicker1.Text = string.Empty;
                            comboBox1.Text = string.Empty;
                            comboBox2.Text = string.Empty;
                            comboBox3.Text = string.Empty;
                            comboBox4.Text = string.Empty;
                            comboBox5.Text = string.Empty;
                            comboBox6.Text = string.Empty;
                            comboBox7.Text = string.Empty;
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
