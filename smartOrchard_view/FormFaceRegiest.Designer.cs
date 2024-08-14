namespace smartOrchard_view
{
    partial class FormFaceRegiest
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
            this.components = new System.ComponentModel.Container();
            this.input1 = new AntdUI.Input();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button2 = new AntdUI.Button();
            this.button1 = new AntdUI.Button();
            this.selectMultiple1 = new AntdUI.SelectMultiple();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.button3 = new AntdUI.Button();
            this.button4 = new AntdUI.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // input1
            // 
            this.input1.Location = new System.Drawing.Point(692, 73);
            this.input1.Margin = new System.Windows.Forms.Padding(4);
            this.input1.Name = "input1";
            this.input1.PrefixText = "注册名称:";
            this.input1.Size = new System.Drawing.Size(292, 75);
            this.input1.TabIndex = 10;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(199, 187);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1166, 521);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(992, 73);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(124, 75);
            this.button2.TabIndex = 8;
            this.button2.Text = "注册";
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(533, 73);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(151, 75);
            this.button1.TabIndex = 7;
            this.button1.Text = "打开摄像头";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // selectMultiple1
            // 
            this.selectMultiple1.Location = new System.Drawing.Point(199, 73);
            this.selectMultiple1.Margin = new System.Windows.Forms.Padding(4);
            this.selectMultiple1.Name = "selectMultiple1";
            this.selectMultiple1.PrefixText = "摄像头：";
            this.selectMultiple1.SelectedValue = new object[0];
            this.selectMultiple1.Size = new System.Drawing.Size(326, 75);
            this.selectMultiple1.TabIndex = 0;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(1124, 73);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(116, 75);
            this.button3.TabIndex = 11;
            this.button3.Text = "识别";
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(1249, 73);
            this.button4.Margin = new System.Windows.Forms.Padding(4);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(116, 75);
            this.button4.TabIndex = 11;
            this.button4.Text = "注销";
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // FormFaceRegiest
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1564, 877);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.input1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.selectMultiple1);
            this.Name = "FormFaceRegiest";
            this.Text = "面部识别注册";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormFaceRegiest_FormClosed);
            this.Load += new System.EventHandler(this.FormFaceRegiest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Input input1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private AntdUI.Button button2;
        private AntdUI.Button button1;
        private AntdUI.SelectMultiple selectMultiple1;
        private System.Windows.Forms.Timer timer1;
        private AntdUI.Button button3;
        private AntdUI.Button button4;
    }
}