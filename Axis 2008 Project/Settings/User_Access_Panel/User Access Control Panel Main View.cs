using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TechDefenderSbd_HRM.Settings.User_Access_Panel
{
    public partial class User_Access_Control_Panel_Main_View : Form
    {
        public User_Access_Control_Panel_Main_View()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if ((Application.OpenForms["Main_Menu"] as Main_Menu) != null)
            {
                MessageBox.Show("This form is open");
            }
            else
            {
                Main_Menu from = new Main_Menu() { TopLevel = false, TopMost = true,Dock=DockStyle.Fill };
                panel3.Controls.Add(from);
                from.Show();
            }
        }
    }
}
