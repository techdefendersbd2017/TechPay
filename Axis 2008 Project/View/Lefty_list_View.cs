using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TechDefenderSbd_HRM.Connection;
using TechDefenderSbd_HRM.Employee;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;

namespace TechDefenderSbd_HRM.View
{
    public partial class Lefty_list_View : Form
    {
        Connection_HR gl = new Connection_HR();

        public Lefty_list_View()
        {
            InitializeComponent();
        }

        private void Lefty_list_View_Load(object sender, EventArgs e)
        {


            string repotName = Employee_Separation.reportName;
            DateTime repotDate = Employee_Separation.reportDate;
            string prm = Employee_Separation.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT; 
        }
    }
}
