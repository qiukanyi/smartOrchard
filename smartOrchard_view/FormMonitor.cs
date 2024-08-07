using OpcDemo;
using smartOrchard_BLL;
using smartOrchard_Model;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smartOrchard_view
{
    public partial class FormMonitor : UIPage
    {
        public FormMonitor()
        {
            InitializeComponent();
        }

        private void FormMonitor_Initialize(object sender, EventArgs e)
        {
            VariableTagsMappingBll vtmb = new();
            VariableInfoBll vtb = new();
            var mappings = vtmb.FindAll();
            flowPanel1.Controls.Clear();
            foreach (var VariableTagsMapping in mappings)
            {
                if (VariableTagsMapping.TagId?.Any() ?? false)
                {
                    var propertyItem = OpcHelper.Properties[VariableTagsMapping.TagId];
                    if (propertyItem.IsSubscribed && VariableTagsMapping.TagType == TagType.REGISTER)//是否订阅了
                    {
                        var variableInfo = vtb.Get(VariableTagsMapping.VariableCode);
                        var cb = new CheckBox()
                        {
                            Text = variableInfo.Name
                        };
                        cb.CheckedChanged += CbOnChekedChanged;
                        flowPanel1.Controls.Add(cb);
                    }

                }
                flowPanel1.Refresh();
            }
        }

        void CbOnChekedChanged(object sender, EventArgs eventArgs)
        {

        }
    }
}
