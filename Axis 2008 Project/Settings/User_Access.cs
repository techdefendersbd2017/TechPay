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
    public partial class User_Access : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public User_Access()
        {
            InitializeComponent();
        }

        private void User_Access_Load(object sender, EventArgs e)
        {            
            //====================================================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM B_User";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox3.DisplayMember = "Name";
                comboBox3.ValueMember = "user_id";
                comboBox3.DataSource = ds.Tables[0];
                comboBox3.Enabled = true;
                con.Close();
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + comboBox3.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[3].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                listView2.Items.Add(item);
                                listView2.FullRowSelect = true;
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
            //==================Load Sub Menu=======================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + comboBox3.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[3].ToString());
                                item.SubItems.Add(reader[3].ToString());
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
            //==============Report Load=====================
            {
                listView2.Items.Clear();
                try
                {
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + comboBox3.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[3].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                listView2.Items.Add(item);
                                listView2.FullRowSelect = true;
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

        private void button1_Click(object sender, EventArgs e)
        {
            

            {
                try
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_User_Access_Items";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@Access_Option_ID", SqlDbType.BigInt);
                            cmd.Parameters["@Access_Option_ID"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = comboBox3.SelectedValue;
                            cmd.Parameters.Add("@Menu_ID", SqlDbType.BigInt);
                            cmd.Parameters["@Menu_ID"].Value = comboBox1.SelectedValue;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Save Sucessful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Fome_Code,Fome_name FROM User_Access_Options where user_id='" + comboBox3.SelectedValue + "' and Menu_code='" + comboBox1.SelectedValue + "' Order By Fome_Code asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }

            
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            {
                //Connection_HR Con = new Connection_HR();
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + comboBox1.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[3].ToString());
                                item.SubItems.Add(reader[3].ToString());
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

            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Fome_Code,Fome_name FROM Soft_Menu_Items where Menu_code='" + comboBox1.SelectedValue + "' Order By Fome_Code asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }

            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Fome_Code,Fome_name FROM User_Access_Options where user_id='" + comboBox3.SelectedValue + "' and Menu_code='" + comboBox1.SelectedValue + "' Order By Fome_Code asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }

            //{
            //    listView1.Items.Clear();
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + comboBox3.SelectedValue + "' and Menu_code='" + comboBox1.SelectedValue + "'";
            //        con = conn.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        while (reader.Read())
            //            if (reader.HasRows)
            //            {
            //                {
            //                    ListViewItem item = new ListViewItem(reader[3].ToString());
            //                    item.SubItems.Add(reader[3].ToString());
            //                    listView1.Items.Add(item);
            //                    listView1.FullRowSelect = true;
            //                }
            //            }
            //            else
            //            {
            //                MessageBox.Show("HI Jan No Found");
            //            }
            //        con.Close();

            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_User_Access_Soft_Menu";
                    cmd.Parameters.AddWithValue("@User_ID", comboBox3.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@mnu_code", comboBox4.SelectedValue.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Sucessful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //========================================================================================
            {
                listView2.Items.Clear();
                try
                {
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + comboBox3.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[3].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                listView2.Items.Add(item);
                                listView2.FullRowSelect = true;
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

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + comboBox3.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[3].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                listView2.Items.Add(item);
                                listView2.FullRowSelect = true;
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
            //==================Load Sub Menu=======================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + comboBox3.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[3].ToString());
                                item.SubItems.Add(reader[3].ToString());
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
            //==============Report Load=====================
            {
                listView2.Items.Clear();
                try
                {
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + comboBox3.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[3].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                listView2.Items.Add(item);
                                listView2.FullRowSelect = true;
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

        private void comboBox1_Click_1(object sender, EventArgs e)
        {
            //====================================================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM User_Access_Soft_Menus where user_id='" + comboBox3.SelectedValue + "' order by Mnu_Name Asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Mnu_Name";
                comboBox1.ValueMember = "Mnu_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            //==========================================================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Soft_Menu_Items where Menu_code='" + comboBox1.SelectedValue + "'order by Fome_Code Asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Fome_name";
                comboBox2.ValueMember = "Fome_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void comboBox7_Click(object sender, EventArgs e)
        {
           
        }

        private void comboBox9_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM User_Access_Options where Menu_code='" + comboBox10.SelectedValue + "' and user_id='" + comboBox3.SelectedValue + "' order by Fome_name Asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox9.DisplayMember = "Fome_name";
                comboBox9.ValueMember = "Fome_Code";
                comboBox9.DataSource = ds.Tables[0];
                comboBox9.Enabled = true;
                con.Close();
            }


            
        }

        private void comboBox8_Click(object sender, EventArgs e)
        {
            //====================================================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Soft_Reports where Menu='" + comboBox9.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox8.DisplayMember = "Report_Name";
                comboBox8.ValueMember = "Report_Code";
                comboBox8.DataSource = ds.Tables[0];
                comboBox8.Enabled = true;
                con.Close();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    foreach (DataGridViewRow row in dataGridView3.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_User_Access_Reports";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@report_Code", SqlDbType.BigInt);
                            cmd.Parameters["@report_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = comboBox3.SelectedValue;
                            cmd.Parameters.Add("@mnu_code", SqlDbType.BigInt);
                            cmd.Parameters["@mnu_code"].Value = comboBox9.SelectedValue;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Save Sucessful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            //========================================================================================================

            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Report_Code,Report_Name FROM View_User_Access_Reports where [Menu]='" + comboBox9.SelectedValue + "' and User_ID='" + comboBox3.SelectedValue + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView4.DataSource = dt;
            }
            
        }

        private void comboBox9_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Report_Code,Report_Name FROM Soft_Reports where Menu='" + comboBox9.SelectedValue + "' Order By Report_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView3.DataSource = dt;
            }
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Report_Code,Report_Name FROM View_User_Access_Reports where [Menu]='" + comboBox9.SelectedValue + "' and User_ID='" + comboBox3.SelectedValue + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView4.DataSource = dt;
            }
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    foreach (DataGridViewRow row in dataGridView4.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_User_Access_Reports_Remove";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@report_Code", SqlDbType.BigInt);
                            cmd.Parameters["@report_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = comboBox3.SelectedValue;
                            cmd.Parameters.Add("@mnu_code", SqlDbType.BigInt);
                            cmd.Parameters["@mnu_code"].Value = comboBox9.SelectedValue;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Save Sucessful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            //========================================================================================================

            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Report_Code,Report_Name FROM View_User_Access_Reports where [Menu]='" + comboBox9.SelectedValue + "' and User_ID='" + comboBox3.SelectedValue + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView4.DataSource = dt;
            }
        }

        private void comboBox4_Click(object sender, EventArgs e)
        {
            //====================================================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Soft_Menu order By Mnu_Name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox4.DisplayMember = "Mnu_Name";
                comboBox4.ValueMember = "Mnu_Code";
                comboBox4.DataSource = ds.Tables[0];
                comboBox4.Enabled = true;
                con.Close();
            }
        }

        private void comboBox7_Click_1(object sender, EventArgs e)
        {
            //====================================================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM User_Access_Soft_Menus where user_id='" + comboBox3.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox7.DisplayMember = "Mnu_Name";
                comboBox7.ValueMember = "Mnu_Code";
                comboBox7.DataSource = ds.Tables[0];
                comboBox7.Enabled = true;
                con.Close();
            }
        }

        private void comboBox5_Click(object sender, EventArgs e)
        {
            //==========================================================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Soft_Menu_Items where Menu_code='" + comboBox7.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox5.DisplayMember = "Fome_name";
                comboBox5.ValueMember = "Fome_Code";
                comboBox5.DataSource = ds.Tables[0];
                comboBox5.Enabled = true;
                con.Close();
            }
        }

        private void comboBox6_Click(object sender, EventArgs e)
        {
            //==========================================================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM View_Operation where Fome_Code='" + comboBox5.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox6.DisplayMember = "Operation_name";
                comboBox6.ValueMember = "Operation_Code";
                comboBox6.DataSource = ds.Tables[0];
                comboBox6.Enabled = true;
                con.Close();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_User_Access_Opperation";
                    cmd.Parameters.AddWithValue("@User_ID", comboBox3.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@From_Code", comboBox5.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@Operation_Code", comboBox6.SelectedValue.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Sucessful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //========================================================================================================
            {
                //Connection_HR Con = new Connection_HR();
                listView3.Items.Clear();
                try
                {
                    string sql = "Select * from View_User_wise_Operation where Fome_Code='" + comboBox5.SelectedValue + "' and User_ID='" + comboBox3.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[5].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                listView3.Items.Add(item);
                                listView3.FullRowSelect = true;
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

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            //========================================================================================================
            {
                //Connection_HR Con = new Connection_HR();
                listView3.Items.Clear();
                try
                {
                    string sql = "Select * from View_User_wise_Operation where Fome_Code='" + comboBox5.SelectedValue + "' and User_ID='" + comboBox3.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[5].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                listView3.Items.Add(item);
                                listView3.FullRowSelect = true;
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

        private void button4_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_User_Access_Soft_Menu_Remove";
                    cmd.Parameters.AddWithValue("@User_ID", comboBox3.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@mnu_code", comboBox4.SelectedValue.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Sucessful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //========================================================================================
            {
                listView2.Items.Clear();
                try
                {
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + comboBox3.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[3].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                listView2.Items.Add(item);
                                listView2.FullRowSelect = true;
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

        private void button2_Click(object sender, EventArgs e)
        {
            
            {
                try
                {
                    foreach (DataGridViewRow row in dataGridView2.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_User_Access_Items_Remove";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@Access_Option_ID", SqlDbType.BigInt);
                            cmd.Parameters["@Access_Option_ID"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = comboBox3.SelectedValue;
                            cmd.Parameters.Add("@Menu_ID", SqlDbType.BigInt);
                            cmd.Parameters["@Menu_ID"].Value = comboBox1.SelectedValue;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Save Sucessful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Fome_Code,Fome_name FROM User_Access_Options where user_id='" + comboBox3.SelectedValue + "' and Menu_code='" + comboBox1.SelectedValue + "' Order By Fome_Code asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_User_Access_Opperation_Remove";
                    cmd.Parameters.AddWithValue("@User_ID", comboBox3.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@From_Code", comboBox5.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@Operation_Code", comboBox6.SelectedValue.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Sucessful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //========================================================================================================
            {
                //Connection_HR Con = new Connection_HR();
                listView3.Items.Clear();
                try
                {
                    string sql = "Select * from View_User_wise_Operation where Fome_Code='" + comboBox5.SelectedValue + "' and User_ID='" + comboBox3.SelectedValue + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[5].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                listView3.Items.Add(item);
                                listView3.FullRowSelect = true;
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

        private void comboBox10_Click(object sender, EventArgs e)
        {
            //====================================================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM User_Access_Soft_Menus where user_id='" + comboBox3.SelectedValue + "' and Mnu_Code=7 order by Mnu_Name Asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox10.DisplayMember = "Mnu_Name";
                comboBox10.ValueMember = "Mnu_Code";
                comboBox10.DataSource = ds.Tables[0];
                comboBox10.Enabled = true;
                con.Close();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[dataGridViewCheckBoxColumn1.Name].Value = true;
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[dataGridViewCheckBoxColumn1.Name].Value = false;
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                row.Cells[Column4.Name].Value = true;
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                row.Cells[Column4.Name].Value = false;
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView4.Rows)
            {
                row.Cells[dataGridViewCheckBoxColumn2.Name].Value = true;
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView4.Rows)
            {
                row.Cells[dataGridViewCheckBoxColumn2.Name].Value = false;
            }
        }

    }
}
