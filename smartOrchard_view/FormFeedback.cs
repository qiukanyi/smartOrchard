using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure.Design;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AntdUI;
using smartOrchard_BLL;
using smartOrchard_BLL.smartOrchard_BLL;
using smartOrchard_BLL.smartOrchard_BLL.smartOrchard_BLL;
using smartOrchard_DAL;
using smartOrchard_Model;
using Sunny.UI;
using ContextMenuStrip = System.Windows.Forms.ContextMenuStrip;



namespace smartOrchard_view
{
    public partial class FormFeedback : UIPage
    {
        private FeedbackBll feedbackBll; // 业务逻辑层的实例

        private List<string> imagePaths = new List<string>(); // 在类的顶部声明 imagePaths  
        private ContextMenuStrip contextMenu;
        public FormFeedback()
        {
            feedbackBll = new FeedbackBll();// 实例化业务逻辑层  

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
        // 保存图像到指定目录并返回其文件路径  
        private string SaveImage(Image img)
        {
            if (img == null) // 检查图像是否为空  
                return string.Empty; // 如果为空，返回空字符串  

            string directory = "your_image_directory"; // 确保替换为实际路径  
            if (!Directory.Exists(directory)) // 检查目录是否存在  
            {
                Directory.CreateDirectory(directory); // 如果不存在，则创建目录  
            }

            string filePath = Path.Combine(directory, Guid.NewGuid() + ".png"); // 创建唯一文件名  

            try
            {
                img.Save(filePath); // 保存图像到指定路径  
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存图像时发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty; // 返回空字符串以指示失败  
            }

            return filePath; // 返回文件路径   
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(input1.Text))
            {
                // 显示错误消息  
                MessageBox.Show("具体问题不能为空，请提供有效值。", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string userQuestion = input1.Text; // 获取用户输入的问题  
                List<string> imagePaths = new List<string>(); // 存储图像路径的列表  

                // 遍历 flowLayoutPanel1 中的控件，查找 PictureBox 并保存其图像路径  
                foreach (Control control in flowLayoutPanel1.Controls)
                {
                    if (control is PictureBox pictureBox) // 判断是否为 PictureBox  
                    {
                        string imagePath = SaveImage(pictureBox.Image); // 保存图像并获取路径  
                        if (!string.IsNullOrEmpty(imagePath)) // 确保路径有效  
                        {
                            imagePaths.Add(imagePath); // 将图像路径添加到列表  
                        }
                    }
                }
                // 将用户问题和所有图像路径转换为字符串（如果需要，可以自定义格式）  
                string images = string.Join(";", imagePaths);

                feedbackBll.SubmitFeedback(userQuestion, images); // 提交反馈  
                MessageBox.Show("反馈已提交!"); // 显示提交成功的消息  
            }
        }

    }
}


