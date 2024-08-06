namespace smartOrchard_view.Settings
{
    partial class FormOpcSetting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormOpcSetting));
            this.input1 = new AntdUI.Input();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new AntdUI.Button();
            this.progIdSelect = new AntdUI.Select();
            this.button2 = new AntdUI.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // input1
            // 
            this.input1.IconRatio = 1.6F;
            this.input1.Location = new System.Drawing.Point(10, 24);
            this.input1.Name = "input1";
            this.input1.PlaceholderText = "请输入IP地址";
            this.input1.PrefixSvg = resources.GetString("input1.PrefixSvg");
            this.input1.Size = new System.Drawing.Size(298, 52);
            this.input1.SuffixSvg = "";
            this.input1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.progIdSelect);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.input1);
            this.groupBox1.Location = new System.Drawing.Point(2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(798, 83);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // button1
            // 
            this.button1.IconRatio = 1.5F;
            this.button1.ImageSvg = resources.GetString("button1.ImageSvg");
            this.button1.Location = new System.Drawing.Point(314, 24);
            this.button1.Name = "button1";
            this.button1.Shape = AntdUI.TShape.Circle;
            this.button1.Size = new System.Drawing.Size(40, 52);
            this.button1.TabIndex = 2;
            // 
            // progIdSelect
            // 
            this.progIdSelect.AllowClear = true;
            this.progIdSelect.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progIdSelect.Enabled = false;
            this.progIdSelect.IconRatio = 1.6F;
            this.progIdSelect.Location = new System.Drawing.Point(360, 24);
            this.progIdSelect.Name = "progIdSelect";
            this.progIdSelect.PlaceholderText = "请选择服务";
            this.progIdSelect.PrefixSvg = resources.GetString("progIdSelect.PrefixSvg");
            this.progIdSelect.Size = new System.Drawing.Size(337, 52);
            this.progIdSelect.TabIndex = 3;
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.Enabled = false;
            this.button2.IconRatio = 1.5F;
            this.button2.ImageSvg = resources.GetString("button2.ImageSvg");
            this.button2.Location = new System.Drawing.Point(703, 24);
            this.button2.Name = "button2";
            this.button2.Shape = AntdUI.TShape.Round;
            this.button2.Size = new System.Drawing.Size(76, 52);
            this.button2.TabIndex = 2;
            this.button2.Type = AntdUI.TTypeMini.Primary;
            // 
            // groupBox2
            // 
            this.groupBox2.Location = new System.Drawing.Point(2, 84);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(607, 365);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "标记信息";
            // 
            // groupBox3
            // 
            this.groupBox3.Location = new System.Drawing.Point(616, 92);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(184, 357);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "groupBox3";
            // 
            // FormOpcSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormOpcSetting";
            this.Text = "Opc设置";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Input input1;
        private System.Windows.Forms.GroupBox groupBox1;
        private AntdUI.Button button2;
        private AntdUI.Select progIdSelect;
        private AntdUI.Button button1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
    }
}