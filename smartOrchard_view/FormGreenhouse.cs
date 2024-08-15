using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AntdUI;
using HmExtension.Commons.Extensions;
using smartOrchard_BLL;
using smartOrchard_view.Models;
using smartOrchard_view.Properties;
using smartOrchard_view.Settings;
using Sunny;
using Sunny.UI;

namespace smartOrchard_view;

public delegate void SetLabel();
public partial class FormGreenhouse : UIPage
{
    public FormGreenhouse()
    {
        InitializeComponent();
    }

    private void FormGreenhouse_Initialize(object sender, EventArgs e)
    {
        
    }

    private void 湿度ToolStripMenuItem_Click(object sender, EventArgs e)
    {
        //// 获取当前选中的代码
        //var code = $"{湿度ToolStripMenuItem.Tag}";
        //// 创建一个变量信息操作类
        //var variableInfoBll = new VariableInfoBll();
        //// 根据代码获取变量信息
        //var variableInfo = variableInfoBll.Get(code);
        //// 显示设置页面
        //var form = WindowManager.Show(nameof(FormHumSetting));
        ////FormTemSetting form = new FormTemSetting();
        //// 将变量信息传递给设置页面
        //form.SetParameter("variable", variableInfo);
        ToolClass.CurrentHumidity = Convert.ToDouble(EnviromentHumTB.Text);
        FormHumSetting form = new FormHumSetting();
        form.setHum += this.HumChange;
        form.Show();
    }







    private void 温度调节ToolStripMenuItem_Click(object sender, EventArgs e)
    {
        //// 获取当前选中的代码
        //var code = $"{温度调节ToolStripMenuItem.Tag}";
        //// 创建一个变量信息操作类
        //var variableInfoBll = new VariableInfoBll();
        //// 根据代码获取变量信息
        //var variableInfo = variableInfoBll.Get(code);
        //// 显示设置页面
        //var form = WindowManager.Show(nameof(FormTemSetting));
        ////FormTemSetting form = new FormTemSetting();
        //// 将变量信息传递给设置页面
        //form.SetParameter("variable", variableInfo);
        ToolClass.CurrentTemperature = Convert.ToDouble(EnviromentTemTB.Text);
        FormTemSetting form = new FormTemSetting();
        form.setTem += this.TemChange;
        form.Show();


    }

    private void 二氧化碳浓度调节ToolStripMenuItem_Click(object sender, EventArgs e)
    {
        //var code = $"{二氧化碳浓度调节ToolStripMenuItem.Tag}";
        //var variableInfoBll = new VariableInfoBll();
        //var variableInfo = variableInfoBll.Get(code);
        //var form = WindowManager.Show(nameof(FormCO2Setting));
        //form.SetParameter("variable", variableInfo);
        ToolClass.CurrentCO2 = Convert.ToDouble(CO2_concentrationTb.Text);
        FormCO2Setting form = new FormCO2Setting();
        form.setCO2 += CO2Change;
        form.Show();
    }

    private void 光照调节ToolStripMenuItem_Click(object sender, EventArgs e)
    {
        //var code = $"{光照调节ToolStripMenuItem.Tag}";
        //var variableInfoBll = new VariableInfoBll();
        //var variableInfo = variableInfoBll.Get(code);
        //var form = WindowManager.Show(nameof(FormCO2Setting));
        //form.SetParameter("variable", variableInfo);
        ToolClass.CurrentLight = Convert.ToDouble(EnviromentlightTb.Text);
        FormLightSetting form = new FormLightSetting();
        form.setLight += LightChange;
        form.Show();
    }

    private void toolStripMenuItem1_Click(object sender, EventArgs e)
    {
        var code = $"{contextMenuStrip4.SourceControl.Tag}";
        var variableInfoBll = new VariableInfoBll();
        var variableInfo = variableInfoBll.Get(code);
        var form = WindowManager.Show(nameof(FormVariableMapping));
        form.SetParameter("variable", variableInfo);
    }

    

    private void FormGreenhouse_Load(object sender, EventArgs e)
    {
        //初始化开关
        CombinedContext.InitValve(
            new Valve(1, valve4, Resources.阀门打开, Resources.阀门关闭),
            new Valve(2, valve5, Resources.阀门打开, Resources.阀门关闭),
            new Valve(3, valve_Dp, Resources.阀门打开, Resources.阀门关闭)
            );

        //初始化环境信息
        CombinedContext.InitEnvironment(new EnvironmentInfo2(EnviromentHumTB, CO2_concentrationTb, EnviromentlightTb, EnviromentTemTB));
    }

    private bool temIsCountingDown = false; // 是否正在计时
    TimeSpan temRemainingTime;
    private bool humIsCountingDown = false;
    TimeSpan humRemainingTime;
    private bool co2IsCountingDown = false;
    TimeSpan co2RemainingTime;
    private bool lightIsCountingDown = false;
    TimeSpan lightRemainingTime;
    /// <summary>
    /// 温度调节
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void timer1_Tick(object sender, EventArgs e)
    {
        if (!temIsCountingDown) return;
        temRemainingTime = temRemainingTime.Subtract(TimeSpan.FromSeconds(1)); // 更新剩余时间
        if (temRemainingTime.TotalSeconds <= 0)
        {
            temIsCountingDown = false;
            MessageBox.Show("Time's up!");
            label2.Text = "";
            //
            label12.Text = "关闭";
            label12.BackColor = Color.Red;
            // 时间到了，停止计时器
            timer1.Stop();
        }
        this.label2.Text = temRemainingTime.ToString(@"hh\:mm\:ss"); ; // 更新计时器标签

    }

  

    public void TemChange()
    {
        string min = ToolClass.TemperatureMaintainTime.ToString();
        TimeSpan ts = new TimeSpan(0, Convert.ToInt32(min), 0);
        label2.Text = ts.Hours.ToString() + ":" + ts.Minutes.ToString() + ":" + ts.Seconds.ToString();
        temRemainingTime = ts;

        Task.Run(() =>
        {
            while (true)
            {
                if (EnviromentTemTB.Text == ToolClass.TargetTemperature.ToString())
                {
                    break;
                }
            }
            this.Invoke(() =>
            {
                temIsCountingDown = true;
                label12.Text = "打开";
                label12.BackColor = Color.Lime;
                timer1.Start();
            });
        });
    
    }

    private void timer2_Tick(object sender, EventArgs e)
    {
        if (!humIsCountingDown) return;
        humRemainingTime = humRemainingTime.Subtract(TimeSpan.FromSeconds(1)); // 更新剩余时间
        if (humRemainingTime.TotalSeconds <= 0)
        {
            humIsCountingDown = false;
            MessageBox.Show("Time's up!");
            label2.Text = "";
            //
            label12.Text = "关闭";
            label12.BackColor = Color.Red;
            // 时间到了，停止计时器
            timer1.Stop();
        }
        this.label11.Text = humRemainingTime.ToString(@"hh\:mm\:ss"); ; // 更新计时器标签
    }

    public void HumChange()
    {
        string min = ToolClass.HumidityMaintainTime.ToString();
        TimeSpan ts = new TimeSpan(0, Convert.ToInt32(min), 0);
        label11.Text = ts.Hours.ToString() + ":" + ts.Minutes.ToString() + ":" + ts.Seconds.ToString();
        humRemainingTime = ts;

        Task.Run(() =>
        {
            while (true)
            {
                if (EnviromentHumTB.Text == ToolClass.TargetHumidity.ToString())
                {
                    break;
                }
            }
            this.Invoke(() =>
            {
                humIsCountingDown = true;
                label13.Text = "打开";
                label13.BackColor = Color.Lime;
                timer2.Start();
            });
        });
    }

    private void timer3_Tick(object sender, EventArgs e)
    {
        if (!lightIsCountingDown) return;
        lightRemainingTime = lightRemainingTime.Subtract(TimeSpan.FromSeconds(1)); // 更新剩余时间
        if (lightRemainingTime.TotalSeconds <= 0)
        {
            lightIsCountingDown = false;
            MessageBox.Show("Time's up!");
            label16.Text = "";
            //
            label14.Text = "关闭";
            label14.BackColor = Color.Red;
            // 时间到了，停止计时器
            timer3.Stop();
        }
        this.label16.Text = lightRemainingTime.ToString(@"hh\:mm\:ss"); // 更新计时器标签
    }

    public void LightChange()
    {
        string min = ToolClass.LightMaintainTime.ToString();
        TimeSpan ts = new TimeSpan(0, Convert.ToInt32(min), 0);
        label16.Text = ts.Hours.ToString() + ":" + ts.Minutes.ToString() + ":" + ts.Seconds.ToString();
        lightRemainingTime = ts;

        Task.Run(() =>
        {
            while (true)
            {
                if (EnviromentlightTb.Text == ToolClass.TargetTemperature.ToString())
                {
                    break;
                }
            }
            this.Invoke(() =>
            {
                lightIsCountingDown = true;
                label14.Text = "打开";
                label14.BackColor = Color.Lime;
                timer3.Start();
            });
        });
    }

    private void timer4_Tick(object sender, EventArgs e)
    {
        if (!co2IsCountingDown) return;
        co2RemainingTime = co2RemainingTime.Subtract(TimeSpan.FromSeconds(1)); // 更新剩余时间
        if (co2RemainingTime.TotalSeconds <= 0)
        {
            co2IsCountingDown = false;
            MessageBox.Show("Time's up!");
            label15.Text = "";
            //
            label13.Text = "关闭";
            label13.BackColor = Color.Red;
            // 时间到了，停止计时器
            timer4.Stop();
        }
        this.label15.Text = co2RemainingTime.ToString(@"hh\:mm\:ss"); // 更新计时器标签
    }
    public void CO2Change()
    {
        string min = ToolClass.CO2MaintainTime.ToString();
        TimeSpan ts = new TimeSpan(0, Convert.ToInt32(min), 0);
        label15.Text = ts.Hours.ToString() + ":" + ts.Minutes.ToString() + ":" + ts.Seconds.ToString();
        co2RemainingTime = ts;

        Task.Run(() =>
        {
            while (true)
            {
                if (CO2_concentrationTb.Text == ToolClass.TargetCO2.ToString())
                {
                    break;
                }
            }
            this.Invoke(() =>
            {
                co2IsCountingDown = true;
                label13.Text = "打开";
                label13.BackColor = Color.Lime;
                timer4.Start();
            });
        });
    }





    private void 映射配置ToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var code = $"{contextMenuStrip1.SourceControl.Tag}";
        var variableInfoBll = new VariableInfoBll();
        var variableInfo = variableInfoBll.Get(code);
        var form = WindowManager.Show(nameof(FormVariableMapping));
        form.SetParameter("variable", variableInfo);
    }

    private void 上下限设置ToolStripMenuItem_Click(object sender, EventArgs e)
    {
        var code = $"{contextMenuStrip1.SourceControl.Tag}";
        var variableInfoBll = new VariableInfoBll();
        var variableInfo = variableInfoBll.Get(code);
        var form = WindowManager.Show(nameof(FormLimitSetting));
        form.SetParameter("variable", variableInfo);
    }

    private void 映射配置ToolStripMenuItem2_Click(object sender, EventArgs e)
    {
        var code = $"{contextMenuStrip2.SourceControl.Tag}";
        var variableInfoBll = new VariableInfoBll();
        var variableInfo = variableInfoBll.Get(code);
        var form = WindowManager.Show(nameof(FormVariableMapping));
        form.SetParameter("variable", variableInfo);
    }

    private void 上下限设置ToolStripMenuItem1_Click(object sender, EventArgs e)
    {
        var code = $"{contextMenuStrip2.SourceControl.Tag}";
        var variableInfoBll = new VariableInfoBll();
        var variableInfo = variableInfoBll.Get(code);
        var form = WindowManager.Show(nameof(FormLimitSetting));
        form.SetParameter("variable", variableInfo);
    }

    private void 上下限设置ToolStripMenuItem2_Click(object sender, EventArgs e)
    {
        var code = $"{contextMenuStrip3.SourceControl.Tag}";
        var variableInfoBll = new VariableInfoBll();
        var variableInfo = variableInfoBll.Get(code);
        var form = WindowManager.Show(nameof(FormLimitSetting));
        form.SetParameter("variable", variableInfo);
    }

    private void 映射配置ToolStripMenuItem3_Click(object sender, EventArgs e)
    {
        var code = $"{contextMenuStrip3.SourceControl.Tag}";
        var variableInfoBll = new VariableInfoBll();
        var variableInfo = variableInfoBll.Get(code);
        var form = WindowManager.Show(nameof(FormVariableMapping));
        form.SetParameter("variable", variableInfo);
    }

    private void 上下限设置ToolStripMenuItem3_Click(object sender, EventArgs e)
    {
        var code = $"{contextMenuStrip4.SourceControl.Tag}";
        var variableInfoBll = new VariableInfoBll();
        var variableInfo = variableInfoBll.Get(code);
        var form = WindowManager.Show(nameof(FormLimitSetting));
        form.SetParameter("variable", variableInfo);
    }

    private void uiSwitch1_ValueChanged(object sender, bool value)
    {

        Task.Run(() =>
        {
            CombinedContext.Subscribe2();

        });
        AbstractSwitch.IsAuto = value;
    }
}
