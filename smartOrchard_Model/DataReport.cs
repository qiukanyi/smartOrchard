using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_Model
{
    public class DataReport
    {
        public long? Id { get; set; }
        public string? Time { get; set; }//时间
        public double? Fertilizer { get; set; }//肥
        public double? Electricity { get; set; }//电
        public double? Water { get; set; }//水
        public double? Pesticide { get; set; }//农药
        public double? Cost { get; set; }//成本
        public double? Revenue { get; set; }//营收
        public double? Profit { get; set; }//利润
    }
}
