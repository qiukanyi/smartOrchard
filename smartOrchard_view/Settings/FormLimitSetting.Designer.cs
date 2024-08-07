namespace smartOrchard_view.Settings
{
    partial class FormLimitSetting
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
            this.button2 = new AntdUI.Button();
            this.button1 = new AntdUI.Button();
            this.lowLowLimitTb = new AntdUI.InputNumber();
            this.lowLimitTb = new AntdUI.InputNumber();
            this.highHightLimitTb = new AntdUI.InputNumber();
            this.highLimitTb = new AntdUI.InputNumber();
            this.SuspendLayout();
            // 
            // button2
            // 
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.Location = new System.Drawing.Point(214, 294);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(131, 42);
            this.button2.TabIndex = 6;
            this.button2.Text = "保存";
            this.button2.Type = AntdUI.TTypeMini.Primary;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Location = new System.Drawing.Point(30, 296);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(131, 42);
            this.button1.TabIndex = 7;
            this.button1.Text = "退出";
            this.button1.Type = AntdUI.TTypeMini.Error;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lowLowLimitTb
            // 
            this.lowLowLimitTb.Location = new System.Drawing.Point(27, 244);
            this.lowLowLimitTb.Maximum = new decimal(new int[] {
            276447232,
            23283,
            0,
            0});
            this.lowLowLimitTb.Name = "lowLowLimitTb";
            this.lowLowLimitTb.PrefixText = "低低限:";
            this.lowLowLimitTb.Size = new System.Drawing.Size(318, 44);
            this.lowLowLimitTb.TabIndex = 2;
            this.lowLowLimitTb.Text = "0";
            // 
            // lowLimitTb
            // 
            this.lowLimitTb.Location = new System.Drawing.Point(27, 177);
            this.lowLimitTb.Maximum = new decimal(new int[] {
            276447232,
            23283,
            0,
            0});
            this.lowLimitTb.Name = "lowLimitTb";
            this.lowLimitTb.PrefixText = "低  限:";
            this.lowLimitTb.Size = new System.Drawing.Size(318, 44);
            this.lowLimitTb.TabIndex = 3;
            this.lowLimitTb.Text = "0";
            // 
            // highHightLimitTb
            // 
            this.highHightLimitTb.Location = new System.Drawing.Point(27, 108);
            this.highHightLimitTb.Maximum = new decimal(new int[] {
            276447232,
            23283,
            0,
            0});
            this.highHightLimitTb.Name = "highHightLimitTb";
            this.highHightLimitTb.PrefixText = "高高限:";
            this.highHightLimitTb.Size = new System.Drawing.Size(318, 44);
            this.highHightLimitTb.TabIndex = 4;
            this.highHightLimitTb.Text = "0";
            // 
            // highLimitTb
            // 
            this.highLimitTb.Location = new System.Drawing.Point(27, 47);
            this.highLimitTb.Maximum = new decimal(new int[] {
            276447232,
            23283,
            0,
            0});
            this.highLimitTb.Name = "highLimitTb";
            this.highLimitTb.PrefixText = "高  限:";
            this.highLimitTb.Size = new System.Drawing.Size(318, 44);
            this.highLimitTb.TabIndex = 5;
            this.highLimitTb.Text = "0";
            // 
            // FormLimitSetting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(367, 358);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lowLowLimitTb);
            this.Controls.Add(this.lowLimitTb);
            this.Controls.Add(this.highHightLimitTb);
            this.Controls.Add(this.highLimitTb);
            this.Name = "FormLimitSetting";
            this.Text = "上下限设置";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 800, 450);
            this.Load += new System.EventHandler(this.FormLimitSetting_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Button button2;
        private AntdUI.Button button1;
        private AntdUI.InputNumber lowLowLimitTb;
        private AntdUI.InputNumber lowLimitTb;
        private AntdUI.InputNumber highHightLimitTb;
        private AntdUI.InputNumber highLimitTb;
    }
}