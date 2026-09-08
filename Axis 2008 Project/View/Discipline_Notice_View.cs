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

namespace TechDefenderSbd_HRM.View
{
    public partial class Discipline_Notice_View : Form
    {
        Connection_HR gl = new Connection_HR();

        public Discipline_Notice_View()
        {
            InitializeComponent();
        }

        private void Discipline_Notice_View_Load(object sender, EventArgs e)
        {
            string repotName = Discipline_Notice.reportName;
            DateTime repotDate = Discipline_Notice.reportDate;
            string prm = Discipline_Notice.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT;
        }
    }
}
