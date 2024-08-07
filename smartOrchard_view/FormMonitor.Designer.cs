namespace smartOrchard_view
{
    partial class FormMonitor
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.flowPanel1 = new AntdUI.FlowPanel();
            this.checkbox1 = new AntdUI.Checkbox();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.flowPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // flowPanel1
            // 
            this.flowPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.flowPanel1.Controls.Add(this.checkbox1);
            this.flowPanel1.Location = new System.Drawing.Point(12, 25);
            this.flowPanel1.Name = "flowPanel1";
            this.flowPanel1.Size = new System.Drawing.Size(209, 416);
            this.flowPanel1.TabIndex = 1;
            this.flowPanel1.Text = "flowPanel1";
            // 
            // checkbox1
            // 
            this.checkbox1.AutoCheck = true;
            this.checkbox1.Location = new System.Drawing.Point(3, 3);
            this.checkbox1.Name = "checkbox1";
            this.checkbox1.Size = new System.Drawing.Size(168, 38);
            this.checkbox1.TabIndex = 0;
            this.checkbox1.Text = "checkbox1";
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
            this.chart1.Location = new System.Drawing.Point(281, 28);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(477, 395);
            this.chart1.TabIndex = 2;
            this.chart1.Text = "chart1";
            // 
            // FormMonitor
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(789, 453);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.flowPanel1);
            this.Name = "FormMonitor";
            this.Text = "FormMonitor";
            this.Initialize += new System.EventHandler(this.FormMonitor_Initialize);
            this.flowPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.FlowPanel flowPanel1;
        private AntdUI.Checkbox checkbox1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}