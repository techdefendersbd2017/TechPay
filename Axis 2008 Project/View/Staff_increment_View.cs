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
    public partial class Staff_increment_View : Form
    {
        Connection_HR gl = new Connection_HR();

        public Staff_increment_View()
        {
            InitializeComponent();
        }

        private void Staff_increment_View_Load(object sender, EventArgs e)
        {
            string repotName = Staff_Increment_List_View.reportName;
            DateTime repotDate = Staff_Increment_List_View.reportDate;
            string prm = Staff_Increment_List_View.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT;
        }
    }
}
