using smartOrchard_view.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_view;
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

    public static void InitEnvironment(EnvironmentInfo environmentInfo)
    {
        EnvironmentInfo ??= environmentInfo;
    }
    public static void InitEnvironment(EnvironmentInfo2 environmentInfo)
    {
        EnvironmentInfo2 ??= environmentInfo;
    }

    public static void InitValve(params Valve[] valves)
    {
        foreach (var valve in valves)
        {
            Valves[valve.Id]= valve;
        }
    }

    public static void InitLamp(params Lamp[] lamps)
    {
        foreach (var lamp in lamps)
        {
            Lamps[lamp.Id]= lamp;
        }
    }
    public static void Subscribe()
    {
        foreach (var kv in Valves)
        {
            kv.Value.Subscribed();
        }
        foreach (var kv in Lamps)
        {
            kv.Value.Subscribed();
        }
        EnvironmentInfo.Subscribed();

    }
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