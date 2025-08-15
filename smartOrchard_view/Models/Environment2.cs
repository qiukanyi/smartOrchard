using System.Windows.Forms;
using AntdUI;
using Label = AntdUI.Label;

namespace smartOrchard_view.Models;

/// <summary>
/// 专门分装的大棚的环境信息类
/// </summary>
/// <param name="EnviromentHumTB"></param>
/// <param name="CO2_concentrationTb"></param>
/// <param name="EnviromentlightTb"></param>
/// <param name="EnviromentTemTB"></param>
public class EnvironmentInfo2(Label EnviromentHumTB, Label CO2_concentrationTb, Label EnviromentlightTb, Label EnviromentTemTB)
{
    private Label _EnviromentHumTB = EnviromentHumTB;
    private Label _CO2_concentrationTb = CO2_concentrationTb;
    private Label _EnviromentlightTb = EnviromentlightTb;
    private Label _EnviromentTemTB = EnviromentTemTB;
    /// <summary>
    /// 当前大棚湿度
    /// </summary>
    public float EnviromentHum
    {
        get
        {
            float.TryParse(_EnviromentHumTB?.Text, out float result);
            return result;
        }
        set => _EnviromentHumTB.Text = $"{value}";
    }
    /// <summary>
    /// 当前二氧化碳浓度
    /// </summary>
    public float CO2_concentration
    {
        get
        {
            float.TryParse(CO2_concentrationTb?.Text, out float result);
            return result;
        }
        set => CO2_concentrationTb.Text = $"{value}";
    }
    /// <summary>
    /// 当前光照强度
    /// </summary>
    public float EnviromentLight
    {
        get
        {
            float.TryParse(EnviromentlightTb?.Text, out float result);
            return result;
        }
        set => EnviromentlightTb.Text = $"{value}";
    }
    /// <summary>
    /// 当前大棚温度
    /// </summary>
    public float EnviromentTem
    {
        get
        {
            float.TryParse(EnviromentTemTB?.Text, out float result);
            return result;
        }
        set => EnviromentTemTB.Text = $"{value}";
    }
    

    public void Subscribed()
    {
        _EnviromentHumTB.Subscribed();
        _CO2_concentrationTb.Subscribed();
        _EnviromentlightTb.Subscribed();
        _EnviromentTemTB.Subscribed();


    }
}