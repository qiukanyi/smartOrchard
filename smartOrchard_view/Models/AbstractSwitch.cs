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
    private readonly PictureBox _picctureBox;
    private readonly Image _OnImage;
    private readonly Image _OffImage;
    public readonly int Id;
    public static bool IsAuto { get; set; }=false;
    private readonly VariableInfoBll bll = new ();
    private readonly VariableTagsMappingDal vtmb = new ();
    protected AbstractSwitch(PictureBox picctureBox, Image onImage, Image offImage, int id )
    {
        _picctureBox = picctureBox;
        _OnImage = onImage;
        _OffImage = offImage;
        Id = id;
        var clickStatus = false;
        _picctureBox.Click += (sender, e) => 
        {
            if (!clickStatus) 
            {
                clickStatus = true;
                Task.Run(() => IsOn = !IsOn).ContinueWith(t =>clickStatus=false);
            }
        };
        _picctureBox.MouseMove += (sender, e) => 
        {
            _picctureBox.Cursor=clickStatus?Cursors.WaitCursor:Cursors.Hand;
        };
        _picctureBox.MouseLeave += (sender, e) => _picctureBox.Cursor = Cursors.Default;
    }


    public bool IsOn
    {
        get => _picctureBox.Image==_OnImage;
        set
        {
            if (!IsAuto)
            {
                var variableTagsMappings = vtmb.Get($"{_picctureBox.Tag}");
                var onTag = variableTagsMappings.FirstOrDefault(vtm=>vtm.TagType==TagType.ON);
                var offTag = variableTagsMappings.FirstOrDefault(vtm=>vtm .TagType==TagType.OFF);
                var statusTag = variableTagsMappings.FirstOrDefault(vtm=>vtm.TagType==TagType.STATUS);
                OpcHelper.Properties.TryGetValue(onTag?.TagId,out var onPropertyItem);
                OpcHelper.Properties.TryGetValue(offTag?.TagId,out var offPropertyItem);
                OpcHelper.Properties.TryGetValue(statusTag.TagId,out var statusPropertyItem);
                onPropertyItem?.Write(value);
                offPropertyItem?.Write(value);
                statusPropertyItem?.Write(value);
            }
            _picctureBox.Image=value?_OnImage:_OffImage;

        }
    }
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
    void StatusPropertyItemOnOnValueChange(TagValue ov, TagValue nv)
    {
        if (IsAuto)
        {
            IsOn = (bool)nv.Value;
        }
    }





}
