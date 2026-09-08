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
using TechDefenderSbd_HRM.Leave;

namespace TechDefenderSbd_HRM
{
    public partial class Form1 : Form
    {
        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        //int x = 255, y = 1;

        public Form1()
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

        private void Form1_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;

            //timer1.Interval = 1;
            //timer1.Start();


            {
                con = Bip.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Select_Mac", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView1.DataSource = dt;
                }
                con.Close();
            }

            {
                try
                {
                    string sql = "Select * from TB_Company";
                    con = Bip.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader != null && reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                label1.Text = reader[1].ToString();
                                dateTimePicker1.Text = reader[17].ToString();
                            }
                        }
                        else
                        {
                            label1.Text = string.Empty;
                        }

                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            
            
            
            textBox_Password.UseSystemPasswordChar = true;
            //textBox_User_Name.UseSystemPasswordChar = true;
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Company";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();

                comboBox1.DisplayMember = "Company_Name";
                comboBox1.ValueMember = "Company_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }

            
            if (Properties.Settings.Default.UserName != string.Empty)
            {
                textBox_User_Name.Text = Properties.Settings.Default.UserName;
                textBox_Password.Text = Properties.Settings.Default.Password;
                checkBox1.Checked = true;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                Properties.Settings.Default.UserName = textBox_User_Name.Text;
                Properties.Settings.Default.Password = textBox_Password.Text;
                Properties.Settings.Default.Save();
            }
            if (checkBox1.Checked == false)
            {
                Properties.Settings.Default.UserName = "";
                Properties.Settings.Default.Password = "";
                Properties.Settings.Default.Save();
            }





            //DateTime dt1 = DateTime.Now;
            //DateTime dt2 = dateTimePicker1.Value; 
            //if (dt1.Date > dt2.Date)
            //{
            //    MessageBox.Show("Application Date is Expire. Please contract with administrator.", "MY ERP2018", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            //else
            {
                string User_Name = Encrypt(textBox_User_Name.Text);
                string Password = Encrypt(textBox_Password.Text);
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where User_name='" + User_Name + "' And Password='" + Password + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    TechDefenderSbd_HRM.Leave.Main_From from = new TechDefenderSbd_HRM.Leave.Main_From(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.Show();
                    this.Hide();
                    //MessageBox.Show("Wellcome to Mr.'" + textBox_User_Name.Text + "'", "MYERP2018", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    label5.Text = "Successful";
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    label5.Text = "Faill";
                }
                con.Close();
            }
            //
            //string User_Name1 = Encrypt(textBox_User_Name.Text);
            //string Password1 = Encrypt(textBox_Password.Text);
            //{
            //    try
            //    {
            //        int exex = 0;
            //        foreach (DataGridViewRow row in dataGridView1.Rows)
            //        {
            //            string s = Convert.ToString(row.Cells[0].Value);                        
            //            {
            //                con = Bip.openConnection();
            //                String sql = "Select * from Schooldb";
            //                cmd = new SqlCommand(sql, con);
            //                cmd.CommandText = "Pro_User_Login_Logs";
            //                cmd.CommandType = CommandType.StoredProcedure;

            //                cmd.Parameters.Add("@User_ID", SqlDbType.VarChar);
            //                cmd.Parameters["@User_ID"].Value = comboBox2.SelectedValue;

            //                cmd.Parameters.Add("@Login_Branch", SqlDbType.BigInt);
            //                cmd.Parameters["@Login_Branch"].Value = comboBox1.SelectedValue;

            //                cmd.Parameters.Add("@Login_Status", SqlDbType.VarChar);
            //                cmd.Parameters["@Login_Status"].Value = label5.Text;

            //                exex += cmd.ExecuteNonQuery();
            //                con.Close();
            //            }
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.Message);
            //    }
            //}  


        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox_User_Name_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox_Password.Focus();
            }
        }

        private void textBox_Password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //DateTime dt1 = DateTime.Now;
                //DateTime dt2 = dateTimePicker1.Value; //DateTime.Parse("31/12/2018");
                //if (dt1.Date > dt2.Date)
                //{
                //    MessageBox.Show("Application Date is Expire. Please contract with administrator.", "MY ERP2018", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //}
                //else
                {
                    string User_Name = Encrypt(textBox_User_Name.Text);
                    string Password = Encrypt(textBox_Password.Text);
                    con = Bip.openConnection();
                    SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where User_name='" + User_Name + "' And Password='" + Password + "'", con);
                    DataTable ds = new System.Data.DataTable();
                    dt.Fill(ds);
                    if (ds.Rows.Count == 1)
                    {
                        TechDefenderSbd_HRM.Leave.Main_From from = new TechDefenderSbd_HRM.Leave.Main_From(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                        from.Show();
                        this.Hide();
                        //MessageBox.Show("Wellcome to Mr.'" + textBox_User_Name.Text + "'", "MYERP2018", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    con.Close();
                } 
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM B_User";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();

                comboBox2.DisplayMember = "Name";
                comboBox2.ValueMember = "user_id";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //label1.SetBounds(x, y, 1, 1);
            //x--;
            //    if(x>1000)
            //    {
            //        x=1;
            //    }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }
    }
}
