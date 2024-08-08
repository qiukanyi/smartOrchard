using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_DAL
{
    public  class AlarmHistoryDal
    {
        public AlarmHistory ResultHandler(DataRow row)
        {
            return new AlarmHistory
            {
                Id = row["Id"].ToString(),
                VariableCode = row["Variable_Code"].ToString(),
                AlarmType = (AlarmType)int.Parse(row["Alarm_Type"].ToString()),
                AlarmValue = double.Parse(row["Alarm_Value"].ToString()),
                AlarmTime = row["Alarm_Time"].ToString()
            };
        }

        public bool Save(AlarmHistory alarmHistory)
        {
            return DalHelper.Helper.InsertSelective(alarmHistory) > 0;
        }
        //获取报警历史
        public List<AlarmHistory> GetAlarmHistory()
        {
            var sql = "select * from alarm_history order by Alarm_Time desc";
            return DalHelper.Helper.ExecuteQueryList(sql, ResultHandler);
        }
    }
}
