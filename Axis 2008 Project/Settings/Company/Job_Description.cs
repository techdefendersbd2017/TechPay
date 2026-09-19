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

namespace TechDefenderSbd_HRM.Settings.Company
{
    public partial class Job_Description : Form
    {
        String Rep1; String Rep2;
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Job_Description()
        {
            InitializeComponent();
        }

        private void Job_Description_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation order By Desigation_name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Desigation_name";
                comboBox1.ValueMember = "Designation_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation order By Desigation_name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Desigation_name";
                comboBox2.ValueMember = "Designation_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation order By Desigation_name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox3.DisplayMember = "Desigation_name";
                comboBox3.ValueMember = "Designation_Code";
                comboBox3.DataSource = ds.Tables[0];
                comboBox3.Enabled = true;
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            {
                // Check if Designation_Code already exists
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM [techdefendersbd].[tb_Job_Description] WHERE Designation_Code = @DesignationCode", con);
                checkCmd.Parameters.AddWithValue("@DesignationCode", comboBox1.SelectedValue ?? DBNull.Value);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("এই Designation Code আগে থেকেই আছে!", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    SqlCommand cmd = new SqlCommand(@"INSERT INTO [techdefendersbd].[tb_Job_Description](enty_Code, Designation_Code, Purpose_the_work, Responsibilities, Report_To1, Report_To2) 
                                        VALUES (@EntyCode, @DesignationCode, @PurposeWork, @Responsibilities, @ReportTo1, @ReportTo2)", con);

                    // Generate a unique entry code (e.g., using GUID)
                    cmd.Parameters.AddWithValue("@EntyCode", Guid.NewGuid().ToString());
                    cmd.Parameters.AddWithValue("@DesignationCode", comboBox1.SelectedValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PurposeWork", textBox1.Text);
                    cmd.Parameters.AddWithValue("@Responsibilities", textBox2.Text);
                    cmd.Parameters.AddWithValue("@ReportTo1", comboBox2.SelectedValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReportTo2", comboBox3.SelectedValue ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Save Successful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con = conn.openConnection();
            {
                SqlCommand cmd = new SqlCommand("Update tb_Job_Description Set Purpose_the_work='" + textBox1.Text + "' ,Responsibilities='" + textBox2.Text + "',Report_To1='" + comboBox2.SelectedValue + "',Report_To2='" + comboBox3.SelectedValue + "' where Designation_Code='" + comboBox1.SelectedValue + "' ", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Update Sucessful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            con.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            {
                try
                {
                    string sql = "Select * from tb_Job_Description where Designation_Code='" + comboBox1.SelectedValue + "'";
                    con = conn.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader != null && reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox1.Text = reader[1].ToString();
                                textBox2.Text = reader[2].ToString();
                                Rep1 = reader[3].ToString();
                                Rep2 = reader[4].ToString();
                            }
                        }
                        else
                        {
                            textBox1.Text = string.Empty;
                            textBox2.Text = string.Empty;
                            Rep1 = string.Empty;
                            Rep2 = string.Empty;
                        }

                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM TB_Designation where Designation_Code='" + Rep1 + "' order By Desigation_name asc";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox2.DisplayMember = "Desigation_name";
                    comboBox2.ValueMember = "Designation_Code";
                    comboBox2.DataSource = ds.Tables[0];
                    comboBox2.Enabled = true;
                    con.Close();
                }
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM TB_Designation where Designation_Code='" + Rep2 + "' order By Desigation_name asc";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox3.DisplayMember = "Desigation_name";
                    comboBox3.ValueMember = "Designation_Code";
                    comboBox3.DataSource = ds.Tables[0];
                    comboBox3.Enabled = true;
                    con.Close();
                }

            }



        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation order By Desigation_name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Desigation_name";
                comboBox2.ValueMember = "Designation_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void comboBox3_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation order By Desigation_name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox3.DisplayMember = "Desigation_name";
                comboBox3.ValueMember = "Designation_Code";
                comboBox3.DataSource = ds.Tables[0];
                comboBox3.Enabled = true;
                con.Close();
            }
        }
    }
}
