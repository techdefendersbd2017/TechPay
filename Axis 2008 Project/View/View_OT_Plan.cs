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
using TechDefenderSbd_HRM.Settings;

namespace TechDefenderSbd_HRM.View
{
    public partial class View_OT_Plan : Form
    {
        Connection_HR gl = new Connection_HR();

        public View_OT_Plan()
        {
            InitializeComponent();
        }

        private void View_OT_Plan_Load(object sender, EventArgs e)
        {
            string repotName = Overtime_Planing.reportName;
            DateTime repotDate = Overtime_Planing.reportDate;
            string prm = Overtime_Planing.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT;  
        }
    }
}
