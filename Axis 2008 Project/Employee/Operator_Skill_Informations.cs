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

namespace TechDefenderSbd_HRM.Employee
{
    public partial class Operator_Skill_Informations : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Operator_Skill_Informations()
        {
            InitializeComponent();
        }

        private void Operator_Skill_Informations_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Skill_Type";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Skill_Type_Name";
                comboBox1.ValueMember = "Skill_Type_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
            //========================[TB_Department]
            con = conn.openConnection();
            {
                cmd = new SqlCommand("Select Department_Name from TB_Department order By Department_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox7.AutoCompleteMode = AutoCompleteMode.Suggest;
                textBox7.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox7.AutoCompleteCustomSource = Auto_search;
            }
            con.Close();
            //========================[TB_Department]
            con = conn.openConnection();
            {
                cmd = new SqlCommand("Select Desigation_name from TB_Designation order By Desigation_name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox4.AutoCompleteMode = AutoCompleteMode.Suggest;
                textBox4.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox4.AutoCompleteCustomSource = Auto_search;
            }
            con.Close();
            //========================[TB_Section]
            con = conn.openConnection();
            {
                cmd = new SqlCommand("Select Section_Name from TB_Section order By Section_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox5.AutoCompleteMode = AutoCompleteMode.Suggest;
                textBox5.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox5.AutoCompleteCustomSource = Auto_search;
            }
            con.Close();
            //========================[TB_Section]
            con = conn.openConnection();
            {
                cmd = new SqlCommand("Select Line_Name from TB_Line order By Line_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox8.AutoCompleteMode = AutoCompleteMode.Suggest;
                textBox8.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox8.AutoCompleteCustomSource = Auto_search;
            }
            con.Close();
            ////=======================Sewing_Machine_Information
            //{
            //    DataTable dt = null;
            //    dt = new DataTable();
            //    con = conn.openConnection();
            //    string query = "SELECT Machine_ID,Machine_Name FROM Sewing_Machine_Information Order By Machine_Name asc";
            //    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //    adpt.Fill(dt);
            //    con.Close();
            //    dataGridView7.DataSource = dt;
            //}
            //=======================Sewing_Machine_Process
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT * FROM Sewing_Machine_Process Order By Process_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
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
                            cmd.CommandText = "Pro_Skill_Employee_Information";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@Skill_No", SqlDbType.BigInt);
                            cmd.Parameters["@Skill_No"].Value = textBox1.Text;

                            cmd.Parameters.Add("@Joining_Date", SqlDbType.DateTime);
                            cmd.Parameters["@Joining_Date"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@Name", SqlDbType.VarChar);
                            cmd.Parameters["@Name"].Value = textBox2.Text;

                            cmd.Parameters.Add("@Bangla_Name", SqlDbType.VarChar);
                            cmd.Parameters["@Bangla_Name"].Value = textBox3.Text;

                            cmd.Parameters.Add("@Designation", SqlDbType.VarChar);
                            cmd.Parameters["@Designation"].Value = textBox4.Text;

                            cmd.Parameters.Add("@Department", SqlDbType.VarChar);
                            cmd.Parameters["@Department"].Value = textBox7.Text;

                            cmd.Parameters.Add("@Section", SqlDbType.VarChar);
                            cmd.Parameters["@Section"].Value = textBox5.Text;

                            cmd.Parameters.Add("@Line", SqlDbType.VarChar);
                            cmd.Parameters["@Line"].Value = textBox8.Text;

                            cmd.Parameters.Add("@Process_ID", SqlDbType.BigInt);
                            cmd.Parameters["@Process_ID"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@Style", SqlDbType.VarChar);
                            cmd.Parameters["@Style"].Value = row.Cells[3].Value;

                            cmd.Parameters.Add("@Stander_SMV", SqlDbType.Float);
                            cmd.Parameters["@Stander_SMV"].Value = row.Cells[4].Value;

                            cmd.Parameters.Add("@C1", SqlDbType.Float);
                            cmd.Parameters["@C1"].Value = Convert.ToInt32(row.Cells[6].Value);

                            cmd.Parameters.Add("@C2", SqlDbType.Float);
                            cmd.Parameters["@C2"].Value = Convert.ToInt32(row.Cells[7].Value);

                            cmd.Parameters.Add("@C3", SqlDbType.Float);
                            cmd.Parameters["@C3"].Value = Convert.ToInt32(row.Cells[8].Value);

                            cmd.Parameters.Add("@C4", SqlDbType.Float);
                            cmd.Parameters["@C4"].Value = Convert.ToInt32(row.Cells[9].Value);

                            cmd.Parameters.Add("@C5", SqlDbType.Float);
                            cmd.Parameters["@C5"].Value = Convert.ToInt32(row.Cells[10].Value);

                            cmd.Parameters.Add("@C6", SqlDbType.Float);
                            cmd.Parameters["@C6"].Value = Convert.ToInt32(row.Cells[11].Value);

                            cmd.Parameters.Add("@C7", SqlDbType.Float);
                            cmd.Parameters["@C7"].Value = Convert.ToInt32(row.Cells[12].Value);

                            cmd.Parameters.Add("@C8", SqlDbType.Float);
                            cmd.Parameters["@C8"].Value = Convert.ToInt32(row.Cells[13].Value);

                            cmd.Parameters.Add("@C9", SqlDbType.Float);
                            cmd.Parameters["@C9"].Value = Convert.ToInt32(row.Cells[14].Value);

                            cmd.Parameters.Add("@C10", SqlDbType.Float);
                            cmd.Parameters["@C10"].Value = Convert.ToInt32(row.Cells[15].Value);

                            cmd.Parameters.Add("@Skill_type", SqlDbType.BigInt);
                            cmd.Parameters["@Skill_type"].Value = comboBox1.SelectedValue;

                            cmd.Parameters.Add("@Allowance_Time", SqlDbType.BigInt);
                            cmd.Parameters["@Allowance_Time"].Value = textBox6.Text;

                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("This is Open");
                    }
                    else
                    {
                        MessageBox.Show("This is Close");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "New Skills")
            {
                textBox1.ReadOnly = false;
                textBox2.ReadOnly = false;
                textBox3.ReadOnly = false;
                textBox4.ReadOnly = false;
                textBox5.ReadOnly = false;
                textBox7.ReadOnly = false;
                textBox8.ReadOnly = false;
                textBox9.ReadOnly = true;
                textBox1.Text = string.Empty;
                textBox2.Text = string.Empty;
                textBox3.Text = string.Empty;
                textBox4.Text = string.Empty;
                textBox5.Text = string.Empty;
                textBox6.Text = string.Empty;
                textBox7.Text = string.Empty;
                textBox8.Text = string.Empty;
                textBox9.Text = string.Empty;
                dateTimePicker1.Text = string.Empty;
            }
            else
            {
                textBox1.ReadOnly = true;
                textBox2.ReadOnly = true;
                textBox3.ReadOnly = true;
                textBox4.ReadOnly = true;
                textBox5.ReadOnly = true;
                textBox7.ReadOnly = true;
                textBox8.ReadOnly = true;
                textBox9.ReadOnly = false;
                textBox1.Text = string.Empty;
                textBox2.Text = string.Empty;
                textBox3.Text = string.Empty;
                textBox4.Text = string.Empty;
                textBox5.Text = string.Empty;
                textBox6.Text = string.Empty;
                textBox7.Text = string.Empty;
                textBox8.Text = string.Empty;
                textBox9.Text = string.Empty;
                dateTimePicker1.Text = string.Empty;
            }
            try
            {
                string sql = "Select Max(Skill_No) from Skill_Employee_Information ";
                con = conn.openConnection();
                {
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader != null && reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox10.Text = reader[0].ToString();
                        }
                    }
                    else
                    {
                        textBox10.Text = string.Empty;                        
                    }

                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            if (!string.IsNullOrEmpty(textBox10.Text))
            {
                int res = 0;
                int b = 1;
                try
                {
                    res = ((Convert.ToInt32(textBox10.Text) + b));
                    textBox1.Text = res.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void textBox9_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (comboBox1.Text == "Re-Skills")
                {
                    try
                    {
                        string sql = "Select * from Employee_View_By_Code where ID_no='" + textBox9.Text + "'";
                        con = conn.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader != null && reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox2.Text = reader[3].ToString();
                                    textBox3.Text = reader[4].ToString();
                                    dateTimePicker1.Text = reader[5].ToString();
                                    textBox7.Text = reader[11].ToString();
                                    textBox5.Text = reader[12].ToString();
                                    textBox8.Text = reader[13].ToString();
                                    textBox4.Text = reader[14].ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("This ID- '" + textBox9.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                textBox2.Text = string.Empty;
                                textBox3.Text = string.Empty;
                                dateTimePicker1.Text = string.Empty;
                                textBox7.Text = "Select";
                                textBox4.Text = "Select";
                                textBox8.Text = "Select";
                                textBox5.Text = "Select";
                            }

                        }

                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                comboBox1.Enabled = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.ReadOnly = true;
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;
            textBox4.ReadOnly = true;
            textBox5.ReadOnly = true;
            textBox7.ReadOnly = true;
            textBox8.ReadOnly = true;
            textBox9.ReadOnly = true;
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox6.Text = string.Empty;
            textBox7.Text = string.Empty;
            textBox8.Text = string.Empty;
            textBox9.Text = string.Empty;
            dateTimePicker1.Text = string.Empty;
            comboBox1.Enabled = true;
        }


    }
}
