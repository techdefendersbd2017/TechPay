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
    public partial class Form_Department_Name : Form
    {
        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Form_Department_Name()
        {
            InitializeComponent();
        }

        private void Form_Department_Name_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Branch";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();

                comboBox_Branch.DisplayMember = "Branch_Name";
                comboBox_Branch.ValueMember = "Branch_Code";
                comboBox_Branch.DataSource = ds.Tables[0];
                comboBox_Branch.Enabled = true;
                con.Close();
            }
            //========================================================================================
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Department where Department_Name not in('Select Department')";//where Department_Code<>1
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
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
                    con = Bip.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Department";
                    cmd.Parameters.AddWithValue("@Department_Code", textBox_Code.Text.ToString());
                    cmd.Parameters.AddWithValue("@Department_Name", textBox_Name.Text.ToString());
                    cmd.Parameters.AddWithValue("@Bangla_Name", textBox_Bangla.Text.ToString());
                    cmd.Parameters.AddWithValue("@Branch_Name", comboBox_Branch.SelectedValue.ToString());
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
            //========================================================================================
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Department where Department_Name not in('Select Department')";//where Branch_Code<>1
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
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
                    textBox_Name.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox_Name.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            //================================================================================================================
            {
                try
                {
                    string sql = "Select * from TB_Department where Department_Name='" + textBox_Name.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox_Code.Text = reader[0].ToString();
                                textBox_Bangla.Text = reader[2].ToString();
                                textBox1.Text = reader[3].ToString();
                            }
                        }
                        else
                        {
                            MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            textBox_Code.Text = string.Empty;
                            textBox_Name.Text = string.Empty;
                        }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

            }
            //========================================================================================================================
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Branch where Branch_Code='"+textBox1.Text+"'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();

                comboBox_Branch.DisplayMember = "Branch_Name";
                comboBox_Branch.ValueMember = "Branch_Code";
                comboBox_Branch.DataSource = ds.Tables[0];
                comboBox_Branch.Enabled = true;
                con.Close();
            }
            if (textBox_Name.Text == "")
            {
                textBox1.Text = string.Empty;
                textBox_Name.Text = string.Empty;
                textBox_Bangla.Text = string.Empty;
                textBox_Code.Text = string.Empty;
                comboBox_Branch.Text = string.Empty;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox_Name.Text = string.Empty;
            textBox_Bangla.Text = string.Empty;
            textBox_Code.Text = string.Empty;
            comboBox_Branch.Text = string.Empty;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void comboBox_Branch_Click(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Branch";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();

                comboBox_Branch.DisplayMember = "Branch_Name";
                comboBox_Branch.ValueMember = "Branch_Code";
                comboBox_Branch.DataSource = ds.Tables[0];
                comboBox_Branch.Enabled = true;
                con.Close();
            }
        }
    }
}
