using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TechDefenderSbd_HRM.Connection;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using TechDefenderSbd_HRM.Employee;

namespace TechDefenderSbd_HRM.View
{
    public partial class Account_List_View : Form
    {
        Connection_HR gl = new Connection_HR();

        public Account_List_View()
        {
            InitializeComponent();
        }

        private void Account_List_View_Load(object sender, EventArgs e)
        {
            string repotName = Bank_Account_Entry.reportName;
            DateTime repotDate = Bank_Account_Entry.reportDate;
            string prm = Bank_Account_Entry.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT;
        }
    }
}
