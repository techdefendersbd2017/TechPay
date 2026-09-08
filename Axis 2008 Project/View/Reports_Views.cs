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

namespace TechDefenderSbd_HRM
{
    public partial class Reports_Views : Form
    {
        Connection_HR gl = new Connection_HR();

        public Reports_Views()
        {
            InitializeComponent();
        }

        private void Reports_Views_Load(object sender, EventArgs e)
        {            
            string repotName = Employee_System.reportName;
            DateTime repotDate = Employee_System.reportDate;
            string prm = Employee_System.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT;            
        }
    }
}
