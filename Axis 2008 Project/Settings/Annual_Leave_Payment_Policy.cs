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
    public partial class Annual_Leave_Payment_Policy : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Annual_Leave_Payment_Policy()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Annual_Leave_Payment_Policy_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Annaul_Leave_Policy  where [Policy_Status]=0 order By Att_Till Desc";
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
                                item.SubItems.Add(DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[8].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[9].ToString()).ToString("dd-MMM-yyyy"));                                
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
                        cmd.CommandText = "Pro_Annual_Leave_Policy";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Att_Status_ID", SqlDbType.BigInt);
                        cmd.Parameters["@Att_Status_ID"].Value = Convert.ToInt64(row.Cells[1].Value);

                        cmd.Parameters.Add("@Policy_ID", SqlDbType.BigInt);
                        cmd.Parameters["@Policy_ID"].Value = textBox2.Text;

                        cmd.Parameters.Add("@Policy_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Policy_Name"].Value = textBox1.Text;

                        cmd.Parameters.Add("@Att_From", SqlDbType.DateTime);
                        cmd.Parameters["@Att_From"].Value = dateTimePicker1.Text;

                        cmd.Parameters.Add("@Att_Till", SqlDbType.DateTime);
                        cmd.Parameters["@Att_Till"].Value = dateTimePicker2.Text;

                        cmd.Parameters.Add("@Effective_Month_Gross", SqlDbType.DateTime);
                        cmd.Parameters["@Effective_Month_Gross"].Value = dateTimePicker3.Text;

                        cmd.Parameters.Add("@Payment_Date", SqlDbType.DateTime);
                        cmd.Parameters["@Payment_Date"].Value = dateTimePicker4.Text;

                        cmd.Parameters.Add("@Sheet_Header", SqlDbType.VarChar);
                        cmd.Parameters["@Sheet_Header"].Value = textBox3.Text;

                        cmd.Parameters.Add("@Payment_Status", SqlDbType.BigInt);
                        cmd.Parameters["@Payment_Status"].Value = comboBox1.SelectedValue;

                        cmd.Parameters.Add("@Last_Paymnet_Date", SqlDbType.DateTime);
                        cmd.Parameters["@Last_Paymnet_Date"].Value = dateTimePicker5.Text;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Save Successful", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //===================================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Annaul_Leave_Policy order By Att_Till Desc";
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
                                item.SubItems.Add(DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[8].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[9].ToString()).ToString("dd-MMM-yyyy"));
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

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (dataGridView1.Visible == false)
            {
                dataGridView1.Visible = true;
            }
            else
            {
                dataGridView1.Visible = true;
            }
            //=======================Att_status_Type
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Att_Status_Code,att_status FROM Att_status_Type Order By Att_Status_Code asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Annual_Leave_Payment_Type order By Payment_Name Asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Payment_Name";
                comboBox1.ValueMember = "Payment_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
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
            try
            {
                string sql = "Select * from View_Annaul_Leave_Policy where Policy_ID='" + textBox2.Text + "'";
                con = conn.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        textBox1.Text = reader[1].ToString();
                        dateTimePicker1.Text = reader[2].ToString();
                        dateTimePicker2.Text = reader[3].ToString();
                        dateTimePicker3.Text = reader[4].ToString();
                        dateTimePicker4.Text = reader[5].ToString();
                        textBox3.Text = reader[6].ToString();
                        dateTimePicker5.Text = reader[9].ToString();
                    }
                }
                else
                {
                    textBox1.Text = string.Empty;
                    dateTimePicker1.Text = string.Empty;
                    dateTimePicker2.Text = string.Empty;
                    dateTimePicker3.Text = string.Empty;
                    dateTimePicker4.Text = string.Empty;
                    textBox3.Text = string.Empty;
                    dateTimePicker5.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            {
                con = conn.openConnection();
                string Cmd = "Select * from View_Annaul_Leave_Policy where Policy_ID='" + textBox2.Text + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Payment_Name";
                comboBox1.ValueMember = "Payment_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
            if (dataGridView1.Visible == false)
            {
                dataGridView1.Visible = true;
            }
            else
            {
                dataGridView1.Visible = true;
            }
            //=======================Att_status_Type
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Att_Status_Code,att_status FROM View_Annual_Leave_Non_Payable_Status where Policy_ID='" + textBox2.Text + "' Order By Att_Status_Code asc";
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

        private void button2_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Annual_Leave_Policy_Update";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Att_Status_ID", SqlDbType.BigInt);
                        cmd.Parameters["@Att_Status_ID"].Value = Convert.ToInt64(row.Cells[1].Value);

                        cmd.Parameters.Add("@Policy_ID", SqlDbType.BigInt);
                        cmd.Parameters["@Policy_ID"].Value = textBox2.Text;

                        cmd.Parameters.Add("@Policy_Name", SqlDbType.VarChar);
                        cmd.Parameters["@Policy_Name"].Value = textBox1.Text;

                        cmd.Parameters.Add("@Att_From", SqlDbType.DateTime);
                        cmd.Parameters["@Att_From"].Value = dateTimePicker1.Text;

                        cmd.Parameters.Add("@Att_Till", SqlDbType.DateTime);
                        cmd.Parameters["@Att_Till"].Value = dateTimePicker2.Text;

                        cmd.Parameters.Add("@Effective_Month_Gross", SqlDbType.DateTime);
                        cmd.Parameters["@Effective_Month_Gross"].Value = dateTimePicker3.Text;

                        cmd.Parameters.Add("@Payment_Date", SqlDbType.DateTime);
                        cmd.Parameters["@Payment_Date"].Value = dateTimePicker4.Text;

                        cmd.Parameters.Add("@Sheet_Header", SqlDbType.VarChar);
                        cmd.Parameters["@Sheet_Header"].Value = textBox3.Text;

                        cmd.Parameters.Add("@Payment_Status", SqlDbType.BigInt);
                        cmd.Parameters["@Payment_Status"].Value = comboBox1.SelectedValue;

                        cmd.Parameters.Add("@Last_Paymnet_Date", SqlDbType.DateTime);
                        cmd.Parameters["@Last_Paymnet_Date"].Value = dateTimePicker5.Text;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Update Successful", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Annaul_Leave_Policy order By Att_Till Desc";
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
                                item.SubItems.Add(DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[8].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[9].ToString()).ToString("dd-MMM-yyyy"));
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

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.Text ="0";
        }
    }
}
