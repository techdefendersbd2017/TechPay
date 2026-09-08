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

namespace TechDefenderSbd_HRM.Leave
{
    public partial class Leave_process : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Leave_process()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no='" + textBox1.Text + "'";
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
                string query = "SELECT ID_no,Name,Designation FROM View_Emp";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void Leave_process_Load(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Leave_Name_List";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Leave_Name";
                comboBox1.ValueMember = "Leave_code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Leave_process";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                        cmd.Parameters.Add("@Leave_Code", SqlDbType.BigInt);
                        cmd.Parameters["@Leave_Code"].Value = comboBox1.SelectedValue;
                        cmd.Parameters.Add("@Years", SqlDbType.BigInt);
                        cmd.Parameters["@Years"].Value = comboBox2.Text;
                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                if (exex < 0)
                {
                    MessageBox.Show("Selected Process Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Please Select Employee", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
        }
    }
}
