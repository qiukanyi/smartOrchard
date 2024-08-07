using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using smartOrchard_BLL;
using smartOrchard_view.Settings;
using Sunny.UI;

namespace smartOrchard_view
{
    public partial class FormCombined : UIPage
    {
        public FormCombined()
        {
            InitializeComponent();
        }

        private void FormCombined_Initialize(object sender, EventArgs e)
        {

        }

        private void EnviromentlightTb_Click(object sender, EventArgs e)
        {

        }

        private void 上下限设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var code = $"{contextMenuStrip1.SourceControl.Tag}";
            var variableInfoBll = new VariableInfoBll();
            var variableInfo = variableInfoBll.Get(code);
            var form = WindowManager.Show(nameof(FormLimitSetting));
            form.SetParameter("variable", variableInfo);
        }
    }
}
