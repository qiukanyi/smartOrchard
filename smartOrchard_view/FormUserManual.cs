using smartOrchard_view.UserManual;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smartOrchard_view
{
    public partial class FormUserManual : UIPage 
    {
        public FormUserManual()
        {
            InitializeComponent();
        }

        private void FormUserManual_Load(object sender, EventArgs e)
        {
            uiTabControl1.AddPage(new LoginProblem());
            uiTabControl1 .AddPage(new CombinedProblem());
            uiTabControl1.AddPage(new Othernotes());
            uiTabControl1 .AddPage (new AboutUs());
        }


    }
}
