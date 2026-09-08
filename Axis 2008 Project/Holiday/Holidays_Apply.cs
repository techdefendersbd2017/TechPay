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

namespace TechDefenderSbd_HRM.Holiday
{
    public partial class Holidays_Apply : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Holidays_Apply()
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
                    cmd.CommandText = "Pro_Holiday";
                    cmd.Parameters.AddWithValue("@Holi_Code", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Holi_Name", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@From_Date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Till_Date", dateTimePicker2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Holi_Type", comboBox1.SelectedValue.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Successful?", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //=======================================================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Holiday  Order By holi_code Desc";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[3].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[0].ToString());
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

        private void Holidays_Apply_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            //=====================================Company Load======================================
            
            //===============================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from TB_Holiday Order By holi_code Desc";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[3].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[0].ToString());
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
            {
                listView2.Items.Clear();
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

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            { //command textbox data load from List view Start
                if (listView1.SelectedItems.Count > 0)
                {
                    ListViewItem item = listView1.SelectedItems[0];
                    textBox3.Text = item.SubItems[4].Text;
                }
                else
                {
                    textBox3.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            {
                try
                {
                    string sql = "Select * from TB_Holiday where holi_code='" + textBox3.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox1.Text = reader[1].ToString();
                            textBox2.Text = reader[2].ToString();
                            dateTimePicker1.Text = reader[3].ToString();
                            dateTimePicker2.Text = reader[4].ToString();
                            comboBox1.Text = reader[5].ToString();
                        }
                    }
                    else
                    {
                        //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox2.Text != "")
            {
                try
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Employe_Wise_Holiday_Add";
                    cmd.Parameters.AddWithValue("@Apply_Code", textBox5.Text.ToString());
                    cmd.Parameters.AddWithValue("@ID_no", textBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@form", dateTimePicker3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Till", dateTimePicker4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Holi_ID", comboBox2.SelectedValue.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Successful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            else
            {
                MessageBox.Show("Please Check your Holiday Type", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            {
                listView2.Items.Clear();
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

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox2.Text != "")
            {
                try
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Employe_Wise_Holiday_Update";
                    cmd.Parameters.AddWithValue("@Apply_Code", textBox5.Text.ToString());
                    cmd.Parameters.AddWithValue("@ID_no", textBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@form", dateTimePicker3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Till", dateTimePicker4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Holi_ID", comboBox2.SelectedValue.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Update Successful", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            else
            {
                MessageBox.Show("Please Check your Holiday Type", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            {
                listView2.Items.Clear();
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

        private void button6_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = conn.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Employe_Wise_Holiday_Delete";
                    cmd.Parameters.AddWithValue("@Apply_Code", textBox5.Text.ToString());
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
                listView2.Items.Clear();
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

        private void listView2_SelectedIndexChanged(object sender, EventArgs e)
        {
            { //command textbox data load from List view Start
                if (listView2.SelectedItems.Count > 0)
                {
                    ListViewItem item = listView2.SelectedItems[0];
                    textBox5.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox5.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            //================================================================================================================
            {
                try
                {
                    string sql = "Select * from Employe_Wise_Holiday where Apply_Code='" + textBox5.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                textBox4.Text = reader[1].ToString();
                                dateTimePicker3.Text = reader[2].ToString();
                                dateTimePicker4.Text = reader[3].ToString();
                                textBox6.Text = reader[4].ToString();

                            }
                        }
                        else
                        {
                            textBox4.Text = String.Empty;
                            textBox6.Text = String.Empty;
                            dateTimePicker3.Text = String.Empty;
                            dateTimePicker4.Text = String.Empty;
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
                string Cmd = "SELECT * FROM Holiday_Type where Holi_Code='" + textBox6.Text + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Type_name";
                comboBox2.ValueMember = "Holi_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            {
                if (con.State != ConnectionState.Open)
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
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox4.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox6.Text = string.Empty;
            dateTimePicker3.Text = string.Empty;
            dateTimePicker4.Text = string.Empty;
            comboBox2.Text = string.Empty;
        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            {
                if (con.State != ConnectionState.Open)
                    con = conn.openConnection();
                string Cmd = "SELECT * FROM Holiday_Type";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Type_name";
                comboBox2.ValueMember = "Holi_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
