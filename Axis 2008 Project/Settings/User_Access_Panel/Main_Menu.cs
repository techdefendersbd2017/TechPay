using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using TechDefenderSbd_HRM.Connection;

namespace TechDefenderSbd_HRM.Settings.User_Access_Panel
{
    public partial class Main_Menu : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Main_Menu()
        {
            InitializeComponent();
        }

        private void Main_Menu_Load(object sender, EventArgs e)
        {
            //====================================================================
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM B_User";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Name";
                comboBox1.ValueMember = "user_id";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Mnu_Code,Mnu_Name FROM Soft_Menu";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Mnu_Code,Mnu_Name FROM User_Access_Soft_Menus where user_id='"+comboBox1.SelectedValue+"'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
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

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[dataGridViewCheckBoxColumn1.Name].Value = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[dataGridViewCheckBoxColumn1.Name].Value = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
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
                            cmd.CommandText = "Pro_User_Access_Soft_Menu";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@mnu_code", SqlDbType.BigInt);
                            cmd.Parameters["@mnu_code"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = comboBox1.SelectedValue;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("User Menu Access Permission Successful.", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Mnu_Code,Mnu_Name FROM User_Access_Soft_Menus where user_id='" + comboBox1.SelectedValue + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
        }

        private void button6_Click(object sender, EventArgs e)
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
                            cmd.CommandText = "Pro_User_Access_Soft_Menu_Remove";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@mnu_code", SqlDbType.BigInt);
                            cmd.Parameters["@mnu_code"].Value = Convert.ToInt32(row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = comboBox1.SelectedValue;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("User Menu Access Permission Remove Successful.", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Mnu_Code,Mnu_Name FROM User_Access_Soft_Menus where user_id='" + comboBox1.SelectedValue + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
        }
    }
}
