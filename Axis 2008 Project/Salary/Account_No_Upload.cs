using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;
using TechDefenderSbd_HRM.Connection;
using System.Data.SqlClient;

namespace TechDefenderSbd_HRM.Salary
{
    public partial class Account_No_Upload : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Account_No_Upload()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            OpenFileDialog File = new OpenFileDialog();
            if (File.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                textBox1.Text = File.FileName;
            }
            if (textBox1.Text == "")
            {
                MessageBox.Show("Please Upload Your File", "BSOFT", MessageBoxButtons.OK);
            }
            else
            {
                string connectionString = ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + textBox1.Text + ";Extended Properties=\"Excel 12.0 Xml;HDR=Yes;\";");
                OleDbConnection Conn = new OleDbConnection(connectionString);
                OleDbDataAdapter Myadapter = new OleDbDataAdapter("Select * From [" + textBox2.Text + "$]", Conn);
                DataTable dt = new DataTable();
                Myadapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    string s = Convert.ToString(row.Cells[0].Value);
                    if (s == "True")
                    {
                        con = conn.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandText = "Pro_Account_no_Update";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@id_no", SqlDbType.BigInt);
                        cmd.Parameters["@id_no"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@bank_holder", SqlDbType.VarChar);
                        cmd.Parameters["@bank_holder"].Value = (row.Cells[4].Value);

                        cmd.Parameters.Add("@Bank_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Bank_Name"].Value = (row.Cells[5].Value);

                        cmd.Parameters.Add("@A_C_No", SqlDbType.VarChar);
                        cmd.Parameters["@A_C_No"].Value = (row.Cells[6].Value);                   

                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Upload Successful......", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Account_No_Upload_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
