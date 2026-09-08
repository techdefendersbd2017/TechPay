using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using TechDefenderSbd_HRM.Connection;

namespace TechDefenderSbd_HRM.Salary
{
    public partial class Payroll_Reports : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Payroll_Reports(string user_ID, string user)
        {
            InitializeComponent();

            label15.Text = user_ID;
            label16.Text = user;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Seperation_Status";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Resign_Status.DisplayMember = "Seperation_Name";
                comboBox_Resign_Status.ValueMember = "Seperation_Code";
                comboBox_Resign_Status.DataSource = ds.Tables[0];
                comboBox_Resign_Status.Enabled = true;
                con.Close();
            }
            //=======================TB_Branch
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Branch_Code,Branch_Name FROM TB_Branch Order By Branch_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            //=======================TB_Department
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Department_Code,Department_Name FROM TB_Department Order By Department_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
            //=======================TB_Section
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Section_Code,Section_Name FROM TB_Section Order By Section_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView3.DataSource = dt;
            }
            //=======================TB_Line
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Line_Code,Line_Name FROM TB_Line Order By Line_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView4.DataSource = dt;
            }
            //=======================TB_Catagory
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Catagory_Code,Catagory_Name FROM TB_Catagory Order By Catagory_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView5.DataSource = dt;
            }
            //=======================TB_Designation
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Designation_Code,Desigation_name FROM TB_Designation Order By Desigation_name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView6.DataSource = dt;
            }
            //=======================TB_Floor
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Foor_code,Floor_Name FROM TB_Floor Order By Floor_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView7.DataSource = dt;
            }
            //=======================TB_Shift
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Shift_Code,Shift_Name FROM TB_Shift Order By Shift_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView8.DataSource = dt;
            }
            //=======================Designation Level
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Designation_Catagory_ID,Designation_Catagory_Name FROM Designation_Catagory Order By Designation_Catagory_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView9.DataSource = dt;
            }
        }

        private void Payroll_Reports_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;

            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Seperation_Status";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Resign_Status.DisplayMember = "Seperation_Name";
                comboBox_Resign_Status.ValueMember = "Seperation_Code";
                comboBox_Resign_Status.DataSource = ds.Tables[0];
                comboBox_Resign_Status.Enabled = true;
                con.Close();
            }
            //=======================TB_Branch
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Branch_Code,Branch_Name FROM TB_Branch Order By Branch_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            //=======================TB_Department
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Department_Code,Department_Name FROM TB_Department Order By Department_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
            //=======================TB_Section
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Section_Code,Section_Name FROM TB_Section Order By Section_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView3.DataSource = dt;
            }
            //=======================TB_Line
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Line_Code,Line_Name FROM TB_Line Order By Line_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView4.DataSource = dt;
            }
            //=======================TB_Catagory
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Catagory_Code,Catagory_Name FROM TB_Catagory Order By Catagory_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView5.DataSource = dt;
            }
            //=======================TB_Designation
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Designation_Code,Desigation_name FROM TB_Designation Order By Desigation_name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView6.DataSource = dt;
            }
            //=======================TB_Floor
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Foor_code,Floor_Name FROM TB_Floor Order By Floor_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView7.DataSource = dt;
            }
            //=======================TB_Shift
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Shift_Code,Shift_Name FROM TB_Shift Order By Shift_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView8.DataSource = dt;
            }
            //=======================Designation Level
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Designation_Catagory_ID,Designation_Catagory_Name FROM Designation_Catagory Order By Designation_Catagory_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView9.DataSource = dt;
            }
            //=======================Pay_Status
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Pay_Status Order By Pay_Status_ID asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox3.DisplayMember = "Pay_Status_Name";
                comboBox3.ValueMember = "Pay_Status_ID";
                comboBox3.DataSource = ds.Tables[0];
                comboBox3.Enabled = true;
                con.Close();
            }
            //=======================Bank_Information
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Bank_Information";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Bank_Name";
                comboBox2.ValueMember = "Bank_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM View_User_Access_Reports where  Menu=4 and user_id='" + label15.Text + "' order by Report_Name Asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Report_Name";
                comboBox1.ValueMember = "Report_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            checkBox2.Text = "Select/De-Select All " + button1.Text + "";


            if (panel4.Visible == false)
            {
                panel4.Visible = true;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.Fill;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
            else
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            checkBox2.Text = "Select/De-Select All " + button2.Text + "";

            if (panel5.Visible == false)
            {
                panel4.Visible = false;
                panel5.Visible = true;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.Fill;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
            else
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            checkBox2.Text = "Select/De-Select All " + button3.Text + "";

            if (panel6.Visible == false)
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = true;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.Fill;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
            else
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            checkBox2.Text = "Select/De-Select All " + button4.Text + "";

            if (panel7.Visible == false)
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = true;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.Fill;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
            else
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            checkBox2.Text = "Select/De-Select All " + button6.Text + "";

            if (panel8.Visible == false)
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = true;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.Fill;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
            else
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            checkBox2.Text = "Select/De-Select All " + button5.Text + "";

            if (panel9.Visible == false)
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = true;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.Fill;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
            else
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            checkBox2.Text = "Select/De-Select All " + button8.Text + "";

            if (panel10.Visible == false)
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = true;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.Fill;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
            else
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            checkBox2.Text = "Select/De-Select All " + button10.Text + "";

            if (panel11.Visible == false)
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = true;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.Fill;
                panel12.Dock = DockStyle.None;
            }
            else
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            checkBox2.Text = "Select/De-Select All " + button9.Text + "";

            if (panel12.Visible == false)
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = true;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.Fill;
            }
            else
            {
                panel4.Visible = false;
                panel5.Visible = false;
                panel6.Visible = false;
                panel7.Visible = false;
                panel8.Visible = false;
                panel9.Visible = false;
                panel10.Visible = false;
                panel11.Visible = false;
                panel12.Visible = false;
                panel4.Dock = DockStyle.None;
                panel5.Dock = DockStyle.None;
                panel6.Dock = DockStyle.None;
                panel7.Dock = DockStyle.None;
                panel8.Dock = DockStyle.None;
                panel9.Dock = DockStyle.None;
                panel10.Dock = DockStyle.None;
                panel11.Dock = DockStyle.None;
                panel12.Dock = DockStyle.None;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                if (dataGridView1.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        row.Cells[CLM1.Name].Value = true;
                    }
                }
                if (dataGridView2.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView2.Rows)
                    {
                        row.Cells[CLM2.Name].Value = true;
                    }
                }
                if (dataGridView3.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView3.Rows)
                    {
                        row.Cells[CLM3.Name].Value = true;
                    }
                }
                if (dataGridView4.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView4.Rows)
                    {
                        row.Cells[CLM4.Name].Value = true;
                    }
                }
                if (dataGridView5.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView5.Rows)
                    {
                        row.Cells[CLM5.Name].Value = true;
                    }
                }
                if (dataGridView6.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView6.Rows)
                    {
                        row.Cells[CLM6.Name].Value = true;
                    }
                }
                if (dataGridView7.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView7.Rows)
                    {
                        row.Cells[CLM7.Name].Value = true;
                    }
                }
                if (dataGridView8.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView8.Rows)
                    {
                        row.Cells[CLM8.Name].Value = true;
                    }
                }
                if (dataGridView9.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView9.Rows)
                    {
                        row.Cells[CLM9.Name].Value = true;
                    }
                }

            }
            else
            {
                if (dataGridView1.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        row.Cells[CLM1.Name].Value = false;
                    }
                }
                if (dataGridView2.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView2.Rows)
                    {
                        row.Cells[CLM2.Name].Value = false;
                    }
                }
                if (dataGridView3.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView3.Rows)
                    {
                        row.Cells[CLM3.Name].Value = false;
                    }
                }
                if (dataGridView4.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView4.Rows)
                    {
                        row.Cells[CLM4.Name].Value = false;
                    }
                }
                if (dataGridView5.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView5.Rows)
                    {
                        row.Cells[CLM5.Name].Value = false;
                    }
                }
                if (dataGridView6.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView6.Rows)
                    {
                        row.Cells[CLM6.Name].Value = false;
                    }
                }
                if (dataGridView7.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView7.Rows)
                    {
                        row.Cells[CLM7.Name].Value = false;
                    }
                }
                if (dataGridView8.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView8.Rows)
                    {
                        row.Cells[CLM8.Name].Value = false;
                    }
                }
                if (dataGridView9.Visible == true)
                {
                    foreach (DataGridViewRow row in dataGridView9.Rows)
                    {
                        row.Cells[CLM9.Name].Value = false;
                    }
                }

            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (textBox2.Text != "")
            {
                if (comboBox_Resign_Status.Text != "All")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox2.Text + ") and Resign_Status='" + comboBox_Resign_Status.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView10.DataSource = dt;
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView10.DataSource = dt;
                }
            }
            else
            {
                //==============Branch============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Branch_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {

                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Branch";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Branch_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Branch_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Departmenet============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView2.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Department_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Department_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Department_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView2.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Department";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Department_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Department_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Section============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView3.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Section_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView3.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Section";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Section_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Section_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Sub-Section============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView4.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Sub_Section_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView4.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Sub_Section";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Sub_Section_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Sub_Section_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Category============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView5.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Category_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView5.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Category";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Category_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Category_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Designation============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView6.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView6.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Designation_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Designation_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Floor============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Shift_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Shift";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Shift_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Shift_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Shift============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Shift_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Shift";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Shift_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Shift_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Designation Level============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView9.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation_Delete_Lavel";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView9.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation_Level";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Designation_Lavel_ID", SqlDbType.BigInt);
                                    cmd.Parameters["@Designation_Lavel_ID"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label15.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label4.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                if (comboBox_Resign_Status.Text == "Active")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Salary_Employee_View_N", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Status", comboBox3.SelectedValue.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else if (comboBox_Resign_Status.Text == "Seperation")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Salary_Employee_View_N_Seperation", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Status", comboBox3.SelectedValue.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else if (comboBox_Resign_Status.Text == "All")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Salary_Employee_View_N_All", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Status", comboBox3.SelectedValue.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Salary_Employee_View_N_Resign_Lefty_Others", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Status", comboBox3.SelectedValue.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
            }
            if (comboBox2.Text == "Yearly Salary Certificate")
            {
                if (textBox2.Text != "")
                {
                    {
                        DataTable dt = null;
                        dt = new DataTable();
                        con = conn.openConnection();
                        string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox2.Text + ")";
                        SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                        adpt.Fill(dt);
                        con.Close();
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            //===============================
            if (comboBox2.Text == "Monthly Confirm Increment List")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "Select ID_no,Name,Designation from View_Increment where Status_Name='Confirm'  and  Efective_Date='" + dateTimePicker1.Text + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            else if (comboBox1.Text == "Increment Letter")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select ID_no,Name,Designation from View_Increment where Status_Name='Confirm' and Increment_Name='Increment' and  Efective_Date='" + dateTimePicker1.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select ID_no,Name,Designation from View_Increment where Status_Name='Confirm' and Increment_Name='Increment' and Efective_Date='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            else if (comboBox1.Text == "Promotion Letter")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select ID_no,Name,Designation from View_Promotion where Status_Name='Confirm' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker1.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;

                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select ID_no,Name,Designation from View_Promotion where Status_Name='Confirm' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;

                }
            }
            else if (comboBox1.Text == "Increment and Promotion Letter")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select ID_no,Name,Designation from View_Promotion where Status_Name='Confirm' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker1.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select ID_no,Name,Designation from View_Promotion where Status_Name='Confirm' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker1.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            else if (comboBox1.Text == "Festival Bonus Sheet" || comboBox1.Text == "Festival Bank Forwarding")
            {
                if (comboBox_Resign_Status.Text == "Active")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Festival_Bounus_Employee_View_N", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label4.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
            }
            else if (comboBox1.Text == "Advance Salary Sheet" || comboBox1.Text == "Advance Salary Token")
            {
                if (comboBox_Resign_Status.Text == "Active")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Advance_Salary_Sheet_View_N", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label15.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label4.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
            }
            foreach (DataGridViewRow row in dataGridView10.Rows)
            {
                row.Cells[CLM10.Name].Value = true;
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView10.Rows)
            {
                row.Cells[CLM10.Name].Value = true;
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView10.Rows)
            {
                row.Cells[CLM10.Name].Value = false;
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM View_User_Access_Reports where  Menu=4 and user_id='" + label15.Text + "' order by Report_Name Asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Report_Name";
                comboBox1.ValueMember = "Report_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void Payroll_Reports_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F12)
            {
                if (button15.Visible == false)
                {
                    button7.Visible = true;
                    button15.Visible = true;
                    button16.Visible = true;
                }
                else
                {
                    button7.Visible = false;
                    button15.Visible = false;
                    button16.Visible = false;
                }
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            //////
            {
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView10.Rows)
                    {
                        //string s = Convert.ToString(row.Cells[0].Value);
                        //if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_Delete_New";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label15.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label4.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            //===============================Select Employee==================================
            {
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView10.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_ID_New2";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label15.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label4.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            if (comboBox2.Text == "--Select--")
            {
                if (comboBox1.Text == "Salary Sheet Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_Bangla_Comp";
                }
                if (comboBox1.Text == "Salary Sheet English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_English_Comp";
                }
                if (comboBox1.Text == "Bank Forwarding")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Bank_Forwording_Comp";
                }
                if (comboBox1.Text == "Pay Slip Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Pay_Slip_Bangla_Comp";
                }
                if (comboBox1.Text == "Pay Slip English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Pay_Slip_English_Comp";
                }
                if (comboBox1.Text == "Monthly Confirm Increment List")
                {
                    prm = " and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2 and Promotion_Catagory not in (2,3)";
                    reportName = "Increment_List";
                }
                if (comboBox1.Text == "Monthly Confirm Increment List Staff")
                {
                    prm = " and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2 and Promotion_Catagory in (2,3)";
                    reportName = "Increment_List";
                }
                if (comboBox1.Text == "Increment Letter")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5  and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2";
                    reportName = "Increment_Letter";
                }
                if (comboBox1.Text == "Promotion Letter")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5  and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2";
                    reportName = "Promotion_Letter";
                }
                if (comboBox1.Text == "Designation Change Letter")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5  and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2";
                    reportName = "Designation_Change_Letter";
                }
                if (comboBox1.Text == "Increment and Promotion Letter")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5  and Efective_Date = '" + dateTimePicker1.Text + "' and Increment_Status=2";
                    reportName = "Increment_Promotion_Letter";
                }
                if (comboBox1.Text == "Festival Bonus Sheet")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5 and Effective_Date = '" + dateTimePicker1.Text + "'";
                    reportName = "Festival_Bonus";
                }
                if (comboBox1.Text == "Festival Bank Forwarding")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5 and Effective_Date = '" + dateTimePicker1.Text + "'";
                    reportName = "Festival_Bank_Forwarding";
                }
                if (comboBox1.Text == "Advance Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Advance_Salary_Sheet_Comp";
                }
                if (comboBox1.Text == "Advance Salary Token")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Advance_Salary_Token";
                }
                if (comboBox1.Text == "Yearly TDS Information")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and From_Months Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    reportName = "TDS_Information";
                }
                if (comboBox1.Text == "Schedule-C")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Salary_Sheet_Information.Tax_Deduction>0";
                    reportName = "Schedule_C";
                }
                if (comboBox1.Text == "Yearly Salary Certificate")
                {
                    try
                    {
                        int exex = 0;
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            string s = Convert.ToString(row.Cells[0].Value);
                            if (s == "True")
                            {
                                con = conn.openConnection();
                                String sql = "Select * from HR_PAYROLL_DB";
                                cmd = new SqlCommand(sql, con);
                                cmd.CommandText = "Pro_Yearly_Salary_Information_For_TDS";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                                cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                                cmd.Parameters.Add("@From_Date", SqlDbType.Date);
                                cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                                cmd.Parameters.Add("@till_Date", SqlDbType.Date);
                                cmd.Parameters["@till_Date"].Value = dateTimePicker2.Text;

                                exex += cmd.ExecuteNonQuery();
                                con.Close();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Yearly_Salary_Information_For_TDS.From_Date Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    reportName = "YearlySalaryCertificate";
                }



            }
            else
            {
                if (comboBox1.Text == "Salary Sheet Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Salary_Sheet_Bangla_Comp";
                }
                if (comboBox1.Text == "Salary Sheet English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Salary_Sheet_English_Comp";
                }
                if (comboBox1.Text == "Bank Forwarding")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Bank_Forwording_Comp";
                }
                if (comboBox1.Text == "Pay Slip Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Pay_Slip_Bangla_Comp";
                }
                if (comboBox1.Text == "Pay Slip English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Pay_Slip_English_Comp";
                }
                if (comboBox1.Text == "Festival Bonus Sheet")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5 and Festival_Bonus.Effective_Date = '" + dateTimePicker1.Text + "' and Festival_Bonus.Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Festival_Bonus";
                }
                if (comboBox1.Text == "Festival Bank Forwarding")
                {
                    prm = "and User_ID='" + label15.Text + "' and From_Code=5 and Festival_Bonus.Effective_Date = '" + dateTimePicker1.Text + "' and Festival_Bonus.Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Festival_Bank_Forwarding";
                }
                if (comboBox1.Text == "Advance Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Advance_Salary_Sheet_Comp";
                }
                if (comboBox1.Text == "Advance Salary Token")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Advance_Salary_Token";
                }
                if (comboBox1.Text == "Yearly TDS Information")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and From_Months Between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    reportName = "TDS_Information";
                }
                if (comboBox1.Text == "Schedule-C")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Salary_Sheet_Information.Tax_Deduction>0";
                    reportName = "Schedule_C";
                }
            }
            if (comboBox2.Text == "Early Out Deduction List")
            {
                prm = "and Lanch_out_Minite>0 and Months ='" + dateTimePicker1.Value.Month + "'and Years ='" + dateTimePicker1.Value.Year + "'and  User_ID='" + label15.Text + "' and From_Code=5";
                reportName = "Lunch_out_Deduct_list";
            }
            Payroll_Reports_View rptview = new Payroll_Reports_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView10.Rows)
                    {
                        //string s = Convert.ToString(row.Cells[0].Value);
                        //if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_Delete_New";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label15.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label4.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            //===============================Select Employee==================================
            {
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView10.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_ID_New2";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label15.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label4.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            if (comboBox2.Text == "--Select--")
            {
                if (comboBox1.Text == "Salary Sheet Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_Bangla_Org";
                }
                if (comboBox1.Text == "OT Sheet and Others Payment Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and [Adjust_OT_Amount]+[Adjust_night_Tiffin_Holiday_amount]+[Adjust_OT_Amount_Adjust_night_Tiffin_Holiday_amount]+[Adjust_Holiday_Amount]+[Adjust_Others_Amount_Tiffin_Brackfast_Lunch_Friday]>0 ";
                    reportName = "Adjust_OT_Others_Payment_Sheet";
                }
                if (comboBox1.Text == "OT Sheet and Others Payment English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and [Adjust_OT_Amount]+[Adjust_night_Tiffin_Holiday_amount]+[Adjust_OT_Amount_Adjust_night_Tiffin_Holiday_amount]+[Adjust_Holiday_Amount]+[Adjust_Others_Amount_Tiffin_Brackfast_Lunch_Friday]>0 ";
                    reportName = "Adjust_OT_Others_Payment_Sheet_English";
                }
                if (comboBox1.Text == "Salary Sheet English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_English_Org";
                }
                if (comboBox1.Text == "Unpaid Salary Information")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Sheet_Unpaid";
                }
                if (comboBox1.Text == "Pay Slip Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Pay_Slip_Bangla_Org";
                }
                if (comboBox1.Text == "Pay Slip English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Pay_Slip_English_Org";
                }
                if (comboBox1.Text == "Advance Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Advance_Salary_Sheet_Org";
                }
                if (comboBox1.Text == "Salary Token")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'";
                    reportName = "Salary_Token";
                }
                if (comboBox1.Text == "Schedule-C")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Salary_Sheet_Information.Tax_Deduction>0";
                    reportName = "Schedule_C";
                }


            }
            else
            {
                if (comboBox1.Text == "Salary Sheet Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Salary_Sheet_Bangla_Org";
                }
                if (comboBox1.Text == "OT Sheet and Others Payment Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox2.SelectedValue + "' and [Adjust_OT_Amount]+[Adjust_night_Tiffin_Holiday_amount]+[Adjust_OT_Amount_Adjust_night_Tiffin_Holiday_amount]+[Adjust_Holiday_Amount]+[Adjust_Others_Amount_Tiffin_Brackfast_Lunch_Friday]>0 ";
                    reportName = "Adjust_OT_Others_Payment_Sheet";
                }
                if (comboBox1.Text == "OT Sheet and Others Payment English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox2.SelectedValue + "' and [Adjust_OT_Amount]+[Adjust_night_Tiffin_Holiday_amount]+[Adjust_OT_Amount_Adjust_night_Tiffin_Holiday_amount]+[Adjust_Holiday_Amount]+[Adjust_Others_Amount_Tiffin_Brackfast_Lunch_Friday]>0 ";
                    reportName = "Adjust_OT_Others_Payment_Sheet_English";
                }
                if (comboBox1.Text == "Salary Sheet English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Salary_Sheet_English_Org";
                }
                if (comboBox1.Text == "Unpaid Salary Information")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Salary_Sheet_Unpaid";
                }
                if (comboBox1.Text == "Bank Forwarding")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Bank_Forwording_Extra";
                }
                if (comboBox1.Text == "Pay Slip Bangla")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Pay_Slip_Bangla_Org";
                }
                if (comboBox1.Text == "Pay Slip English")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Pay_Slip_English_Org";
                }
                if (comboBox1.Text == "Advance Salary Sheet")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Advance_Years = '" + dateTimePicker1.Value.Year + "' and Advance_Months='" + dateTimePicker1.Value.Month + "'and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Advance_Salary_Sheet_Org";
                }
                if (comboBox1.Text == "Salary Token")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Years = '" + dateTimePicker1.Value.Year + "' and Months='" + dateTimePicker1.Value.Month + "' and Bank_Holder='" + comboBox2.SelectedValue + "'";
                    reportName = "Salary_Token";
                }
                if (comboBox1.Text == "Schedule-C")
                {
                    prm = " and User_ID='" + label15.Text + "' and From_Code=5 and Salary_Sheet_Information.Years = '" + dateTimePicker1.Value.Year + "' and Salary_Sheet_Information.Months='" + dateTimePicker1.Value.Month + "' and Salary_Sheet_Information.Tax_Deduction>0";
                    reportName = "Schedule_C";
                }
            }
            if (comboBox1.Text == "Final Settlement")
            {
                prm = " and User_ID='" + label15.Text + "' and From_Code=5 ";
                reportName = "Full_Final";
            }
            if (comboBox1.Text == "Early Out Deduction List")
            {
                prm = "and Lanch_out_Minite>0 and Months ='" + dateTimePicker1.Value.Month + "'and Years ='" + dateTimePicker1.Value.Year + "'  and  User_ID='" + label15.Text + "' and From_Code=5";
                reportName = "Lunch_out_Deduct_list";
            }
            Payroll_Reports_View rptview = new Payroll_Reports_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
            //========================Original View end   
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT * FROM View_For_Salary_Sheet_Export where Months='" + dateTimePicker1.Value.Month + "' and Years='" + dateTimePicker1.Value.Year + "' ";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            else
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT * FROM View_For_Salary_Sheet_Export where ID_no in(" + textBox2.Text + ") and Months='" + dateTimePicker1.Value.Month + "' and Years='" + dateTimePicker1.Value.Year + "' ";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            foreach (DataGridViewRow row in dataGridView10.Rows)
            {
                row.Cells[CLM10.Name].Value = true;
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (dataGridView10.Rows.Count > 0)
            {
                Microsoft.Office.Interop.Excel.ApplicationClass XcelApp = new Microsoft.Office.Interop.Excel.ApplicationClass();
                XcelApp.Application.Workbooks.Add(Type.Missing);
                for (int i = 1; i < dataGridView10.Columns.Count + 1; i++)
                {
                    XcelApp.Cells[1, i] = dataGridView10.Columns[i - 1].HeaderText;
                }
                for (int i = 0; i < dataGridView10.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView10.Columns.Count; j++)
                    {
                        XcelApp.Cells[i + 2, j + 1] = dataGridView10.Rows[i].Cells[j].Value.ToString();
                    }
                }
                XcelApp.Columns.AutoFit();
                XcelApp.Visible = true;
            }
        }
    }
}
