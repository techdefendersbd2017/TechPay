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
    public partial class Form_Shift : Form
    {

        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;


        public Form_Shift()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "Save")
            {
                con = Bip.openConnection();
                {
                    cmd = new SqlCommand("INSERT INTO [dbo].[TB_Shift]([Shift_Name],[In_Time],[Out_Time],[Shift_Start],[Shift_End],[Lanch_Start],[Lanch_End],[Late_Start],[Early_Exist],[Night_policy])VALUES('" + textBox_Shift_Name.Text + "','" + dateTimePicker1.Value + "','" + dateTimePicker2.Value + "','" + dateTimePicker3.Value + "','" + dateTimePicker4.Value + "','" + dateTimePicker5.Value + "','" + dateTimePicker6.Value + "','" + dateTimePicker7.Value + "','" + dateTimePicker8.Value + "','"+comboBox1.Text+"')", con);
                    int n=cmd.ExecuteNonQuery();
                    if (n > 0)
                    {
                        MessageBox.Show("Save Sucessfull", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Save Fail", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                con.Close();
            }
            if (button1.Text == "Update")
            {
                con = Bip.openConnection();
                {
                    cmd = new SqlCommand("UPDATE [dbo].[TB_Shift]SET [Shift_Name] = '" + textBox_Shift_Name.Text + "',[In_Time] ='" + dateTimePicker1.Value + "',[Out_Time] = '" + dateTimePicker2.Value + "',[Shift_Start] = '" + dateTimePicker3.Value + "',[Shift_End] ='" + dateTimePicker4.Value + "',[Lanch_Start] ='" + dateTimePicker5.Value + "',[Lanch_End] ='" + dateTimePicker6.Value + "' ,[Late_Start] ='" + dateTimePicker7.Value + "',[Early_Exist] ='" + dateTimePicker8.Value + "',Night_policy='" +comboBox1.Text+ "'where Shift_Code='" + textBox_Code.Text + "'", con);
                    int n = cmd.ExecuteNonQuery();
                    if (n > 0)
                    {
                        MessageBox.Show("Update Sucessfull", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Update Fail", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                con.Close();
            }

            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Shift";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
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

        private void Form_Shift_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Shift";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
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
            button1.Text = "Update";
            { //command textbox data load from List view Start
                if (listView1.SelectedItems.Count > 0)
                {
                    ListViewItem item = listView1.SelectedItems[0];
                    textBox_Shift_Name.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox_Shift_Name.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            //================================================================================================================
            {
                try
                {
                    string sql = "Select * from TB_Shift where Shift_Name='" + textBox_Shift_Name.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox_Code.Text = reader[0].ToString();
                                dateTimePicker1.Text = reader[2].ToString();
                                dateTimePicker2.Text = reader[3].ToString();
                                dateTimePicker3.Text = reader[4].ToString();
                                dateTimePicker4.Text = reader[5].ToString();
                                dateTimePicker5.Text = reader[6].ToString();
                                dateTimePicker6.Text = reader[7].ToString();
                                dateTimePicker7.Text = reader[8].ToString();
                                dateTimePicker8.Text = reader[9].ToString();
                                comboBox1.Text=reader[10].ToString();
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

        private void button3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox_Code.Text = string .Empty;
            textBox_Shift_Name.Text = string.Empty;
            textBox_Shift_Name.Text = string.Empty;
            dateTimePicker1.Text = string .Empty;
            dateTimePicker2.Text = string.Empty;
            dateTimePicker3.Text = string.Empty;
            dateTimePicker4.Text = string.Empty;
            dateTimePicker5.Text = string.Empty;
            dateTimePicker6.Text = string.Empty;
            dateTimePicker7.Text = string.Empty;
            dateTimePicker8.Text = string.Empty;
        }












    }
}
