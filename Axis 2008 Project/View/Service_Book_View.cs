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
using TechDefenderSbd_HRM.Report.Employee_Information;

namespace TechDefenderSbd_HRM.View
{
    public partial class Service_Book_View : Form
    {
        Connection_HR gl = new Connection_HR();

        public Service_Book_View()
        {
            InitializeComponent();
        }

        private void Service_Book_View_Load(object sender, EventArgs e)
        {
            string repotName = View_Service_book.reportName;
            DateTime repotDate = View_Service_book.reportDate;
            string prm = View_Service_book.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT; 
        }
    }
}
