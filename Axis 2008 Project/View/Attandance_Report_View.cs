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
using TechDefenderSbd_HRM.Repors_Views;

namespace TechDefenderSbd_HRM.View
{
    public partial class Attandance_Report_View : Form
    {
        Connection_HR gl = new Connection_HR();
        public Attandance_Report_View()
        {
            InitializeComponent();
        }

        private void Attandance_Report_View_Load(object sender, EventArgs e)
        {
            string repotName = Attendance_Information.reportName;
            DateTime repotDate = Attendance_Information.reportDate;
            string prm = Attendance_Information.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT;
        }
    }
}
