using AntdUI;
using smartOrchard_BLL;
using smartOrchard_DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace smartOrchard_view
{
    public partial class FormLogin : Window
    {
        public string Username
        {
            get => usernameTb.Text;
            set => usernameTb.Text = value;
        }


        public string Password
        {
            get => passwordTb.Text;
            set => passwordTb.Text = value;
        }
        public FormLogin()
        {
            InitializeComponent();
        }
        private UserInfoBll bll = new();
        private void FormLogin_Load(object sender, EventArgs e)
        {
            DalHelper.InitDataBase();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("是否确认退出?", "温馨提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                Application.Exit();
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            var userInfo = bll.Login(usernameTb.Text, passwordTb.Text);
            if (userInfo is null)
            {
                MessageBox.Show("用户名或密码错误");
                return;
            }
            else
            {
               this.Toggle(nameof(FormMain));
            }
        }
    }
}
