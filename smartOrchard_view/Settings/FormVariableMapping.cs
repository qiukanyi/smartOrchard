using AntdUI;
using HmExtension.Commons.Model;
using HmExtension.Commons.utils;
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

namespace smartOrchard_view.Settings
{
    public partial class FormVariableMapping : UIForm
    {
        #region 定义的一系列属性，用于获取和设置窗体控件的值。
        public string Name//变量名称
        {
            get => nameTb.Text;
            set => nameTb.Text = value;
        }

        public string Code//变量编码
        {
            get => codeTb.Text;
            set => codeTb.Text = value;
        }

        public VariableType Type//变量类型
        {
            get => registerRb.Checked ? VariableType.REGISTER : VariableType.COIL;
            set
            {
                registerRb.Checked = value == VariableType.REGISTER;
                coliRb.Checked = value == VariableType.COIL;
            }
        }

        public string TagName//标记名称
        {
            get => $"{tagNameSelect.SelectedValue}";
            set => tagNameSelect.SelectedValue = value;
        }

        public string OnTag//开启标记
        {
            get => $"{onSelect.SelectedValue}";
            set => onSelect.SelectedValue = value;
        }

        public string OffTag//关闭标记
        {
            get => $"{offSelect.SelectedValue}";
            set => offSelect.SelectedValue = value;
        }

        public string StatusTag//状态标记
        {
            get => $"{statusSelect.SelectedValue}";
            set => statusSelect.SelectedValue = value;
        }
        #endregion

        /// <summary>
        /// 绑定数据
        /// </summary>
        public FormVariableMapping()
        {
            InitializeComponent();

            if (OpcHelper.IsConnected)
            {
                InitTags();
            }
            else
            {
                MessageBox.Show("请先连接OPC服务器", "温馨提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //监听并处理从总控界面传入的参数
            this.ListenerParameter("variable", variable =>
            {
                var vtmb = new VariableTagsMappingBll();

                if(variable is VariableInfo variableInfo)
                {
                    Name = variableInfo.Name;
                    Code = variableInfo.Code;
                    var mappings = vtmb.Get(Code);
                    if(variableInfo.Type != null)
                    {
                        Type = (VariableType)variableInfo.Type;
                        if(Type == VariableType.REGISTER)
                        {
                            var mapping = mappings.FirstOrDefault();
                            if(mapping != null)
                            {
                                TagName = mapping.TagId;
                            }
                        }
                        else
                        {
                            foreach(var variableTagsMapping in mappings)
                            {
                                switch (variableTagsMapping.TagType)
                                {
                                    case TagType.ON:
                                        OnTag = variableTagsMapping.TagId;
                                        break;
                                    case TagType.OFF:
                                        OffTag = variableTagsMapping.TagId;
                                        break;
                                    case TagType.STATUS:
                                        StatusTag = variableTagsMapping.TagId;
                                        break;
                                }
                            }
                        }

                    }
                }
                return null;
            });

        }

        /// <summary>
        /// 从OPC节点集合中筛选特定节点
        /// </summary>
        private void InitTags()
        {
            //获取节点
            var propertyItems = OpcHelper.GetNodes().Where(p => p.IsLeaf && !p.Name.StartsWith("_")).ToList();

            //清除下拉列表原有数据
            tagNameSelect.Items.Clear();
            onSelect.Items.Clear();
            offSelect.Items.Clear();
            statusSelect.Items.Clear();

            //将数据绑定到控件
            var items = propertyItems.Select(p => p.ItemName).ToArray();
            tagNameSelect.Items.AddRange(items);
            onSelect.Items.AddRange(items);
            offSelect.Items.AddRange(items);
            statusSelect.Items.AddRange(items);

        }

        private void registerRb_CheckedChanged(object sender, bool value)
        {
            panel3.Visible = value;
        }

        private void coliRb_CheckedChanged(object sender, bool value)
        {
            panel2.Visible = value;
        }

        //取消
        private void button1_Click(object sender, EventArgs e)
        {
            var ar = MessageBox.Show("是否关闭窗口,修改的内容将不会保存", "温馨提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ar == DialogResult.Yes)
            {
                this.Close();
            }
        }

        //保存
        private void button2_Click(object sender, EventArgs e)
        {
            // 1. 准备变量名称
            var variableCode = Code;
            // 2. 准备映射关系
            var mappings = new List<VariableTagsMapping>();
            if(Type == VariableType.REGISTER)//如果类型为寄存器的话
            {
                if(tagNameSelect.SelectedIndex > -1)
                {
                    mappings.Add(new VariableTagsMapping
                    {
                        TagId = tagNameSelect.SelectedValue.ToString(),
                        TagName = tagNameSelect.SelectedValue.ToString(),
                        VariableCode = variableCode,
                        TagType = TagType.REGISTER,
                    }); 
                }
            }
            else
            {
                if(onSelect.SelectedIndex > -1)
                {
                    mappings.Add(new VariableTagsMapping
                    {
                        TagId = $"{onSelect.SelectedValue}",
                        TagName = $"{onSelect.SelectedValue}",
                        VariableCode = variableCode,
                        TagType = TagType.ON
                    });
                }
                if (offSelect.SelectedIndex > -1)
                {
                    mappings.Add(new VariableTagsMapping
                    {
                        TagId = $"{offSelect.SelectedValue}",
                        TagName = $"{offSelect.SelectedValue}",
                        VariableCode = variableCode,
                        TagType = TagType.OFF
                    });
                }
                if (statusSelect.SelectedIndex > -1)
                {
                    mappings.Add(new VariableTagsMapping
                    {
                        TagId = $"{statusSelect.SelectedValue}",
                        TagName = $"{statusSelect.SelectedValue}",
                        VariableCode = variableCode,
                        TagType = TagType.STATUS
                    });
                }
            }

            var vmtb = new VariableTagsMappingBll();
            try
            {
                //将数据添加到数据库
                vmtb.Bind(variableCode, mappings.ToArray());
                this.Close();
            }
            catch (Exception ex)
            {
                ex.Message.Log("error");
                MessageBox.Show($"保存失败({ex.Message}):{ex.StackTrace}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var ar = MessageBox.Show("是否关闭窗口,修改的内容将不会保存", "温馨提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ar == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
