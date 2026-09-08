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
using CrystalDecisions.CrystalReports.Engine;
using TechDefenderSbd_HRM.View;

namespace TechDefenderSbd_HRM.Salary
{
    public partial class Increment_Approval : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;
        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Increment_Approval()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Increment")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Increment where Status_Name='" + comboBox2 .Text+ "' and Increment_Name='Increment' and  Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Increment where Status_Name='" + comboBox2.Text + "' and Increment_Name='Increment' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
            else if (comboBox1.Text == "Promotion")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;

                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;

                }
            }
            else if (comboBox1.Text == "Promotion and Increment")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {            
            try
            {
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    string s = Convert.ToString(row.Cells[0].Value);
                    if (s == "True")
                    {
                        con = conn.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_Monthly_Increment_Approved";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime);
                        cmd.Parameters["@efective_Date"].Value = dateTimePicker2.Text;

                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Increment Save Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
            if (comboBox1.Text == "Increment")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Increment where Status_Name='" + comboBox2.Text + "' and Increment_Name='Increment' and  Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Increment where Status_Name='" + comboBox2.Text + "' and Increment_Name='Increment' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
            else if (comboBox1.Text == "Promotion")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;

                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;

                }
            }
            else if (comboBox1.Text == "Promotion and Increment")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[Column3.Name].Value = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[Column3.Name].Value = false;
            }
        }

        private void Increment_Approval_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Increment_Promotion_Status";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Status_Name";
                comboBox2.ValueMember = "Status_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Increment_Catagory";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Increment_Name";
                comboBox1.ValueMember = "Increment_Catagory";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    string s = Convert.ToString(row.Cells[0].Value);
                    if (s == "True")
                    {
                        con = conn.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_Monthly_Increment_Delete";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime);
                        cmd.Parameters["@efective_Date"].Value = dateTimePicker2.Text;

                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Increment Save Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
            if (comboBox1.Text == "Increment")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Increment where Status_Name='" + comboBox2.Text + "' and Increment_Name='Increment' and  Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Increment where Status_Name='" + comboBox2.Text + "' and Increment_Name='Increment' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
            else if (comboBox1.Text == "Promotion")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;

                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;

                }
            }
            else if (comboBox1.Text == "Promotion and Increment")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    string s = Convert.ToString(row.Cells[0].Value);
                    if (s == "True")
                    {
                        con = conn.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_Monthly_Increment_ReOpen";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime);
                        cmd.Parameters["@efective_Date"].Value = dateTimePicker2.Text;

                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Increment Save Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
            if (comboBox1.Text == "Increment")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Increment where Status_Name='" + comboBox2.Text + "' and Increment_Name='Increment' and  Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Increment where Status_Name='" + comboBox2.Text + "' and Increment_Name='Increment' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
            else if (comboBox1.Text == "Promotion")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;

                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;

                }
            }
            else if (comboBox1.Text == "Promotion and Increment")
            {
                if (textBox2.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker2.Text + "' and ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where Status_Name='" + comboBox2.Text + "' and Increment_Name='Promotion and Increment' and Efective_Date='" + dateTimePicker2.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
            }
        }
    }
}
