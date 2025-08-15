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
using Sunny.UI;
using AntdUI;
using OpcDemo;

namespace smartOrchard_view.Settings
{
    public partial class FormOpcSetting :UIPage
    {
        public FormOpcSetting()
        {
            InitializeComponent();
        }
        /// <summary>
        /// ip地址
        /// </summary>
        public string Host
        {
            get => input1.Text;
            set => input1.Text = value;
        }
       /// <summary>
       /// 服务列表
       /// </summary>
        public string ProgId
        {
            get => $"{progIdSelect.SelectedValue}";
            set => progIdSelect.SelectedValue = value;
        }
        /// <summary>
        /// 获取标签
        /// </summary>
        public string[] Tags
        {
            get => Properties.Settings.Default.OPC_TAGS?.Split(",") ?? [];
            set
            {
                Properties.Settings.Default.OPC_TAGS = string.Join(",", value);
                Properties.Settings.Default.Save();
            }
        }
        /// <summary>
        /// 刷新ProgId列表
        private void button1_Click(object sender, EventArgs e)
        {
            RefreshProgIds();
        }

        /// <summary>
        /// 刷新服务器列表
        private void RefreshProgIds()
        {
            Task.Run(() =>
            {

                this.Invoke(() =>
                {
                    button1.Loading = true;
                    var servers = OpcHelper.GetServers(Host);
                    progIdSelect.Items.Clear();
                    progIdSelect.Items.AddRange(servers);
                    progIdSelect.SelectedValue = Properties.Settings.Default.OPC_PROGID;
                    button1.Loading = false;
                    progIdSelect.Enabled = true;
                    button2.Enabled = true;
                });
            });
        }

        private void FormOpcSetting_Load(object sender, EventArgs e)
        {
            // 初始化标签
            var tags = Properties.Settings.Default.OPC_TAGS?.Split(",") ?? new string[0];//加载了所有的标签
            // 初始化树
            tree1.CheckedChanged += (o, item, value) =>
            {
                var treeItems = tree1.GetCheckeds();
                treeItems.Add(item);
                Tags = treeItems.Select(x => ((PropertyItem)x.Tag)?.ItemName).ToArray();
            };
          // 检查OPC_HOST是否不为空或仅包含空白字符
          // 如果OPC_HOST存在，则调用RefreshProgIds方法来刷新程序标识
            if (!string.IsNullOrWhiteSpace(Properties.Settings.Default.OPC_HOST))
            {
                RefreshProgIds();
            }
        }
        //连接
        private void button2_Click(object sender, EventArgs e)
        {
            if(tree1.Items.Count==0) OpcHelper.Connected(Host, ProgId);
        }

        /// <summary>
        /// 初始化，不过没用
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormOpcSetting_Initialize(object sender, EventArgs e)
        {
            OpcHelper.OnConnectedChange += connected =>
            {
                if (connected)
                {
                    var propertyItems = OpcHelper.GetNodeTree();
                    this.Invoke(() =>
                    {
                        foreach (var propertyItem in propertyItems)
                        {
                            var treeItem = CreateTreeItem(propertyItem);
                            if (treeItem == null) continue;
                            tree1.Items.Add(treeItem);
                        }

                        tree1.Refresh();
                    });
                }
            };
        }
        /// <summary>
        /// 创建树节点
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private TreeItem CreateTreeItem(PropertyItem item)
        {
            if (item.Name.StartsWith("_")) return null;//去掉开头为下划线的标签，因为默认的标签是自动生成的，有_的，要排除
            var treeItem = new TreeItem(item.Name)
            {
                Tag = item,
                Checked = Tags.Contains(item.ItemName)
            };
            if (!item.Children.Any()) return treeItem;
            foreach (var propertyItem in item.Children)
            {
                var value = CreateTreeItem(propertyItem);
                if (value == null) continue;
                treeItem.Sub.Add(value);
            }
            return treeItem;
        }
        
       //点击节点，会在一旁显示具体信息
        private void tree1_SelectChanged(object sender, MouseEventArgs args, TreeItem item, Rectangle rect)
        {
            if (item?.Tag is PropertyItem { IsLeaf: true } propertyItem)
            {
                nameTb.Text = propertyItem.Name;
                idTb.Text = propertyItem.ItemName;
                pathTb.Text = propertyItem.Path;
                subscribedCb.Checked = item.Checked;
            }
        }

        private void subscribedCb_CheckedChanged(object sender, bool value)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
