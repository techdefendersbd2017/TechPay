using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Axis_2008_Project.Connection;

namespace Axis_2008_Project.Settings
{
    public partial class Report_Heder : Form
    {
        SqlConnection con;
        Connection_HR Bip = new Connection_HR();
        SqlCommand cmd;

        public Report_Heder()
        {
            InitializeComponent();
        }
    }
}
