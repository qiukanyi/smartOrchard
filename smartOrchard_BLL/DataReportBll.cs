using smartOrchard_DAL;
using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_BLL
{
    public class DataReportBll
    {
        private DataReportDal _dataReportDal = new DataReportDal();

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="variableInfo"></param>
        /// <returns></returns>
        public bool Save(DataReport dataReport)
        {
            if (_dataReportDal.Exists(dataReport.Id))
            {
                return _dataReportDal.Update(dataReport) > 0;
            }
            else
            {
                return _dataReportDal.Insert(dataReport) > 0;
            }
        }

        /// <summary>
        /// 获取报表
        /// </summary>
        /// <returns></returns>
        public List<DataReport> FindAll()
        {
            return _dataReportDal.FindAll();
        }

        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<DataReport> Get(string id)
        {
            return _dataReportDal.Get(id);
        }

    }
}
