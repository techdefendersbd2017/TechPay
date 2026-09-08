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
    public partial class Employee_Delete : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Employee_Delete(string user)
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
                con = Bip.openConnection();
                {
                    cmd = new SqlCommand("select * from Emp_Photo where Emp_no='" + textBox_ID.Text + "'", con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        MemoryStream ms = new MemoryStream((byte[])ds.Tables[0].Rows[0]["Photo"]);
                        picture_Emp.Image = new Bitmap(ms);
                    }
                    else
                    {
                        //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    }
                }
                con.Close();
            }
            {
                if (label71.Text == "Active")
                {
                    dateTimePicker1.Visible = false;
                }
                else
                {
                    dateTimePicker1.Visible = true;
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
                label71.Enabled = false;
                comboBox1.Enabled = false;
                dateTimePicker1.Enabled = false;
                button7.Enabled = false;
                button3.Enabled = false;
                button5.Enabled = false;
                button6.Enabled = false;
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
                label71.Enabled = true;
                comboBox1.Enabled = true;
                dateTimePicker1.Enabled = true;
                button7.Enabled = true;
                button3.Enabled = true;
                button5.Enabled = true;
                button6.Enabled = true;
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
            }
        }

        private void Employee_Delete_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
        }
    }
}
