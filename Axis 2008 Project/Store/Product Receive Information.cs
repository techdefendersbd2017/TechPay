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


namespace TechDefenderSbd_HRM.Store
{
    public partial class Product_Receive_Information : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Product_Receive_Information()
        {
            InitializeComponent();
        }

        private void Product_Receive_Information_Load(object sender, EventArgs e)
        {
            
            //==========ST_Product_Head=============
            con = conn.openConnection();
            {
                cmd = new SqlCommand("Select Prduct_Name from ST_Product_Head order By Prduct_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                textBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox1.AutoCompleteCustomSource = Auto_search;
            }
            con.Close();
            //==========ST_Product_Information=============
            con = conn.openConnection();
            {
                cmd = new SqlCommand("Select Product_Name from ST_Product_Information order By Product_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                textBox2.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox2.AutoCompleteCustomSource = Auto_search;
            }
            con.Close();

            {
                listView1.Items.Clear();
                try
                {
                    string sql = "SELECT * FROM View_St_Items_Receive where Receive_Status=0";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[1].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[8].ToString());
                                item.SubItems.Add(reader[10].ToString());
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
            if (comboBox1.Text == "Old Years Receive")
            {
                textBox6.Text = DateTime.Now.Year.ToString();
            }
            else
            {
                textBox6.Text = String.Empty;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verify that the pressed key isn't CTRL or any non-numeric digit
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // If you want, you can allow decimal (float) numbers
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verify that the pressed key isn't CTRL or any non-numeric digit
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // If you want, you can allow decimal (float) numbers
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    string sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_ST_Receive_Items";
                    //====================ST_Receive_Items Table Start=======================
                    cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Receive_Type", comboBox1.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@Memo_no", textBox6.Text.ToString());
                    cmd.Parameters.AddWithValue("@Supplier_Name", textBox5.Text.ToString());
                    cmd.Parameters.AddWithValue("@Items_Head", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Items_Name", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Receive_Qty", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Rate", textBox4.Text.ToString());
                    ////====================ST_Receive_Items Table Start=======================
                    int a = cmd.ExecuteNonQuery();
                    con.Close();
                    if (a < 0)
                    {
                        MessageBox.Show("Save Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Insert Fail", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    con.Close();
                    MessageBox.Show(ex.ToString());
                }
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "SELECT * FROM View_St_Items_Receive where Receive_Status=0 and Date='" + dateTimePicker1.Text + "' and Memo_no='" + textBox6 .Text+ "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[1].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[8].ToString());
                                item.SubItems.Add(reader[10].ToString());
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

        private void textBox6_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "SELECT * FROM View_St_Items_Receive where Receive_Status=0 and Date='" + dateTimePicker1.Text + "' and Memo_no='" + textBox6.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[1].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[8].ToString());
                                item.SubItems.Add(reader[10].ToString());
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
                    textBox7.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox7.Text = string.Empty;
                }
            }//command textbox data load from List view Start            
            try
            {
                string sql = "Select * from View_St_Items_Receive where Entry_No='" + textBox7.Text + "'";
                con = conn.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        dateTimePicker1.Text = reader[1].ToString();
                        textBox6.Text = reader[3].ToString();
                        textBox5.Text = reader[4].ToString();
                        textBox1.Text = reader[5].ToString();
                        textBox2.Text = reader[6].ToString();
                        label6.Text = reader[7].ToString();
                        textBox3.Text = reader[8].ToString();
                        textBox4.Text = reader[9].ToString();
                    }
                }
                else
                {
                    dateTimePicker1.Text = string.Empty;
                    textBox6.Text = string.Empty;
                    textBox5.Text = string.Empty;
                    textBox1.Text = string.Empty;
                    textBox2.Text = string.Empty;
                    textBox3.Text = string.Empty;
                    textBox4.Text = string.Empty;
                    label6.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            {
                con = conn.openConnection();
                string Cmd = "Select * from View_St_Items_Receive where Entry_No='" + textBox7.Text + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Types_Name";
                comboBox1.ValueMember = "Receive_Type_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from ST_Product_Information where Product_Name='" + textBox2.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            label6.Text = reader[2].ToString();
                        }
                    }
                    else
                    {
                        label6.Text = string.Empty;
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
                string Cmd = "SELECT * FROM ST_Receive_Type order By Receive_Type_ID Asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Types_Name";
                comboBox1.ValueMember = "Receive_Type_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox7.Text != "")
            {
                try
                {
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    string sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_ST_Receive_Items_Update";
                    //====================Employee Basic Table Start=======================
                    cmd.Parameters.AddWithValue("@Entry_No", textBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Receive_Type", comboBox1.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@Memo_no", textBox6.Text.ToString());
                    cmd.Parameters.AddWithValue("@Supplier_Name", textBox5.Text.ToString());
                    cmd.Parameters.AddWithValue("@Items_Head", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Items_Name", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Receive_Qty", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Rate", textBox4.Text.ToString());


                    ////====================Employee Official Information Table Start=======================
                    int a = cmd.ExecuteNonQuery();
                    con.Close();
                    if (a > 0)
                    {
                        MessageBox.Show("Update Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Insert Fail", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    con.Close();
                    MessageBox.Show(ex.ToString());
                }
            }
            else
            {
                MessageBox.Show("Update Fail", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            {
                listView1.Items.Clear();
                try
                {
                    string sql = "SELECT * FROM View_St_Items_Receive where Receive_Status=0 and Date='" + dateTimePicker1.Text + "' and Memo_no='" + textBox6.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[1].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[6].ToString());
                                item.SubItems.Add(reader[8].ToString());
                                item.SubItems.Add(reader[10].ToString());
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
            dateTimePicker1.Text = string.Empty;
            textBox6.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox7.Text = string.Empty;
            label6.Text = string.Empty;
        }
    }
}
