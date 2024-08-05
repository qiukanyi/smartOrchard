using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_Model
{
    public  class VariableTagsMapping
    {
        public string? TagId { get; set; }
        public string? VariableCode { get; set; }
        public string? TagName { get; set; }
        public TagType? TagType { get; set; }
    }
}
public enum TagType
{
    ON = 0,
    OFF = 1,
    STATUS = 2,
    REGISTER = 3
}

