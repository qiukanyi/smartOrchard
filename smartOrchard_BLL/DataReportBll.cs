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

        #region 委托与事件
        //定义委托
        /* DataReportChangedEventHandler定义了事件处理程序必须遵循的签名。
         * 它允许我们将方法链接到事件上，这样当事件被触发时，链接的方法（即事件处理程序）将被执行。*/
        public delegate void DataReportChangedEventHandler(object sender, DataReportChangedEventArgs e);

        //定义事件参数类,用于传递与事件相关的数据
        /* DataReportChangedEventArgs包含了一个DataReport类型的属性ChangedDataReport，
         * 它携带了触发事件时相关的数据报告信息*/
        public class DataReportChangedEventArgs : EventArgs
        {
            public DataReport ChangedDataReport { get; }
            public DataReportChangedEventArgs(DataReport dataReport)
            {
                ChangedDataReport = dataReport;
            }
        }

        //定义更改事件
        /*事件本身是基于委托的，它作为类的一个成员存在，允许对象订阅和接收事件通知*/
        public static event DataReportChangedEventHandler DataReportChanged; 
        #endregion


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

        //用于触发事件的方法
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
