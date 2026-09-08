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
using TechDefenderSbd_HRM.Salary;

namespace TechDefenderSbd_HRM.View
{
    public partial class Increment_View_By_IE : Form
    {
        Connection_HR gl = new Connection_HR();

        public Increment_View_By_IE()
        {
            InitializeComponent();
        }

        private void Increment_View_By_IE_Load(object sender, EventArgs e)
        {
            string repotName = Increment_Entry_new.reportName;
            DateTime repotDate = Increment_Entry_new.reportDate;
            string prm = Increment_Entry_new.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT;
        }
    }
}
