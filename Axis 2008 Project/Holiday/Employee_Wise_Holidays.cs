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

namespace TechDefenderSbd_HRM.Holiday
{
    public partial class Employee_Wise_Holidays : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Employee_Wise_Holidays()
        {
            InitializeComponent();
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no, Name, Designation, Emp_no,Resign_Status,Resign_Date FROM View_Emp where ID_no in(" + textBox2.Text + ") ";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void Employee_Wise_Holidays_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                //if (con.State != ConnectionState.Open)
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Holiday_Type";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Type_name";
                comboBox1.ValueMember = "Holi_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Employe_Wise_Holiday Order By Apply_Code Desc";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[2].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[3].ToString()).ToString("dd-MMM-yyyy"));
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
                            cmd.CommandText = "Pro_Employe_Wise_Holiday_Add_New";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@form", SqlDbType.DateTime);
                            cmd.Parameters["@form"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@Till", SqlDbType.DateTime);
                            cmd.Parameters["@Till"].Value = dateTimePicker2.Text;

                            cmd.Parameters.Add("@Holiday_name", SqlDbType.VarChar);
                            cmd.Parameters["@Holiday_name"].Value = textBox1.Text;

                            cmd.Parameters.Add("@Holi_ID", SqlDbType.BigInt);
                            cmd.Parameters["@Holi_ID"].Value = comboBox1.SelectedValue;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("Save Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Save Fail", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Employe_Wise_Holiday Order By Apply_Code Desc";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[2].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[3].ToString()).ToString("dd-MMM-yyyy"));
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
                    textBox3.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox3.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            //================================================================================================================
            {
                try
                {
                    string sql = "Select * from Employe_Wise_Holiday where Apply_Code='" + textBox3.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox2.Text = reader[1].ToString();
                                dateTimePicker1.Text = reader[2].ToString();
                                dateTimePicker2.Text = reader[3].ToString();
                                textBox4.Text = reader[4].ToString();

                            }
                        }
                        else
                        {
                            textBox4.Text = String.Empty;
                            textBox2.Text = String.Empty;
                            dateTimePicker1.Text = String.Empty;
                            dateTimePicker2.Text = String.Empty;
                        }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }

            }
            {
                if (con.State != ConnectionState.Open)
                    con = conn.openConnection();
                string Cmd = "SELECT * FROM Holiday_Type where Holi_Code='" + textBox4.Text + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Type_name";
                comboBox1.ValueMember = "Holi_Code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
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
                    cmd.CommandText = "Pro_Employe_Wise_Holiday_Delete";
                    cmd.Parameters.AddWithValue("@Apply_Code", textBox2.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Delete Successful", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    string sql = "Select * from Employe_Wise_Holiday Order By Apply_Code Desc";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[2].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[3].ToString()).ToString("dd-MMM-yyyy"));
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
