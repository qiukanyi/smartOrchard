using smartOrchard_DAL;
using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_BLL
{
    public class AlarmHistoryBll
    {
        private AlarmHistoryDal _dal = new AlarmHistoryDal();

        public bool Save(AlarmHistory alarmHistory)
        {
            return _dal.Save(alarmHistory);
        }

        /*  public List<AlarmHistory> GetAlarmHistory()
          {
              return _dal.GetAlarmHistory();
          }
      }*/
    }
}
