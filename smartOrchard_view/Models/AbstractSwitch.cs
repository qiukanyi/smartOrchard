using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GodSharp.Opc.Da;
using OpcDemo;
using smartOrchard_BLL;
using smartOrchard_DAL;

namespace smartOrchard_view.Models;
public abstract class AbstractSwitch
{
    private readonly PictureBox _pictureBox;

    private readonly Image _OnImage;

    private readonly Image _OffImage;

    public readonly int Id;
    public static bool IsAuto { get; set; } = false;

    private readonly VariableInfoBll bll = new ();

    private readonly VariableTagsMappingDal vtmb = new ();
    protected AbstractSwitch(PictureBox picctureBox, Image onImage, Image offImage, int id )
    {
        _pictureBox = picctureBox;
        _OnImage = onImage;
        _OffImage = offImage;
        Id = id;
        var clickStatus = false;
        _pictureBox.Click += (sender, e) => 
        {
            if (!clickStatus) 
            {
                clickStatus = true;
                Task.Run(() => IsOn = !IsOn).ContinueWith(t =>clickStatus=false);
            }
        };
        _pictureBox.MouseMove += (sender, e) => 
        {
            _pictureBox.Cursor=clickStatus?Cursors.WaitCursor:Cursors.Hand;
        };
        _pictureBox.MouseLeave += (sender, e) => _pictureBox.Cursor = Cursors.Default;
    }


    //开关
    public bool IsOn
    {
        get => _pictureBox.Image== _OffImage;
        set
        {
            if (!IsAuto)//判断是自动还是手动
            {
                var variableTagsMappings = vtmb.Get($"{_pictureBox.Tag}");
                var onTag = variableTagsMappings.FirstOrDefault(vtm=>vtm.TagType==TagType.ON);
                var offTag = variableTagsMappings.FirstOrDefault(vtm=>vtm .TagType==TagType.OFF);
                var statusTag = variableTagsMappings.FirstOrDefault(vtm=>vtm.TagType==TagType.STATUS);
                OpcHelper.Properties.TryGetValue(onTag?.TagId,out var onPropertyItem);
                OpcHelper.Properties.TryGetValue(offTag?.TagId,out var offPropertyItem);
                OpcHelper.Properties.TryGetValue(statusTag?.TagId,out var statusPropertyItem);
                onPropertyItem?.Write(value);
                offPropertyItem?.Write(!value);
                statusPropertyItem?.Write(value);
            }
            _pictureBox.Image=value? _OffImage:_OnImage ;

        }
    }
    /// <summary>
    /// 更改状态
    /// </summary>
    public void Subscribed()
    {
        var variableTagsMappings = vtmb.Get($"{_pictureBox.Tag}");
        if (!variableTagsMappings.Any()) return;
        var statusTag = variableTagsMappings.FirstOrDefault(vtm => vtm.TagType == TagType.STATUS);
        if (statusTag != null && OpcHelper.Properties.TryGetValue(statusTag.TagId ?? "", out var statusPropertyItem))
        {
            statusPropertyItem.OnValueChange += StatusPropertyItemOnOnValueChange;
        }
    }
    //自动或手动的更改
    void StatusPropertyItemOnOnValueChange(TagValue ov, TagValue nv)
    {
        if (IsAuto)
        {
            IsOn = (bool)nv.Value;
        }
    }





}
