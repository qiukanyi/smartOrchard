using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using smartOrchard_Model;


namespace smartOrchard_DAL
{
    public  class VariableHistoryDal
    {
        public VariableHistory ResultHandler(DataRow row)
        {
            return new VariableHistory()
            {
                Id = row["Id"] as long?,
                VariableCode = row["Variable_Code"] as string,
                OldValue = row["Old_Value"] as string,
                Value = row["Value"] as string,
                Time = row["Time"] as string
            };
        }


        public bool Save(VariableHistory variableHistory)
        {
            return DalHelper.Helper.InsertSelective(variableHistory) > 0;
        }


        /// <summary>
        /// sql还没搞，这里应该会改
        /// </summary>
        /// <param name="variableCode"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public List<VariableHistory> FindAll(
            string variableCode,
            DateTime? startTime,
            DateTime? endTime)
        {
            var sql = "select * from variable_history where 1=1";

            var list = new List<DbParameter>();

            if (!string.IsNullOrWhiteSpace(variableCode))
            {
                sql += " and variable_code = @variableCode";
                list.Add(new SQLiteParameter("@variableCode", variableCode));
            }
            if (startTime != null)
            {
                sql += " and time >= @startTime";
                list.Add(new SQLiteParameter("@startTime", $"{startTime:yyyy-MM-dd HH:mm:ss}"));
            }
            if (endTime != null)
            {
                sql += " and time <= @endTime";
                list.Add(new SQLiteParameter("@endTime", $"{endTime:yyyy-MM-dd HH:mm:ss}"));
            }
            return DalHelper.Helper.ExecuteQueryList(sql, ResultHandler, list.ToArray());
        }
    }
}
