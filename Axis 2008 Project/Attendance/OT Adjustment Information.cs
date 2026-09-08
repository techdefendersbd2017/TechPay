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

namespace TechDefenderSbd_HRM.Attendance
{
    public partial class OT_Adjustment_Information : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public OT_Adjustment_Information()
        {
            InitializeComponent();
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as time) as org_in_time,cast(org_out_time as time) as org_out_time,OT_Hours FROM Attendance_View where Work_date='" + dateTimePicker1.Text + "'";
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
                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as time) as org_in_time,cast(org_out_time as time) as org_out_time,OT_Hours FROM Attendance_View where ID_no in(" + textBox1.Text + ") and Work_date='" + dateTimePicker1.Text + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
            // else if (comboBox1.Text != "" && textBox1.Text != "")
            //{
            //    DataTable dt = null;
            //    dt = new DataTable();
            //    con = conn.openConnection();
            //    string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as time) as org_in_time,cast(org_out_time as time) as org_out_time,OT_Hours FROM Attendance_View where ID_no in('" + textBox1.Text + "') and Department=('" + comboBox1.Text + "') and Work_date='" + dateTimePicker1.Text + "'";
            //    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //    adpt.Fill(dt);
            //    con.Close();
            //    dataGridView1.DataSource = dt;
            //}
            //else if (comboBox1.Text != "")
            //{
            //    DataTable dt = null;
            //    dt = new DataTable();
            //    con = conn.openConnection();
            //    string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as time) as org_in_time,cast(org_out_time as time) as org_out_time,OT_Hours FROM Attendance_View where Department=('" + comboBox1.Text + "') and Work_date='" + dateTimePicker1.Text + "'";
            //    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //    adpt.Fill(dt);
            //    con.Close();
            //    dataGridView1.DataSource = dt;
            //}
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Department";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Department_Name";
                comboBox1.ValueMember = "Department_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void OT_Adjustment_Information_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_OT_Deduction_Information_Delete";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Work_Date", SqlDbType.DateTime);
                        cmd.Parameters["@Work_Date"].Value = dateTimePicker1.Text;


                        cmd.Parameters.Add("@Deduction_Hours", SqlDbType.BigInt);
                        cmd.Parameters["@Deduction_Hours"].Value = textBox6.Text;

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
                        cmd.CommandText = "Pro_OT_Deduction_Information";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Work_Date", SqlDbType.DateTime);
                        cmd.Parameters["@Work_Date"].Value = dateTimePicker1.Text;


                        cmd.Parameters.Add("@Deduction_Hours", SqlDbType.BigInt);
                        cmd.Parameters["@Deduction_Hours"].Value = textBox6.Text;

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
    }
}
