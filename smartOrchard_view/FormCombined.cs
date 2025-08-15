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
using smartOrchard_view.Models;
using smartOrchard_view.Properties;
using Sunny.UI;
using HmExtension.Commons.Extensions;
using OpcDemo;
using System.Threading;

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

        private void Count3_Click(object sender, EventArgs e)
        {

        }

        private void FormCombined_Load(object sender, EventArgs e)
        {

            //初始化开关
            CombinedContext.InitValve(
                new Valve(1,valve1,Resources.阀门打开,Resources.阀门关闭),
                new Valve(2,valve2,Resources.阀门打开,Resources.阀门关闭),
                new Valve(3,valve3,Resources.阀门打开,Resources.阀门关闭),
                new Valve(4,valve_Sff, Resources.阀门打开, Resources.阀门关闭)

                );
            //初始化环境信息
            CombinedContext.InitEnvironment(new EnvironmentInfo(EnviromentTemTB,EnviromentlightTb,EnviromentHumTB,SoilHumTb,SoilTemTB));
            //初始化虫情灯
            CombinedContext.InitLamp(
                new Lamp(1,Count1),
                new Lamp(2,Count2),
                new Lamp(3,Count3)
                );
            Thread.Sleep(500);//防止切回此界面会导致线程冲突

            
        }

        private void 映射配置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var code = $"{contextMenuStrip1.SourceControl.Tag}";//获取当前选中控件的数据源
            var variableInfoBll = new VariableInfoBll();
            var variableInfo = variableInfoBll.Get(code);//业务层获取业务信息
            var form = WindowManager.Show(nameof(FormVariableMapping));
            form.SetParameter("variable", variableInfo);//设置窗体参数
        }

        private void uiSwitch1_ValueChanged(object sender, bool value)
        {
            Task.Run(() =>
            {
                CombinedContext.Subscribe();//订阅更改
                
            });
            AbstractSwitch.IsAuto = value;
        }

        private void valve1_Click(object sender, EventArgs e)
        {

        }

        private void ucConduit12_Load(object sender, EventArgs e)
        {

        }

        private void ucConduit13_Load(object sender, EventArgs e)
        {

        }

        private void ucConduit14_Load(object sender, EventArgs e)
        {

        }

        private void ucConduit16_Load(object sender, EventArgs e)
        {

        }
    }
}
