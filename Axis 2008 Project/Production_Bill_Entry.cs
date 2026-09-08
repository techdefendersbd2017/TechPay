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

namespace TechDefenderSbd_HRM
{
    public partial class Production_Bill_Entry : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Production_Bill_Entry()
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
                    cmd.CommandText = "Pro_Production_Bill";
                    cmd.Parameters.AddWithValue("@entry_no", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Work_Date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@ID_no", textBox6.Text.ToString());
                    cmd.Parameters.AddWithValue("@Buyer", comboBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Order_no", comboBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Style_no", comboBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Order_Quantity", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Rate", textBox5.Text.ToString());
                    cmd.Parameters.AddWithValue("@Total_Pcs", textBox9.Text.ToString());
                    cmd.Parameters.AddWithValue("@Remarks", textBox1.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Sucessful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //==========================================================================================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Production_Bill";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                //item.SubItems.Add(reader[3].ToString());
                                //item.SubItems.Add(reader[4].ToString());
                                //item.SubItems.Add(reader[5].ToString());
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

        private void comboBox2_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Buyer_informations";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Buyer_name";
                comboBox2.ValueMember = "Buyer_Code";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void comboBox3_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Orders_informations where Buyer_Code='" + comboBox2 .Text+ "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox3.DisplayMember = "Order_name";
                comboBox3.ValueMember = "Order_Code";
                comboBox3.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void comboBox4_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Style_Information where Order_Code='" + comboBox3.Text + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox4.DisplayMember = "Style_name";
                comboBox4.ValueMember = "Style_Code";
                comboBox4.DataSource = ds.Tables[0];
                comboBox4.Enabled = true;
                con.Close();
            }
        }
    }
}
