using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_DAL
{
    public  class VariableInfoDal
    {
        public VariableInfo ResultHandler(DataRow row)
        {
            return new VariableInfo
            {
                Code = row.Field<string>("Code"),
                Name = row.Field<string>("Name"),
                Type = (VariableType?)row.Field<long>("Type"),
                Value = row.Field<double?>("Value"),
                HighLimit = row.Field<double?>("High_Limit"),
                HighHighLimit = row.Field<double?>("High_High_Limit"),
                LowLimit = row.Field<double?>("Low_Limit"),
                LowLowLimit = row.Field<double?>("Low_Low_Limit")
                
            };
        }

        public bool Exists(string code)
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("variable_info");
            // 添加一个where 条件  and code = @code
            tb.Where().And("code", "=", code);
            var sql = tb.ToCount<DbParameter[]>(out var parameters);
            return DalHelper.Helper.ExecuteScalar<long>(sql, parameters) > 0;
        }

        public int Update(VariableInfo variableInfo)
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("variable_info");
            tb.Set(variableInfo.Name != null, "name", variableInfo.Name);
            tb.Set(variableInfo.Type != null, "type", variableInfo.Type);
            tb.Set(variableInfo.HighLimit != null, "high_limit", variableInfo.HighLimit);
            tb.Set(variableInfo.HighHighLimit != null, "high_high_limit", variableInfo.HighHighLimit);
            tb.Set(variableInfo.LowLimit != null, "low_limit", variableInfo.LowLimit);
            tb.Set(variableInfo.LowLowLimit != null, "low_low_limit", variableInfo.LowLowLimit);
            tb.Where().And("code", "=", variableInfo.Code);
            var sql = tb.ToUpdate<Dictionary<string, object>>(out var parameters);
            return DalHelper.Helper.ExecuteNonQuery(sql, parameters);
        }

        /// <summary>
        /// 修改或新增变量信息
        /// </summary>
        /// <param name="variableInfo"></param>
        /// <returns></returns>
        public int Insert(VariableInfo variableInfo)
        {
            return DalHelper.Helper.InsertSelective(variableInfo);
        }

        public VariableInfo Get(string code)
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("variable_info");
            tb.Where().And("code", "=", code);
            var sql = tb.ToSelect<DbParameter[]>(out var parameters);
            var list = DalHelper.Helper.ExecuteQueryList(sql, ResultHandler, parameters);
            return list.FirstOrDefault();
        }


        public List<VariableInfo> FindAll(VariableInfo variableInfo)
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("variable_info");
            var wb = tb.Where();
            if (variableInfo != null)
            {
                wb.And(variableInfo.Code != null, "code", "=", variableInfo.Code);
                wb.And(variableInfo.Name != null, "Name", "=", variableInfo.Name);
                wb.And(variableInfo.Type != null, "Type", "=", variableInfo.Type);
            }
            var sql = tb.ToSelect<DbParameter[]>(out var parameters);
            // variableInfo=> Code ,Name 
            // select * from variable_info where code = @code and name = @name
            //  variableInfo=> Code ,Type
            // select * from variable_info where code = @code and type = @type
            // variableInfo=> Code ,Name ,Type
            // select * from variable_info where code = @code and name = @name and type = @type
            // variableInfo=> Name ,Type
            // select * from variable_info where name = @name and type = @type
            // variableInfo=> 
            // select * from variable_info
            return DalHelper.Helper.ExecuteQueryList(sql, ResultHandler, parameters);
        }
    }
}
