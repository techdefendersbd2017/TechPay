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
using TechDefenderSbd_HRM.View;
using System.Drawing.Imaging;
using System.IO;
using TechDefenderSbd_HRM.Leave;

namespace TechDefenderSbd_HRM.Report.Employee_Information
{
    public partial class View_Service_book : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        String U_ID; String U_Name;

        public View_Service_book(string user_ID, string user)
        {
            InitializeComponent();
            U_ID = user_ID;
            U_Name = user;
        }
        MemoryStream ms;
        void conv_photo()
        {
            if (picture_Emp.Image != null)
            {
                ms = new MemoryStream();
                picture_Emp.Image.Save(ms, ImageFormat.Jpeg);
                byte[] photo_aray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(photo_aray, 0, photo_aray.Length);
                cmd.Parameters.AddWithValue("@photo", photo_aray);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            prm = " and Employee_information_new.ID_no in("+textBox1.Text+")";
            reportName = "Service_book_Ka";
            Service_Book_View rptview = new Service_Book_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            prm = " and Employee_information_new.ID_no in(" + textBox1.Text + ")";
            reportName = "Service_book_Kha";
            Service_Book_View rptview = new Service_Book_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            prm = " and Employee_information_new.ID_no in(" + textBox1.Text + ")";
            reportName = "Service_book_GA";
            Service_Book_View rptview = new Service_Book_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            prm = " and Employee_information_new.ID_no in(" + textBox1.Text + ")";
            reportName = "Service_book_GHA";
            Service_Book_View rptview = new Service_Book_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            prm = " and Employee_information_new.ID_no in(" + textBox1.Text + ")";
            reportName = "Service_book_ya";
            Service_Book_View rptview = new Service_Book_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void View_Service_book_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                {
                    try
                    {
                        string sql = "Select * from Employee_View_By_Code where ID_no='" + textBox1.Text + "'";
                        con = conn.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader != null && reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox2.Text = reader[3].ToString();
                                    dateTimePicker1.Text = reader[5].ToString();
                                    textBox4.Text = reader[11].ToString();
                                    textBox5.Text = reader[12].ToString();
                                    textBox3.Text = reader[14].ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("This ID- '" + textBox1.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                textBox2.Text = string.Empty;
                                dateTimePicker1.Text = string.Empty;
                                textBox4.Text = string.Empty;
                                textBox5.Text = string.Empty;
                                textBox3.Text = string.Empty;
                                picture_Emp.Image = Properties.Resources.images;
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
                    con = conn.openConnection();
                    {
                        cmd = new SqlCommand("select * from Emp_Photo where Emp_no='" + textBox1.Text + "'", con);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            MemoryStream ms = new MemoryStream((byte[])ds.Tables[0].Rows[0]["Photo"]);
                            picture_Emp.Image = new Bitmap(ms);
                        }
                        else
                        {
                            //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        }
                    }
                    con.Close();
                }
            }
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            //textBox6.ReadOnly = true;
            //textBox6.Text = string.Empty;
            //textBox1.ReadOnly = false;
        }

        private void textBox6_Click(object sender, EventArgs e)
        {
            //textBox1.ReadOnly = true;
            //textBox1.Text = string.Empty;
            //textBox6.ReadOnly = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            dateTimePicker1.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox6.Text = string.Empty;
            picture_Emp.Image = Properties.Resources.images;
            textBox1.ReadOnly = false;
            textBox6.ReadOnly = false;
        }
    }
}
