using smartOrchard_view.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_view;
/// <summary>
/// 组态综合
/// </summary>
public class CombinedContext
{
    /// <summary>
    /// 环境信息
    /// </summary>
    public static EnvironmentInfo EnvironmentInfo { get; private  set; }
    public static EnvironmentInfo2 EnvironmentInfo2 { get; private set; }
    /// <summary>
    /// 阀门
    /// </summary>
    public static Dictionary<int, Valve> Valves { get; private set; } = new();

    /// <summary>
    /// 虫情灯
    /// </summary>
    public static Dictionary<int ,Lamp> Lamps { get; private set; } = new();

    /// <summary>
    /// 初始化主组态的环境信息
    /// </summary>
    /// <param name="environmentInfo"></param>
    public static void InitEnvironment(EnvironmentInfo environmentInfo)
    {
        EnvironmentInfo ??= environmentInfo;//空合并运算符，为可能为null的对象提供一个备用值
    }
    public static void InitEnvironment(EnvironmentInfo2 environmentInfo)
    {
        EnvironmentInfo2 ??= environmentInfo;
    }

    //初始化阀门
    public static void InitValve(params Valve[] valves)
    {
        foreach (var valve in valves)
        {
            Valves[valve.Id]= valve;//字典的key
        }
    }

    //初始化虫情灯
    public static void InitLamp(params Lamp[] lamps)
    {
        foreach (var lamp in lamps)
        {
            Lamps[lamp.Id]= lamp;
        }
    }
    //订阅
    public static void Subscribe()
    {
        foreach (var kv in Valves)
        {
            kv.Value.Subscribed();//这里的订阅用抽象开关类中的订阅
        }
        foreach (var kv in Lamps)
        {
            kv.Value.Subscribed();
        }
        EnvironmentInfo.Subscribed();

    }
    //这个是大棚界面的订阅
    public static void Subscribe2()
    {
        foreach (var kv in Valves)
        {
            kv.Value.Subscribed();
        }
        foreach (var kv in Lamps)
        {
            kv.Value.Subscribed();
        }
        EnvironmentInfo2.Subscribed();

    }

}