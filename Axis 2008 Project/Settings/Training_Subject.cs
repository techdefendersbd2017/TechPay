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
    public partial class Training_Subject : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Training_Subject()
        {
            InitializeComponent();
        }

        private void Training_Subject_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                con = conn.openConnection();
                string Cmd = "Select * from Training_Head_Informations";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Training_Head_Name";
                comboBox1.ValueMember = "Training_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Training_Subject_Information where Training_ID='" + comboBox1.SelectedValue + "' and Subject_ID<>1";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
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

        private void comboBox1_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "Select * from Training_Head_Informations Order By Training_Head_Name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Training_Head_Name";
                comboBox1.ValueMember = "Training_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Training_Subject_Information where Training_ID='" + comboBox1.SelectedValue + "' and Subject_ID<>1";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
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

        private void button6_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Training_Subject_Information";
                    cmd.Parameters.AddWithValue("@Subject_ID", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Subject_Name", textBox18.Text.ToString());
                    cmd.Parameters.AddWithValue("@Training_ID", comboBox1.SelectedValue.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    if (textBox1.Text == "")
                    {
                        MessageBox.Show("Save Sucessful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Update Sucessful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }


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
                    string sql = "Select * from View_Training_Subject_Information";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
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
                    textBox1.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox1.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            //================================================================================================================
            {
                try
                {
                    string sql = "Select * from View_Training_Subject_Information where Subject_ID='" + textBox1.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox18.Text = reader[1].ToString();
                            }
                        }
                        else
                        {
                            //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            textBox18.Text = string.Empty;
                        }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

            }
            {
                con = conn.openConnection();
                string Cmd = "Select * from View_Training_Subject_Information where Subject_ID='" + textBox1.Text + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Training_Head_Name";
                comboBox1.ValueMember = "Training_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "Select * from Training_Head_Informations where Training_ID=1 Order By Training_Head_Name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Training_Head_Name";
                comboBox1.ValueMember = "Training_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
            textBox1.Text = string.Empty;
            textBox18.Text = string.Empty;
        }
    }
}
