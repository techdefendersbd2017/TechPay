using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace TechDefenderSbd_HRM.Connection
{
 
    public class HiKDB_connection
    {
        private SqlConnection con;

        public HiKDB_connection()
        {
            //con = new SqlConnection(@"Server = 192.168.30.3\sql2012,1433; Database = HiKDB; User Id = sa; Password = bip1#;");//FLL offline
            //con = new SqlConnection(@"Server = 192.168.11.3\sql2012,1433; Database = FDL_iVMS_DB; User Id = sa; Password = bip1#;");//FDL offline
            //con = new SqlConnection(@"Server = 192.168.11.3\sql2012,1433; Database = Third; User Id = sa; Password = bip1#;");//MH offline
            //con = new SqlConnection(@"Server = 192.168.10.100\sql2012,1433; Database = thirdparty; User Id = sa; Password = bip1#;");//fal offline
        }
        public SqlConnection openConnection()
        {
            con.Open();
            return con;
        }
    }
}
