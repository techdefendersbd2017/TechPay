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
using System.Net;
using System.Net.Sockets;
using TechDefenderSbd_HRM.View;

namespace TechDefenderSbd_HRM.Attendance
{
    public partial class Manual_Attendance_2 : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        String Punch_Type = "2";

        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Manual_Attendance_2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                if (checkBox4.Checked == true)
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_After_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' and [Punch_Type]=" + Punch_Type + " order By Work_date asc";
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
                    string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_After_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker1.Text + "'and [Punch_Type]=" + Punch_Type + " order By Work_date asc";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            else
            {
                if (checkBox4.Checked == true)
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_After_Manual_Attendance where  Work_date between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'and [Punch_Type]=" + Punch_Type + " order By Work_date asc";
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
                    string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_After_Manual_Attendance where  Work_date = '" + dateTimePicker1.Text + "'and [Punch_Type]=" + Punch_Type + " order By Work_date asc";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Single Punch Out")
            {
                Punch_Type = "2";
            }
            else
            {
                Punch_Type = "1";
            }
        }

        private void button4_Click(object sender, EventArgs e)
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
                        String sql = "Select * from Schooldb";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_Date_Wise_Miss_Punch";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Work_Date", SqlDbType.DateTime);
                        cmd.Parameters["@Work_Date"].Value = row.Cells[4].Value;


                        //cmd.Parameters.Add("@In_Time", SqlDbType.DateTime);
                        //cmd.Parameters["@In_Time"].Value = row.Cells[5].Value;

                        //cmd.Parameters.Add("@Out_Time", SqlDbType.DateTime);
                        //cmd.Parameters["@Out_Time"].Value = row.Cells[6].Value;


                        cmd.Parameters.Add("@Missing_Type", SqlDbType.VarChar);
                        cmd.Parameters["@Missing_Type"].Value = Punch_Type;
                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                if (exex > 0)
                {
                    MessageBox.Show("Save Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Save Fail", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void Manual_Attendance_2_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            {
                prm = "and Work_date = '" + dateTimePicker1.Text + "'";
                reportName = "Miss_punch";
            }
            View_Miss_Punch rptview = new View_Miss_Punch();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
            //rptview.Show();
        }
    }
}
