using smartOrchard_DAL;
using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_BLL
{
    public  class VariableHistoryBll
    {
        private VariableHistoryDal _dal = new();

        public bool Insert(string variableCode, string oldValue, string newValue)
        {
            if (oldValue == newValue && string.IsNullOrWhiteSpace(oldValue)) return false;

            return _dal.Save(new VariableHistory()
            {
                VariableCode = variableCode,
                OldValue = oldValue,
                Value = newValue,
                Time = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}"
            });
        }

        public List<VariableHistory> FindAll(string variableCode, DateTime? startTime = null, DateTime? endTime = null)
        {
            return _dal.FindAll(variableCode, startTime, endTime);
        }
    }
}
