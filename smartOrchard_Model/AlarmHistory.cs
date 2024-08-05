using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_Model
{
    public  class AlarmHistory
    {
        public string? Id { get; set; }
        public string? VariableCode { get; set; }
        public AlarmType? AlarmType { get; set; }
        public double? AlarmValue { get; set; }
        public string? AlarmTime { get; set; }

    }
    public enum AlarmType
    {
        // 0:高限报警,1:高高限报警,2:低限报警,3:低低限报警
        HighLimit = 0,
        HighHighLimit = 1,
        LowLimit = 2,
        LowLowLimit = 3
    }
}
