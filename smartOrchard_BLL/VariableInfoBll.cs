using smartOrchard_DAL;
using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_BLL
{
    public class VariableInfoBll
    {
        private VariableInfoDal _variableInfoDal = new VariableInfoDal();


        public bool Save(VariableInfo variableInfo)
        {
            if (_variableInfoDal.Exists(variableInfo.Code))
            {
                return _variableInfoDal.Update(variableInfo) > 0;
            }
            else
            {
                return _variableInfoDal.Insert(variableInfo) > 0;
            }
        }

        public VariableInfo Get(string code)
        {
            return _variableInfoDal.Get(code);
        }

        public List<VariableInfo> FindAll(VariableInfo variable = null)
        {
            return _variableInfoDal.FindAll(variable);
        }
        

    }
}
