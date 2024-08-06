using AntdUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_view.Models;
public class Lamp(int id,Label Count)
{
        private readonly int Id=id;
    private readonly Label _Count=Count;
    public float Count
    {
        get
        {
            float.TryParse(_Count?.Text, out float result);
            return result;
        }
        set => _Count.Text = $"{value}";
    }
    public void Subscribed()
    {
        _Count.Subscribed();
    }
}
