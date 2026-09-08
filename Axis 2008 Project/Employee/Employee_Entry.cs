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
using System.Drawing.Imaging;
using System.IO;
using System.Resources;

namespace TechDefenderSbd_HRM.Employee
{
    public partial class Employee_Entry : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Employee_Entry(string user)
        {
            InitializeComponent();
            label43.Text = user;
        }
        MemoryStream ms;
        
        void conv_photo()
        {
            if (picture_Emp.Image != null)
            {
                ms = new MemoryStream();
                picture_Emp.Image.Save(ms, ImageFormat.Jpeg);
                byte[] photo_aray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(photo_aray, 0, photo_aray.Length);
                cmd.Parameters.AddWithValue("@photo", photo_aray);
            }
        }

        private void Employee_Entry_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            
            if (comboBox_Bank.Text == "Yes")
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM Bank_Information";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Bank_name.DisplayMember = "Bank_Name";
                comboBox_Bank_name.ValueMember = "Bank_Code";
                comboBox_Bank_name.DataSource = ds.Tables[0];
                comboBox_Bank_name.Enabled = true;
                con.Close();
            }
            {
                con = Bip.openConnection();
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
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Weekly_Off";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Week_off.DisplayMember = "Weekly_Name";
                comboBox_Week_off.ValueMember = "Weekly_Off_Code";
                comboBox_Week_off.DataSource = ds.Tables[0];
                comboBox_Week_off.Enabled = true;
                con.Close();
            }
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Floor";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Floor.DisplayMember = "Floor_Name";
                comboBox_Floor.ValueMember = "Foor_code";
                comboBox_Floor.DataSource = ds.Tables[0];
                comboBox_Floor.Enabled = true;
                con.Close();
            }
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM Payment_Type";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Pay_Type_Name";
                comboBox2.ValueMember = "Pay_Type_ID";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Shift order by Shift_Name asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Shift.DisplayMember = "Shift_Name";
                comboBox_Shift.ValueMember = "Shift_Code";
                comboBox_Shift.DataSource = ds.Tables[0];
                comboBox_Shift.Enabled = true;
                con.Close();
            }
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Designation order by Desigation_name asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Designation.DisplayMember = "Desigation_name";
                comboBox_Designation.ValueMember = "Designation_Code";
                comboBox_Designation.DataSource = ds.Tables[0];
                comboBox_Designation.Enabled = true;
                con.Close();
            }
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Line order By Line_Name asc";// where Section_Code='" + Section .SelectedValue+ "'";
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
            
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Section order By Section_Name asc";// where Department_Code='" + comboBox_Department.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Section.DisplayMember = "Section_Name";
                comboBox_Section.ValueMember = "Section_Code";
                comboBox_Section.DataSource = ds.Tables[0];
                comboBox_Section.Enabled = true;
                con.Close();
            }
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Company ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_company.DisplayMember = "Company_Name";
                comboBox_company.ValueMember = "Company_Code";
                comboBox_company.DataSource = ds.Tables[0];
                comboBox_company.Enabled = true;
                con.Close();
            }
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Branch ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Branch.DisplayMember = "Branch_Name";
                comboBox_Branch.ValueMember = "Branch_Code";
                comboBox_Branch.DataSource = ds.Tables[0];
                comboBox_Branch.Enabled = true;
                con.Close();
            }
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Department order By Department_Name asc";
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

        private void comboBox_Branch_Click(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Branch ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Branch.DisplayMember = "Branch_Name";
                comboBox_Branch.ValueMember = "Branch_Code";
                comboBox_Branch.DataSource = ds.Tables[0];
                comboBox_Branch.Enabled = true;
                con.Close();
            }
        }

        private void comboBox_Department_Click(object sender, EventArgs e)
        {
            //{
            //    con = Bip.openConnection();
            //    string Cmd = "SELECT * FROM TB_Department order By Department_Name asc";
            //    SqlCommand cmd = new SqlCommand(Cmd, con);
            //    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
            //    DataSet ds = new DataSet();
            //    da.Fill(ds);
            //    cmd.ExecuteNonQuery();
            //    con.Close();
            //    comboBox_Department.DisplayMember = "Department_Name";
            //    comboBox_Department.ValueMember = "Department_Code";
            //    comboBox_Department.DataSource = ds.Tables[0];
            //    comboBox_Department.Enabled = true;
            //    con.Close();
            //}
        }

        private void comboBox_Section_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox_Line_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox_Designation_Click(object sender, EventArgs e)
        {
           
        }

        private void comboBox_Catagory_Click(object sender, EventArgs e)
        {

        }

        private void comboBox_Shift_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox_Floor_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox_Week_off_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox_Designation_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBox_Catagory_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    string sql = "Select * from Employee_View_By_Code where ID_no='" + textBox_ID.Text + "'";
                    con = Bip.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader != null && reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox_Emp_no.Text = reader[0].ToString();
                            }
                        }
                        else
                        {
                            textBox_Emp_no.Text = string.Empty;
                        }

                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            if (textBox_Emp_no.Text == "")
            {
                if (textBox_ID.Text == "")
                {
                    MessageBox.Show("Please ID No.", "Techdefednders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (textBox_Name.Text == "")
                {
                    MessageBox.Show("Please Check Your English.", "Techdefednders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (textBox_Bangla_Name.Text == "")
                {
                    MessageBox.Show("Please Check Your Bangla Name.", "Techdefednders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Pro_Employee_Entry";
                        //====================Employee Basic Table Start=======================
                        cmd.Parameters.AddWithValue("@emp_no", textBox_Emp_no.Text.ToString());
                        cmd.Parameters.AddWithValue("@Emp_ID", textBox_ID.Text.ToString());
                        cmd.Parameters.AddWithValue("@Name", textBox_Name.Text.ToString());
                        cmd.Parameters.AddWithValue("@Bangal_Name", textBox_Bangla_Name.Text.ToString());
                        cmd.Parameters.AddWithValue("@Joining_Date", date_Joining.Text.ToString());
                        cmd.Parameters.AddWithValue("@Probation_End_Time", date_Probationary.Text.ToString());
                        cmd.Parameters.AddWithValue("@Compani_Name", comboBox_company.Text.ToString());
                        cmd.Parameters.AddWithValue("@Branch_Name", comboBox_Branch.Text.ToString());
                        cmd.Parameters.AddWithValue("@Department_Name", comboBox_Department.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section_name", comboBox_Section.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line_Name", comboBox_Line.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation_Name", comboBox_Designation.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory_Name", comboBox_Catagory.Text.ToString());
                        cmd.Parameters.AddWithValue("@Shift_Name", comboBox_Shift.Text.ToString());
                        cmd.Parameters.AddWithValue("@Floor_Name", comboBox_Floor.Text.ToString());
                        cmd.Parameters.AddWithValue("@Weekly_off_Day", comboBox_Week_off.Text.ToString());
                        cmd.Parameters.AddWithValue("@Gross_Salary", textBox_Gross_Salary.Text.ToString());
                        cmd.Parameters.AddWithValue("@Entry", label43.Text.ToString());
                        cmd.Parameters.AddWithValue("@Brackdown_policy", comboBox_Brack_Down.Text.ToString());
                        cmd.Parameters.AddWithValue("@MR", comboBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Bank_Holder", comboBox_Bank.Text.ToString());
                        cmd.Parameters.AddWithValue("@Bank_Name", comboBox_Bank_name.Text.ToString());
                        cmd.Parameters.AddWithValue("@A_C_No", textBox_Bank_A_C.Text.ToString());
                        cmd.Parameters.AddWithValue("@Tex_Holder", comboBox_Tex.Text.ToString());
                        cmd.Parameters.AddWithValue("@Tex_Amount", textBox_Tax_Amount.Text.ToString());
                        cmd.Parameters.AddWithValue("@Operation_mood", button3.Text.ToString());
                        cmd.Parameters.AddWithValue("@Blood_Group", comboBox_Blood_Group.Text.ToString());

                        cmd.Parameters.AddWithValue("@Pay_Type_Name", comboBox2.Text.ToString());
                        cmd.Parameters.AddWithValue("@Bank_Gross", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Cash_Gross", textBox2.Text.ToString());
                        ////====================Employee Official Information Table Start=======================
                        cmd.ExecuteNonQuery();
                        con.Close();
                        MessageBox.Show("Save Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception ex)
                    {
                        con.Close();
                        MessageBox.Show(ex.ToString());
                    }
                    {
                        cmd = new SqlCommand("update Emp_Photo set  photo=@photo where emp_no=" + textBox_ID.Text, con);
                        conv_photo();
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        int n = cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("This employee al-ready exist in database. Please check your employee ID No.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }            
        }

        private void button1_Click(object sender, EventArgs e)
        {


            {
                try
                {
                    string sql = "Select * from Employee_View_By_Code where ID_no='" + textBox_ID.Text + "'";
                    con = Bip.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader != null && reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox_Emp_no.Text = reader[0].ToString();
                                textBox_ID.Text = reader[1].ToString();
                                comboBox1.Text = reader[2].ToString();
                                textBox_Name.Text = reader[3].ToString();
                                textBox_Bangla_Name.Text = reader[4].ToString();
                                date_Joining.Text = reader[5].ToString();
                                date_Probationary.Text = reader[6].ToString();
                                comboBox_Brack_Down.Text = reader[7].ToString();
                                textBox_Gross_Salary.Text = reader[8].ToString();
                                comboBox_company.Text = reader[9].ToString();
                                comboBox_Branch.Text = reader[10].ToString();
                                comboBox_Department.Text = reader[11].ToString();
                                comboBox_Section.Text = reader[12].ToString();
                                comboBox_Line.Text = reader[13].ToString();
                                comboBox_Designation.Text = reader[14].ToString();
                                comboBox_Catagory.Text = reader[15].ToString();
                                comboBox_Shift.Text = reader[16].ToString();
                                comboBox_Floor.Text = reader[17].ToString();
                                comboBox_Week_off.Text = reader[18].ToString();
                                comboBox_Tex.Text = reader[19].ToString();
                                textBox_Tax_Amount.Text = reader[20].ToString();
                                comboBox_Bank.Text = reader[21].ToString();
                                comboBox_Bank_name.Text = reader[22].ToString();
                                textBox_Bank_A_C.Text = reader[23].ToString();
                                label68.Text = "Data entry or update by: " + reader[24].ToString();
                                label71.Text = reader[25].ToString();
                                dateTimePicker1.Text = reader[26].ToString();
                                label14.Text = reader[28].ToString();
                                comboBox_Blood_Group.Text = reader[32].ToString();
                                comboBox2.Text = reader[34].ToString();
                                textBox1.Text = reader[35].ToString();
                                textBox2.Text = reader[36].ToString();
                            }
                        }
                        else
                        {
                            MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            textBox_Emp_no.Text = string.Empty;
                            textBox_ID.Text = string.Empty;
                            textBox_Name.Text = string.Empty;
                            textBox_Bangla_Name.Text = string.Empty;
                            date_Joining.Text = string.Empty;
                            date_Probationary.Text = string.Empty;
                            comboBox_Department.Text = "Select";
                            comboBox_Section.Text = "Select";
                            comboBox_Line.Text = "Select";
                            comboBox_Designation.Text = "Select";
                            comboBox_Catagory.Text = "Select";
                            comboBox_Floor.Text = "Select";
                            comboBox_Week_off.Text = "Friday";
                            textBox_Gross_Salary.Text = string.Empty;
                            comboBox_Work_Type.Text = string.Empty;
                            comboBox_Brack_Down.Text = "";
                            label71.Text = string.Empty;
                            comboBox1.Text = string.Empty;
                            dateTimePicker1.Text = string.Empty;
                            label14.Text = string.Empty;
                            comboBox_Blood_Group.Text = string.Empty;
                            comboBox2.Text = string.Empty;
                            textBox1.Text = string.Empty;
                            textBox2.Text = string.Empty;
                        }

                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            
            if (textBox_ID.Text != "")
            {
                try
                {
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();

                    cmd = new SqlCommand("SELECT * FROM Emp_Photo WHERE Emp_no = @EmpNo", con);
                    cmd.Parameters.AddWithValue("@EmpNo", textBox_ID.Text);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Rows[0]["Photo"] != DBNull.Value && ds.Tables[0].Rows[0]["Photo"] != null)
                        {
                            MemoryStream ms = new MemoryStream((byte[])ds.Tables[0].Rows[0]["Photo"]);
                            picture_Emp.Image = new Bitmap(ms);
                        }
                        else
                        {
                            picture_Emp.Image = null; // ছবি নেই, ফাঁকা থাকবে
                        }
                    }
                    else
                    {
                        picture_Emp.Image = null; // Record নেই, ফাঁকা থাকবে
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }
            else
            {
                picture_Emp.Image = null; // TextBox ফাঁকা হলে ছবি ক্লিয়ার
            }
            {
                if (label71.Text == "Active")
                {
                    dateTimePicker1.Visible = false;
                    label18.Visible = false;
                }
                else
                {
                    dateTimePicker1.Visible = true;
                    label18.Visible = true;
                }
            }
            if (label14.Text == "1")
            {
                textBox_Emp_no.Enabled = false;
                //textBox_ID.Enabled = false;
                textBox_Name.Enabled = false;
                textBox_Bangla_Name.Enabled = false;
                date_Joining.Enabled = false;
                date_Probationary.Enabled = false;
                comboBox_company.Enabled = false;
                comboBox_Branch.Enabled = false;
                comboBox_Department.Enabled = false;
                comboBox_Section.Enabled = false;
                comboBox_Line.Enabled = false;
                comboBox_Designation.Enabled = false;
                comboBox_Catagory.Enabled = false;
                comboBox_Shift.Enabled = false;
                comboBox_Floor.Enabled = false;
                comboBox_Week_off.Enabled = false;
                textBox_Gross_Salary.Enabled = false;
                comboBox_Tex.Enabled = false;
                textBox_Tax_Amount.Enabled = false;
                comboBox_Bank.Enabled = false;
                comboBox_Bank_name.Enabled = false;
                textBox_Bank_A_C.Enabled = false;
                comboBox_Work_Type.Enabled = false;
                comboBox_Brack_Down.Enabled = false;
                comboBox1.Enabled = false;
                dateTimePicker1.Enabled = false;
                button7.Enabled = false;
                button3.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
                comboBox_Blood_Group.Enabled = false;
                textBox1.Enabled = false;
                textBox2.Enabled = false;
            }
            else
            {
                textBox_Emp_no.Enabled = true;
                textBox_ID.Enabled = true;
                textBox_Name.Enabled = true;
                textBox_Bangla_Name.Enabled = true;
                date_Joining.Enabled = true;
                date_Probationary.Enabled = true;
                comboBox_company.Enabled = true;
                comboBox_Branch.Enabled = true;
                comboBox_Department.Enabled = true;
                comboBox_Section.Enabled = true;
                comboBox_Line.Enabled = true;
                comboBox_Designation.Enabled = true;
                comboBox_Catagory.Enabled = true;
                comboBox_Shift.Enabled = true;
                comboBox_Floor.Enabled = true;
                comboBox_Week_off.Enabled = true;
                textBox_Gross_Salary.Enabled = true;
                comboBox_Tex.Enabled = true;
                textBox_Tax_Amount.Enabled = true;
                comboBox_Bank.Enabled = true;
                comboBox_Bank_name.Enabled = true;
                textBox_Bank_A_C.Enabled = true;
                comboBox_Work_Type.Enabled = true;
                comboBox_Brack_Down.Enabled = true;
                comboBox1.Enabled = true;
                dateTimePicker1.Enabled = true;
                button7.Enabled = true;
                button3.Enabled = true;
                button5.Enabled = true;
                button6.Enabled = true;
                comboBox_Blood_Group.Enabled = true;
                textBox1.Enabled = true;
                textBox2.Enabled = true;
            }
        }

        private void textBox_ID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                {
                    try
                    {
                        string sql = "Select * from Employee_View_By_Code where ID_no='" + textBox_ID.Text + "'";
                        con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader != null && reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_Emp_no.Text = reader[0].ToString();
                                    textBox_ID.Text = reader[1].ToString();
                                    comboBox1.Text = reader[2].ToString();
                                    textBox_Name.Text = reader[3].ToString();
                                    textBox_Bangla_Name.Text = reader[4].ToString();
                                    date_Joining.Text = reader[5].ToString();
                                    date_Probationary.Text = reader[6].ToString();
                                    comboBox_Brack_Down.Text = reader[7].ToString();
                                    textBox_Gross_Salary.Text = reader[8].ToString();
                                    comboBox_company.Text = reader[9].ToString();
                                    comboBox_Branch.Text = reader[10].ToString();
                                    comboBox_Department.Text = reader[11].ToString();
                                    comboBox_Section.Text = reader[12].ToString();
                                    comboBox_Line.Text = reader[13].ToString();
                                    comboBox_Designation.Text = reader[14].ToString();
                                    comboBox_Catagory.Text = reader[15].ToString();
                                    comboBox_Shift.Text = reader[16].ToString();
                                    comboBox_Floor.Text = reader[17].ToString();
                                    comboBox_Week_off.Text = reader[18].ToString();
                                    comboBox_Tex.Text = reader[19].ToString();
                                    textBox_Tax_Amount.Text = reader[20].ToString();
                                    comboBox_Bank.Text = reader[21].ToString();
                                    comboBox_Bank_name.Text = reader[22].ToString();
                                    textBox_Bank_A_C.Text = reader[23].ToString();
                                    label68.Text = "Data entry or update by: " + reader[24].ToString();
                                    label71.Text = reader[25].ToString();
                                    dateTimePicker1.Text = reader[26].ToString();
                                    label14.Text = reader[28].ToString();
                                    comboBox_Blood_Group.Text = reader[32].ToString();
                                    comboBox2.Text = reader[34].ToString();
                                    textBox1.Text = reader[35].ToString();
                                    textBox2.Text = reader[36].ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                textBox_Emp_no.Text = string.Empty;
                                textBox_ID.Text = string.Empty;
                                textBox_Name.Text = string.Empty;
                                textBox_Bangla_Name.Text = string.Empty;
                                date_Joining.Text = string.Empty;
                                date_Probationary.Text = string.Empty;
                                comboBox_Department.Text = "Select";
                                comboBox_Section.Text = "Select";
                                comboBox_Line.Text = "Select";
                                comboBox_Designation.Text = "Select";
                                comboBox_Catagory.Text = "Select";
                                comboBox_Floor.Text = "Select";
                                comboBox_Week_off.Text = "Friday";
                                textBox_Gross_Salary.Text = string.Empty;
                                comboBox_Work_Type.Text = string.Empty;
                                comboBox_Brack_Down.Text = "";
                                label71.Text = string.Empty;
                                comboBox1.Text = string.Empty;
                                dateTimePicker1.Text = string.Empty;
                                label14.Text = string.Empty;
                                comboBox_Blood_Group.Text = string.Empty;
                                comboBox2.Text = string.Empty;
                                textBox1.Text = string.Empty;
                                textBox2.Text = string.Empty;
                            }

                        }

                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                //if (textBox_ID.Text != "")
                //{
                //    con = Bip.openConnection();
                //    {
                //        cmd = new SqlCommand("select * from Emp_Photo where Emp_no='" + textBox_ID.Text + "'", con);
                //        SqlDataAdapter da = new SqlDataAdapter(cmd);
                //        DataSet ds = new DataSet();
                //        da.Fill(ds);
                //        if (ds.Tables[0].Rows.Count > 0)
                //        {
                //            MemoryStream ms = new MemoryStream((byte[])ds.Tables[0].Rows[0]["Photo"]);
                //            picture_Emp.Image = new Bitmap(ms);
                //        }
                //        else
                //        {
                //            //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                //        }
                //    }
                //    con.Close();
                //}
                if (textBox_ID.Text != "")
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();

                        cmd = new SqlCommand("SELECT * FROM Emp_Photo WHERE Emp_no = @EmpNo", con);
                        cmd.Parameters.AddWithValue("@EmpNo", textBox_ID.Text);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            if (ds.Tables[0].Rows[0]["Photo"] != DBNull.Value && ds.Tables[0].Rows[0]["Photo"] != null)
                            {
                                MemoryStream ms = new MemoryStream((byte[])ds.Tables[0].Rows[0]["Photo"]);
                                picture_Emp.Image = new Bitmap(ms);
                            }
                            else
                            {
                                picture_Emp.Image = null; // ছবি নেই, ফাঁকা থাকবে
                            }
                        }
                        else
                        {
                            picture_Emp.Image = null; // Record নেই, ফাঁকা থাকবে
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        if (con.State == ConnectionState.Open)
                            con.Close();
                    }
                }
                else
                {
                    picture_Emp.Image = null; // TextBox ফাঁকা হলে ছবি ক্লিয়ার
                }
                {
                    if (label71.Text == "Active")
                    {
                        dateTimePicker1.Visible = false;
                        label18.Visible = false;
                    }
                    else
                    {
                        dateTimePicker1.Visible = true;
                        label18.Visible = true;
                    }
                }
                if (label14.Text == "1")
                {
                    textBox_Emp_no.Enabled = false;
                    //textBox_ID.Enabled = false;
                    textBox_Name.Enabled = false;
                    textBox_Bangla_Name.Enabled = false;
                    date_Joining.Enabled = false;
                    date_Probationary.Enabled = false;
                    comboBox_company.Enabled = false;
                    comboBox_Branch.Enabled = false;
                    comboBox_Department.Enabled = false;
                    comboBox_Section.Enabled = false;
                    comboBox_Line.Enabled = false;
                    comboBox_Designation.Enabled = false;
                    comboBox_Catagory.Enabled = false;
                    comboBox_Shift.Enabled = false;
                    comboBox_Floor.Enabled = false;
                    comboBox_Week_off.Enabled = false;
                    textBox_Gross_Salary.Enabled = false;
                    comboBox_Tex.Enabled = false;
                    textBox_Tax_Amount.Enabled = false;
                    comboBox_Bank.Enabled = false;
                    comboBox_Bank_name.Enabled = false;
                    textBox_Bank_A_C.Enabled = false;
                    comboBox_Work_Type.Enabled = false;
                    comboBox_Brack_Down.Enabled = false;
                    comboBox1.Enabled = false;
                    dateTimePicker1.Enabled = false;
                    button7.Enabled = false;
                    button3.Enabled = false;
                    button5.Enabled = false;
                    button6.Enabled = false;
                    comboBox_Blood_Group.Enabled = false;
                    textBox1.Enabled = false;
                    textBox2.Enabled = false;
                }
                else
                {
                    textBox_Emp_no.Enabled = true;
                    textBox_ID.Enabled = true;
                    textBox_Name.Enabled = true;
                    textBox_Bangla_Name.Enabled = true;
                    date_Joining.Enabled = true;
                    date_Probationary.Enabled = true;
                    comboBox_company.Enabled = true;
                    comboBox_Branch.Enabled = true;
                    comboBox_Department.Enabled = true;
                    comboBox_Section.Enabled = true;
                    comboBox_Line.Enabled = true;
                    comboBox_Designation.Enabled = true;
                    comboBox_Catagory.Enabled = true;
                    comboBox_Shift.Enabled = true;
                    comboBox_Floor.Enabled = true;
                    comboBox_Week_off.Enabled = true;
                    textBox_Gross_Salary.Enabled = true;
                    comboBox_Tex.Enabled = true;
                    textBox_Tax_Amount.Enabled = true;
                    comboBox_Bank.Enabled = true;
                    comboBox_Bank_name.Enabled = true;
                    textBox_Bank_A_C.Enabled = true;
                    comboBox_Work_Type.Enabled = true;
                    comboBox_Brack_Down.Enabled = true;
                    comboBox1.Enabled = true;
                    dateTimePicker1.Enabled = true;
                    button7.Enabled = true;
                    button3.Enabled = true;
                    button5.Enabled = true;
                    button6.Enabled = true;
                    comboBox_Blood_Group.Enabled = true;
                    textBox1.Enabled = true;
                    textBox2.Enabled = true;
                }
            }
        }

        private void picture_Emp_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            picture_Emp.Image = Properties.Resources.Screenshot_3;
            textBox_Emp_no.Text = string.Empty;
            textBox_ID.Text = string.Empty;
            textBox_Name.Text = string.Empty;
            textBox_Bangla_Name.Text = string.Empty;
            date_Joining.Text = string.Empty;


            date_Probationary.Text = string.Empty;
            comboBox_Department.Text = "Select";
            comboBox_Section.Text = "Select";
            comboBox_Line.Text = "Select";
            comboBox_Designation.Text = "Select";
            comboBox_Catagory.Text = "Non Management";
            comboBox_Floor.Text = "Select";
            comboBox_Week_off.Text = "Friday";
            comboBox_Shift.Text = "General W/PS";
            textBox_Gross_Salary.Text = string.Empty;
            comboBox_Work_Type.Text = string.Empty;
            comboBox_Brack_Down.Text = "";
            label71.Text = string.Empty;
            comboBox1.Text = string.Empty;
            comboBox_Bank.Text = "No";
            textBox_Bank_A_C.Text = string.Empty;
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM Bank_Information";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Bank_name.DisplayMember = "Bank_Name";
                comboBox_Bank_name.ValueMember = "Bank_Code";
                comboBox_Bank_name.DataSource = ds.Tables[0];
                comboBox_Bank_name.Enabled = true;
                con.Close();
            }
            {
                textBox_Emp_no.Enabled = true;
                textBox_ID.Enabled = true;
                textBox_Name.Enabled = true;
                textBox_Bangla_Name.Enabled = true;
                date_Joining.Enabled = true;
                date_Probationary.Enabled = true;
                comboBox_company.Enabled = true;
                comboBox_Branch.Enabled = true;
                comboBox_Department.Enabled = true;
                comboBox_Section.Enabled = true;
                comboBox_Line.Enabled = true;
                comboBox_Designation.Enabled = true;
                comboBox_Catagory.Enabled = true;
                comboBox_Shift.Enabled = true;
                comboBox_Floor.Enabled = true;
                comboBox_Week_off.Enabled = true;
                textBox_Gross_Salary.Enabled = true;
                comboBox_Tex.Enabled = true;
                textBox_Tax_Amount.Enabled = true;
                comboBox_Bank.Enabled = true;
                comboBox_Bank_name.Enabled = true;
                textBox_Bank_A_C.Enabled = true;
                comboBox_Work_Type.Enabled = true;
                comboBox_Brack_Down.Enabled = true;
                label71.Enabled = true;
                comboBox1.Enabled = true;
                dateTimePicker1.Enabled = true;
                button7.Enabled = true;
                button3.Enabled = true;
                button5.Enabled = true;
                button6.Enabled = true;

                textBox1.Enabled = true;
                textBox2.Enabled = true;
            }

        }

        private void comboBox_Bank_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            
        }

        private void comboBox_Bank_name_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox_Department_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Department order By Department_Name asc";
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

        private void button5_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    string sql = "Select * from Employee_View_By_Code where ID_no='" + textBox_ID.Text + "'";
                    con = Bip.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader != null && reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox_Emp_no.Text = reader[0].ToString();
                            }
                        }
                        else
                        {
                            textBox_Emp_no.Text = string.Empty;
                        }

                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            if (textBox_Emp_no.Text != "")
            {
                if (textBox_ID.Text == "")
                {
                    MessageBox.Show("Please ID No.", "Techdefednders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (textBox_Name.Text == "")
                {
                    MessageBox.Show("Please Check Your English.", "Techdefednders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (textBox_Bangla_Name.Text == "")
                {
                    MessageBox.Show("Please Check Your Bangla Name.", "Techdefednders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    try
                    {
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Pro_Employee_Entry";
                        //====================Employee Basic Table Start=======================
                        cmd.Parameters.AddWithValue("@emp_no", textBox_Emp_no.Text.ToString());
                        cmd.Parameters.AddWithValue("@Emp_ID", textBox_ID.Text.ToString());
                        cmd.Parameters.AddWithValue("@Name", textBox_Name.Text.ToString());
                        cmd.Parameters.AddWithValue("@Bangal_Name", textBox_Bangla_Name.Text.ToString());
                        cmd.Parameters.AddWithValue("@Joining_Date", date_Joining.Text.ToString());
                        cmd.Parameters.AddWithValue("@Probation_End_Time", date_Probationary.Text.ToString());
                        cmd.Parameters.AddWithValue("@Compani_Name", comboBox_company.Text.ToString());
                        cmd.Parameters.AddWithValue("@Branch_Name", comboBox_Branch.Text.ToString());
                        cmd.Parameters.AddWithValue("@Department_Name", comboBox_Department.Text.ToString());
                        cmd.Parameters.AddWithValue("@Section_name", comboBox_Section.Text.ToString());
                        cmd.Parameters.AddWithValue("@Line_Name", comboBox_Line.Text.ToString());
                        cmd.Parameters.AddWithValue("@Designation_Name", comboBox_Designation.Text.ToString());
                        cmd.Parameters.AddWithValue("@Catagory_Name", comboBox_Catagory.Text.ToString());
                        cmd.Parameters.AddWithValue("@Shift_Name", comboBox_Shift.Text.ToString());
                        cmd.Parameters.AddWithValue("@Floor_Name", comboBox_Floor.Text.ToString());
                        cmd.Parameters.AddWithValue("@Weekly_off_Day", comboBox_Week_off.Text.ToString());
                        cmd.Parameters.AddWithValue("@Gross_Salary", textBox_Gross_Salary.Text.ToString());
                        cmd.Parameters.AddWithValue("@Entry", label43.Text.ToString());
                        cmd.Parameters.AddWithValue("@Brackdown_policy", comboBox_Brack_Down.Text.ToString());
                        cmd.Parameters.AddWithValue("@MR", comboBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Bank_Holder", comboBox_Bank.Text.ToString());
                        cmd.Parameters.AddWithValue("@Bank_Name", comboBox_Bank_name.Text.ToString());
                        cmd.Parameters.AddWithValue("@A_C_No", textBox_Bank_A_C.Text.ToString());
                        cmd.Parameters.AddWithValue("@Tex_Holder", comboBox_Tex.Text.ToString());
                        cmd.Parameters.AddWithValue("@Tex_Amount", textBox_Tax_Amount.Text.ToString());
                        cmd.Parameters.AddWithValue("@Operation_mood", button5.Text.ToString());
                        cmd.Parameters.AddWithValue("@Blood_Group", comboBox_Blood_Group.Text.ToString());

                        cmd.Parameters.AddWithValue("@Pay_Type_Name", comboBox2.Text.ToString());
                        cmd.Parameters.AddWithValue("@Bank_Gross", textBox1.Text.ToString());
                        cmd.Parameters.AddWithValue("@Cash_Gross", textBox2.Text.ToString());
                        ////====================Employee Official Information Table Start=======================
                        cmd.ExecuteNonQuery();
                        con.Close();
                        MessageBox.Show("Save Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception ex)
                    {
                        con.Close();
                        MessageBox.Show(ex.ToString());
                    }
                    {
                        cmd = new SqlCommand("update Emp_Photo set  photo=@photo where emp_no=" + textBox_ID.Text, con);
                        conv_photo();
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        int n = cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("This employee not exist in database. Please check your employee ID No.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }  
        }

        private void button6_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Employee_Delete";
                    cmd.Parameters.AddWithValue("@Emp_ID", textBox_ID.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Delete Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch (Exception ex)
                {
                    con.Close();
                    MessageBox.Show(ex.ToString());
                }
                {
                    cmd = new SqlCommand("update Emp_Photo set  photo=@photo ", con);//where emp_no=" + textBox_ID.Text
                    conv_photo();
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    int n = cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "jpeg|*.jpg|bmp|*.bmp|all files|*.*";
            DialogResult res = openFileDialog1.ShowDialog();
            if (res == DialogResult.OK)
            {
                picture_Emp.Image = Image.FromFile(openFileDialog1.FileName);
            } 
        }

        private void comboBox_Bank_name_Click_1(object sender, EventArgs e)
        {

        }

        private void comboBox_Bank_name_Click_2(object sender, EventArgs e)
        {
            if (comboBox_Bank.Text == "Yes")
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM Bank_Information";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Bank_name.DisplayMember = "Bank_Name";
                comboBox_Bank_name.ValueMember = "Bank_Code";
                comboBox_Bank_name.DataSource = ds.Tables[0];
                comboBox_Bank_name.Enabled = true;
                con.Close();
            }
        }

        private void label71_TextChanged(object sender, EventArgs e)
        {
            label18.Text = label71.Text+" "+"Date: ";
        }

        private void comboBox2_TextChanged(object sender, EventArgs e)
        {
            if (comboBox2.Text == "Bank Or Cash")
            {
                textBox1.ReadOnly = true;
                textBox2.ReadOnly = true;
            }
            else
            {
                textBox1.ReadOnly = false;
                textBox2.ReadOnly = false;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(textBox_Gross_Salary.Text) || string.IsNullOrEmpty(textBox1.Text))
            {
                int res = 0;
                try
                {
                    res = Convert.ToInt32(textBox_Gross_Salary.Text) - Convert.ToInt32(textBox1.Text);
                    textBox2.Text = res.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
                    
        }

        private void Employee_Entry_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                {
                    try
                    {
                        string sql = "Select * from Employee_View_By_Code where ID_no='" + textBox_ID.Text + "'";
                        con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader != null && reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_Emp_no.Text = reader[0].ToString();
                                }
                            }
                            else
                            {
                                textBox_Emp_no.Text = string.Empty;
                            }

                        }

                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                if (textBox_Emp_no.Text == "")
                {
                    if (textBox_ID.Text == "")
                    {
                        MessageBox.Show("Please ID No.", "Techdefednders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    if (textBox_Name.Text == "")
                    {
                        MessageBox.Show("Please Check Your English.", "Techdefednders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    if (textBox_Bangla_Name.Text == "")
                    {
                        MessageBox.Show("Please Check Your Bangla Name.", "Techdefednders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        try
                        {
                            if (con.State != ConnectionState.Open)
                                con = Bip.openConnection();
                            string sql = "Select * from HR_PAYROLL_DB";
                            cmd = new SqlCommand(sql, con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "Pro_Employee_Entry";
                            //====================Employee Basic Table Start=======================
                            cmd.Parameters.AddWithValue("@emp_no", textBox_Emp_no.Text.ToString());
                            cmd.Parameters.AddWithValue("@Emp_ID", textBox_ID.Text.ToString());
                            cmd.Parameters.AddWithValue("@Name", textBox_Name.Text.ToString());
                            cmd.Parameters.AddWithValue("@Bangal_Name", textBox_Bangla_Name.Text.ToString());
                            cmd.Parameters.AddWithValue("@Joining_Date", date_Joining.Text.ToString());
                            cmd.Parameters.AddWithValue("@Probation_End_Time", date_Probationary.Text.ToString());
                            cmd.Parameters.AddWithValue("@Compani_Name", comboBox_company.Text.ToString());
                            cmd.Parameters.AddWithValue("@Branch_Name", comboBox_Branch.Text.ToString());
                            cmd.Parameters.AddWithValue("@Department_Name", comboBox_Department.Text.ToString());
                            cmd.Parameters.AddWithValue("@Section_name", comboBox_Section.Text.ToString());
                            cmd.Parameters.AddWithValue("@Line_Name", comboBox_Line.Text.ToString());
                            cmd.Parameters.AddWithValue("@Designation_Name", comboBox_Designation.Text.ToString());
                            cmd.Parameters.AddWithValue("@Catagory_Name", comboBox_Catagory.Text.ToString());
                            cmd.Parameters.AddWithValue("@Shift_Name", comboBox_Shift.Text.ToString());
                            cmd.Parameters.AddWithValue("@Floor_Name", comboBox_Floor.Text.ToString());
                            cmd.Parameters.AddWithValue("@Weekly_off_Day", comboBox_Week_off.Text.ToString());
                            cmd.Parameters.AddWithValue("@Gross_Salary", textBox_Gross_Salary.Text.ToString());
                            cmd.Parameters.AddWithValue("@Entry", label43.Text.ToString());
                            cmd.Parameters.AddWithValue("@Brackdown_policy", comboBox_Brack_Down.Text.ToString());
                            cmd.Parameters.AddWithValue("@MR", comboBox1.Text.ToString());
                            cmd.Parameters.AddWithValue("@Bank_Holder", comboBox_Bank.Text.ToString());
                            cmd.Parameters.AddWithValue("@Bank_Name", comboBox_Bank_name.Text.ToString());
                            cmd.Parameters.AddWithValue("@A_C_No", textBox_Bank_A_C.Text.ToString());
                            cmd.Parameters.AddWithValue("@Tex_Holder", comboBox_Tex.Text.ToString());
                            cmd.Parameters.AddWithValue("@Tex_Amount", textBox_Tax_Amount.Text.ToString());
                            cmd.Parameters.AddWithValue("@Operation_mood", button3.Text.ToString());
                            cmd.Parameters.AddWithValue("@Blood_Group", comboBox_Blood_Group.Text.ToString());

                            cmd.Parameters.AddWithValue("@Pay_Type_Name", comboBox2.Text.ToString());
                            cmd.Parameters.AddWithValue("@Bank_Gross", textBox1.Text.ToString());
                            cmd.Parameters.AddWithValue("@Cash_Gross", textBox2.Text.ToString());
                            ////====================Employee Official Information Table Start=======================
                            cmd.ExecuteNonQuery();
                            con.Close();
                            MessageBox.Show("Save Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                        catch (Exception ex)
                        {
                            con.Close();
                            MessageBox.Show(ex.ToString());
                        }
                        {
                            cmd = new SqlCommand("update Emp_Photo set  photo=@photo where emp_no=" + textBox_ID.Text, con);
                            conv_photo();
                            if (con.State != ConnectionState.Open)
                                con = Bip.openConnection();
                            int n = cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("This employee al-ready exist in database. Please check your employee ID No.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (Height == 557)
            {
                this.Height = 703;
                panel7.Visible = true;
            }
            else
            {
                this.Height = 557;
                panel7.Visible = false;
            }
            

            {
                DataTable dt = null;
                dt = new DataTable();
                con = Bip.openConnection();
                string query = "Select Efective_Date,Old_Gross_Salary,Increment_Amount,New_Gross,Status_Name,Designation,Desigation_name,Increment_Name from View_Increment_History where ID_No='" + textBox_ID.Text + "' and Status_Name='Confirm' Order By Efective_Date Desc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }

        }

        private void label19_Click(object sender, EventArgs e)
        {
            if (textBox1.Visible == false)
            {
                label21.Visible = true;
                textBox2.Visible = true;
                label20.Visible = true;
                textBox1.Visible = true;
            }
            else
            {
                label21.Visible = false;
                textBox2.Visible = false;
                label20.Visible = false;
                textBox1.Visible = false;
            }
        }

    }
}
