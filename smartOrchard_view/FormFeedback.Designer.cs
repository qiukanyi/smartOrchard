namespace smartOrchard_view
{
    partial class FormFeedback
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormFeedback));
            this.label1 = new AntdUI.Label();
            this.panel1 = new AntdUI.Panel();
            this.input1 = new AntdUI.Input();
            this.label2 = new AntdUI.Label();
            this.panel2 = new AntdUI.Panel();
            this.flowLayoutPanel1 = new AntdUI.In.FlowLayoutPanel();
            this.button2 = new AntdUI.Button();
            this.button1 = new AntdUI.Button();
            this.label3 = new AntdUI.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("宋体", 18F);
            this.label1.Location = new System.Drawing.Point(47, 26);
            this.label1.Name = "label1";
            this.label1.PrefixSvg = resources.GetString("label1.PrefixSvg");
            this.label1.Size = new System.Drawing.Size(309, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "请描述具体问题";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.input1);
            this.panel1.Location = new System.Drawing.Point(47, 69);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(724, 92);
            this.panel1.TabIndex = 1;
            this.panel1.Text = "panel1";
            // 
            // input1
            // 
            this.input1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.input1.Location = new System.Drawing.Point(0, 3);
            this.input1.Name = "input1";
            this.input1.Size = new System.Drawing.Size(724, 89);
            this.input1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("宋体", 18F);
            this.label2.Location = new System.Drawing.Point(47, 177);
            this.label2.Name = "label2";
            this.label2.PrefixSvg = resources.GetString("label2.PrefixSvg");
            this.label2.Size = new System.Drawing.Size(475, 37);
            this.label2.TabIndex = 2;
            this.label2.Text = "图片（选填，提供问题截图）";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.flowLayoutPanel1);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Location = new System.Drawing.Point(47, 220);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(724, 125);
            this.panel2.TabIndex = 3;
            this.panel2.Text = "panel2";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Location = new System.Drawing.Point(132, 3);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(589, 110);
            this.flowLayoutPanel1.TabIndex = 2;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("宋体", 24F);
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.Location = new System.Drawing.Point(3, 15);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(123, 98);
            this.button2.TabIndex = 0;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(284, 351);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(238, 47);
            this.button1.TabIndex = 4;
            this.button1.Text = "提交";
            this.button1.Type = AntdUI.TTypeMini.Primary;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(12, 410);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(348, 35);
            this.label3.TabIndex = 5;
            this.label3.Text = "加入官方QQ群：794286141，快速反馈";
            // 
            // FormFeedback
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 457);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "FormFeedback";
            this.Text = "意见反馈";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label label1;
        private AntdUI.Panel panel1;
        private AntdUI.Label label2;
        private AntdUI.Panel panel2;
        private AntdUI.Button button1;
        private AntdUI.Button button2;
        private AntdUI.In.FlowLayoutPanel flowLayoutPanel1;
        private AntdUI.Input input1;
        private AntdUI.Label label3;
    }
}