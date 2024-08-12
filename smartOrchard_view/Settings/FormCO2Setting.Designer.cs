namespace smartOrchard_view.Settings
{
    partial class FormCO2Setting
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
            this.input5 = new AntdUI.Input();
            this.input4 = new AntdUI.Input();
            this.input1 = new AntdUI.Input();
            this.SuspendLayout();
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(-1, 278);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(350, 54);
            this.button2.TabIndex = 9;
            this.button2.Text = "启动";
            this.button2.Type = AntdUI.TTypeMini.Primary;
            // 
            // input5
            // 
            this.input5.Location = new System.Drawing.Point(-1, 194);
            this.input5.Name = "input5";
            this.input5.PrefixText = "目标湿度：";
            this.input5.Size = new System.Drawing.Size(357, 66);
            this.input5.SuffixText = "%RH";
            this.input5.TabIndex = 6;
            // 
            // input4
            // 
            this.input4.Location = new System.Drawing.Point(-1, 112);
            this.input4.Name = "input4";
            this.input4.PrefixText = "定时：";
            this.input4.Size = new System.Drawing.Size(357, 67);
            this.input4.SuffixText = "min";
            this.input4.TabIndex = 7;
            // 
            // input1
            // 
            this.input1.Location = new System.Drawing.Point(-1, 29);
            this.input1.Name = "input1";
            this.input1.PrefixText = "当前含量：";
            this.input1.Size = new System.Drawing.Size(357, 67);
            this.input1.SuffixText = "%RH";
            this.input1.TabIndex = 8;
            // 
            // FormCO2Setting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(356, 344);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.input5);
            this.Controls.Add(this.input4);
            this.Controls.Add(this.input1);
            this.Name = "FormCO2Setting";
            this.Text = "FormCO2Setting";
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Button button2;
        private AntdUI.Input input5;
        private AntdUI.Input input4;
        private AntdUI.Input input1;
    }
}