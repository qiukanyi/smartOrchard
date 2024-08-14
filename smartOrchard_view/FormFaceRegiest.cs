using HmExtension.Camera;
using HmExtension.Drawing;
using HmExtension.Face;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace smartOrchard_view
{
    public partial class FormFaceRegiest : UIPage 
    {
        public FormFaceRegiest()
        {
            InitializeComponent();
        }

        private void FormFaceRegiest_Load(object sender, EventArgs e)
        {
           
            var cameraNames = CameraHelper.CameraNames;
            selectMultiple1.Items.Clear();
            selectMultiple1.Items.AddRange(cameraNames);
        }

        private void FormFaceRegiest_FormClosed(object sender, FormClosedEventArgs e)
        {
            CameraHelper.CloseCamera();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            
            CameraHelper.OpenCamera(selectMultiple1.TabIndex);
            timer1.Interval = 1000 / 30;
            timer1.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (input1.Text == "")
            {
                AntdUI.Message.error(this, "请输入注册名称!");
            }
            else
            {
                var img = pictureBox1.Image.Clone();
                FaceHelper.RegisterFace((Image)img, input1.Text);
                MessageBox .Show ("注册成功！");
                input1.Text = "";
            }
        }

    
        private async  void button3_Click_1(object sender, EventArgs e)
        {
            var name = await FaceHelper.Match((Image)pictureBox1.Image.Clone());
            if (name == null)
            {
                MessageBox.Show("未注册用户");
                return;
            }
            else
            {
                MessageBox.Show($"识别到：{name}");
            }
        }

        private async  void timer1_Tick(object sender, EventArgs e)
        {
            var bytes = CameraHelper.ReadFame();
            var bitmap = bytes.ToBitmap();
            var faceinfos = await FaceHelper.Detect(bitmap);
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            foreach (var faceInfo in faceinfos)
            {
                var location = faceInfo.Location;
                bitmap.DrawRect(new Rectangle(location.X, location.Y, location.Width, location.Height));
            }
            stopwatch.Stop();
            Text = $"{stopwatch.ElapsedMilliseconds} ms";
            pictureBox1.Image = bitmap;
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            var name = await FaceHelper.Match((Image)pictureBox1.Image.Clone());
            FaceHelper.RemoveFace(name);
            MessageBox .Show ("注销成功！");
        }
    }
    }

