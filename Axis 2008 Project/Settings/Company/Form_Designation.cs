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
    public partial class Form_Designation : Form
    {
        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Form_Designation()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double dblSpeed;
            double dblSpeed2=0;
            dblSpeed = Convert.ToDouble(textBox2.Text);
            if (comboBox2.Text != "--")
            {
                if (dblSpeed < dblSpeed2)
                {
                    MessageBox.Show("Please Entry Mimimum Wages & Try Again....!", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                else
                {
                    try
                    {
                        con = Bip.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Pro_Designation";
                        cmd.Parameters.AddWithValue("@Designation_Code", textBox_Code.Text.ToString());
                        cmd.Parameters.AddWithValue("@Desigation_name", textBox_Desigation.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation_Bangla", textBox_Bangla_Name.Text.ToString());
                        cmd.Parameters.AddWithValue("@Grade", comboBox2.Text.ToString());
                        cmd.Parameters.AddWithValue("@Attendance_Bonus", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Minimum_Wages", textBox2.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation_Catagory", textBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation_Catagory_Bangla", textBox3.Text.ToString());
                        cmd.Parameters.AddWithValue("@Tafsil_Name", comboBox1.Text.ToString());

                        cmd.Parameters.AddWithValue("@F_Tifin_Min", textBox17.Text.ToString());
                        cmd.Parameters.AddWithValue("@F_Tifin_Amount", textBox18.Text.ToString());
                        cmd.Parameters.AddWithValue("@S_Tifin_min", textBox19.Text.ToString());
                        cmd.Parameters.AddWithValue("@S_Tifin_Amount", textBox20.Text.ToString());
                        cmd.Parameters.AddWithValue("@T_Tifin_Min", textBox13.Text.ToString());
                        cmd.Parameters.AddWithValue("@T_Tifin_Amount", textBox14.Text.ToString());
                        cmd.Parameters.AddWithValue("@Fo_Tifin_min", textBox15.Text.ToString());
                        cmd.Parameters.AddWithValue("@Fo_Tifin_Amount", textBox16.Text.ToString());

                        cmd.Parameters.AddWithValue("@F_Night_min", textBox_1st_Min.Text.ToString());
                        cmd.Parameters.AddWithValue("@F_Night_Allow", textBox_1st_Amount.Text.ToString());
                        cmd.Parameters.AddWithValue("@secend_Night_min", textBox_2nd_min.Text.ToString());
                        cmd.Parameters.AddWithValue("@Secend_Night_Allow", textBox_2nd_amount.Text.ToString());
                        cmd.Parameters.AddWithValue("@thard_Night_Min", textBox5.Text.ToString());
                        cmd.Parameters.AddWithValue("@Thard_Night_Allow", textBox6.Text.ToString());
                        cmd.Parameters.AddWithValue("@Forth_Night_Min", textBox7.Text.ToString());
                        cmd.Parameters.AddWithValue("@Forth__NightAmount", textBox8.Text.ToString());
                        cmd.Parameters.AddWithValue("@Fast_H_min", textBox11.Text.ToString());
                        cmd.Parameters.AddWithValue("@Fast_H_Allow", textBox10.Text.ToString());
                        cmd.Parameters.AddWithValue("@Secend_H_min", textBox9.Text.ToString());
                        cmd.Parameters.AddWithValue("@Secend_H_Allow", textBox12.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation_Category_Name", comboBox3.Text.ToString());
                        cmd.ExecuteNonQuery();
                        con.Close();
                        if (textBox_Code.Text == "")
                        {
                            MessageBox.Show("Your Data Save Successful....!", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Your Data Update Successful....!", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
            else
            {
                try
                {
                    con = Bip.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Designation";
                    cmd.Parameters.AddWithValue("@Designation_Code", textBox_Code.Text.ToString());
                    cmd.Parameters.AddWithValue("@Desigation_name", textBox_Desigation.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation_Bangla", textBox_Bangla_Name.Text.ToString());
                    cmd.Parameters.AddWithValue("@Grade", comboBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Attendance_Bonus", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Minimum_Wages", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation_Catagory", textBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation_Catagory_Bangla", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Tafsil_Name", comboBox1.Text.ToString());

                    cmd.Parameters.AddWithValue("@F_Tifin_Min", textBox17.Text.ToString());
                    cmd.Parameters.AddWithValue("@F_Tifin_Amount", textBox18.Text.ToString());
                    cmd.Parameters.AddWithValue("@S_Tifin_min", textBox19.Text.ToString());
                    cmd.Parameters.AddWithValue("@S_Tifin_Amount", textBox20.Text.ToString());
                    cmd.Parameters.AddWithValue("@T_Tifin_Min", textBox13.Text.ToString());
                    cmd.Parameters.AddWithValue("@T_Tifin_Amount", textBox14.Text.ToString());
                    cmd.Parameters.AddWithValue("@Fo_Tifin_min", textBox15.Text.ToString());
                    cmd.Parameters.AddWithValue("@Fo_Tifin_Amount", textBox16.Text.ToString());

                    cmd.Parameters.AddWithValue("@F_Night_min", textBox_1st_Min.Text.ToString());
                    cmd.Parameters.AddWithValue("@F_Night_Allow", textBox_1st_Amount.Text.ToString());
                    cmd.Parameters.AddWithValue("@secend_Night_min", textBox_2nd_min.Text.ToString());
                    cmd.Parameters.AddWithValue("@Secend_Night_Allow", textBox_2nd_amount.Text.ToString());
                    cmd.Parameters.AddWithValue("@thard_Night_Min", textBox5.Text.ToString());
                    cmd.Parameters.AddWithValue("@Thard_Night_Allow", textBox6.Text.ToString());
                    cmd.Parameters.AddWithValue("@Forth_Night_Min", textBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Forth__NightAmount", textBox8.Text.ToString());
                    cmd.Parameters.AddWithValue("@Fast_H_min", textBox11.Text.ToString());
                    cmd.Parameters.AddWithValue("@Fast_H_Allow", textBox10.Text.ToString());
                    cmd.Parameters.AddWithValue("@Secend_H_min", textBox9.Text.ToString());
                    cmd.Parameters.AddWithValue("@Secend_H_Allow", textBox12.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation_Category_Name", comboBox3.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    if (textBox_Code.Text == "")
                    {
                        MessageBox.Show("Your Data Save Successful....!", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Your Data Update Successful....!", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //=================================================================================
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Designation_Informations where Designation_Code<>1 Order by Desigation_name asc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
                                item.SubItems.Add(reader[7].ToString());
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

        private void Form_Designation_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Designation_Informations where Designation_Code<>1 Order by Desigation_name asc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[5].ToString());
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
                    textBox_Code.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox_Code.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            //================================================================================================================
            {
                try
                {
                    string sql = "Select * from View_Designation_Informations where Designation_Code='" + textBox_Code.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox_Desigation.Text = reader[1].ToString();
                                textBox_Bangla_Name.Text = reader[2].ToString();
                                comboBox1.Text = reader[4].ToString();
                                comboBox2.Text = reader[5].ToString();
                                textBox1.Text = reader[6].ToString();
                                textBox2.Text = reader[7].ToString();
                                textBox4.Text = reader[8].ToString();
                                textBox3.Text = reader[9].ToString();

                                textBox17.Text = reader[10].ToString();
                                textBox18.Text = reader[11].ToString();
                                textBox19.Text = reader[12].ToString();
                                textBox20.Text = reader[13].ToString();
                                textBox13.Text = reader[14].ToString();
                                textBox14.Text = reader[15].ToString();
                                textBox15.Text = reader[16].ToString();
                                textBox16.Text = reader[17].ToString();

                                textBox_1st_Min.Text = reader[18].ToString();
                                textBox_1st_Amount.Text = reader[19].ToString();
                                textBox_2nd_min.Text = reader[20].ToString();
                                textBox_2nd_amount.Text = reader[21].ToString();
                                textBox5.Text = reader[22].ToString();
                                textBox6.Text = reader[23].ToString();
                                textBox7.Text = reader[24].ToString();
                                textBox8.Text = reader[25].ToString();

                                textBox11.Text = reader[26].ToString();
                                textBox10.Text = reader[27].ToString();
                                textBox9.Text = reader[28].ToString();
                                textBox12.Text = reader[29].ToString();
                                comboBox3.Text = reader[30].ToString();
                                textBox21.Text = reader[31].ToString();

                            }
                        }
                        else
                        {
                            textBox_Desigation.Text = string.Empty;
                            textBox_Bangla_Name.Text = string.Empty;
                            comboBox2.Text = string.Empty;
                            textBox1.Text = string.Empty;
                            textBox2.Text = string.Empty;
                            textBox4.Text = string.Empty;
                            textBox3.Text = string.Empty;

                            textBox17.Text = string.Empty;
                            textBox18.Text = string.Empty;
                            textBox19.Text = string.Empty;
                            textBox20.Text = string.Empty;
                            textBox13.Text = string.Empty;
                            textBox14.Text = string.Empty;
                            textBox15.Text = string.Empty;
                            textBox16.Text = string.Empty;

                            textBox_1st_Min.Text = string.Empty;
                            textBox_1st_Amount.Text = string.Empty;
                            textBox_2nd_min.Text = string.Empty;
                            textBox_2nd_amount.Text = string.Empty;
                            textBox5.Text = string.Empty;
                            textBox6.Text = string.Empty;
                            textBox7.Text = string.Empty;
                            textBox8.Text = string.Empty;

                            textBox11.Text = string.Empty;
                            textBox10.Text = string.Empty;
                            textBox9.Text = string.Empty;
                            textBox12.Text = string.Empty;
                            textBox21.Text = string.Empty;
                            comboBox3.Text = string.Empty;                     
                        }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

            }
            
         
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Designation_Tofsil order by Tofsil_Code asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Tofsil_Name";
                comboBox1.ValueMember = "Tofsil_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.Text == "--")
            {
                textBox2.Text = "0"; 
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox_Code.Text = string.Empty;
            textBox_Desigation.Text = string.Empty;
            textBox_Bangla_Name.Text = string.Empty;
            comboBox2.Text = string.Empty;
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox17.Text = string.Empty;
            textBox18.Text = string.Empty;
            textBox19.Text = string.Empty;
            textBox20.Text = string.Empty;
            textBox13.Text = string.Empty;
            textBox14.Text = string.Empty;
            textBox15.Text = string.Empty;
            textBox16.Text = string.Empty;
            textBox_1st_Min.Text = string.Empty;
            textBox_1st_Amount.Text = string.Empty;
            textBox_2nd_min.Text = string.Empty;
            textBox_2nd_amount.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox6.Text = string.Empty;
            textBox7.Text = string.Empty;
            textBox8.Text = string.Empty;
            textBox11.Text = string.Empty;
            textBox10.Text = string.Empty;
            textBox9.Text = string.Empty;
            textBox12.Text = string.Empty;     
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


            //{
            //    con = Bip.openConnection();
            //    string Cmd = "SELECT * FROM TB_Designation_Tofsil_Grade where Grafe_Code='" + comboBox1.SelectedValue + "' order by Grade_Name asc";
            //    SqlCommand cmd = new SqlCommand(Cmd, con);
            //    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
            //    DataSet ds = new DataSet();
            //    da.Fill(ds);
            //    cmd.ExecuteNonQuery();
            //    con.Close();
            //    comboBox2.DisplayMember = "Grade_Name";
            //    comboBox2.ValueMember = "Grafe_Code";
            //    comboBox2.DataSource = ds.Tables[0];
            //    comboBox2.Enabled = true;
            //    con.Close();
            //}
            if (comboBox1.Text == "--")
            {
                textBox2.Enabled = false;
            }
            else
            {
                textBox2.Enabled = true;
            }

        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Designation_Tofsil_Grade where Grafe_Code='" + comboBox1.SelectedValue + "' order by Grade_Name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Grade_Name";
                comboBox2.ValueMember = "Grafe_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void comboBox3_Click(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM Designation_Catagory";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox3.DisplayMember = "Designation_Catagory_Name";
                comboBox3.ValueMember = "Designation_Catagory_ID";
                comboBox3.DataSource = ds.Tables[0];
                comboBox3.Enabled = true;
                con.Close();
            }
        }


    }
}
