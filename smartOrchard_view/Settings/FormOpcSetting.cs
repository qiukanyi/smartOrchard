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
        public string Host
        {
            get => input1.Text;
            set => input1.Text = value;
        }
        public string ProgId
        {
            get => $"{progIdSelect.SelectedValue}";
            set => progIdSelect.SelectedValue = value;
        }
        public string[] Tags
        {
            get => Properties.Settings.Default.OPC_TAGS?.Split(",") ?? [];
            set
            {
                Properties.Settings.Default.OPC_TAGS = string.Join(",", value);
                Properties.Settings.Default.Save();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            RefreshProgIds();
        }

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
            var tags = Properties.Settings.Default.OPC_TAGS?.Split(",") ?? new string[0];
            tree1.CheckedChanged += (o, item, value) =>
            {
                var treeItems = tree1.GetCheckeds();
                treeItems.Add(item);
                Tags = treeItems.Select(x => ((PropertyItem)x.Tag)?.ItemName).ToArray();
            };
            if (!string.IsNullOrWhiteSpace(Properties.Settings.Default.OPC_HOST))
            {
                RefreshProgIds();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(tree1.Items.Count==0) OpcHelper.Connected(Host, ProgId);
        }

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

        private TreeItem CreateTreeItem(PropertyItem item)
        {
            if (item.Name.StartsWith("_")) return null;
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
