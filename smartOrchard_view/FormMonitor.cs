using GodSharp.Opc.Da;
using OpcDemo;
using smartOrchard_BLL;
using smartOrchard_Model;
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
using System.Windows.Forms.DataVisualization.Charting;
namespace smartOrchard_view
{
    public partial class FormMonitor : UIPage
    {
        public FormMonitor()
        {
            InitializeComponent();
        }

        private void FormMonitor_Initialize(object sender, EventArgs e)
        {
            VariableTagsMappingBll vtmb = new();
            VariableInfoBll vtb = new();
            var mappings = vtmb.FindAll();
            flowPanel1.Controls.Clear();
            foreach (var variableTagsMapping in mappings)
            {
                if (variableTagsMapping.TagId?.Any() ?? false)
                {
                    //根据Tagid从OpcHelper.Properties中获取对应的属性项
                    var propertyItem = OpcHelper.Properties[variableTagsMapping.TagId];
                    if (propertyItem.IsSubscribed && variableTagsMapping.TagType == TagType.REGISTER)
                    {
                        var variableInfo = vtb.Get(variableTagsMapping.VariableCode);
                        var cb = new CheckBox()
                        {
                            Text = variableInfo.Name,
                            Tag = propertyItem,
                            Width = flowPanel1.Width - 10
                        };
                        this.Invoke (() => 
                        { 
                            cb.CheckedChanged += CbOnCheckedChanged; // 为 CheckBox 的 CheckedChanged 事件添加处理函数
                            flowPanel1.Controls.Add(cb);// 将 CheckBox 添加到 flowPanel1 中
                        });
                       
                    }
                }
            }

            flowPanel1.Refresh();//有新的控件要添加的话就会添加进来

            chart1.ChartAreas[0].AxisX.LabelStyle.Format = "yyyy-MM-dd HH:mm:ss";//设置x轴的标签格式
           chart1.Series.Clear();//清空原数据
           _series.Clear();//清空_series列表
        }

        //
        private void OnValueChangedHandler(TagValue oldValue, TagValue newValue)
        {
            this.Invoke(() =>
            {
                var itemName = newValue.ItemName;
                if (_series.TryGetValue(itemName, out var series))
                {
                    series.XValueType = ChartValueType.DateTime;
                    series.Points.AddXY(newValue.Timestamp ?? DateTime.Now, newValue.Value);//？？合并运算符，Timestamp是opcsharp自带的//设置数据点，newValue.Value为y轴的数据
                }
            });
        }

        private Dictionary<string, Series> _series = new();//Series是图表的对象


        void CbOnCheckedChanged(object o, EventArgs eventArgs)
        {
            if (o is CheckBox cb)
            {
                if (cb.Checked)
                {
                    if (cb.Tag is PropertyItem propertyItem)
                    {
                        _series[propertyItem.ItemName] = new Series(cb.Text)
                        {
                            ChartType = SeriesChartType.FastLine,
                            Tag = cb.Tag
                        };
                        chart1.Series.Add(_series[propertyItem.ItemName]);
                        propertyItem.OnValueChange += OnValueChangedHandler;
                    }
                }
                else
                {
                    var indexOf = chart1.Series.IndexOf(cb.Text);
                    if (indexOf >= 0)
                    {
                        if (chart1.Series[indexOf].Tag is PropertyItem item)
                        {
                            item.OnValueChange -= OnValueChangedHandler;
                        }
                        chart1.Series.RemoveAt(indexOf);
                    }
                }
            }
            else
            {

            }
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}
