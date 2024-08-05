using smartOrchard_DAL;
using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_BLL
{
    public  class VariableTagsMappingBll
    {

        private VariableTagsMappingDal dal = new();

        public List<VariableTagsMapping> FindAll()
        {
            return dal.FindAll();
        }

        public List<VariableTagsMapping> Get(string variableCode)
        {
            return dal.Get(variableCode);
        }

        public void Bind(string variableCode, params VariableTagsMapping[] mappings)
        {
            // 需要使用事务
            DalHelper.Helper.ExecuteTransaction(((connection, transaction) =>
            {
                dal.DeleteByVariableCode(variableCode, connection);
                foreach (var variableTagsMapping in mappings)
                {
                    dal.Insert(variableTagsMapping, connection);
                }
            }));
        }
    }
}
