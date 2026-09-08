using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Configuration;
using TechDefenderSbd_HRM.Connection;

namespace TechDefenderSbd_HRM.Settings
{
    public partial class Form_Create_User : Form
    {

        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;
        

        public Form_Create_User()
        {
            InitializeComponent();
        }
        static string Encrypt(string value)
        {
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                UTF8Encoding utf8 = new UTF8Encoding();
                byte[] data = md5.ComputeHash(utf8.GetBytes(value));
                return Convert.ToBase64String(data);
            }
        }

        private void button_Save_Click(object sender, EventArgs e)
        {
            if (textBox_Name.Text == "")
            {
                MessageBox.Show("Please Type Your Name");
            }
            else if (textBox_Position.Text == "")
            {
                MessageBox.Show("Please Your Position");
            }
            else if (textBox_Phone_Number.Text == "")
            {
                MessageBox.Show("Please Your Phone Number");
            }        
            else
            {
                string user_name = Encrypt(textBox_User_name.Text);
                string Password = Encrypt(textBox_Password.Text);

                {
                    try
                    {
                        con = Bip.openConnection();
                        String sql = "Select * from Waltondb";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Pro_soft_user";
                        cmd.Parameters.AddWithValue("@User_id", textBox_Code.Text.ToString());
                        cmd.Parameters.AddWithValue("@Name", textBox_Name.Text.ToString());
                        cmd.Parameters.AddWithValue("@Posisition", textBox_Position.Text.ToString());
                        cmd.Parameters.AddWithValue("@Phone_number", textBox_Phone_Number.Text.ToString());
                        cmd.Parameters.AddWithValue("@Address", textBox_Address.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_name", user_name.ToString());
                        cmd.Parameters.AddWithValue("@Password", Password.ToString());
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
            }

            {
                Connection_HR Con = new Connection_HR();
                listView.Items.Clear();
                try
                {
                    string sql = "Select * from B_User";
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

        private void button_Search_Click(object sender, EventArgs e)
        {
            
        }

        private void Form_Create_User_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                Connection_HR Con = new Connection_HR();
                try
                {
                    string sql = "Select * from B_User";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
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
                }//List View command end
            }
        }

        private void listView_SelectedIndexChanged(object sender, EventArgs e)
        {
            { //command textbox data load from List view Start
                if (listView.SelectedItems.Count > 0)
                {
                    ListViewItem item = listView.SelectedItems[0];
                    textBox_Name.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox_Name.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            {
                try
                {
                    string sql = "Select * from B_User where Name='" + textBox_Name.Text + "'";
                    if (con.State != ConnectionState.Open)
                    con = Bip.openConnection(); 
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox_Code.Text = reader[0].ToString();
                                textBox_Name.Text = reader[1].ToString();
                                textBox_Position.Text = reader[2].ToString();
                                textBox_Phone_Number.Text = reader[3].ToString();
                                textBox_Address.Text = reader[4].ToString();
                                textBox_User_name.Text = reader[5].ToString();
                                textBox_Password.Text = reader[6].ToString();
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

            if (textBox_Name.Text == "")
            {
                textBox_Code.Text = string.Empty;
                textBox_Name.Text = string.Empty;
                textBox_Position.Text = string.Empty;
                textBox_Phone_Number.Text = string.Empty;
                textBox_Address.Text = string.Empty;
                textBox_User_name.Text = string.Empty;
                textBox_Password.Text = string.Empty;
            }
        }

        private void textBox_Name_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
