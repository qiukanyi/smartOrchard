namespace smartOrchard_view
{
    partial class FormLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            this.label1 = new AntdUI.Label();
            this.usernameTb = new AntdUI.Input();
            this.passwordTb = new AntdUI.Input();
            this.button1 = new AntdUI.Button();
            this.button2 = new AntdUI.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.Badge = "V1.0.0";
            this.label1.BadgeSize = 0.5F;
            this.label1.Font = new System.Drawing.Font("宋体", 42F);
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(800, 170);
            this.label1.TabIndex = 0;
            this.label1.Text = "Xxx智慧果园系统";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // usernameTb
            // 
            this.usernameTb.Font = new System.Drawing.Font("宋体", 30F);
            this.usernameTb.Location = new System.Drawing.Point(114, 188);
            this.usernameTb.Name = "usernameTb";
            this.usernameTb.PlaceholderText = "请输入用户名";
            this.usernameTb.PrefixSvg = resources.GetString("usernameTb.PrefixSvg");
            this.usernameTb.Round = true;
            this.usernameTb.Size = new System.Drawing.Size(570, 74);
            this.usernameTb.TabIndex = 1;
            // 
            // passwordTb
            // 
            this.passwordTb.Font = new System.Drawing.Font("宋体", 30F);
            this.passwordTb.Location = new System.Drawing.Point(113, 279);
            this.passwordTb.Name = "passwordTb";
            this.passwordTb.PlaceholderText = "请输入密码";
            this.passwordTb.PrefixSvg = resources.GetString("passwordTb.PrefixSvg");
            this.passwordTb.Round = true;
            this.passwordTb.Size = new System.Drawing.Size(571, 72);
            this.passwordTb.TabIndex = 2;
            this.passwordTb.UseSystemPasswordChar = true;
            // 
            // button1
            // 
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Location = new System.Drawing.Point(129, 372);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(184, 50);
            this.button1.TabIndex = 3;
            this.button1.Text = "退出";
            this.button1.Type = AntdUI.TTypeMini.Error;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(458, 372);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(184, 50);
            this.button2.TabIndex = 4;
            this.button2.Text = "登录";
            this.button2.Type = AntdUI.TTypeMini.Primary;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // FormLogin
            // 
            this.AcceptButton = this.button2;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.button1;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.passwordTb);
            this.Controls.Add(this.usernameTb);
            this.Controls.Add(this.label1);
            this.KeyPreview = true;
            this.Name = "FormLogin";
            this.Text = "FormLogin";
            this.Load += new System.EventHandler(this.FormLogin_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label label1;
        private AntdUI.Input usernameTb;
        private AntdUI.Input passwordTb;
        private AntdUI.Button button1;
        private AntdUI.Button button2;
    }
}