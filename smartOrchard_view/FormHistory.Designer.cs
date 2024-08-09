namespace smartOrchard_view
{
    partial class FormHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHistory));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new AntdUI.Button();
            this.datePickerRange1 = new AntdUI.DatePickerRange();
            this.selectMultiple1 = new AntdUI.SelectMultiple();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.datePickerRange1);
            this.groupBox1.Controls.Add(this.selectMultiple1);
            this.groupBox1.Location = new System.Drawing.Point(8, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(914, 83);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "查询条件";
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BorderWidth = 1F;
            this.button1.IconRatio = 1.2F;
            this.button1.ImageSvg = resources.GetString("button1.ImageSvg");
            this.button1.Location = new System.Drawing.Point(842, 23);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(48, 36);
            this.button1.TabIndex = 2;
            this.button1.Click += new System.EventHandler(this.searchBt_Click);
            // 
            // datePickerRange1
            // 
            this.datePickerRange1.AllowClear = true;
            this.datePickerRange1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.datePickerRange1.Format = "yyyy-MM-dd HH:mm:ss";
            this.datePickerRange1.Location = new System.Drawing.Point(347, 23);
            this.datePickerRange1.Name = "datePickerRange1";
            this.datePickerRange1.PrefixText = "时间范围:";
            this.datePickerRange1.Size = new System.Drawing.Size(489, 37);
            this.datePickerRange1.TabIndex = 1;
            // 
            // selectMultiple1
            // 
            this.selectMultiple1.AllowClear = true;
            this.selectMultiple1.DropDownArrow = true;
            this.selectMultiple1.Location = new System.Drawing.Point(6, 25);
            this.selectMultiple1.Name = "selectMultiple1";
            this.selectMultiple1.PrefixText = "变量:";
            this.selectMultiple1.SelectedValue = new object[0];
            this.selectMultiple1.Size = new System.Drawing.Size(335, 35);
            this.selectMultiple1.TabIndex = 0;
            // 
            // chart1
            // 
            this.chart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(8, 101);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(914, 407);
            this.chart1.TabIndex = 2;
            this.chart1.Text = "chart1";
            // 
            // FormHistory
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(930, 520);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormHistory";
            this.Text = "历史记录";
            this.Initialize += new System.EventHandler(this.FormHistory_Initialize);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private AntdUI.Button button1;
        private AntdUI.DatePickerRange datePickerRange1;
        private AntdUI.SelectMultiple selectMultiple1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}