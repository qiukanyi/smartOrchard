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
    public partial class FormHumSetting : UIForm
    {
        public FormHumSetting()
        {
            InitializeComponent();
        }

        private void input2_TextChanged(object sender, EventArgs e)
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
