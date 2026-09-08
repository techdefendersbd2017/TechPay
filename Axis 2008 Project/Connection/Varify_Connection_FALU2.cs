using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace TechDefenderSbd_HRM.Connection
{


    public class Varify_Connection_FALU2
    {
        private SqlConnection con;

        public Varify_Connection_FALU2()
        {
            //con = new SqlConnection(@"Server = 192.168.11.3\sql2012,1433; Database = FALDB; User Id = sa; Password = bip1#;");
            con = new SqlConnection(@"Server = 192.168.10.100\sql2012,1433; Database = NexaPayroll; User Id = sa; Password = bip1#;");
        }
        public SqlConnection openConnection()
        {
            con.Open();
            return con;
        }
    }
}
