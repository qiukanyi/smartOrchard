using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing.QrCode.Internal;

namespace smartOrchard_DAL
{
    public class DataReportDal
    {
        public DataReport ResultHandler(DataRow row)
        {
            return new DataReport()
            {
                Id = row.Field<long>("Id"),
                Time = row.Field<string>("Time"),
                Fertilizer = row.Field<double>("Fertilizer"),
                Electricity = row.Field<double?>("Electricity"),
                Water = row.Field<double?>("Water"),
                Pesticide = row.Field<double?>("Pesticide"),
                Cost = row.Field<double?>("Cost"),
                Revenue = row.Field<double?>("Revenue"),
                Profit = row.Field<double?>("Profit")
            };
        }

        /// <summary>
        /// 检查id对应的数据是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Exists(long? id)
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("DATA_REPORT");
            // 添加一个where 条件  and code = @code
            tb.Where().And("id", "=", id);
            var sql = tb.ToCount<DbParameter[]>(out var parameters);
            return DalHelper.Helper.ExecuteScalar<long>(sql, parameters) > 0;
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="dataReport"></param>
        /// <returns></returns>
        public int Update(DataReport dataReport)
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("DATA_REPORT");
            tb.Set(dataReport.Time != null, "time", dataReport.Time);
            tb.Set(dataReport.Fertilizer != null, "fertilizer", dataReport.Fertilizer);
            tb.Set(dataReport.Electricity != null, "electricity", dataReport.Electricity);
            tb.Set(dataReport.Water != null, "water", dataReport.Water);
            tb.Set(dataReport.Pesticide != null, "pesticide", dataReport.Pesticide);
            tb.Set(dataReport.Cost != null, "cost", dataReport.Cost);
            tb.Set(dataReport.Revenue != null, "revenue", dataReport.Revenue);
            tb.Set(dataReport.Profit != null, "profit", dataReport.Profit);
            tb.Where().And("id", "=", dataReport.Id);
            var sql = tb.ToUpdate<Dictionary<string, object>>(out var parameters);
            return DalHelper.Helper.ExecuteNonQuery(sql, parameters);
        }

        /// <summary>
        /// 新增信息
        /// </summary>
        /// <param name="dataReport"></param>
        /// <returns></returns>
        public int Insert(DataReport dataReport)
        {
            return DalHelper.Helper.InsertSelective(dataReport);
        } 

        /// <summary>
        /// 查询
        /// </summary>
        /// <returns></returns>
        public List<DataReport> FindAll()
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("DATA_REPORT");
            var sql = tb.ToSelect<DbParameter[]>(out var parameters);
            return DalHelper.Helper.ExecuteQueryList(sql, ResultHandler, parameters);
        }

        /// <summary>
        /// 获取
        /// </summary>
        /// <returns></returns>
        public List<DataReport> Get(string id)
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("DATA_REPORT");
            tb.Where().And("id", "=", id);
            var sql = tb.ToSelect<DbParameter[]>(out var parameters);
            return DalHelper.Helper.ExecuteQueryList(sql, ResultHandler, parameters);
        }

    }
}
