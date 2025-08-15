using OpcDemo;
using smartOrchard_BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AntdUI;

namespace smartOrchard_view
{
    /// <summary>
    /// 标签拓展
    /// </summary>
    public static  class LabelExtension
    {
        //业务逻辑层的实例
        private static VariableTagsMappingBll vtmb = new();
        //拓展方法：用于将label绑定到数据变化事件的
        public static void Subscribed(this Label label)
        {
            //获取标签的字符属性，并格式化为字符串
            var tag = $"{label.Tag}";
            //从业务逻辑层获取与标签相关的变量映射
            var variableTagsMappings = vtmb.Get(tag);
            //获取第一个符合条件的变量映射
            var variableTagsMapping = variableTagsMappings.FirstOrDefault();
            //如果找到了变量映射
            if (variableTagsMapping != null)
            {
                //订阅数据改变事件
                OpcHelper.OnDataChanged += item =>
                {
                    // 检查数据项名称是否与变量映射的 TagId 匹配
                    if (item.ItemName == variableTagsMapping.TagId)
                    {
                        // 更新 Label 的文本为新的值
                        label.Text = $"{item.Value.Value}";
                    }

                };
                // 检查 OpcHelper 的属性字典中是否包含该 TagId，且是否为叶子节点
                if (OpcHelper.Properties.TryGetValue(variableTagsMapping.TagId ?? "", out var item) && item.IsLeaf)
                {
                    // 读取当前标签的值
                    var tagValue = item.Read();
                    // 更新 Label 的文本为读取的值
                    label.Text = $"{tagValue?.Value}";
                }
            }
        }
    }
}
