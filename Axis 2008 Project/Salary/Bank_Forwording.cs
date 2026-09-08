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

namespace TechDefenderSbd_HRM.Salary
{
    public partial class Bank_Forwording : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Bank_Forwording()
        {
            InitializeComponent();
        }

        private void Bank_Forwording_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Bank_Forword";
                    cmd.Parameters.AddWithValue("@Forword_Date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Forword_To", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Forword_Subject", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Forword_Details", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Forward_For", comboBox1.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Forwarding Save Sucessful", "Tech-Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);



                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            try
            {
                string sql = "Select * from Banks_Forwording where Forword_Month='" + dateTimePicker1.Value.Month + "' and Forword_Years='" + dateTimePicker1.Value.Year + "' and Forward_For='"+comboBox1.Text+"'";
                con = conn.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                    if (reader.HasRows)
                    {
                        {
                            dateTimePicker1.Text = reader[1].ToString();
                            textBox1.Text = reader[4].ToString();
                            textBox2.Text = reader[5].ToString();
                            textBox3.Text = reader[6].ToString();
                        }
                    }
                    else
                    {
                        dateTimePicker1.Text = string.Empty;
                        textBox1.Text = string.Empty;
                        textBox2.Text = string.Empty;
                        textBox3.Text = string.Empty;                       
                    }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
