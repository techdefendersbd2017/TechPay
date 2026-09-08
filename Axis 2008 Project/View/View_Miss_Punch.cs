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
using TechDefenderSbd_HRM.Attendance;

namespace TechDefenderSbd_HRM.View
{
    public partial class View_Miss_Punch : Form
    {
        Connection_HR gl = new Connection_HR();

        public View_Miss_Punch()
        {
            InitializeComponent();
        }

        private void View_Miss_Punch_Load(object sender, EventArgs e)
        {
            string repotName = Manual_Attendance_2.reportName;
            DateTime repotDate = Manual_Attendance_2.reportDate;
            string prm = Manual_Attendance_2.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT;
        }
    }
}
