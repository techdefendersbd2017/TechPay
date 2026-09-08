using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data.OleDb;
using TechDefenderSbd_HRM.Connection;

namespace TechDefenderSbd_HRM.Salary
{
    public partial class Manual_Increment_upload : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Manual_Increment_upload()
        {
            InitializeComponent();
        }

        private void Manual_Increment_upload_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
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

        private void button5_Click(object sender, EventArgs e)
        {
            OpenFileDialog File = new OpenFileDialog();
            if (File.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                textBox1.Text = File.FileName;
            }
            if (textBox1.Text == "")
            {
                MessageBox.Show("Please Upload Your File", "Tech Defenders BD", MessageBoxButtons.OK);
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
                        cmd.CommandText = "Pro_Monthly_Manual_Increment_Upload";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@id_no", SqlDbType.BigInt);
                        cmd.Parameters["@id_no"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@New_Designation", SqlDbType.VarChar);
                        cmd.Parameters["@New_Designation"].Value = (row.Cells[5].Value);

                        cmd.Parameters.Add("@Old_Gross", SqlDbType.BigInt);
                        cmd.Parameters["@Old_Gross"].Value = (row.Cells[6].Value);

                        cmd.Parameters.Add("@increment_Value", SqlDbType.VarChar);
                        cmd.Parameters["@increment_Value"].Value = (row.Cells[7].Value);

                        cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime);
                        cmd.Parameters["@efective_Date"].Value = dateTimePicker1.Text;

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
    }
}
