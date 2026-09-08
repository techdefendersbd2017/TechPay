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
    public partial class Form_Branch_Name : Form
    {
        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Form_Branch_Name()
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

        private void Form_Branch_Name_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;

            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Company";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Company.DisplayMember = "Company_Name";
                comboBox_Company.ValueMember = "Company_Code";
                comboBox_Company.DataSource = ds.Tables[0];
                comboBox_Company.Enabled = true;
                con.Close();
            }

            //==============================================================================================
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Branch where Branch_Code<>1";//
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
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
                                //item.SubItems.Add(reader[6].ToString());
                                //item.SubItems.Add(reader[7].ToString());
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
            {
                try
                {
                    con = Bip.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Branch";
                    cmd.Parameters.AddWithValue("@Branch_Code", textBox_Code.Text.ToString());
                    cmd.Parameters.AddWithValue("@Branch_Name", textBox_Name.Text.ToString());
                    cmd.Parameters.AddWithValue("@Short_Name", textBox_Short_Name.Text.ToString());
                    cmd.Parameters.AddWithValue("@phone", textBox_Phone.Text.ToString());
                    cmd.Parameters.AddWithValue("@EMail", textBox_Email.Text.ToString());
                    cmd.Parameters.AddWithValue("@Address", textBox_Address.Text.ToString());
                    cmd.Parameters.AddWithValue("@Company_Code", comboBox_Company.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@Branch_Bangla", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Bangla_Address_Branch", textBox2.Text.ToString());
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
                try
                {
                    string sql = "Select * from TB_Branch where Branch_Name='" + textBox_Name.Text + "'";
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
                            textBox_Code.Text = string.Empty;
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
                cmd = new SqlCommand("update TB_Branch set [Branch_logo]=@photo where [Branch_Code]=" + textBox_Code.Text, con);
                conv_photo();
                con.Open();
                int n = cmd.ExecuteNonQuery();
                con.Close();
            }
            //==========================================================================================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Branch where Branch_Code<>1";//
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
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
                                //item.SubItems.Add(reader[6].ToString());
                                //item.SubItems.Add(reader[7].ToString());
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
                    string sql = "Select * from TB_Branch where Branch_Code='" + textBox_Code.Text + "'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox_Code.Text = reader[0].ToString();
                                textBox_Name.Text = reader[1].ToString();
                                textBox_Short_Name.Text = reader[2].ToString();
                                textBox_Phone.Text = reader[3].ToString();
                                textBox_Email.Text = reader[4].ToString();
                                textBox_Address.Text = reader[5].ToString();
                                textBox3.Text = reader[6].ToString();
                                textBox2.Text = reader[7].ToString();
                            }
                        }
                        else
                        {
                            textBox_Code.Text = string.Empty;
                            textBox_Name.Text = string.Empty;
                            textBox_Short_Name.Text = string.Empty;
                            textBox_Phone.Text = string.Empty;
                            textBox_Email.Text = string.Empty;
                            textBox_Address.Text = string.Empty;
                            textBox3.Text = string.Empty;
                            textBox2.Text = string.Empty;
                           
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
                    cmd = new SqlCommand("select Branch_logo from TB_Branch where Branch_Code='" + textBox_Code.Text+ "'", con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        MemoryStream ms = new MemoryStream((byte[])ds.Tables[0].Rows[0]["Branch_logo"]);
                        pictureBox1.Image = new Bitmap(ms);
                    }
                }
                con.Close();
            }           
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

        private void textBox_Code_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            comboBox_Company.Text = string.Empty;
            textBox_Name.Text = string.Empty;
            textBox_Short_Name.Text = string.Empty;
            textBox_Email.Text = string.Empty;
            textBox_Code.Text = string.Empty;
            textBox_Address.Text = string.Empty;
            textBox_Phone.Text = string.Empty;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBox_Company_Click(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Company";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Company.DisplayMember = "Company_Name";
                comboBox_Company.ValueMember = "Company_Code";
                comboBox_Company.DataSource = ds.Tables[0];
                comboBox_Company.Enabled = true;
                con.Close();
            }
        }
    }
}
