using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_Model
{
    public  class VariableHistory
    {
        public long? Id { get; set; }
        public string? VariableCode { get; set; }
        public string? OldValue { get; set; }
        public string? Value { get; set; }
        public string? Time { get; set; }

    }
}
