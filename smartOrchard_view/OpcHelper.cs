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
    public const string DEFAULT_GORUP_NAME = "default";

    private static bool _connected;

    private static OpcAutomationClient _client;

    public static Dictionary<string, PropertyItem> Properties { get; } = new();

    /// <summary>
    /// 连接状态变更事件
    /// </summary>
    public static event Action<bool> OnConnectedChange;

    public static event Action<PropertyItem> OnDataChanged;


    public static bool IsConnected
    {
        get => _connected;
        set
        {
            if (value != _connected)
            {
                _connected = value;
                OnConnectedChange?.Invoke(value);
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
        serverList.GetServerList(out var serverNames, out _);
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
        return Task.Run(async () =>
        {
            if (_client != null)
            {
                await Disconnect();
            }

            _client = new OpcAutomationClient(options =>
            {
                InitOpc(options, ip, progId); // 初始化Options对象 
                options.OnDataChangedHandler += dco =>
                {
                    var itemName = dco.Data.ItemName;
                    if (Properties.TryGetValue(itemName, out var item))
                    {
                        item.Value = dco.Data;
                        // item.SetValue(dco.Data);
                        OnDataChanged?.Invoke(item);
                    }
                };
                optionsHandler?.Invoke(options); // 将初始化好的Options对象交给用户,进行二次初始化(定制化)
            });
            IsConnected = _client.Connect();
            var propertyItems = GetNodes().Where(pi => pi.IsLeaf).ToList();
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
    /// 添加监听的Tag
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

    public static List<PropertyItem> GetNodeTree()
    {
        var tree = _client.BrowseNodeTree();
        var list = new List<PropertyItem>();
        foreach (var browseNode in tree)
        {
            if (!Properties.TryGetValue(browseNode.Full, out var item))
            {
                item = new PropertyItem(_client, browseNode);
                Properties[browseNode.Full] = item;
            }
            else
            {
                item.UpdateBrowseNode(browseNode);
            }
            list.Add(item);
        }

        return list;
    }

    public static List<PropertyItem> GetNodes()
    {
        var browseNodes = _client.BrowseNodes();
        var list = new List<PropertyItem>();
        foreach (var browseNode in browseNodes)
        {
            if (!Properties.TryGetValue(browseNode.Full, out var item))
            {
                item = new PropertyItem(_client, browseNode);
                Properties[browseNode.Full] = item;
            }

            list.Add(item);
        }

        return list;
    }

    private static void InitOpc(DaClientOptions options, string ip, string progId)
    {
        options.Data = new ServerData()
        {
            Host = ip,
            ProgId = progId,
            Groups = new List<GroupData>()
            {
                new GroupData()
                {
                    Name = DEFAULT_GORUP_NAME,
                    Tags = new List<Tag>(),
                    IsSubscribed = true,
                    UpdateRate = 100
                }
            }
        };
    }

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

public class PropertyItem
{
    /// <summary>
    /// 值变化事件,(上一次的值,本次的值)
    /// </summary>
    public event Action<TagValue, TagValue> OnValueChange;

    public readonly BrowseNode BrowseNode;

    private OpcAutomationClient _client;

    public bool IsSubscribed { get; set; } = false;

    public string Name => BrowseNode?.Name;

    public string ItemName => BrowseNode?.Full;

    public string Path => BrowseNode?.Path;

    public bool IsLeaf => BrowseNode?.IsLeaf ?? false;

    private TagValue _value;

    public TagValue OldValue { get; private set; }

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
                    value.Value, value.Quality, value.Timestamp); ;
                if (IsSubscribed)
                {
                    OnValueChange?.Invoke(OldValue, _value);
                }
            }
        }
    }

    public List<PropertyItem> Children { get; private set; } = new();

    public PropertyItem(OpcAutomationClient client, BrowseNode browseNode,bool isSubscribed = false)
    {
        this.BrowseNode = browseNode;
        this._client = client;
        this.IsSubscribed = isSubscribed;
        if (browseNode.Childs?.Any() ?? false)
        {
            foreach (var child in browseNode.Childs)
            {
                if (!OpcHelper.Properties.TryGetValue(child.Full, out var propertyItem))
                {
                    propertyItem = new PropertyItem(_client, child, isSubscribed);
                    propertyItem.OnValueChange += (oldValue, newValue) =>
                    {
                        OnValueChange?.Invoke(oldValue, newValue);
                    };
                    OpcHelper.Properties.Add(child.Full, propertyItem);
                }
                Children.Add(propertyItem);
            }
        }
    }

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

    public void SubscribeChildes(bool isSubscribed)
    {
        if (Children is not null)
        {
            foreach (var propertyItem in Children)
            {
                propertyItem.IsSubscribed = isSubscribed;
                propertyItem.SubscribeChildes(isSubscribed);
            }
        }
    }

    public TagValue Read(string groupName = OpcHelper.DEFAULT_GORUP_NAME)
    {
        var actionResult = this._client.Read(groupName, ItemName);
        return actionResult.Result;
    }

    public Task<TagValue> ReadAsync(string groupName = OpcHelper.DEFAULT_GORUP_NAME)
    {
        return Task.Run(() => Read(groupName));
    }

    public void Write(object value, string groupName = OpcHelper.DEFAULT_GORUP_NAME)
    {
        this._client.Write(groupName, ItemName, value);
    }

    public Task WriteAsync(object value, string groupName = OpcHelper.DEFAULT_GORUP_NAME)
    {
        return Task.Run(() => Write(value, groupName));
    }

    public void ClearEvent()
    {
        OnValueChange = null;
    }

    public override string ToString()
    {
        return $"Name: {Name} ItemName ={ItemName} Path={Path} IsLeaf={IsLeaf} Children={Children?.Join(",")}";
    }
}