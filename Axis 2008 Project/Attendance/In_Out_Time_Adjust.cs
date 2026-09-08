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
    public partial class In_Out_Time_Adjust : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public In_Out_Time_Adjust()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Time_Deduction_Selection", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Work_date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Punch_Time_Satrt", dateTimePicker2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Punch_Time_end", dateTimePicker3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Shift_Code", comboBox1.SelectedValue.ToString());
                    
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView1.DataSource = dt;
                }
                con.Close();
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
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
                            cmd.CommandText = "Pro_Time_Deduction_Selection_Confirm";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                            cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@Deduct_Time", SqlDbType.BigInt);
                            cmd.Parameters["@Deduct_Time"].Value = textBox1.Text;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Operation Successful");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Time_Deduction_Selection_Check", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Work_date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Punch_Time_Satrt", dateTimePicker2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Punch_Time_end", dateTimePicker3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Deduct_Time", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Shift_Code", comboBox1.SelectedValue.ToString());
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView1.DataSource = dt;
                }
                con.Close();
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void In_Out_Time_Adjust_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Shift order by Shift_Name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Shift_Name";
                comboBox1.ValueMember = "Shift_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }
    }
}
