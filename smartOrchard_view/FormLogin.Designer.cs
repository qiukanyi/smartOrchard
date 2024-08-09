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
            this.button2 = new AntdUI.Button();
            this.button1 = new AntdUI.Button();
            this.passwordTb = new AntdUI.Input();
            this.usernameTb = new AntdUI.Input();
            this.label1 = new AntdUI.Label();
            this.SuspendLayout();
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(548, 478);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(284, 60);
            this.button2.TabIndex = 7;
            this.button2.Text = "登录";
            this.button2.Type = AntdUI.TTypeMini.Primary;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Location = new System.Drawing.Point(97, 478);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(284, 60);
            this.button1.TabIndex = 8;
            this.button1.Text = "退出";
            this.button1.Type = AntdUI.TTypeMini.Error;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // passwordTb
            // 
            this.passwordTb.Font = new System.Drawing.Font("宋体", 36F);
            this.passwordTb.Location = new System.Drawing.Point(65, 352);
            this.passwordTb.Margin = new System.Windows.Forms.Padding(4);
            this.passwordTb.Name = "passwordTb";
            this.passwordTb.PrefixSvg = resources.GetString("passwordTb.PrefixSvg");
            this.passwordTb.Round = true;
            this.passwordTb.Size = new System.Drawing.Size(804, 104);
            this.passwordTb.TabIndex = 6;
            this.passwordTb.UseSystemPasswordChar = true;
            // 
            // usernameTb
            // 
            this.usernameTb.Font = new System.Drawing.Font("宋体", 36F);
            this.usernameTb.Location = new System.Drawing.Point(65, 228);
            this.usernameTb.Margin = new System.Windows.Forms.Padding(4);
            this.usernameTb.Name = "usernameTb";
            this.usernameTb.PrefixSvg = resources.GetString("usernameTb.PrefixSvg");
            this.usernameTb.Round = true;
            this.usernameTb.Size = new System.Drawing.Size(804, 104);
            this.usernameTb.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.Badge = "v1.0.0";
            this.label1.BadgeSize = 0.3F;
            this.label1.Font = new System.Drawing.Font("宋体", 48F);
            this.label1.Location = new System.Drawing.Point(-81, 88);
            this.label1.Margin = new System.Windows.Forms.Padding(4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1035, 132);
            this.label1.TabIndex = 4;
            this.label1.Text = "智慧果园监控系统";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // FormLogin
            // 
            this.AcceptButton = this.button2;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(954, 595);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.passwordTb);
            this.Controls.Add(this.usernameTb);
            this.Controls.Add(this.label1);
            this.Name = "FormLogin";
            this.Text = "FormLogin";
            this.Load += new System.EventHandler(this.FormLogin_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Button button2;
        private AntdUI.Button button1;
        private AntdUI.Input passwordTb;
        private AntdUI.Input usernameTb;
        private AntdUI.Label label1;
    }
}