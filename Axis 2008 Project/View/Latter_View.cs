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
    public partial class Latter_View : Form
    {
        Connection_HR gl = new Connection_HR();

        public Latter_View()
        {
            InitializeComponent();
        }

        private void Latter_View_Load(object sender, EventArgs e)
        {
            string repotName = Left_Out_list.reportName;
            DateTime repotDate = Left_Out_list.reportDate;
            string prm = Left_Out_list.prm;
            ReportDocument RPT = gl.ShowReport(repotName, repotDate, prm);
            crystalReportViewer1.ReportSource = RPT; 
        }
    }
}
