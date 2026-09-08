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
    public partial class Punch_Card_Entry : Form
    {
        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;
        string Max_ID;

        public Punch_Card_Entry()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text!="")
            {
                try
                {
                    con = Bip.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Punch_Card_Information";
                    cmd.Parameters.AddWithValue("@ID_no", textBox1.Text.ToString());
                    cmd.Parameters.AddWithValue("@RFID_No", textBox2.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Successful", "Tech Defenders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //=================================================================================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Punch_Card_Information Order By ID_no Desc";
                    con = Bip.openConnection();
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

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox2.Focus();
                textBox2.Text = string.Empty;
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (textBox1.Text != "")
                {
                    try
                    {
                        con = Bip.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Pro_Punch_Card_Information";
                        cmd.Parameters.AddWithValue("@ID_no", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@RFID_No", textBox2.Text.ToString());
                        cmd.ExecuteNonQuery();
                        con.Close();
                        MessageBox.Show("Save Successful", "Tech Defenders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                //=================================================================================
                {
                    listView1.Items.Clear();
                    try
                    {
                        string sql = "Select * from Punch_Card_Information Order By ID_no Desc";
                        con = Bip.openConnection();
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
                {
                    try
                    {
                        string sql = "Select Max(ID_no) from Punch_Card_Information";
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                            if (reader.HasRows)
                            {
                                {
                                    Max_ID = reader[0].ToString();
                                }
                            }
                            else
                            {
                                Max_ID = string.Empty;
                            }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }

                }
                if (textBox1.Text != "")
                {
                    if (!string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(Max_ID))
                    {
                        int res = 0;
                        try
                        {
                            //res = ((Convert.ToInt32(textBox3.Text) + Max_ID));
                            res = ((Convert.ToInt32(textBox3.Text) + Convert.ToInt32(Max_ID)));
                            textBox1.Text = res.ToString();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                }
                //textBox1.Focus();
                textBox2.Text = string.Empty;
            }
        }

        private void Punch_Card_Entry_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Punch_Card_Information Order By ID_no Desc";
                    con = Bip.openConnection();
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

        private void button2_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    string sql = "Select Max(ID_no) from Punch_Card_Information";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                Max_ID = reader[0].ToString();
                            }
                        }
                        else
                        {
                            Max_ID = string.Empty;
                        }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            if (textBox1.Text != "")
            {
                if (!string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(Max_ID))
                {
                    int res = 0;
                    try
                    {
                        //res = ((Convert.ToInt32(textBox3.Text) + Max_ID));
                        res = ((Convert.ToInt32(textBox3.Text) + Convert.ToInt32(Max_ID)));
                        textBox1.Text = res.ToString();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
        }
    }
}
