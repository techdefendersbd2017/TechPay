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

namespace TechDefenderSbd_HRM.Attendance
{
    public partial class Special_Day_Declare : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd = new SqlCommand();

        public Special_Day_Declare()
        {
            InitializeComponent();
        }

        private void comboBox_Department_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Department";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Department.DisplayMember = "Department_Name";
                comboBox_Department.ValueMember = "Department_Code";
                comboBox_Department.DataSource = ds.Tables[0];
                comboBox_Department.Enabled = true;
                con.Close();
            }
        }

        private void Section_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Section";// where Department_Code='" + comboBox_Department.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                Section.DisplayMember = "Section_Name";
                Section.ValueMember = "Section_Code";
                Section.DataSource = ds.Tables[0];
                Section.Enabled = true;
                con.Close();
            }
        }

        private void comboBox_Line_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Line where Section_Code='" + Section.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Line.DisplayMember = "Line_Name";
                comboBox_Line.ValueMember = "Line_Code";
                comboBox_Line.DataSource = ds.Tables[0];
                comboBox_Line.Enabled = true;
                con.Close();
            }
        }

        private void comboBox_Catagory_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Catagory";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Catagory.DisplayMember = "Catagory_Name";
                comboBox_Catagory.ValueMember = "Catagory_Code";
                comboBox_Catagory.DataSource = ds.Tables[0];
                comboBox_Catagory.Enabled = true;
                con.Close();
            }
        }

        private void comboBox4_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox4.DisplayMember = "Desigation_name";
                comboBox4.ValueMember = "Designation_Code";
                comboBox4.DataSource = ds.Tables[0];
                comboBox4.Enabled = true;
                con.Close();
            }
        }

        private void comboBox7_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Floor";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox7.DisplayMember = "Floor_Name";
                comboBox7.ValueMember = "Foor_code";
                comboBox7.DataSource = ds.Tables[0];
                comboBox7.Enabled = true;
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox1.Text + ")";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;

            }
            else
            {
                if (comboBox_Resign_Status.Text == "All")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
                        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else if (comboBox_Resign_Status.Text == "Active")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
                        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else if (comboBox_Resign_Status.Text == "Resign")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_resign", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
                        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else if (comboBox_Resign_Status.Text == "Lefty")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_Lefty", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
                        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else if (comboBox_Resign_Status.Text == "New")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_New", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
                        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                else if (comboBox_Resign_Status.Text == "Meternaty")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Department", comboBox_Department.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section", Section.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line", comboBox_Line.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation", comboBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@Floor", comboBox7.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory", comboBox_Catagory.Text.ToString());
                        cmd.Parameters.AddWithValue("@ID", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Special_Day_Declare_Add";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                        cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Special_Date", SqlDbType.Date);
                        cmd.Parameters["@Special_Date"].Value = dateTimePicker2.Text;

                        cmd.Parameters.Add("@Description_of_Day", SqlDbType.VarChar);
                        cmd.Parameters["@Description_of_Day"].Value = textBox2.Text;

                        cmd.Parameters.Add("@Att_Status", SqlDbType.VarChar);
                        cmd.Parameters["@Att_Status"].Value = comboBox1.Text;

                        cmd.Parameters.Add("@Efective_joining_Date", SqlDbType.Date);
                        cmd.Parameters["@Efective_joining_Date"].Value = dateTimePicker3.Text;

                        cmd.Parameters.Add("@Deduction_Min", SqlDbType.BigInt);
                        cmd.Parameters["@Deduction_Min"].Value = textBox3.Text;

                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Special Date Add Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Special_Day_Declare order by Special_Date Asc";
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
                        cmd.CommandText = "Pro_Special_Day_Declare_Update";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                        cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Special_Date", SqlDbType.Date);
                        cmd.Parameters["@Special_Date"].Value = dateTimePicker2.Text;

                        cmd.Parameters.Add("@Description_of_Day", SqlDbType.VarChar);
                        cmd.Parameters["@Description_of_Day"].Value = textBox2.Text;

                        cmd.Parameters.Add("@Att_Status", SqlDbType.VarChar);
                        cmd.Parameters["@Att_Status"].Value = comboBox1.Text;

                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                if (exex < 0)
                {
                    MessageBox.Show("Special Update Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Special_Day_Declare order by Special_Date Asc";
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
                        cmd.CommandText = "Pro_Special_Day_Declare_Delete_by_ID";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                        cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Special_Date", SqlDbType.Date);
                        cmd.Parameters["@Special_Date"].Value = dateTimePicker2.Text;

                        cmd.Parameters.Add("@Description_of_Day", SqlDbType.VarChar);
                        cmd.Parameters["@Description_of_Day"].Value = textBox2.Text;

                        cmd.Parameters.Add("@Att_Status", SqlDbType.VarChar);
                        cmd.Parameters["@Att_Status"].Value = comboBox1.Text;

                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Special Delete Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Special_Day_Declare order by Special_Date Asc";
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

        private void button7_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_Special_Day_Declare_Delete_All";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@id_No", SqlDbType.BigInt);
                        cmd.Parameters["@id_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                        cmd.Parameters.Add("@Special_Date", SqlDbType.Date);
                        cmd.Parameters["@Special_Date"].Value = dateTimePicker2.Text;

                        cmd.Parameters.Add("@Description_of_Day", SqlDbType.VarChar);
                        cmd.Parameters["@Description_of_Day"].Value = textBox2.Text;

                        cmd.Parameters.Add("@Att_Status", SqlDbType.VarChar);
                        cmd.Parameters["@Att_Status"].Value = comboBox1.Text;

                        exex += cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
               MessageBox.Show("Special Delete Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Special_Day_Declare order by Special_Date Asc";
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

        private void Special_Day_Declare_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Special_Day_Declare order by Special_Date Asc";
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

        private void label13_Click(object sender, EventArgs e)
        {

        }
    }
}
