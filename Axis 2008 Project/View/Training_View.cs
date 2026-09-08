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
    public partial class Training_View : Form
    {
        Connection_HR gl = new Connection_HR();

        public Training_View()
        {
            InitializeComponent();
        }

        private void Training_View_Load(object sender, EventArgs e)
        {
            string repotName = Training_Information.reportName;
            DateTime repotDate = Training_Information.reportDate;
            string prm = Training_Information.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT; 
        }
    }
}
