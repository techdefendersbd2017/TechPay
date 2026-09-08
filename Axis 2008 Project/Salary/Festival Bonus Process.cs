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

namespace TechDefenderSbd_HRM.Salary
{
    public partial class Festival_Bonus_Process : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Festival_Bonus_Process()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation  FROM Employee_information_new where Resign_Status='Active' Order by ID_no asc";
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
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Festival_Bonus";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                            cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[2].Value);

                            cmd.Parameters.Add("@Festival_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Festival_Code"].Value =textBox1.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex < 0)
                    {
                        MessageBox.Show("Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Process Fail", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text != "Select")
            {
                con = conn.openConnection();
                {
                    cmd = new SqlCommand("INSERT INTO [dbo].[Festival_Month]([Efective_Date],[Status],[Bonus_Type],Payment_Date)VALUES('" + dateTimePicker2.Text + "','" + comboBox1.Text + "','" + textBox2.Text + "','" + dateTimePicker1.Text + "')", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Add Secussfull", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                con.Close();
                {
                    listView1.Items.Clear();
                    try
                    {
                        string sql = "Select * from Festival_Month";//
                        con = conn.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                            if (reader.HasRows)
                            {
                                {
                                    ListViewItem item = new ListViewItem(reader[0].ToString());
                                    item.SubItems.Add(DateTime.Parse(reader[1].ToString()).ToString("dd-MMM-yyyy"));
                                    item.SubItems.Add(reader[2].ToString());
                                    item.SubItems.Add(reader[3].ToString());
                                    item.SubItems.Add(DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy"));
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
            else
            {
                MessageBox.Show("Please Check Status","Message",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }

        private void Festival_Bonus_Process_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation  FROM Employee_information_new where Resign_Status='Active' Order by ID_no asc";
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
                    string sql = "Select * from Festival_Month";//
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[1].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy"));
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

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text != "Select")
            {
                con = conn.openConnection();
                {
                    cmd = new SqlCommand("UPDATE Festival_Month SET Efective_Date ='" + dateTimePicker2.Text + "' ,Status ='" + comboBox1.Text + "',Bonus_Type='" + textBox2.Text + "', Payment_Date='" + dateTimePicker1.Text + "' where Festival_Month_Code='" + textBox1.Text + "' and Status ='Open'", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Update Secussfull", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }                
                con.Close();
                {
                    listView1.Items.Clear();
                    try
                    {
                        string sql = "Select * from Festival_Month";//
                        con = conn.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                            if (reader.HasRows)
                            {
                                {
                                    ListViewItem item = new ListViewItem(reader[0].ToString());
                                    item.SubItems.Add(DateTime.Parse(reader[1].ToString()).ToString("dd-MMM-yyyy"));
                                    item.SubItems.Add(reader[2].ToString());
                                    item.SubItems.Add(reader[3].ToString());
                                    item.SubItems.Add(DateTime.Parse(reader[4].ToString()).ToString("dd-MMM-yyyy"));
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
            else
            {
                MessageBox.Show("Please Check Status", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            { //command textbox data load from List view Start
                if (listView1.SelectedItems.Count > 0)
                {
                    ListViewItem item = listView1.SelectedItems[0];
                    textBox1.Text = item.SubItems[0].Text;
                    dateTimePicker2.Text = item.SubItems[1].Text;
                    comboBox1.Text = item.SubItems[2].Text;
                    textBox2.Text = item.SubItems[3].Text;
                    dateTimePicker1.Text = item.SubItems[4].Text;

                }
                else
                {
                    textBox1.Text = string.Empty;
                    dateTimePicker2.Text = string.Empty;
                    dateTimePicker1.Text = string.Empty;
                    comboBox1.Text = string.Empty;
                    textBox2.Text = string.Empty;
                }
            }//command textbox data load from List view Start
        }

        private void button5_Click(object sender, EventArgs e)
        {
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation FROM Employee_information_new where Resign_Status in('Resign','Lefty') Order by ID_no asc";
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
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string s = Convert.ToString(row.Cells[0].Value);
                        if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Festival_Bonus_Delete";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                            cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[2].Value);

                            cmd.Parameters.Add("@Festival_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Festival_Code"].Value = textBox1.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex < 0)
                    {
                        MessageBox.Show("Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Process Fail", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            con = conn.openConnection();
            {
                cmd = new SqlCommand("UPDATE Festival_Month SET Payment_Date='" + dateTimePicker1.Text + "' where Festival_Month_Code='" + textBox1.Text + "' and Status ='Open'", con);
                cmd.ExecuteNonQuery();
                //MessageBox.Show("Update Secussfull", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            con.Close();
            con = conn.openConnection();
            {
                cmd = new SqlCommand("UPDATE [Festival_Bonus] SET Payment_Date='" + dateTimePicker1.Text + "' where [Festival_Code]='" + textBox1.Text + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Update Secussfull", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            con.Close();
        }
    }
}
