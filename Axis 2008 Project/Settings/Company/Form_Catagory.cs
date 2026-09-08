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

namespace TechDefenderSbd_HRM.Settings.Company
{
    public partial class Form_Catagory : Form
    {
        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Form_Catagory()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //if (button1.Text == "Save")
            //{
            //    con = Bip.openConnection();
            //    {
            //        cmd = new SqlCommand("INSERT INTO [dbo].[TB_Catagory]([Catagory_Name])VALUES('" + textBox_Catagory_name.Text + "')", con);
            //        cmd.ExecuteNonQuery();
            //        MessageBox.Show("Save Sucessfull");
            //    }
            //    con.Close();
            //}
            //if (button1.Text == "Update")
            //{
            //    con = Bip.openConnection();
            //    {
            //        cmd = new SqlCommand("UPDATE TB_Catagory SET [Catagory_Name] ='" + textBox_Catagory_name.Text + "' where Catagory_Code='"+textBox_Code.Text+"'", con);
            //        cmd.ExecuteNonQuery();
            //        MessageBox.Show("Save Sucessfull");
            //    }
            //    con.Close();
            //}
            {
                try
                {
                    con = Bip.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Catagory";
                    cmd.Parameters.AddWithValue("@Catagory_Code", textBox_Code.Text.ToString());
                    cmd.Parameters.AddWithValue("@Catagory_Name", textBox_Catagory_name.Text.ToString());
                    cmd.Parameters.AddWithValue("@OT_Holder", comboBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Attendance_Bonus", comboBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Tiffin_Holder", comboBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Night_Holder", comboBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Holiday_Holder", comboBox5.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    if (textBox_Code.Text == "")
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


            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Catagory where Catagory_Code<>1";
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
                                item.SubItems.Add(reader[5].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                //item.SubItems.Add(reader[6].ToString());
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

        private void Form_Catagory_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Catagory where Catagory_Code<>1";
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
                                item.SubItems.Add(reader[5].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[6].ToString());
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
                    textBox_Code.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox_Code.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            //================================================================================================================
            {
                try
                {
                    string sql = "Select * from TB_Catagory where Catagory_Code='" + textBox_Code.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox_Code.Text = reader[0].ToString();
                                textBox_Catagory_name.Text = reader[1].ToString();
                                comboBox1.Text = reader[2].ToString();
                                comboBox2.Text = reader[3].ToString();
                                comboBox4.Text = reader[4].ToString();
                                comboBox3.Text = reader[5].ToString();
                                comboBox5.Text = reader[6].ToString();
                            }
                        }
                        else
                        {
                            MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            textBox_Code.Text = string.Empty;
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

        }




    }
}
