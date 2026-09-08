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
using TechDefenderSbd_HRM.Leave;

namespace TechDefenderSbd_HRM
{
    public partial class View_leave_Application : Form
    {
        Connection_HR gl = new Connection_HR();

        public View_leave_Application()
        {
            InitializeComponent();
        }

        private void View_leave_Application_Load(object sender, EventArgs e)
        {
            string repotName = Leave_Application.reportName;
            DateTime repotDate = Leave_Application.reportDate;
            string prm = Leave_Application.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT;    
        }
    }
}
