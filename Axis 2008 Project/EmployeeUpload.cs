using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TechDefenderSbd_HRM.Connection;

namespace TechDefenderSbd_HRM
{
    public partial class EmployeeUpload : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public EmployeeUpload()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog File = new OpenFileDialog();
            if (File.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                textBox1.Text = File.FileName;
            }
            if (textBox1.Text == "")
            {
                MessageBox.Show("Please Upload Your File", "BSOFT", MessageBoxButtons.OK);
            }
            else
            {
                string connectionString = ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + textBox1.Text + ";Extended Properties=\"Excel 12.0 Xml;HDR=Yes;\";");
                OleDbConnection Conn = new OleDbConnection(connectionString);
                OleDbDataAdapter Myadapter = new OleDbDataAdapter("Select * From [" + textBox2.Text + "$]", Conn);
                DataTable dt = new DataTable();
                Myadapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }

            //foreach (DataGridViewRow row in dataGridView1.Rows)
            //{
            //    row.Cells[Column1.Name].Value = true;
            //}
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                con = conn.openConnection();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    // Last Empty Row Skip
                    if (row.IsNewRow)
                        continue;

                    SqlCommand cmd = new SqlCommand("Pro_Employee_Information_Uploaded", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ID_No", row.Cells["ID_No"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Name", row.Cells["Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Employee_Bangla_name", row.Cells["Employee_Bangla_name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Joining_Date", row.Cells["Joining_Date"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Probationary_Date", row.Cells["Probationary_Date"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Resign_Status", row.Cells["Resign_Status"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Resign_Date", row.Cells["Resign_Date"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Branch_Name", row.Cells["Branch_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Branch_Bangla", row.Cells["Branch_Bangla"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Department_Name", row.Cells["Department_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Department_Name_Bangla", row.Cells["Department_Name_Bangla"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Section_Name", row.Cells["Section_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Section_bangla_Name", row.Cells["Section_bangla_Name"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Desigation_name", row.Cells["Desigation_name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Designation_Bangla", row.Cells["Designation_Bangla"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Line_Name", row.Cells["Line_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Line_bangla_Name", row.Cells["Line_bangla_Name"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Catagory_Name", row.Cells["Catagory_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Floor_Name", row.Cells["Floor_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Shift_Name", row.Cells["Shift_Name"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Gross_Salary", row.Cells["Gross_Salary"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Bank_Salary", row.Cells["Bank_Salary"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Cash_Salary", row.Cells["Cash_Salary"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Tex_Holder", row.Cells["Tex_Holder"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Tex_Amount", row.Cells["Tex_Amount"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Bank_Holder", row.Cells["Bank_Holder"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Bank_Name", row.Cells["Bank_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Brunch_Name", row.Cells["Brunch_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@A_C_No", row.Cells["A_C_No"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Brackdown_policy", row.Cells["Brackdown_policy"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Others_Allow", row.Cells["Others_Allow"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@OT_Holder", row.Cells["OT_Holder"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Attendance_Bonus_Holder", row.Cells["Attendance_Bonus_Holder"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Bonus_Amount", row.Cells["Bonus_Amount"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Tiffin_Holder", row.Cells["Tiffin_Holder"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Night_Holder", row.Cells["Night_Holder"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Holiday_Holder", row.Cells["Holiday_Holder"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Fathers", row.Cells["Fathers"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Fathers_Bangla", row.Cells["Fathers_Bangla"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Mothers", row.Cells["Mothers"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Mothers_Bangla", row.Cells["Mothers_Bangla"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Husband", row.Cells["Husband"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Husband_Bangla", row.Cells["Husband_Bangla"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Wife", row.Cells["Wife"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Wife_Bangla", row.Cells["Wife_Bangla"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@NID", row.Cells["NID"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BID", row.Cells["BID"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Date_of_Birth", row.Cells["Date_of_Birth"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Gender", row.Cells["Gender"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Religion", row.Cells["Religion"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Marital_Status", row.Cells["Marital_Status"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Personal_Phone", row.Cells["Personal_Phone"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Home_Phone", row.Cells["Home_Phone"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@TIN", row.Cells["TIN"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", row.Cells["Email"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Village", row.Cells["Village"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Post", row.Cells["Post"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Thana", row.Cells["Thana"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@District", row.Cells["District"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@P_Village", row.Cells["P_Village"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@P_Post", row.Cells["P_Post"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@P_Thana", row.Cells["P_Thana"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@P_District", row.Cells["P_District"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@B_Village", row.Cells["B_Village"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@B_Post", row.Cells["B_Post"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@B_Thana", row.Cells["B_Thana"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@B_District", row.Cells["B_District"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@B_P_Village", row.Cells["B_P_Village"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@B_P_Post", row.Cells["B_P_Post"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@B_P_Thana", row.Cells["B_P_Thana"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@B_P_District", row.Cells["B_P_District"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Blood_Group", row.Cells["Blood_Group"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Division_name", row.Cells["Division_name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Division_name_Bangla", row.Cells["Division_name_Bangla"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Education", row.Cells["Education"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Number_of_Child", row.Cells["Number_of_Child"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Hight", row.Cells["Hight"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@House_Holder_name", row.Cells["House_Holder_name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@House_Hodler_Bangla", row.Cells["House_Hodler_Bangla"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@House_Holder_Phone", row.Cells["House_Holder_Phone"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Weight", row.Cells["Weight"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Hight_inchi", row.Cells["Hight_inchi"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Factory_Name", row.Cells["Factory_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Factory_Name_Bangla", row.Cells["Factory_Name_Bangla"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Nominee_Name", row.Cells["Nominee_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Relation", row.Cells["Relation"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@NomineeBID", row.Cells["NomineeBID"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NomineeBID1", row.Cells["NomineeBID1"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Nominee_Name_Bangla", row.Cells["Nominee_Name_Bangla"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Relation_Bangla", row.Cells["Relation_Bangla"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Address_Bangla", row.Cells["Address_Bangla"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Nominee_Date_of_Birth", row.Cells["Nominee_Date_of_Birth"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@N_Village_En", row.Cells["N_Village_En"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@N_Village_Ba", row.Cells["N_Village_Ba"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@N_Post_En", row.Cells["N_Post_En"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@N_Post_Ba", row.Cells["N_Post_Ba"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@N_Than_En", row.Cells["N_Than_En"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@N_Thana_Ba", row.Cells["N_Thana_Ba"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@N_District_En", row.Cells["N_District_En"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@N_District_Ba", row.Cells["N_District_Ba"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Nominee_Phone_no", row.Cells["Nominee_Phone_no"].Value ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Data Uploaded Successfully",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                con = conn.openConnection();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    // Last Empty Row Skip
                    if (row.IsNewRow)
                        continue;

                    SqlCommand cmd = new SqlCommand("Pro_Employee_Entry_Upload", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Emp_ID", row.Cells["ID_No"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Name", row.Cells["Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Bangal_Name", row.Cells["Employee_Bangla_name"].Value ?? DBNull.Value); 
                    DateTime joiningDate;
                    if (DateTime.TryParse(row.Cells["Joining_Date"].Value?.ToString(), out joiningDate))
                    {
                        cmd.Parameters.Add("@Joining_Date", SqlDbType.DateTime).Value = joiningDate;
                    }
                    else
                    {
                        cmd.Parameters.Add("@Joining_Date", SqlDbType.DateTime).Value = DBNull.Value;
                    }
                    ;

                    DateTime probationDate;

                    if (DateTime.TryParse(row.Cells["Probationary_Date"].Value?.ToString(), out probationDate))
                    {
                        cmd.Parameters.Add("@Probation_End_Time", SqlDbType.DateTime).Value = probationDate;
                    }
                    else
                    {
                        cmd.Parameters.Add("@Probation_End_Time", SqlDbType.DateTime).Value = DBNull.Value;
                    }

                    cmd.Parameters.AddWithValue("@Branch_Name", row.Cells["Branch_Name"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Department_Name", row.Cells["Department_Name"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Section_Name", row.Cells["Section_Name"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Designation_Name", row.Cells["Desigation_name"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Line_Name", row.Cells["Line_Name"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Catagory_Name", row.Cells["Catagory_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Shift_Name", row.Cells["Shift_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Floor_Name", row.Cells["Floor_Name"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Gross_Salary", row.Cells["Gross_Salary"].Value ?? DBNull.Value);
                    
                    cmd.Parameters.AddWithValue("@Tex_Holder", row.Cells["Tex_Holder"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Tex_Amount", row.Cells["Tex_Amount"].Value ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Bank_Holder", row.Cells["Bank_Holder"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Bank_Name", row.Cells["Bank_Name"].Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@A_C_No", row.Cells["A_C_No"].Value ?? DBNull.Value);


                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Data Uploaded Successfully",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "SELECT ID_No,Name,Employee_Bangla_name,Joining_Date,cast (Probationary_Date as date) as Probationary_Date ,Branch_Name,Department_Name,Section_Name,Desigation_name,Line_Name,Catagory_Name,Floor_Name,Shift_Name,Gross_Salary,Tex_Holder,Tex_Amount,Bank_Holder,Bank_Name,A_C_No FROM Employee_Information_Uploaded where Save_Confirm=0";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
        }
    }
}
