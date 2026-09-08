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

namespace TechDefenderSbd_HRM.View
{
    public partial class Annual_Leave_View : Form
    {
        Connection_HR gl = new Connection_HR();

        public Annual_Leave_View()
        {
            InitializeComponent();
        }

        private void Annual_Leave_View_Load(object sender, EventArgs e)
        {
            string repotName = Annual_Leave_Payment_Report.reportName;
            DateTime repotDate = Annual_Leave_Payment_Report.reportDate;
            string prm = Annual_Leave_Payment_Report.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT;
        }
    }
}
