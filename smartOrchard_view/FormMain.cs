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
            label4.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            uiTabControl1.AddPage(new FormCombined());
            uiTabControl1.AddPage(new FormOpcSetting());
            uiTabControl1.AddPage(new FormMonitor());
            uiTabControl1.AddPage(new FormHistory());
            uiTabControl1.AddPage(new FormAlarm());
            uiTabControl1.AddPage(new FormGreenhouse());
            uiTabControl1.AddPage(new FormDataReport());
            uiTabControl1.AddPage(new FormFaceRegiest() );
            uiTabControl1.AddPage(new FormUserManual());
            uiTabControl1 .AddPage(new FormGreenhouse());
            uiTabControl1 .AddPage(new FormGreenhouse());
            uiTabControl1 .AddPage(new FormFeedback());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            var ar = MessageBox.Show("是否关闭窗口", "温馨提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ar == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Invoke (() =>
            {
                label4.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            });          
        }
    }
}
