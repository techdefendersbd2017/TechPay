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
    public partial class Employee_Verify : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Employee_Verify(String NID_BID,String NID_BID_NO, String Company_Name)
        {
            InitializeComponent();
            comboBox1.Text = NID_BID;
            textBox17.Text = NID_BID_NO;
            textBox18.Text = Company_Name;
        }


        MemoryStream ms;

        void conv_photo()
        {
            if (pictureBox_Employee_Photo.Image != null)
            {
                ms = new MemoryStream();
                pictureBox_Employee_Photo.Image.Save(ms, ImageFormat.Jpeg);
                byte[] photo_aray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(photo_aray, 0, photo_aray.Length);
                cmd.Parameters.AddWithValue("@photo", photo_aray);
            }
        }

        private void textBox17_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (comboBox1.Text=="NID")
                {
                    try
                    {
                        string sql = "Select * from View_Employee_Personal_information_With_Code where NID='" + textBox17.Text + "'";
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_ID.Text = reader[1].ToString();
                                    textBox_Name.Text = reader[2].ToString();
                                    textBox_Bangla_Name.Text = reader[3].ToString();
                                    date_Joining.Text = reader[4].ToString();
                                    date_Probationary.Text = reader[5].ToString();
                                    comboBox_Emp_Status.Text = reader[6].ToString();
                                    date_Seperation.Text = reader[7].ToString();
                                    textBox_Father_En.Text = reader[8].ToString();
                                    textBox_Father_Ba.Text = reader[9].ToString();
                                    textBox_Mother_En.Text = reader[10].ToString();
                                    textBox_Mother_Ba.Text = reader[11].ToString();
                                    textBox_Husband_En.Text = reader[12].ToString();
                                    textBox_Husband_Ba.Text = reader[13].ToString();
                                    textBox_Wife_En.Text = reader[14].ToString();
                                    textBox_Wife_Ba.Text = reader[15].ToString();
                                    textBox_Emp_NID.Text = reader[16].ToString();
                                    textBox_Emp_BID.Text = reader[17].ToString();
                                    date_Emp_Date_of_Birth.Text = reader[18].ToString();
                                    textBox12.Text = reader[18].ToString();
                                    comboBox_marital_Status.Text = reader[19].ToString();
                                    comboBox_Religion.Text = reader[20].ToString();
                                    textBox_Emp_child.Text = reader[21].ToString();
                                    comboBox_Gender.Text = reader[22].ToString();
                                    textBox_Emp_Hight.Text = reader[23].ToString();
                                    comboBox_Blood_Group.Text = reader[24].ToString();
                                    textBox_Tin_no.Text = reader[25].ToString();
                                    textBox_Emp_Phone.Text = reader[26].ToString();
                                    textBox_Emp_Home_phone.Text = reader[27].ToString();
                                    comboBox_Emp_Edu.Text = reader[28].ToString();
                                    textBox_Email.Text = reader[29].ToString();
                                    comboBox_Per_District_En.Text = reader[30].ToString();
                                    comboBox_Per_District_Ba.Text = reader[31].ToString();
                                    comboBox_Per_PS_En.Text = reader[32].ToString();
                                    comboBox_Per_PS_Ba.Text = reader[33].ToString();
                                    comboBox_Per_PO_En.Text = reader[34].ToString();
                                    comboBox_per_Po_Ba.Text = reader[35].ToString();
                                    comboBox_Per_Vill_En.Text = reader[36].ToString();
                                    comboBox_Per_Vill_Ba.Text = reader[37].ToString();
                                    comboBox_Pre_Dis_En.Text = reader[38].ToString();
                                    comboBox_Pre_Dis_Ba.Text = reader[39].ToString();
                                    comboBox_Pre_PS_En.Text = reader[40].ToString();
                                    comboBox_Pre_PS_Ba.Text = reader[41].ToString();
                                    comboBox_post_office_En.Text = reader[42].ToString();
                                    comboBox_post_office_Ba.Text = reader[43].ToString();
                                    comboBox_pre_Village.Text = reader[44].ToString();
                                    comboBox_Village_Ba.Text = reader[45].ToString();
                                    textBox_House_holder_en.Text = reader[46].ToString();
                                    textBox_House_Holder_Ba.Text = reader[47].ToString();
                                    textBox_House_holder_Phone.Text = reader[48].ToString();
                                    comboBox_Emp_Relation_with_nominee_En.Text = reader[49].ToString();
                                    textBox_Emp_Relation_with_nominee_Ba.Text = reader[50].ToString();
                                    textBox_Nominee_En.Text = reader[51].ToString();
                                    textBox_Nominee_Ba.Text = reader[52].ToString();
                                    textBox_Nominee_Nid.Text = reader[53].ToString();
                                    textBox_Nominee_BID.Text = reader[54].ToString();
                                    date_Nominee_Date_of_Birth.Text = reader[55].ToString();
                                    textBox13.Text = reader[55].ToString();
                                    textBox10.Text = reader[56].ToString();
                                    textBox11.Text = reader[57].ToString();
                                    textBox_Old_Factory_En.Text = reader[58].ToString();
                                    textBox_Old_Factory_Ba.Text = reader[59].ToString();
                                    textBox_OLd_Factory_Address_En.Text = reader[60].ToString();
                                    textBox_OLd_Factory_Address_Ba.Text = reader[61].ToString();
                                    textBox_Total_Expriance.Text = reader[62].ToString();
                                    date_Expriance_From.Text = reader[63].ToString();
                                    date_Expriance_Till.Text = reader[64].ToString();
                                    string extime = reader[65].ToString();
                                    if (extime == "True")
                                    {
                                        checkBox3.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox3.Checked = false;
                                    }
                                    textBox2.Text = reader[66].ToString();
                                    textBox3.Text = reader[67].ToString();
                                    textBox4.Text = reader[68].ToString();
                                    textBox5.Text = reader[69].ToString();
                                    textBox6.Text = reader[70].ToString();
                                    textBox7.Text = reader[71].ToString();
                                    textBox8.Text = reader[72].ToString();
                                    textBox9.Text = reader[73].ToString();
                                    textBox_Nominee_Village_En.Text = reader[74].ToString();
                                    textBox_Nominee_Village_Ba.Text = reader[75].ToString();
                                    textBox_Nominee_Post_En.Text = reader[76].ToString();
                                    textBox_Nominee_Post_Ba.Text = reader[77].ToString();
                                    textBox_Nominee_Police_En.Text = reader[78].ToString();
                                    textBox_Nominee_Police_Ba.Text = reader[79].ToString();
                                    comboBox_Pre_District_En.Text = reader[80].ToString();
                                    comboBox_Pre_District_Ba.Text = reader[81].ToString();
                                    textBox_Total_Expriance_Month.Text = reader[82].ToString();
                                    label54.Text = reader[83].ToString();

                                    textBox16.Text = reader[84].ToString();
                                    dateTimePicker4.Text = reader[85].ToString();
                                    textBox15.Text = reader[86].ToString();

                                    string fast = reader[87].ToString();
                                    if (fast == "True")
                                    {
                                        checkBox4.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox4.Checked = false;
                                    }
                                    dateTimePicker1.Text = reader[88].ToString();
                                    string Secend = reader[89].ToString();
                                    if (Secend == "True")
                                    {
                                        checkBox5.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox5.Checked = false;
                                    }
                                    dateTimePicker2.Text = reader[90].ToString();
                                    string Third = reader[91].ToString();
                                    if (Third == "True")
                                    {
                                        checkBox6.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox6.Checked = false;
                                    }
                                    dateTimePicker3.Text = reader[92].ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                textBox_ID.Text = string.Empty;
                                textBox_Name.Text = string.Empty;
                                textBox_Bangla_Name.Text = string.Empty;
                                date_Joining.Text = string.Empty;
                                date_Probationary.Text = string.Empty;
                                comboBox_Emp_Status.Text = string.Empty;
                                date_Seperation.Text = string.Empty;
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
                                date_Emp_Date_of_Birth.Text = string.Empty;
                                comboBox_marital_Status.Text = string.Empty;
                                comboBox_Religion.Text = string.Empty;
                                textBox_Emp_child.Text = string.Empty;
                                comboBox_Gender.Text = string.Empty;
                                textBox_Emp_Hight.Text = string.Empty;
                                comboBox_Blood_Group.Text = string.Empty;
                                textBox_Tin_no.Text = string.Empty;
                                textBox_Emp_Phone.Text = string.Empty;
                                textBox_Emp_Home_phone.Text = string.Empty;
                                comboBox_Emp_Edu.Text = string.Empty;
                                textBox_Email.Text = string.Empty;
                                comboBox_Per_District_En.Text = string.Empty;
                                comboBox_Per_District_Ba.Text = string.Empty;
                                comboBox_Per_PS_En.Text = string.Empty;
                                comboBox_Per_PS_Ba.Text = string.Empty;
                                comboBox_Per_PO_En.Text = string.Empty;
                                comboBox_per_Po_Ba.Text = string.Empty;
                                comboBox_Per_Vill_En.Text = string.Empty;
                                comboBox_Per_Vill_Ba.Text = string.Empty;
                                comboBox_Pre_Dis_En.Text = string.Empty;
                                comboBox_Pre_Dis_Ba.Text = string.Empty;
                                comboBox_Pre_PS_En.Text = string.Empty;
                                comboBox_Pre_PS_Ba.Text = string.Empty;
                                comboBox_post_office_En.Text = string.Empty;
                                comboBox_post_office_Ba.Text = string.Empty;
                                comboBox_pre_Village.Text = string.Empty;
                                comboBox_Village_Ba.Text = string.Empty;
                                textBox_House_holder_en.Text = string.Empty;
                                textBox_House_Holder_Ba.Text = string.Empty;
                                textBox_House_holder_Phone.Text = string.Empty;
                                comboBox_Emp_Relation_with_nominee_En.Text = string.Empty;
                                textBox_Emp_Relation_with_nominee_Ba.Text = string.Empty;
                                textBox_Nominee_En.Text = string.Empty;
                                textBox_Nominee_Ba.Text = string.Empty;
                                textBox_Nominee_Nid.Text = string.Empty;
                                textBox_Nominee_BID.Text = string.Empty;
                                date_Nominee_Date_of_Birth.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Old_Factory_En.Text = string.Empty;
                                textBox_Old_Factory_Ba.Text = string.Empty;
                                textBox_OLd_Factory_Address_En.Text = string.Empty;
                                textBox_OLd_Factory_Address_Ba.Text = string.Empty;
                                textBox_Total_Expriance.Text = string.Empty;
                                date_Expriance_From.Text = string.Empty;
                                date_Expriance_Till.Text = string.Empty;
                                checkBox3.Checked = false;
                                textBox2.Text = string.Empty;
                                textBox3.Text = string.Empty;
                                textBox4.Text = string.Empty;
                                textBox5.Text = string.Empty;
                                textBox6.Text = string.Empty;
                                textBox7.Text = string.Empty;
                                textBox8.Text = string.Empty;
                                textBox9.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Nominee_Post_En.Text = string.Empty;
                                textBox_Nominee_Post_Ba.Text = string.Empty;
                                textBox_Nominee_Police_En.Text = string.Empty;
                                textBox_Nominee_Police_Ba.Text = string.Empty;
                                comboBox_Pre_District_En.Text = string.Empty;
                                comboBox_Pre_District_Ba.Text = string.Empty;
                                textBox_Total_Expriance_Month.Text = string.Empty;
                                label54.Text = string.Empty;
                                textBox16.Text = string.Empty;
                                dateTimePicker4.Text = string.Empty;
                                textBox15.Text = string.Empty;
                                checkBox4.Checked = false;
                                dateTimePicker1.Text = string.Empty;
                                checkBox5.Checked = false;
                                dateTimePicker2.Text = string.Empty;
                                checkBox6.Checked = false;
                                dateTimePicker3.Text = string.Empty;
                            }
                            reader.Close();
                        }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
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
                                pictureBox_Employee_Photo.Image = new Bitmap(ms);
                            }
                            else
                            {
                                //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            }
                        }
                        con.Close();
                    }
                }
                else
                {
                    try
                    {
                        string sql = "Select * from View_Employee_Personal_information_With_Code where BID='" + textBox17.Text + "'";
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_ID.Text = reader[1].ToString();
                                    textBox_Name.Text = reader[2].ToString();
                                    textBox_Bangla_Name.Text = reader[3].ToString();
                                    date_Joining.Text = reader[4].ToString();
                                    date_Probationary.Text = reader[5].ToString();
                                    comboBox_Emp_Status.Text = reader[6].ToString();
                                    date_Seperation.Text = reader[7].ToString();
                                    textBox_Father_En.Text = reader[8].ToString();
                                    textBox_Father_Ba.Text = reader[9].ToString();
                                    textBox_Mother_En.Text = reader[10].ToString();
                                    textBox_Mother_Ba.Text = reader[11].ToString();
                                    textBox_Husband_En.Text = reader[12].ToString();
                                    textBox_Husband_Ba.Text = reader[13].ToString();
                                    textBox_Wife_En.Text = reader[14].ToString();
                                    textBox_Wife_Ba.Text = reader[15].ToString();
                                    textBox_Emp_NID.Text = reader[16].ToString();
                                    textBox_Emp_BID.Text = reader[17].ToString();
                                    date_Emp_Date_of_Birth.Text = reader[18].ToString();
                                    textBox12.Text = reader[18].ToString();
                                    comboBox_marital_Status.Text = reader[19].ToString();
                                    comboBox_Religion.Text = reader[20].ToString();
                                    textBox_Emp_child.Text = reader[21].ToString();
                                    comboBox_Gender.Text = reader[22].ToString();
                                    textBox_Emp_Hight.Text = reader[23].ToString();
                                    comboBox_Blood_Group.Text = reader[24].ToString();
                                    textBox_Tin_no.Text = reader[25].ToString();
                                    textBox_Emp_Phone.Text = reader[26].ToString();
                                    textBox_Emp_Home_phone.Text = reader[27].ToString();
                                    comboBox_Emp_Edu.Text = reader[28].ToString();
                                    textBox_Email.Text = reader[29].ToString();
                                    comboBox_Per_District_En.Text = reader[30].ToString();
                                    comboBox_Per_District_Ba.Text = reader[31].ToString();
                                    comboBox_Per_PS_En.Text = reader[32].ToString();
                                    comboBox_Per_PS_Ba.Text = reader[33].ToString();
                                    comboBox_Per_PO_En.Text = reader[34].ToString();
                                    comboBox_per_Po_Ba.Text = reader[35].ToString();
                                    comboBox_Per_Vill_En.Text = reader[36].ToString();
                                    comboBox_Per_Vill_Ba.Text = reader[37].ToString();
                                    comboBox_Pre_Dis_En.Text = reader[38].ToString();
                                    comboBox_Pre_Dis_Ba.Text = reader[39].ToString();
                                    comboBox_Pre_PS_En.Text = reader[40].ToString();
                                    comboBox_Pre_PS_Ba.Text = reader[41].ToString();
                                    comboBox_post_office_En.Text = reader[42].ToString();
                                    comboBox_post_office_Ba.Text = reader[43].ToString();
                                    comboBox_pre_Village.Text = reader[44].ToString();
                                    comboBox_Village_Ba.Text = reader[45].ToString();
                                    textBox_House_holder_en.Text = reader[46].ToString();
                                    textBox_House_Holder_Ba.Text = reader[47].ToString();
                                    textBox_House_holder_Phone.Text = reader[48].ToString();
                                    comboBox_Emp_Relation_with_nominee_En.Text = reader[49].ToString();
                                    textBox_Emp_Relation_with_nominee_Ba.Text = reader[50].ToString();
                                    textBox_Nominee_En.Text = reader[51].ToString();
                                    textBox_Nominee_Ba.Text = reader[52].ToString();
                                    textBox_Nominee_Nid.Text = reader[53].ToString();
                                    textBox_Nominee_BID.Text = reader[54].ToString();
                                    date_Nominee_Date_of_Birth.Text = reader[55].ToString();
                                    textBox13.Text = reader[55].ToString();
                                    textBox10.Text = reader[56].ToString();
                                    textBox11.Text = reader[57].ToString();
                                    textBox_Old_Factory_En.Text = reader[58].ToString();
                                    textBox_Old_Factory_Ba.Text = reader[59].ToString();
                                    textBox_OLd_Factory_Address_En.Text = reader[60].ToString();
                                    textBox_OLd_Factory_Address_Ba.Text = reader[61].ToString();
                                    textBox_Total_Expriance.Text = reader[62].ToString();
                                    date_Expriance_From.Text = reader[63].ToString();
                                    date_Expriance_Till.Text = reader[64].ToString();
                                    string extime = reader[65].ToString();
                                    if (extime == "True")
                                    {
                                        checkBox3.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox3.Checked = false;
                                    }
                                    textBox2.Text = reader[66].ToString();
                                    textBox3.Text = reader[67].ToString();
                                    textBox4.Text = reader[68].ToString();
                                    textBox5.Text = reader[69].ToString();
                                    textBox6.Text = reader[70].ToString();
                                    textBox7.Text = reader[71].ToString();
                                    textBox8.Text = reader[72].ToString();
                                    textBox9.Text = reader[73].ToString();
                                    textBox_Nominee_Village_En.Text = reader[74].ToString();
                                    textBox_Nominee_Village_Ba.Text = reader[75].ToString();
                                    textBox_Nominee_Post_En.Text = reader[76].ToString();
                                    textBox_Nominee_Post_Ba.Text = reader[77].ToString();
                                    textBox_Nominee_Police_En.Text = reader[78].ToString();
                                    textBox_Nominee_Police_Ba.Text = reader[79].ToString();
                                    comboBox_Pre_District_En.Text = reader[80].ToString();
                                    comboBox_Pre_District_Ba.Text = reader[81].ToString();
                                    textBox_Total_Expriance_Month.Text = reader[82].ToString();
                                    label54.Text = reader[83].ToString();

                                    textBox16.Text = reader[84].ToString();
                                    dateTimePicker4.Text = reader[85].ToString();
                                    textBox15.Text = reader[86].ToString();

                                    string fast = reader[87].ToString();
                                    if (fast == "True")
                                    {
                                        checkBox4.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox4.Checked = false;
                                    }
                                    dateTimePicker1.Text = reader[88].ToString();
                                    string Secend = reader[89].ToString();
                                    if (Secend == "True")
                                    {
                                        checkBox5.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox5.Checked = false;
                                    }
                                    dateTimePicker2.Text = reader[90].ToString();
                                    string Third = reader[91].ToString();
                                    if (Third == "True")
                                    {
                                        checkBox6.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox6.Checked = false;
                                    }
                                    dateTimePicker3.Text = reader[92].ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                textBox_ID.Text = string.Empty;
                                textBox_Name.Text = string.Empty;
                                textBox_Bangla_Name.Text = string.Empty;
                                date_Joining.Text = string.Empty;
                                date_Probationary.Text = string.Empty;
                                comboBox_Emp_Status.Text = string.Empty;
                                date_Seperation.Text = string.Empty;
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
                                date_Emp_Date_of_Birth.Text = string.Empty;
                                comboBox_marital_Status.Text = string.Empty;
                                comboBox_Religion.Text = string.Empty;
                                textBox_Emp_child.Text = string.Empty;
                                comboBox_Gender.Text = string.Empty;
                                textBox_Emp_Hight.Text = string.Empty;
                                comboBox_Blood_Group.Text = string.Empty;
                                textBox_Tin_no.Text = string.Empty;
                                textBox_Emp_Phone.Text = string.Empty;
                                textBox_Emp_Home_phone.Text = string.Empty;
                                comboBox_Emp_Edu.Text = string.Empty;
                                textBox_Email.Text = string.Empty;
                                comboBox_Per_District_En.Text = string.Empty;
                                comboBox_Per_District_Ba.Text = string.Empty;
                                comboBox_Per_PS_En.Text = string.Empty;
                                comboBox_Per_PS_Ba.Text = string.Empty;
                                comboBox_Per_PO_En.Text = string.Empty;
                                comboBox_per_Po_Ba.Text = string.Empty;
                                comboBox_Per_Vill_En.Text = string.Empty;
                                comboBox_Per_Vill_Ba.Text = string.Empty;
                                comboBox_Pre_Dis_En.Text = string.Empty;
                                comboBox_Pre_Dis_Ba.Text = string.Empty;
                                comboBox_Pre_PS_En.Text = string.Empty;
                                comboBox_Pre_PS_Ba.Text = string.Empty;
                                comboBox_post_office_En.Text = string.Empty;
                                comboBox_post_office_Ba.Text = string.Empty;
                                comboBox_pre_Village.Text = string.Empty;
                                comboBox_Village_Ba.Text = string.Empty;
                                textBox_House_holder_en.Text = string.Empty;
                                textBox_House_Holder_Ba.Text = string.Empty;
                                textBox_House_holder_Phone.Text = string.Empty;
                                comboBox_Emp_Relation_with_nominee_En.Text = string.Empty;
                                textBox_Emp_Relation_with_nominee_Ba.Text = string.Empty;
                                textBox_Nominee_En.Text = string.Empty;
                                textBox_Nominee_Ba.Text = string.Empty;
                                textBox_Nominee_Nid.Text = string.Empty;
                                textBox_Nominee_BID.Text = string.Empty;
                                date_Nominee_Date_of_Birth.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Old_Factory_En.Text = string.Empty;
                                textBox_Old_Factory_Ba.Text = string.Empty;
                                textBox_OLd_Factory_Address_En.Text = string.Empty;
                                textBox_OLd_Factory_Address_Ba.Text = string.Empty;
                                textBox_Total_Expriance.Text = string.Empty;
                                date_Expriance_From.Text = string.Empty;
                                date_Expriance_Till.Text = string.Empty;
                                checkBox3.Checked = false;
                                textBox2.Text = string.Empty;
                                textBox3.Text = string.Empty;
                                textBox4.Text = string.Empty;
                                textBox5.Text = string.Empty;
                                textBox6.Text = string.Empty;
                                textBox7.Text = string.Empty;
                                textBox8.Text = string.Empty;
                                textBox9.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Nominee_Post_En.Text = string.Empty;
                                textBox_Nominee_Post_Ba.Text = string.Empty;
                                textBox_Nominee_Police_En.Text = string.Empty;
                                textBox_Nominee_Police_Ba.Text = string.Empty;
                                comboBox_Pre_District_En.Text = string.Empty;
                                comboBox_Pre_District_Ba.Text = string.Empty;
                                textBox_Total_Expriance_Month.Text = string.Empty;
                                label54.Text = string.Empty;
                                textBox16.Text = string.Empty;
                                dateTimePicker4.Text = string.Empty;
                                textBox15.Text = string.Empty;
                                checkBox4.Checked = false;
                                dateTimePicker1.Text = string.Empty;
                                checkBox5.Checked = false;
                                dateTimePicker2.Text = string.Empty;
                                checkBox6.Checked = false;
                                dateTimePicker3.Text = string.Empty;
                            }
                            reader.Close();
                        }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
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
                                pictureBox_Employee_Photo.Image = new Bitmap(ms);
                            }
                            else
                            {
                                //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            }
                        }
                        con.Close();
                    }
                }
                if (comboBox_Emp_Status.Text == "Active")
                {
                    label45.Visible = false;
                    date_Seperation.Visible = false;
                }
                else
                {
                    label45.Visible = true;
                    date_Seperation.Visible = true;
                }
                if (label54.Text == "1")
                {
                    textBox_Name.Enabled = false;
                    textBox_Bangla_Name.Enabled = false;
                    date_Joining.Enabled = false;
                    date_Probationary.Enabled = false;
                    comboBox_Emp_Status.Enabled = false;
                    date_Seperation.Enabled = false;
                    textBox_Father_En.Enabled = false;
                    textBox_Father_Ba.Enabled = false;
                    textBox_Mother_En.Enabled = false;
                    textBox_Mother_Ba.Enabled = false;
                    textBox_Husband_En.Enabled = false;
                    textBox_Husband_Ba.Enabled = false;
                    textBox_Wife_En.Enabled = false;
                    textBox_Wife_Ba.Enabled = false;
                    textBox_Emp_NID.Enabled = false;
                    textBox_Emp_BID.Enabled = false;
                    date_Emp_Date_of_Birth.Enabled = false;
                    textBox12.Enabled = false;
                    comboBox_marital_Status.Enabled = false;
                    comboBox_Religion.Enabled = false;
                    textBox_Emp_child.Enabled = false;
                    comboBox_Gender.Enabled = false;
                    textBox_Emp_Hight.Enabled = false;
                    comboBox_Blood_Group.Enabled = false;
                    textBox_Tin_no.Enabled = false;
                    textBox_Emp_Phone.Enabled = false;
                    textBox_Emp_Home_phone.Enabled = false;
                    comboBox_Emp_Edu.Enabled = false;
                    textBox_Email.Enabled = false;
                    comboBox_Per_District_En.Enabled = false;
                    comboBox_Per_District_Ba.Enabled = false;
                    comboBox_Per_PS_En.Enabled = false;
                    comboBox_Per_PS_Ba.Enabled = false;
                    comboBox_Per_PO_En.Enabled = false;
                    comboBox_per_Po_Ba.Enabled = false;
                    comboBox_Per_Vill_En.Enabled = false;
                    comboBox_Per_Vill_Ba.Enabled = false;
                    comboBox_Pre_Dis_En.Enabled = false;
                    comboBox_Pre_Dis_Ba.Enabled = false;
                    comboBox_Pre_PS_En.Enabled = false;
                    comboBox_Pre_PS_Ba.Enabled = false;
                    comboBox_post_office_En.Enabled = false;
                    comboBox_post_office_Ba.Enabled = false;
                    comboBox_pre_Village.Enabled = false;
                    comboBox_Village_Ba.Enabled = false;
                    textBox_House_holder_en.Enabled = false;
                    textBox_House_Holder_Ba.Enabled = false;
                    textBox_House_holder_Phone.Enabled = false;
                    comboBox_Emp_Relation_with_nominee_En.Enabled = false;
                    textBox_Emp_Relation_with_nominee_Ba.Enabled = false;
                    textBox_Nominee_En.Enabled = false;
                    textBox_Nominee_Ba.Enabled = false;
                    textBox_Nominee_Nid.Enabled = false;
                    textBox_Nominee_BID.Enabled = false;
                    date_Nominee_Date_of_Birth.Enabled = false;
                    textBox13.Enabled = false;
                    textBox10.Enabled = false;
                    textBox11.Enabled = false;
                    textBox_Old_Factory_En.Enabled = false;
                    textBox_Old_Factory_Ba.Enabled = false;
                    textBox_OLd_Factory_Address_En.Enabled = false;
                    textBox_OLd_Factory_Address_Ba.Enabled = false;
                    textBox_Total_Expriance.Enabled = false;
                    date_Expriance_From.Enabled = false;
                    date_Expriance_Till.Enabled = false;
                    checkBox3.Enabled = false;
                    checkBox3.Enabled = false;
                    textBox2.Enabled = false;
                    textBox3.Enabled = false;
                    textBox4.Enabled = false;
                    textBox5.Enabled = false;
                    textBox6.Enabled = false;
                    textBox7.Enabled = false;
                    textBox8.Enabled = false;
                    textBox9.Enabled = false;
                    textBox_Nominee_Village_En.Enabled = false;
                    textBox_Nominee_Village_Ba.Enabled = false;
                    textBox_Nominee_Post_En.Enabled = false;
                    textBox_Nominee_Post_Ba.Enabled = false;
                    textBox_Nominee_Police_En.Enabled = false;
                    textBox_Nominee_Police_Ba.Enabled = false;
                    comboBox_Pre_District_En.Enabled = false;
                    comboBox_Pre_District_Ba.Enabled = false;
                    textBox_Total_Expriance_Month.Enabled = false;
                }
                else
                {
                    textBox_Name.Enabled = true;
                    textBox_Bangla_Name.Enabled = true;
                    date_Joining.Enabled = true;
                    date_Probationary.Enabled = true;
                    comboBox_Emp_Status.Enabled = true;
                    date_Seperation.Enabled = true;
                    textBox_Father_En.Enabled = true;
                    textBox_Father_Ba.Enabled = true;
                    textBox_Mother_En.Enabled = true;
                    textBox_Mother_Ba.Enabled = true;
                    textBox_Husband_En.Enabled = true;
                    textBox_Husband_Ba.Enabled = true;
                    textBox_Wife_En.Enabled = true;
                    textBox_Wife_Ba.Enabled = true;
                    textBox_Emp_NID.Enabled = true;
                    textBox_Emp_BID.Enabled = true;
                    date_Emp_Date_of_Birth.Enabled = true;
                    textBox12.Enabled = true;
                    comboBox_marital_Status.Enabled = true;
                    comboBox_Religion.Enabled = true;
                    textBox_Emp_child.Enabled = true;
                    comboBox_Gender.Enabled = true;
                    textBox_Emp_Hight.Enabled = true;
                    comboBox_Blood_Group.Enabled = true;
                    textBox_Tin_no.Enabled = true;
                    textBox_Emp_Phone.Enabled = true;
                    textBox_Emp_Home_phone.Enabled = true;
                    comboBox_Emp_Edu.Enabled = true;
                    textBox_Email.Enabled = true;
                    comboBox_Per_District_En.Enabled = true;
                    comboBox_Per_District_Ba.Enabled = true;
                    comboBox_Per_PS_En.Enabled = true;
                    comboBox_Per_PS_Ba.Enabled = true;
                    comboBox_Per_PO_En.Enabled = true;
                    comboBox_per_Po_Ba.Enabled = true;
                    comboBox_Per_Vill_En.Enabled = true;
                    comboBox_Per_Vill_Ba.Enabled = true;
                    comboBox_Pre_Dis_En.Enabled = true;
                    comboBox_Pre_Dis_Ba.Enabled = true;
                    comboBox_Pre_PS_En.Enabled = true;
                    comboBox_Pre_PS_Ba.Enabled = true;
                    comboBox_post_office_En.Enabled = true;
                    comboBox_post_office_Ba.Enabled = true;
                    comboBox_pre_Village.Enabled = true;
                    comboBox_Village_Ba.Enabled = true;
                    textBox_House_holder_en.Enabled = true;
                    textBox_House_Holder_Ba.Enabled = true;
                    textBox_House_holder_Phone.Enabled = true;
                    comboBox_Emp_Relation_with_nominee_En.Enabled = true;
                    textBox_Emp_Relation_with_nominee_Ba.Enabled = true;
                    textBox_Nominee_En.Enabled = true;
                    textBox_Nominee_Ba.Enabled = true;
                    textBox_Nominee_Nid.Enabled = true;
                    textBox_Nominee_BID.Enabled = true;
                    date_Nominee_Date_of_Birth.Enabled = true;
                    textBox13.Enabled = true;
                    textBox10.Enabled = true;
                    textBox11.Enabled = true;
                    textBox_Old_Factory_En.Enabled = true;
                    textBox_Old_Factory_Ba.Enabled = true;
                    textBox_OLd_Factory_Address_En.Enabled = true;
                    textBox_OLd_Factory_Address_Ba.Enabled = true;
                    textBox_Total_Expriance.Enabled = true;
                    date_Expriance_From.Enabled = true;
                    date_Expriance_Till.Enabled = true;
                    checkBox3.Enabled = true;
                    checkBox3.Enabled = true;
                    textBox2.Enabled = true;
                    textBox3.Enabled = true;
                    textBox4.Enabled = true;
                    textBox5.Enabled = true;
                    textBox6.Enabled = true;
                    textBox7.Enabled = true;
                    textBox8.Enabled = true;
                    textBox9.Enabled = true;
                    textBox_Nominee_Village_En.Enabled = true;
                    textBox_Nominee_Village_Ba.Enabled = true;
                    textBox_Nominee_Post_En.Enabled = true;
                    textBox_Nominee_Post_Ba.Enabled = true;
                    textBox_Nominee_Police_En.Enabled = true;
                    textBox_Nominee_Police_Ba.Enabled = true;
                    comboBox_Pre_District_En.Enabled = true;
                    comboBox_Pre_District_Ba.Enabled = true;
                    textBox_Total_Expriance_Month.Enabled = true;
                }
                {
                    if (textBox16.Text == "No" || textBox16.Text == "Registered")
                    {
                        checkBox4.Checked = false;
                        checkBox5.Checked = false;
                        checkBox6.Checked = false;
                        checkBox4.Enabled = false;
                        checkBox5.Enabled = false;
                        checkBox6.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        dateTimePicker2.Enabled = false;
                        dateTimePicker3.Enabled = false;
                        dateTimePicker4.Visible = false;
                        dateTimePicker4.Enabled = false;
                        textBox15.Enabled = false;
                    }
                    else
                    {
                        checkBox4.Enabled = true;
                        checkBox5.Enabled = true;
                        checkBox6.Enabled = true;
                        dateTimePicker4.Visible = false;
                        dateTimePicker4.Enabled = false;
                        textBox15.Enabled = true;
                    }
                    if (textBox16.Text == "Registered")
                    {
                        dateTimePicker4.Visible = true;
                        dateTimePicker4.Enabled = true;
                    }
                }
            }
        }

        private void Employee_Verify_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false; 
            if (textBox18.Text == "Fame Apparels Limited")
            {
                SqlConnection con = new SqlConnection();
                Varify_Connection_Apparels Bip = new Varify_Connection_Apparels();
                SqlCommand cmd;

                if (comboBox1.Text == "NID")
                {
                    try
                    {
                        string sql = "Select * from View_Employee_Personal_information_With_Code where NID='" + textBox17.Text + "'";
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_ID.Text = reader[1].ToString();
                                    textBox_Name.Text = reader[2].ToString();
                                    textBox_Bangla_Name.Text = reader[3].ToString();
                                    date_Joining.Text = reader[4].ToString();
                                    date_Probationary.Text = reader[5].ToString();
                                    comboBox_Emp_Status.Text = reader[6].ToString();
                                    date_Seperation.Text = reader[7].ToString();
                                    textBox_Father_En.Text = reader[8].ToString();
                                    textBox_Father_Ba.Text = reader[9].ToString();
                                    textBox_Mother_En.Text = reader[10].ToString();
                                    textBox_Mother_Ba.Text = reader[11].ToString();
                                    textBox_Husband_En.Text = reader[12].ToString();
                                    textBox_Husband_Ba.Text = reader[13].ToString();
                                    textBox_Wife_En.Text = reader[14].ToString();
                                    textBox_Wife_Ba.Text = reader[15].ToString();
                                    textBox_Emp_NID.Text = reader[16].ToString();
                                    textBox_Emp_BID.Text = reader[17].ToString();
                                    date_Emp_Date_of_Birth.Text = reader[18].ToString();
                                    textBox12.Text = reader[18].ToString();
                                    comboBox_marital_Status.Text = reader[19].ToString();
                                    comboBox_Religion.Text = reader[20].ToString();
                                    textBox_Emp_child.Text = reader[21].ToString();
                                    comboBox_Gender.Text = reader[22].ToString();
                                    textBox_Emp_Hight.Text = reader[23].ToString();
                                    comboBox_Blood_Group.Text = reader[24].ToString();
                                    textBox_Tin_no.Text = reader[25].ToString();
                                    textBox_Emp_Phone.Text = reader[26].ToString();
                                    textBox_Emp_Home_phone.Text = reader[27].ToString();
                                    comboBox_Emp_Edu.Text = reader[28].ToString();
                                    textBox_Email.Text = reader[29].ToString();
                                    comboBox_Per_District_En.Text = reader[30].ToString();
                                    comboBox_Per_District_Ba.Text = reader[31].ToString();
                                    comboBox_Per_PS_En.Text = reader[32].ToString();
                                    comboBox_Per_PS_Ba.Text = reader[33].ToString();
                                    comboBox_Per_PO_En.Text = reader[34].ToString();
                                    comboBox_per_Po_Ba.Text = reader[35].ToString();
                                    comboBox_Per_Vill_En.Text = reader[36].ToString();
                                    comboBox_Per_Vill_Ba.Text = reader[37].ToString();
                                    comboBox_Pre_Dis_En.Text = reader[38].ToString();
                                    comboBox_Pre_Dis_Ba.Text = reader[39].ToString();
                                    comboBox_Pre_PS_En.Text = reader[40].ToString();
                                    comboBox_Pre_PS_Ba.Text = reader[41].ToString();
                                    comboBox_post_office_En.Text = reader[42].ToString();
                                    comboBox_post_office_Ba.Text = reader[43].ToString();
                                    comboBox_pre_Village.Text = reader[44].ToString();
                                    comboBox_Village_Ba.Text = reader[45].ToString();
                                    textBox_House_holder_en.Text = reader[46].ToString();
                                    textBox_House_Holder_Ba.Text = reader[47].ToString();
                                    textBox_House_holder_Phone.Text = reader[48].ToString();
                                    comboBox_Emp_Relation_with_nominee_En.Text = reader[49].ToString();
                                    textBox_Emp_Relation_with_nominee_Ba.Text = reader[50].ToString();
                                    textBox_Nominee_En.Text = reader[51].ToString();
                                    textBox_Nominee_Ba.Text = reader[52].ToString();
                                    textBox_Nominee_Nid.Text = reader[53].ToString();
                                    textBox_Nominee_BID.Text = reader[54].ToString();
                                    date_Nominee_Date_of_Birth.Text = reader[55].ToString();
                                    textBox13.Text = reader[55].ToString();
                                    textBox10.Text = reader[56].ToString();
                                    textBox11.Text = reader[57].ToString();
                                    textBox_Old_Factory_En.Text = reader[58].ToString();
                                    textBox_Old_Factory_Ba.Text = reader[59].ToString();
                                    textBox_OLd_Factory_Address_En.Text = reader[60].ToString();
                                    textBox_OLd_Factory_Address_Ba.Text = reader[61].ToString();
                                    textBox_Total_Expriance.Text = reader[62].ToString();
                                    date_Expriance_From.Text = reader[63].ToString();
                                    date_Expriance_Till.Text = reader[64].ToString();
                                    string extime = reader[65].ToString();
                                    if (extime == "True")
                                    {
                                        checkBox3.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox3.Checked = false;
                                    }
                                    textBox2.Text = reader[66].ToString();
                                    textBox3.Text = reader[67].ToString();
                                    textBox4.Text = reader[68].ToString();
                                    textBox5.Text = reader[69].ToString();
                                    textBox6.Text = reader[70].ToString();
                                    textBox7.Text = reader[71].ToString();
                                    textBox8.Text = reader[72].ToString();
                                    textBox9.Text = reader[73].ToString();
                                    textBox_Nominee_Village_En.Text = reader[74].ToString();
                                    textBox_Nominee_Village_Ba.Text = reader[75].ToString();
                                    textBox_Nominee_Post_En.Text = reader[76].ToString();
                                    textBox_Nominee_Post_Ba.Text = reader[77].ToString();
                                    textBox_Nominee_Police_En.Text = reader[78].ToString();
                                    textBox_Nominee_Police_Ba.Text = reader[79].ToString();
                                    comboBox_Pre_District_En.Text = reader[80].ToString();
                                    comboBox_Pre_District_Ba.Text = reader[81].ToString();
                                    textBox_Total_Expriance_Month.Text = reader[82].ToString();
                                    label54.Text = reader[83].ToString();

                                    textBox16.Text = reader[84].ToString();
                                    dateTimePicker4.Text = reader[85].ToString();
                                    textBox15.Text = reader[86].ToString();

                                    string fast = reader[87].ToString();
                                    if (fast == "True")
                                    {
                                        checkBox4.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox4.Checked = false;
                                    }
                                    dateTimePicker1.Text = reader[88].ToString();
                                    string Secend = reader[89].ToString();
                                    if (Secend == "True")
                                    {
                                        checkBox5.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox5.Checked = false;
                                    }
                                    dateTimePicker2.Text = reader[90].ToString();
                                    string Third = reader[91].ToString();
                                    if (Third == "True")
                                    {
                                        checkBox6.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox6.Checked = false;
                                    }
                                    dateTimePicker3.Text = reader[92].ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                textBox_ID.Text = string.Empty;
                                textBox_Name.Text = string.Empty;
                                textBox_Bangla_Name.Text = string.Empty;
                                date_Joining.Text = string.Empty;
                                date_Probationary.Text = string.Empty;
                                comboBox_Emp_Status.Text = string.Empty;
                                date_Seperation.Text = string.Empty;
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
                                date_Emp_Date_of_Birth.Text = string.Empty;
                                comboBox_marital_Status.Text = string.Empty;
                                comboBox_Religion.Text = string.Empty;
                                textBox_Emp_child.Text = string.Empty;
                                comboBox_Gender.Text = string.Empty;
                                textBox_Emp_Hight.Text = string.Empty;
                                comboBox_Blood_Group.Text = string.Empty;
                                textBox_Tin_no.Text = string.Empty;
                                textBox_Emp_Phone.Text = string.Empty;
                                textBox_Emp_Home_phone.Text = string.Empty;
                                comboBox_Emp_Edu.Text = string.Empty;
                                textBox_Email.Text = string.Empty;
                                comboBox_Per_District_En.Text = string.Empty;
                                comboBox_Per_District_Ba.Text = string.Empty;
                                comboBox_Per_PS_En.Text = string.Empty;
                                comboBox_Per_PS_Ba.Text = string.Empty;
                                comboBox_Per_PO_En.Text = string.Empty;
                                comboBox_per_Po_Ba.Text = string.Empty;
                                comboBox_Per_Vill_En.Text = string.Empty;
                                comboBox_Per_Vill_Ba.Text = string.Empty;
                                comboBox_Pre_Dis_En.Text = string.Empty;
                                comboBox_Pre_Dis_Ba.Text = string.Empty;
                                comboBox_Pre_PS_En.Text = string.Empty;
                                comboBox_Pre_PS_Ba.Text = string.Empty;
                                comboBox_post_office_En.Text = string.Empty;
                                comboBox_post_office_Ba.Text = string.Empty;
                                comboBox_pre_Village.Text = string.Empty;
                                comboBox_Village_Ba.Text = string.Empty;
                                textBox_House_holder_en.Text = string.Empty;
                                textBox_House_Holder_Ba.Text = string.Empty;
                                textBox_House_holder_Phone.Text = string.Empty;
                                comboBox_Emp_Relation_with_nominee_En.Text = string.Empty;
                                textBox_Emp_Relation_with_nominee_Ba.Text = string.Empty;
                                textBox_Nominee_En.Text = string.Empty;
                                textBox_Nominee_Ba.Text = string.Empty;
                                textBox_Nominee_Nid.Text = string.Empty;
                                textBox_Nominee_BID.Text = string.Empty;
                                date_Nominee_Date_of_Birth.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Old_Factory_En.Text = string.Empty;
                                textBox_Old_Factory_Ba.Text = string.Empty;
                                textBox_OLd_Factory_Address_En.Text = string.Empty;
                                textBox_OLd_Factory_Address_Ba.Text = string.Empty;
                                textBox_Total_Expriance.Text = string.Empty;
                                date_Expriance_From.Text = string.Empty;
                                date_Expriance_Till.Text = string.Empty;
                                checkBox3.Checked = false;
                                textBox2.Text = string.Empty;
                                textBox3.Text = string.Empty;
                                textBox4.Text = string.Empty;
                                textBox5.Text = string.Empty;
                                textBox6.Text = string.Empty;
                                textBox7.Text = string.Empty;
                                textBox8.Text = string.Empty;
                                textBox9.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Nominee_Post_En.Text = string.Empty;
                                textBox_Nominee_Post_Ba.Text = string.Empty;
                                textBox_Nominee_Police_En.Text = string.Empty;
                                textBox_Nominee_Police_Ba.Text = string.Empty;
                                comboBox_Pre_District_En.Text = string.Empty;
                                comboBox_Pre_District_Ba.Text = string.Empty;
                                textBox_Total_Expriance_Month.Text = string.Empty;
                                label54.Text = string.Empty;
                                textBox16.Text = string.Empty;
                                dateTimePicker4.Text = string.Empty;
                                textBox15.Text = string.Empty;
                                checkBox4.Checked = false;
                                dateTimePicker1.Text = string.Empty;
                                checkBox5.Checked = false;
                                dateTimePicker2.Text = string.Empty;
                                checkBox6.Checked = false;
                                dateTimePicker3.Text = string.Empty;
                            }
                            reader.Close();
                        }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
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
                                pictureBox_Employee_Photo.Image = new Bitmap(ms);
                            }
                            else
                            {
                                //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            }
                        }
                        con.Close();
                    }
                }
                else
                {
                    try
                    {
                        string sql = "Select * from View_Employee_Personal_information_With_Code where BID='" + textBox17.Text + "'";
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_ID.Text = reader[1].ToString();
                                    textBox_Name.Text = reader[2].ToString();
                                    textBox_Bangla_Name.Text = reader[3].ToString();
                                    date_Joining.Text = reader[4].ToString();
                                    date_Probationary.Text = reader[5].ToString();
                                    comboBox_Emp_Status.Text = reader[6].ToString();
                                    date_Seperation.Text = reader[7].ToString();
                                    textBox_Father_En.Text = reader[8].ToString();
                                    textBox_Father_Ba.Text = reader[9].ToString();
                                    textBox_Mother_En.Text = reader[10].ToString();
                                    textBox_Mother_Ba.Text = reader[11].ToString();
                                    textBox_Husband_En.Text = reader[12].ToString();
                                    textBox_Husband_Ba.Text = reader[13].ToString();
                                    textBox_Wife_En.Text = reader[14].ToString();
                                    textBox_Wife_Ba.Text = reader[15].ToString();
                                    textBox_Emp_NID.Text = reader[16].ToString();
                                    textBox_Emp_BID.Text = reader[17].ToString();
                                    date_Emp_Date_of_Birth.Text = reader[18].ToString();
                                    textBox12.Text = reader[18].ToString();
                                    comboBox_marital_Status.Text = reader[19].ToString();
                                    comboBox_Religion.Text = reader[20].ToString();
                                    textBox_Emp_child.Text = reader[21].ToString();
                                    comboBox_Gender.Text = reader[22].ToString();
                                    textBox_Emp_Hight.Text = reader[23].ToString();
                                    comboBox_Blood_Group.Text = reader[24].ToString();
                                    textBox_Tin_no.Text = reader[25].ToString();
                                    textBox_Emp_Phone.Text = reader[26].ToString();
                                    textBox_Emp_Home_phone.Text = reader[27].ToString();
                                    comboBox_Emp_Edu.Text = reader[28].ToString();
                                    textBox_Email.Text = reader[29].ToString();
                                    comboBox_Per_District_En.Text = reader[30].ToString();
                                    comboBox_Per_District_Ba.Text = reader[31].ToString();
                                    comboBox_Per_PS_En.Text = reader[32].ToString();
                                    comboBox_Per_PS_Ba.Text = reader[33].ToString();
                                    comboBox_Per_PO_En.Text = reader[34].ToString();
                                    comboBox_per_Po_Ba.Text = reader[35].ToString();
                                    comboBox_Per_Vill_En.Text = reader[36].ToString();
                                    comboBox_Per_Vill_Ba.Text = reader[37].ToString();
                                    comboBox_Pre_Dis_En.Text = reader[38].ToString();
                                    comboBox_Pre_Dis_Ba.Text = reader[39].ToString();
                                    comboBox_Pre_PS_En.Text = reader[40].ToString();
                                    comboBox_Pre_PS_Ba.Text = reader[41].ToString();
                                    comboBox_post_office_En.Text = reader[42].ToString();
                                    comboBox_post_office_Ba.Text = reader[43].ToString();
                                    comboBox_pre_Village.Text = reader[44].ToString();
                                    comboBox_Village_Ba.Text = reader[45].ToString();
                                    textBox_House_holder_en.Text = reader[46].ToString();
                                    textBox_House_Holder_Ba.Text = reader[47].ToString();
                                    textBox_House_holder_Phone.Text = reader[48].ToString();
                                    comboBox_Emp_Relation_with_nominee_En.Text = reader[49].ToString();
                                    textBox_Emp_Relation_with_nominee_Ba.Text = reader[50].ToString();
                                    textBox_Nominee_En.Text = reader[51].ToString();
                                    textBox_Nominee_Ba.Text = reader[52].ToString();
                                    textBox_Nominee_Nid.Text = reader[53].ToString();
                                    textBox_Nominee_BID.Text = reader[54].ToString();
                                    date_Nominee_Date_of_Birth.Text = reader[55].ToString();
                                    textBox13.Text = reader[55].ToString();
                                    textBox10.Text = reader[56].ToString();
                                    textBox11.Text = reader[57].ToString();
                                    textBox_Old_Factory_En.Text = reader[58].ToString();
                                    textBox_Old_Factory_Ba.Text = reader[59].ToString();
                                    textBox_OLd_Factory_Address_En.Text = reader[60].ToString();
                                    textBox_OLd_Factory_Address_Ba.Text = reader[61].ToString();
                                    textBox_Total_Expriance.Text = reader[62].ToString();
                                    date_Expriance_From.Text = reader[63].ToString();
                                    date_Expriance_Till.Text = reader[64].ToString();
                                    string extime = reader[65].ToString();
                                    if (extime == "True")
                                    {
                                        checkBox3.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox3.Checked = false;
                                    }
                                    textBox2.Text = reader[66].ToString();
                                    textBox3.Text = reader[67].ToString();
                                    textBox4.Text = reader[68].ToString();
                                    textBox5.Text = reader[69].ToString();
                                    textBox6.Text = reader[70].ToString();
                                    textBox7.Text = reader[71].ToString();
                                    textBox8.Text = reader[72].ToString();
                                    textBox9.Text = reader[73].ToString();
                                    textBox_Nominee_Village_En.Text = reader[74].ToString();
                                    textBox_Nominee_Village_Ba.Text = reader[75].ToString();
                                    textBox_Nominee_Post_En.Text = reader[76].ToString();
                                    textBox_Nominee_Post_Ba.Text = reader[77].ToString();
                                    textBox_Nominee_Police_En.Text = reader[78].ToString();
                                    textBox_Nominee_Police_Ba.Text = reader[79].ToString();
                                    comboBox_Pre_District_En.Text = reader[80].ToString();
                                    comboBox_Pre_District_Ba.Text = reader[81].ToString();
                                    textBox_Total_Expriance_Month.Text = reader[82].ToString();
                                    label54.Text = reader[83].ToString();

                                    textBox16.Text = reader[84].ToString();
                                    dateTimePicker4.Text = reader[85].ToString();
                                    textBox15.Text = reader[86].ToString();

                                    string fast = reader[87].ToString();
                                    if (fast == "True")
                                    {
                                        checkBox4.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox4.Checked = false;
                                    }
                                    dateTimePicker1.Text = reader[88].ToString();
                                    string Secend = reader[89].ToString();
                                    if (Secend == "True")
                                    {
                                        checkBox5.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox5.Checked = false;
                                    }
                                    dateTimePicker2.Text = reader[90].ToString();
                                    string Third = reader[91].ToString();
                                    if (Third == "True")
                                    {
                                        checkBox6.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox6.Checked = false;
                                    }
                                    dateTimePicker3.Text = reader[92].ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                textBox_ID.Text = string.Empty;
                                textBox_Name.Text = string.Empty;
                                textBox_Bangla_Name.Text = string.Empty;
                                date_Joining.Text = string.Empty;
                                date_Probationary.Text = string.Empty;
                                comboBox_Emp_Status.Text = string.Empty;
                                date_Seperation.Text = string.Empty;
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
                                date_Emp_Date_of_Birth.Text = string.Empty;
                                comboBox_marital_Status.Text = string.Empty;
                                comboBox_Religion.Text = string.Empty;
                                textBox_Emp_child.Text = string.Empty;
                                comboBox_Gender.Text = string.Empty;
                                textBox_Emp_Hight.Text = string.Empty;
                                comboBox_Blood_Group.Text = string.Empty;
                                textBox_Tin_no.Text = string.Empty;
                                textBox_Emp_Phone.Text = string.Empty;
                                textBox_Emp_Home_phone.Text = string.Empty;
                                comboBox_Emp_Edu.Text = string.Empty;
                                textBox_Email.Text = string.Empty;
                                comboBox_Per_District_En.Text = string.Empty;
                                comboBox_Per_District_Ba.Text = string.Empty;
                                comboBox_Per_PS_En.Text = string.Empty;
                                comboBox_Per_PS_Ba.Text = string.Empty;
                                comboBox_Per_PO_En.Text = string.Empty;
                                comboBox_per_Po_Ba.Text = string.Empty;
                                comboBox_Per_Vill_En.Text = string.Empty;
                                comboBox_Per_Vill_Ba.Text = string.Empty;
                                comboBox_Pre_Dis_En.Text = string.Empty;
                                comboBox_Pre_Dis_Ba.Text = string.Empty;
                                comboBox_Pre_PS_En.Text = string.Empty;
                                comboBox_Pre_PS_Ba.Text = string.Empty;
                                comboBox_post_office_En.Text = string.Empty;
                                comboBox_post_office_Ba.Text = string.Empty;
                                comboBox_pre_Village.Text = string.Empty;
                                comboBox_Village_Ba.Text = string.Empty;
                                textBox_House_holder_en.Text = string.Empty;
                                textBox_House_Holder_Ba.Text = string.Empty;
                                textBox_House_holder_Phone.Text = string.Empty;
                                comboBox_Emp_Relation_with_nominee_En.Text = string.Empty;
                                textBox_Emp_Relation_with_nominee_Ba.Text = string.Empty;
                                textBox_Nominee_En.Text = string.Empty;
                                textBox_Nominee_Ba.Text = string.Empty;
                                textBox_Nominee_Nid.Text = string.Empty;
                                textBox_Nominee_BID.Text = string.Empty;
                                date_Nominee_Date_of_Birth.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Old_Factory_En.Text = string.Empty;
                                textBox_Old_Factory_Ba.Text = string.Empty;
                                textBox_OLd_Factory_Address_En.Text = string.Empty;
                                textBox_OLd_Factory_Address_Ba.Text = string.Empty;
                                textBox_Total_Expriance.Text = string.Empty;
                                date_Expriance_From.Text = string.Empty;
                                date_Expriance_Till.Text = string.Empty;
                                checkBox3.Checked = false;
                                textBox2.Text = string.Empty;
                                textBox3.Text = string.Empty;
                                textBox4.Text = string.Empty;
                                textBox5.Text = string.Empty;
                                textBox6.Text = string.Empty;
                                textBox7.Text = string.Empty;
                                textBox8.Text = string.Empty;
                                textBox9.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Nominee_Post_En.Text = string.Empty;
                                textBox_Nominee_Post_Ba.Text = string.Empty;
                                textBox_Nominee_Police_En.Text = string.Empty;
                                textBox_Nominee_Police_Ba.Text = string.Empty;
                                comboBox_Pre_District_En.Text = string.Empty;
                                comboBox_Pre_District_Ba.Text = string.Empty;
                                textBox_Total_Expriance_Month.Text = string.Empty;
                                label54.Text = string.Empty;
                                textBox16.Text = string.Empty;
                                dateTimePicker4.Text = string.Empty;
                                textBox15.Text = string.Empty;
                                checkBox4.Checked = false;
                                dateTimePicker1.Text = string.Empty;
                                checkBox5.Checked = false;
                                dateTimePicker2.Text = string.Empty;
                                checkBox6.Checked = false;
                                dateTimePicker3.Text = string.Empty;
                            }
                            reader.Close();
                        }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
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
                                pictureBox_Employee_Photo.Image = new Bitmap(ms);
                            }
                            else
                            {
                                //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            }
                        }
                        con.Close();
                    }
                }
                if (comboBox_Emp_Status.Text == "Active")
                {
                    label45.Visible = false;
                    date_Seperation.Visible = false;
                }
                else
                {
                    label45.Visible = true;
                    date_Seperation.Visible = true;
                }
                if (label54.Text == "1")
                {
                    textBox_Name.Enabled = false;
                    textBox_Bangla_Name.Enabled = false;
                    date_Joining.Enabled = false;
                    date_Probationary.Enabled = false;
                    comboBox_Emp_Status.Enabled = false;
                    date_Seperation.Enabled = false;
                    textBox_Father_En.Enabled = false;
                    textBox_Father_Ba.Enabled = false;
                    textBox_Mother_En.Enabled = false;
                    textBox_Mother_Ba.Enabled = false;
                    textBox_Husband_En.Enabled = false;
                    textBox_Husband_Ba.Enabled = false;
                    textBox_Wife_En.Enabled = false;
                    textBox_Wife_Ba.Enabled = false;
                    textBox_Emp_NID.Enabled = false;
                    textBox_Emp_BID.Enabled = false;
                    date_Emp_Date_of_Birth.Enabled = false;
                    textBox12.Enabled = false;
                    comboBox_marital_Status.Enabled = false;
                    comboBox_Religion.Enabled = false;
                    textBox_Emp_child.Enabled = false;
                    comboBox_Gender.Enabled = false;
                    textBox_Emp_Hight.Enabled = false;
                    comboBox_Blood_Group.Enabled = false;
                    textBox_Tin_no.Enabled = false;
                    textBox_Emp_Phone.Enabled = false;
                    textBox_Emp_Home_phone.Enabled = false;
                    comboBox_Emp_Edu.Enabled = false;
                    textBox_Email.Enabled = false;
                    comboBox_Per_District_En.Enabled = false;
                    comboBox_Per_District_Ba.Enabled = false;
                    comboBox_Per_PS_En.Enabled = false;
                    comboBox_Per_PS_Ba.Enabled = false;
                    comboBox_Per_PO_En.Enabled = false;
                    comboBox_per_Po_Ba.Enabled = false;
                    comboBox_Per_Vill_En.Enabled = false;
                    comboBox_Per_Vill_Ba.Enabled = false;
                    comboBox_Pre_Dis_En.Enabled = false;
                    comboBox_Pre_Dis_Ba.Enabled = false;
                    comboBox_Pre_PS_En.Enabled = false;
                    comboBox_Pre_PS_Ba.Enabled = false;
                    comboBox_post_office_En.Enabled = false;
                    comboBox_post_office_Ba.Enabled = false;
                    comboBox_pre_Village.Enabled = false;
                    comboBox_Village_Ba.Enabled = false;
                    textBox_House_holder_en.Enabled = false;
                    textBox_House_Holder_Ba.Enabled = false;
                    textBox_House_holder_Phone.Enabled = false;
                    comboBox_Emp_Relation_with_nominee_En.Enabled = false;
                    textBox_Emp_Relation_with_nominee_Ba.Enabled = false;
                    textBox_Nominee_En.Enabled = false;
                    textBox_Nominee_Ba.Enabled = false;
                    textBox_Nominee_Nid.Enabled = false;
                    textBox_Nominee_BID.Enabled = false;
                    date_Nominee_Date_of_Birth.Enabled = false;
                    textBox13.Enabled = false;
                    textBox10.Enabled = false;
                    textBox11.Enabled = false;
                    textBox_Old_Factory_En.Enabled = false;
                    textBox_Old_Factory_Ba.Enabled = false;
                    textBox_OLd_Factory_Address_En.Enabled = false;
                    textBox_OLd_Factory_Address_Ba.Enabled = false;
                    textBox_Total_Expriance.Enabled = false;
                    date_Expriance_From.Enabled = false;
                    date_Expriance_Till.Enabled = false;
                    checkBox3.Enabled = false;
                    checkBox3.Enabled = false;
                    textBox2.Enabled = false;
                    textBox3.Enabled = false;
                    textBox4.Enabled = false;
                    textBox5.Enabled = false;
                    textBox6.Enabled = false;
                    textBox7.Enabled = false;
                    textBox8.Enabled = false;
                    textBox9.Enabled = false;
                    textBox_Nominee_Village_En.Enabled = false;
                    textBox_Nominee_Village_Ba.Enabled = false;
                    textBox_Nominee_Post_En.Enabled = false;
                    textBox_Nominee_Post_Ba.Enabled = false;
                    textBox_Nominee_Police_En.Enabled = false;
                    textBox_Nominee_Police_Ba.Enabled = false;
                    comboBox_Pre_District_En.Enabled = false;
                    comboBox_Pre_District_Ba.Enabled = false;
                    textBox_Total_Expriance_Month.Enabled = false;
                }
                else
                {
                    textBox_Name.Enabled = true;
                    textBox_Bangla_Name.Enabled = true;
                    date_Joining.Enabled = true;
                    date_Probationary.Enabled = true;
                    comboBox_Emp_Status.Enabled = true;
                    date_Seperation.Enabled = true;
                    textBox_Father_En.Enabled = true;
                    textBox_Father_Ba.Enabled = true;
                    textBox_Mother_En.Enabled = true;
                    textBox_Mother_Ba.Enabled = true;
                    textBox_Husband_En.Enabled = true;
                    textBox_Husband_Ba.Enabled = true;
                    textBox_Wife_En.Enabled = true;
                    textBox_Wife_Ba.Enabled = true;
                    textBox_Emp_NID.Enabled = true;
                    textBox_Emp_BID.Enabled = true;
                    date_Emp_Date_of_Birth.Enabled = true;
                    textBox12.Enabled = true;
                    comboBox_marital_Status.Enabled = true;
                    comboBox_Religion.Enabled = true;
                    textBox_Emp_child.Enabled = true;
                    comboBox_Gender.Enabled = true;
                    textBox_Emp_Hight.Enabled = true;
                    comboBox_Blood_Group.Enabled = true;
                    textBox_Tin_no.Enabled = true;
                    textBox_Emp_Phone.Enabled = true;
                    textBox_Emp_Home_phone.Enabled = true;
                    comboBox_Emp_Edu.Enabled = true;
                    textBox_Email.Enabled = true;
                    comboBox_Per_District_En.Enabled = true;
                    comboBox_Per_District_Ba.Enabled = true;
                    comboBox_Per_PS_En.Enabled = true;
                    comboBox_Per_PS_Ba.Enabled = true;
                    comboBox_Per_PO_En.Enabled = true;
                    comboBox_per_Po_Ba.Enabled = true;
                    comboBox_Per_Vill_En.Enabled = true;
                    comboBox_Per_Vill_Ba.Enabled = true;
                    comboBox_Pre_Dis_En.Enabled = true;
                    comboBox_Pre_Dis_Ba.Enabled = true;
                    comboBox_Pre_PS_En.Enabled = true;
                    comboBox_Pre_PS_Ba.Enabled = true;
                    comboBox_post_office_En.Enabled = true;
                    comboBox_post_office_Ba.Enabled = true;
                    comboBox_pre_Village.Enabled = true;
                    comboBox_Village_Ba.Enabled = true;
                    textBox_House_holder_en.Enabled = true;
                    textBox_House_Holder_Ba.Enabled = true;
                    textBox_House_holder_Phone.Enabled = true;
                    comboBox_Emp_Relation_with_nominee_En.Enabled = true;
                    textBox_Emp_Relation_with_nominee_Ba.Enabled = true;
                    textBox_Nominee_En.Enabled = true;
                    textBox_Nominee_Ba.Enabled = true;
                    textBox_Nominee_Nid.Enabled = true;
                    textBox_Nominee_BID.Enabled = true;
                    date_Nominee_Date_of_Birth.Enabled = true;
                    textBox13.Enabled = true;
                    textBox10.Enabled = true;
                    textBox11.Enabled = true;
                    textBox_Old_Factory_En.Enabled = true;
                    textBox_Old_Factory_Ba.Enabled = true;
                    textBox_OLd_Factory_Address_En.Enabled = true;
                    textBox_OLd_Factory_Address_Ba.Enabled = true;
                    textBox_Total_Expriance.Enabled = true;
                    date_Expriance_From.Enabled = true;
                    date_Expriance_Till.Enabled = true;
                    checkBox3.Enabled = true;
                    checkBox3.Enabled = true;
                    textBox2.Enabled = true;
                    textBox3.Enabled = true;
                    textBox4.Enabled = true;
                    textBox5.Enabled = true;
                    textBox6.Enabled = true;
                    textBox7.Enabled = true;
                    textBox8.Enabled = true;
                    textBox9.Enabled = true;
                    textBox_Nominee_Village_En.Enabled = true;
                    textBox_Nominee_Village_Ba.Enabled = true;
                    textBox_Nominee_Post_En.Enabled = true;
                    textBox_Nominee_Post_Ba.Enabled = true;
                    textBox_Nominee_Police_En.Enabled = true;
                    textBox_Nominee_Police_Ba.Enabled = true;
                    comboBox_Pre_District_En.Enabled = true;
                    comboBox_Pre_District_Ba.Enabled = true;
                    textBox_Total_Expriance_Month.Enabled = true;
                }
                {
                    if (textBox16.Text == "No" || textBox16.Text == "Registered")
                    {
                        checkBox4.Checked = false;
                        checkBox5.Checked = false;
                        checkBox6.Checked = false;
                        checkBox4.Enabled = false;
                        checkBox5.Enabled = false;
                        checkBox6.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        dateTimePicker2.Enabled = false;
                        dateTimePicker3.Enabled = false;
                        dateTimePicker4.Visible = false;
                        dateTimePicker4.Enabled = false;
                        textBox15.Enabled = false;
                    }
                    else
                    {
                        checkBox4.Enabled = true;
                        checkBox5.Enabled = true;
                        checkBox6.Enabled = true;
                        dateTimePicker4.Visible = false;
                        dateTimePicker4.Enabled = false;
                        textBox15.Enabled = true;
                    }
                    if (textBox16.Text == "Registered")
                    {
                        dateTimePicker4.Visible = true;
                        dateTimePicker4.Enabled = true;
                    }
                }
            }
            if (textBox18.Text == "Fame Design Limited")
            {
                SqlConnection con = new SqlConnection();
                Varify_Connection_Design Bip = new Varify_Connection_Design();
                SqlCommand cmd;

                if (comboBox1.Text == "NID")
                {
                    try
                    {
                        string sql = "Select * from View_Employee_Personal_information_With_Code where NID='" + textBox17.Text + "'";
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_ID.Text = reader[1].ToString();
                                    textBox_Name.Text = reader[2].ToString();
                                    textBox_Bangla_Name.Text = reader[3].ToString();
                                    date_Joining.Text = reader[4].ToString();
                                    date_Probationary.Text = reader[5].ToString();
                                    comboBox_Emp_Status.Text = reader[6].ToString();
                                    date_Seperation.Text = reader[7].ToString();
                                    textBox_Father_En.Text = reader[8].ToString();
                                    textBox_Father_Ba.Text = reader[9].ToString();
                                    textBox_Mother_En.Text = reader[10].ToString();
                                    textBox_Mother_Ba.Text = reader[11].ToString();
                                    textBox_Husband_En.Text = reader[12].ToString();
                                    textBox_Husband_Ba.Text = reader[13].ToString();
                                    textBox_Wife_En.Text = reader[14].ToString();
                                    textBox_Wife_Ba.Text = reader[15].ToString();
                                    textBox_Emp_NID.Text = reader[16].ToString();
                                    textBox_Emp_BID.Text = reader[17].ToString();
                                    date_Emp_Date_of_Birth.Text = reader[18].ToString();
                                    textBox12.Text = reader[18].ToString();
                                    comboBox_marital_Status.Text = reader[19].ToString();
                                    comboBox_Religion.Text = reader[20].ToString();
                                    textBox_Emp_child.Text = reader[21].ToString();
                                    comboBox_Gender.Text = reader[22].ToString();
                                    textBox_Emp_Hight.Text = reader[23].ToString();
                                    comboBox_Blood_Group.Text = reader[24].ToString();
                                    textBox_Tin_no.Text = reader[25].ToString();
                                    textBox_Emp_Phone.Text = reader[26].ToString();
                                    textBox_Emp_Home_phone.Text = reader[27].ToString();
                                    comboBox_Emp_Edu.Text = reader[28].ToString();
                                    textBox_Email.Text = reader[29].ToString();
                                    comboBox_Per_District_En.Text = reader[30].ToString();
                                    comboBox_Per_District_Ba.Text = reader[31].ToString();
                                    comboBox_Per_PS_En.Text = reader[32].ToString();
                                    comboBox_Per_PS_Ba.Text = reader[33].ToString();
                                    comboBox_Per_PO_En.Text = reader[34].ToString();
                                    comboBox_per_Po_Ba.Text = reader[35].ToString();
                                    comboBox_Per_Vill_En.Text = reader[36].ToString();
                                    comboBox_Per_Vill_Ba.Text = reader[37].ToString();
                                    comboBox_Pre_Dis_En.Text = reader[38].ToString();
                                    comboBox_Pre_Dis_Ba.Text = reader[39].ToString();
                                    comboBox_Pre_PS_En.Text = reader[40].ToString();
                                    comboBox_Pre_PS_Ba.Text = reader[41].ToString();
                                    comboBox_post_office_En.Text = reader[42].ToString();
                                    comboBox_post_office_Ba.Text = reader[43].ToString();
                                    comboBox_pre_Village.Text = reader[44].ToString();
                                    comboBox_Village_Ba.Text = reader[45].ToString();
                                    textBox_House_holder_en.Text = reader[46].ToString();
                                    textBox_House_Holder_Ba.Text = reader[47].ToString();
                                    textBox_House_holder_Phone.Text = reader[48].ToString();
                                    comboBox_Emp_Relation_with_nominee_En.Text = reader[49].ToString();
                                    textBox_Emp_Relation_with_nominee_Ba.Text = reader[50].ToString();
                                    textBox_Nominee_En.Text = reader[51].ToString();
                                    textBox_Nominee_Ba.Text = reader[52].ToString();
                                    textBox_Nominee_Nid.Text = reader[53].ToString();
                                    textBox_Nominee_BID.Text = reader[54].ToString();
                                    date_Nominee_Date_of_Birth.Text = reader[55].ToString();
                                    textBox13.Text = reader[55].ToString();
                                    textBox10.Text = reader[56].ToString();
                                    textBox11.Text = reader[57].ToString();
                                    textBox_Old_Factory_En.Text = reader[58].ToString();
                                    textBox_Old_Factory_Ba.Text = reader[59].ToString();
                                    textBox_OLd_Factory_Address_En.Text = reader[60].ToString();
                                    textBox_OLd_Factory_Address_Ba.Text = reader[61].ToString();
                                    textBox_Total_Expriance.Text = reader[62].ToString();
                                    date_Expriance_From.Text = reader[63].ToString();
                                    date_Expriance_Till.Text = reader[64].ToString();
                                    string extime = reader[65].ToString();
                                    if (extime == "True")
                                    {
                                        checkBox3.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox3.Checked = false;
                                    }
                                    textBox2.Text = reader[66].ToString();
                                    textBox3.Text = reader[67].ToString();
                                    textBox4.Text = reader[68].ToString();
                                    textBox5.Text = reader[69].ToString();
                                    textBox6.Text = reader[70].ToString();
                                    textBox7.Text = reader[71].ToString();
                                    textBox8.Text = reader[72].ToString();
                                    textBox9.Text = reader[73].ToString();
                                    textBox_Nominee_Village_En.Text = reader[74].ToString();
                                    textBox_Nominee_Village_Ba.Text = reader[75].ToString();
                                    textBox_Nominee_Post_En.Text = reader[76].ToString();
                                    textBox_Nominee_Post_Ba.Text = reader[77].ToString();
                                    textBox_Nominee_Police_En.Text = reader[78].ToString();
                                    textBox_Nominee_Police_Ba.Text = reader[79].ToString();
                                    comboBox_Pre_District_En.Text = reader[80].ToString();
                                    comboBox_Pre_District_Ba.Text = reader[81].ToString();
                                    textBox_Total_Expriance_Month.Text = reader[82].ToString();
                                    label54.Text = reader[83].ToString();

                                    textBox16.Text = reader[84].ToString();
                                    dateTimePicker4.Text = reader[85].ToString();
                                    textBox15.Text = reader[86].ToString();

                                    string fast = reader[87].ToString();
                                    if (fast == "True")
                                    {
                                        checkBox4.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox4.Checked = false;
                                    }
                                    dateTimePicker1.Text = reader[88].ToString();
                                    string Secend = reader[89].ToString();
                                    if (Secend == "True")
                                    {
                                        checkBox5.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox5.Checked = false;
                                    }
                                    dateTimePicker2.Text = reader[90].ToString();
                                    string Third = reader[91].ToString();
                                    if (Third == "True")
                                    {
                                        checkBox6.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox6.Checked = false;
                                    }
                                    dateTimePicker3.Text = reader[92].ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                textBox_ID.Text = string.Empty;
                                textBox_Name.Text = string.Empty;
                                textBox_Bangla_Name.Text = string.Empty;
                                date_Joining.Text = string.Empty;
                                date_Probationary.Text = string.Empty;
                                comboBox_Emp_Status.Text = string.Empty;
                                date_Seperation.Text = string.Empty;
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
                                date_Emp_Date_of_Birth.Text = string.Empty;
                                comboBox_marital_Status.Text = string.Empty;
                                comboBox_Religion.Text = string.Empty;
                                textBox_Emp_child.Text = string.Empty;
                                comboBox_Gender.Text = string.Empty;
                                textBox_Emp_Hight.Text = string.Empty;
                                comboBox_Blood_Group.Text = string.Empty;
                                textBox_Tin_no.Text = string.Empty;
                                textBox_Emp_Phone.Text = string.Empty;
                                textBox_Emp_Home_phone.Text = string.Empty;
                                comboBox_Emp_Edu.Text = string.Empty;
                                textBox_Email.Text = string.Empty;
                                comboBox_Per_District_En.Text = string.Empty;
                                comboBox_Per_District_Ba.Text = string.Empty;
                                comboBox_Per_PS_En.Text = string.Empty;
                                comboBox_Per_PS_Ba.Text = string.Empty;
                                comboBox_Per_PO_En.Text = string.Empty;
                                comboBox_per_Po_Ba.Text = string.Empty;
                                comboBox_Per_Vill_En.Text = string.Empty;
                                comboBox_Per_Vill_Ba.Text = string.Empty;
                                comboBox_Pre_Dis_En.Text = string.Empty;
                                comboBox_Pre_Dis_Ba.Text = string.Empty;
                                comboBox_Pre_PS_En.Text = string.Empty;
                                comboBox_Pre_PS_Ba.Text = string.Empty;
                                comboBox_post_office_En.Text = string.Empty;
                                comboBox_post_office_Ba.Text = string.Empty;
                                comboBox_pre_Village.Text = string.Empty;
                                comboBox_Village_Ba.Text = string.Empty;
                                textBox_House_holder_en.Text = string.Empty;
                                textBox_House_Holder_Ba.Text = string.Empty;
                                textBox_House_holder_Phone.Text = string.Empty;
                                comboBox_Emp_Relation_with_nominee_En.Text = string.Empty;
                                textBox_Emp_Relation_with_nominee_Ba.Text = string.Empty;
                                textBox_Nominee_En.Text = string.Empty;
                                textBox_Nominee_Ba.Text = string.Empty;
                                textBox_Nominee_Nid.Text = string.Empty;
                                textBox_Nominee_BID.Text = string.Empty;
                                date_Nominee_Date_of_Birth.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Old_Factory_En.Text = string.Empty;
                                textBox_Old_Factory_Ba.Text = string.Empty;
                                textBox_OLd_Factory_Address_En.Text = string.Empty;
                                textBox_OLd_Factory_Address_Ba.Text = string.Empty;
                                textBox_Total_Expriance.Text = string.Empty;
                                date_Expriance_From.Text = string.Empty;
                                date_Expriance_Till.Text = string.Empty;
                                checkBox3.Checked = false;
                                textBox2.Text = string.Empty;
                                textBox3.Text = string.Empty;
                                textBox4.Text = string.Empty;
                                textBox5.Text = string.Empty;
                                textBox6.Text = string.Empty;
                                textBox7.Text = string.Empty;
                                textBox8.Text = string.Empty;
                                textBox9.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Nominee_Post_En.Text = string.Empty;
                                textBox_Nominee_Post_Ba.Text = string.Empty;
                                textBox_Nominee_Police_En.Text = string.Empty;
                                textBox_Nominee_Police_Ba.Text = string.Empty;
                                comboBox_Pre_District_En.Text = string.Empty;
                                comboBox_Pre_District_Ba.Text = string.Empty;
                                textBox_Total_Expriance_Month.Text = string.Empty;
                                label54.Text = string.Empty;
                                textBox16.Text = string.Empty;
                                dateTimePicker4.Text = string.Empty;
                                textBox15.Text = string.Empty;
                                checkBox4.Checked = false;
                                dateTimePicker1.Text = string.Empty;
                                checkBox5.Checked = false;
                                dateTimePicker2.Text = string.Empty;
                                checkBox6.Checked = false;
                                dateTimePicker3.Text = string.Empty;
                            }
                            reader.Close();
                        }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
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
                                pictureBox_Employee_Photo.Image = new Bitmap(ms);
                            }
                            else
                            {
                                //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            }
                        }
                        con.Close();
                    }
                }
                else
                {
                    try
                    {
                        string sql = "Select * from View_Employee_Personal_information_With_Code where BID='" + textBox17.Text + "'";
                        if (con.State != ConnectionState.Open)
                            con = Bip.openConnection();
                        {
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_ID.Text = reader[1].ToString();
                                    textBox_Name.Text = reader[2].ToString();
                                    textBox_Bangla_Name.Text = reader[3].ToString();
                                    date_Joining.Text = reader[4].ToString();
                                    date_Probationary.Text = reader[5].ToString();
                                    comboBox_Emp_Status.Text = reader[6].ToString();
                                    date_Seperation.Text = reader[7].ToString();
                                    textBox_Father_En.Text = reader[8].ToString();
                                    textBox_Father_Ba.Text = reader[9].ToString();
                                    textBox_Mother_En.Text = reader[10].ToString();
                                    textBox_Mother_Ba.Text = reader[11].ToString();
                                    textBox_Husband_En.Text = reader[12].ToString();
                                    textBox_Husband_Ba.Text = reader[13].ToString();
                                    textBox_Wife_En.Text = reader[14].ToString();
                                    textBox_Wife_Ba.Text = reader[15].ToString();
                                    textBox_Emp_NID.Text = reader[16].ToString();
                                    textBox_Emp_BID.Text = reader[17].ToString();
                                    date_Emp_Date_of_Birth.Text = reader[18].ToString();
                                    textBox12.Text = reader[18].ToString();
                                    comboBox_marital_Status.Text = reader[19].ToString();
                                    comboBox_Religion.Text = reader[20].ToString();
                                    textBox_Emp_child.Text = reader[21].ToString();
                                    comboBox_Gender.Text = reader[22].ToString();
                                    textBox_Emp_Hight.Text = reader[23].ToString();
                                    comboBox_Blood_Group.Text = reader[24].ToString();
                                    textBox_Tin_no.Text = reader[25].ToString();
                                    textBox_Emp_Phone.Text = reader[26].ToString();
                                    textBox_Emp_Home_phone.Text = reader[27].ToString();
                                    comboBox_Emp_Edu.Text = reader[28].ToString();
                                    textBox_Email.Text = reader[29].ToString();
                                    comboBox_Per_District_En.Text = reader[30].ToString();
                                    comboBox_Per_District_Ba.Text = reader[31].ToString();
                                    comboBox_Per_PS_En.Text = reader[32].ToString();
                                    comboBox_Per_PS_Ba.Text = reader[33].ToString();
                                    comboBox_Per_PO_En.Text = reader[34].ToString();
                                    comboBox_per_Po_Ba.Text = reader[35].ToString();
                                    comboBox_Per_Vill_En.Text = reader[36].ToString();
                                    comboBox_Per_Vill_Ba.Text = reader[37].ToString();
                                    comboBox_Pre_Dis_En.Text = reader[38].ToString();
                                    comboBox_Pre_Dis_Ba.Text = reader[39].ToString();
                                    comboBox_Pre_PS_En.Text = reader[40].ToString();
                                    comboBox_Pre_PS_Ba.Text = reader[41].ToString();
                                    comboBox_post_office_En.Text = reader[42].ToString();
                                    comboBox_post_office_Ba.Text = reader[43].ToString();
                                    comboBox_pre_Village.Text = reader[44].ToString();
                                    comboBox_Village_Ba.Text = reader[45].ToString();
                                    textBox_House_holder_en.Text = reader[46].ToString();
                                    textBox_House_Holder_Ba.Text = reader[47].ToString();
                                    textBox_House_holder_Phone.Text = reader[48].ToString();
                                    comboBox_Emp_Relation_with_nominee_En.Text = reader[49].ToString();
                                    textBox_Emp_Relation_with_nominee_Ba.Text = reader[50].ToString();
                                    textBox_Nominee_En.Text = reader[51].ToString();
                                    textBox_Nominee_Ba.Text = reader[52].ToString();
                                    textBox_Nominee_Nid.Text = reader[53].ToString();
                                    textBox_Nominee_BID.Text = reader[54].ToString();
                                    date_Nominee_Date_of_Birth.Text = reader[55].ToString();
                                    textBox13.Text = reader[55].ToString();
                                    textBox10.Text = reader[56].ToString();
                                    textBox11.Text = reader[57].ToString();
                                    textBox_Old_Factory_En.Text = reader[58].ToString();
                                    textBox_Old_Factory_Ba.Text = reader[59].ToString();
                                    textBox_OLd_Factory_Address_En.Text = reader[60].ToString();
                                    textBox_OLd_Factory_Address_Ba.Text = reader[61].ToString();
                                    textBox_Total_Expriance.Text = reader[62].ToString();
                                    date_Expriance_From.Text = reader[63].ToString();
                                    date_Expriance_Till.Text = reader[64].ToString();
                                    string extime = reader[65].ToString();
                                    if (extime == "True")
                                    {
                                        checkBox3.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox3.Checked = false;
                                    }
                                    textBox2.Text = reader[66].ToString();
                                    textBox3.Text = reader[67].ToString();
                                    textBox4.Text = reader[68].ToString();
                                    textBox5.Text = reader[69].ToString();
                                    textBox6.Text = reader[70].ToString();
                                    textBox7.Text = reader[71].ToString();
                                    textBox8.Text = reader[72].ToString();
                                    textBox9.Text = reader[73].ToString();
                                    textBox_Nominee_Village_En.Text = reader[74].ToString();
                                    textBox_Nominee_Village_Ba.Text = reader[75].ToString();
                                    textBox_Nominee_Post_En.Text = reader[76].ToString();
                                    textBox_Nominee_Post_Ba.Text = reader[77].ToString();
                                    textBox_Nominee_Police_En.Text = reader[78].ToString();
                                    textBox_Nominee_Police_Ba.Text = reader[79].ToString();
                                    comboBox_Pre_District_En.Text = reader[80].ToString();
                                    comboBox_Pre_District_Ba.Text = reader[81].ToString();
                                    textBox_Total_Expriance_Month.Text = reader[82].ToString();
                                    label54.Text = reader[83].ToString();

                                    textBox16.Text = reader[84].ToString();
                                    dateTimePicker4.Text = reader[85].ToString();
                                    textBox15.Text = reader[86].ToString();

                                    string fast = reader[87].ToString();
                                    if (fast == "True")
                                    {
                                        checkBox4.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox4.Checked = false;
                                    }
                                    dateTimePicker1.Text = reader[88].ToString();
                                    string Secend = reader[89].ToString();
                                    if (Secend == "True")
                                    {
                                        checkBox5.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox5.Checked = false;
                                    }
                                    dateTimePicker2.Text = reader[90].ToString();
                                    string Third = reader[91].ToString();
                                    if (Third == "True")
                                    {
                                        checkBox6.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox6.Checked = false;
                                    }
                                    dateTimePicker3.Text = reader[92].ToString();
                                }
                            }
                            else
                            {
                                MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                                textBox_ID.Text = string.Empty;
                                textBox_Name.Text = string.Empty;
                                textBox_Bangla_Name.Text = string.Empty;
                                date_Joining.Text = string.Empty;
                                date_Probationary.Text = string.Empty;
                                comboBox_Emp_Status.Text = string.Empty;
                                date_Seperation.Text = string.Empty;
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
                                date_Emp_Date_of_Birth.Text = string.Empty;
                                comboBox_marital_Status.Text = string.Empty;
                                comboBox_Religion.Text = string.Empty;
                                textBox_Emp_child.Text = string.Empty;
                                comboBox_Gender.Text = string.Empty;
                                textBox_Emp_Hight.Text = string.Empty;
                                comboBox_Blood_Group.Text = string.Empty;
                                textBox_Tin_no.Text = string.Empty;
                                textBox_Emp_Phone.Text = string.Empty;
                                textBox_Emp_Home_phone.Text = string.Empty;
                                comboBox_Emp_Edu.Text = string.Empty;
                                textBox_Email.Text = string.Empty;
                                comboBox_Per_District_En.Text = string.Empty;
                                comboBox_Per_District_Ba.Text = string.Empty;
                                comboBox_Per_PS_En.Text = string.Empty;
                                comboBox_Per_PS_Ba.Text = string.Empty;
                                comboBox_Per_PO_En.Text = string.Empty;
                                comboBox_per_Po_Ba.Text = string.Empty;
                                comboBox_Per_Vill_En.Text = string.Empty;
                                comboBox_Per_Vill_Ba.Text = string.Empty;
                                comboBox_Pre_Dis_En.Text = string.Empty;
                                comboBox_Pre_Dis_Ba.Text = string.Empty;
                                comboBox_Pre_PS_En.Text = string.Empty;
                                comboBox_Pre_PS_Ba.Text = string.Empty;
                                comboBox_post_office_En.Text = string.Empty;
                                comboBox_post_office_Ba.Text = string.Empty;
                                comboBox_pre_Village.Text = string.Empty;
                                comboBox_Village_Ba.Text = string.Empty;
                                textBox_House_holder_en.Text = string.Empty;
                                textBox_House_Holder_Ba.Text = string.Empty;
                                textBox_House_holder_Phone.Text = string.Empty;
                                comboBox_Emp_Relation_with_nominee_En.Text = string.Empty;
                                textBox_Emp_Relation_with_nominee_Ba.Text = string.Empty;
                                textBox_Nominee_En.Text = string.Empty;
                                textBox_Nominee_Ba.Text = string.Empty;
                                textBox_Nominee_Nid.Text = string.Empty;
                                textBox_Nominee_BID.Text = string.Empty;
                                date_Nominee_Date_of_Birth.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Old_Factory_En.Text = string.Empty;
                                textBox_Old_Factory_Ba.Text = string.Empty;
                                textBox_OLd_Factory_Address_En.Text = string.Empty;
                                textBox_OLd_Factory_Address_Ba.Text = string.Empty;
                                textBox_Total_Expriance.Text = string.Empty;
                                date_Expriance_From.Text = string.Empty;
                                date_Expriance_Till.Text = string.Empty;
                                checkBox3.Checked = false;
                                textBox2.Text = string.Empty;
                                textBox3.Text = string.Empty;
                                textBox4.Text = string.Empty;
                                textBox5.Text = string.Empty;
                                textBox6.Text = string.Empty;
                                textBox7.Text = string.Empty;
                                textBox8.Text = string.Empty;
                                textBox9.Text = string.Empty;
                                textBox_Nominee_Village_En.Text = string.Empty;
                                textBox_Nominee_Village_Ba.Text = string.Empty;
                                textBox_Nominee_Post_En.Text = string.Empty;
                                textBox_Nominee_Post_Ba.Text = string.Empty;
                                textBox_Nominee_Police_En.Text = string.Empty;
                                textBox_Nominee_Police_Ba.Text = string.Empty;
                                comboBox_Pre_District_En.Text = string.Empty;
                                comboBox_Pre_District_Ba.Text = string.Empty;
                                textBox_Total_Expriance_Month.Text = string.Empty;
                                label54.Text = string.Empty;
                                textBox16.Text = string.Empty;
                                dateTimePicker4.Text = string.Empty;
                                textBox15.Text = string.Empty;
                                checkBox4.Checked = false;
                                dateTimePicker1.Text = string.Empty;
                                checkBox5.Checked = false;
                                dateTimePicker2.Text = string.Empty;
                                checkBox6.Checked = false;
                                dateTimePicker3.Text = string.Empty;
                            }
                            reader.Close();
                        }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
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
                                pictureBox_Employee_Photo.Image = new Bitmap(ms);
                            }
                            else
                            {
                                //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            }
                        }
                        con.Close();
                    }
                }
                if (comboBox_Emp_Status.Text == "Active")
                {
                    label45.Visible = false;
                    date_Seperation.Visible = false;
                }
                else
                {
                    label45.Visible = true;
                    date_Seperation.Visible = true;
                }
                if (label54.Text == "1")
                {
                    textBox_Name.Enabled = false;
                    textBox_Bangla_Name.Enabled = false;
                    date_Joining.Enabled = false;
                    date_Probationary.Enabled = false;
                    comboBox_Emp_Status.Enabled = false;
                    date_Seperation.Enabled = false;
                    textBox_Father_En.Enabled = false;
                    textBox_Father_Ba.Enabled = false;
                    textBox_Mother_En.Enabled = false;
                    textBox_Mother_Ba.Enabled = false;
                    textBox_Husband_En.Enabled = false;
                    textBox_Husband_Ba.Enabled = false;
                    textBox_Wife_En.Enabled = false;
                    textBox_Wife_Ba.Enabled = false;
                    textBox_Emp_NID.Enabled = false;
                    textBox_Emp_BID.Enabled = false;
                    date_Emp_Date_of_Birth.Enabled = false;
                    textBox12.Enabled = false;
                    comboBox_marital_Status.Enabled = false;
                    comboBox_Religion.Enabled = false;
                    textBox_Emp_child.Enabled = false;
                    comboBox_Gender.Enabled = false;
                    textBox_Emp_Hight.Enabled = false;
                    comboBox_Blood_Group.Enabled = false;
                    textBox_Tin_no.Enabled = false;
                    textBox_Emp_Phone.Enabled = false;
                    textBox_Emp_Home_phone.Enabled = false;
                    comboBox_Emp_Edu.Enabled = false;
                    textBox_Email.Enabled = false;
                    comboBox_Per_District_En.Enabled = false;
                    comboBox_Per_District_Ba.Enabled = false;
                    comboBox_Per_PS_En.Enabled = false;
                    comboBox_Per_PS_Ba.Enabled = false;
                    comboBox_Per_PO_En.Enabled = false;
                    comboBox_per_Po_Ba.Enabled = false;
                    comboBox_Per_Vill_En.Enabled = false;
                    comboBox_Per_Vill_Ba.Enabled = false;
                    comboBox_Pre_Dis_En.Enabled = false;
                    comboBox_Pre_Dis_Ba.Enabled = false;
                    comboBox_Pre_PS_En.Enabled = false;
                    comboBox_Pre_PS_Ba.Enabled = false;
                    comboBox_post_office_En.Enabled = false;
                    comboBox_post_office_Ba.Enabled = false;
                    comboBox_pre_Village.Enabled = false;
                    comboBox_Village_Ba.Enabled = false;
                    textBox_House_holder_en.Enabled = false;
                    textBox_House_Holder_Ba.Enabled = false;
                    textBox_House_holder_Phone.Enabled = false;
                    comboBox_Emp_Relation_with_nominee_En.Enabled = false;
                    textBox_Emp_Relation_with_nominee_Ba.Enabled = false;
                    textBox_Nominee_En.Enabled = false;
                    textBox_Nominee_Ba.Enabled = false;
                    textBox_Nominee_Nid.Enabled = false;
                    textBox_Nominee_BID.Enabled = false;
                    date_Nominee_Date_of_Birth.Enabled = false;
                    textBox13.Enabled = false;
                    textBox10.Enabled = false;
                    textBox11.Enabled = false;
                    textBox_Old_Factory_En.Enabled = false;
                    textBox_Old_Factory_Ba.Enabled = false;
                    textBox_OLd_Factory_Address_En.Enabled = false;
                    textBox_OLd_Factory_Address_Ba.Enabled = false;
                    textBox_Total_Expriance.Enabled = false;
                    date_Expriance_From.Enabled = false;
                    date_Expriance_Till.Enabled = false;
                    checkBox3.Enabled = false;
                    checkBox3.Enabled = false;
                    textBox2.Enabled = false;
                    textBox3.Enabled = false;
                    textBox4.Enabled = false;
                    textBox5.Enabled = false;
                    textBox6.Enabled = false;
                    textBox7.Enabled = false;
                    textBox8.Enabled = false;
                    textBox9.Enabled = false;
                    textBox_Nominee_Village_En.Enabled = false;
                    textBox_Nominee_Village_Ba.Enabled = false;
                    textBox_Nominee_Post_En.Enabled = false;
                    textBox_Nominee_Post_Ba.Enabled = false;
                    textBox_Nominee_Police_En.Enabled = false;
                    textBox_Nominee_Police_Ba.Enabled = false;
                    comboBox_Pre_District_En.Enabled = false;
                    comboBox_Pre_District_Ba.Enabled = false;
                    textBox_Total_Expriance_Month.Enabled = false;
                }
                else
                {
                    textBox_Name.Enabled = true;
                    textBox_Bangla_Name.Enabled = true;
                    date_Joining.Enabled = true;
                    date_Probationary.Enabled = true;
                    comboBox_Emp_Status.Enabled = true;
                    date_Seperation.Enabled = true;
                    textBox_Father_En.Enabled = true;
                    textBox_Father_Ba.Enabled = true;
                    textBox_Mother_En.Enabled = true;
                    textBox_Mother_Ba.Enabled = true;
                    textBox_Husband_En.Enabled = true;
                    textBox_Husband_Ba.Enabled = true;
                    textBox_Wife_En.Enabled = true;
                    textBox_Wife_Ba.Enabled = true;
                    textBox_Emp_NID.Enabled = true;
                    textBox_Emp_BID.Enabled = true;
                    date_Emp_Date_of_Birth.Enabled = true;
                    textBox12.Enabled = true;
                    comboBox_marital_Status.Enabled = true;
                    comboBox_Religion.Enabled = true;
                    textBox_Emp_child.Enabled = true;
                    comboBox_Gender.Enabled = true;
                    textBox_Emp_Hight.Enabled = true;
                    comboBox_Blood_Group.Enabled = true;
                    textBox_Tin_no.Enabled = true;
                    textBox_Emp_Phone.Enabled = true;
                    textBox_Emp_Home_phone.Enabled = true;
                    comboBox_Emp_Edu.Enabled = true;
                    textBox_Email.Enabled = true;
                    comboBox_Per_District_En.Enabled = true;
                    comboBox_Per_District_Ba.Enabled = true;
                    comboBox_Per_PS_En.Enabled = true;
                    comboBox_Per_PS_Ba.Enabled = true;
                    comboBox_Per_PO_En.Enabled = true;
                    comboBox_per_Po_Ba.Enabled = true;
                    comboBox_Per_Vill_En.Enabled = true;
                    comboBox_Per_Vill_Ba.Enabled = true;
                    comboBox_Pre_Dis_En.Enabled = true;
                    comboBox_Pre_Dis_Ba.Enabled = true;
                    comboBox_Pre_PS_En.Enabled = true;
                    comboBox_Pre_PS_Ba.Enabled = true;
                    comboBox_post_office_En.Enabled = true;
                    comboBox_post_office_Ba.Enabled = true;
                    comboBox_pre_Village.Enabled = true;
                    comboBox_Village_Ba.Enabled = true;
                    textBox_House_holder_en.Enabled = true;
                    textBox_House_Holder_Ba.Enabled = true;
                    textBox_House_holder_Phone.Enabled = true;
                    comboBox_Emp_Relation_with_nominee_En.Enabled = true;
                    textBox_Emp_Relation_with_nominee_Ba.Enabled = true;
                    textBox_Nominee_En.Enabled = true;
                    textBox_Nominee_Ba.Enabled = true;
                    textBox_Nominee_Nid.Enabled = true;
                    textBox_Nominee_BID.Enabled = true;
                    date_Nominee_Date_of_Birth.Enabled = true;
                    textBox13.Enabled = true;
                    textBox10.Enabled = true;
                    textBox11.Enabled = true;
                    textBox_Old_Factory_En.Enabled = true;
                    textBox_Old_Factory_Ba.Enabled = true;
                    textBox_OLd_Factory_Address_En.Enabled = true;
                    textBox_OLd_Factory_Address_Ba.Enabled = true;
                    textBox_Total_Expriance.Enabled = true;
                    date_Expriance_From.Enabled = true;
                    date_Expriance_Till.Enabled = true;
                    checkBox3.Enabled = true;
                    checkBox3.Enabled = true;
                    textBox2.Enabled = true;
                    textBox3.Enabled = true;
                    textBox4.Enabled = true;
                    textBox5.Enabled = true;
                    textBox6.Enabled = true;
                    textBox7.Enabled = true;
                    textBox8.Enabled = true;
                    textBox9.Enabled = true;
                    textBox_Nominee_Village_En.Enabled = true;
                    textBox_Nominee_Village_Ba.Enabled = true;
                    textBox_Nominee_Post_En.Enabled = true;
                    textBox_Nominee_Post_Ba.Enabled = true;
                    textBox_Nominee_Police_En.Enabled = true;
                    textBox_Nominee_Police_Ba.Enabled = true;
                    comboBox_Pre_District_En.Enabled = true;
                    comboBox_Pre_District_Ba.Enabled = true;
                    textBox_Total_Expriance_Month.Enabled = true;
                }
                {
                    if (textBox16.Text == "No" || textBox16.Text == "Registered")
                    {
                        checkBox4.Checked = false;
                        checkBox5.Checked = false;
                        checkBox6.Checked = false;
                        checkBox4.Enabled = false;
                        checkBox5.Enabled = false;
                        checkBox6.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        dateTimePicker2.Enabled = false;
                        dateTimePicker3.Enabled = false;
                        dateTimePicker4.Visible = false;
                        dateTimePicker4.Enabled = false;
                        textBox15.Enabled = false;
                    }
                    else
                    {
                        checkBox4.Enabled = true;
                        checkBox5.Enabled = true;
                        checkBox6.Enabled = true;
                        dateTimePicker4.Visible = false;
                        dateTimePicker4.Enabled = false;
                        textBox15.Enabled = true;
                    }
                    if (textBox16.Text == "Registered")
                    {
                        dateTimePicker4.Visible = true;
                        dateTimePicker4.Enabled = true;
                    }
                }
            }
        }
    }
}
