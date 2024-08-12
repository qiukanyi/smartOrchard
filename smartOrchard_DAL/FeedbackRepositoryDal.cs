using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_DAL
{
    public class FeedbackRepositoryDal
    {
        private string connectionString = "Data Source=ssql.db;Version=3;"; // 数据库连接字符串  

        // 创建新反馈  
        public void CreateFeedback(Feedback feedback)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open(); // 打开数据库连接  

                // 插入反馈的SQL命令  
                using (var command = new SQLiteCommand("INSERT INTO Feedback (UserQuestion, ImagePath) VALUES (@question, @imagePath)", connection))
                {
                    command.Parameters.AddWithValue("@question", feedback.UserQuestion); // 添加用户问题参数  
                    command.Parameters.AddWithValue("@imagePath", feedback.ImagePath); // 添加图像路径参数  
                    command.ExecuteNonQuery(); // 执行插入操作  
                }
            }
        }

        // 初始化数据库，创建表格  
        public void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open(); // 打开数据库连接  

                // 创建反馈表的SQL命令  
                var command = new SQLiteCommand("CREATE TABLE IF NOT EXISTS Feedback (Id INTEGER PRIMARY KEY AUTOINCREMENT, UserQuestion TEXT, ImagePath TEXT, CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP)", connection);
                command.ExecuteNonQuery(); // 执行表创建操作  
            }
        }
    }
}
