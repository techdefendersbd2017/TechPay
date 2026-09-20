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
using TechDefenderSbd_HRM.Employee;
using TechDefenderSbd_HRM.Settings;
using TechDefenderSbd_HRM.Settings.Company;
using TechDefenderSbd_HRM.Attendance;
using TechDefenderSbd_HRM.Leave;
using TechDefenderSbd_HRM.Holiday;
using TechDefenderSbd_HRM.Salary;
using TechDefenderSbd_HRM.Report.Employee_Information;
using TechDefenderSbd_HRM.Store;
using TechDefenderSbd_HRM.IE_Planing;
using TechDefenderSbd_HRM.Repors_Views;
using TechDefenderSbd_HRM.Piece_Rate;
using TechDefenderSbd_HRM.Settings.User_Access_Panel;



namespace TechDefenderSbd_HRM.Leave
{
    public partial class Main_From : Form
    {
        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;
        String Factory_name;

        public Main_From(string user_name_ID,string user_name)
        {
            InitializeComponent();
            toolStripStatusLabel1.Text = user_name;
            toolStripStatusLabel4.Text = user_name_ID;

            
        }



        private void Main_From_Load(object sender, EventArgs e)
        {


            //Summary_View from = new Summary_View();
            //from.MdiParent = this;
            //from.Show();
            //========Total Absent Employee Start============================
            try
            {
                string sql = "Select * from TB_Company";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Factory_name = reader[1].ToString();
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel11.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



            {
                try
                {
                    string sql = "Select * from TB_Company where Company_name='" + Factory_name + "'";
                    con = Bip.openConnection();
                    {
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader != null && reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                dateTimePicker1.Text = reader[17].ToString();
                                dateTimePicker2.Text = reader[17].ToString();
                            }
                        }
                        else
                        {
                            dateTimePicker1.Text = string.Empty;
                            dateTimePicker2.Text = string.Empty;
                        }

                    }

                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }




            //========Total Absent Employee end============================
            //DateTime dt1 = DateTime.Now;
            //DateTime dt2 = dateTimePicker1.Value;//---DateTime.Parse("31/12/2018");
            //TimeSpan Tspan = dt2 - dt1;
            //lblLicence.Text = "| Note: Your Licence will expire after" + " " + Tspan.TotalDays.ToString("0") + " " + "days";
            //lblLastTime.Text = "| Log in Date && Time: " + DateTime.Now.ToString() + "";
            //this.Text = Factory_name .ToString()+ " User: " + toolStripStatusLabel1.Text + " Your Licence will expire after" + " " + Tspan.TotalDays.ToString("0") + " " + "days" + " " + "| Log in Date & Time: " + DateTime.Now.ToString() + "";
            
            //========Total Active Employee Start============================

            try
            {
                string sql = "Select count(*) from Employee_View_By_Code where [Resign_Status]='Active'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel5.Text = "Today Active Employee- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel5.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total Active Employee end============================
            //========Total New Employee Start============================
            try
            {
                string sql = "Select count(*) from Employee_View_By_Code where datepart(Month,Joining_Date)='" + dateTimePicker2.Value.Month + "' and datepart(Year,Joining_Date)='" + dateTimePicker2.Value.Year + "'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel7.Text = "Untill Now New Employee- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel7.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total New Employee end============================
            //========Total Male Employee Start============================
            try
            {
                string sql = "Select count(*) from Employee_View_By_Code where [Gender]='Male' and [Resign_Status]='Active' ";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel8.Text = "Total Male- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel8.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total Male Employee end============================
            //========Total Female Employee Start============================
            try
            {
                string sql = "Select count(*) from Employee_View_By_Code where [Gender]='Female' and [Resign_Status]='Active' ";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel9.Text = "Total Female- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel9.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total FeMale Employee end============================

            //========Total Present Employee Start============================
            try
            {
                string sql = "Select count(*) from emp_Attendance where [att_status]='Present' and [Work_date]='" + DateTime.Now.Date + "'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel6.Text = "Total Present- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel6.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total Present Employee end============================
            //========Total Late Employee Start============================
            try
            {
                string sql = "Select count(*) from emp_Attendance where [att_status]='Late' and [Work_date]='" + DateTime.Now.Date + "'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel10.Text = "Total Late- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel10.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total Late Employee end============================
            //========Total Absent Employee Start============================
            try
            {
                string sql = "Select count(*) from emp_Attendance where [att_status]='Absent' and [Work_date]='" + DateTime.Now.Date + "'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel11.Text = "Total Absent- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel11.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total Absent Employee end============================

            //============================================Soft Menu Load Start===================================================
            {
                try
                {           //================Setup Menu=================
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + toolStripStatusLabel4.Text + "' and Mnu_Code=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Setup_Menu.Text = reader["Mnu_Name"].ToString();
                        }
                    }
                    else
                    {
                        Setup_Menu.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Management=================
            {
                try
                {           
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + toolStripStatusLabel4.Text + "' and Mnu_Code=3";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Menu_Employee_Menagement.Text = reader["Mnu_Name"].ToString();
                        }
                    }
                    else
                    {
                        Menu_Employee_Menagement.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Leave Management=================
            {
                try
                {
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + toolStripStatusLabel4.Text + "' and Mnu_Code=4";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Leave.Text = reader["Mnu_Name"].ToString();
                            leaveToolStripMenuItem.Text = reader["Mnu_Name"].ToString();
                        }
                    }
                    else
                    {
                        Leave.Visible = false;
                        leaveToolStripMenuItem.Visible = false;

                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Attendance Management=================
            {
                try
                {
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + toolStripStatusLabel4.Text + "' and Mnu_Code=5";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Menu_Attendance.Text = reader["Mnu_Name"].ToString();
                        }
                    }
                    else
                    {
                        Menu_Attendance.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Payroll=================
            {
                try
                {
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + toolStripStatusLabel4.Text + "' and Mnu_Code=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Menu_Payroll.Text = reader["Mnu_Name"].ToString();
                        }
                    }
                    else
                    {
                        Menu_Payroll.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Reporting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + toolStripStatusLabel4.Text + "' and Mnu_Code=7";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Menu_Reports.Text = reader["Mnu_Name"].ToString();
                        }
                    }
                    else
                    {
                        Menu_Reports.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Approval=================
            {
                try
                {
                    string sql = "Select * from User_Access_Soft_Menus where user_id='" + toolStripStatusLabel4.Text + "' and Mnu_Code=8";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            approvelToolStripMenuItem.Text = reader["Mnu_Name"].ToString();
                        }
                    }
                    else
                    {
                        approvelToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            
            //============================================Soft Menu Load End===================================================
            //======================Sub Menu Setting start=====================================

            //================User Create=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=2 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Mnu_item_User_Create.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        Mnu_item_User_Create.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }

            //================User Access Control=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=3 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Menu_Item_User_Access_Control.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        Menu_Item_User_Access_Control.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Company Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=4 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Menu_Items_Company_Setting.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        Menu_Items_Company_Setting.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Brunch Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=5 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Menu_Items_Brunch.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        Menu_Items_Brunch.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Department Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=6 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            departmentToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        departmentToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Section Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=7 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            sectionToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        sectionToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================SubSection Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=8 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            lineToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        lineToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Designation Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=9 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            designationToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        designationToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Cetagory Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=10 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            categoryToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        categoryToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Floor Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=11 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            floorToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        floorToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Work Type Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=12 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            workTypeToolStripMenuItem2.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        workTypeToolStripMenuItem2.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Week off Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=13 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            workTypeToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        workTypeToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Shift Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=14 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            shiftSettingToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        shiftSettingToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Create Salary Break down Policy=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=15 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            createSalaryBrckdownPolicyToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        createSalaryBrckdownPolicyToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Allowance Setting=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=16 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            allowToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        allowToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Create Division=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=17 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            divisionToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        divisionToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
          
            //================Create District=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=18 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            districtToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        districtToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //===============Create Upzila
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=19 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            upzilaToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        upzilaToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Month Lock=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=20 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            lockToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        lockToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Festival Bonus Policy=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=21 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            festivalBounusPolicyToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        festivalBounusPolicyToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Advance Policy=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=22 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            advancePolicyToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        advancePolicyToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Annual Leave Payment Policy=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=23 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            annualLeavePaymentPolicyToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        annualLeavePaymentPolicyToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Training Head=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=24 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            headToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        headToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Training Subject=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=25 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            subjectToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        subjectToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Training Subject=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=26 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            jobDiscriptionToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        jobDiscriptionToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Create Leave Name=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=27 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            createLeaveNameToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        createLeaveNameToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            ////================Month Wise Leave Set=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=28 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            monthWiseLeaveSetToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        monthWiseLeaveSetToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Festival Leave Diclaration=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=29 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            festivalLeaveToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        festivalLeaveToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Festival Leave Diclaration=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=29 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            festivalLeaveToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        festivalLeaveToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Festival Leave Diclaration=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=30 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            festivalLeaveEmployeeWiseToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        festivalLeaveEmployeeWiseToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Over Time Planing=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=31 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            overtimePlaningToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        overtimePlaningToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Raw Data Update=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=32 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            rawDataUpdateToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        rawDataUpdateToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Over Time Adjustment=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=33 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            oTAdjustmentToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        oTAdjustmentToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Attendance Transfere=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=34 and [Menu_code]=2";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            attendanceTransfarToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        attendanceTransfarToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }

            //======================Sub Menu Setting End=====================================
            //======================Sub Menu HRM start=====================================
            //================Employee Registration=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=1 and [Menu_code]=3";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeeRegistrationToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeeRegistrationToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Personal Information Update=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=2 and [Menu_code]=3";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeePersonalInformationUpdateToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeePersonalInformationUpdateToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Information View=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=3 and [Menu_code]=3";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeeInformationUpdateToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeeInformationUpdateToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Seperation=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=4 and [Menu_code]=3";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeeSeperationToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeeSeperationToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Continuous Absent List=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=5 and [Menu_code]=3";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            ContinueAbsentList.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        ContinueAbsentList.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Lefty Letter Process=================            
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=6 and [Menu_code]=3";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            leftyLetterProcessToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        leftyLetterProcessToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            
            //================Employee Information Change=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=7 and [Menu_code]=3";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeeInformationChangeToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeeInformationChangeToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Bank Account Entry=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=8 and [Menu_code]=3";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            bankAccountEntryToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        bankAccountEntryToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee verify=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=9 and [Menu_code]=3";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeeVerifyToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeeVerifyToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Traning Information=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=10 and [Menu_code]=3";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeeTrainingToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeeTrainingToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Information Upload=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=11 and [Menu_code]=3";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                employeeUploadToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            employeeUploadToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //======================Sub Menu HRM end=====================================



            //======================Sub Menu Leave start=====================================


            //================Employee Wise Leave Allowcation=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=1 and [Menu_code]=4";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeeWiseLeaveAllowcationToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeeWiseLeaveAllowcationToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Leave Application=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=2 and [Menu_code]=4";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            leaveApplicationToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        leaveApplicationToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Short Leave=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=3 and [Menu_code]=4";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            shortLeaveToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        shortLeaveToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Years Wise Annual Leave Process=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=4 and [Menu_code]=4";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            yearsWiseAnnualLeaveProcessToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        yearsWiseAnnualLeaveProcessToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Anual Leave Days Calculation=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=5 and [Menu_code]=4";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            anualLeaveDaysToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        anualLeaveDaysToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }

            //======================Sub Menu Leave End=====================================



            //======================Sub Menu Leave Start=====================================
            //================Get Punch Data=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=1 and [Menu_code]=5";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            getPunchToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        getPunchToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Process Attendance=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=2 and [Menu_code]=5";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            prToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        prToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Manual Attendance=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=3 and [Menu_code]=5";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            manualAttendanceToolStripMenuItem2.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        manualAttendanceToolStripMenuItem2.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Shift Change=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=4 and [Menu_code]=5";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            shiftChangingToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        shiftChangingToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Special Day Declare=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=5 and [Menu_code]=5";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            generalDayDeclaretionToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        generalDayDeclaretionToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            
            //================Time Adjustment=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=7 and [Menu_code]=5";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            oTAdjustmentAutoToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        oTAdjustmentAutoToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //===============Menual Attandance Delete=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=8 and [Menu_code]=5";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            menualToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        menualToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Team Setup For Shift=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=9 and [Menu_code]=5";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            teamSetupForShiftToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        teamSetupForShiftToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //======================Sub Menu Attandance End=====================================

            //================Team Setup For Shift=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=10 and [Menu_code]=5";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            latePermissionEntryToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        latePermissionEntryToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //======================Sub Menu Attandance End=====================================



            //======================Sub Menu Payroll Start=====================================
            //================Salary Breakdown Process=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=1 and [Menu_code]=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            paySystemToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        paySystemToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Monthly Increment=================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=2 and [Menu_code]=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            monthlyIncrementToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        monthlyIncrementToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Deduction or Earning================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=3 and [Menu_code]=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            deductionToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        deductionToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Allowance Process================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=4 and [Menu_code]=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            allowanceProcessToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        allowanceProcessToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Salary Process================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=5 and [Menu_code]=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            salaryProcessToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        salaryProcessToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Festival Bonus Process================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=6 and [Menu_code]=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            festivalBounsToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        festivalBounsToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Advance Salary Process================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=7 and [Menu_code]=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            advanceSalaryToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        advanceSalaryToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Manual Increment Upload================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=8 and [Menu_code]=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            manualIncrementUploadToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        manualIncrementUploadToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Account Number Upload================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=9 and [Menu_code]=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            accountsUploderToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        accountsUploderToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Annual Leave Process================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=10 and [Menu_code]=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            annulLeavProToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        annulLeavProToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Increment Entry By IE================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='"+ toolStripStatusLabel4.Text + "' and Fome_Code=11 and [Menu_code]=6";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            incrementEntryByIEToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        incrementEntryByIEToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //======================Sub Menu Payroll End=====================================


            //======================Sub Menu Reports Start=====================================
            //================Employee Information================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=1 and [Menu_code]=7";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeeInfoToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeeInfoToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Attendance Information================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=2 and [Menu_code]=7";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            attendanceInfoToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        attendanceInfoToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Leave Information================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=3 and [Menu_code]=7";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            leaveInfoToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        leaveInfoToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Payroll Information================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=4 and [Menu_code]=7";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            payrollInfoToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        payrollInfoToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Annual Leave Information================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=5 and [Menu_code]=7";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            annualLeavePayToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        annualLeavePayToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Training Information================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=6 and [Menu_code]=7";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            trainingInformationToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        trainingInformationToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Service Book Information================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=7 and [Menu_code]=7";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            serviceBookToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        serviceBookToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Discipline Notice================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=8 and [Menu_code]=7";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            disciplineNoticeToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        disciplineNoticeToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Attendance Report================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=11 and [Menu_code]=7";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            attendanceReportsToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        attendanceReportsToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }


            //======================Sub Menu Reports end=====================================



            //======================Sub Menu Approval Start=====================================

            //================Employee Seperation Confirm================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=1 and [Menu_code]=8";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            toolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        toolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Re-Active================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=2 and [Menu_code]=8";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeeReActiveToolStripMenuItem1.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeeReActiveToolStripMenuItem1.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Delete================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=3 and [Menu_code]=8";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeeDeleteToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeeDeleteToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Attendance Delete Confirm================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=4 and [Menu_code]=8";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            attendanceDeleteToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        attendanceDeleteToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Leave Approval================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=5 and [Menu_code]=8";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            leaveApplactionToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        leaveApplactionToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Increment Approval================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=6 and [Menu_code]=8";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            incrementApprovallToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        incrementApprovallToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Deduction or Earning Approval================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=7 and [Menu_code]=8";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            deductionOrEarningApprovalToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        deductionOrEarningApprovalToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Information Cheange Confirm================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=8 and [Menu_code]=8";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            employeeInformationToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        employeeInformationToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Information Cheange Confirm================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=9 and [Menu_code]=8";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            latePermissionApprovalToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        latePermissionApprovalToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //================Employee Information Cheange Confirm================
            {
                try
                {
                    string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=10 and [Menu_code]=8";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            paymentStatusToolStripMenuItem.Text = reader["Fome_name"].ToString();
                        }
                    }
                    else
                    {
                        paymentStatusToolStripMenuItem.Visible = false;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }

            //======================Sub Menu Approval End=====================================




            ////============================================Soft Menu Istems Load Start===================================================
            ////================User Create=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=2";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                Mnu_item_User_Create.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            Mnu_item_User_Create.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================User Access Control=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=3";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                Menu_Item_User_Access_Control.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            Menu_Item_User_Access_Control.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}

            ////================Company Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=4";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                Menu_Items_Company_Setting.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            Menu_Items_Company_Setting.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Brunch Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=5";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                Menu_Items_Brunch.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            Menu_Items_Brunch.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Department Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=6";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                departmentToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            departmentToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Section Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=7";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                sectionToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            sectionToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================SubSection Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=8";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                lineToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            lineToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Designation Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=9";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                designationToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            designationToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Cetagory Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=10";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                categoryToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            categoryToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Floor Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=11";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                floorToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            floorToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Work Type Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=12";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                workTypeToolStripMenuItem2.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            workTypeToolStripMenuItem2.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Week off Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=13";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                workTypeToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            workTypeToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}

            
            ////================Shift Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=14";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                shiftSettingToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            shiftSettingToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Salary Brack down Policy=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=15";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                createSalaryBrckdownPolicyToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            createSalaryBrckdownPolicyToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Set Allowance=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=16";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                allowToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            allowToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Create Division=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=17";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                divisionToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            divisionToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
          
            ////================Create District=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=18";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                districtToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            districtToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=30062";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                toolStripMenuItem2.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            toolStripMenuItem2.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=30063";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                headToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            headToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=30064";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                subjectToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            subjectToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////-------------------Store IN Setting Menu
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=63";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                storeToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            storeToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
           
            ////-----------------------------
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=64";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                createProductHeadToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            createProductHeadToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=65";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                createProductNameToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            createProductNameToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=66";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                employeeSkillInformationToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            employeeSkillInformationToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=67";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                bankAccountEntryToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            bankAccountEntryToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=19";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                upzilaToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            upzilaToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Department Setting=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=40062";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                jobDiscriptionToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            jobDiscriptionToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}

            ////================Month Lock=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=20";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                lockToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            lockToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////===================HRM Menu======================================
            
            ////================Employee Information Update=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=22";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                employeeInformationUpdateToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            employeeInformationUpdateToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Employee Seperation=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=23";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                employeeSeperationToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            employeeSeperationToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Lefty Letter Process=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=24";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                leftyLetterProcessToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            leftyLetterProcessToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Create Leave Name=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=25";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                createLeaveNameToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            createLeaveNameToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Month Wise Leave Set=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=26";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                monthWiseLeaveSetToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            monthWiseLeaveSetToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
           
            ////================Employee Wise Leave Allowcation=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=27";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                employeeWiseLeaveAllowcationToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            employeeWiseLeaveAllowcationToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Festival Leave Decelartion=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=28";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                festivalLeaveToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            festivalLeaveToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=20059";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                annualLeavePaymentPolicyToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            annualLeavePaymentPolicyToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Leave Application=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=29";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                leaveApplicationToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            leaveApplicationToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Earn Leave Days Calculation=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=30";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                anualLeaveDaysToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            anualLeaveDaysToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}            
           
            ////================Manual Attendance=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=33";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                manualAttendanceToolStripMenuItem2.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            manualAttendanceToolStripMenuItem2.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}

            ////================Time Adjustment=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=71";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                timeAdjustmentToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            timeAdjustmentToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}


            ////================Attendance Transfar=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=34";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                attendanceTranasfarToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            attendanceTranasfarToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Attendance Shift Change=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=35";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                shiftChangingToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            shiftChangingToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Pay System Process=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=36";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                paySystemToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            paySystemToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Monthly Increment=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=37";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                monthlyIncrementToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            monthlyIncrementToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Deduction=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=38";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                deductionToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            deductionToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Allowance Processs=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=39";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                allowanceProcessToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            allowanceProcessToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=20061";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                annulLeavProToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            annulLeavProToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Allowance Processs=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=40";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                salaryProcessToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            salaryProcessToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Allowance Processs=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=41";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                bankForwordingToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            bankForwordingToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Employee Information=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=42";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                employeeInfoToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            employeeInfoToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Leave Information=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=43";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                leaveInfoToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            leaveInfoToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Attendance Information=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=44";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                attendanceInfoToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            attendanceInfoToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Attendance Reports=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=70";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                attendanceReportsToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            attendanceReportsToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Payroll Information=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=45";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                payrollInfoToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            payrollInfoToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////=====================================================================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=20060";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                annualLeavePayToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            annualLeavePayToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////=====================================================================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=69";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                disciplineNoticeToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            disciplineNoticeToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Payroll Information=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=47";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                festivalBounusPolicyToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            festivalBounusPolicyToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////============================================================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=48";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                advancePolicyToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            advancePolicyToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////============================================================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=49";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                festivalBounsToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            festivalBounsToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////============================================================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=50";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                advanceSalaryToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            advanceSalaryToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////===============================================================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=51";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                generalDayDeclaretionToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            generalDayDeclaretionToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////===============================================================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=52";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                leftyLetterProcessToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            leftyLetterProcessToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////===============================================================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=53";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                probationTimeSeperationLetterToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            probationTimeSeperationLetterToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////===============================================================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=54";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                employeeInformationChangeToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            employeeInformationChangeToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=21";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                employeeInformationUpdateToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            employeeInformationUpdateToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=57";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                serviceBookToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            serviceBookToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////============================================Approval===========================================================================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=58";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                toolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            toolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=59";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                employeeReActiveToolStripMenuItem1.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            employeeReActiveToolStripMenuItem1.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=60";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                leaveApplactionToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            leaveApplactionToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=61";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                incrementApprovallToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            incrementApprovallToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=62";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                deductionOrEarningApprovalToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            deductionOrEarningApprovalToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=10058";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                accountsUploderToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            accountsUploderToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=20058";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                shortLeaveToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            shortLeaveToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=68";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                yearsWiseAnnualLeaveProcessToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            yearsWiseAnnualLeaveProcessToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Employee Registration=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=50062";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                monthlyIncrementListViewToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            monthlyIncrementListViewToolStripMenuItem.Visible = false;
            //            monthlyIncrementListViewToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            ////================Bank Increment Upload Information=================
            //{
            //    try
            //    {
            //        string sql = "Select * from User_Access_Options where user_id='" + toolStripStatusLabel4.Text + "' and Fome_Code=73";
            //        con = Bip.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.HasRows)
            //        {
            //            while (reader.Read())
            //            {
            //                manualIncrementUploadToolStripMenuItem.Text = reader["Fome_name"].ToString();
            //            }
            //        }
            //        else
            //        {
            //            manualIncrementUploadToolStripMenuItem.Visible = false;
            //        }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //============================================Soft Menu Istems Load End===================================================

            
                        
        }



        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void leftOutLatterToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mailToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }



        private void employeeRegistrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Personal_Information_Update"] as Personal_Information_Update) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Personal_Information_Update from = new Personal_Information_Update(ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }



        private void sinOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void Main_From_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want to close your application?","Techdefendersbd",MessageBoxButtons.YesNo) == DialogResult.No)
            {
                e.Cancel = true;
            }
            Form1 from = new Form1();
            from.Show();
        }

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void branchNameToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void catagoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void shiftToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Form_Shift"] as Form_Shift) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Form_Shift from = new Form_Shift();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void dataGateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Form_Gate_Data"] as Form_Gate_Data) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Form_Gate_Data from = new Form_Gate_Data();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void processAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Process_Attendance"] as Process_Attendance) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Process_Attendance from = new Process_Attendance();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void employeeInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Form_Employee_Information"] as Form_Employee_Information) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Form_Employee_Information from = new Form_Employee_Information();
            //    from.MdiParent = this;
            //    from.Show();
            //}


            
        }

        private void appointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void gateEmployeeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void leaveAllowcationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void leaveApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Leave_Application"] as Leave_Application) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Leave_Application from = new Leave_Application();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void holidayAplyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Holidays_Apply"] as Holidays_Apply) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Holidays_Apply from = new Holidays_Apply();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void manualAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void processSalaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Process_Salary"] as Process_Salary) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Process_Salary from = new Process_Salary();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void backupToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void monthlyIncrementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Manual_Increment"] as Manual_Increment) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Manual_Increment from = new Manual_Increment();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void attendanceTransfarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void monthlyAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void leaveProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void monthWiseLeaveSetToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void deductionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Deduction"] as Deduction) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Deduction from = new Deduction();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void manualAttendanceToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void shiftChangingToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void monthlyAttendenceProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Monthly_Attendance_Process"] as Monthly_Attendance_Process) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Monthly_Attendance_Process from = new Monthly_Attendance_Process();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void bankForwordingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Bank_Forwording"] as Bank_Forwording) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Bank_Forwording from = new Bank_Forwording();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void annualLeaveProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void salaryBrackdownToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void paySystemProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Process_Pay_System"] as Process_Pay_System) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Process_Pay_System from = new Process_Pay_System();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void employeeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void attendanceReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Attendance_System"] as Attendance_System) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Attendance_System from = new Attendance_System();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void employeeInformationToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Employee_System"] as Employee_System) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Employee_System from = new Employee_System();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void payrollInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //if ((Application.OpenForms["Payroll_Information"] as Payroll_Information) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Payroll_Information from = new Payroll_Information();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void allowanceProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Allowance_Process"] as Allowance_Process) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Allowance_Process from = new Allowance_Process();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void Mnu_item_User_Create_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Form_Create_User"] as Form_Create_User) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Form_Create_User from = new Form_Create_User();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void Menu_Item_User_Access_Control_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["User_Access_Control_Panel_Main_View"] as User_Access_Control_Panel_Main_View) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    User_Access_Control_Panel_Main_View from = new User_Access_Control_Panel_Main_View();
            //    from.MdiParent = this;
            //    from.Show();
            //}
            if ((Application.OpenForms["User_Access"] as User_Access) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                User_Access from = new User_Access();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void Menu_Items_Company_Setting_Click(object sender, EventArgs e)
        {

            if ((Application.OpenForms["Form_Company_Name"] as Form_Company_Name) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Form_Company_Name from = new Form_Company_Name();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void Menu_Items_Brunch_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Form_Branch_Name"] as Form_Branch_Name) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Form_Branch_Name from = new Form_Branch_Name();
                from.MdiParent = this;
                from.Show();
            }
        }







        private void OpenWebPage(string pageUrl)
        {
            foreach (Form child in this.MdiChildren)
            {
                WebView existing = child as WebView;
                if (existing != null &&
                    string.Equals(existing.PageUrl, pageUrl, StringComparison.OrdinalIgnoreCase))
                {
                    if (existing.WindowState == FormWindowState.Minimized)
                        existing.WindowState = FormWindowState.Normal;

                    existing.Activate();
                    return;
                }
            }

            WebView frm = new WebView(pageUrl);
            frm.MdiParent = this;
            frm.Show();
        }

        private void departmentToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenWebPage("http://www.es.techdefendersbd.com/HRMPayroll/HRConfiguration/HRMSetting/DepartmentSetting.aspx");
        }
        private void sectionToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenWebPage("http://www.es.techdefendersbd.com/HRMPayroll/HRConfiguration/HRMSetting/SectionInformation.aspx");

            //if ((Application.OpenForms["Form_Section_name"] as Form_Section_name) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Form_Section_name from = new Form_Section_name();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void lineToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenWebPage("http://www.es.techdefendersbd.com/HRMPayroll/HRConfiguration/HRMSetting/CreateSubSection.aspx");
            //if ((Application.OpenForms["Form_Line_Name"] as Form_Line_Name) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Form_Line_Name from = new Form_Line_Name();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void designationToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenWebPage("http://www.es.techdefendersbd.com/HRMPayroll/HRConfiguration/HRMSetting/DesignationInformation.aspx");
            //if ((Application.OpenForms["Form_Designation"] as Form_Designation) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Form_Designation from = new Form_Designation();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void categoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenWebPage("http://www.es.techdefendersbd.com/HRMPayroll/HRConfiguration/HRMSetting/CreateCategory.aspx");
            //if ((Application.OpenForms["Form_Catagory"] as Form_Catagory) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Form_Catagory from = new Form_Catagory();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void workTypeToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Work_Type"] as Work_Type) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Work_Type from = new Work_Type();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void divisionToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Division_List"] as Division_List) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Division_List from = new Division_List();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void districtToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["District_List"] as District_List) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                District_List from = new District_List();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void upzilaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Upzila_information"] as Upzila_information) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Upzila_information from = new Upzila_information();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void lockToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Lock"] as Lock) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Lock from = new Lock();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void createSalaryBrckdownPolicyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Brack_Down_Option"] as Brack_Down_Option) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Brack_Down_Option from = new Brack_Down_Option();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void allowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Allowance_Set"] as Allowance_Set) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Allowance_Set from = new Allowance_Set();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void employeeRegistrationToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Employee_Entry"] as Employee_Entry) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Employee_Entry from = new Employee_Entry(ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
            
        }

        private void employeeInformationUpdateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Probation_Time_Extension"] as Probation_Time_Extension) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Probation_Time_Extension from = new Probation_Time_Extension(ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void leftyLetterProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Employee_Separation"] as Employee_Separation) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Employee_Separation from = new Employee_Separation();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void festivalLeaveDiclarationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void createLeaveNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Leave_Allowcation"] as Leave_Allowca) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Leave_Allowca from = new Leave_Allowca();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void monthWiseLeaveSetToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void employeeWiseLeaveAllowcationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Leave_process"] as Leave_process) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Leave_process from = new Leave_process();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void leaveApplicationToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Leave_Application"] as Leave_Application) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Leave_Application from = new Leave_Application();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void anualLeaveDaysToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void getPunchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void prToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Process_Attendance"] as Process_Attendance) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Process_Attendance from = new Process_Attendance(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void manualAttendanceToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["AttendanceS"] as AttendanceS) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    AttendanceS from = new AttendanceS(ds.Rows[0][0].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void attendanceTranasfarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void shiftChangingToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Shift_Change"] as Shift_Change) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Shift_Change from = new Shift_Change(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void paySystemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Process_Pay_System"] as Process_Pay_System) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Process_Pay_System from = new Process_Pay_System();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void monthlyIncrementToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Increment_Entry"] as Increment_Entry) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Increment_Entry from = new Increment_Entry();
            //    from.MdiParent = this;
            //    from.Show();
            //}
            if ((Application.OpenForms["Increment_Entry"] as Increment_Entry) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Increment_Entry from = new Increment_Entry(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void deductionToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Deduction_or_Earning"] as Deduction_or_Earning) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Deduction_or_Earning from = new Deduction_or_Earning();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void allowanceProcessToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Allowance_Process"] as Allowance_Process) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Allowance_Process from = new Allowance_Process(ds.Rows[0][0].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void salaryProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Process_Salary"] as Process_Salary) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Process_Salary from = new Process_Salary(ds.Rows[0][0].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void bankForwordingToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Bank_Forwording"] as Bank_Forwording) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Bank_Forwording from = new Bank_Forwording();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void employeeInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {


            if ((Application.OpenForms["Employee_System"] as Employee_System) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Employee_System from = new Employee_System(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }



            //if ((Application.OpenForms["Employee_System"] as Employee_System) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Employee_System from = new Employee_System();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void attendanceInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Attendance_System"] as Attendance_System) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Attendance_System from = new Attendance_System(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }

        }

        private void payrollInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Payroll_Information"] as Payroll_Information) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Payroll_Information from = new Payroll_Information(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
            
        }

        private void databaseBackupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Database_Backup"] as Database_Backup) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Database_Backup from = new Database_Backup();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void shiftSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Form_Shift"] as Form_Shift) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Form_Shift from = new Form_Shift();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void manualAttendence2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Manual_Attendance_2"] as Manual_Attendance_2) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Manual_Attendance_2 from = new Manual_Attendance_2();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void advancePolicyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Advance_Salary_Policy"] as Advance_Salary_Policy) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Advance_Salary_Policy from = new Advance_Salary_Policy();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void festivalBounsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Festival_Bonus_Process"] as Festival_Bonus_Process) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Festival_Bonus_Process from = new Festival_Bonus_Process();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void advanceSalaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Advance_Salary_Process"] as Advance_Salary_Process) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Advance_Salary_Process from = new Advance_Salary_Process();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void generalDayDeclaretionToolStripMenuItem_Click(object sender, EventArgs e)
        {


            if ((Application.OpenForms["General_Duty_Declare"] as General_Duty_Declare) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    General_Duty_Declare from = new General_Duty_Declare(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void leftyLetterProcessToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Left_Out_list"] as Left_Out_list) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Left_Out_list from = new Left_Out_list();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void billEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Production_Bill_Entry"] as Production_Bill_Entry) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Production_Bill_Entry from = new Production_Bill_Entry();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void employeeSeperationToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if ((Application.OpenForms["Employee_Seperations"] as Employee_Seperations) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Employee_Seperations from = new Employee_Seperations(ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }          
        }

        private void gatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Form_Gate_Data"] as Form_Gate_Data) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Form_Gate_Data from = new Form_Gate_Data();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void probationTimeSeperationLetterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Probation_TimeDismiss_letter"] as Probation_TimeDismiss_letter) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Probation_TimeDismiss_letter from = new Probation_TimeDismiss_letter(ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void employeeInformationChangeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Employee_Information_Change_Update"] as Employee_Information_Change_Update) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Employee_Information_Change_Update from = new Employee_Information_Change_Update(ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void finalSattlementProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Full_Final_Sattlement"] as Full_Final_Sattlement) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Full_Final_Sattlement from = new Full_Final_Sattlement();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void employeeInformationUpdateToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Form_Employee"] as Form_Employee) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Form_Employee from = new Form_Employee(ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void employeePersonalInformationUpdateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Personal_Information_Update"] as Personal_Information_Update) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Personal_Information_Update from = new Personal_Information_Update(ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void createLeaveNameToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Leave_Allowcation"] as Leave_Allowca) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Leave_Allowca from = new Leave_Allowca();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void monthWiseLeaveSetToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Month_Wise_leave_Set"] as Month_Wise_leave_Set) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Month_Wise_leave_Set from = new Month_Wise_leave_Set();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void festivalLeaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Holidays_Apply"] as Holidays_Apply) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Holidays_Apply from = new Holidays_Apply();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void leaveInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Leave_Informations_R"] as Leave_Informations_R) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Leave_Informations_R from = new Leave_Informations_R(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void logOutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to sinout your account?", "Techdefenders", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                //e.Cancel = true;
                Form1 from = new Form1();
                from.Show();
                this.Dispose();
            }
        }

        private void leaveApplactionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Leave_Approved"] as Leave_Approved) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Leave_Approved from = new Leave_Approved();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void incrementApprovallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Increment_Approval"] as Increment_Approval) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Increment_Approval from = new Increment_Approval();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void employeeReActiveToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Employee_Re_Active"] as Employee_Re_Active) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Employee_Re_Active from = new Employee_Re_Active();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Employee_Seperation_Confirm"] as Employee_Seperation_Confirm) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Employee_Seperation_Confirm from = new Employee_Seperation_Confirm();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void serviceBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["View_Service_book"] as View_Service_book) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    View_Service_book from = new View_Service_book(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void getPunchToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OpenWebPage("http://www.es.techdefendersbd.com/HRMPayroll/AttendanceManagementSystem/PunchDataImport.aspx");
            //if ((Application.OpenForms["Form_Gate_Data"] as Form_Gate_Data) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    Form_Gate_Data from = new Form_Gate_Data();
            //    from.MdiParent = this;
            //    from.Show();
            //}
        }

        private void deductionOrEarningApprovalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Deduction_or_Earning_Approval"] as Deduction_or_Earning_Approval) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Deduction_or_Earning_Approval from = new Deduction_or_Earning_Approval();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void accountsUploderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Account_No_Upload"] as Account_No_Upload) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Account_No_Upload from = new Account_No_Upload();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void shortLeaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Short_Leave"] as Short_Leave) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Short_Leave from = new Short_Leave();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void employeeDeleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if ((Application.OpenForms["Employee_Delete"] as Employee_Delete) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Employee_Delete from = new Employee_Delete(ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void annualLeavePaymentPolicyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Annual_Leave_Payment_Policy"] as Annual_Leave_Payment_Policy) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Annual_Leave_Payment_Policy from = new Annual_Leave_Payment_Policy();
                from.MdiParent = this;
                from.Show();
            }
        }



        private void annulLeavProToolStripMenuItem_Click(object sender, EventArgs e)
        {


            if ((Application.OpenForms["Anual_Leave_Payment_Process"] as Anual_Leave_Payment_Process) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Anual_Leave_Payment_Process from = new Anual_Leave_Payment_Process(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void annualLeavePayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Annual_Leave_Payment_Report"] as Annual_Leave_Payment_Report) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Annual_Leave_Payment_Report from = new Annual_Leave_Payment_Report(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void timeAdjustmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["OT_Adjust_Information"] as OT_Adjust_Information) != null)
            //{
            //    MessageBox.Show("This Fantion Al-ready Open");
            //}
            //else
            //{
            //    OT_Adjust_Information from = new OT_Adjust_Information();
            //    from.MdiParent = this;
            //    from.Show();
            //}


            
        }

        private void festivalBounusPolicyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Festival_Bonus_Policy"] as Festival_Bonus_Policy) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Festival_Bonus_Policy from = new Festival_Bonus_Policy();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void employeeVerifyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Employee_verify_List"] as Employee_verify_List) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Employee_verify_List from = new Employee_verify_List();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void festivalLeaveEmployeeWiseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Employee_Wise_Holidays"] as Employee_Wise_Holidays) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Employee_Wise_Holidays from = new Employee_Wise_Holidays();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void headToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Training_Head"] as Training_Head) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Training_Head from = new Training_Head();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void subjectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Training_Subject"] as Training_Subject) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Training_Subject from = new Training_Subject();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void toolStripStatusLabel12_Click(object sender, EventArgs e)
        {
            dateTimePicker2.Value = DateTime.Now.Date;
            //========Total Active Employee Start============================
            try
            {
                string sql = "Select count(*) from Employee_View_By_Code where [Resign_Status]='Active'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel5.Text = "Today Active Employee- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel5.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total Active Employee end============================
            //========Total New Employee Start============================
            try
            {
                string sql = "Select count(*) from Employee_View_By_Code where datepart(Month,Joining_Date)='" + dateTimePicker2.Value.Month + "' and datepart(Year,Joining_Date)='" + dateTimePicker2.Value.Year + "'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel7.Text = "Untill Now New Employee- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel7.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total New Employee end============================
            //========Total Male Employee Start============================
            try
            {
                string sql = "Select count(*) from Employee_View_By_Code where [Gender]='Male' and [Resign_Status]='Active' ";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel8.Text = "Total Male- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel8.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total Male Employee end============================
            //========Total Female Employee Start============================
            try
            {
                string sql = "Select count(*) from Employee_View_By_Code where [Gender]='Female' and [Resign_Status]='Active' ";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel9.Text = "Total Female- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel9.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total FeMale Employee end============================

            //========Total Present Employee Start============================
            try
            {
                string sql = "Select count(*) from emp_Attendance where [att_status]='Present' and [Work_date]='" + DateTime.Now.Date+ "'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel6.Text = "Total Present- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel6.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total Present Employee end============================
            //========Total Late Employee Start============================
            try
            {
                string sql = "Select count(*) from emp_Attendance where [att_status]='Late' and [Work_date]='" + DateTime.Now.Date+ "'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel10.Text = "Total Late- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel10.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total Late Employee end============================
            //========Total Absent Employee Start============================
            try
            {
                string sql = "Select count(*) from emp_Attendance where [att_status]='Absent' and [Work_date]='" + DateTime.Now.Date + "'";
                con = Bip.openConnection();
                cmd = new SqlCommand(sql, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        toolStripStatusLabel11.Text = "Total Absent- " + reader[0].ToString() + ", ";
                    }
                }
                else
                {
                    //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    toolStripStatusLabel11.Text = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //========Total Absent Employee end============================
        }

        private void jobDiscriptionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Job_Description"] as Job_Description) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Job_Description from = new Job_Description();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void menuStrip3_Click(object sender, EventArgs e)
        {
            //if ((Application.OpenForms["Summary_View"] as Summary_View) == null)
            //{
            //    Summary_View from = new Summary_View();
            //    from.MdiParent = this;
            //    from.Show();
            //}
            //else
            //{
            //    Summary_View from = new Summary_View();
            //    from.MdiParent = this;
            //    from.Hide();
            //}
        }

        private void monthlyIncrementListViewToolStripMenuItem_Click(object sender, EventArgs e)
        {


            if ((Application.OpenForms["Staff_Increment_List_View"] as Staff_Increment_List_View) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Staff_Increment_List_View from = new Staff_Increment_List_View(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void overtimePlaningToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Overtime_Planing"] as Overtime_Planing) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Overtime_Planing from = new Overtime_Planing();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void employeeTrainingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Training_Information_Update"] as Training_Information_Update) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Training_Information_Update from = new Training_Information_Update();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void trainingInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Training_Information"] as Training_Information) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Training_Information from = new Training_Information(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void createProductHeadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Create_Product_Head"] as Create_Product_Head) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Create_Product_Head from = new Create_Product_Head();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void createProductNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Create_Product_Information"] as Create_Product_Information) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Create_Product_Information from = new Create_Product_Information();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void employeeSkillInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Operator_Skill_Informations"] as Operator_Skill_Informations) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Operator_Skill_Informations from = new Operator_Skill_Informations();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void bankAccountEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Bank_Account_Entry"] as Bank_Account_Entry) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Bank_Account_Entry from = new Bank_Account_Entry();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void productReceiveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Product_Receive_Information"] as Product_Receive_Information) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Product_Receive_Information from = new Product_Receive_Information();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void incrementEntryByIEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Increment_Entry_new"] as Increment_Entry_new) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Increment_Entry_new from = new Increment_Entry_new();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void receiveApproveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Receive_Approved"] as Receive_Approved) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Receive_Approved from = new Receive_Approved();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void incrementEntryByIEToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Increment_Send_For_Approval"] as Increment_Send_For_Approval) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Increment_Send_For_Approval from = new Increment_Send_For_Approval();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void yearsWiseAnnualLeaveProcessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Years_Wise_Annual_Leave_Process"] as Years_Wise_Annual_Leave_Process) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Years_Wise_Annual_Leave_Process from = new Years_Wise_Annual_Leave_Process(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void disciplineNoticeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Discipline_Notice"] as Discipline_Notice) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Discipline_Notice from = new Discipline_Notice(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void punchCardEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Punch_Card_Entry"] as Punch_Card_Entry) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Punch_Card_Entry from = new Punch_Card_Entry();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void employeeInformationToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Employee_Information_Change_Approval"] as Employee_Information_Change_Approval) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Employee_Information_Change_Approval from = new Employee_Information_Change_Approval();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void menuStrip3_MouseHover(object sender, EventArgs e)
        {
        }


        private void attendanceDeleteToolStripMenuItem_Click(object sender, EventArgs e)
        {


            if ((Application.OpenForms["Attendance_Delete_Approval"] as Attendance_Delete_Approval) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Attendance_Delete_Approval from = new Attendance_Delete_Approval(ds.Rows[0][0].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void noticeInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

       

        private void paymentStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Payment_Status_Setting"] as Payment_Status_Setting) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Payment_Status_Setting from = new Payment_Status_Setting(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void attendanceReportsToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Attendance_Information"] as Attendance_Information) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Attendance_Information from = new Attendance_Information(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void menualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Manual_Attendance_2"] as Manual_Attendance_2) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Manual_Attendance_2 from = new Manual_Attendance_2();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void manualIncrementUploadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Manual_Increment_upload"] as Manual_Increment_upload) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Manual_Increment_upload from = new Manual_Increment_upload();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void ironBillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Production_Entry"] as Production_Entry) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Production_Entry from = new Production_Entry();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void attendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void rawDataUpdateToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Main_From_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.Control && e.KeyCode == Keys.F12)
            {
                //=============My Policy
                if (companyPolicyToolStripMenuItem.Visible == false)
                {
                    companyPolicyToolStripMenuItem.Visible = true;
                }
                else
                {
                    companyPolicyToolStripMenuItem.Visible = false;
                }                
            }
        }
        
        private void rawDataUpdateToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Attendance_Row_Data_Update"] as Attendance_Row_Data_Update) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Attendance_Row_Data_Update from = new Attendance_Row_Data_Update();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void oTAdjustmentToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["OT_Adjustment_Information"] as OT_Adjustment_Information) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                OT_Adjustment_Information from = new OT_Adjustment_Information();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void employeeUploadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["EmployeeUpload"] as EmployeeUpload) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                EmployeeUpload from = new EmployeeUpload();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void oTAdjustmentAutoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["OT_Adjust_Information"] as OT_Adjust_Information) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    OT_Adjust_Information from = new OT_Adjust_Information(ds.Rows[0][0].ToString(), ds.Rows[0][1].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void teamSetupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void teamSetupForShiftToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Team_Wise_Employee_Setup"] as Team_Wise_Employee_Setup) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Team_Wise_Employee_Setup from = new Team_Wise_Employee_Setup();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void attendanceTransfarToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Data_Transfar"] as Data_Transfar) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Data_Transfar from = new Data_Transfar();
                from.MdiParent = this;
                from.Show();
            }
        }


        private void latePermissionEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Late_Permition_Entry"] as Late_Permition_Entry) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Late_Permition_Entry from = new Late_Permition_Entry(ds.Rows[0][0].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void latePermissionApprovalToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if ((Application.OpenForms["Late_Entry_Approval"] as Late_Entry_Approval) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                con = Bip.openConnection();
                SqlDataAdapter dt = new SqlDataAdapter("Select * from B_User where Name='" + toolStripStatusLabel1.Text + "'", con);
                DataTable ds = new System.Data.DataTable();
                dt.Fill(ds);
                if (ds.Rows.Count == 1)
                {
                    Late_Entry_Approval from = new Late_Entry_Approval(ds.Rows[0][0].ToString());
                    from.MdiParent = this;
                    from.Show();
                }
                else
                {
                    MessageBox.Show("Please Again Type Your Currect User Name And Password?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
        }

        private void Main_From_MdiChildActivate_1(object sender, EventArgs e)
        {
            
        }

        private void rawDataUpdateToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void databaseBackupToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Database_Backup"] as Database_Backup) != null)
            {
                MessageBox.Show("This Fantion Al-ready Open");
            }
            else
            {
                Database_Backup from = new Database_Backup();
                from.MdiParent = this;
                from.Show();
            }
        }

        private void randomAbsentManualAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenWebPage("http://www.es.techdefendersbd.com/HRMPayroll/AttendanceManagementSystem/RandomAbsentAttendance.aspx");
        }
    }
}
