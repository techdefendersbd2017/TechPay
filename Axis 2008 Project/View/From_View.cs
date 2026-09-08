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
using TechDefenderSbd_HRM.Attendance;

namespace TechDefenderSbd_HRM
{
    public partial class Form_View : Form
    {

        Connection_HR gl = new Connection_HR();
        public Form_View()
        {
            InitializeComponent();
        }

        private void From_View_Load(object sender, EventArgs e)
        {
            string repotName = Attendance_System.reportName;
            DateTime repotDate = Attendance_System.reportDate;
            string prm = Attendance_System.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT; 
        }
    }
}
