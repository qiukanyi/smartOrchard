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

namespace smartOrchard_view
{
    public partial class FormAlarm : UIPage
    {

        private AlarmHistoryBll _bll = new AlarmHistoryBll();

        public FormAlarm()
        {
            InitializeComponent();
        }
        private void AddAlarm(AlarmHistory history)
        {
            var content = "";
            var type = "";
            switch (history.AlarmType)
            {
                case AlarmType.HighLimit:
                    type = "高限报警";
                    content = $"[{history.VariableCode}]触发高限报警[{history.AlarmValue}]";
                    break;
                case AlarmType.HighHighLimit:
                    content = $"[{history.VariableCode}]触发高高限报警[{history.AlarmValue}]";
                    type = "高高限报警";
                    break;
                case AlarmType.LowLimit:
                    content = $"[{history.VariableCode}]触发低限报警[{history.AlarmValue}]";
                    type = "低限报警";
                    break;
                case AlarmType.LowLowLimit:
                    content = $"[{history.VariableCode}]触发低低限报警[{history.AlarmValue}]";
                    type = "低低限报警";
                    break;
            }

            var listViewItem = new ListViewItem(new string[]
                {
                    type,history.AlarmTime, content
                })
            { ImageKey = history.AlarmType.ToString() };
            listView1.Items.Insert(0, listViewItem);
            listView2.Items.Insert(0, listViewItem.Clone() as ListViewItem);

            // 检查listView1的item数量，如果超过5条则删除最早一条
            if (listView1.Items.Count > 5)
            {
                listView1.Items.RemoveAt(5);
            }
        }


        private void FormAlarm_Initialize(object sender, EventArgs e)
        {
            var alarmHistories = _bll.GetAlarmHistory();
            alarmHistories.Reverse();//倒序
            foreach (var alarmHistory in alarmHistories)
            {
                AddAlarm(alarmHistory);
            }
        }

        private void FormAlarm_Load(object sender, EventArgs e)
        {
            //注册窗口
            WindowManager.ListenerParameter("alarm", "addAlarm", param =>
            {
                if (param is AlarmHistory history)
                {
                    this.Invoke(() =>
                    {
                        AddAlarm(history);
                    });
                }
                return null;
            });

            var images = new ImageList();
            images.Images.Add(AlarmType.HighLimit.ToString(), Properties.Resources.info);
            images.Images.Add(AlarmType.HighHighLimit.ToString(), Properties.Resources.Close);
            images.Images.Add(AlarmType.LowLimit.ToString(), Properties.Resources.info);
            images.Images.Add(AlarmType.LowLowLimit.ToString(), Properties.Resources.Close);

            listView1.SmallImageList = images;
            listView2.SmallImageList = images;
        }

        private void divider1_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
