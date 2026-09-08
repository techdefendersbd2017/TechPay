using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Axis_2008_Project.Connection;


namespace Axis_2008_Project.Cost_Center_Setup
{
    
    public partial class Cost_Type : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_String Bip = new Connection_String();
        SqlCommand cmd;


        public Cost_Type()
        {
            InitializeComponent();
        }

        private void Cost_Type_Load(object sender, EventArgs e)
        {
            {
                {
                    Connection_String Bip = new Connection_String();
                    listView1.Items.Clear();
                    try
                    {
                        string sql = "Select * from Cost_Type where Cost_Id <>1";
                        con = Bip.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    ListViewItem item = new ListViewItem(reader[1].ToString());
                                    //item.SubItems.Add(reader[3].ToString());
                                    listView1.Items.Add(item);
                                    listView1.FullRowSelect = true;
                                }
                            }
                            else
                            {
                                MessageBox.Show("No Found");
                            }
                        con.Close();
                    }
                    catch(Exception ab)
                    {
                        MessageBox.Show(ab.Message);
                    }
                }
            }//List View command end
        }

        private void button_Save_Click(object sender, EventArgs e)
        {
            try
            {
                con = Bip.openConnection();
                string sql = "Select * from Axisdb";
                cmd = new SqlCommand(sql, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Pro_Cost_Type";
                cmd.Parameters.AddWithValue("@Cost_ID", textBox1.Text.ToString());
                cmd.Parameters.AddWithValue("@Cost_Type", textBox_Type.Text.ToString());
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Save Sucessfull");
            }
            catch (Exception ab)
            {
                MessageBox.Show (ab.Message);
            }
            //================================================================================================
            {
                {
                    Connection_String Bip = new Connection_String();
                    listView1.Items.Clear();
                    try
                    {
                        string sql = "Select * from Cost_Type where Cost_Id <>1";
                        con = Bip.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader[1].ToString());
                                //item.SubItems.Add(reader[3].ToString());
                                listView1.Items.Add(item);
                                listView1.FullRowSelect = true;
                            }
                        }
                        else
                        {
                            MessageBox.Show("No Found");
                        }
                        con.Close();
                    }
                    catch (Exception ab)
                    {
                        MessageBox.Show(ab.Message);
                    }
                }
            }//List View command end
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            { //command textbox data load from List view Start
                if (listView1.SelectedItems.Count > 0)
                {
                    ListViewItem item = listView1.SelectedItems[0];
                    textBox_Type.Text = item.SubItems[0].Text;
                }
                else
                {
                    textBox_Type.Text = string.Empty;
                }
            }//command textbox data load from List view Start
            {
                try
                {
                    string sql = "Select * from Cost_Type where Cost_Type='" + textBox_Type.Text + "'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader.HasRows)
                        {
                            textBox1.Text = reader[0].ToString();
                        }
                        else
                        {
                            MessageBox.Show(" NoFound.", "Bsoft", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        }
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
