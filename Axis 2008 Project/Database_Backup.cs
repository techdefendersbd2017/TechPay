using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.Data.SqlClient;

namespace TechDefenderSbd_HRM
{
    public partial class Database_Backup : Form
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader dr;

        public Database_Backup()
        {
            InitializeComponent();
        }

        private void Database_Backup_Load(object sender, EventArgs e)
        {
            label4.Visible = false;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Backup files (*.bak)|*.bak";
                sfd.FileName = "DatabaseBackup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";
                sfd.Title = "Select Backup Location";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string connectionString = "Data Source=.;Initial Catalog=FALDB;User ID=sa;Password=bip1#;";
                    string databaseName = "FALDB";
                    string backupPath = sfd.FileName.Replace("'", "''"); // নিরাপত্তা

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "BACKUP DATABASE FALDB TO DISK = N'{backupPath}' WITH INIT, FORMAT, STATS = 10";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();
                        MessageBox.Show("✅ Database backup সফলভাবে সম্পন্ন হয়েছে!\nলোকেশন: " + backupPath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ ব্যাকআপ নিতে সমস্যা হয়েছে:\n" + ex.Message);
            }
            
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }







    }
}
