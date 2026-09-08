using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TechDefenderSbd_HRM.Connection;
using System.Data.SqlClient;

namespace TechDefenderSbd_HRM.Settings
{
    public partial class Advance_Salary_Policy : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Advance_Salary_Policy()
        {
            InitializeComponent();
        }

        private void Advance_Salary_Policy_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Advance_Salary_policy Order By Policy_Month Desc";//
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                listView1.Items.Add(item);
                                listView1.FullRowSelect = true;
                            }
                        }
                        else
                        {
                            MessageBox.Show("HI Jan No Found");
                        }
                    con.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            } 
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Formula" || comboBox1.Text == "Select")
            {
                textBox4.ReadOnly = true;
                textBox4.Text = "0";
            }
            else
            {
                textBox4.ReadOnly = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                {
                    try
                    {
                        con = conn.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Pro_Advance_Policy_Add";
                        cmd.Parameters.AddWithValue("@Policy_ID", textBox2.Text.ToString());
                        cmd.Parameters.AddWithValue("@Policy_Name", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory_Code", comboBox10.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@Policy_Type", comboBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Policy_Value", textBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Payment_Type", comboBox5.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@Absent_Deduction", comboBox2.Text.ToString());
                        cmd.Parameters.AddWithValue("@Payment_From", comboBox3.Text.ToString());
                        cmd.Parameters.AddWithValue("@OT_Pay", comboBox7.Text.ToString());
                        cmd.Parameters.AddWithValue("@Night_Tifin_Holiday", comboBox8.Text.ToString());
                        cmd.Parameters.AddWithValue("@Attendance_Bonus", comboBox9.Text.ToString());
                        cmd.Parameters.AddWithValue("@Rounding", comboBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Type", comboBox6.Text.ToString());
                        cmd.Parameters.AddWithValue("@Sheet_Heder", textBox3.Text.ToString());
                        cmd.Parameters.AddWithValue("@Policy_Month", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_from", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Till", dateTimePicker3.Text.ToString());
                        cmd.ExecuteNonQuery();
                        con.Close();
                        MessageBox.Show("Save Sucessfull?", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
            else
            {
                MessageBox.Show("Not Possible To Add. Already exists this data in the database.", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Advance_Salary_policy Order By Policy_Month Desc";//
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                listView1.Items.Add(item);
                                listView1.FullRowSelect = true;
                            }
                        }
                        else
                        {
                            MessageBox.Show("HI Jan No Found");
                        }
                    con.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            } 
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            { //command textbox data load from List view Start
                if (listView1.SelectedItems.Count > 0)
                {
                    ListViewItem item = listView1.SelectedItems[0];
                    textBox2.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox2.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            {
                try
                {
                    string sql = "Select * from Advance_Salary_Policy where Policy_ID='" + textBox2.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                //textBox5.Text = reader[0].ToString();
                                textBox1.Text = reader[1].ToString();
                                label14.Text = reader[2].ToString();
                                comboBox1.Text = reader[3].ToString();
                                textBox4.Text = reader[4].ToString();
                                label16.Text = reader[5].ToString();
                                comboBox2.Text = reader[6].ToString();
                                comboBox3.Text = reader[7].ToString();
                                comboBox7.Text = reader[8].ToString();
                                comboBox8.Text = reader[9].ToString();
                                comboBox9.Text = reader[10].ToString();
                                comboBox4.Text = reader[11].ToString();
                                comboBox6.Text = reader[12].ToString();
                                textBox3.Text = reader[13].ToString();
                                dateTimePicker1.Text = reader[14].ToString();
                                dateTimePicker2.Text = reader[15].ToString();
                                dateTimePicker3.Text = reader[16].ToString();
                            }
                        }
                        else
                        {
                            //textBox5.Text = string.Empty;
                            textBox1.Text = string.Empty;
                            comboBox1.Text = string.Empty;
                            textBox2.Text = string.Empty;
                            comboBox2.Text = string.Empty;
                            comboBox3.Text = string.Empty;
                            comboBox4.Text = string.Empty;
                            textBox3.Text = string.Empty;
                            textBox4.Text = string.Empty;
                            dateTimePicker1.Text = string.Empty;
                            dateTimePicker2.Text = string.Empty;
                            dateTimePicker3.Text = string.Empty;

                        }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM TB_Catagory where Catagory_Code='" + label14.Text + "'";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    comboBox10.DisplayMember = "Catagory_Name";
                    comboBox10.ValueMember = "Catagory_Code";
                    comboBox10.DataSource = ds.Tables[0];
                    comboBox10.Enabled = true;
                    con.Close();
                }
                //===========================================================
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM Deduction_Catagory where Deduct_Code='" + label16 .Text+ "'";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    comboBox5.DisplayMember = "Deduct_Name";
                    comboBox5.ValueMember = "Deduct_Code";
                    comboBox5.DataSource = ds.Tables[0];
                    comboBox5.Enabled = true;
                    con.Close();
                }
            }
        }

        private void comboBox10_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Catagory";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();

                comboBox10.DisplayMember = "Catagory_Name";
                comboBox10.ValueMember = "Catagory_Code";
                comboBox10.DataSource = ds.Tables[0];
                comboBox10.Enabled = true;
                con.Close();
            }
        }

        private void comboBox5_Click(object sender, EventArgs e)
        {
            //===========================================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Deduction_Catagory where Deduct_Code in(2,3,4,5)";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();

                comboBox5.DisplayMember = "Deduct_Name";
                comboBox5.ValueMember = "Deduct_Code";
                comboBox5.DataSource = ds.Tables[0];
                comboBox5.Enabled = true;
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox2.Text != "")
            {
                {
                    try
                    {
                        con = conn.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Pro_Advance_Policy_Update";
                        cmd.Parameters.AddWithValue("@Policy_ID", textBox2.Text.ToString());
                        cmd.Parameters.AddWithValue("@Policy_Name", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory_Code", comboBox10.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@Policy_Type", comboBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Policy_Value", textBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Payment_Type", comboBox5.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@Absent_Deduction", comboBox2.Text.ToString());
                        cmd.Parameters.AddWithValue("@Payment_From", comboBox3.Text.ToString());
                        cmd.Parameters.AddWithValue("@OT_Pay", comboBox7.Text.ToString());
                        cmd.Parameters.AddWithValue("@Night_Tifin_Holiday", comboBox8.Text.ToString());
                        cmd.Parameters.AddWithValue("@Attendance_Bonus", comboBox9.Text.ToString());
                        cmd.Parameters.AddWithValue("@Rounding", comboBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Type", comboBox6.Text.ToString());
                        cmd.Parameters.AddWithValue("@Sheet_Heder", textBox3.Text.ToString());
                        cmd.Parameters.AddWithValue("@Policy_Month", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_from", dateTimePicker2.Text.ToString());
                        cmd.Parameters.AddWithValue("@Pay_Till", dateTimePicker3.Text.ToString());
                        cmd.ExecuteNonQuery();
                        con.Close();
                        MessageBox.Show("Save Sucessfull?", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
            else
            { 
                MessageBox.Show("Not Possible To Update. This Data Not Exists In The Database.", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Advance_Salary_policy Order By Policy_Month Desc";//
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                listView1.Items.Add(item);
                                listView1.FullRowSelect = true;
                            }
                        }
                        else
                        {
                            MessageBox.Show("HI Jan No Found");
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
}
