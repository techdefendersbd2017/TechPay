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

namespace TechDefenderSbd_HRM.Salary
{
    public partial class Increment_Send_For_Approval : Form
    {
        SqlConnection con;
        Connection_HR conn = new Connection_HR();

        public Increment_Send_For_Approval()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {            
            {
                DataTable dt = null;
                dt = new DataTable();
                con = conn.openConnection();
                string query = "Select ID_no,Name,Designation,Old_Gross,Total_Ince,New_Gross from View_Increment_Entry_By_IE where Effective_Date='" + dateTimePicker1.Text + "'";
                SqlDataAdapter adpt = new SqlDataAdapter(query, con);
                adpt.Fill(dt);
                con.Close();
                dataGridView1.DataSource = dt;
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Cells[Column1.Name].Value = true;
            }
        }

        private void Increment_Send_For_Approval_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;
        }
    }
}
