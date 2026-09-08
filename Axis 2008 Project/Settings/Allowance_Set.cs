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

namespace TechDefenderSbd_HRM.Settings
{
    public partial class Allowance_Set : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Allowance_Set()
        {
            InitializeComponent();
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
                    cmd.CommandText = "Pro_Designation_Wise_Allowance";
                    cmd.Parameters.AddWithValue("@Designation_Code", comboBox1.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@Designation_Name", comboBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Fast_min", textBox_1st_Min.Text.ToString());
                    cmd.Parameters.AddWithValue("@Fast_Allow", textBox_1st_Amount.Text.ToString());
                    cmd.Parameters.AddWithValue("@secend_min", textBox_2nd_min.Text.ToString());
                    cmd.Parameters.AddWithValue("@Secend_Allow", textBox_2nd_amount.Text.ToString());
                    cmd.Parameters.AddWithValue("@thard_Min", textBox5.Text.ToString());
                    cmd.Parameters.AddWithValue("@Thard_Allow", textBox6.Text.ToString());
                    cmd.Parameters.AddWithValue("@Forthd_Min", textBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Forth_Amount", textBox8.Text.ToString());
                    cmd.Parameters.AddWithValue("@Fast_H_min", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Fast_H_Allow", textBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Secend_H_min", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Secend_H_Allow", textBox3.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Sucessful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            {
                listView.Items.Clear();
                try
                {
                    string sql = "Select * from Designation_Wise_Allowance order By Designation_Name Asc";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[8].ToString());
                                item.SubItems.Add(reader[9].ToString());
                                item.SubItems.Add(reader[10].ToString());
                                item.SubItems.Add(reader[11].ToString());
                                item.SubItems.Add(reader[12].ToString());
                                item.SubItems.Add(reader[13].ToString());
                                item.SubItems.Add(reader[0].ToString());
                                listView.Items.Add(item);
                                listView.FullRowSelect = true;
                            }
                        }
                        else
                        {
                            //MessageBox.Show("HI Jan No Found");
                        }
                    con.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }

        private void Allowance_Set_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                listView.Items.Clear();
                try
                {
                    string sql = "Select * from Designation_Wise_Allowance order By Designation_Name Asc";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[8].ToString());
                                item.SubItems.Add(reader[9].ToString());
                                item.SubItems.Add(reader[10].ToString());
                                item.SubItems.Add(reader[11].ToString());
                                item.SubItems.Add(reader[12].ToString());
                                item.SubItems.Add(reader[13].ToString());
                                item.SubItems.Add(reader[0].ToString());
                                listView.Items.Add(item);
                                listView.FullRowSelect = true;
                            }
                        }
                        else
                        {
                            //MessageBox.Show("HI Jan No Found");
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
            try
            {
                string sql = "Select * from Designation_Wise_Allowance where Designation_Code='" + comboBox1.SelectedValue + "' ";
                con = conn.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {

                        textBox_1st_Min.Text = reader[2].ToString();
                        textBox_1st_Amount.Text = reader[3].ToString();
                        textBox_2nd_min.Text = reader[4].ToString();
                        textBox_2nd_amount.Text = reader[5].ToString();
                        textBox5.Text = reader[6].ToString();
                        textBox6.Text = reader[7].ToString();
                        textBox7.Text = reader[8].ToString();
                        textBox8.Text = reader[9].ToString();
                        textBox2.Text = reader[10].ToString();
                        textBox4.Text = reader[11].ToString();
                        textBox1.Text = reader[12].ToString();
                        textBox3.Text  = reader[13].ToString();                     
                    }
                }
                else
                {
                    textBox_1st_Min.Text=string.Empty;
                    textBox_1st_Amount.Text=string.Empty;
                    textBox_2nd_min.Text=string.Empty;
                    textBox_2nd_amount.Text=string.Empty;
                    textBox5.Text=string.Empty;
                    textBox6.Text=string.Empty;
                    textBox7.Text=string.Empty;
                    textBox8.Text=string.Empty;
                    textBox2.Text=string.Empty;
                    textBox4.Text=string.Empty;
                    textBox1.Text=string.Empty;
                    textBox3.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            { //command textbox data load from List view Start
                if (listView.SelectedItems.Count > 0)
                {
                    ListViewItem item = listView.SelectedItems[0];
                    textBox9.Text = item.SubItems[13].Text;
                }
                else
                {
                    textBox9.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            {
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM TB_Designation where Designation_Code='" + textBox9.Text + "' order By Desigation_name Asc";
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
                try
                {
                    string sql = "Select * from Designation_Wise_Allowance where Designation_Code='" + comboBox1.SelectedValue + "' ";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox_1st_Min.Text = reader[2].ToString();
                            textBox_1st_Amount.Text = reader[3].ToString();
                            textBox_2nd_min.Text = reader[4].ToString();
                            textBox_2nd_amount.Text = reader[5].ToString();
                            textBox5.Text = reader[6].ToString();
                            textBox6.Text = reader[7].ToString();
                            textBox7.Text = reader[8].ToString();
                            textBox8.Text = reader[9].ToString();
                            textBox2.Text = reader[10].ToString();
                            textBox4.Text = reader[11].ToString();
                            textBox1.Text = reader[12].ToString();
                            textBox3.Text = reader[13].ToString();
                        }
                    }
                    else
                    {
                        textBox_1st_Min.Text = string.Empty;
                        textBox_1st_Amount.Text = string.Empty;
                        textBox_2nd_min.Text = string.Empty;
                        textBox_2nd_amount.Text = string.Empty;
                        textBox5.Text = string.Empty;
                        textBox6.Text = string.Empty;
                        textBox7.Text = string.Empty;
                        textBox8.Text = string.Empty;
                        textBox2.Text = string.Empty;
                        textBox4.Text = string.Empty;
                        textBox1.Text = string.Empty;
                        textBox3.Text = string.Empty;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation order By Desigation_name Asc";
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
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
