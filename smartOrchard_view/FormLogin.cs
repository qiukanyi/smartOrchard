using AntdUI;
using smartOrchard_BLL;
using smartOrchard_DAL;
using System;
using System.Windows.Forms;
using smartOrchard_BLL;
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

        private UserInfoBll bll = new();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("是否确认退出?", "温馨提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                Application.Exit();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(Username))
            {
                usernameTb.Status = TType.Error;
                this.ErrorMsg("用户名不能为空");
                return;
            }
            usernameTb.Status = TType.Success;

            if (string.IsNullOrWhiteSpace(Password))
            {
                passwordTb.Status = TType.Error;
                this.ErrorMsg("密码不能为空");
                return;
            }
            passwordTb.Status = TType.Success;
           // var userInfo = bll.Login(Username, Password);
            if (usernameTb.Text  =="admin"&&passwordTb.Text == "123")
            {
                WindowManager.Toggle(this, nameof(FormMP4Play));
            }
            else
            {
                MessageBox.Show("登录失败: 用户名或密码错误");
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            WindowManager.Toggle(this, nameof(FormFace ));
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
