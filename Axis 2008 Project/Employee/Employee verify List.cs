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
    public partial class Employee_verify_List : Form
    {
        

        public Employee_verify_List()
        {
            InitializeComponent();
        }

        private void textBox17_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
            {
                //=========================================Fame Apparels Limited=======================================
                if (comboBox2.Text == "Fame Apparels Limited")
                {
                    SqlConnection con = new SqlConnection();
                    Varify_Connection_Apparels conn1 = new Varify_Connection_Apparels();
                    SqlCommand cmd;

                    if (comboBox1.Text == "NID")
                    {
                        listView1.Items.Clear();
                        try
                        {
                            string sql = "SELECT * FROM Employee_View_By_Code where NID='" + textBox17.Text + "'";
                            con = conn1.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            while (reader.Read())
                                if (reader.HasRows)
                                {
                                    {
                                        ListViewItem item = new ListViewItem(reader[1].ToString());
                                        item.SubItems.Add(reader[1].ToString());
                                        item.SubItems.Add(reader[3].ToString());
                                        item.SubItems.Add(reader[14].ToString());
                                        item.SubItems.Add(reader[11].ToString());
                                        item.SubItems.Add(reader[12].ToString());
                                        item.SubItems.Add(reader[13].ToString());
                                        item.SubItems.Add(reader[8].ToString());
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
                    else if (comboBox1.Text == "BID")
                    {
                        listView1.Items.Clear();
                        try
                        {
                            string sql = "SELECT * FROM Employee_View_By_Code where BID='" + textBox17.Text + "'";
                            con = conn1.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            while (reader.Read())
                                if (reader.HasRows)
                                {
                                    {
                                        ListViewItem item = new ListViewItem(reader[1].ToString());
                                        item.SubItems.Add(reader[1].ToString());
                                        item.SubItems.Add(reader[3].ToString());
                                        item.SubItems.Add(reader[14].ToString());
                                        item.SubItems.Add(reader[11].ToString());
                                        item.SubItems.Add(reader[12].ToString());
                                        item.SubItems.Add(reader[13].ToString());
                                        item.SubItems.Add(reader[8].ToString());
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
                //=========================================Fame Design Limited=======================================
                if (comboBox2.Text == "Fame Design Limited")
                {
                    SqlConnection con = new SqlConnection();
                    Varify_Connection_Design conn2 = new Varify_Connection_Design();
                    SqlCommand cmd;

                    if (comboBox1.Text == "NID")
                    {
                        listView1.Items.Clear();
                        try
                        {
                            string sql = "SELECT * FROM Employee_View_By_Code where NID='" + textBox17.Text + "'";
                            con = conn2.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            while (reader.Read())
                                if (reader.HasRows)
                                {
                                    {
                                        ListViewItem item = new ListViewItem(reader[1].ToString());
                                        item.SubItems.Add(reader[1].ToString());
                                        item.SubItems.Add(reader[3].ToString());
                                        item.SubItems.Add(reader[14].ToString());
                                        item.SubItems.Add(reader[11].ToString());
                                        item.SubItems.Add(reader[12].ToString());
                                        item.SubItems.Add(reader[13].ToString());
                                        item.SubItems.Add(reader[8].ToString());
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
                    else if (comboBox1.Text == "BID")
                    {
                        listView1.Items.Clear();
                        try
                        {
                            string sql = "SELECT * FROM Employee_View_By_Code where BID='" + textBox17.Text + "'";
                            con = conn2.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            while (reader.Read())
                                if (reader.HasRows)
                                {
                                    {
                                        ListViewItem item = new ListViewItem(reader[1].ToString());
                                        item.SubItems.Add(reader[1].ToString());
                                        item.SubItems.Add(reader[3].ToString());
                                        item.SubItems.Add(reader[14].ToString());
                                        item.SubItems.Add(reader[11].ToString());
                                        item.SubItems.Add(reader[12].ToString());
                                        item.SubItems.Add(reader[13].ToString());
                                        item.SubItems.Add(reader[8].ToString());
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
                //=========================================Fame Design Limited=======================================
                if (comboBox2.Text == "Fame Luxewear Ltd.")
                {
                    SqlConnection con = new SqlConnection();
                    Varify_Connection_FLL conn2 = new Varify_Connection_FLL();
                    SqlCommand cmd;

                    if (comboBox1.Text == "NID")
                    {
                        listView1.Items.Clear();
                        try
                        {
                            string sql = "SELECT * FROM Employee_View_By_Code where NID='" + textBox17.Text + "'";
                            con = conn2.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            while (reader.Read())
                                if (reader.HasRows)
                                {
                                    {
                                        ListViewItem item = new ListViewItem(reader[1].ToString());
                                        item.SubItems.Add(reader[1].ToString());
                                        item.SubItems.Add(reader[3].ToString());
                                        item.SubItems.Add(reader[14].ToString());
                                        item.SubItems.Add(reader[11].ToString());
                                        item.SubItems.Add(reader[12].ToString());
                                        item.SubItems.Add(reader[13].ToString());
                                        item.SubItems.Add(reader[8].ToString());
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
                    else if (comboBox1.Text == "BID")
                    {
                        listView1.Items.Clear();
                        try
                        {
                            string sql = "SELECT * FROM Employee_View_By_Code where BID='" + textBox17.Text + "'";
                            con = conn2.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            while (reader.Read())
                                if (reader.HasRows)
                                {
                                    {
                                        ListViewItem item = new ListViewItem(reader[1].ToString());
                                        item.SubItems.Add(reader[1].ToString());
                                        item.SubItems.Add(reader[3].ToString());
                                        item.SubItems.Add(reader[14].ToString());
                                        item.SubItems.Add(reader[11].ToString());
                                        item.SubItems.Add(reader[12].ToString());
                                        item.SubItems.Add(reader[13].ToString());
                                        item.SubItems.Add(reader[8].ToString());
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
                //=========================================Fame Design Limited=======================================
                if (comboBox2.Text == "Fame Apparels Limited (Unit-2) Print & Accessories")
                {
                    SqlConnection con = new SqlConnection();
                    Varify_Connection_FALU2 conn2 = new Varify_Connection_FALU2();
                    SqlCommand cmd;

                    if (comboBox1.Text == "NID")
                    {
                        listView1.Items.Clear();
                        try
                        {
                            string sql = "SELECT * FROM Employee_View_By_Code where NID='" + textBox17.Text + "'";
                            con = conn2.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            while (reader.Read())
                                if (reader.HasRows)
                                {
                                    {
                                        ListViewItem item = new ListViewItem(reader[1].ToString());
                                        item.SubItems.Add(reader[1].ToString());
                                        item.SubItems.Add(reader[3].ToString());
                                        item.SubItems.Add(reader[14].ToString());
                                        item.SubItems.Add(reader[11].ToString());
                                        item.SubItems.Add(reader[12].ToString());
                                        item.SubItems.Add(reader[13].ToString());
                                        item.SubItems.Add(reader[8].ToString());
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
                    else if (comboBox1.Text == "BID")
                    {
                        listView1.Items.Clear();
                        try
                        {
                            string sql = "SELECT * FROM Employee_View_By_Code where BID='" + textBox17.Text + "'";
                            con = conn2.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            while (reader.Read())
                                if (reader.HasRows)
                                {
                                    {
                                        ListViewItem item = new ListViewItem(reader[1].ToString());
                                        item.SubItems.Add(reader[1].ToString());
                                        item.SubItems.Add(reader[3].ToString());
                                        item.SubItems.Add(reader[14].ToString());
                                        item.SubItems.Add(reader[11].ToString());
                                        item.SubItems.Add(reader[12].ToString());
                                        item.SubItems.Add(reader[13].ToString());
                                        item.SubItems.Add(reader[8].ToString());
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

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if ((Application.OpenForms["Employee_Verify"] as Employee_Verify) != null)
            {
                //MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Employee_Verify from = new Employee_Verify(comboBox1.Text, textBox17.Text,comboBox2.Text);
                from.Show();
            }
        }

        private void Employee_verify_List_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
        }
    }
}
