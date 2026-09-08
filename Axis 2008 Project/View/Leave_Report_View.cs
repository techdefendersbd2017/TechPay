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


namespace TechDefenderSbd_HRM.View
{
    public partial class Leave_Report_View : Form
    {
        Connection_HR gl = new Connection_HR();

        public Leave_Report_View()
        {
            InitializeComponent();
        }

        private void Leave_Report_View_Load(object sender, EventArgs e)
        {
            string repotName = Leave_Informations_R.reportName;
            DateTime repotDate = Leave_Informations_R.reportDate;
            string prm = Leave_Informations_R.prm;

            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT; 
        }
    }
}
