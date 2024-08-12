using AxWMPLib;
using smartOrchard_view.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smartOrchard_view
{
    public partial class FormMP4Play : Form
    {
        public FormMP4Play()
        {
            InitializeComponent();
        }
        
        private void FormMP4Play_Load(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.uiMode = "none"; // 隐藏所有控制按钮  
       
            axWindowsMediaPlayer1.URL = "\\D:\\作业\\开头视频 (2).mp4"; ;//视频URL

            axWindowsMediaPlayer1.settings.autoStart = true;  // 自动开始播放  

            //axWindowsMediaPlayer1.fullScreen = true;  // 设置为全屏  
            axWindowsMediaPlayer1.Ctlcontrols.play();//播放视频
            WindowManager.Toggle(this, nameof(FormMain));

        }

        private void axWindowsMediaPlayer1_ClickEvent_1(object sender, _WMPOCXEvents_ClickEvent e)
        {
           WindowManager.Toggle(this, nameof(FormMain));
        }
    }
}
