namespace smartOrchard_view
{
    partial class FormDataReport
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.timeValue = new System.Windows.Forms.DateTimePicker();
            this.idTb = new AntdUI.Input();
            this.fertilizerTb = new AntdUI.Input();
            this.button1 = new AntdUI.Button();
            this.pesticideTb = new AntdUI.Input();
            this.waterTb = new AntdUI.Input();
            this.electricityTb = new AntdUI.Input();
            this.costTb = new AntdUI.Input();
            this.revenueTb = new AntdUI.Input();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox1.Controls.Add(this.timeValue);
            this.groupBox1.Controls.Add(this.idTb);
            this.groupBox1.Controls.Add(this.fertilizerTb);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.pesticideTb);
            this.groupBox1.Controls.Add(this.waterTb);
            this.groupBox1.Controls.Add(this.electricityTb);
            this.groupBox1.Controls.Add(this.costTb);
            this.groupBox1.Controls.Add(this.revenueTb);
            this.groupBox1.Location = new System.Drawing.Point(574, 284);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(637, 390);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "数据填报";
            // 
            // timeValue
            // 
            this.timeValue.Location = new System.Drawing.Point(35, 92);
            this.timeValue.Name = "timeValue";
            this.timeValue.Size = new System.Drawing.Size(580, 30);
            this.timeValue.TabIndex = 4;
            // 
            // idTb
            // 
            this.idTb.Location = new System.Drawing.Point(27, 31);
            this.idTb.Name = "idTb";
            this.idTb.PlaceholderText = "需要修改数据时，请输入对应编号，否则不填";
            this.idTb.PrefixText = "编号：";
            this.idTb.Size = new System.Drawing.Size(588, 50);
            this.idTb.TabIndex = 1;
            // 
            // fertilizerTb
            // 
            this.fertilizerTb.Location = new System.Drawing.Point(27, 133);
            this.fertilizerTb.Name = "fertilizerTb";
            this.fertilizerTb.PrefixText = "肥料支出：";
            this.fertilizerTb.Size = new System.Drawing.Size(291, 50);
            this.fertilizerTb.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(27, 314);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(588, 50);
            this.button1.TabIndex = 3;
            this.button1.Text = "保存";
            this.button1.Type = AntdUI.TTypeMini.Primary;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pesticideTb
            // 
            this.pesticideTb.Location = new System.Drawing.Point(324, 194);
            this.pesticideTb.Name = "pesticideTb";
            this.pesticideTb.PrefixText = "农药支出：";
            this.pesticideTb.Size = new System.Drawing.Size(291, 50);
            this.pesticideTb.TabIndex = 1;
            // 
            // waterTb
            // 
            this.waterTb.Location = new System.Drawing.Point(27, 194);
            this.waterTb.Name = "waterTb";
            this.waterTb.PrefixText = "水费支出：";
            this.waterTb.Size = new System.Drawing.Size(291, 50);
            this.waterTb.TabIndex = 1;
            // 
            // electricityTb
            // 
            this.electricityTb.Location = new System.Drawing.Point(324, 133);
            this.electricityTb.Name = "electricityTb";
            this.electricityTb.PrefixText = "电费支出：";
            this.electricityTb.Size = new System.Drawing.Size(291, 50);
            this.electricityTb.TabIndex = 1;
            // 
            // costTb
            // 
            this.costTb.Location = new System.Drawing.Point(27, 255);
            this.costTb.Name = "costTb";
            this.costTb.PrefixText = "成本：";
            this.costTb.Size = new System.Drawing.Size(291, 50);
            this.costTb.TabIndex = 1;
            // 
            // revenueTb
            // 
            this.revenueTb.Location = new System.Drawing.Point(324, 255);
            this.revenueTb.Name = "revenueTb";
            this.revenueTb.PrefixText = "营收：";
            this.revenueTb.Size = new System.Drawing.Size(291, 50);
            this.revenueTb.TabIndex = 1;
            // 
            // chart1
            // 
            this.chart1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            chartArea6.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea6);
            legend6.Name = "Legend1";
            this.chart1.Legends.Add(legend6);
            this.chart1.Location = new System.Drawing.Point(35, 329);
            this.chart1.Name = "chart1";
            series6.ChartArea = "ChartArea1";
            series6.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series6.Legend = "Legend1";
            series6.Name = "Series1";
            this.chart1.Series.Add(series6);
            this.chart1.Size = new System.Drawing.Size(478, 345);
            this.chart1.TabIndex = 7;
            this.chart1.Text = "chart1";
            // 
            // listView1
            // 
            this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader9,
            this.columnHeader10,
            this.columnHeader11,
            this.columnHeader12});
            this.listView1.Font = new System.Drawing.Font("宋体", 16F);
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 12);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(1453, 256);
            this.listView1.TabIndex = 9;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "编号";
            this.columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "时间";
            this.columnHeader2.Width = 300;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "肥料（万）";
            this.columnHeader3.Width = 150;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "电费（万）";
            this.columnHeader4.Width = 150;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "水费（万）";
            this.columnHeader5.Width = 150;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "农药（万）";
            this.columnHeader9.Width = 150;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "成本（万）";
            this.columnHeader10.Width = 150;
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "营收（万）";
            this.columnHeader11.Width = 150;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "利润（万）";
            this.columnHeader12.Width = 150;
            // 
            // FormDataReport
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1486, 694);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.chart1);
            this.Name = "FormDataReport";
            this.Text = "数据报表";
            this.Initialize += new System.EventHandler(this.FormDataReport_Initialize);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private AntdUI.Input fertilizerTb;
        private AntdUI.Button button1;
        private AntdUI.Input electricityTb;
        private AntdUI.Input costTb;
        private AntdUI.Input revenueTb;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private AntdUI.Input idTb;
        private System.Windows.Forms.DateTimePicker timeValue;
        private AntdUI.Input waterTb;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private AntdUI.Input pesticideTb;
    }
}