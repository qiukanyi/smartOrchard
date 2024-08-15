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
using System.Windows.Forms.VisualStyles;
using AntdUI;
using CCWin.Win32.Const;
using smartOrchard_Model;
using smartOrchard_BLL;
using Sunny.UI.Win32;
using Label = System.Windows.Forms.Label;
using Message = AntdUI.Message;

namespace smartOrchard_view.Settings
{
    
    public partial class FormTemSetting : UIForm
    {
        public SetLabel setTem;
        private VariableInfoBll _variableInfoBll = new();
        private VariableInfo _variableInfo;
        
        public FormTemSetting()
        {
           
            InitializeComponent();
        }

        private void FormTemSetting_Load(object sender, EventArgs e)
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
            input1.Text= ToolClass.CurrentTemperature.ToString();
            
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
            if (string.IsNullOrEmpty(input2.Text))
            {
                MessageBox.Show("请输入定时时间");
                return;
            }
            if(string.IsNullOrEmpty(input3.Text))
            {
                MessageBox.Show("请输入目标温度");
                return;
            }
            ToolClass.TargetTemperature = Convert.ToDouble(input3.Text);
            ToolClass.TemperatureMaintainTime= Convert.ToInt32(input2.Text);
            setTem.Invoke();
            this.Close();
        }

        private void panel1_Click(object sender, EventArgs e)
        {

        }
    }
}
