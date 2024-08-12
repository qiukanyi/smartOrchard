namespace smartOrchard_view.Settings
{
    partial class FormHumSetting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHumSetting));
            this.button1 = new AntdUI.Button();
            this.input3 = new AntdUI.Input();
            this.input2 = new AntdUI.Input();
            this.input1 = new AntdUI.Input();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button3 = new AntdUI.Button();
            this.label3 = new AntdUI.Label();
            this.label2 = new AntdUI.Label();
            this.input4 = new AntdUI.Input();
            this.input5 = new AntdUI.Input();
            this.button2 = new AntdUI.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 305);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(350, 54);
            this.button1.TabIndex = 5;
            this.button1.Text = "启动";
            this.button1.Type = AntdUI.TTypeMini.Primary;
            // 
            // input3
            // 
            this.input3.Location = new System.Drawing.Point(12, 221);
            this.input3.Name = "input3";
            this.input3.PrefixText = "目标湿度：";
            this.input3.Size = new System.Drawing.Size(357, 66);
            this.input3.SuffixText = "%RH";
            this.input3.TabIndex = 2;
            // 
            // input2
            // 
            this.input2.Location = new System.Drawing.Point(12, 139);
            this.input2.Name = "input2";
            this.input2.PrefixText = "定时：";
            this.input2.Size = new System.Drawing.Size(357, 67);
            this.input2.SuffixText = "min";
            this.input2.TabIndex = 3;
            this.input2.TextChanged += new System.EventHandler(this.input2_TextChanged);
            // 
            // input1
            // 
            this.input1.Location = new System.Drawing.Point(12, 56);
            this.input1.Name = "input1";
            this.input1.PrefixText = "当前湿度：";
            this.input1.Size = new System.Drawing.Size(357, 67);
            this.input1.SuffixText = "%RH";
            this.input1.TabIndex = 4;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::smartOrchard_view.Properties.Resources.主控;
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(0, -2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(379, 39);
            this.panel1.TabIndex = 6;
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(119)))), ((int)(((byte)(255)))));
            this.button3.ImageSvg = resources.GetString("button3.ImageSvg");
            this.button3.Location = new System.Drawing.Point(301, 3);
            this.button3.Name = "button3";
            this.button3.Shape = AntdUI.TShape.Circle;
            this.button3.Size = new System.Drawing.Size(75, 36);
            this.button3.TabIndex = 7;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.label3.Location = new System.Drawing.Point(47, -6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(135, 39);
            this.label3.TabIndex = 6;
            this.label3.Text = "湿度调节界面";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("幼圆", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.IconRatio = 5F;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.PrefixSvg = resources.GetString("label2.PrefixSvg");
            this.label2.Size = new System.Drawing.Size(146, 39);
            this.label2.TabIndex = 5;
            this.label2.Text = "  ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // input4
            // 
            this.input4.Location = new System.Drawing.Point(12, 139);
            this.input4.Name = "input4";
            this.input4.PrefixText = "定时：";
            this.input4.Size = new System.Drawing.Size(357, 67);
            this.input4.SuffixText = "min";
            this.input4.TabIndex = 3;
            this.input4.TextChanged += new System.EventHandler(this.input2_TextChanged);
            // 
            // input5
            // 
            this.input5.Location = new System.Drawing.Point(12, 221);
            this.input5.Name = "input5";
            this.input5.PrefixText = "目标湿度：";
            this.input5.Size = new System.Drawing.Size(357, 66);
            this.input5.SuffixText = "%RH";
            this.input5.TabIndex = 2;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(12, 305);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(350, 54);
            this.button2.TabIndex = 5;
            this.button2.Text = "启动";
            this.button2.Type = AntdUI.TTypeMini.Primary;
            // 
            // FormHumSetting
            // 
            this.AllowShowTitle = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(374, 391);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.input5);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.input4);
            this.Controls.Add(this.input3);
            this.Controls.Add(this.input2);
            this.Controls.Add(this.input1);
            this.Name = "FormHumSetting";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.ShowTitle = false;
            this.Text = "湿度调节";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 374, 380);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Button button1;
        private AntdUI.Input input3;
        private AntdUI.Input input2;
        private AntdUI.Input input1;
        private System.Windows.Forms.Panel panel1;
        private AntdUI.Label label2;
        private AntdUI.Label label3;
        private AntdUI.Button button3;
        private AntdUI.Input input4;
        private AntdUI.Input input5;
        private AntdUI.Button button2;
    }
}