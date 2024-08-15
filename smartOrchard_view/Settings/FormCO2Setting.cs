using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AntdUI;
using smartOrchard_BLL;
using smartOrchard_Model;
using Sunny.UI;

namespace smartOrchard_view.Settings
{
    public partial class FormCO2Setting : UIForm
    {
        public SetLabel setCO2;
        private VariableInfoBll _variableInfoBll = new();
        private VariableInfo _variableInfo;
        public FormCO2Setting()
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

        private void FormCO2Setting_Load(object sender, EventArgs e)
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
            input1.Text=ToolClass.CurrentCO2.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(input4.Text))
            {
                MessageBox.Show("请输入定时时间");
                return;
            }
            if (string.IsNullOrEmpty(input5.Text))
            {
                MessageBox.Show("请输入目标二氧化碳含量");
                return;
            }
            ToolClass.TargetCO2 = Convert.ToDouble(input5.Text);
            ToolClass.CO2MaintainTime = Convert.ToInt32(input4.Text);
            setCO2.Invoke();
            this.Close();
        }
    }
}
