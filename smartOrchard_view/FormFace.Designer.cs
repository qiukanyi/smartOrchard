namespace smartOrchard_view
{
    partial class FormFace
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormFace));
            this.selectMultiple1 = new AntdUI.SelectMultiple();
            this.button1 = new AntdUI.Button();
            this.button3 = new AntdUI.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.button2 = new AntdUI.Button();
            this.button4 = new AntdUI.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // selectMultiple1
            // 
            this.selectMultiple1.Location = new System.Drawing.Point(862, 266);
            this.selectMultiple1.Margin = new System.Windows.Forms.Padding(4);
            this.selectMultiple1.Name = "selectMultiple1";
            this.selectMultiple1.PrefixText = "摄像头：";
            this.selectMultiple1.SelectedValue = new object[0];
            this.selectMultiple1.Size = new System.Drawing.Size(280, 75);
            this.selectMultiple1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("宋体", 24F);
            this.button1.ImageSize = new System.Drawing.Size(20, 0);
            this.button1.ImageSvg = resources.GetString("button1.ImageSvg");
            this.button1.Location = new System.Drawing.Point(1150, 266);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Shape = AntdUI.TShape.Circle;
            this.button1.Size = new System.Drawing.Size(89, 75);
            this.button1.TabIndex = 1;
            this.button1.Type = AntdUI.TTypeMini.Primary;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(913, 424);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(326, 65);
            this.button3.TabIndex = 3;
            this.button3.Text = "识别";
            this.button3.Type = AntdUI.TTypeMini.Success;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(228, 174);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(595, 614);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(913, 553);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(326, 69);
            this.button2.TabIndex = 1;
            this.button2.Text = "返回登录界面";
            this.button2.Type = AntdUI.TTypeMini.Primary;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("宋体", 24F);
            this.button4.ImageSvg = resources.GetString("button4.ImageSvg");
            this.button4.Location = new System.Drawing.Point(1334, 82);
            this.button4.Margin = new System.Windows.Forms.Padding(4);
            this.button4.Name = "button4";
            this.button4.Shape = AntdUI.TShape.Circle;
            this.button4.Size = new System.Drawing.Size(80, 69);
            this.button4.TabIndex = 1;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // FormFace
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::smartOrchard_view.Properties.Resources.登录页3;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1416, 996);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.selectMultiple1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("宋体", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormFace";
            this.Text = "FormFace";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormFace_FormClosed);
            this.Load += new System.EventHandler(this.FormFace_Load);
            this.Leave += new System.EventHandler(this.FormFace_Leave);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.SelectMultiple selectMultiple1;
        private AntdUI.Button button1;
        private AntdUI.Button button3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private AntdUI.Button button2;
        private AntdUI.Button button4;
    }
}