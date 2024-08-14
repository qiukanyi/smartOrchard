namespace smartOrchard_view.Settings
{
    partial class FormTemSetting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTemSetting));
            this.input1 = new AntdUI.Input();
            this.input2 = new AntdUI.Input();
            this.input3 = new AntdUI.Input();
            this.button1 = new AntdUI.Button();
            this.panel1 = new AntdUI.Panel();
            this.label3 = new AntdUI.Label();
            this.label2 = new AntdUI.Label();
            this.button3 = new AntdUI.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // input1
            // 
            this.input1.Location = new System.Drawing.Point(22, 53);
            this.input1.Name = "input1";
            this.input1.PrefixText = "当前温度：";
            this.input1.Size = new System.Drawing.Size(357, 80);
            this.input1.SuffixText = "℃";
            this.input1.TabIndex = 0;
            // 
            // input2
            // 
            this.input2.Location = new System.Drawing.Point(22, 142);
            this.input2.Name = "input2";
            this.input2.PrefixText = "定时：";
            this.input2.Size = new System.Drawing.Size(357, 80);
            this.input2.SuffixText = "min";
            this.input2.TabIndex = 0;
            // 
            // input3
            // 
            this.input3.Location = new System.Drawing.Point(22, 233);
            this.input3.Name = "input3";
            this.input3.PrefixText = "目标温度：";
            this.input3.Size = new System.Drawing.Size(357, 80);
            this.input3.SuffixText = "℃";
            this.input3.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(22, 324);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(348, 67);
            this.button1.TabIndex = 1;
            this.button1.Text = "启动";
            this.button1.Type = AntdUI.TTypeMini.Primary;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::smartOrchard_view.Properties.Resources.主控;
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(-5, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(418, 47);
            this.panel1.TabIndex = 2;
            this.panel1.Text = "panel1";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.label3.Location = new System.Drawing.Point(51, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 27);
            this.label3.TabIndex = 8;
            this.label3.Text = "温度调节界面";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("幼圆", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.IconRatio = 5F;
            this.label2.Location = new System.Drawing.Point(3, 3);
            this.label2.Name = "label2";
            this.label2.PrefixSvg = resources.GetString("label2.PrefixSvg");
            this.label2.Size = new System.Drawing.Size(141, 39);
            this.label2.TabIndex = 7;
            this.label2.Text = "  ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(119)))), ((int)(((byte)(255)))));
            this.button3.ImageSvg = resources.GetString("button3.ImageSvg");
            this.button3.Location = new System.Drawing.Point(343, 6);
            this.button3.Name = "button3";
            this.button3.Shape = AntdUI.TShape.Circle;
            this.button3.Size = new System.Drawing.Size(75, 36);
            this.button3.TabIndex = 9;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // FormTemSetting
            // 
            this.AllowShowTitle = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(413, 423);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.input3);
            this.Controls.Add(this.input2);
            this.Controls.Add(this.input1);
            this.Name = "FormTemSetting";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.ShowTitle = false;
            this.Text = "温度调节";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 401, 464);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Input input1;
        private AntdUI.Input input2;
        private AntdUI.Input input3;
        private AntdUI.Button button1;
        private AntdUI.Panel panel1;
        private AntdUI.Label label2;
        private AntdUI.Label label3;
        private AntdUI.Button button3;
    }
}