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
    public partial class Training_Information_Update : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Training_Information_Update()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text!="")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox1.Text + ")  Order By ID_no asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            else
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation FROM View_Emp where Resign_Status='Active' Order By ID_no asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "SELECT * FROM View_Training_Informations where ID_no in(" + textBox1.Text + ")";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add("From: " + DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy") + " To: " + DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[6].ToString());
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

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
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
                            cmd.CommandText = "Pro_Employee_Wise_Training_Informations_Multi";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@Training_ID", SqlDbType.BigInt);
                            cmd.Parameters["@Training_ID"].Value = comboBox1.SelectedValue;

                            cmd.Parameters.Add("@Subject_ID", SqlDbType.BigInt);
                            cmd.Parameters["@Subject_ID"].Value = comboBox2.SelectedValue;

                            cmd.Parameters.Add("@From_Date", SqlDbType.DateTime);
                            cmd.Parameters["@From_Date"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@Till_Date", SqlDbType.DateTime);
                            cmd.Parameters["@Till_Date"].Value = dateTimePicker2.Text;

                            cmd.Parameters.Add("@Duration_Days", SqlDbType.BigInt);
                            cmd.Parameters["@Duration_Days"].Value = textBox17.Text;

                            cmd.Parameters.Add("@Trainer_Name", SqlDbType.VarChar);
                            cmd.Parameters["@Trainer_Name"].Value = textBox18.Text;

                            cmd.Parameters.Add("@Organization", SqlDbType.VarChar);
                            cmd.Parameters["@Organization"].Value = textBox19.Text;

                            cmd.Parameters.Add("@Organization_Address", SqlDbType.VarChar);
                            cmd.Parameters["@Organization_Address"].Value = textBox20.Text;

                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if(exex>0)
                    {
                        MessageBox.Show("Successfully Data Storage......", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Data Storage Fail.....", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "SELECT * FROM View_Training_Informations where Training_Head_Name='" + comboBox1.Text + "' and Subject_Name='" + comboBox2.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add("From: "+DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy")+" To: "+DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[6].ToString());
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

        private void Training_Information_Update_Load(object sender, EventArgs e)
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
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "Select * from View_Training_Subject_Information where Training_ID='" + comboBox1.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Subject_Name";
                comboBox2.ValueMember = "Subject_ID";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "SELECT * FROM View_Training_Informations where Training_Head_Name='" + comboBox1.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add("From: " + DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy") + " To: " + DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[6].ToString());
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

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "SELECT * FROM View_Training_Informations where Training_Head_Name='" + comboBox1.Text + "' and Subject_Name='" + comboBox2.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add("From: " + DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy") + " To: " + DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[6].ToString());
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
