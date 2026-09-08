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

namespace TechDefenderSbd_HRM.Employee
{
    public partial class Employee_Upload : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Employee_Upload()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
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

        private void button4_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Employee_Upload";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@Emp_ID", SqlDbType.BigInt);
                        cmd.Parameters["@Emp_ID"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Name", SqlDbType.VarChar);
                        cmd.Parameters["@Name"].Value = (row.Cells[2].Value);

                        cmd.Parameters.Add("@Bangal_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Bangal_Name"].Value = (row.Cells[3].Value);

                        cmd.Parameters.Add("@Joining_Date", SqlDbType.VarChar);
                        cmd.Parameters["@Joining_Date"].Value = (row.Cells[4].Value);

                        cmd.Parameters.Add("@Probation_End_Time", SqlDbType.VarChar);
                        cmd.Parameters["@Probation_End_Time"].Value = (row.Cells[5].Value);

                        cmd.Parameters.Add("@Compani_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Compani_Name"].Value = (row.Cells[6].Value);

                        cmd.Parameters.Add("@Branch_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Branch_Name"].Value = (row.Cells[7].Value);

                        cmd.Parameters.Add("@Department_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Department_Name"].Value = (row.Cells[8].Value);

                        cmd.Parameters.Add("@Section_name", SqlDbType.VarChar);
                        cmd.Parameters["@Section_name"].Value = (row.Cells[9].Value);

                        cmd.Parameters.Add("@Line_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Line_Name"].Value = (row.Cells[10].Value);

                        cmd.Parameters.Add("@Designation_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Designation_Name"].Value = (row.Cells[11].Value);

                        cmd.Parameters.Add("@Catagory_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Catagory_Name"].Value = (row.Cells[12].Value);

                        cmd.Parameters.Add("@Shift_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Shift_Name"].Value = (row.Cells[13].Value);

                        cmd.Parameters.Add("@Floor_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Floor_Name"].Value = (row.Cells[14].Value);

                        cmd.Parameters.Add("@Weekly_off_Day", SqlDbType.VarChar);
                        cmd.Parameters["@Weekly_off_Day"].Value = (row.Cells[15].Value);

                        cmd.Parameters.Add("@Gross_Salary", SqlDbType.BigInt);
                        cmd.Parameters["@Gross_Salary"].Value = (row.Cells[16].Value);

                        cmd.Parameters.Add("@Entry", SqlDbType.VarChar);
                        cmd.Parameters["@Entry"].Value = (row.Cells[17].Value);

                        cmd.Parameters.Add("@Brackdown_policy", SqlDbType.VarChar);
                        cmd.Parameters["@Brackdown_policy"].Value = (row.Cells[18].Value);

                        cmd.Parameters.Add("@MR", SqlDbType.VarChar);
                        cmd.Parameters["@MR"].Value = (row.Cells[19].Value);

                        cmd.Parameters.Add("@Bank_Holder", SqlDbType.VarChar);
                        cmd.Parameters["@Bank_Holder"].Value = (row.Cells[20].Value);

                        cmd.Parameters.Add("@Bank_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Bank_Name"].Value = (row.Cells[21].Value);

                        cmd.Parameters.Add("@A_C_No", SqlDbType.VarChar);
                        cmd.Parameters["@A_C_No"].Value = (row.Cells[22].Value);

                        cmd.Parameters.Add("@Tex_Holder", SqlDbType.VarChar);
                        cmd.Parameters["@Tex_Holder"].Value = (row.Cells[23].Value);

                        cmd.Parameters.Add("@Tex_Amount", SqlDbType.VarChar);
                        cmd.Parameters["@Tex_Amount"].Value = (row.Cells[24].Value);

                        cmd.Parameters.Add("@Operation_mood", SqlDbType.VarChar);
                        cmd.Parameters["@Operation_mood"].Value = (row.Cells[25].Value);

                        cmd.Parameters.Add("@Blood_Group", SqlDbType.VarChar);
                        cmd.Parameters["@Blood_Group"].Value = (row.Cells[26].Value);

                        cmd.Parameters.Add("@Pay_Type_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Pay_Type_Name"].Value = (row.Cells[27].Value);

                        cmd.Parameters.Add("@Bank_Gross", SqlDbType.BigInt);
                        cmd.Parameters["@Bank_Gross"].Value = (row.Cells[28].Value);

                        cmd.Parameters.Add("@Cash_Gross", SqlDbType.BigInt);
                        cmd.Parameters["@Cash_Gross"].Value = (row.Cells[29].Value);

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
