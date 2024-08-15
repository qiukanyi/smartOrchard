using AntdUI;
using smartOrchard_BLL;
using smartOrchard_Model;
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

namespace smartOrchard_view.Settings
{
    public partial class FormLightSetting : UIForm
    {
        public SetLabel setLight;
        private VariableInfoBll _variableInfoBll = new();
        private VariableInfo _variableInfo;
        public FormLightSetting()
        {
            InitializeComponent();
        }

      

        private void button2_Click(object sender, EventArgs e)
        {
            var ar = MessageBox.Show("是否关闭窗口,修改的内容将不会保存", "温馨提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ar == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void FormLightSetting_Load(object sender, EventArgs e)
        {
            ////监听参数
            //this.ListenerParameter("variable", variable =>
            //{
            //    if (variable is VariableInfo vi)
            //    {
            //        input1.Text = (vi.Value ?? 0).ToString();
            //        _variableInfo = vi;
            //    }
            //    return null;
            //});
            input1.Text=ToolClass.CurrentLight.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(input2.Text))
            {
                MessageBox.Show("请输入定时时间");
                return;
            }
            if (string.IsNullOrEmpty(input3.Text))
            {
                MessageBox.Show("请输入目标湿度");
                return;
            }
            ToolClass.TargetLight = Convert.ToDouble(input3.Text);
            ToolClass.LightMaintainTime = Convert.ToInt32(input2.Text);
            setLight.Invoke();
            this.Close();
        }
    }
}
