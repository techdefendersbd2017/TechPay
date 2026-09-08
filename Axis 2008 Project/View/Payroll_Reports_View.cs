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
using TechDefenderSbd_HRM.Salary;

namespace TechDefenderSbd_HRM
{
    public partial class Payroll_Reports_View : Form
    {
        Connection_HR gl = new Connection_HR();

        public Payroll_Reports_View()
        {
            InitializeComponent();
        }

        private void Payroll_Reports_View_Load(object sender, EventArgs e)
        {
            string repotName = Payroll_Information.reportName;
            DateTime repotDate = Payroll_Information.reportDate;
            string prm = Payroll_Information.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT;  
        }
    }
}
