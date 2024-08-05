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
    public  class VariableTagsMappingDal
    {

        public VariableTagsMapping ResultHandler(DataRow row)
        {
            return new VariableTagsMapping
            {
                TagId = row.Field<string>("Tag_Id"),
                VariableCode = row.Field<string>("Variable_Code"),
                TagName = row.Field<string>("Tag_Name"),
                TagType = (TagType)row.Field<long>("Tag_Type")
            };
        }


        public List<VariableTagsMapping> Get(string variableCode)
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("variable_tags_mapping");
            // variable_info code
            tb.Join("variable_info", "variable_code", "code");
            tb.Where().And("code", "=", variableCode);
            var sql = tb.ToSelect<DbParameter[]>(out var parameters);
            var list = DalHelper.Helper.ExecuteQueryList(sql, ResultHandler, parameters);
            return list;
        }

        public bool Exists(string variableCode)
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("variable_tags_mapping");
            tb.Where().And("variable_code", "=", variableCode);
            var sql = tb.ToCount<DbParameter[]>(out var parameters);
            return DalHelper.Helper.ExecuteScalar<long>(sql, parameters) > 0;
        }

        public int DeleteByVariableCode(string variableCode, DbConnection connection = null)
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("variable_tags_mapping");
            tb.Where().And("variable_code", "=", variableCode);
            var sql = tb.ToDelete<DbParameter[]>(out var parameters);
            if (connection != null) return DalHelper.Helper.ExecuteNonQuery(connection, sql, parameters);
            return DalHelper.Helper.ExecuteNonQuery(sql, parameters);
        }

        public int Insert(VariableTagsMapping variableTagsMapping, DbConnection connection = null)
        {
            if (connection != null) return DalHelper.Helper.InsertSelective(connection, variableTagsMapping);
            return DalHelper.Helper.InsertSelective(variableTagsMapping);
        }

        public List<VariableTagsMapping> FindAll()
        {
            var tb = DalHelper.Helper.CreateSqlBuilder("variable_tags_mapping");
            tb.Select();
            var sql = tb.ToSelect<DbParameter[]>(out var parameters);
            return DalHelper.Helper.ExecuteQueryList(sql, ResultHandler, parameters);
        }
    }
}
