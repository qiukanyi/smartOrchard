using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AntdUI;
using GodSharp.Opc.Da;
using GodSharp.Opc.Da.Options;
using HmExtension.Commons.Extensions;
using Tag = GodSharp.Opc.Da.Tag;

namespace OpcDemo;

public class OpcHelper
{
    public const string DEFAULT_GORUP_NAME = "default";// 默认的组名

    private static bool _connected;//判断连接

    private static OpcAutomationClient _client;//连接客户端

    public static Dictionary<string, PropertyItem> Properties { get; } = new();// 存放所有的标记

    /// <summary>
    /// 连接状态变更事件
    /// </summary>
    public static event Action<bool> OnConnectedChange;//连接与否

    public static event Action<PropertyItem> OnDataChanged;//数据更新事件


    public static bool IsConnected//连接属性
    {
        get => _connected;
        set
        {
            if (value != _connected)
            {
                _connected = value;
                OnConnectedChange?.Invoke(value);//invoke执行委托
            }
        }
    }


    /// <summary>
    /// 得到服务名称列表
    /// </summary>
    /// <param name="host"></param>
    /// <returns></returns>
    public static string[] GetServers(string host = null)
    {
        var serverList = new OpcServerList(host);
        serverList.GetServerList(out var serverNames, out _);//获取服务列表，godsharp
        return serverNames;
    }

    /// <summary>
    /// 连接OPC服务器
    /// </summary>
    /// <param name="ip"></param>
    /// <param name="progId"></param>
    /// <returns></returns>
    
    public static Task Connected(string ip, string progId, Action<DaClientOptions> optionsHandler = null)
    {
        return Task.Run(async () =>//异步声明的关键字
        {
            if (_client != null)
            {
                await Disconnect();//释放连接，假设已有连接，建立新连接前得先断开连接
            }

            _client = new OpcAutomationClient(options =>//自带方法
            {
                InitOpc(options, ip, progId); // 初始化Options对象 ，方法在下面
                options.OnDataChangedHandler += dco =>
                {
                    var itemName = dco.Data.ItemName;//节点名称
                    if (Properties.TryGetValue(itemName, out var item))
                    {
                        item.Value = dco.Data;
                        //item.SetValue(dco.Data);
                        OnDataChanged?.Invoke(item);
                    }
                };
                optionsHandler?.Invoke(options); // 将初始化好的Options对象交给用户,进行二次初始化(定制化)
            });
            IsConnected = _client.Connect();//设置连接状态
            var propertyItems = GetNodes().Where(pi => pi.IsLeaf).ToList();//获取所有的叶子节点
            var tags = new Tag[propertyItems.Count];
            for (var i = 0; i < propertyItems.Count; i++)
            {
                var pi = propertyItems[i];
                if (pi.IsLeaf)
                {
                    tags[i] = new Tag(pi.ItemName, i);
                }
            }

            AddTags(DEFAULT_GORUP_NAME, tags);
        });
    }

    /// <summary>
    /// 添加监听的Tag，新的数据源
    /// </summary>
    /// <param name="groupName"></param>
    /// <param name="tags"></param>
    public static void AddTags(string groupName, params Tag[] tags)
    {
        if (_client.Groups.TryGetValue(groupName, out var group))
        {
            group.Add(tags);
        }
    }
    /// <summary>
    /// 获取所有节点
    /// </summary>
    /// <returns></returns>
    public static List<PropertyItem> GetNodeTree()
    {
        // 调用客户端方法获取节点的树结构
        var tree = _client.BrowseNodeTree();
        var list = new List<PropertyItem>();
        // 遍历每个节点
        foreach (var browseNode in tree)
        {
            // 尝试从 Properties 字典中获取对应节点的 PropertyItem
            if (!Properties.TryGetValue(browseNode.Full, out var item))
            {
                // 如果不存在，则创建新的 PropertyItem 并将其添加到字典
                item = new PropertyItem(_client, browseNode);
                Properties[browseNode.Full] = item;
            }
            else
            {
                // 如果已经存在，则更新现有的 PropertyItem
                item.UpdateBrowseNode(browseNode);//字典的更新
            }
            // 将处理过的节点添加到返回列表中
            list.Add(item);
        }

        return list;
    }
    /// <summary>
    /// 获取当前节点集合
    /// </summary>
    /// <returns></returns>
    public static List<PropertyItem> GetNodes()
    {
       //获取所有节点
        var browseNodes = _client.BrowseNodes();
        var list = new List<PropertyItem>();
        //遍历所有节点
        foreach (var browseNode in browseNodes)
        {
            if (!Properties.TryGetValue(browseNode.Full, out var item))//full 获取节点的完整路径，比如：/1/2/3 ，引用类型
            {
                //没有的话就存进去
                item = new PropertyItem(_client, browseNode);
                Properties[browseNode.Full] = item;
            }
            // 将处理过的节点添加到返回列表中
            list.Add(item);
        }

        return list;
    }


    /// <summary>
    /// 初始化 OPC 连接配置
    /// </summary>
    /// <param name="options">OPC 客户端的配置选项</param>
    /// <param name="ip">服务器的 IP 地址</param>
    /// <param name="progId">OPC 服务器的程序标识</param>
    private static void InitOpc(DaClientOptions options, string ip, string progId)//DaClientOptions是自带的类，主要是opc客户端的配置选项。
    {

        options.Data = new ServerData()
        {
            //设置服务器主机ip信息
            Host = ip,
            // 设置 OPC 服务器的程序标识（ProgID）
            ProgId = progId,
            //一个包含组信息的列表
            Groups = new List<GroupData>()
            {
                new GroupData()
                { 
                    Name = DEFAULT_GORUP_NAME,// 设置组的名称，使用常量 DEFAULT_GORUP_NAME
                    Tags = new List<Tag>(),// 初始化该组的标签列表
                    IsSubscribed = true,// // 将该组标记为已订阅
                    UpdateRate = 100// 设置数据更新频率为100ms
                }
            }
        };
    }

    /// <summary>
    /// 关闭连接
    /// </summary>
    /// <returns></returns>
    public static Task Disconnect()
    {
        return Task.Run(() =>
        {
            if (_client != null)
            {
                // 关闭服务
                _client.Disconnect();
                _client = null;
                IsConnected = false;
                // 1. Properties存放所有的标记
                // 2. 关闭第一次连接
                // 3. Properties存放所有的标记
                Properties.Clear();
            }
        });
    }
}

/// <summary>
/// 标签信息
/// </summary>
public class PropertyItem
{
    /// <summary>
    /// 值变化事件,(上一次的值,本次的值)
    /// </summary>
    public event Action<TagValue, TagValue> OnValueChange;

    /// <summary>
    /// 浏览节点，表示该属性项的浏览信息
    /// </summary>
    public readonly BrowseNode BrowseNode;//GODSHARP自带的类型，主要是为了获取节点的属性，如节点类型，节点描述等

    /// <summary>
    ///  OPC自动化客户端实例，用于与OPC服务器进行交互
    /// </summary>
    private OpcAutomationClient _client;

    /// <summary>
    ///  是否已经订阅该属性项的值变化
    /// </summary>
    public bool IsSubscribed { get; set; } = false ;
    /// <summary>
    /// 该属性项的名称
    /// </summary>
    public string Name => BrowseNode?.Name;
    /// <summary>
    /// 该属性项的完整名称
    /// </summary>
    public string ItemName => BrowseNode?.Full;

    /// <summary>
    /// 该属性项的路径
    /// </summary>
    public string Path => BrowseNode?.Path;

    /// <summary>
    ///  判断该节点是否为叶子节点
    /// </summary>
    public bool IsLeaf => BrowseNode?.IsLeaf ?? false;

    /// <summary>
    /// 当前的值
    /// </summary>
    private TagValue _value;

    /// <summary>
    /// 旧的值，存储上一次的值
    /// </summary>
    public TagValue OldValue { get; private set; }

    /// <summary>
    ///   /// <summary>
    /// 当前属性项的值，设置时会触发值变化事件
    /// </summary>
    /// </summary>
    public TagValue Value
    {
        get => _value;
        set
        {
            if (OldValue != value)
            {
                OldValue = _value;
                _value = new TagValue(
                    new Tag(value.ItemName, value.ClientHandle, value.ServerHandle),
                    value.Value, value.Quality, value.Timestamp);
                if (IsSubscribed)
                {
                    OnValueChange?.Invoke(OldValue, _value);
                }
            }
        }
    }
    // 定义一个包含子 PropertyItem 的列表
    public List<PropertyItem> Children { get; private set; } = new();

    // PropertyItem 构造函数
    public PropertyItem(OpcAutomationClient client, BrowseNode browseNode,bool isSubscribed = true)
    {
        this.BrowseNode = browseNode; // 将浏览节点赋值给当前实例
        this._client = client;// 保存 OPC 自动化客户端的引用
        this.IsSubscribed = isSubscribed;// 设置订阅状态
        // 如果浏览节点有子节点
        if (browseNode.Childs?.Any() ?? false)
        {
            // 遍历每个子节点
            foreach (var child in browseNode.Childs)
            {
                //  // 尝试从 OpcHelper.Properties 中获取现有的 PropertyItem
                if (!OpcHelper.Properties.TryGetValue(child.Full, out var propertyItem))
                {
                    // 如果没有找到，则创建新的 PropertyItem 实例
                    propertyItem = new PropertyItem(_client, child, isSubscribed);
                    // 订阅值改变事件
                    propertyItem.OnValueChange += (oldValue, newValue) =>
                    {
                        OnValueChange?.Invoke(oldValue, newValue);// 触发上层的值改变事件
                    };

                    OpcHelper.Properties.Add(child.Full, propertyItem);
                }
                Children.Add(propertyItem);
            }
        }
    }
    // 更新当前 PropertyItem 的浏览节点
    public void UpdateBrowseNode(BrowseNode browseNode)
    {
        if (browseNode.Childs?.Any() ?? false)
        {
            Children.Clear();
            foreach (var child in browseNode.Childs)
            {
                if (!OpcHelper.Properties.TryGetValue(child.Full, out var propertyItem))
                {
                    propertyItem = new PropertyItem(_client, child, IsSubscribed);
                    propertyItem.OnValueChange += (oldValue, newValue) =>
                    {
                        OnValueChange?.Invoke(oldValue, newValue);
                    };
                    OpcHelper.Properties.Add(child.Full, propertyItem);
                }
                else
                {
                    propertyItem.UpdateBrowseNode(child);
                }
                Children.Add(propertyItem);
            }
        }
    }
    // 设置是否订阅所有子项
    public void SubscribeChildes(bool isSubscribed)
    {
        if (Children is not null)
        {
            foreach (var propertyItem in Children)
            {
                propertyItem.IsSubscribed = isSubscribed;// 设置子项的订阅状态
                propertyItem.SubscribeChildes(isSubscribed);// 递归设置子项的订阅状态，一直去检查
            }
        }
    }
    //重要

    // 同步读取数据：实时监控和历史记录
    public TagValue Read(string groupName = OpcHelper.DEFAULT_GORUP_NAME)
    {
        // 从 OPC 客户端读取数据
        var actionResult = this._client.Read(groupName, ItemName);
        return actionResult.Result;
    }

    // 异步读取数据：组件数据
    public Task<TagValue> ReadAsync(string groupName = OpcHelper.DEFAULT_GORUP_NAME)
    {
        return Task.Run(() => Read(groupName));
    }

    //同步写入数据：开关
    public void Write(object value, string groupName = OpcHelper.DEFAULT_GORUP_NAME)
    {
        this._client.Write(groupName, ItemName, value);
    }

    //异步写入数据：自动手动模式
    public Task WriteAsync(object value, string groupName = OpcHelper.DEFAULT_GORUP_NAME)
    {
        return Task.Run(() => Write(value, groupName));
    }
    //清除订阅
    public void ClearEvent()
    {
        OnValueChange = null;
    }

    //方便调试查询
    public override string ToString()
    {
        // 返回包含名称、项名、路径、是否为叶子节点及其子项的字符串表示
        return $"Name: {Name} ItemName ={ItemName} Path={Path} IsLeaf={IsLeaf} Children={Children?.Join(",")}";
    }
}