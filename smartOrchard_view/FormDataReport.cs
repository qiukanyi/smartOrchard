using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using smartOrchard_BLL;
using System.Web.UI.WebControls;
using ListViewItem = System.Windows.Forms.ListViewItem;
using System.Windows.Forms.DataVisualization.Charting;
using smartOrchard_Model;

namespace smartOrchard_view
{
    public partial class FormDataReport : UIPage
    {
        private DataReportBll datareportbll = new();

        public FormDataReport()
        {
            InitializeComponent();
        }

        private void FormDataReport_Initialize(object sender, EventArgs e)
        {
            var dataReports = datareportbll.FindAll();

            #region 绑定表格
            foreach (var dataReport in dataReports)
            {
                dataReport.Profit = dataReport.Revenue - dataReport.Cost;

                var listViewItem = new ListViewItem(new string[]
                 {
                    dataReport.Id.ToString(),
                    dataReport.Time.ToString(),
                    dataReport.Fertilizer.ToString(),
                    dataReport.Electricity.ToString(),
                    dataReport.Water.ToString(),
                    dataReport.Cost.ToString(),
                    dataReport.Revenue.ToString(),
                    dataReport.Profit.ToString()
                 });
                listView1.Items.Insert(0, listViewItem);
            }
            #endregion
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            #region 绑定图表
            // 获取第一个选中项
            if (listView1.SelectedItems.Count > 0)
            {
                // 映射字典
                Dictionary<string, string> propertyToChineseLabelMap = new 
                Dictionary<string, string>
                {
                    {"Fertilizer", "用肥量"},
                    {"Electricity", "耗电量"},
                    {"Water", "用水量"}
                };

                ListViewItem selectedItem = listView1.SelectedItems[0];
                // 获取选中项的第一个子项的值
                string firstValue = selectedItem.SubItems[0].Text;

                List<DataReport> dataReports = datareportbll.Get(firstValue);

                // 清空现有图表区域和系列
                chart1.Series.Clear();
                chart1.ChartAreas.Clear();
                chart1.Legends.Clear(); // 清空现有图例

                // 创建一个新的图表区域
                ChartArea chartArea = new ChartArea();
                chart1.ChartAreas.Add(chartArea);

                // 创建一个新的Series
                Series series = new Series("资源类型");
                series.ChartType = SeriesChartType.Pie; // 设置为饼图类型
                chart1.Series.Add(series);

                // 遍历所有数据报告
                foreach (var dataReport in dataReports)
                {
                    // 获取DataReport类型的所有属性
                    var properties = dataReport.GetType().GetProperties();

                    // 为每个属性创建一个饼图数据点
                    foreach (var property in properties)
                    {
                        if (property.PropertyType == typeof(double?) && property.Name != "Cost" && property.Name != "Revenue" && property.Name != "Profit")
                        {
                            // 获取属性名和属性值
                            string label = property.Name; // 用作饼图的标签S
                            double value = (double)property.GetValue(dataReport); // 用作饼图的数据点值

                            // 在映射字典中查找中文标签
                            if (propertyToChineseLabelMap.TryGetValue(label, out string chineseLabel))
                            {
                                // 使用中文标签添加数据点
                                series.Points.AddXY(chineseLabel, value);
                            }
                            else
                            {
                                // 如果没有找到映射，可以选择使用原始英文标签或其他默认标签
                                series.Points.AddXY(label, value);
                            }
                        }
                    }
                }
                // 设置图表的其他属性
                chart1.Titles.Clear();
                chart1.Titles.Add("资源使用量对比");
            }
            else
            {
                return;
            }
            #endregion
        }







    }
}
