namespace smartOrchard_view.Settings
{
    partial class FormVariableMapping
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVariableMapping));
            this.nameTb = new AntdUI.Input();
            this.codeTb = new AntdUI.Input();
            this.label1 = new AntdUI.Label();
            this.registerRb = new AntdUI.Radio();
            this.coliRb = new AntdUI.Radio();
            this.panel1 = new AntdUI.Panel();
            this.panel2 = new AntdUI.Panel();
            this.statusSelect = new AntdUI.Select();
            this.onSelect = new AntdUI.Select();
            this.offSelect = new AntdUI.Select();
            this.tagNameSelect = new AntdUI.Select();
            this.button1 = new AntdUI.Button();
            this.button2 = new AntdUI.Button();
            this.panel3 = new AntdUI.Panel();
            this.panel4 = new AntdUI.Panel();
            this.button3 = new AntdUI.Button();
            this.label3 = new AntdUI.Label();
            this.label2 = new AntdUI.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // nameTb
            // 
            this.nameTb.Location = new System.Drawing.Point(3, 49);
            this.nameTb.Name = "nameTb";
            this.nameTb.PrefixText = "变量名称：";
            this.nameTb.Size = new System.Drawing.Size(415, 55);
            this.nameTb.TabIndex = 0;
            // 
            // codeTb
            // 
            this.codeTb.Location = new System.Drawing.Point(3, 110);
            this.codeTb.Name = "codeTb";
            this.codeTb.PrefixText = "变量编码：";
            this.codeTb.Size = new System.Drawing.Size(415, 55);
            this.codeTb.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(15, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 48);
            this.label1.TabIndex = 1;
            this.label1.Text = "变量类型：";
            // 
            // registerRb
            // 
            this.registerRb.AutoCheck = true;
            this.registerRb.Checked = true;
            this.registerRb.Location = new System.Drawing.Point(129, 6);
            this.registerRb.Name = "registerRb";
            this.registerRb.Size = new System.Drawing.Size(117, 48);
            this.registerRb.TabIndex = 2;
            this.registerRb.Text = "寄存器";
            this.registerRb.CheckedChanged += new AntdUI.BoolEventHandler(this.registerRb_CheckedChanged);
            // 
            // coliRb
            // 
            this.coliRb.AutoCheck = true;
            this.coliRb.Location = new System.Drawing.Point(281, 6);
            this.coliRb.Name = "coliRb";
            this.coliRb.Size = new System.Drawing.Size(108, 48);
            this.coliRb.TabIndex = 2;
            this.coliRb.Text = "线圈";
            this.coliRb.CheckedChanged += new AntdUI.BoolEventHandler(this.coliRb_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.coliRb);
            this.panel1.Controls.Add(this.registerRb);
            this.panel1.Location = new System.Drawing.Point(3, 171);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(415, 48);
            this.panel1.TabIndex = 3;
            this.panel1.Text = "panel1";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.statusSelect);
            this.panel2.Controls.Add(this.onSelect);
            this.panel2.Controls.Add(this.offSelect);
            this.panel2.Location = new System.Drawing.Point(5, 239);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(410, 200);
            this.panel2.TabIndex = 3;
            this.panel2.Text = "panel1";
            // 
            // statusSelect
            // 
            this.statusSelect.Location = new System.Drawing.Point(4, 139);
            this.statusSelect.Name = "statusSelect";
            this.statusSelect.PrefixText = "状态标记：";
            this.statusSelect.Size = new System.Drawing.Size(401, 62);
            this.statusSelect.TabIndex = 4;
            // 
            // onSelect
            // 
            this.onSelect.Location = new System.Drawing.Point(1, 3);
            this.onSelect.Name = "onSelect";
            this.onSelect.PrefixText = "开启标记：";
            this.onSelect.Size = new System.Drawing.Size(404, 62);
            this.onSelect.TabIndex = 4;
            // 
            // offSelect
            // 
            this.offSelect.Location = new System.Drawing.Point(4, 71);
            this.offSelect.Name = "offSelect";
            this.offSelect.PrefixText = "关闭标记：";
            this.offSelect.Size = new System.Drawing.Size(401, 62);
            this.offSelect.TabIndex = 4;
            // 
            // tagNameSelect
            // 
            this.tagNameSelect.Location = new System.Drawing.Point(0, 5);
            this.tagNameSelect.Name = "tagNameSelect";
            this.tagNameSelect.PrefixText = "标记名称：";
            this.tagNameSelect.Size = new System.Drawing.Size(379, 62);
            this.tagNameSelect.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(63, 445);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 56);
            this.button1.TabIndex = 5;
            this.button1.Text = "取消";
            this.button1.Type = AntdUI.TTypeMini.Error;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(232, 445);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(120, 56);
            this.button2.TabIndex = 5;
            this.button2.Text = "保存";
            this.button2.Type = AntdUI.TTypeMini.Primary;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.tagNameSelect);
            this.panel3.Location = new System.Drawing.Point(6, 234);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(412, 205);
            this.panel3.TabIndex = 6;
            this.panel3.Text = "panel3";
            // 
            // panel4
            // 
            this.panel4.BackgroundImage = global::smartOrchard_view.Properties.Resources.主控;
            this.panel4.Controls.Add(this.button3);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Location = new System.Drawing.Point(-7, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(437, 43);
            this.panel4.TabIndex = 7;
            this.panel4.Text = "panel4";
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(119)))), ((int)(((byte)(255)))));
            this.button3.ImageSvg = resources.GetString("button3.ImageSvg");
            this.button3.Location = new System.Drawing.Point(350, 4);
            this.button3.Name = "button3";
            this.button3.Shape = AntdUI.TShape.Circle;
            this.button3.Size = new System.Drawing.Size(75, 36);
            this.button3.TabIndex = 5;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.label3.Location = new System.Drawing.Point(47, -6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 39);
            this.label3.TabIndex = 4;
            this.label3.Text = "变量映射界面";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("幼圆", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.IconRatio = 5F;
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.PrefixSvg = resources.GetString("label2.PrefixSvg");
            this.label2.Size = new System.Drawing.Size(146, 39);
            this.label2.TabIndex = 3;
            this.label2.Text = "  ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormVariableMapping
            // 
            this.AllowShowTitle = false;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(421, 522);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.codeTb);
            this.Controls.Add(this.nameTb);
            this.Name = "FormVariableMapping";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.ShowTitle = false;
            this.Text = "变量映射设置";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 417, 459);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Input nameTb;
        private AntdUI.Input codeTb;
        private AntdUI.Label label1;
        private AntdUI.Radio registerRb;
        private AntdUI.Radio coliRb;
        private AntdUI.Panel panel1;
        private AntdUI.Select onSelect;
        private AntdUI.Panel panel2;
        private AntdUI.Select statusSelect;
        private AntdUI.Select offSelect;
        private AntdUI.Select tagNameSelect;
        private AntdUI.Button button1;
        private AntdUI.Button button2;
        private AntdUI.Panel panel3;
        private AntdUI.Panel panel4;
        private AntdUI.Label label2;
        private AntdUI.Label label3;
        private AntdUI.Button button3;
    }
}