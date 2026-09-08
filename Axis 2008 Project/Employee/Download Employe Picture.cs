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
using System.Drawing.Imaging;
using System.IO;

namespace TechDefenderSbd_HRM.Employee
{
    public partial class Download_Employe_Picture : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Download_Employe_Picture()
        {
            InitializeComponent();
        }
        //MemoryStream ms;

        private void button1_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    string sql = "Select * from Employee_View_new where ID_no='" + textBox1.Text + "'";
                    con = Bip.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        //if (reader.HasRows)
                        if (reader != null && reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox4.Text = reader[2].ToString();
                                textBox5.Text = reader[10].ToString();
                                textBox6.Text = reader[11].ToString();
                                textBox7.Text = reader[12].ToString();
                                textBox8.Text = reader[13].ToString();
                            }
                        }
                        else
                        {
                            MessageBox.Show("This ID- '" + textBox1.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            textBox4.Text = string.Empty;
                            textBox5.Text = string.Empty;
                            textBox6.Text = string.Empty;
                            textBox7.Text = string.Empty;
                            textBox8.Text = string.Empty;
                        }

                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            if (textBox1.Text != "")
            {
                con = Bip.openConnection();
                {
                    cmd = new SqlCommand("select * from Emp_Photo where Emp_no='" + textBox1.Text + "'", con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        MemoryStream ms = new MemoryStream((byte[])ds.Tables[0].Rows[0]["Photo"]);
                        pictureBox1.Image = new Bitmap(ms);
                    }
                    else
                    {
                        //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    }
                }
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox3.Text = textBox2.Text + "" + textBox1.Text+".jpg";
            File.Copy(textBox3.Text, Path.Combine(@"C:\Downloads Image\", Path.GetFileName(textBox3.Text)), true);
        }

        private void Download_Employe_Picture_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
        }
    }
}
