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

namespace TechDefenderSbd_HRM.Leave
{
    public partial class Leave_Application : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public static string reportName = "";
        public static DateTime reportDate;
        public static string prm = "";
        public static string ID_no = "";

        public Leave_Application()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            label16.Text = "2";
            label20.Text = "1";
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM Leave_Name_List";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Leave_List.DisplayMember = "Leave_Name";
                comboBox_Leave_List.ValueMember = "Leave_code";
                comboBox_Leave_List.DataSource = ds.Tables[0];
                comboBox_Leave_List.Enabled = true;
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label19.Text = "";
            //=====================Lock System========================================
            {
                try
                {
                    string sql = "SELECT * FROM Lock_Months where datepart(Month,Lock_Month) ='" + From_Date.Value.Month + "' and datepart(Year,Lock_Month) ='" + From_Date.Value.Year + "'";
                    if (con.State != ConnectionState.Open)
                        con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                label19.Text = reader[6].ToString();
                            }
                        }
                        else
                        {

                            //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }

            if (label19.Text != "Lock")
            {
                if (label20.Text != "0")
                {
                    if (textBox1.Text != "0")
                    {
                        textBox2.Text = string.Empty;
                        textBox8.Text = string.Empty;
                        label16.Text = "2";

                        if (textBox3.Text == "Active")
                        {
                            textBox2.Text = string.Empty;
                        }
                        else
                        {
                            if (dateTimePicker1.Value < Till_Date.Value)
                            {
                                textBox2.Text = "This Employee Separated.";
                            }
                        }

                        if (From_Date.Value <= Till_Date.Value)
                        {

                            //=================Attendance Status Search=======================
                            {
                                try
                                {
                                    string sql = "Select * from emp_Attendance where EMP_NO='" + textBox10.Text + "' and (Work_date between '" + From_Date.Text + "' and '" + Till_Date.Text + "') and att_status in('Present','Late')";
                                    con = Bip.openConnection();
                                    cmd = new SqlCommand(sql, con);
                                    SqlDataReader reader = cmd.ExecuteReader();
                                    if (reader.HasRows)
                                    {
                                        while (reader.Read())
                                        {
                                            textBox2.Text = reader[6].ToString();
                                            MessageBox.Show("This Employee Present.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                    }
                                    else
                                    {
                                    }
                                    con.Close();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                }
                            }
                            ////=================Open Leave Application Search=======================
                            if (textBox2.Text != "Present" || textBox2.Text != "Late")
                            {
                                try
                                {
                                    string sql = "Select * from Leave_Application where ID_no='" + textBox_ID_no.Text + "' and ('" + From_Date.Text + "' between From_Date and Till_Date)";// and Status=1 ";
                                    con = Bip.openConnection();
                                    cmd = new SqlCommand(sql, con);
                                    SqlDataReader reader = cmd.ExecuteReader();
                                    if (reader.HasRows)
                                    {
                                        while (reader.Read())
                                        {
                                            textBox2.Text = "Already Application exist. Please wait for confirmation.";
                                        }
                                    }
                                    else
                                    {
                                    }
                                    con.Close();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                }
                            }
                            //=================Leave Status Search=======================
                            if (textBox2.Text != "Present" || textBox2.Text != "Late" || textBox2.Text != "Already Application exist. Please wait for confirmation.")
                            {
                                try
                                {
                                    string sql = "Select * from Leave_Application_Confirm where [Status]=2 and ID_no='" + textBox_ID_no.Text + "' and (Apply_Date between '" + From_Date.Text + "' and '" + Till_Date.Text + "')";
                                    con = Bip.openConnection();
                                    cmd = new SqlCommand(sql, con);
                                    SqlDataReader reader = cmd.ExecuteReader();
                                    if (reader.HasRows)
                                    {
                                        while (reader.Read())
                                        {
                                            textBox2.Text = "Al-Ready Leave Application Exist This Date.";
                                        }
                                    }
                                    else
                                    {
                                    }
                                    con.Close();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                }
                            }
                            //==========Leave Application Entry================
                            if (textBox2.Text == "Present")
                            {
                                MessageBox.Show("Application Entry Deny '" + textBox2.Text + "'", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (textBox2.Text == "Late")
                            {
                                MessageBox.Show("Application Entry Deny  '" + textBox2.Text + "'", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (textBox2.Text == "Already Application exist. Please wait for confirmation.")
                            {
                                MessageBox.Show("Application Entry Deny '" + textBox2.Text + "'", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (textBox2.Text == "Al-Ready Leave Application Exist This Date.")
                            {
                                MessageBox.Show("Application Entry Deny '" + textBox2.Text + "'", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else if (textBox2.Text == "This Employee Separated.")
                            {
                                MessageBox.Show("Application Entry Deny '" + textBox2.Text + "'", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            else
                            {
                                try
                                {
                                    con = Bip.openConnection();
                                    String sql = "Select * from HR_PAYROLL_DB";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.CommandText = "Pro_Leave_Appliction";
                                    cmd.Parameters.AddWithValue("@Application_Code", textBox8.Text.ToString());
                                    cmd.Parameters.AddWithValue("@ID_no", textBox_ID_no.Text.ToString());
                                    cmd.Parameters.AddWithValue("@Name", textBox_Name.Text.ToString());
                                    cmd.Parameters.AddWithValue("@Designation", textBox_Designation.Text.ToString());
                                    cmd.Parameters.AddWithValue("@Leave_Type", comboBox_Leave_List.Text.ToString());
                                    cmd.Parameters.AddWithValue("@From_Date", From_Date.Text.ToString());
                                    cmd.Parameters.AddWithValue("@Till_Date", Till_Date.Text.ToString());
                                    cmd.Parameters.AddWithValue("@Purpose", textBox_Purpose.Text.ToString());
                                    cmd.Parameters.AddWithValue("@Phone", textBox_Phone_no.Text.ToString());
                                    cmd.Parameters.AddWithValue("@Address", textBox_Address.Text.ToString());
                                    cmd.Parameters.AddWithValue("@Alternate_Person", textBox_Alternte.Text.ToString());
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                    MessageBox.Show("Your Leave Application Generate Successful..!", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    textBox8.Text = string.Empty;

                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.ToString());
                                }

                                if (label18.Text == "Worker" || label18.Text == "Non Management" || label18.Text == "Finishing Iron")
                                {
                                    prm = " and Employee_information_new.ID_no='" + textBox_ID_no.Text + "' and Years ='" + From_Date.Value.Year + "' and Status=1 and [From_Date]='" + From_Date.Text + "' and Till_Date='" + Till_Date.Text + "'";
                                    reportName = "Leave_Application_RPT";
                                    View_leave_Application rptview = new View_leave_Application();
                                    rptview.Show();
                                    rptview.WindowState = FormWindowState.Maximized;
                                }
                                else
                                {
                                    prm = " and Employee_information_new.ID_no='" + textBox_ID_no.Text + "' and Years ='" + From_Date.Value.Year + "' and Status=1 and [From_Date]='" + From_Date.Text + "' and Till_Date='" + Till_Date.Text + "'";
                                    reportName = "Leave_Application_RPT_English";
                                    View_leave_Application rptview = new View_leave_Application();
                                    rptview.Show();
                                    rptview.WindowState = FormWindowState.Maximized;
                                }
                            }


                            //=======================================================
                            {
                                listView1.Items.Clear();
                                try
                                {
                                    string sql = "Select * from View_Leave_Application_For_List_View where Status=1 order By ID_no Asc";
                                    con = Bip.openConnection();
                                    cmd = new SqlCommand(sql, con);
                                    SqlDataReader reader = cmd.ExecuteReader();
                                    while (reader.Read())
                                        if (reader.HasRows)
                                        {
                                            {
                                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                                item.SubItems.Add(reader[1].ToString());
                                                item.SubItems.Add(reader[4].ToString());
                                                item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                                item.SubItems.Add(DateTime.Parse(reader[6].ToString()).ToString("dd-MMM-yyyy"));
                                                item.SubItems.Add(reader[12].ToString());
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
                        else
                        {
                            MessageBox.Show("Date Range Worng", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Your '" + comboBox_Leave_List.Text + "' Leave Balance Zero.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Please Select Leave Type", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("This Month Lock", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Leave_Application_Load(object sender, EventArgs e)
        {          
            con.Close();
            {
                con = Bip.openConnection();
                string Cmd = "SELECT * FROM Leave_Status";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox2.DisplayMember = "Status_name";
                comboBox2.ValueMember = "Status_ID";
                comboBox2.DataSource = ds.Tables[0];
                comboBox2.Enabled = true;
                con.Close();
            }
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Leave_Application_For_List_View where Status='" + comboBox2.SelectedValue + "' order By ID_no Asc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[6].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[12].ToString());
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

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label16.Text = "1";
            if (label16.Text == "1")
            {
                { //command textbox data load from List view Start
                    if (listView1.SelectedItems.Count > 0)
                    {
                        ListViewItem item = listView1.SelectedItems[0];
                        textBox8.Text = item.SubItems[0].Text;
                    }
                    else
                    {
                        textBox8.Text = string.Empty;
                    }
                }//command textbox data load from List view Start            
                try
                {
                    string sql = "Select * from View_Leave_Application_For_List_View where Apply_No='" + textBox8.Text + "'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox_ID_no.Text = reader[1].ToString();
                            textBox_Name.Text = reader[2].ToString();
                            textBox_Designation.Text = reader[3].ToString();
                            label17.Text = reader[4].ToString();
                            From_Date.Text = reader[5].ToString();
                            Till_Date.Text = reader[6].ToString();
                            textBox_Purpose.Text = reader[7].ToString();
                            textBox_Phone_no.Text = reader[8].ToString();
                            textBox_Address.Text = reader[9].ToString();
                            textBox_Alternte.Text = reader[10].ToString();
                        }
                    }
                    else
                    {
                        //MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        textBox_ID_no.Text = string.Empty;
                        textBox_Name.Text = string.Empty;
                        textBox_Designation.Text = string.Empty;
                        label17.Text = string.Empty;
                        From_Date.Text = string.Empty;
                        Till_Date.Text = string.Empty;
                        textBox_Purpose.Text = string.Empty;
                        textBox_Phone_no.Text = string.Empty;
                        textBox_Address.Text = string.Empty;
                        textBox_Alternte.Text = string.Empty;
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                {
                    con = Bip.openConnection();
                    string Cmd = "SELECT * FROM Leave_Name_List where Leave_Name='" + label17.Text + "'";
                    SqlCommand cmd = new SqlCommand(Cmd, con);
                    SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    comboBox_Leave_List.DisplayMember = "Leave_Name";
                    comboBox_Leave_List.ValueMember = "Leave_code";
                    comboBox_Leave_List.DataSource = ds.Tables[0];
                    comboBox_Leave_List.Enabled = true;
                    con.Close();
                }
                {
                    try
                    {
                        string sql = "Select * from Employee_View_new where ID_no='" + textBox_ID_no.Text + "'";
                        con = Bip.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox10.Text = reader[0].ToString();
                                label18.Text = reader[14].ToString();
                            }
                        }
                        else
                        {
                            textBox10.Text = string.Empty;
                            label18.Text = string.Empty;
                        }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                {
                    try
                    {
                        string sql = "Select * from Emp_Wise_Dtls where Emp_no='" + textBox10.Text + "' and Years = '" + From_Date.Value.Year + "' and Leave_code='" + comboBox_Leave_List.SelectedValue + "'";
                        con = Bip.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                textBox1.Text = reader[4].ToString();
                            }
                        }
                        else
                        {
                            textBox1.Text = "0";
                        }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            if (label18.Text == "Worker" || label18.Text == "Non Management" || label18.Text == "Finishing Iron")
            {
                textBox_Purpose.Font = new Font("SutonnyMJ", 12.0f);
                textBox_Address.Font = new Font("SutonnyMJ", 12.0f);
            }
            else
            {
                textBox_Purpose.Font = new Font("Times New Roman", 12.0f);
                textBox_Address.Font = new Font("Times New Roman", 12.0f);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (label18.Text == "Worker" || label18.Text == "Non Management" || label18.Text == "Finishing Iron")
            {
                prm = " and Employee_information_new.ID_no='" + textBox_ID_no.Text + "' and Years ='" + From_Date.Value.Year + "' and Status=1 and [From_Date]='" + From_Date.Text + "' and Till_Date='" + Till_Date.Text + "'";
                reportName = "Leave_Application_RPT";
                View_leave_Application rptview = new View_leave_Application();
                rptview.Show();
                rptview.WindowState = FormWindowState.Maximized;
            }
            else
            {
                prm = " and Employee_information_new.ID_no='" + textBox_ID_no.Text + "' and Years ='" + From_Date.Value.Year + "' and Status=1 and [From_Date]='" + From_Date.Text + "' and Till_Date='" + Till_Date.Text + "'";
                reportName = "Leave_Application_RPT_English";
                View_leave_Application rptview = new View_leave_Application();
                rptview.Show();
                rptview.WindowState = FormWindowState.Maximized;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con = Bip.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Leave_Appliction_Confirm";
                    cmd.Parameters.AddWithValue("@Application_Code", textBox8.Text.ToString());
                    cmd.Parameters.AddWithValue("@ID_no", textBox_ID_no.Text.ToString());
                    cmd.Parameters.AddWithValue("@Leave_Type", comboBox_Leave_List.Text.ToString());
                    cmd.Parameters.AddWithValue("@From_Date", From_Date.Text.ToString());
                    cmd.Parameters.AddWithValue("@Till_Date", Till_Date.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Save Sucessfull...................?", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            //=======================================================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from Leave_Application where Status='Open' order By From_Date Asc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[6].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[12].ToString());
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

        private void button5_Click(object sender, EventArgs e)
        {
            if(textBox9.Text!="")
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Leave_Application_For_List_View where Status='" + comboBox2.SelectedValue + "' and ID_no='" + textBox9.Text + "' order By From_Date Desc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[6].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[12].ToString());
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
            else
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Leave_Application_For_List_View where Status='" + comboBox2.SelectedValue + "' order By From_Date Asc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[6].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[12].ToString());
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

        private void Delete_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    string sql = "Select * from View_Leave_Application_For_List_View where Apply_No='" + textBox8.Text + "'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            label14.Text = reader[11].ToString();
                        }
                    }
                    else
                    {
                        label14.Text = "";
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            if (label14.Text == "1")
            {
                if (MessageBox.Show("Are you sure, You want delete leave application ? If Delete Click Yes, else click No", "Techdefenders", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        con = Bip.openConnection();
                        String sql = "Select * from HR_PAYROLL_DB";
                        cmd = new SqlCommand(sql, con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Pro_Leave_Appliction_Delete";
                        cmd.Parameters.AddWithValue("@Application_Code", textBox8.Text.ToString());
                        cmd.Parameters.AddWithValue("@ID_no", textBox_ID_no.Text.ToString());
                        cmd.Parameters.AddWithValue("@Leave_Type", comboBox_Leave_List.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Date", From_Date.Text.ToString());
                        cmd.Parameters.AddWithValue("@Till_Date", Till_Date.Text.ToString());
                        cmd.ExecuteNonQuery();
                        con.Close();
                        MessageBox.Show("Delete Sucessfull...................?", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        textBox8.Text = string.Empty;

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
            //========================================================================================================================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Leave_Application_For_List_View where Status=1 order By From_Date Asc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[6].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[12].ToString());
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

        private void textBox_ID_no_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox_Address.Text = string.Empty;
                textBox_Purpose.Text = string.Empty;
                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                label20.Text = "0";

                try
                {
                    string sql = "Select * from Employee_View_new where ID_no='" + textBox_ID_no.Text + "'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox10.Text = reader[0].ToString();
                            textBox_ID_no.Text = reader[1].ToString();
                            textBox_Name.Text = reader[2].ToString();
                            textBox_Designation.Text = reader[13].ToString();
                            textBox3.Text = reader[6].ToString();
                            dateTimePicker1.Text = reader[7].ToString();
                            label18.Text = reader[14].ToString();
                        }
                    }
                    else
                    {
                        MessageBox.Show("This NoFound.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Question);
                        textBox_ID_no.Text = string.Empty;
                        textBox_Name.Text = string.Empty;
                        textBox_Designation.Text = string.Empty;
                        textBox10.Text = string.Empty;
                        textBox3.Text = string.Empty;
                        dateTimePicker1.Text = string.Empty;
                        label18.Text = string.Empty;

                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                if (label18.Text == "Worker" || label18.Text == "Non Management" || label18.Text == "Finishing Iron")
                {
                    textBox_Purpose.Font = new Font("SutonnyMJ", 12.0f);
                    textBox_Address.Font = new Font("SutonnyMJ", 12.0f);
                }
                else
                {
                    textBox_Purpose.Font = new Font("Times New Roman", 12.0f);
                    textBox_Address.Font = new Font("Times New Roman", 12.0f); 
                }

            }
        }

        private void comboBox_Leave_List_SelectedIndexChanged(object sender, EventArgs e)
        {            
            if (textBox_ID_no.Text != "")
            {
                try
                {
                    string sql = "Select * from Emp_Wise_Dtls where Emp_no='" + textBox10.Text + "' and Years = '" + From_Date.Value.Year + "' and Leave_code='" + comboBox_Leave_List.SelectedValue + "'";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox1.Text = reader[4].ToString();
                        }
                    }
                    else
                    {
                        textBox1.Text = "0";
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please Check Your ID No","Tech HRM",MessageBoxButtons.OK,MessageBoxIcon.Question);
            }

            if (label18.Text == "Worker" || label18.Text == "Non Management" || label18.Text == "Finishing Iron")
            {
                if (label16.Text == "2")
                {
                    if (comboBox_Leave_List.Text == "Casual Leave")
                    {
                        textBox_Purpose.Text = "cvwievwiK mgm¨vi Kvi‡b|";
                    }
                    else if (comboBox_Leave_List.Text == "Sick Leave")
                    {
                        textBox_Purpose.Text = "kvwiwiK Amy¯’Zvi Kvi‡b|";
                    }
                    else if (comboBox_Leave_List.Text == "Maternity Leave")
                    {
                        textBox_Purpose.Text = "gvZ…Z¡ Kvjxb QzwU |";
                    }
                    else
                    {
                        textBox_Purpose.Text = "";
                    }
                }
            }
            else
            {
                if (label16.Text == "2")
                {
                    if (comboBox_Leave_List.Text == "Casual Leave")
                    {
                        textBox_Purpose.Text = "Due to Family Problem.";
                    }
                    else if (comboBox_Leave_List.Text == "Sick Leave")
                    {
                        textBox_Purpose.Text = "Due to physical illness.";
                    }
                    else if (comboBox_Leave_List.Text == "Maternity Leave")
                    {
                        textBox_Purpose.Text = "Due to Maternity Problem";
                    }
                    else
                    {
                        textBox_Purpose.Text = "";
                    }
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            textBox2.Text = string.Empty;
            //=================Attendance Status Search=======================
            label16.Text = "2";
            {
                try
                {
                    string sql = "Select * from emp_Attendance where EMP_NO='" + textBox10.Text + "' and (Work_date between '" + From_Date.Text + "' and '" + Till_Date.Text + "') and att_status in('Present','Late')";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox2.Text = reader[6].ToString();
                            MessageBox.Show("This Employee Present.", "Tech Defenders BD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            //=================Leave Status Search=======================
            if (textBox2.Text != "Present" || textBox2.Text != "Late" || textBox2.Text != "Already Application exist. Please wait for confirmation.")
            {
                try
                {
                    string sql = "Select * from Leave_Application_Confirm where [Status]=2 and ID_no='" + textBox_ID_no.Text + "' and (Apply_Date between '" + From_Date.Text + "' and '" + Till_Date.Text + "')";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            textBox2.Text = "Al-Ready Leave Application Exist This Date.";
                        }
                    }
                    else
                    {
                    }
                    con.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            //==========Leave Application Entry================
            if (textBox2.Text == "Present")
            {
                MessageBox.Show("Application Entry Deny '" + textBox2.Text + "'", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (textBox2.Text == "Late")
            {
                MessageBox.Show("Application Entry Deny  '" + textBox2.Text + "'", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (textBox2.Text == "Al-Ready Leave Application Exist This Date.")
            {
                MessageBox.Show("Application Entry Deny '" + textBox2.Text + "'", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                try
                {
                    con = Bip.openConnection();
                    String sql = "Select * from HR_PAYROLL_DB";
                    cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "Pro_Leave_Appliction_Update";
                    cmd.Parameters.AddWithValue("@Application_Code", textBox8.Text.ToString());
                    cmd.Parameters.AddWithValue("@ID_no", textBox_ID_no.Text.ToString());
                    cmd.Parameters.AddWithValue("@Name", textBox_Name.Text.ToString());
                    cmd.Parameters.AddWithValue("@Designation", textBox_Designation.Text.ToString());
                    cmd.Parameters.AddWithValue("@Leave_Type", comboBox_Leave_List.Text.ToString());
                    cmd.Parameters.AddWithValue("@From_Date", From_Date.Text.ToString());
                    cmd.Parameters.AddWithValue("@Till_Date", Till_Date.Text.ToString());
                    cmd.Parameters.AddWithValue("@Purpose", textBox_Purpose.Text.ToString());
                    cmd.Parameters.AddWithValue("@Phone", textBox_Phone_no.Text.ToString());
                    cmd.Parameters.AddWithValue("@Address", textBox_Address.Text.ToString());
                    cmd.Parameters.AddWithValue("@Alternate_Person", textBox_Alternte.Text.ToString());
                    cmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Your Leave Application Generate Successful..!", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBox8.Text = string.Empty;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                if (label18.Text == "Worker" || label18.Text == "Non Management" || label18.Text == "Finishing Iron")
                {
                    prm = " and Employee_information_new.ID_no='" + textBox_ID_no.Text + "' and Years ='" + From_Date.Value.Year + "' and Status=1 and [From_Date]='" + From_Date.Text + "' and Till_Date='" + Till_Date.Text + "'";
                    reportName = "Leave_Application_RPT";
                    View_leave_Application rptview = new View_leave_Application();
                    rptview.Show();
                    rptview.WindowState = FormWindowState.Maximized;
                }
                else
                {
                    prm = " and Employee_information_new.ID_no='" + textBox_ID_no.Text + "' and Years ='" + From_Date.Value.Year + "' and Status=1 and [From_Date]='" + From_Date.Text + "' and Till_Date='" + Till_Date.Text + "'";
                    reportName = "Leave_Application_RPT_English";
                    View_leave_Application rptview = new View_leave_Application();
                    rptview.Show();
                    rptview.WindowState = FormWindowState.Maximized;
                }
            }


            //=======================================================
            {
                listView1.Items.Clear();
                try
                {
                    string sql = "Select * from View_Leave_Application_For_List_View where Status=1 order By ID_no Asc";
                    con = Bip.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                ListViewItem item = new ListViewItem(reader[0].ToString());
                                item.SubItems.Add(reader[1].ToString());
                                item.SubItems.Add(reader[4].ToString());
                                item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(DateTime.Parse(reader[6].ToString()).ToString("dd-MMM-yyyy"));
                                item.SubItems.Add(reader[12].ToString());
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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                textBox_Address.ReadOnly = true;
                if (textBox_ID_no.Text != "")
                {
                    if (label18.Text == "Worker" || label18.Text == "Non Management" || label18.Text == "Finishing Iron")
                    {
                        try
                        {
                            string sql = "SELECT B_Village,B_Post,B_Thana,B_District FROM Employee_Personal_Information_new where ID_No='" + textBox_ID_no.Text + "'";
                            con = Bip.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_Address.Text = " MÖvg t" + reader[0].ToString() + ",WvKNi t " + reader[1].ToString() + ",_vbv t " + reader[2].ToString() + ",‡Rjv t " + reader[3].ToString();
                                }
                            }
                            else
                            {
                            }
                            con.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    else
                    {
                        try
                        {
                            string sql = "SELECT Village,Post,Thana,District FROM Employee_Personal_Information_new where ID_No='" + textBox_ID_no.Text + "'";
                            con = Bip.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_Address.Text = "Village: " + reader[0].ToString() + ", Post Office: " + reader[1].ToString() + " Police Station: " + reader[2].ToString() + ", District: " + reader[3].ToString();
                                }
                            }
                            else
                            {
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

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                checkBox1.Checked = false;
                checkBox3.Checked = false;
                textBox_Address.ReadOnly = true;
                if (textBox_ID_no.Text != "")
                {
                    if (label18.Text == "Worker" || label18.Text == "Non Management" || label18.Text == "Finishing Iron")
                    {
                        try
                        {
                            string sql = "SELECT B_P_Village,B_P_Post,B_P_Thana,B_P_District FROM Employee_Personal_Information_new where ID_No='" + textBox_ID_no.Text + "'";
                            con = Bip.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_Address.Text = " MÖvg t" + reader[0].ToString() + ",WvKNi t " + reader[1].ToString() + ",_vbv t " + reader[2].ToString() + ",‡Rjv t " + reader[3].ToString();
                                }
                            }
                            else
                            {
                            }
                            con.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    else
                    {
                        try
                        {
                            string sql = "SELECT P_Village,P_Post,P_Thana,P_District FROM Employee_Personal_Information_new where ID_No='" + textBox_ID_no.Text + "'";
                            con = Bip.openConnection();
                            cmd = new SqlCommand(sql, con);
                            SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    textBox_Address.Text = "Village: " + reader[0].ToString() + ", Post Office: " + reader[1].ToString() + ", Polic Station: " + reader[2].ToString() + ", District: " + reader[3].ToString();
                                }
                            }
                            else
                            {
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

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked == true)
            {
                checkBox1.Checked = false;
                checkBox2.Checked = false;
                textBox_Address.ReadOnly = false;
                textBox_Address.Text = string.Empty;
            }
        }

        private void textBox9_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (textBox9.Text != "")
                {
                    listView1.Items.Clear();
                    try
                    {
                        string sql = "Select * from View_Leave_Application_For_List_View where Status='" + comboBox2.SelectedValue + "' and ID_no='" + textBox9.Text + "' order By From_Date Desc";
                        con = Bip.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                            if (reader.HasRows)
                            {
                                {
                                    ListViewItem item = new ListViewItem(reader[0].ToString());
                                    item.SubItems.Add(reader[1].ToString());
                                    item.SubItems.Add(reader[4].ToString());
                                    item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                    item.SubItems.Add(DateTime.Parse(reader[6].ToString()).ToString("dd-MMM-yyyy"));
                                    item.SubItems.Add(reader[12].ToString());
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
                else
                {
                    listView1.Items.Clear();
                    try
                    {
                        string sql = "Select * from View_Leave_Application_For_List_View where Status='" + comboBox2.SelectedValue + "' order By From_Date Asc";
                        con = Bip.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                            if (reader.HasRows)
                            {
                                {
                                    ListViewItem item = new ListViewItem(reader[0].ToString());
                                    item.SubItems.Add(reader[1].ToString());
                                    item.SubItems.Add(reader[4].ToString());
                                    item.SubItems.Add(DateTime.Parse(reader[5].ToString()).ToString("dd-MMM-yyyy"));
                                    item.SubItems.Add(DateTime.Parse(reader[6].ToString()).ToString("dd-MMM-yyyy"));
                                    item.SubItems.Add(reader[12].ToString());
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
        }

        private void textBox_ID_no_TextChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (label18.Text == "Worker" || label18.Text == "Non Management" || label18.Text == "Finishing Iron")
            {
                prm = " and Employee_information_new.ID_no='" + textBox_ID_no.Text + "' and Years ='" + From_Date.Value.Year + "' and Status=2 and [From_Date]='" + From_Date.Text + "' and Till_Date='" + Till_Date.Text + "'";
                reportName = "Leave_Application_RPT";
                View_leave_Application rptview = new View_leave_Application();
                rptview.Show();
                rptview.WindowState = FormWindowState.Maximized;
            }
            else
            {
                prm = " and Employee_information_new.ID_no='" + textBox_ID_no.Text + "' and Years ='" + From_Date.Value.Year + "' and Status=2 and [From_Date]='" + From_Date.Text + "' and Till_Date='" + Till_Date.Text + "'";
                reportName = "Leave_Application_RPT_English";
                View_leave_Application rptview = new View_leave_Application();
                rptview.Show();
                rptview.WindowState = FormWindowState.Maximized;
            }
        }



    }
}
