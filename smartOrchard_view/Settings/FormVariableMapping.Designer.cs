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
            this.nameTb = new AntdUI.Input();
            this.codeTb = new AntdUI.Input();
            this.label1 = new AntdUI.Label();
            this.radio1 = new AntdUI.Radio();
            this.radio2 = new AntdUI.Radio();
            this.panel1 = new AntdUI.Panel();
            this.tagNameSelect = new AntdUI.Select();
            this.panel2 = new AntdUI.Panel();
            this.select1 = new AntdUI.Select();
            this.select2 = new AntdUI.Select();
            this.select3 = new AntdUI.Select();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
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
            // radio1
            // 
            this.radio1.AutoCheck = true;
            this.radio1.Location = new System.Drawing.Point(129, 6);
            this.radio1.Name = "radio1";
            this.radio1.Size = new System.Drawing.Size(117, 48);
            this.radio1.TabIndex = 2;
            this.radio1.Text = "寄存器";
            // 
            // radio2
            // 
            this.radio2.AutoCheck = true;
            this.radio2.Location = new System.Drawing.Point(281, 6);
            this.radio2.Name = "radio2";
            this.radio2.Size = new System.Drawing.Size(108, 48);
            this.radio2.TabIndex = 2;
            this.radio2.Text = "线圈";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.radio2);
            this.panel1.Controls.Add(this.radio1);
            this.panel1.Location = new System.Drawing.Point(3, 171);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(415, 57);
            this.panel1.TabIndex = 3;
            this.panel1.Text = "panel1";
            // 
            // tagNameSelect
            // 
            this.tagNameSelect.Location = new System.Drawing.Point(3, 234);
            this.tagNameSelect.Name = "tagNameSelect";
            this.tagNameSelect.PrefixText = "开启标记：";
            this.tagNameSelect.Size = new System.Drawing.Size(415, 62);
            this.tagNameSelect.TabIndex = 4;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.select3);
            this.panel2.Controls.Add(this.select2);
            this.panel2.Controls.Add(this.select1);
            this.panel2.Location = new System.Drawing.Point(0, 213);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(415, 225);
            this.panel2.TabIndex = 3;
            this.panel2.Text = "panel1";
            // 
            // select1
            // 
            this.select1.Location = new System.Drawing.Point(0, 20);
            this.select1.Name = "select1";
            this.select1.PrefixText = "标记名称：";
            this.select1.Size = new System.Drawing.Size(415, 62);
            this.select1.TabIndex = 4;
            // 
            // select2
            // 
            this.select2.Location = new System.Drawing.Point(3, 88);
            this.select2.Name = "select2";
            this.select2.PrefixText = "关闭标记：";
            this.select2.Size = new System.Drawing.Size(415, 62);
            this.select2.TabIndex = 4;
            // 
            // select3
            // 
            this.select3.Location = new System.Drawing.Point(3, 156);
            this.select3.Name = "select3";
            this.select3.PrefixText = "状态标记：";
            this.select3.Size = new System.Drawing.Size(415, 62);
            this.select3.TabIndex = 4;
            // 
            // FormVariableMapping
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(421, 501);
            this.Controls.Add(this.tagNameSelect);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.codeTb);
            this.Controls.Add(this.nameTb);
            this.Name = "FormVariableMapping";
            this.Text = "变量映射设置";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 417, 459);
            this.Load += new System.EventHandler(this.FormVariableMapping_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Input nameTb;
        private AntdUI.Input codeTb;
        private AntdUI.Label label1;
        private AntdUI.Radio radio1;
        private AntdUI.Radio radio2;
        private AntdUI.Panel panel1;
        private AntdUI.Select tagNameSelect;
        private AntdUI.Panel panel2;
        private AntdUI.Select select3;
        private AntdUI.Select select2;
        private AntdUI.Select select1;
    }
}