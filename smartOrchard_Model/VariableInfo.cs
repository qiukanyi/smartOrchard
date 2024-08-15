using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_Model
{
    public  class VariableInfo
    {
        public string? Code { get; set; }

        public string? Name { get; set; }

        public VariableType? Type { get; set; }
        public double? Value { get; set; }

        public double? HighLimit { get; set; }

        public double? HighHighLimit { get; set; }

        public double? LowLimit { get; set; }

        public double? LowLowLimit { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
