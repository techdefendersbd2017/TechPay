using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;

namespace TechDefenderSbd_HRM.Connection
{
    public class Connection_HR
    {
        private SqlConnection con;
        string dblogin = "techdefendersbd";
        string dbpassword = "KamrujamaN@12110";
        string dbServer = @"103.125.255.14,9436";
        string dbName = "techpay";
        //string dblogin = "sa";
        //string dbpassword = "bip1#";
        //string dbServer = @".";
        //string dbName = "NexaPayroll";


        private SqlCommand command;
        private Dictionary<string, object> ParamList;
        public Connection_HR()
        {
            //con = new SqlConnection(@"Server =  .; Database = NexaPayroll; User Id = sa; Password = bip1#;");
            con = new SqlConnection(@"Server =  103.125.255.14,9436; Database = techpay; User Id = techdefendersbd; Password = KamrujamaN@12110;");

            ParamList = new Dictionary<string, object>();
        }
        public SqlConnection openConnection()
        {
            con.Open();
            return con;
        }
        public void AddParameteres(string param, object value)
        {
            ParamList.Add(param, value);
        }
        public int ClearParameters()
        {
            if (ParamList != null)
            {
                if (ParamList.Count > 0)
                    ParamList.Clear();
            }
            if (command != null)
            {
                if (command.Parameters.Count > 0)
                    command.Parameters.Clear();
            }
            return 1;
        }



        public ReportDocument ShowReport(string rptName, DateTime From_date, string prm)
        {
            ReportDocument cryRpt = new ReportDocument();


            TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
            TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
            ConnectionInfo crConnectionInfo = new ConnectionInfo();
            Tables CrTables;

            cryRpt.Load(System.Windows.Forms.Application.StartupPath + "/Report/" + rptName + ".rpt");
            crConnectionInfo.ServerName = dbServer;
            //crConnectionInfo.ServerName = dbServer2;
            crConnectionInfo.DatabaseName = dbName;
            crConnectionInfo.UserID = dblogin;
            crConnectionInfo.Password = dbpassword;
            CrTables = cryRpt.Database.Tables;
            foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
            {
                crtableLogoninfo = CrTable.LogOnInfo;
                crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                CrTable.ApplyLogOnInfo(crtableLogoninfo);
            }


            cryRpt.SetParameterValue("prm", prm);

            cryRpt.SetDatabaseLogon(dblogin, dbpassword, dbServer, dbName);
            //cryRpt.SetDatabaseLogon(dblogin, dbpassword, dbServer2, dbName);

            return cryRpt;
        }



    }
}
