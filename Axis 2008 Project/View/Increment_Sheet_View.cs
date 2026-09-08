using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TechDefenderSbd_HRM.Salary;
using TechDefenderSbd_HRM.Connection;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;

namespace TechDefenderSbd_HRM.View
{
    public partial class Increment_Sheet_View : Form
    {
        Connection_HR gl = new Connection_HR();

        public Increment_Sheet_View()
        {
            InitializeComponent();
        }

        private void Increment_Sheet_View_Load(object sender, EventArgs e)
        {
            string repotName = Increment_Entry.reportName;
            DateTime repotDate = Increment_Entry.reportDate;
            string prm = Increment_Entry.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT; 
        }
    }
}
