using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_Model
{
    public class Feedback
    {
        public int Id { get; set; } // 反馈的唯一标识符  
        public string UserQuestion { get; set; } // 用户提交的问题  
        public string ImagePath { get; set; } // 存储的图像路径  
        public DateTime CreatedAt { get; set; } // 反馈创建的时间  
    }
}
