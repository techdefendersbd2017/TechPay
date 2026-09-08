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
    public partial class Process_Pay_System : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Process_Pay_System()
        {
            InitializeComponent();
        }

        private void Process_Pay_System_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation FROM View_Emp";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;


                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    row.Cells[Column1.Name].Value = true;
                }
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
                        cmd.CommandText = "Pro_Pay_Process_System";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                        cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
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

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }
    }
}
