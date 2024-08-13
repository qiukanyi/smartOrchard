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
using Massage = AntdUI.Message;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static smartOrchard_BLL.DataReportBll;

namespace smartOrchard_view
{
    public partial class FormDataReport : UIPage
    {
        private DataReportBll datareportbll = new();

        DataReport _dataReport = new();

        public FormDataReport()
        {
            InitializeComponent();
            DataReportChanged += DataReportBll_DataReportChanged;
        }

        #region 订阅
        private void DataReportBll_DataReportChanged(object sender, DataReportChangedEventArgs e)
        {
            // 可以在这里添加代码，以在数据变更时更新UI
            // 例如，重新加载ListView
            listView1.Items.Clear();
            var dataReports = datareportbll.FindAll();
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
        }

        // 窗体关闭时取消订阅事件
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 取消订阅数据变更事件
            DataReportChanged -= DataReportBll_DataReportChanged;
            base.OnFormClosing(e);
        } 
        #endregion

        private void FormDataReport_Initialize(object sender, EventArgs e)
        {
            //绑定表格
            listView1.Items.Clear();
            var dataReports = datareportbll.FindAll();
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
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            #region 绑定饼图
            // 获取第一个选中项
            if (listView1.SelectedItems.Count > 0)
            {
                // 映射字典，用来存储累加后的键值对映射关系
                Dictionary<string, double> propertyToValueSumMap = new Dictionary<string, double>();

                // 遍历所有选中的项
                foreach (ListViewItem selectedItem in listView1.SelectedItems)
                {
                    // 获取选中项的第一个子项的值
                    string firstValue = selectedItem.SubItems[0].Text;

                    // 获取DataReport类型的所有属性
                    List<DataReport> dataReports = datareportbll.Get(firstValue);
                    foreach (var dataReport in dataReports)
                    {
                        var properties = dataReport.GetType().GetProperties();
                        foreach (var property in properties)
                        {
                            if (property.PropertyType == typeof(double?) && property.Name != "Cost" && property.Name != "Revenue" && property.Name != "Profit")
                            {
                                string label = property.Name;
                                double? value = (double?)property.GetValue(dataReport);

                                // 如果属性值为null，则跳过
                                if (value == null) continue;

                                // 累加相同标签的值
                                if (propertyToValueSumMap.ContainsKey(label))
                                {
                                    propertyToValueSumMap[label] += value.Value;
                                }
                                else
                                {
                                    propertyToValueSumMap[label] = value.Value;
                                }
                            }
                        }
                    }
                }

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

                // 映射字典,用来存储中英文映射关系
                Dictionary<string, string> propertyToChineseLabelMap = new
                Dictionary<string, string>
                {
                    {"Fertilizer", "用肥量"},
                    {"Electricity", "耗电量"},
                    {"Water", "用水量"}
                };

                // 为每个累加后的属性值创建一个饼图数据点
                foreach (var entry in propertyToValueSumMap)
                {
                    // 获取属性名和属性值
                    string label = entry.Key; // 用作饼图的标签
                    double value = entry.Value; // 用作饼图的数据点值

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
                // 设置图表的其他属性
                chart1.Titles.Clear();
                chart1.Titles.Add("资源使用量对比");
                // 设置图表标题的字体大小
                foreach (Title title in chart1.Titles)
                {
                    title.Font = new Font("Arial", 20, FontStyle.Bold);
                }
                // 为饼图数据点设置数据标签的字体大小
                foreach (DataPoint point in series.Points)
                {
                    // 设置数据点标签的字体
                    point.Label = point.AxisLabel; // 确保数据点标签显示其轴标签
                    point.Font = new Font("Arial", 15); // 设置字体为Arial，大小为10
                }
            }
            else
            {
                return;
            }
            #endregion
        }

        //保存按钮
        private void button1_Click(object sender, EventArgs e)
        {
            #region 保存
            //处理id不为空的情况
            if (!string.IsNullOrEmpty(idTb.Text))
            {
                _dataReport.Id = long.Parse(idTb.Text);
                _dataReport.Time = timeValue.Value.ToString();

                // 检查并更新非空字段
                if (!string.IsNullOrEmpty(fertilizerTb.Text)) _dataReport.Fertilizer = double.Parse(fertilizerTb.Text);

                if (!string.IsNullOrEmpty(electricityTb.Text)) _dataReport.Electricity = double.Parse(electricityTb.Text);

                if (!string.IsNullOrEmpty(waterTb.Text)) _dataReport.Water = double.Parse(waterTb.Text);

                if (!string.IsNullOrEmpty(costTb.Text)) _dataReport.Cost = double.Parse(costTb.Text);

                if (!string.IsNullOrEmpty(revenueTb.Text)) _dataReport.Revenue = double.Parse(revenueTb.Text);

                bool isSaved = datareportbll.Save(_dataReport);
                if (isSaved)
                {
                    Massage.success(this, "保存成功");
                }
                else
                {
                    Massage.error(this, "保存失败");
                }
            }
            else
            {
                // 处理ID为空的情况，添加新数据
                DataReport newDataReport = new DataReport
                {
                    Time = timeValue.Value.ToString(),
                    Fertilizer = fertilizerTb.Text.ToDouble(),
                    Electricity = electricityTb.Text.ToDouble(),
                    Water = waterTb.Text.ToDouble(),
                    Cost = costTb.Text.ToDouble(),
                    Revenue = revenueTb.Text.ToDouble()
                };
                bool isSaved = datareportbll.Save(newDataReport);
                if (isSaved)
                {
                    Massage.success(this, "保存成功");
                }
                else
                {
                    Massage.error(this, "保存失败");
                }
            } 
            #endregion
        }

        
    }
}
