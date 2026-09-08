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

namespace TechDefenderSbd_HRM.Leave
{
    public partial class Leave_Allowca : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Leave_Allowca()
        {
            InitializeComponent();
        }

        private void Leave_Allowca_Load(object sender, EventArgs e)
        {
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Leave_Name_List ";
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
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Leave_Name_List";
                    cmd.Parameters.AddWithValue("@Leave_Code", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Leave_Name", comboBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Short_name", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Days", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Sex", comboBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@bangla_Name", textBox4.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Sucessfull...................?", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //=======================================================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Leave_Name_List ";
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
            //==========================================
            {
                try
                {
                    string sql = "Select * from Leave_Name_List where Leave_code='" + textBox3.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                comboBox1.Text = reader[1].ToString();
                                textBox1.Text = reader[2].ToString();
                                textBox2.Text = reader[3].ToString();
                                textBox3.Text = reader[0].ToString();
                                comboBox2.Text = reader[4].ToString();
                                textBox4.Text = reader[5].ToString();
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
                    con.Close();
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //{
            //    try
            //    {
            //        con = conn.openConnection();
            //        String sql = "Select * from Schooldb";
            //        cmd = new SqlCommand(sql, con);
            //        cmd.CommandType = CommandType.StoredProcedure;
            //        cmd.CommandText = "Pro_Leave_dtls_Update";
            //        cmd.Parameters.AddWithValue("@Leave_Code", textBox3.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Leave_Name", comboBox1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Short_name", textBox1.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Days", textBox2.Text.ToString());
            //        cmd.Parameters.AddWithValue("@Sex", comboBox2.Text.ToString());
            //        cmd.ExecuteNonQuery();
            //        con.Close();
            //        MessageBox.Show("Update Sucessfull...................?", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////=======================================================
            //{
            //    listView1.Items.Clear();
            //    try
            //    {
            //        string sql = "Select * from Leave_dtls ";
            //        con = conn.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        while (reader.Read())
            //            if (reader.HasRows)
            //            {
            //                {
            //                    ListViewItem item = new ListViewItem(reader[1].ToString());
            //                    item.SubItems.Add(reader[2].ToString());
            //                    item.SubItems.Add(reader[3].ToString());
            //                    item.SubItems.Add(reader[4].ToString());
            //                    listView1.Items.Add(item);
            //                    listView1.FullRowSelect = true;
            //                }
            //            }
            //            else
            //            {
            //                MessageBox.Show("HI Jan No Found");
            //            }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
