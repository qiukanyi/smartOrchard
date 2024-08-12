using HmExtension.Camera;
using HmExtension.Drawing;
using HmExtension.Face;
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
    public partial class FormFace : Form
    {
        public FormFace()
        {
            InitializeComponent();
        }

        private void FormFace_Load(object sender, EventArgs e)
        {
            var cameraNames = CameraHelper.CameraNames;
            selectMultiple1.Items.Clear();
            selectMultiple1.Items.AddRange(cameraNames);
        }

        private void FormFace_FormClosed(object sender, FormClosedEventArgs e)
        {
            CameraHelper.CloseCamera();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CameraHelper.OpenCamera(selectMultiple1.TabIndex);
            timer1.Interval = 1000 / 30;
            timer1.Start();
        }

     
        

        private async void button3_Click(object sender, EventArgs e)
        {
            var name = await FaceHelper.Match((Image)pictureBox1.Image.Clone());





            if (name != null)
            {
                MessageBox.Show($"识别到：{name}");
                WindowManager.Toggle(this, nameof(FormMP4Play));
                timer1.Stop();
                CameraHelper.CloseCamera();
            }
            else
            {
                MessageBox.Show($"用户未注册");
            }



        }

        private async void timer1_Tick(object sender, EventArgs e)
        {
            var bytes = CameraHelper.ReadFame();
            var bitmap = bytes.ToBitmap();
            var faceinfos = await  FaceHelper.Detect(bitmap);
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

        private void FormFace_Leave(object sender, EventArgs e)
        {
            CameraHelper.CloseCamera();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            WindowManager.Toggle(this, nameof(FormLogin));
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("是否确认退出?", "温馨提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                Application.Exit();
            }
        }
    }
}
