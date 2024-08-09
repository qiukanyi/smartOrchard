using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure.Design;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AntdUI;
using smartOrchard_DAL;
using Sunny.UI;
using ContextMenuStrip = System.Windows.Forms.ContextMenuStrip;



namespace smartOrchard_view
{
    public partial class FormFeedback : UIPage
    {
        private List<string> imagePaths = new List<string>(); // 在类的顶部声明 imagePaths  
        private ContextMenuStrip contextMenu; 
        public FormFeedback()
        {
            InitializeComponent();
            // 设置一个FlowLayoutPanel来放置多个图片  
            // 初始化上下文菜单  
            contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("删除", null, DeleteImage);

            flowLayoutPanel1.AutoScroll = true; // 开启滚动条  
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "选择多张图片",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                imagePaths.Clear();
                //flowLayoutPanel1.Controls.Clear(); // 清空已显示的图片  
                imagePaths.AddRange(openFileDialog.FileNames);

                foreach (var path in imagePaths)
                {
                    PictureBox pictureBox = new PictureBox
                    {
                        Image = new Bitmap(path),
                        SizeMode = PictureBoxSizeMode.Zoom, // 设置SizeMode  
                        Width = 100, // 设置每个图片的宽度  
                        Height = 100 // 设置每个图片的高度  
                    };

                    // 右键单击事件  
                    pictureBox.MouseDown += (s, ev) =>
                    {
                        if (ev.Button == MouseButtons.Right) // 检查右键单击  
                        {
                            contextMenu.Tag = pictureBox;  // 记录当前 PictureBox  
                            contextMenu.Show(pictureBox, ev.Location); // 显示上下文菜单  
                        }
                    };
                    flowLayoutPanel1.Controls.Add(pictureBox); // 将每个PictureBox添加到FlowLayoutPanel   
                }
            }
        }

        private void DeleteImage(object sender, EventArgs e)
        {
            var pictureBox = contextMenu.Tag as PictureBox;

            if (pictureBox != null)
            {
                // 从 FlowLayoutPanel 中删除 PictureBox  
                flowLayoutPanel1.Controls.Remove(pictureBox);

                // 使用 Tag 而不是 IndexOf 方法  
                string path = pictureBox.Tag as string;

                // 移除对应的图像路径  
                if (imagePaths.Contains(path))
                {
                    imagePaths.Remove(path);
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(input1.Text))
            {
                // 显示错误消息  
                MessageBox.Show("具体问题不能为空，请提供有效值。", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // 终止后续逻辑（如果有的话）  
                return;
            }
            else
            {
                
            }
        }
    }
}

