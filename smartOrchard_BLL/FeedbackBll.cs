using smartOrchard_DAL;
using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_BLL
{
    namespace smartOrchard_BLL
    {
        using smartOrchard_Model;
        using System;
        using System.Collections.Generic;
        using System.Data;
        using System.Linq;
        using System.Text;
        using System.Threading.Tasks;

        namespace smartOrchard_BLL
        {
            public class FeedbackBll
            {
                private readonly FeedbackRepositoryDal feedbackRepositoryDal;

                public FeedbackBll()
                {
                    feedbackRepositoryDal = new FeedbackRepositoryDal(); // 使用默认的数据库路径  
                }

                public void SubmitFeedback(string userQuestion, string images)
                {
                    feedbackRepositoryDal.SaveFeedback(userQuestion, images);
                }
            }
        }
    }
}
            
        