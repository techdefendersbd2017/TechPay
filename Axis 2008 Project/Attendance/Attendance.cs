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
using System.Net;
using System.Net.Sockets;


namespace TechDefenderSbd_HRM.Attendance
{
   
    public partial class AttendanceS : Form
    {
        SqlConnection con = new SqlConnection();
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public AttendanceS(string user)
        {
            InitializeComponent();
            label11.Text = user;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            //if (textBox1.Text != "")
            {
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Att_Status_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Att_Status";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Att_Status_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Att_Status_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                {
                    try
                    {
                        string sql = "Select * from Selected_Att_Status ";
                        if (con.State != ConnectionState.Open)
                            con = conn.openConnection();
                        cmd = new SqlCommand(sql, con);
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                            if (reader.HasRows)
                            {
                                {
                                    label3.Text = reader[0].ToString();
                                }
                            }
                            else
                            {
                                label3.Text = string.Empty;
                                MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            }
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }

                if (label3.Text == "0")
                {
                    if (textBox1.Text != "")
                    {
                        if (checkBox4.Checked == true)
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,General_OT as OT_Hours ,General_Min as OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con); 
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,General_OT as OT_Hours ,General_Min as OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker3.Text + "' order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                    }
                    else
                    {
                        if (checkBox4.Checked == true)
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date = '" + dateTimePicker3.Text + "' order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                    }

                }
                else if (label3.Text == "7")            // All Single Punch Start
                {
                    if (textBox1.Text != "")
                    {
                        if (checkBox4.Checked == true)
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and Att_Type_Code in(8,9) order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker3.Text + "' and  Att_Type_Code in(8,9) order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                    }
                    else
                    {
                        if (checkBox4.Checked == true)
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and  Att_Type_Code in(8,9) order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date = '" + dateTimePicker3.Text + "' and  Att_Type_Code in(8,9) order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                    }

                }// All Single Punch End
                else if (label3.Text == "8")  // In Single Punch Start
                {
                    if (textBox1.Text != "")
                    {
                        if (checkBox4.Checked == true)
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and Att_Type_Code=8 order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker3.Text + "' and Att_Type_Code=8  order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                    }
                    else
                    {
                        if (checkBox4.Checked == true)
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and Att_Type_Code=8  order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date = '" + dateTimePicker3.Text + "' and Att_Type_Code=8  order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                    }

                }    // In Single Punch End
                else if (label3.Text == "9")  // In Single Punch Start
                {
                    if (textBox1.Text != "")
                    {
                        if (checkBox4.Checked == true)
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and Att_Type_Code=9 order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker3.Text + "' and Att_Type_Code=9  order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                    }
                    else
                    {
                        if (checkBox4.Checked == true)
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and Att_Type_Code=9  order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date = '" + dateTimePicker3.Text + "' and Att_Type_Code=9  order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                    }

                }    // In Single Punch End
                else
                {
                    if (textBox1.Text != "")
                    {
                        if (checkBox4.Checked == true)
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance_New where ID_no in(" + textBox1.Text + ") and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance_New where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker3.Text + "' order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                    }
                    else
                    {
                        if (checkBox4.Checked == true)
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance_New where Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            DataTable dt = null;
                            dt = new DataTable();
                            con = conn.openConnection();
                            string query = "SELECT ID_no,Name,Designation,Work_date,cast(in_time as Time) as in_time,cast(out_time as time) as Out_Time,Late_min,OT_Hours ,OT_Minits ,att_status FROM View_Manual_Attendance_New where Work_date = '" + dateTimePicker3.Text + "' order By Work_date asc";
                            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                            adpt.Fill(dt);
                            con.Close();
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
                
                

            } 

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }

            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = false;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //=====================Lock System========================================
            {
                try
                {
                    string sql = "SELECT * FROM Lock_Months where datepart(Month,Lock_Month) ='" + dateTimePicker3.Value.Month + "' and datepart(Year,Lock_Month) ='" + dateTimePicker3.Value.Year+ "'";
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                label8.Text = reader[5].ToString();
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
            //=====================================Adjust Table
            //{
            //    try
            //    {
            //        string sql = "SELECT * FROM Adjustable_Employee_List where datepart(Month,Lock_Month) ='" + dateTimePicker3.Value.Month + "' and datepart(Year,Lock_Month) ='" + dateTimePicker3.Value.Year + "'";
            //        if (con.State != ConnectionState.Open)
            //            con = conn.openConnection();
            //        cmd = new SqlCommand(sql, con);
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        while (reader.Read())
            //            if (reader.HasRows)
            //            {
            //                {
            //                    label8.Text = reader[5].ToString();
            //                }
            //            }
            //            else
            //            {
            //                //MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
            //            }
            //        con.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.ToString());
            //    }
            //}
            //=====================Lock System End========================================
            if (label8.Text != "Lock")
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
                            cmd.CommandText = "Pro_Manual_attendance_New";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);

                            cmd.Parameters.Add("@From_Date", SqlDbType.DateTime);
                            cmd.Parameters["@From_Date"].Value = row.Cells[4].Value;


                            cmd.Parameters.Add("@Punch_Time", SqlDbType.DateTime);
                            cmd.Parameters["@Punch_Time"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@Punch_Time2", SqlDbType.DateTime);
                            cmd.Parameters["@Punch_Time2"].Value = dateTimePicker2.Text;

                            cmd.Parameters.Add("@in", SqlDbType.Bit);
                            cmd.Parameters["@in"].Value = checkBox1.Checked;

                            cmd.Parameters.Add("@out", SqlDbType.Bit);
                            cmd.Parameters["@out"].Value = checkBox2.Checked;

                            cmd.Parameters.Add("@full_night", SqlDbType.Bit);
                            cmd.Parameters["@full_night"].Value = checkBox3.Checked;


                            cmd.Parameters.Add("@user_ID", SqlDbType.BigInt);
                            cmd.Parameters["@user_ID"].Value = label11.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex > 0)
                    {
                        MessageBox.Show("Save Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Save Fail", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("This Month Lock", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //=====================Lock System========================================
            {
                try
                {
                    string sql = "SELECT * FROM Lock_Months where datepart(Month,Lock_Month) ='" + dateTimePicker3.Value.Month + "' and datepart(Year,Lock_Month) ='" + dateTimePicker3.Value.Year + "'";
                    if (con.State != ConnectionState.Open)
                        con = conn.openConnection();
                    cmd = new SqlCommand(sql, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        if (reader.HasRows)
                        {
                            {
                                label8.Text = reader[5].ToString();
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
            //=====================Lock System End========================================
            if (label8.Text != "Lock")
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
                            cmd.CommandText = "Pro_Manual_attendance_Delete";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@ID_No", SqlDbType.BigInt);
                            cmd.Parameters["@ID_No"].Value = Convert.ToInt32(row.Cells[1].Value);
                            
                            cmd.Parameters.Add("@From_Date", SqlDbType.DateTime);
                            cmd.Parameters["@From_Date"].Value = row.Cells[4].Value;

                            cmd.Parameters.Add("@Punch_Time", SqlDbType.DateTime);
                            cmd.Parameters["@Punch_Time"].Value = dateTimePicker1.Text;

                            cmd.Parameters.Add("@Punch_Time2", SqlDbType.DateTime);
                            cmd.Parameters["@Punch_Time2"].Value = dateTimePicker2.Text;

                            cmd.Parameters.Add("@in", SqlDbType.Bit);
                            cmd.Parameters["@in"].Value = checkBox1.Checked;

                            cmd.Parameters.Add("@out", SqlDbType.Bit);
                            cmd.Parameters["@out"].Value = checkBox2.Checked;

                            cmd.Parameters.Add("@full_night", SqlDbType.Bit);
                            cmd.Parameters["@full_night"].Value = checkBox3.Checked;

                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt);
                            cmd.Parameters["@User_ID"].Value = label11.Text;
                            exex += cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                    if (exex < 0)
                    {
                        MessageBox.Show("Save Sucessfull", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Save Fail", "Defendersbd", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Emp_ID,Card_no,Name,Designation_Name FROM Attendance_View where inp=0 and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Emp_ID,Card_no,Name,Designation_Name FROM Attendance_View where outp=0 and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //{
            //    DataTable dt = null;
            //    dt = new DataTable();
            //    con = conn.openConnection();
            //    string query = "SELECT ID_no,Name,Designation FROM Employee_information_new Where ID_no Like '%" + textBox1.Text + "%'";
            //    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //    adpt.Fill(dt);
            //    con.Close();
            //    dataGridView1.DataSource = dt;
            //}
        }

        private void comboBox_Department_Click(object sender, EventArgs e)
        {
            if (dataGridView3.Visible == false)
            {
                dataGridView3.Visible = true;
            }
            else
            {
                dataGridView3.Visible = false;
            }
        }

        private void C_Section_Click(object sender, EventArgs e)
        {
            if (dataGridView4.Visible == false)
            {
                dataGridView4.Visible = true;
            }
            else
            {
                dataGridView4.Visible = false;
            }
        }

        private void comboBox_Line_Click(object sender, EventArgs e)
        {
            if (dataGridView5.Visible == false)
            {
                dataGridView5.Visible = true;
            }
            else
            {
                dataGridView5.Visible = false;
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            if (dataGridView2.Visible == false)
            {
                dataGridView2.Visible = true;
            }
            else
            {
                dataGridView2.Visible = false;
            }
        }

        private void comboBox7_Click(object sender, EventArgs e)
        {
            
        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            if (dataGridView6.Visible == false)
            {
                dataGridView6.Visible = true;
            }
            else
            {
                dataGridView6.Visible = false;
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            comboBox_Department.Text = string.Empty;
            C_Section.Text = string.Empty;
            comboBox_Line.Text = string.Empty;
            comboBox2.Text = string.Empty;
            comboBox1.Text = string.Empty;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void AttendanceS_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
            {
                con = conn.openConnection();
                {
                    SqlCommand cmd = new SqlCommand("Pro_Select_Mac", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView8.DataSource = dt;
                }
                con.Close();
            }



            



            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Seperation_Status";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox_Resign_Status.DisplayMember = "Seperation_Name";
                comboBox_Resign_Status.ValueMember = "Seperation_Code";
                comboBox_Resign_Status.DataSource = ds.Tables[0];
                comboBox_Resign_Status.Enabled = true;
                con.Close();
            }
            //=======================TB_Catagory
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Catagory_Code,Catagory_Name FROM TB_Catagory Order By Catagory_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView2.DataSource = dt;
            }
            //=======================TB_Department
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Department_Code,Department_Name FROM TB_Department Order By Department_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView3.DataSource = dt;
            }
            //=======================TB_Section
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Section_Code,Section_Name FROM TB_Section Order By Section_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView4.DataSource = dt;
            }
            //=======================TB_Line
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Line_Code,Line_Name FROM TB_Line Order By Line_Name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView5.DataSource = dt;
            }

            //=======================TB_Designation
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Designation_Code,Desigation_name FROM TB_Designation Order By Desigation_name asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView6.DataSource = dt;
            }
            //=======================Att_status_Type
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT Att_Status_Code,att_status FROM Att_status_Type Order By Att_Status_Code asc";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView7.DataSource = dt;
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked == true)
            {
                dateTimePicker4.Visible = true;
            }
            else
            {
                dateTimePicker4.Visible = false;
            }
        }

        private void comboBox3_Click(object sender, EventArgs e)
        {
            if (dataGridView7.Visible == false)
            {
                dataGridView7.Visible = true;
            }
            else
            {
                dataGridView7.Visible = false;
            }
        }

        private void AttendanceS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.O)
            {
                if (button8.Visible == false)
                {
                    button8.Visible = true;
                }
                else
                {
                    button8.Visible = false;
                }
            }
            if (e.Alt && e.KeyCode == Keys.S)
            {
                if (button8.Visible == false)
                {
                    button8.Visible = true;
                }
                else
                {
                    button8.Visible = false;
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {

            if (textBox2.Text != "")
            {
                if (comboBox_Resign_Status.Text != "All")
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox2.Text + ") and Resign_Status='" + comboBox_Resign_Status.Text + "'";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
                else
                {
                    DataTable dt = null;
                    dt = new DataTable();
                    con = conn.openConnection();
                    string query = "SELECT ID_no,Name,Designation FROM View_Emp where ID_no in(" + textBox2.Text + ")";
                    SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                    adpt.Fill(dt);
                    con.Close();
                    dataGridView1.DataSource = dt;
                }
            }
            else
            {
                
                //==============Category============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView2.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Category_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView2.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Category";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Category_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Category_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Departmenet============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView3.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Department_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Department_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Department_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView3.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Department";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Department_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Department_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Section============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView4.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Section_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView4.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Section";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Section_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Section_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Sub-Section============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView5.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Sub_Section_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView5.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Sub_Section";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Sub_Section_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Sub_Section_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Designation============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView6.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView6.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Designation_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Designation_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============================
                {
                    try
                    {
                        foreach (DataGridViewRow row in dataGridView7.Rows)
                        {
                            {
                                con = conn.openConnection();
                                String sql = "Select * from Schooldb";
                                cmd = new SqlCommand(sql, con);
                                cmd.CommandText = "Pro_Selected_Att_Status_Delete";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                cmd.Parameters["@User_Code"].Value = label11.Text;
                                cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                cmd.Parameters["@From_Code"].Value = label19.Text;
                                cmd.ExecuteNonQuery();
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
                    try
                    {
                        foreach (DataGridViewRow row in dataGridView7.Rows)
                        {
                            string s = Convert.ToString(row.Cells[0].Value);
                            if (s == "True")
                            {
                                con = conn.openConnection();
                                String sql = "Select * from Schooldb";
                                cmd = new SqlCommand(sql, con);
                                cmd.CommandText = "Pro_Selected_Att_Status";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@Att_Status_Code", SqlDbType.BigInt);
                                cmd.Parameters["@Att_Status_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                cmd.Parameters["@User_Code"].Value = label11.Text;
                                cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                cmd.Parameters["@From_Code"].Value = label19.Text;
                                cmd.ExecuteNonQuery();
                                con.Close();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }

            if (comboBox_Resign_Status.Text == "Active")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Employee_Manual_Attendance_View", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker3.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker4.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label11.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label19.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
                //else if (comboBox_Resign_Status.Text == "New")
                //{
                //    con = conn.openConnection();
                //    {
                //        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_New", con);
                //        cmd.CommandType = CommandType.StoredProcedure;
                //        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                //        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                //        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                //        cmd.Parameters.AddWithValue("@User_Code", label11.Text.ToString());
                //        cmd.Parameters.AddWithValue("@From_Code", label19.Text.ToString());
                //        DataTable dt = new DataTable();
                //        dt.Load(cmd.ExecuteReader());
                //        dataGridView1.DataSource = dt;
                //    }
                //    con.Close();
                //}
                //else if (comboBox_Resign_Status.Text == "Seperation")
                //{
                //    con = conn.openConnection();
                //    {
                //        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_Seperation", con);
                //        cmd.CommandType = CommandType.StoredProcedure;
                //        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                //        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                //        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                //        cmd.Parameters.AddWithValue("@User_Code", label11.Text.ToString());
                //        cmd.Parameters.AddWithValue("@From_Code", label19.Text.ToString());
                //        DataTable dt = new DataTable();
                //        dt.Load(cmd.ExecuteReader());
                //        dataGridView1.DataSource = dt;
                //    }
                //    con.Close();
                //}
                //else if (comboBox_Resign_Status.Text == "All")
                //{
                //    con = conn.openConnection();
                //    {
                //        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_All", con);
                //        cmd.CommandType = CommandType.StoredProcedure;
                //        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                //        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                //        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                //        cmd.Parameters.AddWithValue("@User_Code", label11.Text.ToString());
                //        cmd.Parameters.AddWithValue("@From_Code", label19.Text.ToString());
                //        DataTable dt = new DataTable();
                //        dt.Load(cmd.ExecuteReader());
                //        dataGridView1.DataSource = dt;
                //    }
                //    con.Close();
                //}
                //else
                //{
                //    con = conn.openConnection();
                //    {
                //        SqlCommand cmd = new SqlCommand("Pro_Employee_View_N_Resign_Lefty_Others", con);
                //        cmd.CommandType = CommandType.StoredProcedure;
                //        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                //        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker1.Text.ToString());
                //        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker2.Text.ToString());
                //        cmd.Parameters.AddWithValue("@User_Code", label11.Text.ToString());
                //        cmd.Parameters.AddWithValue("@From_Code", label19.Text.ToString());
                //        DataTable dt = new DataTable();
                //        dt.Load(cmd.ExecuteReader());
                //        dataGridView1.DataSource = dt;
                //    }
                //    con.Close();
                //}


            //if (textBox1.Text != "")
            //{
            //    {
            //        {
            //            try
            //            {
            //                foreach (DataGridViewRow row in dataGridView7.Rows)
            //                {
            //                    {
            //                        con = conn.openConnection();
            //                        String sql = "Select * from Schooldb";
            //                        cmd = new SqlCommand(sql, con);
            //                        cmd.CommandText = "Pro_Selected_Att_Status_Delete";
            //                        cmd.CommandType = CommandType.StoredProcedure;
            //                        cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
            //                        cmd.Parameters["@User_Code"].Value = label11.Text;
            //                        cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
            //                        cmd.Parameters["@From_Code"].Value = label19.Text;
            //                        cmd.ExecuteNonQuery();
            //                        con.Close();
            //                    }
            //                }
            //            }
            //            catch (Exception ex)
            //            {
            //                MessageBox.Show(ex.Message);
            //            }
            //        }
            //        {
            //            try
            //            {
            //                foreach (DataGridViewRow row in dataGridView7.Rows)
            //                {
            //                    string s = Convert.ToString(row.Cells[0].Value);
            //                    if (s == "True")
            //                    {
            //                        con = conn.openConnection();
            //                        String sql = "Select * from Schooldb";
            //                        cmd = new SqlCommand(sql, con);
            //                        cmd.CommandText = "Pro_Selected_Att_Status";
            //                        cmd.CommandType = CommandType.StoredProcedure;
            //                        cmd.Parameters.Add("@Att_Status_Code", SqlDbType.BigInt);
            //                        cmd.Parameters["@Att_Status_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
            //                        cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
            //                        cmd.Parameters["@User_Code"].Value = label11.Text;
            //                        cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
            //                        cmd.Parameters["@From_Code"].Value = label19.Text;
            //                        cmd.ExecuteNonQuery();
            //                        con.Close();
            //                    }
            //                }
            //            }
            //            catch (Exception ex)
            //            {
            //                MessageBox.Show(ex.Message);
            //            }
            //        }
            //    }
            //    {
            //        try
            //        {
            //            string sql = "Select * from Selected_Att_Status ";
            //            if (con.State != ConnectionState.Open)
            //                con = conn.openConnection();
            //            cmd = new SqlCommand(sql, con);
            //            SqlDataReader reader = cmd.ExecuteReader();
            //            while (reader.Read())
            //                if (reader.HasRows)
            //                {
            //                    {
            //                        label3.Text = reader[0].ToString();
            //                    }
            //                }
            //                else
            //                {
            //                    label3.Text = string.Empty;
            //                    MessageBox.Show("This NoFound.", "BSOFT", MessageBoxButtons.OK, MessageBoxIcon.Question);
            //                }
            //            con.Close();
            //        }
            //        catch (Exception ex)
            //        {
            //            MessageBox.Show(ex.ToString());
            //        }
            //    }

            //    if (label3.Text == "0")
            //    {
            //        if (textBox1.Text != "")
            //        {
            //            if (checkBox4.Checked == true)
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //            else
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker3.Text + "' order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //        }
            //        else
            //        {
            //            if (checkBox4.Checked == true)
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //            else
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date = '" + dateTimePicker3.Text + "' order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //        }

            //    }
            //    else if (label3.Text == "7")            // All Single Punch Start
            //    {
            //        if (textBox1.Text != "")
            //        {
            //            if (checkBox4.Checked == true)
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and Att_Type_Code in(8,9) order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //            else
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker3.Text + "' and  Att_Type_Code in(8,9) order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //        }
            //        else
            //        {
            //            if (checkBox4.Checked == true)
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and  Att_Type_Code in(8,9) order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //            else
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date = '" + dateTimePicker3.Text + "' and  Att_Type_Code in(8,9) order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //        }

            //    }// All Single Punch End
            //    else if (label3.Text == "8")  // In Single Punch Start
            //    {
            //        if (textBox1.Text != "")
            //        {
            //            if (checkBox4.Checked == true)
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and Att_Type_Code=8 order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //            else
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker3.Text + "' and Att_Type_Code=8  order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //        }
            //        else
            //        {
            //            if (checkBox4.Checked == true)
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and Att_Type_Code=8  order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //            else
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date = '" + dateTimePicker3.Text + "' and Att_Type_Code=8  order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //        }

            //    }    // In Single Punch End
            //    else if (label3.Text == "9")  // In Single Punch Start
            //    {
            //        if (textBox1.Text != "")
            //        {
            //            if (checkBox4.Checked == true)
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and Att_Type_Code=9 order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //            else
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as  OT_Minits ,att_status FROM View_Manual_Attendance where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker3.Text + "' and Att_Type_Code=9  order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //        }
            //        else
            //        {
            //            if (checkBox4.Checked == true)
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' and Att_Type_Code=9  order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //            else
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as  OT_Minits ,att_status FROM View_Manual_Attendance where  Work_date = '" + dateTimePicker3.Text + "' and Att_Type_Code=9  order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //        }

            //    }    // In Single Punch End
            //    else
            //    {
            //        if (textBox1.Text != "")
            //        {
            //            if (checkBox4.Checked == true)
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance_New where ID_no in(" + textBox1.Text + ") and Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //            else
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance_New where ID_no in(" + textBox1.Text + ") and Work_date = '" + dateTimePicker3.Text + "' order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //        }
            //        else
            //        {
            //            if (checkBox4.Checked == true)
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance_New where Work_date between '" + dateTimePicker3.Text + "' and '" + dateTimePicker4.Text + "' order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //            else
            //            {
            //                DataTable dt = null;
            //                dt = new DataTable();
            //                con = conn.openConnection();
            //                string query = "SELECT ID_no,Name,Designation,Work_date,cast(org_in_time as Time) as in_time,cast(org_out_time as time) as Out_Time,Late_min,OT_Hours as OT_Hours ,OT_Minits as OT_Minits ,att_status FROM View_Manual_Attendance_New where Work_date = '" + dateTimePicker3.Text + "' order By Work_date asc";
            //                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            //                adpt.Fill(dt);
            //                con.Close();
            //                dataGridView1.DataSource = dt;
            //            }
            //        }
            //    }

            //}

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            //=========Pro_Selected_Att_Status_Delete
            {
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Att_Status_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Att_Status";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Att_Status_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Att_Status_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Category============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView2.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Category_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView2.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Category";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Category_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Category_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Departmenet============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView3.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Department_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Department_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Department_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView3.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Department";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Department_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Department_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Section============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView4.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Section_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView4.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Section";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Section_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Section_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Sub-Section============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView5.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Sub_Section_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView5.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Sub_Section";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Sub_Section_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Sub_Section_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Designation============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView6.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation_Delete";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView6.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Designation_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@Designation_Code"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                //==============Designation============
                {
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation_Delete_Lavel";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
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
                        try
                        {
                            foreach (DataGridViewRow row in dataGridView7.Rows)
                            {
                                string s = Convert.ToString(row.Cells[0].Value);
                                if (s == "True")
                                {
                                    con = conn.openConnection();
                                    String sql = "Select * from Schooldb";
                                    cmd = new SqlCommand(sql, con);
                                    cmd.CommandText = "Pro_Selected_Designation_Level";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@Designation_Lavel_ID", SqlDbType.BigInt);
                                    cmd.Parameters["@Designation_Lavel_ID"].Value = Convert.ToInt32(row.Cells[1].Value);
                                    cmd.Parameters.Add("@User_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@User_Code"].Value = label11.Text;
                                    cmd.Parameters.Add("@From_Code", SqlDbType.BigInt);
                                    cmd.Parameters["@From_Code"].Value = label19.Text;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
                if (comboBox_Resign_Status.Text == "Active")
                {
                    con = conn.openConnection();
                    {
                        SqlCommand cmd = new SqlCommand("Pro_Employee_View_For_Manual_Attandance", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Employee_Status", comboBox_Resign_Status.Text.ToString());
                        cmd.Parameters.AddWithValue("@from_Date", dateTimePicker3.Text.ToString());
                        cmd.Parameters.AddWithValue("@till_Date", dateTimePicker4.Text.ToString());
                        cmd.Parameters.AddWithValue("@User_Code", label11.Text.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", label19.Text.ToString());
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());
                        dataGridView1.DataSource = dt;
                    }
                    con.Close();
                }
            }
        }
    }
}
