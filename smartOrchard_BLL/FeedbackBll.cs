using smartOrchard_DAL;
using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_BLL
{
    public class FeedbackBll
    {
        private readonly FeedbackRepositoryDal feedbackRepository; // 数据访问层的实例  

        public FeedbackBll()
        {
            feedbackRepository = new FeedbackRepositoryDal(); // 实例化数据访问层  
            feedbackRepository.InitializeDatabase(); // 初始化数据库  
        }

        // 提交用户反馈  
        public void SubmitFeedback(string userQuestion, string imagePath)
        {
            try
            {
                var feedback = new Feedback
                {
                    UserQuestion = userQuestion, // 设置用户问题  
                    ImagePath = imagePath // 设置图像路径  
                };

                feedbackRepository.CreateFeedback(feedback); // 持久化数据  
            }
            catch (Exception ex) // 捕获异常  
            {
                // 记录或处理异常  
                throw new ApplicationException("提交反馈时发生错误", ex); // 抛出新的应用程序异常  
            }
        }

    }
}
