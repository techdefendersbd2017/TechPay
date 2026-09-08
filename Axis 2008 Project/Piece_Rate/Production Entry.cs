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

namespace TechDefenderSbd_HRM.Piece_Rate
{
    public partial class Production_Entry : Form
    {
        SqlConnection con;
        //Piece_Rate_Connection conn = new Piece_Rate_Connection();
        SqlCommand cmd;

        public Production_Entry()
        {
            InitializeComponent();
        }

        private void Production_Entry_Load(object sender, EventArgs e)
        {
            //{
            //    con = conn.openConnection();
            //    string Cmd = "SELECT * FROM Items_Type_Information";
            //    SqlCommand cmd = new SqlCommand(Cmd, con);
            //    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
            //    DataSet ds = new DataSet();
            //    da.Fill(ds);
            //    cmd.ExecuteNonQuery();
            //    con.Close();
            //    comboBox1.DisplayMember = "Item_Type_Name";
            //    comboBox1.ValueMember = "Item_Type_ID";
            //    comboBox1.DataSource = ds.Tables[0];
            //    comboBox1.Enabled = true;
            //    con.Close();
            //}
        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            //{
            //    con = conn.openConnection();
            //    string Cmd = "SELECT * FROM Items_Information where Itme_Type_ID='" + comboBox1 .SelectedValue+ "'";
            //    SqlCommand cmd = new SqlCommand(Cmd, con);
            //    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
            //    DataSet ds = new DataSet();
            //    da.Fill(ds);
            //    cmd.ExecuteNonQuery();
            //    con.Close();
            //    comboBox2.DisplayMember = "Items_Name";
            //    comboBox2.ValueMember = "Item_ID";
            //    comboBox2.DataSource = ds.Tables[0];
            //    comboBox2.Enabled = true;
            //    con.Close();
            //}
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    string sql = "Select * from Items_Information where Item_ID='" + comboBox2.SelectedValue + "'";
            //    con = conn.openConnection();
            //    cmd = new SqlCommand(sql, con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    while (reader.Read())
            //        if (reader.HasRows)
            //        {
            //            {
            //                textBox12.Text = reader[3].ToString();
            //            }
            //        }
            //        else
            //        {
            //            MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
            //        }
            //    con.Close();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }
    }
}
