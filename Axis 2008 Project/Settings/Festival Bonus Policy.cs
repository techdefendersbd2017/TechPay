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

namespace TechDefenderSbd_HRM
{
    public partial class Festival_Bonus_Policy : Form
    {

        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Festival_Bonus_Policy()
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
                    cmd.CommandText = "Pro_Festival_Bonus_Policy";
                    cmd.Parameters.AddWithValue("@Policy_Code", textBox5.Text.ToString());
                    cmd.Parameters.AddWithValue("@Policy_Name", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Category", comboBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Acceptable_Period", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Acceptable_Period_Type", comboBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Payment_From", comboBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Payment_Methord", comboBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Payment_Value", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Policy_Discription", textBox4.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Sucessfull?", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Festival_Bonus_Policy";//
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
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[8].ToString());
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

        private void Festival_Bonus_Policy_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Catagory";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();

                comboBox1.DisplayMember = "Catagory_Name";
                comboBox1.ValueMember = "Catagory_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }

            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Festival_Bonus_Policy";//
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
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[8].ToString());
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
                    textBox5.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox5.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            {
                try
                {
                    string sql = "Select * from Festival_Bonus_Policy where Policy_Code='" + textBox5.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox5.Text = reader[0].ToString();
                                textBox1.Text = reader[1].ToString();
                                comboBox1.Text = reader[2].ToString();
                                textBox2.Text = reader[3].ToString();
                                comboBox2.Text = reader[4].ToString();
                                comboBox3.Text = reader[5].ToString();
                                comboBox4.Text = reader[6].ToString();
                                textBox3.Text = reader[7].ToString();
                                textBox4.Text = reader[8].ToString();
                            }
                        }
                        else
                        {
                            textBox5.Text = string.Empty;
                            textBox1.Text = string.Empty;
                            comboBox1.Text = string.Empty;
                            textBox2.Text = string.Empty;
                            comboBox2.Text = string.Empty;
                            comboBox3.Text = string.Empty;
                            comboBox4.Text = string.Empty;
                            textBox3.Text = string.Empty;
                            textBox4.Text = string.Empty;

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
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Festival_Bonus_Policy_Delete";
                    cmd.Parameters.AddWithValue("@Policy_Code", textBox5.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Delete Sucessfull?", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Festival_Bonus_Policy";//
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
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[7].ToString());
                                item.SubItems.Add(reader[8].ToString());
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
