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
    public partial class Personal_Information_Update : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;
        //String Department; String Line; String Designation; String catagory; String Shift; String Floor; String Week_off;
        //String District; String Police_Station; String Brack_Down; String Bank_name; String Education;

        public Personal_Information_Update(string user)
        {
            InitializeComponent();
            label43.Text = user;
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

        private void button1_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    string sql = "Select * from View_Employee_Personal_information_With_Code where ID_no='" + textBox_ID.Text + "'";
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
                                comboBox_Per_District_En.Text = reader[98].ToString();
                                comboBox_Per_District_Ba.Text = reader[99].ToString();
                                comboBox_Per_PS_En.Text = reader[96].ToString();
                                comboBox_Per_PS_Ba.Text = reader[97].ToString();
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
                                dateTimePicker7.Text = reader[93].ToString();
                                textBox21.Text = reader[94].ToString();
                                string Forth = reader[95].ToString();
                                if (Forth == "True")
                                {
                                    checkBox7.Checked = true;
                                }
                                else
                                {
                                    checkBox7.Checked = false;
                                }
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
                            checkBox6.Checked = false;
                            dateTimePicker7.Text = string.Empty;
                            textBox21.Text = string.Empty;
                            checkBox7.Checked = false;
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
                                pictureBox_Employee_Photo.Image = new Bitmap(ms);
                            }
                            else
                            {
                                pictureBox_Employee_Photo.Image = null; // ছবি নেই, ফাঁকা থাকবে
                            }
                        }
                        else
                        {
                            pictureBox_Employee_Photo.Image = null; // Record নেই, ফাঁকা থাকবে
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
                    pictureBox_Employee_Photo.Image = null; // TextBox ফাঁকা হলে ছবি ক্লিয়ার
                }
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "SELECT * FROM View_Training_Informations where ID_no='" + textBox_ID.Text + "'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                //item.SubItems.Add(reader[14].ToString());
                                //item.SubItems.Add(reader[11].ToString());
                                //item.SubItems.Add(reader[12].ToString());
                                //item.SubItems.Add(reader[13].ToString());
                                //item.SubItems.Add(reader[8].ToString());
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
            if(label54.Text=="1")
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
                button3.Enabled = false;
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
                button3.Enabled = true;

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
                    checkBox7.Enabled = false;
                    dateTimePicker1.Enabled = false;
                    dateTimePicker2.Enabled = false;
                    dateTimePicker3.Enabled = false;
                    dateTimePicker4.Visible = false;
                    dateTimePicker4.Enabled = false;
                    dateTimePicker7.Enabled = false;
                    textBox15.Enabled = false;
                }
                else
                {
                    checkBox4.Enabled = true;
                    checkBox5.Enabled = true;
                    checkBox6.Enabled = true;
                    checkBox7.Enabled = true;
                    dateTimePicker4.Visible = false;
                    dateTimePicker4.Enabled = false;
                    dateTimePicker7.Enabled = false;
                    textBox15.Enabled = true;
                }
                if (textBox16.Text == "Registered")
                {
                    dateTimePicker4.Visible = true;
                    dateTimePicker4.Enabled = true;
                }
            }
            

        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    string sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Employee_Personal_info_Update";
                    //====================Employee Basic Table Start=======================
                    cmd.Parameters.AddWithValue("@Emp_ID", textBox_ID.Text.ToString());
                    cmd.Parameters.AddWithValue("@Name", textBox_Name.Text.ToString());
                    cmd.Parameters.AddWithValue("@Bangal_Name", textBox_Bangla_Name.Text.ToString());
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
                    cmd.Parameters.AddWithValue("@N_BID", textBox_Nominee_BID.Text.ToString());
                    cmd.Parameters.AddWithValue("@N_NID",  textBox_Nominee_Nid.Text.ToString());
                    cmd.Parameters.AddWithValue("@Address", textBox10.Text.ToString());
                    cmd.Parameters.AddWithValue("@Nominee_Name_Bangla", textBox_Nominee_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@Relation_Bangla", textBox_Emp_Relation_with_nominee_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@Address_Bangla", textBox11.Text.ToString());
                    cmd.Parameters.AddWithValue("@Nominee_Date_of_Birth", date_Nominee_Date_of_Birth.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_Village", comboBox_Per_Vill_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_Post", comboBox_per_Po_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_Thana", comboBox_Per_PS_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_District", comboBox_Per_District_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_P_Village", comboBox_Village_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_P_Post", comboBox_post_office_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_P_Thana", comboBox_Pre_PS_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@B_P_District", comboBox_Pre_Dis_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@Blood_Group", comboBox_Blood_Group.Text.ToString());
                    cmd.Parameters.AddWithValue("@Entry", label43.Text.ToString());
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
                    cmd.Parameters.AddWithValue("@exp_time", checkBox3.Checked.ToString());
                    cmd.Parameters.AddWithValue("@DOB", date_Emp_Date_of_Birth.Text.ToString());

                    cmd.Parameters.AddWithValue("@Referance_ID", textBox2.Text.ToString());
                    cmd.Parameters.AddWithValue("@R_Name", textBox3.Text.ToString());
                    cmd.Parameters.AddWithValue("@R_Designation", textBox4.Text.ToString());
                    cmd.Parameters.AddWithValue("@R_Company_name", textBox5.Text.ToString());
                    cmd.Parameters.AddWithValue("@R_Email", textBox6.Text.ToString());
                    cmd.Parameters.AddWithValue("@R_Phone_no", textBox7.Text.ToString());
                    cmd.Parameters.AddWithValue("@weight", textBox8.Text.ToString());
                    cmd.Parameters.AddWithValue("@Hight_inchi", textBox9.Text.ToString());

                    cmd.Parameters.AddWithValue("@N_Village_En", textBox_Nominee_Village_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@N_Post_En", textBox_Nominee_Post_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@N_Than_En", textBox_Nominee_Police_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@N_District_En", comboBox_Pre_District_En.Text.ToString());
                    cmd.Parameters.AddWithValue("@N_Village_Ba", textBox_Nominee_Village_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@N_Post_Ba", textBox_Nominee_Post_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@N_Thana_Ba", textBox_Nominee_Police_Ba.Text.ToString());
                    cmd.Parameters.AddWithValue("@N_District_Ba", comboBox_Pre_District_Ba.Text.ToString());

                    cmd.Parameters.AddWithValue("@Total_Exprience_Month", textBox_Total_Expriance_Month.Text.ToString());

                    cmd.Parameters.AddWithValue("@Vaccine_S", textBox16.Text.ToString());
                    cmd.Parameters.AddWithValue("@Vaccine", textBox15.Text.ToString());
                    cmd.Parameters.AddWithValue("@Fast_Dose", checkBox4.Checked.ToString());
                    cmd.Parameters.AddWithValue("@Secnd_Dose", checkBox5.Checked.ToString());
                    cmd.Parameters.AddWithValue("@Third_Dose", checkBox6.Checked.ToString());
                    cmd.Parameters.AddWithValue("@Fast_Dose_Date", dateTimePicker1.Text.ToString());
                    cmd.Parameters.AddWithValue("@Secnd_Dose_Date", dateTimePicker2.Text.ToString());
                    cmd.Parameters.AddWithValue("@Third_Dose_Date", dateTimePicker3.Text.ToString());
                    cmd.Parameters.AddWithValue("@Vaccine_Registration_Date", dateTimePicker4.Text.ToString());
                    cmd.Parameters.AddWithValue("@Nominee_Phone_no", textBox21.Text.ToString());
                    cmd.Parameters.AddWithValue("@Forth_Dose_Date", dateTimePicker7.Text.ToString());
                    cmd.Parameters.AddWithValue("@Forth_Dose", checkBox7.Checked.ToString());
                    ////====================Employee Official Information Table Start=======================
                    int a = cmd.ExecuteNonQuery();
                    con.Close();
                    if (a < 0)
                    {
                        MessageBox.Show("Update Successfull", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Insert Fail", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    con.Close();
                    MessageBox.Show(ex.ToString());
                }
            }
            

        }

        private void comboBox_Emp_Edu_Click(object sender, EventArgs e)
        {
            //{
            //    if (con.State != ConnectionState.Open)
            //        con = Bip.openConnection();
            //    string Cmd = "SELECT * FROM tb_Education";
            //    SqlCommand cmd = new SqlCommand(Cmd, con);
            //    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
            //    DataSet ds = new DataSet();
            //    da.Fill(ds);
            //    cmd.ExecuteNonQuery();
            //    con.Close();
            //    comboBox_Emp_Edu.DisplayMember = "Education_Name";
            //    comboBox_Emp_Edu.ValueMember = "Education_Code";
            //    comboBox_Emp_Edu.DataSource = ds.Tables[0];
            //    comboBox_Emp_Edu.Enabled = true;
            //    con.Close();
            //}
        }

        private void comboBox_Per_District_En_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox_Per_PS_En_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox_Per_PO_En_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox_pre_Village_Click(object sender, EventArgs e)
        {
            
        }


        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                textBox_Nominee_Village_En.Text = comboBox_Per_Vill_En.Text;
                textBox_Nominee_Post_En.Text = comboBox_Per_PO_En.Text;
                textBox_Nominee_Police_En.Text = comboBox_Per_PS_En.Text;
                comboBox_Pre_District_En.Text = comboBox_Per_District_En.Text;
                textBox_Nominee_Village_Ba.Text = comboBox_Per_Vill_Ba.Text;
                textBox_Nominee_Post_Ba.Text = comboBox_per_Po_Ba.Text;
                textBox_Nominee_Police_Ba.Text = comboBox_Per_PS_Ba.Text;
                comboBox_Pre_District_Ba.Text = comboBox_Per_District_Ba.Text;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            comboBox_pre_Village.Text = comboBox_Per_Vill_En.Text;
            comboBox_post_office_En.Text = comboBox_Per_PO_En.Text;
            comboBox_Pre_PS_En.Text = comboBox_Per_PS_En.Text;
            comboBox_Pre_Dis_En.Text = comboBox_Per_District_En.Text;
            comboBox_Village_Ba.Text = comboBox_Per_Vill_Ba.Text;
            comboBox_post_office_Ba.Text = comboBox_per_Po_Ba.Text;
            comboBox_Pre_PS_Ba.Text = comboBox_Per_PS_Ba.Text;
            comboBox_Pre_Dis_Ba.Text = comboBox_Per_District_Ba.Text;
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

        private void comboBox_Per_PS_En_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            //{
            //    if (con.State != ConnectionState.Open)
            //        con = Bip.openConnection();
            //    string Cmd = "SELECT * FROM Than_Wise_Post_office_list where Thana_Code='" + comboBox_Per_PS_En.SelectedValue + "'  order by Post_Office_Name Asc";
            //    SqlCommand cmd = new SqlCommand(Cmd, con);
            //    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
            //    DataSet ds = new DataSet();
            //    da.Fill(ds);
            //    cmd.ExecuteNonQuery();
            //    con.Close();
            //    comboBox_Per_PO_En.DisplayMember = "Post_Office_Name";
            //    comboBox_Per_PO_En.ValueMember = "Post_Code";
            //    comboBox_Per_PO_En.DataSource = ds.Tables[0];
            //    comboBox_Per_PO_En.Enabled = true;
            //    con.Close();
            //}
        }

        private void comboBox_Per_PO_En_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sql = "Select * from Than_Wise_Post_office_list where Post_Office_Name='" + comboBox_Per_PO_En.Text + "'";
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

        private void textBox_ID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                {
                    try
                    {
                        string sql = "Select * from View_Employee_Personal_information_With_Code where ID_no='" + textBox_ID.Text + "'";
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
                                    comboBox_Per_District_En.Text = reader[98].ToString();
                                    comboBox_Per_District_Ba.Text = reader[99].ToString();
                                    comboBox_Per_PS_En.Text = reader[96].ToString();
                                    comboBox_Per_PS_Ba.Text = reader[97].ToString();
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

                                    dateTimePicker7.Text = reader[93].ToString();
                                    textBox21.Text = reader[94].ToString();
                                    string Forth = reader[95].ToString();
                                    if (Forth == "True")
                                    {
                                        checkBox7.Checked = true;
                                    }
                                    else
                                    {
                                        checkBox7.Checked = false;
                                    }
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
                                dateTimePicker7.Text = string.Empty; 
                                textBox21.Text = string.Empty; 
                                checkBox7.Checked = false;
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
                                    pictureBox_Employee_Photo.Image = new Bitmap(ms);
                                }
                                else
                                {
                                    pictureBox_Employee_Photo.Image = null; // ছবি নেই, ফাঁকা থাকবে
                                }
                            }
                            else
                            {
                                pictureBox_Employee_Photo.Image = null; // Record নেই, ফাঁকা থাকবে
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
                        pictureBox_Employee_Photo.Image = null; // TextBox ফাঁকা হলে ছবি ক্লিয়ার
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
                    dateTimePicker7.Enabled = false;
                    textBox21.Enabled = false; 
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
                    dateTimePicker7.Enabled = true;
                    textBox21.Enabled = true; 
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
                        checkBox7.Enabled = false;
                        dateTimePicker1.Enabled = false;
                        dateTimePicker2.Enabled = false;
                        dateTimePicker3.Enabled = false;
                        dateTimePicker4.Visible = false;
                        dateTimePicker4.Enabled = false;
                        dateTimePicker7.Enabled = false;
                        textBox15.Enabled = false;
                    }
                    else
                    {
                        checkBox4.Enabled = true;
                        checkBox5.Enabled = true;
                        checkBox6.Enabled = true;
                        checkBox7.Enabled = true;
                        dateTimePicker4.Visible = false;
                        dateTimePicker4.Enabled = false;
                        dateTimePicker7.Enabled = false;
                        textBox15.Enabled = true;
                    }
                    if (textBox16.Text == "Registered")
                    {
                        dateTimePicker4.Visible = true;
                        dateTimePicker4.Enabled = true;
                    }
                }
                {
                    listView1.Items.Clear();
                    try
                    {
                        string sql = "SELECT * FROM View_Training_Informations where ID_no='" + textBox_ID.Text + "'";
                        con = Bip.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                            if (reader.HasRows)
                            {
                                {
                                    ListViewItem item = new ListViewItem(reader[0].ToString());
                                    item.SubItems.Add(reader[2].ToString());
                                    item.SubItems.Add(reader[3].ToString());
                                    //item.SubItems.Add(reader[14].ToString());
                                    //item.SubItems.Add(reader[11].ToString());
                                    //item.SubItems.Add(reader[12].ToString());
                                    //item.SubItems.Add(reader[13].ToString());
                                    //item.SubItems.Add(reader[8].ToString());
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
        }

        private void Personal_Information_Update_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false; 
            {
                con = Bip.openConnection();
                string Cmd = "Select * from Training_Head_Informations";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Training_Head_Name";
                comboBox1.ValueMember = "Training_ID";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
            {
                con = Bip.openConnection();
                string Cmd = "Select * from View_Training_Subject_Information where Training_ID='" + comboBox1.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Subject_Name";
                comboBox2.ValueMember = "Subject_ID";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
            
            //========================[Covid19_Vaccine_Information]
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Vaccine_name from Covid19_Vaccine_Information order By Vaccine_name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox15.AutoCompleteMode = AutoCompleteMode.Suggest;
                textBox15.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox15.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================[Covid19_Vaccine_Status]
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Vaccine_Status_Name from Covid19_Vaccine_Status order By Vaccine_Status_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox16.AutoCompleteMode = AutoCompleteMode.Suggest;
                textBox16.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox16.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            
            //========================Religion
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Religion_Name from Religion order By Religion_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Religion.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Religion.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Religion.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================Marital_Status
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Marital_Status_name from Marital_Status order By Marital_Status_name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_marital_Status.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_marital_Status.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_marital_Status.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================Parmanent Village
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Villege_name from TB_Village_Info order By Villege_name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Per_Vill_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Per_Vill_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Per_Vill_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================Present Village
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Villege_name from TB_Village_Info order By Villege_name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_pre_Village.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_pre_Village.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_pre_Village.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================Nominee Village
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Villege_name from TB_Village_Info order By Villege_name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox_Nominee_Village_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                textBox_Nominee_Village_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox_Nominee_Village_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================Parmanent Post
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Post_Office_name from Post_office_Information order By Post_Office_name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Per_PO_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Per_PO_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Per_PO_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================Present Post
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Post_Office_name from Post_office_Information order By Post_Office_name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_post_office_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_post_office_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_post_office_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================Nominee Post
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Post_Office_name from Post_office_Information order By Post_Office_name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox_Nominee_Post_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                textBox_Nominee_Post_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox_Nominee_Post_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();

            //========================Nominee Realation
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Relation_Name from Relation order By Relation_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Emp_Relation_with_nominee_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Emp_Relation_with_nominee_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Emp_Relation_with_nominee_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================District_Name Parmanent
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select District_Name from District_Name_List order By District_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Per_District_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Per_District_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Per_District_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================District_Name_Present
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select District_Name from District_Name_List order By District_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Pre_Dis_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Pre_Dis_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Pre_Dis_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================District_Name_Nominee
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select District_Name from District_Name_List order By District_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Pre_District_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Pre_District_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Pre_District_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================Upozila
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Upazila_Name from Upazila_Name_List order By Upazila_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Per_PS_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Per_PS_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Per_PS_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================Upozila Present
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Upazila_Name from Upazila_Name_List order By Upazila_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Pre_PS_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Pre_PS_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Pre_PS_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================Upozila Nominee
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Upazila_Name from Upazila_Name_List order By Upazila_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox_Nominee_Police_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                textBox_Nominee_Police_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox_Nominee_Police_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            
    
            //==========Education Load=============
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Education_Name from tb_Education order By Education_Name asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                comboBox_Emp_Edu.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox_Emp_Edu.AutoCompleteSource = AutoCompleteSource.CustomSource;
                comboBox_Emp_Edu.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
            //========================Expriance Factory
            con = Bip.openConnection();
            {
                cmd = new SqlCommand("Select Factory_Name_English from Expriance_Factory_Information order By Factory_Name_English asc ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                AutoCompleteStringCollection Auto_search = new AutoCompleteStringCollection();
                while (reader.Read())
                {
                    Auto_search.Add(reader.GetString(0));
                }
                textBox_Old_Factory_En.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                textBox_Old_Factory_En.AutoCompleteSource = AutoCompleteSource.CustomSource;
                textBox_Old_Factory_En.AutoCompleteCustomSource = Auto_search;

            }
            con.Close();
        }

        private void comboBox_pre_Village_SelectedIndexChanged(object sender, EventArgs e)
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
                    comboBox_Per_PS_Ba.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "Select * from Employee_View_new where ID_no='" + textBox2.Text + "'";
                if (con.State != ConnectionState.Open)
                    con = Bip.openConnection();
                {
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox3.Text = reader[2].ToString();
                            textBox4.Text = reader[13].ToString();
                            textBox5.Text = reader[8].ToString();
                            textBox6.Text = reader[35].ToString();
                            textBox7.Text = reader[32].ToString();

                        }
                    }
                    else
                    {
                        MessageBox.Show("This ID- '" + textBox_ID.Text + "' Not Exists In your Database.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        textBox3.Text = string.Empty;
                        textBox4.Text = string.Empty;
                        textBox5.Text = string.Empty;
                        textBox6.Text = string.Empty;
                        textBox7.Text = string.Empty;
                    }
                    reader.Close();
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pictureBox_Employee_Photo.Image = Properties.Resources.Screenshot_3;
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
            comboBox_Per_Vill_Ba.Text =  string.Empty;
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
            textBox_Nominee_Village_En.Text = string.Empty;
            textBox_Nominee_Village_Ba.Text = string.Empty;
            textBox_Nominee_Post_En.Text = string.Empty;
            textBox_Nominee_Post_Ba.Text = string.Empty;
            textBox_Nominee_Police_En.Text = string.Empty;
            textBox_Nominee_Police_Ba.Text = string.Empty;
            comboBox_Pre_District_En.Text = string.Empty;
            comboBox_Pre_District_Ba.Text = string.Empty;
        }

        private void comboBox_Per_District_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Address_View where District_Name='" + comboBox_Per_District_En.Text + "' ";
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
                comboBox_pre_Village.Focus();
            }
        }

        private void comboBox_Per_PS_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Upazila_Name_List where Upazila_Name='" + comboBox_Per_PS_En.Text + "'";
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
                comboBox_Per_District_En.Focus();
            }
        }

        private void comboBox_Emp_Relation_with_nominee_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Relation where Relation_Name='" + comboBox_Emp_Relation_with_nominee_En.Text+ "'";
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
                textBox_Nominee_En.Focus();
            }
        }

        private void comboBox_Per_PO_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Post_office_Information where Post_Office_name='" + comboBox_Per_PO_En.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            comboBox_per_Po_Ba.Text = reader[2].ToString();
                        }
                    }
                    else
                    {
                        comboBox_per_Po_Ba.Text = string.Empty;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                comboBox_Per_PS_En.Focus();
            }
        }

        private void comboBox_Per_Vill_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from TB_Village_Info where Villege_name='" + comboBox_Per_Vill_En.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            comboBox_Per_Vill_Ba.Text = reader[2].ToString();
                        }
                    }
                    else
                    {
                        comboBox_Per_Vill_Ba.Text = string.Empty;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                comboBox_Per_PO_En.Focus();
            }
        }

        private void comboBox_pre_Village_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from TB_Village_Info where Villege_name='" + comboBox_pre_Village.Text + "'";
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
                comboBox_post_office_En.Focus();
            }
        }

        private void comboBox_post_office_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Post_office_Information where Post_Office_name='" + comboBox_post_office_En.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            comboBox_post_office_Ba.Text = reader[2].ToString();
                        }
                    }
                    else
                    {
                        comboBox_post_office_Ba.Text = string.Empty;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                comboBox_Pre_PS_En.Focus();
            }
        }

        private void comboBox_Pre_PS_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Upazila_Name_List where Upazila_Name='" + comboBox_Pre_PS_En.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            comboBox_Pre_PS_Ba.Text = reader[2].ToString();
                        }
                    }
                    else
                    {
                        comboBox_Pre_PS_Ba.Text = string.Empty;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                comboBox_Pre_Dis_En.Focus();
            }
        }

        private void comboBox_Pre_Dis_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Address_View where District_Name='" + comboBox_Pre_Dis_En.Text + "' ";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            comboBox_Pre_Dis_Ba.Text = reader[2].ToString();
                        }
                    }
                    else
                    {
                        comboBox_Pre_Dis_Ba.Text = string.Empty;

                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                textBox_House_holder_en.Focus();
            }
        }

        private void pictureBox_Employee_Photo_Click(object sender, EventArgs e)
        {
            pictureBox_Employee_Photo.Image.Save(Application.StartupPath + "\\image\\'" + textBox_ID.Text + "'.jpg");
        }

        private void textBox13_Click(object sender, EventArgs e)
        {
            if (textBox13.Text == "DD-MM-YYYY")
            {
                textBox13.Text = "";
            }
        }

        private void textBox12_Click(object sender, EventArgs e)
        {
            if (textBox12.Text == "DD-MM-YYYY")
            {
                textBox12.Text = "";
            }
        }

        private void textBox_Old_Factory_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Expriance_Factory_Information where Factory_Name_English='" + textBox_Old_Factory_En.Text + "' ";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox_Old_Factory_En.Text = reader[1].ToString();
                            textBox_Old_Factory_Ba.Text = reader[2].ToString();
                            textBox_OLd_Factory_Address_En.Text = reader[3].ToString();
                            textBox_OLd_Factory_Address_Ba.Text = reader[4].ToString();
                        }
                    }
                    else
                    {
                        textBox_Old_Factory_En.Text = string.Empty;
                        textBox_Old_Factory_Ba.Text = string.Empty;
                        textBox_OLd_Factory_Address_En.Text = string.Empty;
                        textBox_OLd_Factory_Address_Ba.Text = string.Empty; 

                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked == true)
            {
                dateTimePicker1.Enabled = true;
            }
            else
            {
                dateTimePicker1.Enabled = false;
            }
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked == true)
            {
                dateTimePicker2.Enabled = true;
            }
            else
            {
                dateTimePicker2.Enabled = false;
            }
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox6.Checked == true)
            {
                dateTimePicker3.Enabled = true;
            }
            else
            {
                dateTimePicker3.Enabled = false;
            }
        }

        private void textBox16_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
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
                    checkBox7.Enabled = true;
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

        private void comboBox1_Click(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                string Cmd = "Select * from View_Training_Subject_Information where Training_ID='" + comboBox1.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Subject_Name";
                comboBox2.ValueMember = "Subject_ID";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = Bip.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Employee_Wise_Training_Informations";
                    cmd.Parameters.AddWithValue("@ID_no", textBox_ID.Text.ToString());
                    cmd.Parameters.AddWithValue("@Training_ID", comboBox1.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@Subject_ID", comboBox2.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@From_Date", dateTimePicker5.Text.ToString());
                    cmd.Parameters.AddWithValue("@Till_Date", dateTimePicker6.Text.ToString());
                    cmd.Parameters.AddWithValue("@Duration_Days", textBox17.Text.ToString());
                    cmd.Parameters.AddWithValue("@Trainer_Name", textBox18.Text.ToString());
                    cmd.Parameters.AddWithValue("@Organization", textBox19.Text.ToString());
                    cmd.Parameters.AddWithValue("@Organization_Address", textBox20.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    if (textBox1.Text == "")
                    {
                        MessageBox.Show("Save Sucessful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Update Sucessful", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "SELECT * FROM View_Training_Informations where ID_no='" + textBox_ID.Text + "'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[2].ToString());
                                item.SubItems.Add(reader[3].ToString());
                                //item.SubItems.Add(reader[14].ToString());
                                //item.SubItems.Add(reader[11].ToString());
                                //item.SubItems.Add(reader[12].ToString());
                                //item.SubItems.Add(reader[13].ToString());
                                //item.SubItems.Add(reader[8].ToString());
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

        }

        private void textBox_Nominee_Village_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from TB_Village_Info where Villege_name='" + textBox_Nominee_Village_En.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox_Nominee_Village_Ba.Text = reader[2].ToString();
                        }
                    }
                    else
                    {
                        textBox_Nominee_Village_Ba.Text = string.Empty;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                textBox_Nominee_Post_En.Focus();
            }
        }

        private void textBox_Nominee_Post_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Post_office_Information where Post_Office_name='" + textBox_Nominee_Post_En.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox_Nominee_Post_Ba.Text = reader[2].ToString();
                        }
                    }
                    else
                    {
                        textBox_Nominee_Post_Ba.Text = string.Empty;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                textBox_Nominee_Police_En.Focus();
            }
        }

        private void textBox_Nominee_Police_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Upazila_Name_List where Upazila_Name='" + textBox_Nominee_Police_En.Text + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox_Nominee_Police_Ba.Text = reader[2].ToString();
                        }
                    }
                    else
                    {
                        textBox_Nominee_Police_Ba.Text = string.Empty;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                comboBox_Pre_District_En.Focus();
            }
        }

        private void comboBox_Pre_District_En_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    string sql = "Select * from Address_View where District_Name='" + comboBox_Pre_District_En.Text + "' ";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            comboBox_Pre_District_Ba.Text = reader[2].ToString();
                        }
                    }
                    else
                    {
                        comboBox_Pre_District_Ba.Text = string.Empty;

                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                tabPage4.Focus();
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                string Cmd = "Select * from View_Training_Subject_Information where Training_ID='" + comboBox1.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Subject_Name";
                comboBox2.ValueMember = "Subject_ID";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                con = Bip.openConnection();
                string Cmd = "Select * from View_Training_Subject_Information where Training_ID='" + comboBox1.SelectedValue + "'";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Subject_Name";
                comboBox2.ValueMember = "Subject_ID";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
        }

        private void textBox_ID_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verify that the pressed key isn't CTRL or any non-numeric digit
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
            // If you want, you can allow decimal (float) numbers
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox7.Checked == true)
            {
                dateTimePicker7.Enabled = true;
            }
            else
            {
                dateTimePicker7.Enabled = false;
            }
        }
    }
}
