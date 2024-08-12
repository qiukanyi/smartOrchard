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
using Sunny;
using Sunny.UI;

namespace smartOrchard_view
{
    public partial class FormGreenhouse : UIPage
    {
        public FormGreenhouse()
        {
            InitializeComponent();
        }

        private void FormGreenhouse_Initialize(object sender, EventArgs e)
        {

        }
        
        private void 湿度ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void 温度调节ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 获取当前选中的代码
            var code = $"{contextMenuStrip1.SourceControl.Tag}";
            // 创建一个变量信息操作类
            var variableInfoBll = new VariableInfoBll();
            // 根据代码获取变量信息
            var variableInfo = variableInfoBll.Get(code);
            // 显示设置页面
            var form = WindowManager.Show(nameof(FormTemSetting));
            // 将变量信息传递给设置页面
            form.SetParameter("variable", variableInfo);
        }

    }
}
