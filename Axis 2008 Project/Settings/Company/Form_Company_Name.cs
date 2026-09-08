using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing.Imaging;
using System.IO;
using TechDefenderSbd_HRM.Connection;

namespace TechDefenderSbd_HRM.Settings.Company
{
    public partial class Form_Company_Name : Form
    {
        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Form_Company_Name()
        {
            InitializeComponent();
        }


        MemoryStream ms;
        void conv_photo()
        {
            if (pictureBox1.Image != null)
            {
                ms = new MemoryStream();
                pictureBox1.Image.Save(ms, ImageFormat.Jpeg);
                byte[] photo_aray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(photo_aray, 0, photo_aray.Length);
                cmd.Parameters.AddWithValue("@photo", photo_aray);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = Bip.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Company";
                    cmd.Parameters.AddWithValue("@Company_Code", textBox_Code.Text.ToString());
                    cmd.Parameters.AddWithValue("@Company_Name", textBox_name.Text.ToString());
                    cmd.Parameters.AddWithValue("@Short_Name", textBox_Short_Name.Text.ToString());
                    cmd.Parameters.AddWithValue("@phone", textBox_Phone_No.Text.ToString());
                    cmd.Parameters.AddWithValue("@EMail", textBox_Email.Text.ToString());
                    cmd.Parameters.AddWithValue("@Address", textBox_Address.Text.ToString());
                    cmd.Parameters.AddWithValue("@Conmany_Bangla", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Bangla_Address", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Deduct_OT_Org", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Deduct_OT_Comp", textBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Comp_OT_Start", textBox5.Text.ToString());
                    cmd.Parameters.AddWithValue("@Early_Out_Count", textBox6.Text.ToString());
                    cmd.Parameters.AddWithValue("@Out_Punch_Start", textBox7.Text.ToString());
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
            //==========================================================================================
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Company where Company_Code<>1";
                    con = Bip.openConnection();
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
            //===========================================================================================================
            {
                try
                {
                    string sql = "Select * from TB_Company where Company_Name='" + textBox_name.Text + "' and [Short_Name]='" + textBox_Short_Name.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox_Code.Text = reader[0].ToString();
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
            //===============================================================================================================
            {
                cmd = new SqlCommand("update TB_Company set[Company_Logo]=@photo where [Company_Code]=" + textBox_Code.Text, con);
                conv_photo();
                con.Open();
                int n = cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        private void Form_Company_Name_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Company where Company_Code<>1";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                //item.SubItems.Add(reader[3].ToString());
                                //item.SubItems.Add(reader[4].ToString());
                                //item.SubItems.Add(reader[5].ToString());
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
                    string sql = "Select * from TB_Company where Company_Code='" + textBox_Code .Text+ "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox_Code.Text = reader[0].ToString();
                                textBox_name.Text=reader[1].ToString();
                                textBox_Short_Name.Text = reader[2].ToString();
                                textBox_Phone_No.Text = reader[3].ToString();
                                textBox_Email.Text = reader[4].ToString();
                                textBox_Address.Text = reader[5].ToString();
                                textBox1.Text = reader[7].ToString();
                                textBox2.Text = reader[8].ToString();
                                textBox3.Text = reader[9].ToString();
                                textBox4.Text = reader[10].ToString();
                                textBox5.Text = reader[11].ToString();
                                textBox6.Text = reader[12].ToString();
                                textBox7.Text = reader[13].ToString();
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
            //======================================================================================================
            {
                con.Open();
                {
                    cmd = new SqlCommand("select Company_Logo from TB_Company where Company_Name='" + textBox_name.Text + "' and [Short_Name]='" + textBox_Short_Name.Text + "'", con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        MemoryStream ms = new MemoryStream((byte[])ds.Tables[0].Rows[0]["Company_Logo"]);
                        pictureBox1.Image = new Bitmap(ms);
                    }
                    else
                    {
                        MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    }
                }
                con.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox_Code.Text = string.Empty;
            textBox_name.Text = string.Empty;
            textBox_Phone_No.Text = string.Empty;
            textBox_Email.Text = string.Empty;
            textBox_Address.Text = string.Empty;
            textBox_Short_Name.Text = string.Empty;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "jpeg|*.jpg|bmp|*.bmp|all files|*.*";
            DialogResult res = openFileDialog1.ShowDialog();
            if (res == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
            } 
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "jpeg|*.jpg|bmp|*.bmp|all files|*.*";
            DialogResult res = openFileDialog1.ShowDialog();
            if (res == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
            } 
        }
    }
}
