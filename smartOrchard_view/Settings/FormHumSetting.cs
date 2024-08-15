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
using HmExtension.Commons.Extensions;
using smartOrchard_BLL;

namespace smartOrchard_view.Settings
{
    public partial class FormHumSetting : UIForm
    {
        public SetLabel setHum;
        private VariableInfoBll _variableInfoBll = new();
        private VariableInfo _variableInfo;
        public FormHumSetting()
        {

            InitializeComponent();
        }

        private void input2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormHumSetting_Load(object sender, EventArgs e)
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
            input1.Text=ToolClass.CurrentHumidity.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var ar = MessageBox.Show("是否关闭窗口,修改的内容将不会保存", "温馨提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ar == DialogResult.Yes)
            {
                this.Close();
            }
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
                MessageBox.Show("请输入目标湿度");
                return;
            }
            ToolClass.TargetHumidity = Convert.ToDouble(input5.Text);
            ToolClass.HumidityMaintainTime = Convert.ToInt32(input4.Text);
            setHum.Invoke();
            this.Close();
        }
    }
}
