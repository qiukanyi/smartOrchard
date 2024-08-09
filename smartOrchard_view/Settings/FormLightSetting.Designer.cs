namespace smartOrchard_view.Settings
{
    partial class FormLightSetting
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
            this.button1 = new AntdUI.Button();
            this.input3 = new AntdUI.Input();
            this.input2 = new AntdUI.Input();
            this.input1 = new AntdUI.Input();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(116, 309);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(155, 67);
            this.button1.TabIndex = 5;
            this.button1.Text = "打开";
            this.button1.Type = AntdUI.TTypeMini.Primary;
            // 
            // input3
            // 
            this.input3.Location = new System.Drawing.Point(12, 218);
            this.input3.Name = "input3";
            this.input3.PrefixText = "目标光照强度：";
            this.input3.Size = new System.Drawing.Size(357, 80);
            this.input3.SuffixText = "℃";
            this.input3.TabIndex = 2;
            // 
            // input2
            // 
            this.input2.Location = new System.Drawing.Point(12, 133);
            this.input2.Name = "input2";
            this.input2.PrefixText = "定时：";
            this.input2.Size = new System.Drawing.Size(357, 80);
            this.input2.SuffixText = "min";
            this.input2.TabIndex = 3;
            // 
            // input1
            // 
            this.input1.Location = new System.Drawing.Point(12, 47);
            this.input1.Name = "input1";
            this.input1.PrefixText = "当前光照强度：";
            this.input1.Size = new System.Drawing.Size(357, 80);
            this.input1.SuffixText = "Lux";
            this.input1.TabIndex = 4;
            // 
            // FormLightSetting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(379, 378);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.input3);
            this.Controls.Add(this.input2);
            this.Controls.Add(this.input1);
            this.Name = "FormLightSetting";
            this.Text = "FormLightSetting";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 379, 378);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Button button1;
        private AntdUI.Input input3;
        private AntdUI.Input input2;
        private AntdUI.Input input1;
    }
}