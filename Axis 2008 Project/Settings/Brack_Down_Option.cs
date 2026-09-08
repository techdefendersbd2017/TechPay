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

namespace TechDefenderSbd_HRM.Settings
{
    public partial class Brack_Down_Option : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Brack_Down_Option()
        {
            InitializeComponent();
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
                    cmd.CommandText = "Pro_Brackdown_Policy";
                    cmd.Parameters.AddWithValue("@Brackdown_Code", textBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Brackdown_Name", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Brackdown_Type", comboBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Basic_Salary", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Hous_Rant", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Medical_Allowance", textBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Food_Allowance", textBox5.Text.ToString());
                    cmd.Parameters.AddWithValue("@Transport_allowance", textBox6.Text.ToString());
                    cmd.Parameters.AddWithValue("@absent_Deduction", comboBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@ot_Rate", comboBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Days", textBox8.Text.ToString());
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
                //Connection_HR Con = new Connection_HR();
                listView.Items.Clear();
                try
                {
                    string sql = "Select * from Brackdown_Policy";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                listView.Items.Add(item);
                                listView.FullRowSelect = true;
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
                if (listView.SelectedItems.Count > 0)
                {
                    ListViewItem item = listView.SelectedItems[0];
                    textBox7.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox7.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            {
                try
                {
                    string sql = "Select * from Brackdown_Policy where Brackdown_Code='" + textBox7.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox1.Text = reader[1].ToString();
                                comboBox1.Text = reader[2].ToString();
                                textBox2.Text = reader[3].ToString();
                                textBox3.Text = reader[4].ToString();
                                textBox4.Text = reader[5].ToString();
                                textBox5.Text = reader[6].ToString();
                                textBox6.Text = reader[7].ToString();
                                comboBox3.Text = reader[8].ToString();
                                comboBox2.Text = reader[9].ToString();
                                textBox8.Text = reader[10].ToString();
                            }
                        }
                        else
                        {
                            MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void Brack_Down_Option_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                //Connection_HR Con = new Connection_HR();
                listView.Items.Clear();
                try
                {
                    string sql = "Select * from Brackdown_Policy";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                listView.Items.Add(item);
                                listView.FullRowSelect = true;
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
