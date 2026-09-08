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
using TechDefenderSbd_HRM.View;

namespace TechDefenderSbd_HRM.Settings
{
    public partial class Overtime_Planing : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;
        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Overtime_Planing()
        {
            InitializeComponent();
        }

        private void Overtime_Planing_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;//=======================TB_Section
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Section_Code,Section_Name FROM TB_Section Order By Section_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }

            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Overtime_Planing";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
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

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Overtime_Planing where [Working_Days] between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                    con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(reader[5].ToString());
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

            label4.Text = "";
            //=====================Lock System========================================
            {
                try
                {
                    string sql = "SELECT * FROM Lock_Months where datepart(Month,Lock_Month) ='" + dateTimePicker1.Value.Month + "' and datepart(Year,Lock_Month) ='" + dateTimePicker1.Value.Year + "'";
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                label4.Text = reader[5].ToString();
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
                    MessageBox.Show(ex.ToString());
                }
            }
            //=====================Lock System End========================================
            if (label4.Text != "Lock")
            {
                {
                    try
                    {
                        foreach (DataGridViewRow row in dataGridView2.Rows)
                        {
                            string s = Convert.ToString(row.Cells[0].Value);
                            if (s == "True")
                            {
                                con = conn.openConnection();
                                String sql = "Select * from Schooldb";
                                cmd = new SqlCommand(sql, con);
                                cmd.CommandText = "Pro_Overtime_Planing_Check";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@Section_Code", SqlDbType.BigInt);
                                cmd.Parameters["@Section_Code"].Value = Convert.ToInt32(row.Cells[1].Value);

                                cmd.Parameters.Add("@form_date", SqlDbType.DateTime);
                                cmd.Parameters["@form_date"].Value = dateTimePicker1.Text;

                                cmd.Parameters.Add("@Till_Date", SqlDbType.DateTime);
                                cmd.Parameters["@Till_Date"].Value = dateTimePicker2.Text;

                                cmd.Parameters.Add("@Target_OT", SqlDbType.BigInt);
                                cmd.Parameters["@Target_OT"].Value = textBox3.Text;

                                cmd.Parameters.Add("@Targer_OT_Min", SqlDbType.BigInt);
                                cmd.Parameters["@Targer_OT_Min"].Value = textBox4.Text;

                                cmd.ExecuteNonQuery();
                                con.Close();
                            }
                        }
                        MessageBox.Show("Overtime Planning Save Successfully......", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        string sql = "Select * from View_Overtime_Planing where [Working_Days] between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
                        con = conn.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                            if (reader.HasRows)
                            {
                                {
                                    ListViewItem item = new ListViewItem(reader[1].ToString());
                                    item.SubItems.Add(reader[2].ToString());
                                    item.SubItems.Add(reader[3].ToString());
                                    item.SubItems.Add(reader[4].ToString());
                                    item.SubItems.Add(reader[5].ToString());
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
            else
            {
                MessageBox.Show("The Month of '"+dateTimePicker1.Value.Month+"'Overtime Plan Over Writing Locked.......", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            prm = " and Working_Days between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
            reportName = "Overitme_Planing";
            View_OT_Plan rptview = new View_OT_Plan();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void textBox2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.Visible == false)
            {
                dataGridView2.Visible = true;
            }
            else
            {
                dataGridView2.Visible = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[dataGridViewCheckBoxColumn2.Name].Value = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[dataGridViewCheckBoxColumn2.Name].Value = false;
            }
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            dataGridView2.Visible = false;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
