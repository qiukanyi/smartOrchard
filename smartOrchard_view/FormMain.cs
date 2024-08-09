using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using smartOrchard_view.Settings;
using Sunny.UI;

namespace smartOrchard_view
{
    public partial class FormMain : UIForm
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            uiTabControl1.AddPage(new FormCombined());
            uiTabControl1.AddPage(new FormOpcSetting());
            uiTabControl1.AddPage(new FormMonitor());
            uiTabControl1.AddPage(new FormHistory());
            uiTabControl1.AddPage(new FormAlarm());
            uiTabControl1.AddPage(new FormFeedback());
        

        }

        private void uiTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
