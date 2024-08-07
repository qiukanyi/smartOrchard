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
    public static  class LabelExtension
    {
        private static VariableTagsMappingBll vtmb = new();



        public static void Subscribed(this Label label)
        {
            var tag = $"{label.Tag}";
            var variableTagsMappings = vtmb.Get(tag);
            var variableTagsMapping = variableTagsMappings.FirstOrDefault();
            if (variableTagsMapping != null)
            {
                OpcHelper.OnDataChanged += item =>
                {
                    if (item.ItemName == variableTagsMapping.TagId)
                    {
                        label.Text = $"{item.Value.Value}";
                    }
                };
                if (OpcHelper.Properties.TryGetValue(variableTagsMapping.TagId ?? "", out var item) && item.IsLeaf)
                {
                    var tagValue = item.Read();
                    label.Text = $"{tagValue?.Value}";
                }
            }
        }
    }
}
