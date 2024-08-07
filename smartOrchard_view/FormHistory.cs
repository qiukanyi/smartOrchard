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
using smartOrchard_Model;
using System.Windows.Forms.DataVisualization.Charting;
using Sunny.UI;

namespace smartOrchard_view
{
    public partial class FormHistory : UIPage
    {
        public FormHistory()
        {
            InitializeComponent();
        }

        //窗体加载事件
        private void FormHistory_Initialize(object sender, EventArgs e)
        {
            /* 遍历所有的VariableInfo对象,这里表示作为查询条件的变量，
             * 并将它们添加到名为selectMultiple_Variable的控件中。*/
            VariableInfoBll vtb = new();
            var variableInfos = vtb.FindAll();
            foreach (var variableInfo in variableInfos)
            {
                selectMultiple1.Items.Add(variableInfo);
            }
        }

        //搜索按钮
        private void searchBt_Click(object sender, EventArgs e)
        {
            //获取控件上选择的作为查询条件的变量
            var variables = selectMultiple1.SelectedValue.Cast<VariableInfo>().ToArray();
            var vhb = new VariableHistoryBll();
            var list = new List<VariableHistory>();
            var dateTimes = datePickerRange1.Value;

            //开始遍历所有选中的VariableInfo对象,并获取符合条件的历史记录。
            foreach (var variableInfo in variables)
            {
                if (dateTimes == null)
                {
                    list.AddRange(vhb.FindAll(variableInfo.Code));
                }
                else
                {
                    list.AddRange(vhb.FindAll(variableInfo.Code, dateTimes[0], dateTimes[1]));
                }
            }

            //创建一个字典，用于按变量对历史数据进行分组。
            var datas = new Dictionary<string, List<VariableHistory>>();

            //遍历获取到的历史数据列表。
            foreach (var variableHistory in list)
            {
                if (!datas.TryGetValue(variableHistory.VariableCode, out var histories))
                {
                    datas[variableHistory.VariableCode] = histories = new List<VariableHistory>();
                }
                histories.Add(variableHistory);
            }

            #region 创建系列

            chart1.Series.Clear();
            //设置图表的X轴标签的格式，使其显示为日期时间格式。
            chart1.ChartAreas[0].AxisX.LabelStyle.Format = "yyyy-MM-dd HH:mm:ss";
            var vib = new VariableInfoBll();
            foreach (var kv in datas)
            {
                var variableInfo = vib.Get(kv.Key);
                //设置图标右上角的标签
                var series = new Series(variableInfo.Name);
                //设置系列的X轴数据点的值类型为日期时间。
                series.XValueType = ChartValueType.DateTime;
                //设置系列的图表类型为折线图。
                series.ChartType = SeriesChartType.Line;

                var DATE_FROMAT = "yyyy-MM-dd HH:mm:ss";
                // 使用Sort方法对历史数据列表按照时间升序排序
                kv.Value.Sort((x, y) => DateTime.Compare(x.Time.ToDateTime(DATE_FROMAT), y.Time.ToDateTime(DATE_FROMAT)));
                //遍历排序后的历史数据列表，将每个数据点添加到系列中
                foreach (var variableHistory in kv.Value)
                {
                    series.Points.AddXY(variableHistory.Time.ToDateTime("yyyy-MM-dd HH:mm:ss"), int.Parse(variableHistory.Value));
                }
                chart1.Series.Add(series);
            }
            #endregion
        }
    }
}
