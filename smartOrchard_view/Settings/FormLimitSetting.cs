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
    public partial class FormLimitSetting : UIForm
    {
        private  VariableInfoBll _variableInfoBll = new ();
        
        private VariableInfo _variableInfo;

        public FormLimitSetting()
        {
            InitializeComponent();
        }

        private void FormLimitSetting_Load(object sender, EventArgs e)
        {
            //监听参数
            this.ListenerParameter("variable", variable =>
            {
                if (variable is VariableInfo vi)
                {
                    highLimitTb.Value = (decimal)(vi.HighLimit ?? 0);
                    lowLimitTb.Value = (decimal)(vi.LowLimit ?? 0);
                    highHightLimitTb.Value = (decimal)(vi.HighHighLimit ?? 0);
                    lowLowLimitTb.Value = (decimal)(vi.LowLowLimit ?? 0);
                    _variableInfo = vi;
                }
                return null;
            });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var ar = MessageBox.Show("是否关闭窗口,修改的内容将不会保存", "温馨提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ar == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _variableInfo.HighLimit = (float)highLimitTb.Value;
            _variableInfo.LowLimit = (float)lowLimitTb.Value;
            _variableInfo.HighHighLimit = (float)highHightLimitTb.Value;
            _variableInfo.LowLowLimit = (float)lowLowLimitTb.Value;
            _variableInfoBll.Save(_variableInfo);
            MessageBox.Show("保存成功", "温馨提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            var ar = MessageBox.Show("是否关闭窗口,修改的内容将不会保存", "温馨提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ar == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
