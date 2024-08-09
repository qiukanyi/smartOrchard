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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLimitSetting));
            this.button2 = new AntdUI.Button();
            this.button1 = new AntdUI.Button();
            this.lowLowLimitTb = new AntdUI.InputNumber();
            this.lowLimitTb = new AntdUI.InputNumber();
            this.highHightLimitTb = new AntdUI.InputNumber();
            this.highLimitTb = new AntdUI.InputNumber();
            this.panel1 = new AntdUI.Panel();
            this.label2 = new AntdUI.Label();
            this.label3 = new AntdUI.Label();
            this.button3 = new AntdUI.Button();
            this.panel1.SuspendLayout();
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
            // panel1
            // 
            this.panel1.BackgroundImage = global::smartOrchard_view.Properties.Resources.主控;
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(-3, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(378, 41);
            this.panel1.TabIndex = 8;
            this.panel1.Text = "panel1";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("幼圆", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.IconRatio = 5F;
            this.label2.Location = new System.Drawing.Point(3, 1);
            this.label2.Name = "label2";
            this.label2.PrefixSvg = resources.GetString("label2.PrefixSvg");
            this.label2.Size = new System.Drawing.Size(146, 39);
            this.label2.TabIndex = 4;
            this.label2.Text = "  ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.label3.Location = new System.Drawing.Point(50, -6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(135, 39);
            this.label3.TabIndex = 5;
            this.label3.Text = "上下限设置界面";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(119)))), ((int)(((byte)(255)))));
            this.button3.ImageSvg = resources.GetString("button3.ImageSvg");
            this.button3.Location = new System.Drawing.Point(300, 3);
            this.button3.Name = "button3";
            this.button3.Shape = AntdUI.TShape.Circle;
            this.button3.Size = new System.Drawing.Size(75, 36);
            this.button3.TabIndex = 6;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // FormLimitSetting
            // 
            this.AllowShowTitle = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(367, 358);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lowLowLimitTb);
            this.Controls.Add(this.lowLimitTb);
            this.Controls.Add(this.highHightLimitTb);
            this.Controls.Add(this.highLimitTb);
            this.Name = "FormLimitSetting";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.ShowTitle = false;
            this.Text = "上下限设置";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 800, 450);
            this.Load += new System.EventHandler(this.FormLimitSetting_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Button button2;
        private AntdUI.Button button1;
        private AntdUI.InputNumber lowLowLimitTb;
        private AntdUI.InputNumber lowLimitTb;
        private AntdUI.InputNumber highHightLimitTb;
        private AntdUI.InputNumber highLimitTb;
        private AntdUI.Panel panel1;
        private AntdUI.Label label2;
        private AntdUI.Label label3;
        private AntdUI.Button button3;
    }
}