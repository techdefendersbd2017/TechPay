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
    public partial class Month_Wise_leave_Set : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();
        SqlCommand cmd;

        public Month_Wise_leave_Set()
        {
            InitializeComponent();
        }

        private void Month_Wise_leave_Set_Load(object sender, EventArgs e)
        {
            {
                con = conn.openConnection();
                string Cmd = "SELECT * FROM Leave_Name_List";
                SqlCommand cmd = new SqlCommand(Cmd, con);
                SqlDataAdapter da = new SqlDataAdapter(Cmd, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                cmd.ExecuteNonQuery();
                con.Close();
                comboBox1.DisplayMember = "Leave_Name";
                comboBox1.ValueMember = "Leave_code";
                comboBox1.DataSource = ds.Tables[0];
                comboBox1.Enabled = true;
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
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
                        cmd.CommandText = "Pro_LeaveAllocationMst";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Leave_code", SqlDbType.Int);
                        cmd.Parameters["@Leave_code"].Value = comboBox1.SelectedValue;
                        cmd.Parameters.Add("@Jan", SqlDbType.Float);
                        cmd.Parameters["@Jan"].Value = (row.Cells[1].Value);
                        cmd.Parameters.Add("@Feb", SqlDbType.Float);
                        cmd.Parameters["@Feb"].Value = (row.Cells[2].Value);
                        cmd.Parameters.Add("@Mar", SqlDbType.Float);
                        cmd.Parameters["@Mar"].Value = (row.Cells[3].Value);
                        cmd.Parameters.Add("@Apr", SqlDbType.Float);
                        cmd.Parameters["@Apr"].Value = (row.Cells[4].Value);
                        cmd.Parameters.Add("@May", SqlDbType.Float);
                        cmd.Parameters["@May"].Value = (row.Cells[5].Value);
                        cmd.Parameters.Add("@Jun", SqlDbType.Float);
                        cmd.Parameters["@Jun"].Value = (row.Cells[6].Value);
                        cmd.Parameters.Add("@Jul", SqlDbType.Float);
                        cmd.Parameters["@Jul"].Value = (row.Cells[7].Value);
                        cmd.Parameters.Add("@Aug", SqlDbType.Float);
                        cmd.Parameters["@Aug"].Value = (row.Cells[8].Value);
                        cmd.Parameters.Add("@Sep", SqlDbType.Float);
                        cmd.Parameters["@Sep"].Value = (row.Cells[9].Value);
                        cmd.Parameters.Add("@Oct", SqlDbType.Float);
                        cmd.Parameters["@Oct"].Value = (row.Cells[10].Value);
                        cmd.Parameters.Add("@Nov", SqlDbType.Float);
                        cmd.Parameters["@Nov"].Value = (row.Cells[11].Value);
                        cmd.Parameters.Add("@Dec", SqlDbType.Float);
                        cmd.Parameters["@Dec"].Value = (row.Cells[12].Value);
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                MessageBox.Show("Save Sucessfull", "Techdefendersbd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }
            catch (Exception ab)
            {
                con.Close();
                MessageBox.Show(ab.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt1 = DateTime.Now;
            DataTable dt = null;
            dt = new DataTable();
            con = conn.openConnection();
            string query = "SELECT Jan,Feb,Mar,Apr,May,Jun,Jul,Aug,Sep,Oct,Nov,Dec FROM LeaveAllocationMst  where Leave_code='" + comboBox1.SelectedValue + "' and LeaveYear = '"+dt1.Year+"'";
            SqlDataAdapter adpt = new SqlDataAdapter(query, con);
            adpt.Fill(dt);
            con.Close();
            dataGridView1.DataSource = dt;
        }
    }
}
