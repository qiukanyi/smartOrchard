using AntdUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_view.Models;

/// <summary>
/// 专门封装的环境信息类
/// </summary>
/// <param name="EnviromentHumTB"></param>
/// <param name="EnviromentlightTb"></param>
/// <param name="EnviromentTemTB"></param>
/// <param name="SoilHumTb"></param>
/// <param name="SoilTemTB"></param>
public class EnvironmentInfo(Label EnviromentHumTB,Label EnviromentlightTb,Label EnviromentTemTB,Label SoilHumTb,Label SoilTemTB)
{
    private Label _EnviromentHumTB=EnviromentHumTB;
    private Label _EnviromentlightTb= EnviromentlightTb;
    private Label _EnviromentTemTB=EnviromentTemTB; 
    private Label _SoilHumTb=SoilHumTb;
    private Label _SoilTemTB=SoilTemTB;
    /// <summary>
    /// 环境湿度
    /// </summary>
    public float EnviromentHum
    {
        get 
        {
            float.TryParse(_EnviromentHumTB?.Text,out float result);
            return result;
        }
        set => _EnviromentHumTB.Text = $"{value}";
    }
    /// <summary>
    /// 环境温度
    /// </summary>
    public float EnviromentTemp
    {
        get 
        {
            float.TryParse(_EnviromentTemTB?.Text,out float result);
            return result;
        }
        set => _EnviromentTemTB.Text = $"{value}";
    }
    /// <summary>
    /// 环境光照
    /// </summary>
    public float EnviromentLight
    {
        get 
        {
            float.TryParse(_EnviromentlightTb?.Text,out float result);
            return result;
        }
        set => _EnviromentlightTb.Text = $"{value}";
    }
    /// <summary>
    /// 土壤温度
    /// </summary>
    public float SoilTemp
    {
        get 
        {
            float.TryParse(_SoilTemTB?.Text,out float result);
            return result;
        }
        set => _SoilTemTB.Text = $"{value}";
    } 
    /// <summary>
    /// 土壤湿度
    /// </summary>
    public float SoilHum
    {
        get 
        {
            float.TryParse(_SoilHumTb?.Text,out float result);
            return result;
        }
        set => _SoilHumTb.Text = $"{value}";
    }

    public void Subscribed() 
    {
        _EnviromentHumTB.Subscribed();
        _EnviromentlightTb.Subscribed();
        _EnviromentTemTB.Subscribed();
        _SoilTemTB.Subscribed();
        _SoilHumTb.Subscribed();

    }


}
