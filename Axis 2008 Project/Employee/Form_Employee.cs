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
using Microsoft.VisualBasic;


namespace TechDefenderSbd_HRM.Employee
{
    public partial class Form_Employee : Form
    {
        String Department; String Section; String Line; String Designation; String catagory; String Shift; String Floor; String Week_off;
        String District; String Police_Station; String Brack_Down; String Bank_name; String Education;

        SqlConnection con = new SqlConnection();
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Form_Employee( string user)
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


        private void button3_Click(object sender, EventArgs e)
        {        
            if (textBox_ID.Text == "")
            {
                MessageBox.Show("Checked Your ID.", "Techdefednders", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    cmd.CommandText = "Pro_Employee_New";
                    //====================Employee Basic Table Start=======================
                    cmd.Parameters.AddWithValue("@emp_no", textBox_Emp_no.Text.ToString());
                    cmd.Parameters.AddWithValue("@Emp_ID", textBox_ID.Text.ToString());
                    cmd.Parameters.AddWithValue("@Name", textBox_Name.Text.ToString());
                    cmd.Parameters.AddWithValue("@Bangal_Name", textBox_Bangla_Name.Text.ToString());
                    cmd.Parameters.AddWithValue("@Joining_Date", date_Joining.Text.ToString());
                    cmd.Parameters.AddWithValue("@Probation_End_Time", date_Probationary.Text.ToString());
                    cmd.Parameters.AddWithValue("@Resign_status", comboBox_Emp_Status.Text.ToString());
                    cmd.Parameters.AddWithValue("@Resign_Date", date_Seperation.Text.ToString());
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

                    cmd.Parameters.AddWithValue("@Fathers", textBox_Father_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@Fathers_Bangla", textBox_Father_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@Mothers", textBox_Mother_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@Mothers_Bangla", textBox_Mother_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@Husband", textBox_Husband_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@Husband_Bangla", textBox_Husband_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@Wife", textBox_Wife_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@Wife_Bangla", textBox_Wife_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@NID", textBox_Emp_NID.Text.ToString());
                    cmd.Parameters.AddWithValue("@BID", textBox_Emp_BID.Text.ToString());
                    cmd.Parameters.AddWithValue("@Gender", comboBox_Gender.Text.ToString());
                    cmd.Parameters.AddWithValue("@Religion", comboBox_Religion.Text.ToString());
                    cmd.Parameters.AddWithValue("@Marital_Status", comboBox_marital_Status.Text.ToString());
                    cmd.Parameters.AddWithValue("@Personal_Phone", textBox_Emp_Phone.Text.ToString());
                    cmd.Parameters.AddWithValue("@Home_Phone", textBox_Emp_Home_phone.Text.ToString());
                    cmd.Parameters.AddWithValue("@TIN", textBox_Tin_no.Text.ToString());
                    cmd.Parameters.AddWithValue("@Email", textBox_Email.Text.ToString());
                    cmd.Parameters.AddWithValue("@Village", comboBox_Per_Vill_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@Post", comboBox_Per_PO_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@Thana", comboBox_Per_PS_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@District", comboBox_Per_District_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@P_Village", comboBox_pre_Village.Text.ToString());
                    cmd.Parameters.AddWithValue("@P_Post", comboBox_post_office_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@P_Thana", comboBox_Pre_PS_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@P_District", comboBox_Pre_Dis_En.Text.ToString());

                    cmd.Parameters.AddWithValue("@Nominee_Name", textBox_Nominee_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@Relation", comboBox_Emp_Relation_with_nominee_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@N_BID", textBox_Nominee_Nid.Text.ToString());
                    cmd.Parameters.AddWithValue("@N_NID", textBox_Nominee_BID.Text.ToString());
                    cmd.Parameters.AddWithValue("@Address", textBox_Nominee_Address_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@Nominee_Name_Bangla", textBox_Nominee_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@Relation_Bangla", textBox_Emp_Relation_with_nominee_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@Address_Bangla", textBox_Nominee_Address_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@Nominee_Date_of_Birth", date_Nominee_Date_of_Birth.Text.ToString());

                    cmd.Parameters.AddWithValue("@OT_Holder", comboBox_OT_holder.Text.ToString());
                    cmd.Parameters.AddWithValue("@Attendance_Bonus_Holder", comboBox_Att_Bonus.Text.ToString());
                    cmd.Parameters.AddWithValue("@Bonus_Amount", textBox_Att_Bonus_Amount.Text.ToString());
                    cmd.Parameters.AddWithValue("@Tiffin_Holder", comboBox_Tiffin.Text.ToString());
                    cmd.Parameters.AddWithValue("@Night_Holder", comboBox_Night.Text.ToString());
                    cmd.Parameters.AddWithValue("@Holiday_Holder", comboBox_holiday.Text.ToString());
                    cmd.Parameters.AddWithValue("@Gross_Salary", textBox_Gross_Salary.Text.ToString());
                    cmd.Parameters.AddWithValue("@Bank_Salary", textBox_Bank_Salary.Text.ToString());
                    cmd.Parameters.AddWithValue("@Cash_Salary", textBox_Cash_salary.Text.ToString());
                    cmd.Parameters.AddWithValue("@Tex_Holder", comboBox_Tex.Text.ToString());
                    cmd.Parameters.AddWithValue("@Tex_Amount", textBox_Tax_Amount.Text.ToString());
                    cmd.Parameters.AddWithValue("@Bank_Holder", comboBox_Bank.Text.ToString());
                    cmd.Parameters.AddWithValue("@Bank_Name", comboBox_Bank_name.Text.ToString());
                    cmd.Parameters.AddWithValue("@Brunch_Name", textBox_Bank_Brunch.Text.ToString());
                    cmd.Parameters.AddWithValue("@A_C_No", textBox_Bank_A_C.Text.ToString());

                    cmd.Parameters.AddWithValue("@B_Village", comboBox_Per_Vill_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_Post", comboBox_per_Po_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_Thana", comboBox_Per_PS_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_District", comboBox_Per_District_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_P_Village", comboBox_Village_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_P_Post", comboBox_post_office_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_P_Thana", comboBox_Pre_PS_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_P_District", comboBox_Pre_Dis_Ba.Text.ToString());

                    cmd.Parameters.AddWithValue("@Work_Type", comboBox_Work_Type.Text.ToString());
                    cmd.Parameters.AddWithValue("@Blood_Group", comboBox_Blood_Group.Text.ToString());
                    cmd.Parameters.AddWithValue("@Entry", label43.Text.ToString());
                    cmd.Parameters.AddWithValue("@Report_Type", comboBox_Report_Type.Text.ToString());
                    cmd.Parameters.AddWithValue("@Brackdown_policy", comboBox_Brack_Down.Text.ToString());
                    cmd.Parameters.AddWithValue("@Division_name", comboBox_Per_Division_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@Education", comboBox_Emp_Edu.Text.ToString());

                    cmd.Parameters.AddWithValue("@Number_of_Child", textBox_Emp_child.Text.ToString());
                    cmd.Parameters.AddWithValue("@Hight", textBox_Emp_Hight.Text.ToString());
                    cmd.Parameters.AddWithValue("@house_holder_name", textBox_House_holder_en.Text.ToString());
                    cmd.Parameters.AddWithValue("@house_holder_Bangla_name", textBox_House_Holder_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@house_holder_Phone", textBox_House_holder_Phone.Text.ToString());

                    cmd.Parameters.AddWithValue("@Factory_Name", textBox_Old_Factory_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@Factory_Name_Bangla", textBox_Old_Factory_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@Factory_Address", textBox_OLd_Factory_Address_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@Factory_Address_Bangla", textBox_OLd_Factory_Address_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@From_Date", date_Expriance_From.Text.ToString());
                    cmd.Parameters.AddWithValue("@To_Date", date_Expriance_Till.Text.ToString());
                    cmd.Parameters.AddWithValue("@Total_Exprience", textBox_Total_Expriance.Text.ToString());

                    cmd.Parameters.AddWithValue("@Others_Allow", textBox_Others_Allowance.Text.ToString());
                    cmd.Parameters.AddWithValue("@exp_time", checkBox3.Checked.ToString());
                    cmd.Parameters.AddWithValue("@DOB", date_Emp_Date_of_Birth.Text.ToString());

                    cmd.Parameters.AddWithValue("@Operation_mood", comboBox28.Text.ToString());


                    ////====================Employee Official Information Table Start=======================
                    int a = cmd.ExecuteNonQuery();
                    con.Close();
                    if (a < 0)
                    {
                        if (comboBox28.Text == "Entry")
                        {
                            MessageBox.Show("Insert Successfull", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        if (comboBox28.Text == "Update")
                        {
                            MessageBox.Show("Update Successfull", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        if (comboBox28.Text == "Lock")
                        {
                            MessageBox.Show("Lock Successfull", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        if (comboBox28.Text == "Unlock")
                        {
                            MessageBox.Show("Unlock Successfull", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Insert Fail", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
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

        private void Form_Employee_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            //=====================================Company Load======================================
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM View_User_wise_Operation where Name='" + label43.Text + "'and Fome_Code=21";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox28.DisplayMember = "Operation_name";
                comboBox28.ValueMember = "Operation_Code";
                comboBox28.DataSource = ds.Tables[0];
                comboBox28.Enabled = true;
                con.Close();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    string sql = "Select * from Employee_View_new where ID_no='" + textBox_ID.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox_Emp_no.Text = reader[0].ToString();
                                textBox_ID.Text = reader[1].ToString();
                                textBox_Name.Text = reader[2].ToString();
                                textBox_Bangla_Name.Text = reader[3].ToString();
                                date_Joining.Text = reader[4].ToString();
                                date_Probationary.Text = reader[5].ToString();
                                comboBox_Emp_Status.Text = reader[6].ToString();
                                date_Seperation.Text = reader[7].ToString();
                                comboBox_company.Text = reader[8].ToString();
                                comboBox_Branch.Text = reader[9].ToString();
                                Department = reader[10].ToString();
                                Section = reader[11].ToString();
                                Line = reader[12].ToString();
                                Designation = reader[13].ToString();
                                catagory = reader[14].ToString();
                                Shift = reader[15].ToString();
                                Floor = reader[16].ToString();
                                Week_off = reader[17].ToString();
                                textBox_Father_En.Text = reader[18].ToString();
                                textBox_Father_Ba.Text = reader[19].ToString();
                                textBox_Mother_En.Text = reader[20].ToString();
                                textBox_Mother_Ba.Text = reader[21].ToString();
                                textBox_Husband_En.Text = reader[22].ToString();
                                textBox_Husband_Ba.Text = reader[23].ToString();
                                textBox_Wife_En.Text = reader[24].ToString();
                                textBox_Wife_Ba.Text = reader[25].ToString();
                                textBox_Emp_NID.Text = reader[26].ToString();
                                textBox_Emp_BID.Text = reader[27].ToString();
                                comboBox_Gender.Text = reader[29].ToString();
                                comboBox_Religion.Text = reader[30].ToString();
                                comboBox_marital_Status.Text = reader[31].ToString();
                                textBox_Emp_Phone.Text = reader[32].ToString();
                                textBox_Emp_Home_phone.Text = reader[33].ToString();
                                textBox_Tin_no.Text = reader[34].ToString();
                                textBox_Email.Text = reader[35].ToString();
                                comboBox_Per_Vill_En.Text = reader[36].ToString();
                                comboBox_Per_PO_En.Text = reader[37].ToString();
                                Police_Station = reader[38].ToString();
                                District= reader[39].ToString();
                                comboBox_pre_Village.Text = reader[40].ToString();
                                comboBox_post_office_En.Text = reader[41].ToString();
                                comboBox_Pre_PS_En.Text = reader[42].ToString();
                                comboBox_Pre_Dis_En.Text = reader[43].ToString();
                                textBox_Nominee_En.Text = reader[44].ToString();
                                comboBox_Emp_Relation_with_nominee_En.Text = reader[45].ToString();
                                textBox_Nominee_Nid.Text = reader[46].ToString();
                                textBox_Nominee_BID.Text = reader[47].ToString();
                                textBox_Nominee_Address_En.Text = reader[48].ToString();
                                comboBox_OT_holder.Text = reader[49].ToString();
                                comboBox_Att_Bonus.Text = reader[50].ToString();
                                textBox_Att_Bonus_Amount.Text = reader[51].ToString();
                                comboBox_Tiffin.Text = reader[52].ToString();
                                comboBox_Night.Text = reader[53].ToString();
                                comboBox_holiday.Text = reader[54].ToString();
                                textBox_Gross_Salary.Text = reader[55].ToString();
                                textBox_Bank_Salary.Text = reader[56].ToString();
                                textBox_Cash_salary.Text = reader[57].ToString();
                                comboBox_Tex.Text = reader[58].ToString();
                                textBox_Tax_Amount.Text = reader[59].ToString();
                                comboBox_Bank.Text = reader[60].ToString();
                                Bank_name = reader[61].ToString();
                                textBox_Bank_Brunch.Text = reader[62].ToString();
                                textBox_Bank_A_C.Text = reader[63].ToString();
                                comboBox_Per_Vill_Ba.Text = reader[64].ToString();
                                comboBox_per_Po_Ba.Text = reader[65].ToString();
                                comboBox_Per_PS_Ba.Text = reader[66].ToString();
                                comboBox_Per_District_Ba.Text = reader[67].ToString();
                                comboBox_Village_Ba.Text = reader[68].ToString();
                                comboBox_post_office_Ba.Text = reader[69].ToString();
                                comboBox_Pre_PS_Ba.Text = reader[70].ToString();
                                comboBox_Pre_Dis_Ba.Text = reader[71].ToString();
                                comboBox_Work_Type.Text = reader[72].ToString();
                                comboBox_Blood_Group.Text = reader[73].ToString();
                                label68.Text = "Data entry or update by: " + reader[74].ToString();
                                textBox_Nominee_Ba.Text = reader[75].ToString();
                                textBox_Emp_Relation_with_nominee_Ba.Text = reader[76].ToString();
                                textBox_Nominee_Address_Ba.Text = reader[77].ToString();
                                comboBox_Report_Type.Text = reader[78].ToString();
                                Brack_Down = reader[79].ToString();
                                label71.Text = reader[80].ToString();
                                comboBox_Per_Division_En.Text = reader[81].ToString();
                                comboBox_per_Division_Ba.Text = reader[82].ToString();
                                Education = reader[84].ToString();
                                textBox_Emp_child.Text = reader[85].ToString();
                                textBox_Emp_Hight.Text = reader[86].ToString();
                                textBox_House_holder_en.Text = reader[87].ToString();
                                textBox_House_Holder_Ba.Text = reader[88].ToString();
                                textBox_House_holder_Phone.Text = reader[89].ToString();

                                textBox_Old_Factory_En.Text = reader[90].ToString();
                                textBox_Old_Factory_Ba.Text = reader[91].ToString();
                                textBox_OLd_Factory_Address_En.Text = reader[92].ToString();
                                textBox_OLd_Factory_Address_Ba.Text = reader[93].ToString();
                                date_Expriance_From.Text = reader[94].ToString();
                                date_Expriance_Till.Text = reader[95].ToString();
                                textBox_Total_Expriance.Text = reader[96].ToString();
                                date_Nominee_Date_of_Birth.Text = reader[99].ToString();

                                textBox_Others_Allowance.Text = reader[100].ToString();
                                string extime = reader[101].ToString();
                                if (extime == "True")
                                {
                                    checkBox3.Checked = true;
                                }
                                else
                                {
                                    checkBox3.Checked = false;
                                }
                                date_Emp_Date_of_Birth.Text = reader[102].ToString();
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
                            date_Seperation.Text = string.Empty;
                            comboBox_Department.Text = string.Empty;
                            comboBox_Section.Text = string.Empty;
                            comboBox_Line.Text = string.Empty;
                            comboBox_Designation.Text = string.Empty;
                            comboBox_Catagory.Text = string.Empty;
                            comboBox_Floor.Text = string.Empty;
                            comboBox_Week_off.Text = string.Empty;
                            textBox_Father_En.Text = string.Empty;
                            textBox_Father_Ba.Text = string.Empty;
                            textBox_Mother_En.Text = string.Empty;
                            textBox_Mother_Ba.Text = string.Empty;
                            textBox_Husband_En.Text = string.Empty;
                            textBox_Husband_Ba.Text = string.Empty;
                            textBox_Wife_En.Text = string.Empty;
                            textBox_Wife_Ba.Text = string.Empty;
                            textBox_Emp_NID.Text = string.Empty;
                            textBox_Emp_BID.Text = string.Empty;
                            comboBox_Gender.Text = string.Empty;
                            comboBox_Religion.Text = string.Empty;
                            comboBox_marital_Status.Text = string.Empty;
                            textBox_Emp_Phone.Text = string.Empty;
                            textBox_Emp_Home_phone.Text = string.Empty;
                            textBox_Tin_no.Text = string.Empty;
                            textBox_Email.Text = string.Empty;
                            comboBox_Per_Vill_En.Text = string.Empty;
                            comboBox_Per_PO_En.Text = string.Empty;
                            comboBox_Per_PS_En.Text = string.Empty;
                            comboBox_Per_District_En.Text = string.Empty;
                            textBox_Nominee_En.Text = string.Empty;
                            comboBox_Emp_Relation_with_nominee_En.Text = string.Empty;
                            textBox_Nominee_Nid.Text = string.Empty;
                            textBox_Nominee_BID.Text = string.Empty;
                            textBox_Nominee_Address_En.Text = string.Empty;
                            comboBox_OT_holder.Text = "No";
                            comboBox_Att_Bonus.Text = "No";
                            textBox_Att_Bonus_Amount.Text = string.Empty;
                            comboBox_Tiffin.Text = "No";
                            comboBox_Night.Text = "No";
                            comboBox_holiday.Text = "No";
                            textBox_Gross_Salary.Text = string.Empty;
                            textBox_Bank_Salary.Text = string.Empty;
                            textBox_Cash_salary.Text = string.Empty;
                            comboBox_Tex.Text = "No";
                            textBox_Tax_Amount.Text = string.Empty;
                            comboBox_Bank.Text = "No";
                            comboBox_Bank_name.Text = string.Empty;
                            textBox_Bank_Brunch.Text = string.Empty;
                            textBox_Bank_A_C.Text = string.Empty;
                            comboBox_Per_Vill_Ba.Text = string.Empty;
                            comboBox_per_Po_Ba.Text = string.Empty;
                            comboBox_Per_PS_Ba.Text = string.Empty;
                            comboBox_Per_District_Ba.Text = string.Empty;
                            comboBox_Work_Type.Text = string.Empty;
                            comboBox_Blood_Group.Text = string.Empty;
                            textBox_Nominee_Ba.Text = string.Empty;
                            textBox_Emp_Relation_with_nominee_Ba.Text = string.Empty;
                            textBox_Nominee_Address_Ba.Text = string.Empty;
                            comboBox_Report_Type.Text = "Yes";
                            comboBox_Brack_Down.Text = "";
                            label71.Text = string.Empty;
                            comboBox_Per_Division_En.Text = string.Empty;
                            comboBox_per_Division_Ba.Text = string.Empty;
                            comboBox_per_Division_Ba.Text = "Select";
                            date_Nominee_Date_of_Birth.Text = string.Empty;
                        }
                        reader.Close();
                    }                    
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                {
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM TB_Department where Department_Name='" + Department + "'";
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
                {
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM TB_Section where Section_Name='" + Section + "'";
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
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM TB_Line where Line_Name='" + Line + "'";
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
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM TB_Designation Where Desigation_name ='" + Designation + "'";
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
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM TB_Catagory Where Catagory_Name ='" + catagory + "'";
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
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM TB_Shift  Where Shift_Name ='" + Shift + "'";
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
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM TB_Floor Where Floor_Name ='" + Floor + "'";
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
                    string Cmd = "SELECT * FROM TB_Weekly_Off  Where Weekly_Name ='" + Week_off + "'";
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
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM District_Name_List Where District_Name ='" + District + "'";
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox_Per_District_En.DisplayMember = "District_Name";
                    comboBox_Per_District_En.ValueMember = "District_Code";
                    comboBox_Per_District_En.DataSource = ds.Tables[0];
                    comboBox_Per_District_En.Enabled = true;
                    con.Close();
                }
                {
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM Upazila_Name_List where Upazila_Name='" +Police_Station + "'";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox_Per_PS_En.DisplayMember = "Upazila_Name";
                    comboBox_Per_PS_En.ValueMember = "Upazila_Code";
                    comboBox_Per_PS_En.DataSource = ds.Tables[0];
                    comboBox_Per_PS_En.Enabled = true;
                    con.Close();
                }
                {
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM Brackdown_Policy where Brackdown_Name='" + Brack_Down + "'";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox_Brack_Down.DisplayMember = "Brackdown_Name";
                    comboBox_Brack_Down.ValueMember = "Brackdown_Code";
                    comboBox_Brack_Down.DataSource = ds.Tables[0];
                    comboBox_Brack_Down.Enabled = true;
                    con.Close();
                }
                {
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM Bank_Information where Bank_Name='" + Bank_name + "'";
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
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string Cmd = "SELECT * FROM tb_Education where Education_Name='" + Education + "'";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox_Emp_Edu.DisplayMember = "Education_Name";
                    comboBox_Emp_Edu.ValueMember = "Education_Code";
                    comboBox_Emp_Edu.DataSource = ds.Tables[0];
                    comboBox_Emp_Edu.Enabled = true;
                    con.Close();
                }

                //=========================================================================================================
                if (textBox_ID.Text != "")
                {
                    if (con.State != ConnectionState.Open)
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
            }
            //=========================================================================================================
            if (label71.Text == "Unlock")
            {
                comboBox_company.Enabled = true;
                comboBox_Branch.Enabled = true;

                textBox_Name.Enabled = true;
                textBox_Bangla_Name.Enabled = true;
                textBox_Father_En.Enabled = true;

                textBox_Father_En.Enabled = true;
                textBox_Father_Ba.Enabled = true;
                textBox_Mother_En.Enabled = true;
                textBox_Mother_Ba.Enabled = true;
                date_Emp_Date_of_Birth.Enabled = true;
                comboBox_Department.Enabled = true;
                comboBox_Section.Enabled = true;
                comboBox_Line.Enabled = true;
                comboBox_Designation.Enabled = true;
                comboBox_Brack_Down.Enabled = true;
                textBox_Gross_Salary.Enabled = true;
            }
            //else if (label71.Text == "Lock")
            //{
            //    comboBox_company.Enabled = false;
            //    comboBox_Branch.Enabled = false;

            //    textBox_Name.Enabled = false;
            //    textBox_Bangla_Name.Enabled = false;
            //    textBox_Father_En.Enabled = false; 

            //    textBox_Father_En.Enabled = false;
            //    textBox_Father_Ba.Enabled = false;
            //    textBox_Mother_En.Enabled = false;
            //    textBox_Mother_Ba.Enabled = false;
            //    date_Emp_Date_of_Birth.Enabled = false;
            //    comboBox_Department.Enabled = false;
            //    comboBox_Section.Enabled = false;
            //    comboBox_Line.Enabled = false;
            //    comboBox_Designation.Enabled = false;
            //    comboBox_Brack_Down.Enabled = false;
            //    textBox_Gross_Salary.Enabled = false;
            //}


        }

        private void button4_Click(object sender, EventArgs e)
        {

            cmd = new SqlCommand("update Emp_Photo set  photo=@photo where emp_no=" + textBox_Emp_no.Text, con);
            conv_photo();
            if (con.State != ConnectionState.Open)
                con = Bip.openConnection();
            int n = cmd.ExecuteNonQuery();
            con.Close();
            if (n > 0)
            {
                MessageBox.Show("Record Updated");
                //loaddata();
            }
            else

                MessageBox.Show("Updation Failed");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox_Emp_no.Text = string.Empty;
            textBox_ID.Text = string.Empty;
            textBox_Name.Text = string.Empty;
            textBox_Bangla_Name.Text = string.Empty;
            date_Joining.Text = string.Empty;
            date_Probationary.Text = string.Empty;
            date_Seperation.Text = string.Empty;
            comboBox_Department.Text = string.Empty;
            comboBox_Section.Text = string.Empty;
            comboBox_Line.Text = string.Empty;
            comboBox_Designation.Text = string.Empty;
            comboBox_Catagory.Text = string.Empty;
            comboBox_Floor.Text = string.Empty;
            comboBox_Week_off.Text = string.Empty;
            textBox_Father_En.Text = string.Empty;
            textBox_Father_Ba.Text = string.Empty;
            textBox_Mother_En.Text = string.Empty;
            textBox_Mother_Ba.Text = string.Empty;
            textBox_Husband_En.Text = string.Empty;
            textBox_Husband_Ba.Text = string.Empty;
            textBox_Wife_En.Text = string.Empty;
            textBox_Wife_Ba.Text = string.Empty;
            textBox_Emp_NID.Text = string.Empty;
            textBox_Emp_BID.Text = string.Empty;
            comboBox_Gender.Text = string.Empty;
            comboBox_Religion.Text = string.Empty;
            comboBox_marital_Status.Text = string.Empty;
            textBox_Emp_Phone.Text = string.Empty;
            textBox_Emp_Home_phone.Text = string.Empty;
            textBox_Tin_no.Text = string.Empty;
            textBox_Email.Text = string.Empty;
            comboBox_Per_Vill_En.Text = string.Empty;
            comboBox_Per_PO_En.Text = string.Empty;
            comboBox_Per_PS_En.Text = string.Empty;
            comboBox_Per_District_En.Text = string.Empty;
            textBox_Nominee_En.Text = string.Empty;
            comboBox_Emp_Relation_with_nominee_En.Text = string.Empty;
            textBox_Nominee_Nid.Text = string.Empty;
            textBox_Nominee_BID.Text = string.Empty;
            textBox_Nominee_Address_En.Text = string.Empty;
            comboBox_OT_holder.Text = "No";
            comboBox_Att_Bonus.Text = "No";
            textBox_Att_Bonus_Amount.Text = string.Empty;
            comboBox_Tiffin.Text = "No";
            comboBox_Night.Text = "No";
            comboBox_holiday.Text = "No";
            textBox_Gross_Salary.Text = string.Empty;
            textBox_Bank_Salary.Text = string.Empty;
            textBox_Cash_salary.Text = string.Empty;
            comboBox_Tex.Text = "No";
            textBox_Tax_Amount.Text = string.Empty;
            comboBox_Bank.Text = "No";
            comboBox_Bank_name.Text = string.Empty;
            textBox_Bank_Brunch.Text = string.Empty;
            textBox_Bank_A_C.Text = string.Empty;
            comboBox_Per_Vill_Ba.Text = string.Empty;
            comboBox_per_Po_Ba.Text = string.Empty;
            comboBox_Per_PS_Ba.Text = string.Empty;
            comboBox_Per_District_Ba.Text = string.Empty;
            comboBox_Work_Type.Text = string.Empty;
            comboBox_Blood_Group.Text = string.Empty;
            textBox_Nominee_Ba.Text = string.Empty;
            textBox_Emp_Relation_with_nominee_Ba.Text = string.Empty;
            textBox_Nominee_Address_Ba.Text = string.Empty;
            comboBox_Report_Type.Text = "Yes";
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void comboBox_Department_Click(object sender, EventArgs e)
        {
            //=================================Department Load======================================
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Department ";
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
            //====================================section Load======================================
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Section where Department_Code='" + comboBox_Department .SelectedValue+ "'";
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
        }

        private void comboBox_Line_Click(object sender, EventArgs e)
        {
            //============================Line Load=================================
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Line";// where Section_Code='" + Section .SelectedValue+ "'";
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

        private void comboBox4_Click(object sender, EventArgs e)
        {
            //====================Designation Load========================
            {
                if (con.State != ConnectionState.Open)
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
        }

        private void comboBox_Catagory_Click(object sender, EventArgs e)
        {
            //==================Catagory Load==============================
            {
                if (con.State != ConnectionState.Open)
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
        }

        private void comboBox_Shift_Click(object sender, EventArgs e)
        {
            //=================Shift Load=============================
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM TB_Shift";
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
        }

        private void comboBox7_Click(object sender, EventArgs e)
        {
            //=====================Floor Load=========================
            {
                if (con.State != ConnectionState.Open)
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
        }

        private void comboBox8_Click(object sender, EventArgs e)
        {
            //==========Holiday Load=============
            {
                if (con.State != ConnectionState.Open)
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
        }

        private void comboBox_Branch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox8_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox6_Click(object sender, EventArgs e)
        {


        }

        private void button_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            //groupBox3.Visible = true;
            groupBox2.Visible = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            groupBox2.Visible = true;
            //groupBox3.Visible = false;
        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            //groupBox3.Visible = true;
            //groupBox4.Visible = false;
        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }



        private void comboBox_Work_Type_Click(object sender, EventArgs e)
        {

        }

        private void comboBox_Catagory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_Catagory.Text == "Worker")
            {
                comboBox_OT_holder.Text = "Yes";
                comboBox_Att_Bonus.Text = "Yes";
                comboBox_Tiffin.Text = "Yes";
                comboBox_Night.Text = "Yes";
                comboBox_holiday.Text = "No";
            }
            else
            {
                comboBox_OT_holder.Text = "No";
                comboBox_Att_Bonus.Text = "No";
                comboBox_Tiffin.Text = "Yes";
                comboBox_Night.Text = "Yes";
                comboBox_holiday.Text = "Yes";
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            comboBox_pre_Village.Text=comboBox_Per_Vill_En.Text;
            comboBox_post_office_En.Text = comboBox_Per_PO_En.Text;
            comboBox_Pre_PS_En.Text = comboBox_Per_PS_En.Text;
            comboBox_Pre_Dis_En.Text = comboBox_Per_District_En.Text;
            comboBox_Village_Ba.Text = comboBox_Per_Vill_Ba.Text;
            comboBox_post_office_Ba.Text = comboBox_per_Po_Ba.Text;
            comboBox_Pre_PS_Ba.Text = comboBox_Per_PS_Ba.Text;
            comboBox_Pre_Dis_Ba.Text = comboBox_Per_District_Ba.Text;
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                try
                {
                    string sql = "Select * from TB_Designation where Desigation_name='" + comboBox_Designation.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox_Att_Bonus_Amount.Text = reader[4].ToString();
                            comboBox_Work_Type.Text = reader[6].ToString();
                        }
                    }
                    else
                    {
                        MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    }
                    reader.Close();
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }


        private void textBox_ID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                {
                    try
                    {
                        string sql = "Select * from Employee_View_new where ID_no='" + textBox_ID.Text + "'";
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_Emp_no.Text = reader[0].ToString();
                                    textBox_ID.Text = reader[1].ToString();
                                    textBox_Name.Text = reader[2].ToString();
                                    textBox_Bangla_Name.Text = reader[3].ToString();
                                    date_Joining.Text = reader[4].ToString();
                                    date_Probationary.Text = reader[5].ToString();
                                    comboBox_Emp_Status.Text = reader[6].ToString();
                                    date_Seperation.Text = reader[7].ToString();
                                    comboBox_company.Text = reader[8].ToString();
                                    comboBox_Branch.Text = reader[9].ToString();
                                    Department = reader[10].ToString();
                                    Section = reader[11].ToString();
                                    Line = reader[12].ToString();
                                    Designation = reader[13].ToString();
                                    catagory = reader[14].ToString();
                                    Shift = reader[15].ToString();
                                    Floor = reader[16].ToString();
                                    Week_off = reader[17].ToString();
                                    textBox_Father_En.Text = reader[18].ToString();
                                    textBox_Father_Ba.Text = reader[19].ToString();
                                    textBox_Mother_En.Text = reader[20].ToString();
                                    textBox_Mother_Ba.Text = reader[21].ToString();
                                    textBox_Husband_En.Text = reader[22].ToString();
                                    textBox_Husband_Ba.Text = reader[23].ToString();
                                    textBox_Wife_En.Text = reader[24].ToString();
                                    textBox_Wife_Ba.Text = reader[25].ToString();
                                    textBox_Emp_NID.Text = reader[26].ToString();
                                    textBox_Emp_BID.Text = reader[27].ToString();
                                    comboBox_Gender.Text = reader[29].ToString();
                                    comboBox_Religion.Text = reader[30].ToString();
                                    comboBox_marital_Status.Text = reader[31].ToString();
                                    textBox_Emp_Phone.Text = reader[32].ToString();
                                    textBox_Emp_Home_phone.Text = reader[33].ToString();
                                    textBox_Tin_no.Text = reader[34].ToString();
                                    textBox_Email.Text = reader[35].ToString();
                                    comboBox_Per_Vill_En.Text = reader[36].ToString();
                                    comboBox_Per_PO_En.Text = reader[37].ToString();
                                    Police_Station = reader[38].ToString();
                                    District = reader[39].ToString();
                                    comboBox_pre_Village.Text = reader[40].ToString();
                                    comboBox_post_office_En.Text = reader[41].ToString();
                                    comboBox_Pre_PS_En.Text = reader[42].ToString();
                                    comboBox_Pre_Dis_En.Text = reader[43].ToString();
                                    textBox_Nominee_En.Text = reader[44].ToString();
                                    comboBox_Emp_Relation_with_nominee_En.Text = reader[45].ToString();
                                    textBox_Nominee_Nid.Text = reader[46].ToString();
                                    textBox_Nominee_BID.Text = reader[47].ToString();
                                    textBox_Nominee_Address_En.Text = reader[48].ToString();
                                    comboBox_OT_holder.Text = reader[49].ToString();
                                    comboBox_Att_Bonus.Text = reader[50].ToString();
                                    textBox_Att_Bonus_Amount.Text = reader[51].ToString();
                                    comboBox_Tiffin.Text = reader[52].ToString();
                                    comboBox_Night.Text = reader[53].ToString();
                                    comboBox_holiday.Text = reader[54].ToString();
                                    textBox_Gross_Salary.Text = reader[55].ToString();
                                    textBox_Bank_Salary.Text = reader[56].ToString();
                                    textBox_Cash_salary.Text = reader[57].ToString();
                                    comboBox_Tex.Text = reader[58].ToString();
                                    textBox_Tax_Amount.Text = reader[59].ToString();
                                    comboBox_Bank.Text = reader[60].ToString();
                                    Bank_name = reader[61].ToString();
                                    textBox_Bank_Brunch.Text = reader[62].ToString();
                                    textBox_Bank_A_C.Text = reader[63].ToString();
                                    comboBox_Per_Vill_Ba.Text = reader[64].ToString();
                                    comboBox_per_Po_Ba.Text = reader[65].ToString();
                                    comboBox_Per_PS_Ba.Text = reader[66].ToString();
                                    comboBox_Per_District_Ba.Text = reader[67].ToString();
                                    comboBox_Village_Ba.Text = reader[68].ToString();
                                    comboBox_post_office_Ba.Text = reader[69].ToString();
                                    comboBox_Pre_PS_Ba.Text = reader[70].ToString();
                                    comboBox_Pre_Dis_Ba.Text = reader[71].ToString();
                                    comboBox_Work_Type.Text = reader[72].ToString();
                                    comboBox_Blood_Group.Text = reader[73].ToString();
                                    label68.Text = "Data entry or update by: " + reader[74].ToString();
                                    textBox_Nominee_Ba.Text = reader[75].ToString();
                                    textBox_Emp_Relation_with_nominee_Ba.Text = reader[76].ToString();
                                    textBox_Nominee_Address_Ba.Text = reader[77].ToString();
                                    comboBox_Report_Type.Text = reader[78].ToString();
                                    Brack_Down = reader[79].ToString();
                                    label71.Text = reader[80].ToString();
                                    comboBox_Per_Division_En.Text = reader[81].ToString();
                                    comboBox_per_Division_Ba.Text = reader[82].ToString();
                                    Education = reader[84].ToString();
                                    textBox_Emp_child.Text = reader[85].ToString();
                                    textBox_Emp_Hight.Text = reader[86].ToString();
                                    textBox_House_holder_en.Text = reader[87].ToString();
                                    textBox_House_Holder_Ba.Text = reader[88].ToString();
                                    textBox_House_holder_Phone.Text = reader[89].ToString();

                                    textBox_Old_Factory_En.Text = reader[90].ToString();
                                    textBox_Old_Factory_Ba.Text = reader[91].ToString();
                                    textBox_OLd_Factory_Address_En.Text = reader[92].ToString();
                                    textBox_OLd_Factory_Address_Ba.Text = reader[93].ToString();
                                    date_Expriance_From.Text = reader[94].ToString();
                                    date_Expriance_Till.Text = reader[95].ToString();
                                    textBox_Total_Expriance.Text = reader[96].ToString();
                                    date_Nominee_Date_of_Birth.Text = reader[99].ToString();

                                    textBox_Others_Allowance.Text = reader[100].ToString();
                                    string extime = reader[101].ToString();
                                    if (extime == "True")
                                    {
                                        checkBox3.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox3.Checked = false;
                                    }
                                    date_Emp_Date_of_Birth.Text = reader[102].ToString();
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
                                date_Seperation.Text = string.Empty;
                                comboBox_Department.Text = string.Empty;
                                comboBox_Section.Text = string.Empty;
                                comboBox_Line.Text = string.Empty;
                                comboBox_Designation.Text = string.Empty;
                                comboBox_Catagory.Text = string.Empty;
                                comboBox_Floor.Text = string.Empty;
                                comboBox_Week_off.Text = string.Empty;
                                textBox_Father_En.Text = string.Empty;
                                textBox_Father_Ba.Text = string.Empty;
                                textBox_Mother_En.Text = string.Empty;
                                textBox_Mother_Ba.Text = string.Empty;
                                textBox_Husband_En.Text = string.Empty;
                                textBox_Husband_Ba.Text = string.Empty;
                                textBox_Wife_En.Text = string.Empty;
                                textBox_Wife_Ba.Text = string.Empty;
                                textBox_Emp_NID.Text = string.Empty;
                                textBox_Emp_BID.Text = string.Empty;
                                comboBox_Gender.Text = string.Empty;
                                comboBox_Religion.Text = string.Empty;
                                comboBox_marital_Status.Text = string.Empty;
                                textBox_Emp_Phone.Text = string.Empty;
                                textBox_Emp_Home_phone.Text = string.Empty;
                                textBox_Tin_no.Text = string.Empty;
                                textBox_Email.Text = string.Empty;
                                comboBox_Per_Vill_En.Text = string.Empty;
                                comboBox_Per_PO_En.Text = string.Empty;
                                comboBox_Per_PS_En.Text = string.Empty;
                                comboBox_Per_District_En.Text = string.Empty;
                                textBox_Nominee_En.Text = string.Empty;
                                comboBox_Emp_Relation_with_nominee_En.Text = string.Empty;
                                textBox_Nominee_Nid.Text = string.Empty;
                                textBox_Nominee_BID.Text = string.Empty;
                                textBox_Nominee_Address_En.Text = string.Empty;
                                comboBox_OT_holder.Text = "No";
                                comboBox_Att_Bonus.Text = "No";
                                textBox_Att_Bonus_Amount.Text = string.Empty;
                                comboBox_Tiffin.Text = "No";
                                comboBox_Night.Text = "No";
                                comboBox_holiday.Text = "No";
                                textBox_Gross_Salary.Text = string.Empty;
                                textBox_Bank_Salary.Text = string.Empty;
                                textBox_Cash_salary.Text = string.Empty;
                                comboBox_Tex.Text = "No";
                                textBox_Tax_Amount.Text = string.Empty;
                                comboBox_Bank.Text = "No";
                                comboBox_Bank_name.Text = string.Empty;
                                textBox_Bank_Brunch.Text = string.Empty;
                                textBox_Bank_A_C.Text = string.Empty;
                                comboBox_Per_Vill_Ba.Text = string.Empty;
                                comboBox_per_Po_Ba.Text = string.Empty;
                                comboBox_Per_PS_Ba.Text = string.Empty;
                                comboBox_Per_District_Ba.Text = string.Empty;
                                comboBox_Work_Type.Text = string.Empty;
                                comboBox_Blood_Group.Text = string.Empty;
                                textBox_Nominee_Ba.Text = string.Empty;
                                textBox_Emp_Relation_with_nominee_Ba.Text = string.Empty;
                                textBox_Nominee_Address_Ba.Text = string.Empty;
                                comboBox_Report_Type.Text = "Yes";
                                comboBox_Brack_Down.Text = "";
                                label71.Text = string.Empty;
                                comboBox_Per_Division_En.Text = string.Empty;
                                comboBox_per_Division_Ba.Text = string.Empty;
                                comboBox_per_Division_Ba.Text = "Select";
                                date_Nominee_Date_of_Birth.Text = string.Empty;
                            }
                            reader.Close();
                        }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    {
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM TB_Department where Department_Name='" + Department + "'";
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
                    {
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM TB_Section where Section_Name='" + Section + "'";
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
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM TB_Line where Line_Name='" + Line + "'";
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
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM TB_Designation Where Desigation_name ='" + Designation + "'";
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
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM TB_Catagory Where Catagory_Name ='" + catagory + "'";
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
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM TB_Shift  Where Shift_Name ='" + Shift + "'";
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
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM TB_Floor Where Floor_Name ='" + Floor + "'";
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
                        string Cmd = "SELECT * FROM TB_Weekly_Off  Where Weekly_Name ='" + Week_off + "'";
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
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM District_Name_List Where District_Name ='" + District + "'";
                        SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        comboBox_Per_District_En.DisplayMember = "District_Name";
                        comboBox_Per_District_En.ValueMember = "District_Code";
                        comboBox_Per_District_En.DataSource = ds.Tables[0];
                        comboBox_Per_District_En.Enabled = true;
                        con.Close();
                    }
                    {
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM Upazila_Name_List where Upazila_Name='" + Police_Station + "'";
                        SqlCommand cmd = new SqlCommand(Cmd, con);
                        SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        comboBox_Per_PS_En.DisplayMember = "Upazila_Name";
                        comboBox_Per_PS_En.ValueMember = "Upazila_Code";
                        comboBox_Per_PS_En.DataSource = ds.Tables[0];
                        comboBox_Per_PS_En.Enabled = true;
                        con.Close();
                    }
                    {
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM Brackdown_Policy where Brackdown_Name='" + Brack_Down + "'";
                        SqlCommand cmd = new SqlCommand(Cmd, con);
                        SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        comboBox_Brack_Down.DisplayMember = "Brackdown_Name";
                        comboBox_Brack_Down.ValueMember = "Brackdown_Code";
                        comboBox_Brack_Down.DataSource = ds.Tables[0];
                        comboBox_Brack_Down.Enabled = true;
                        con.Close();
                    }
                    {
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM Bank_Information where Bank_Name='" + Bank_name + "'";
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
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        string Cmd = "SELECT * FROM tb_Education where Education_Name='" + Education + "'";
                        SqlCommand cmd = new SqlCommand(Cmd, con);
                        SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        comboBox_Emp_Edu.DisplayMember = "Education_Name";
                        comboBox_Emp_Edu.ValueMember = "Education_Code";
                        comboBox_Emp_Edu.DataSource = ds.Tables[0];
                        comboBox_Emp_Edu.Enabled = true;
                        con.Close();
                    }

                    //=========================================================================================================
                    if (textBox_ID.Text != "")
                    {
                        if (con.State != ConnectionState.Open)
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
                }
                //=========================================================================================================
                if (label71.Text == "Unlock")
                {
                    comboBox_company.Enabled = true;
                    comboBox_Branch.Enabled = true;

                    textBox_Name.Enabled = true;
                    textBox_Bangla_Name.Enabled = true;
                    textBox_Father_En.Enabled = true;

                    textBox_Father_En.Enabled = true;
                    textBox_Father_Ba.Enabled = true;
                    textBox_Mother_En.Enabled = true;
                    textBox_Mother_Ba.Enabled = true;
                    date_Emp_Date_of_Birth.Enabled = true;
                    comboBox_Department.Enabled = true;
                    comboBox_Section.Enabled = true;
                    comboBox_Line.Enabled = true;
                    comboBox_Designation.Enabled = true;
                    comboBox_Brack_Down.Enabled = true;
                    textBox_Gross_Salary.Enabled = true;
                }
                else if (label71.Text == "Lock")
                {
                    comboBox_company.Enabled = false;
                    comboBox_Branch.Enabled = false;

                    textBox_Name.Enabled = false;
                    textBox_Bangla_Name.Enabled = false;
                    textBox_Father_En.Enabled = false;

                    textBox_Father_En.Enabled = false;
                    textBox_Father_Ba.Enabled = false;
                    textBox_Mother_En.Enabled = false;
                    textBox_Mother_Ba.Enabled = false;
                    date_Emp_Date_of_Birth.Enabled = false;
                    comboBox_Department.Enabled = false;
                    comboBox_Section.Enabled = false;
                    comboBox_Line.Enabled = false;
                    comboBox_Designation.Enabled = false;
                    comboBox_Brack_Down.Enabled = false;
                    textBox_Gross_Salary.Enabled = false;
                }
            }
            
        }

        private void comboBox24_Click(object sender, EventArgs e)
        {
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM Brackdown_Policy order by Brackdown_Name asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Brack_Down.DisplayMember = "Brackdown_Name";
                comboBox_Brack_Down.ValueMember = "Brackdown_Code";
                comboBox_Brack_Down.DataSource = ds.Tables[0];
                comboBox_Brack_Down.Enabled = true;
                con.Close();
            }
        }

        private void comboBox26_Click(object sender, EventArgs e)
        {

        }

        private void comboBox26_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sql = "Select * from Division_list where Division_Code='" + comboBox_Per_Division_En.SelectedValue + "'";
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        comboBox_per_Division_Ba.Text = reader[2].ToString();
                    }
                }
                else
                {
                    comboBox_per_Division_Ba.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox15_Click(object sender, EventArgs e)
        {
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM District_Name_List Order by District_Name Asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Per_District_En.DisplayMember = "District_Name";
                comboBox_Per_District_En.ValueMember = "District_Code";
                comboBox_Per_District_En.DataSource = ds.Tables[0];
                comboBox_Per_District_En.Enabled = true;
                con.Close();
            }
        }

        private void comboBox15_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sql = "Select * from Address_View where District_Code='" + comboBox_Per_District_En.SelectedValue + "' ";
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        comboBox_Per_District_Ba.Text = reader[2].ToString();
                        comboBox_Per_Division_En.Text = reader[3].ToString();
                        comboBox_per_Division_Ba.Text = reader[4].ToString();
                    }
                }
                else
                {
                    comboBox_Per_District_Ba.Text = string.Empty;
                    comboBox_Per_Division_En.Text = string.Empty;
                    comboBox_per_Division_Ba.Text = string.Empty;

                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            
        }

        private void comboBox14_Click(object sender, EventArgs e)
        {
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM Upazila_Name_List where District_Code='" + comboBox_Per_District_En.SelectedValue + "'  order by Upazila_Name Asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Per_PS_En.DisplayMember = "Upazila_Name";
                comboBox_Per_PS_En.ValueMember = "Upazila_Code";
                comboBox_Per_PS_En.DataSource = ds.Tables[0];
                comboBox_Per_PS_En.Enabled = true;
                con.Close();
            }
        }

        private void comboBox14_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sql = "Select * from Upazila_Name_List where Upazila_Code='" + comboBox_Per_PS_En.SelectedValue + "'";
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        comboBox_Per_PS_Ba.Text = reader[2].ToString();
                    }
                }
                else
                {
                    comboBox_Per_PS_Ba.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "jpeg|*.jpg|bmp|*.bmp|all files|*.*";
            DialogResult res = openFileDialog1.ShowDialog();
            if (res == DialogResult.OK)
            {
                picture_Emp.Image = Image.FromFile(openFileDialog1.FileName);
            } 
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox_Bank_name_Click(object sender, EventArgs e)
        {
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

        private void comboBox_Bank_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sql = "Select * from Bank_Information where Bank_Code='" + comboBox_Bank_name.SelectedValue + "'";
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        textBox_Bank_Brunch.Text = reader[2].ToString();
                    }
                }
                else
                {
                    textBox_Bank_Brunch.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void textBox14_Click(object sender, EventArgs e)
        {
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM Relation Order by Relation_Name asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Emp_Relation_with_nominee_En.DisplayMember = "Relation_Name";
                comboBox_Emp_Relation_with_nominee_En.ValueMember = "Relation_ID";
                comboBox_Emp_Relation_with_nominee_En.DataSource = ds.Tables[0];
                comboBox_Emp_Relation_with_nominee_En.Enabled = true;
                con.Close();
            }
        }

        private void textBox14_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sql = "Select * from Relation where Relation_ID='" + comboBox_Emp_Relation_with_nominee_En.SelectedValue + "'";
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        textBox_Emp_Relation_with_nominee_Ba.Text = reader[2].ToString();
                    }
                }
                else
                {
                   textBox_Emp_Relation_with_nominee_Ba.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            if (comboBox_Emp_Relation_with_nominee_En.Text == "Father")
            {
                textBox_Nominee_En.Text = textBox_Father_En.Text;
                textBox_Nominee_Ba.Text = textBox_Father_Ba.Text;
            }
            else if (comboBox_Emp_Relation_with_nominee_En.Text == "Mother")
            {
                textBox_Nominee_En.Text = textBox_Mother_En.Text;
                textBox_Nominee_Ba.Text = textBox_Mother_Ba.Text;
            }
            else if (comboBox_Emp_Relation_with_nominee_En.Text == "Husband")
            {
                textBox_Nominee_En.Text = textBox_Husband_En.Text;
                textBox_Nominee_Ba.Text = textBox_Husband_Ba.Text;
            }
            else if (comboBox_Emp_Relation_with_nominee_En.Text == "Wife")
            {
                textBox_Nominee_En.Text = textBox_Wife_En.Text;
                textBox_Nominee_Ba.Text = textBox_Wife_Ba.Text;
            }
            else
            {
                textBox_Nominee_En.Text = string.Empty;
                textBox_Nominee_Ba.Text = string.Empty;
            }


        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM Present_Address Order by P_English asc ";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_pre_Village.DisplayMember = "P_English";
                comboBox_pre_Village.ValueMember = "P_ID";
                comboBox_pre_Village.DataSource = ds.Tables[0];
                comboBox_pre_Village.Enabled = true;
                con.Close();
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sql = "Select * from Present_Address where P_ID='" + comboBox_pre_Village.SelectedValue + "'";
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        comboBox_Village_Ba.Text = reader[2].ToString();
                    }
                }
                else
                {
                    comboBox_Village_Ba.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                textBox_Nominee_Address_En.Text = "Vill:  " + comboBox_Per_Vill_En.Text + ", Post:  " + comboBox_Per_PO_En.Text + ", Thana:  " + comboBox_Per_PS_En.Text + ", District:  " + comboBox_Per_District_En.Text+" .";
                textBox_Nominee_Address_Ba.Text = "MÖvgt " + comboBox_Per_Vill_Ba.Text + ", WvKNit  " + comboBox_per_Po_Ba.Text + ", _vbvt  " + comboBox_Per_PS_Ba.Text + ", ‡Rjvt  " + comboBox_Per_District_Ba.Text;
            }
        }

        private void comboBox13_Click(object sender, EventArgs e)
        {
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM Than_Wise_Post_office_list where Thana_Code='" + comboBox_Per_PS_En.SelectedValue + "'  order by Post_Office_Name Asc";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Per_PO_En.DisplayMember = "Post_Office_Name";
                comboBox_Per_PO_En.ValueMember = "Post_Code";
                comboBox_Per_PO_En.DataSource = ds.Tables[0];
                comboBox_Per_PO_En.Enabled = true;
                con.Close();
            }
        }

        private void comboBox13_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sql = "Select * from Than_Wise_Post_office_list where Post_Office_Name='" + comboBox_Per_PO_En .Text+ "'";
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        comboBox_per_Po_Ba.Text = reader[4].ToString();
                    }
                }
                else
                {
                    comboBox_Per_PS_Ba.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox27_Click(object sender, EventArgs e)
        {
            //==========Education Load=============
            {
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                string Cmd = "SELECT * FROM tb_Education";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Emp_Edu.DisplayMember = "Education_Name";
                comboBox_Emp_Edu.ValueMember = "Education_Code";
                comboBox_Emp_Edu.DataSource = ds.Tables[0];
                comboBox_Emp_Edu.Enabled = true;
                con.Close();
            }
        }

        private void comboBox_company_Click(object sender, EventArgs e)
        {
            //=====================================Company Load======================================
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
        }

        private void comboBox_Branch_Click(object sender, EventArgs e)
        {


            //===============================Branch Load=====================================================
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

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                date_Expriance_From.Enabled = true;
                date_Expriance_Till.Enabled = true;
            }
            else
            {
                date_Expriance_From.Enabled = false;
                date_Expriance_Till.Enabled = false;
            }
        }

        private void comboBox_Emp_Status_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_Emp_Status.Text == "Active")
            {
                label45.Visible = false;
                date_Seperation.Visible = false;
                label45.Text = comboBox_Emp_Status.Text + ' ' + "Date: ";
            }
            else
            {
                label45.Visible = true;
                date_Seperation.Visible = true;
                label45.Text = comboBox_Emp_Status.Text + ' ' + "Date: ";
            }
        }




    }
}
