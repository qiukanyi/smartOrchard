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
            this.button2 = new AntdUI.Button();
            this.progIdSelect = new AntdUI.Select();
            this.button1 = new AntdUI.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tree1 = new AntdUI.Tree();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.subscribedCb = new AntdUI.Checkbox();
            this.pathTb = new AntdUI.Input();
            this.idTb = new AntdUI.Input();
            this.nameTb = new AntdUI.Input();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // input1
            // 
            this.input1.Font = new System.Drawing.Font("宋体", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.input1.IconRatio = 1.6F;
            this.input1.Location = new System.Drawing.Point(10, 24);
            this.input1.Name = "input1";
            this.input1.PlaceholderText = "请输入IP地址";
            this.input1.Size = new System.Drawing.Size(298, 60);
            this.input1.SuffixSvg = "";
            this.input1.TabIndex = 0;
            this.input1.Text = "127.0.0.1";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.progIdSelect);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.input1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(800, 803);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "连接信息";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.Enabled = false;
            this.button2.IconRatio = 1.25F;
            this.button2.ImageSvg = resources.GetString("button2.ImageSvg");
            this.button2.Location = new System.Drawing.Point(710, 24);
            this.button2.IconRatio = 1.5F;
     //       this.button2.ImageSvg = resources.GetString("button2.ImageSvg");
            this.button2.Location = new System.Drawing.Point(699, 24);
            this.button2.Name = "button2";
            this.button2.Radius = 15;
            this.button2.Shape = AntdUI.TShape.Circle;
            this.button2.Size = new System.Drawing.Size(52, 60);
            this.button2.TabIndex = 2;
            this.button2.Type = AntdUI.TTypeMini.Info;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // progIdSelect
            // 
            this.progIdSelect.AllowClear = true;
            this.progIdSelect.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progIdSelect.Enabled = false;
            this.progIdSelect.Font = new System.Drawing.Font("宋体", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.progIdSelect.IconRatio = 1.6F;
            this.progIdSelect.Location = new System.Drawing.Point(360, 24);
            this.progIdSelect.Name = "progIdSelect";
            this.progIdSelect.PlaceholderText = "请选择服务";
            this.progIdSelect.Size = new System.Drawing.Size(339, 60);
            this.progIdSelect.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.IconRatio = 1.5F;
      //      this.button1.ImageSvg = resources.GetString("button1.ImageSvg");
            this.button1.Location = new System.Drawing.Point(314, 24);
            this.button1.IconRatio = 2F;
            this.button1.ImageSvg = resources.GetString("button1.ImageSvg");
            this.button1.Location = new System.Drawing.Point(305, 25);
            this.button1.Name = "button1";
            this.button1.Shape = AntdUI.TShape.Circle;
            this.button1.Size = new System.Drawing.Size(49, 60);
            this.button1.TabIndex = 2;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tree1);
            this.groupBox2.Location = new System.Drawing.Point(2, 111);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(607, 665);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "标记信息";
            // 
            // tree1
            // 
            this.tree1.Checkable = true;
            this.tree1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tree1.Location = new System.Drawing.Point(3, 22);
            this.tree1.Name = "tree1";
            this.tree1.Size = new System.Drawing.Size(601, 640);
            this.tree1.TabIndex = 0;
            this.tree1.Text = "tree1";
            this.tree1.SelectChanged += new AntdUI.Tree.SelectEventHandler(this.tree1_SelectChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.subscribedCb);
            this.groupBox3.Controls.Add(this.pathTb);
            this.groupBox3.Controls.Add(this.idTb);
            this.groupBox3.Controls.Add(this.nameTb);
            this.groupBox3.Location = new System.Drawing.Point(612, 111);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(184, 691);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "基本信息";
            // 
            // subscribedCb
            // 
            this.subscribedCb.AutoCheck = true;
            this.subscribedCb.Location = new System.Drawing.Point(6, 200);
            this.subscribedCb.Name = "subscribedCb";
            this.subscribedCb.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.subscribedCb.Size = new System.Drawing.Size(71, 37);
            this.subscribedCb.TabIndex = 5;
            this.subscribedCb.Text = "订阅";
            this.subscribedCb.CheckedChanged += new AntdUI.BoolEventHandler(this.subscribedCb_CheckedChanged);
            // 
            // pathTb
            // 
            this.pathTb.Location = new System.Drawing.Point(-4, 143);
            this.pathTb.Name = "pathTb";
            this.pathTb.PrefixText = "路径:";
            this.pathTb.Size = new System.Drawing.Size(188, 51);
            this.pathTb.TabIndex = 2;
            // 
            // idTb
            // 
            this.idTb.Location = new System.Drawing.Point(-4, 85);
            this.idTb.Name = "idTb";
            this.idTb.PrefixText = "ID:";
            this.idTb.Size = new System.Drawing.Size(188, 51);
            this.idTb.TabIndex = 3;
            // 
            // nameTb
            // 
            this.nameTb.Location = new System.Drawing.Point(-4, 28);
            this.nameTb.Name = "nameTb";
            this.nameTb.PrefixText = "名称:";
            this.nameTb.Size = new System.Drawing.Size(188, 51);
            this.nameTb.TabIndex = 4;
            // 
            // FormOpcSetting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 803);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormOpcSetting";
            this.Text = "Opc设置";
            this.Initialize += new System.EventHandler(this.FormOpcSetting_Initialize);
            this.Load += new System.EventHandler(this.FormOpcSetting_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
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
        private AntdUI.Tree tree1;
        private AntdUI.Checkbox subscribedCb;
        private AntdUI.Input pathTb;
        private AntdUI.Input idTb;
        private AntdUI.Input nameTb;
    }
}