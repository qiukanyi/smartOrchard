using smartOrchard_DAL;
using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static smartOrchard_DAL.DataReportDal;

namespace smartOrchard_BLL
{
    public class DataReportBll
    {
        private DataReportDal _dataReportDal = new DataReportDal();

        //定义委托
        public delegate void DataReportChangedEventHandler(object sender, DataReportChangedEventArgs e);
        // 事件参数类
        public class DataReportChangedEventArgs : EventArgs
        {
            public DataReport ChangedDataReport { get; }

            public DataReportChangedEventArgs(DataReport dataReport)
            {
                ChangedDataReport = dataReport;
            }
        }
        //定义更改事件
        public static event DataReportChangedEventHandler DataReportChanged;

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="variableInfo"></param>
        /// <returns></returns>
        public bool Save(DataReport dataReport)
        {
            bool isSaved = false;
            if (_dataReportDal.Exists(dataReport.Id))
            {
                isSaved = _dataReportDal.Update(dataReport) > 0;
            }
            else
            {
                isSaved = _dataReportDal.Insert(dataReport) > 0;
            }
            if (isSaved)
            {
                OnDataReportChanged(new DataReportChangedEventArgs(dataReport));
            }

            return isSaved;
        }

        protected static void OnDataReportChanged(DataReportChangedEventArgs e)
        {
            DataReportChanged?.Invoke(null, e);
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
