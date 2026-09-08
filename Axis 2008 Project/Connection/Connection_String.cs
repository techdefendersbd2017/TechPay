using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace TechDefenderSbd_HRM.Connection
{
    public class Connection_String
    {
        private SqlConnection con;

        public Connection_String()
        {
            con = new SqlConnection(@"Server = 192.168.30.254\sql2012,1433; Database = ZK_Access; User Id = sa; Password = bip1#;");//fdl offline
        }
        public SqlConnection openConnection()
        {
            con.Open();
            return con;
        }
    }
}
