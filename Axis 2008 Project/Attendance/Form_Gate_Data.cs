using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Data.SqlClient;
using TechDefenderSbd_HRM.Connection;
using System.Threading;
//using System.Threading.Tasks;

namespace TechDefenderSbd_HRM.Attendance
{
    public partial class Form_Gate_Data : Form
    {
        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Form_Gate_Data()
        {
            InitializeComponent();
        }

        private void Form_Gate_Data_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;//backgroundWorker1.WorkerReportsProgress = true;
            //backgroundWorker1.RunWorkerAsync(); 
        }

        private void button_Show_Click(object sender, EventArgs e)
        {

        }

        private void button_Select_All_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
            

        }

        private void button_De_Select_All_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
            

        }

        private void button_Gate_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Zk Tech")
            {

                if (textBox1.Text != "")
                {

                    //====================Only name & ID No Start=======================
                    {
                        Connection_String Bip = new Connection_String();
                        DataTable dt = null;
                        dt = new DataTable();
                        con = Bip.openConnection();
                        string query = "SELECT BADGENUMBER,NAME,MachineAlias,CHECKTIME FROM Punch_View where cast(CHECKTIME as Date) between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and BADGENUMBER in(" + textBox1.Text + ")";
                        SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                        adpt.Fill(dt);
                        con.Close();
                        dataGridView1.DataSource = dt;
                    }
                    //====================Only name & ID No End=======================
                }
                else
                {

                    //====================Only name & ID No Start=======================
                    {
                        Connection_String Bip = new Connection_String();
                        DataTable dt = null;
                        dt = new DataTable();
                        con = Bip.openConnection();
                        string query = "SELECT BADGENUMBER,NAME,MachineAlias,CHECKTIME FROM Punch_View where cast(CHECKTIME as Date) between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
                        SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                        adpt.Fill(dt);
                        con.Close();
                        dataGridView1.DataSource = dt;
                    }
                    //====================Only name & ID No End=======================
                }
                int numRows = dataGridView1.Rows.Count;
                label6.Text = numRows.ToString();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    row.Cells[Column1.Name].Value = true;
                }
            }
            else if (comboBox1.Text == "Hikvision")
            {
                if (textBox1.Text != "")
                {
                    {
                        HiKDB_connection Bip = new HiKDB_connection();
                        DataTable dt = null;
                        dt = new DataTable();
                        con = Bip.openConnection();
                        string query = "SELECT employeeID,deviceName,personName,authDateTime FROM attlog where cast(authDateTime as Date) between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and employeeID in(" + textBox1.Text + ") ";
                        SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                        adpt.Fill(dt);
                        con.Close();
                        dataGridView1.DataSource = dt;
                    }
                    //====================Only name & ID No Start=======================
                    {
                        HiKDB_connection Bip = new HiKDB_connection();
                        DataTable dt = null;
                        dt = new DataTable();
                        con = Bip.openConnection();
                        string query = "SELECT employeeID,deviceName,personName,authDateTime FROM attlog where cast(authDateTime as Date) between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and employeeID in(" + textBox1.Text + ")";
                        SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                        adpt.Fill(dt);
                        con.Close();
                        dataGridView1.DataSource = dt;
                    }
                    //====================Only name & ID No End=======================
                }
                else
                {
                    {
                        HiKDB_connection Bip = new HiKDB_connection();
                        DataTable dt = null;
                        dt = new DataTable();
                        con = Bip.openConnection();
                        string query = "SELECT  employeeID,deviceName,personName,authDateTime FROM attlog where cast(authDateTime as Date) between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
                        SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                        adpt.Fill(dt);
                        con.Close();
                        dataGridView1.DataSource = dt;
                    }
                    //====================Only name & ID No Start=======================
                    {
                        HiKDB_connection Bip = new HiKDB_connection();
                        DataTable dt = null;
                        dt = new DataTable();
                        con = Bip.openConnection();
                        string query = "SELECT  employeeID,deviceName,personName,authDateTime FROM attlog where cast(authDateTime as Date) between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
                        SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                        adpt.Fill(dt);
                        con.Close();
                        dataGridView1.DataSource = dt;
                    }
                    //====================Only name & ID No End=======================
                }
                int numRows = dataGridView1.Rows.Count;
                label6.Text = numRows.ToString();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    row.Cells[Column1.Name].Value = true;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label4.Text = "";
            //=====================Lock System========================================
            {
                try
                {
                    string sql = "SELECT * FROM Lock_Months where datepart(Month,Lock_Month) ='" + dateTimePicker1.Value.Month + "' and datepart(Year,Lock_Month) ='" + dateTimePicker1.Value.Year + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                label4.Text = "This Month Lock";
                            }
                        }
                        else
                        {

                            //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            if (label4.Text != "This Month Lock")
            {
                try
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = Bip.openConnection();
                            String sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Punch_data";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@Id_no", SqlDbType.BigInt);
                            cmd.Parameters["@Id_no"].Value = (row.Cells[1].Value);
                            cmd.Parameters.Add("@punch_Date", SqlDbType.DateTime);
                            cmd.Parameters["@punch_Date"].Value = (row.Cells[4].Value);
                            cmd.Parameters.Add("@punch_time", SqlDbType.DateTime);
                            cmd.Parameters["@punch_time"].Value = (row.Cells[4].Value);
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Punch Gate Sucessfull", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ab)
                {
                    con.Close();
                    MessageBox.Show(ab.Message);
                }
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }


        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {
            
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            //int a;
            //a = Convert.ToInt32(label6.Text);
            for (int i = 1; i <= 100; i++)
            {
                Thread.Sleep(10);
                backgroundWorker1.WorkerReportsProgress = true;
                backgroundWorker1.ReportProgress(i);
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
            //label7.Text = e.ProgressPercentage.ToString()+" %";
        }

        private void Form_Gate_Data_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.Alt && e.KeyCode == Keys.F12)
            //{
            //    this.Height = 445;
            //}
            //else
            //{
            //    this.Height = 118;
            //}
        }

    }
}
