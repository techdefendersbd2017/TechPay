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
using CrystalDecisions.CrystalReports.Engine;
using TechDefenderSbd_HRM.View;

namespace TechDefenderSbd_HRM.Salary
{
    public partial class Increment_Entry : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;
        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Increment_Entry(string user_ID, string user)
        {
            InitializeComponent();
            label44.Text = user_ID;
            label43.Text = user;
        }

        private void Increment_Entry_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            //==================Increment Color Change
            if (Inc_textBox_ID_no.Text.Length <0)
            {
                label23.ForeColor = Color.Red;
            }
            else
            {
                label23.ForeColor = Color.Black;
            }
            //==========Increment Month Load===========
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Months order By Month_Code asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                Inc_comboBox_Inc_From_Month.DisplayMember = "Month_name";
                Inc_comboBox_Inc_From_Month.ValueMember = "Month_Code";
                Inc_comboBox_Inc_From_Month.DataSource = ds.Tables[0];
                Inc_comboBox_Inc_From_Month.Enabled = true;
                con.Close();
            }
            //==========Promotion Month Load===========
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Months order By Month_Code asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Promotion_From_Month.DisplayMember = "Month_name";
                comboBox_Promotion_From_Month.ValueMember = "Month_Code";
                comboBox_Promotion_From_Month.DataSource = ds.Tables[0];
                comboBox_Promotion_From_Month.Enabled = true;
                con.Close();
            }
            //==========Inc_Promotion Month Load===========
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Months order By Month_Code asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Inc_Promotion.DisplayMember = "Month_name";
                comboBox_Inc_Promotion.ValueMember = "Month_Code";
                comboBox_Inc_Promotion.DataSource = ds.Tables[0];
                comboBox_Inc_Promotion.Enabled = true;
                con.Close();
            }
            
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Increment_from";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                Inc_comboBox_increment_From.DisplayMember = "From_name";
                Inc_comboBox_increment_From.ValueMember = "From_type";
                Inc_comboBox_increment_From.DataSource = ds.Tables[0];
                Inc_comboBox_increment_From.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM  Increment_Type";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                Inc_comboBox_Incremtn_Type.DisplayMember = "Increment_Type_name";
                Inc_comboBox_Incremtn_Type.ValueMember = "Increment_Type_Code";
                Inc_comboBox_Incremtn_Type.DataSource = ds.Tables[0];
                Inc_comboBox_Incremtn_Type.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM  Increment_Type";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox26.DisplayMember = "Increment_Type_name";
                comboBox26.ValueMember = "Increment_Type_Code";
                comboBox26.DataSource = ds.Tables[0];
                comboBox26.Enabled = true;
                con.Close();
            }
            //=============Inc_Seperation_Status
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Seperation_Status";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                Inc_comboBox_Resign_Status.DisplayMember = "Seperation_Name";
                Inc_comboBox_Resign_Status.ValueMember = "Seperation_Code";
                Inc_comboBox_Resign_Status.DataSource = ds.Tables[0];
                Inc_comboBox_Resign_Status.Enabled = true;
                con.Close();
            }
            //=============Pro_Seperation_Status
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Seperation_Status";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox6.DisplayMember = "Seperation_Name";
                comboBox6.ValueMember = "Seperation_Code";
                comboBox6.DataSource = ds.Tables[0];
                comboBox6.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Department";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox15.DisplayMember = "Department_Name";
                comboBox15.ValueMember = "Department_Code";
                comboBox15.DataSource = ds.Tables[0];
                comboBox15.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Department";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox11.DisplayMember = "Department_Name";
                comboBox11.ValueMember = "Department_Code";
                comboBox11.DataSource = ds.Tables[0];
                comboBox11.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Section";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox5.DisplayMember = "Section_Name";
                comboBox5.ValueMember = "Section_Code";
                comboBox5.DataSource = ds.Tables[0];
                comboBox5.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Section";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox9.DisplayMember = "Section_Name";
                comboBox9.ValueMember = "Section_Code";
                comboBox9.DataSource = ds.Tables[0];
                comboBox9.Enabled = true;
                con.Close();
            }
            
            
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Department";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox4.DisplayMember = "Department_Name";
                comboBox4.ValueMember = "Department_Code";
                comboBox4.DataSource = ds.Tables[0];
                comboBox4.Enabled = true;
                con.Close();
            }
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Section";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox3.DisplayMember = "Section_Name";
                comboBox3.ValueMember = "Section_Code";
                comboBox3.DataSource = ds.Tables[0];
                comboBox3.Enabled = true;
                con.Close();
            }
            
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Line";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox12.DisplayMember = "Line_Name";
                comboBox12.ValueMember = "Line_Code";
                comboBox12.DataSource = ds.Tables[0];
                comboBox12.Enabled = true;
                con.Close();
            }
            
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Designation";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox14.DisplayMember = "Desigation_name";
                comboBox14.ValueMember = "Designation_Code";
                comboBox14.DataSource = ds.Tables[0];
                comboBox14.Enabled = true;
                con.Close();
            }

            //===================Inc_TB_Catagory
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Catagory";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                Inc_comboBox_Catagory.DisplayMember = "Catagory_Name";
                Inc_comboBox_Catagory.ValueMember = "Catagory_Code";
                Inc_comboBox_Catagory.DataSource = ds.Tables[0];
                Inc_comboBox_Catagory.Enabled = true;
                con.Close();
            }
            //===================Pro_TB_Catagory
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Catagory";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox13.DisplayMember = "Catagory_Name";
                comboBox13.ValueMember = "Catagory_Code";
                comboBox13.DataSource = ds.Tables[0];
                comboBox13.Enabled = true;
                con.Close();
            }
            //========================Inc_TB_Catagory
            //con = conn.openConnection();
            //{
            //    cmd = new SqlCommand("Select Catagory_Name from TB_Catagory order By Catagory_Name asc ", con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        Auto_search.Add(reader.GetString(0));
            //    }
            //    Inc_comboBox_Catagory.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //    Inc_comboBox_Catagory.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    Inc_comboBox_Catagory.AutoCompleteCustomSource = Auto_search;

            //}
            //con.Close();
            //========================Pro_TB_Catagory
            //con = conn.openConnection();
            //{
            //    cmd = new SqlCommand("Select Catagory_Name from TB_Catagory order By Catagory_Name asc ", con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        Auto_search.Add(reader.GetString(0));
            //    }
            //    comboBox13.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //    comboBox13.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    comboBox13.AutoCompleteCustomSource = Auto_search;

            //}
            //con.Close();
            //========================TB_Department
            //con = conn.openConnection();
            //{
            //    cmd = new SqlCommand("Select Department_Name from TB_Department order By Department_Name asc ", con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        Auto_search.Add(reader.GetString(0));
            //    }
            //    Inc_comboBox_Department.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //    Inc_comboBox_Department.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    Inc_comboBox_Department.AutoCompleteCustomSource = Auto_search;

            //}
            //con.Close();
            ////========================TB_Section
            //con = conn.openConnection();
            //{
            //    cmd = new SqlCommand("Select Section_Name from TB_Section order By Section_Name asc ", con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        Auto_search.Add(reader.GetString(0));
            //    }
            //    Inc_C_Section.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //    Inc_C_Section.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    Inc_C_Section.AutoCompleteCustomSource = Auto_search;

            //}
            //con.Close();
            ////========================TB_Line
            //con = conn.openConnection();
            //{
            //    cmd = new SqlCommand("Select Line_Name from TB_Line order By Line_Name asc ", con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        Auto_search.Add(reader.GetString(0));
            //    }
            //    Inc_comboBox_Line.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //    Inc_comboBox_Line.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    Inc_comboBox_Line.AutoCompleteCustomSource = Auto_search;

            //}
            //con.Close();
            ////========================TB_Line
            //con = conn.openConnection();
            //{
            //    cmd = new SqlCommand("Select Desigation_name from TB_Designation order By Desigation_name asc ", con);
            //    SqlDataReader reader = cmd.ExecuteReader();
            //    AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
            //    while (reader.Read())
            //    {
            //        Auto_search.Add(reader.GetString(0));
            //    }
            //    Inc_comboBox_Designation.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //    Inc_comboBox_Designation.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //    Inc_comboBox_Designation.AutoCompleteCustomSource = Auto_search;

            //}
            //con.Close();

            if (comboBox10.Text == "Yes")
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
                    comboBox8.DisplayMember = "Desigation_name";
                    comboBox8.ValueMember = "Designation_Code";
                    comboBox8.DataSource = ds.Tables[0];
                    comboBox8.Enabled = true;
                    con.Close();
                }
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM TB_Catagory";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox7.DisplayMember = "Catagory_Name";
                    comboBox7.ValueMember = "Catagory_Code";
                    comboBox7.DataSource = ds.Tables[0];
                    comboBox7.Enabled = true;
                    con.Close();
                }
            }
            else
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
                    comboBox8.DisplayMember = "Desigation_name";
                    comboBox8.ValueMember = "Designation_Code";
                    comboBox8.DataSource = ds.Tables[0];
                    comboBox8.Enabled = false;
                    con.Close();
                }
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM TB_Catagory";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox7.DisplayMember = "Catagory_Name";
                    comboBox7.ValueMember = "Catagory_Code";
                    comboBox7.DataSource = ds.Tables[0];
                    comboBox7.Enabled = false;
                    con.Close();
                }
            }


            {
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM TB_Designation order By Desigation_name Asc";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox19.DisplayMember = "Desigation_name";
                    comboBox19.ValueMember = "Designation_Code";
                    comboBox19.DataSource = ds.Tables[0];
                    comboBox19.Enabled = true;
                    con.Close();
                }
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM TB_Catagory";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox18.DisplayMember = "Catagory_Name";
                    comboBox18.ValueMember = "Catagory_Code";
                    comboBox18.DataSource = ds.Tables[0];
                    comboBox18.Enabled = true;
                    con.Close();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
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
                                cmd.CommandText = "Pro_Monthly_Increment_Delete";
                                cmd.CommandType = CommandType.StoredProcedure;
                                exex += cmd.ExecuteNonQuery();
                                con.Close();
                            }
                        }
                    }
                    catch (Exception ab)
                    {
                        con.Close();
                        MessageBox.Show(ab.Message);
                    }
                }
                if (Inc_textBox_ID_no.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_For_Increment where ID_no in(" + Inc_textBox_ID_no.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;

                }
                else
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Monthly_Increment_View", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Department", Inc_comboBox_Department.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section", Inc_C_Section.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line", Inc_comboBox_Line.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation", Inc_comboBox_Designation.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory", Inc_comboBox_Catagory.Text.ToString());
                        cmd.Parameters.AddWithValue("@ID", Inc_textBox_ID_no.Text.ToString());
                        cmd.Parameters.AddWithValue("@status", Inc_comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@Inc_From_Month", Inc_comboBox_Inc_From_Month.SelectedValue.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    row.Cells[Column1.Name].Value = true;
                }
            }
            if (Inc_textBox_Inc_Value.Text != "0" && Inc_comboBox_Incremtn_Type.Text != "Type")
            {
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
                                cmd.CommandText = "Pro_Monthly_Increment";
                                cmd.CommandType = CommandType.StoredProcedure;

                                cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                                cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);

                                cmd.Parameters.Add("@increment_type", SqlDbType.BigInt);
                                cmd.Parameters["@increment_type"].Value = Inc_comboBox_Incremtn_Type.SelectedValue;

                                cmd.Parameters.Add("@increment_Value", SqlDbType.Float);
                                cmd.Parameters["@increment_Value"].Value = Inc_textBox_Inc_Value.Text;

                                cmd.Parameters.Add("@increment_from", SqlDbType.BigInt);
                                cmd.Parameters["@increment_from"].Value = Inc_comboBox_increment_From.SelectedValue;

                                cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime);
                                cmd.Parameters["@efective_Date"].Value = Inc_date_Efective.Text;

                                exex += cmd.ExecuteNonQuery();
                                con.Close();
                            }
                        }
                    }
                    catch (Exception ab)
                    {
                        con.Close();
                        MessageBox.Show(ab.Message);
                    }
                }
                if (Inc_textBox_ID_no.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Increment where Status_Name='Open' and ID_no in(" + Inc_textBox_ID_no.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;
                }
                else
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Monthly_Increment_View_after_increment", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Department", Inc_comboBox_Department.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section", Inc_C_Section.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line", Inc_comboBox_Line.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation", Inc_comboBox_Designation.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory", Inc_comboBox_Catagory.Text.ToString());
                        cmd.Parameters.AddWithValue("@ID", Inc_textBox_ID_no.Text.ToString());
                        cmd.Parameters.AddWithValue("@status", Inc_comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@Inc_From_Month", comboBox_Inc_Promotion.SelectedValue.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView2.DataSource = dt;
                    }
                    con.Close();


                }
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    row.Cells[Column3.Name].Value = true;
                }
            }
            


        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView2.Rows.Count > 0)
            {
                Microsoft.Office.Interop.Excel.ApplicationClass XcelApp = new Microsoft.Office.Interop.Excel.ApplicationClass();
                XcelApp.Application.Workbooks.Add(Type.Missing);
                for (int i = 1; i < dataGridView2.Columns.Count + 1; i++)
                {
                    XcelApp.Cells[1, i] = dataGridView2.Columns[i - 1].HeaderText;
                }
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView2.Columns.Count; j++)
                    {
                        XcelApp.Cells[i + 2, j + 1] = dataGridView2.Rows[i].Cells[j].Value.ToString();
                    }
                }
                XcelApp.Columns.AutoFit();
                XcelApp.Visible = true;
            }
        }

        private void button5_Click(object sender, EventArgs e)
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
                            String sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Monthly_Increment_Confirm";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);

                            cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime);
                            cmd.Parameters["@efective_Date"].Value = Inc_date_Efective.Text;

                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Increment Save Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch (Exception ab)
                {
                    con.Close();
                    MessageBox.Show(ab.Message);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Inc_comboBox_Incremtn_Type.Text == "Fixed")
            {
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM Increment_from where From_type=3";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    Inc_comboBox_increment_From.DisplayMember = "From_name";
                    Inc_comboBox_increment_From.ValueMember = "From_type";
                    Inc_comboBox_increment_From.DataSource = ds.Tables[0];
                    Inc_comboBox_increment_From.Enabled = false;
                    con.Close();
                }
            }
            else
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Increment_from ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                Inc_comboBox_increment_From.DisplayMember = "From_name";
                Inc_comboBox_increment_From.ValueMember = "From_type";
                Inc_comboBox_increment_From.DataSource = ds.Tables[0];
                Inc_comboBox_increment_From.Enabled = true;
                con.Close();
            } 

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox10.Text == "Yes")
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
                    comboBox8.DisplayMember = "Desigation_name";
                    comboBox8.ValueMember = "Designation_Code";
                    comboBox8.DataSource = ds.Tables[0];
                    comboBox8.Enabled = true;
                    con.Close();
                }
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM TB_Catagory";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox7.DisplayMember = "Catagory_Name";
                    comboBox7.ValueMember = "Catagory_Code";
                    comboBox7.DataSource = ds.Tables[0];
                    comboBox7.Enabled = true;
                    con.Close();
                }
            }
            else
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
                    comboBox8.DisplayMember = "Desigation_name";
                    comboBox8.ValueMember = "Designation_Code";
                    comboBox8.DataSource = ds.Tables[0];
                    comboBox8.Enabled = false;
                    con.Close();
                }
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM TB_Catagory";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox7.DisplayMember = "Catagory_Name";
                    comboBox7.ValueMember = "Catagory_Code";
                    comboBox7.DataSource = ds.Tables[0];
                    comboBox7.Enabled = false;
                    con.Close();
                }
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            {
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
                                cmd.CommandText = "Pro_Monthly_Increment_Delete";
                                cmd.CommandType = CommandType.StoredProcedure;
                                exex += cmd.ExecuteNonQuery();
                                con.Close();
                            }
                        }
                    }
                    catch (Exception ab)
                    {
                        con.Close();
                        MessageBox.Show(ab.Message);
                    }
                }
                if (textBox4.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_For_Increment where ID_no in(" + textBox4.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;

                }
                else
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Monthly_Increment_View", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Department", comboBox11.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section", comboBox9.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line", comboBox12.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation", comboBox14.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory", comboBox13.Text.ToString());
                        cmd.Parameters.AddWithValue("@ID", textBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@status", comboBox6.Text.ToString());
                        cmd.Parameters.AddWithValue("@Inc_From_Month", comboBox_Promotion_From_Month.SelectedValue.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();


                }
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    row.Cells[Column1.Name].Value = true;
                }
            }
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
                                String sql = "Select * from HR_PAYROLL_DB";
                                cmd = new SqlCommand(sql, con);
                                cmd.CommandText = "Pro_Monthly_Promotion";
                                cmd.CommandType = CommandType.StoredProcedure;

                                cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                                cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                                cmd.Parameters.Add("@promtion_Types", SqlDbType.VarChar);
                                cmd.Parameters["@promtion_Types"].Value = comboBox10.Text;

                                cmd.Parameters.Add("@promotion_Designation", SqlDbType.BigInt);
                                cmd.Parameters["@promotion_Designation"].Value = comboBox8.SelectedValue;

                                cmd.Parameters.Add("@promotion_Catagory", SqlDbType.BigInt);
                                cmd.Parameters["@promotion_Catagory"].Value = comboBox7.SelectedValue;

                                cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime);
                                cmd.Parameters["@efective_Date"].Value = dateTimePicker4.Text;

                                cmd.Parameters.Add("@New_Department", SqlDbType.BigInt);
                                cmd.Parameters["@New_Department"].Value = comboBox15.SelectedValue;

                                cmd.Parameters.Add("@New_Section", SqlDbType.BigInt);
                                cmd.Parameters["@New_Section"].Value = comboBox5.SelectedValue;

                                cmd.ExecuteNonQuery();
                                con.Close();
                            }
                        }
                        MessageBox.Show("Process Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ab)
                    {
                        con.Close();
                        MessageBox.Show(ab.Message);
                    }
                }
                if (textBox4.Text != "")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "Select * from View_Promotion where ID_no in(" + textBox4.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView2.DataSource = dt;

                }
                else
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Monthly_Promotion_View_after_Promotion", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Department", comboBox11.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section", comboBox9.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line", comboBox12.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation", comboBox14.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory", comboBox13.Text.ToString());
                        cmd.Parameters.AddWithValue("@ID", textBox4.Text.ToString());
                        cmd.Parameters.AddWithValue("@status", comboBox6.Text.ToString());
                        cmd.Parameters.AddWithValue("@Efective_Date", dateTimePicker4.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView2.DataSource = dt;
                    }
                    con.Close();


                }
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    row.Cells[Column3.Name].Value = true;
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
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
                            String sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Monthly_Promotion_Confirm";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime);
                            cmd.Parameters["@efective_Date"].Value = dateTimePicker4.Text;

                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Promotion Save Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch (Exception ab)
                {
                    con.Close();
                    MessageBox.Show(ab.Message);
                }
            }
        }

        private void comboBox21_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox10_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox10.Text == "Yes")
            {
                comboBox7.Enabled = true;
                comboBox8.Enabled = true;
            }
            else
            {
                comboBox7.Enabled = false;
                comboBox8.Enabled = false;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (dataGridView2.Rows.Count > 0)
            {
                Microsoft.Office.Interop.Excel.ApplicationClass XcelApp = new Microsoft.Office.Interop.Excel.ApplicationClass();
                XcelApp.Application.Workbooks.Add(Type.Missing);
                for (int i = 1; i < dataGridView2.Columns.Count + 1; i++)
                {
                    XcelApp.Cells[1, i] = dataGridView2.Columns[i - 1].HeaderText;
                }
                for (int i = 0; i < dataGridView2.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView2.Columns.Count; j++)
                    {
                        XcelApp.Cells[i + 2, j + 1] = dataGridView2.Rows[i].Cells[j].Value.ToString();
                    }
                }
                XcelApp.Columns.AutoFit();
                XcelApp.Visible = true;
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            {
                {
                    //================Delete Tampawory data 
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
                                    cmd.CommandText = "Pro_Monthly_Increment_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    exex += cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ab)
                        {
                            con.Close();
                            MessageBox.Show(ab.Message);
                        }
                    }
                    //============Search Increment Listed Employee===================
                    if (textBox6.Text != "")
                    {
                        DataTable dt = null;
                        dt = new DataTable();
                        con = conn.openConnection();
                        string query = "Select * from View_For_Increment where ID_no in(" + textBox6.Text + ")";
                        SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                        adpt.Fill(dt);
                        con.Close();
                        dataGridView1.DataSource = dt;

                    }
                    else
                    {
                        con = conn.openConnection();
                        {
                            SqlCommand cmd = new SqlCommand("Pro_Monthly_Increment_View", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Department", comboBox22.Text.ToString());
                            cmd.Parameters.AddWithValue("@Section", comboBox20.Text.ToString());
                            cmd.Parameters.AddWithValue("@Line", comboBox23.Text.ToString());
                            cmd.Parameters.AddWithValue("@Designation", comboBox25.Text.ToString());
                            cmd.Parameters.AddWithValue("@Catagory", comboBox24.Text.ToString());
                            cmd.Parameters.AddWithValue("@ID", textBox6.Text.ToString());
                            cmd.Parameters.AddWithValue("@status", comboBox17.Text.ToString());
                            cmd.Parameters.AddWithValue("@from_Date", comboBox_Inc_Promotion.SelectedValue.ToString());
                            DataTable dt = new DataTable();
                            dt.Load(cmd.ExecuteReader());
                            dataGridView1.DataSource = dt;
                        }
                        con.Close();


                    }
                    //========== Select Increment Listed Employee
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        row.Cells[Column1.Name].Value = true;
                    }
                    //========== Tempuary Process Increment Listed Employee
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from HR_PAYROLL_DB";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Monthly_Promotion_With_Increment";
                                    cmd.CommandType = CommandType.StoredProcedure;

                                    cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                                    cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                                    cmd.Parameters.Add("@increment_type", SqlDbType.BigInt);
                                    cmd.Parameters["@increment_type"].Value = comboBox26.SelectedValue;

                                    cmd.Parameters.Add("@increment_Value", SqlDbType.Float);
                                    cmd.Parameters["@increment_Value"].Value = textBox5.Text;

                                    cmd.Parameters.Add("@increment_from", SqlDbType.BigInt);
                                    cmd.Parameters["@increment_from"].Value = comboBox27.SelectedValue;

                                    cmd.Parameters.Add("@promtion_Types", SqlDbType.VarChar);
                                    cmd.Parameters["@promtion_Types"].Value = comboBox21.Text;

                                    cmd.Parameters.Add("@promotion_Designation", SqlDbType.BigInt);
                                    cmd.Parameters["@promotion_Designation"].Value = comboBox19.SelectedValue;

                                    cmd.Parameters.Add("@promotion_Catagory", SqlDbType.BigInt);
                                    cmd.Parameters["@promotion_Catagory"].Value = comboBox18.SelectedValue;

                                    cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime);
                                    cmd.Parameters["@efective_Date"].Value = dateTimePicker6.Text;

                                    cmd.Parameters.Add("@New_Department", SqlDbType.BigInt);
                                    cmd.Parameters["@New_Department"].Value = comboBox4.SelectedValue;

                                    cmd.Parameters.Add("@New_Section", SqlDbType.BigInt);
                                    cmd.Parameters["@New_Section"].Value = comboBox3.SelectedValue;

                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }

                        }
                        catch (Exception ab)
                        {
                            con.Close();
                            MessageBox.Show(ab.Message);
                        }
                    }
                    //============After Process Listed Employee View & Select===================
                    {
                        DataTable dt = null;
                        dt = new DataTable();
                        con = conn.openConnection();
                        string query = "Select * from View_Promotion where Efective_Date='" + dateTimePicker6.Text + "' and ID_no  in(" + textBox6.Text + ")";
                        SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                        adpt.Fill(dt);
                        con.Close();
                        dataGridView2.DataSource = dt;
                    }
                    foreach (DataGridViewRow row in dataGridView2.Rows)
                    {
                        row.Cells[Column3.Name].Value = true;
                    }
                }



            }
        }

        private void comboBox26_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox26.Text == "Fixed")
            {
                {
                    con = conn.openConnection();
                    string Cmd = "SELECT * FROM Increment_from where From_type=3";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox27.DisplayMember = "From_name";
                    comboBox27.ValueMember = "From_type";
                    comboBox27.DataSource = ds.Tables[0];
                    comboBox27.Enabled = false;
                    con.Close();
                }
            }
            else
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Increment_from ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox27.DisplayMember = "From_name";
                comboBox27.ValueMember = "From_type";
                comboBox27.DataSource = ds.Tables[0];
                comboBox27.Enabled = true;
                con.Close();
            } 
        }

        private void button11_Click(object sender, EventArgs e)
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
                            String sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_Monthly_Promotion_Confirm";
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime);
                            cmd.Parameters["@efective_Date"].Value = dateTimePicker6.Text;

                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    MessageBox.Show("Promotion and Increment Save Successful", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch (Exception ab)
                {
                    con.Close();
                    MessageBox.Show(ab.Message);
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (Inc_textBox_ID_no.Text.Length <0)
            {
                label23.ForeColor = Color.Red;
            }
            else
            {
                label23.ForeColor = Color.Black;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            prm = " and Efective_Date ='" + Inc_date_Efective.Text + "' and Increment_Name='Increment' and [Increment_Status]=1";
            reportName = "Increment_List";
            Increment_Sheet_View rptview = new Increment_Sheet_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            prm = " and Efective_Date ='" + dateTimePicker6.Text + "'and Increment_Name='Promotion and Increment' and [Promotion_Status]=1 and [Increment_Status]=1";
            reportName = "Increment_Promotion_List";
            Increment_Sheet_View rptview = new Increment_Sheet_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            prm = " and Efective_Date ='" + dateTimePicker4.Text + "' and Increment_Name='Promotion' and [Promotion_Status]=1 and From_Code=10 and User_ID='" + label44.Text + "'";
            reportName = "Promotion_List";
            Increment_Sheet_View rptview = new Increment_Sheet_View();
            rptview.Show();
            rptview.WindowState = FormWindowState.Maximized;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (Inc_textBox_ID_no.Text != "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "Select * from View_Increment where Status_Name='Pending' and ID_no in(" + Inc_textBox_ID_no.Text + ")";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
            else
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Monthly_Increment_View_after_increment_Seve", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Department", Inc_comboBox_Department.Text.ToString());
                    cmd.Parameters.AddWithValue("@Section", Inc_C_Section.Text.ToString());
                    cmd.Parameters.AddWithValue("@Line", Inc_comboBox_Line.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation", Inc_comboBox_Designation.Text.ToString());
                    cmd.Parameters.AddWithValue("@Catagory", Inc_comboBox_Catagory.Text.ToString());
                    cmd.Parameters.AddWithValue("@ID", Inc_textBox_ID_no.Text.ToString());
                    cmd.Parameters.AddWithValue("@status", Inc_comboBox_Resign_Status.Text.ToString());
                    cmd.Parameters.AddWithValue("@Inc_From_Month", comboBox_Inc_Promotion.SelectedValue.ToString());
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView2.DataSource = dt;
                }
                con.Close();


            }
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[Column3.Name].Value = true;
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[Column3.Name].Value = true;
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                row.Cells[Column3.Name].Value = false;
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        //string s = Convert.ToString(row.Cells[0].Value);
                        //if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_Delete_New";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label44.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label42.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            //===============================Select Employee==================================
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
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_ID_New2";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);

                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label44.Text;

                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label42.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            {
                prm = " and Efective_Date ='" + Inc_date_Efective.Text + "' and Increment_Name='Increment' and [Increment_Status]=0 and From_Code=10 and User_ID='" + label44 .Text+ "'";
                reportName = "Increment_List_open";
                Increment_Sheet_View rptview = new Increment_Sheet_View();
                rptview.Show();
                rptview.WindowState = FormWindowState.Maximized;
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {

        }

        private void Inc_comboBox_Designation_Click(object sender, EventArgs e)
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
                Inc_comboBox_Designation.DisplayMember = "Desigation_name";
                Inc_comboBox_Designation.ValueMember = "Designation_Code";
                Inc_comboBox_Designation.DataSource = ds.Tables[0];
                Inc_comboBox_Designation.Enabled = true;
                con.Close();
            }
        }

        private void Inc_comboBox_Department_Click(object sender, EventArgs e)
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
                Inc_comboBox_Department.DisplayMember = "Department_Name";
                Inc_comboBox_Department.ValueMember = "Department_Code";
                Inc_comboBox_Department.DataSource = ds.Tables[0];
                Inc_comboBox_Department.Enabled = true;
                con.Close();
            }
        }

        private void Inc_C_Section_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Section";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                Inc_C_Section.DisplayMember = "Section_Name";
                Inc_C_Section.ValueMember = "Section_Code";
                Inc_C_Section.DataSource = ds.Tables[0];
                Inc_C_Section.Enabled = true;
                con.Close();
            }
        }

        private void Inc_comboBox_Line_Click(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM TB_Line";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                Inc_comboBox_Line.DisplayMember = "Line_Name";
                Inc_comboBox_Line.ValueMember = "Line_Code";
                Inc_comboBox_Line.DataSource = ds.Tables[0];
                Inc_comboBox_Line.Enabled = true;
                con.Close();
            }
        }

        private void button20_Click_1(object sender, EventArgs e)
        {
            {
                try
                {
                    int exex = 0;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        //string s = Convert.ToString(row.Cells[0].Value);
                        //if (s == "True")
                        {
                            con = conn.openConnection();
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_Delete_New";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label44.Text;
                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label42.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            //===============================Select Employee==================================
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
                            String sql = "Select * from Schooldb";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandText = "Pro_z_Test_ID_New2";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = (row.Cells[1].Value);

                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label44.Text;

                            cmd.Parameters.Add("@Form_Code", SqlDbType.BigInt);
                            cmd.Parameters["@Form_Code"].Value = label42.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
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
                string query = "Select * from View_Increment_Promotion where Increment_Name ='Promotion and Increment' and Status_Name='Pending'";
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
                prm = " and Efective_Date ='" + dateTimePicker6.Text + "' and Increment_Name='Promotion and Increment' and [Increment_Status]=1 and From_Code=10 and User_ID='" + label44.Text + "'";
                reportName = "Increment_Promotion_List";
                Increment_Sheet_View rptview = new Increment_Sheet_View();
                rptview.Show();
                rptview.WindowState = FormWindowState.Maximized;
            }
        }
    }
}
