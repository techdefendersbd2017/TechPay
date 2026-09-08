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
    public partial class Upzila_information : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Upzila_information()
        {
            InitializeComponent();
        }

        private void Upzila_information_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Upazila_Name_List where Upazila_Code<>1";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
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
                    textBox3.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox3.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            //================================================================================================================
            {
                try
                {
                    string sql = "Select * from Upazila_Name_List where Upazila_Code='" + textBox3.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox1.Text = reader[1].ToString();
                                textBox2.Text = reader[2].ToString();
                            }
                        }
                        else
                        {
                            //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            textBox1.Text = string.Empty;
                            textBox2.Text = string.Empty;
                        }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Upazila_Name_List where Upazila_Code ='" + textBox3.Text + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "District_Name";
                comboBox1.ValueMember = "District_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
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
                    cmd.CommandText = "Pro_Upazila_Name_List";
                    cmd.Parameters.AddWithValue("@Upazila_Code", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Upazila_Name", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Upazila_Bangla_Name", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@District_Code", comboBox1.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@District_Name", comboBox1.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    if (textBox3.Text == "")
                    {
                        MessageBox.Show("Save Sucessful", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Update Sucessful", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM District_Name_List Order By District_Name Asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "District_Name";
                comboBox1.ValueMember = "District_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Upazila_Name_List where District_Code='" + comboBox1 .SelectedValue+ "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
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
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
        }








    }
}
