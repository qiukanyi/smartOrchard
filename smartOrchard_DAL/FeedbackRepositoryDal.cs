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
        private readonly string connectionString;

        public FeedbackRepositoryDal()
        {
            string dbFilePath = "D:\\Visual Studio\\二阶段课程\\19智能果园\\智慧果园系统\\smartOrchard_view\\bin\\Debug\\config\\ssql.db";
            connectionString = $"Data Source={dbFilePath};Version=3;";
        }

        public void SaveFeedback(string userQuestion, string images)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string insertSql = "INSERT INTO Feedback (Question, Images) VALUES (@Question, @Images)";
                using (var command = new SQLiteCommand(insertSql, connection))
                {
                    command.Parameters.AddWithValue("@Question", userQuestion);
                    command.Parameters.AddWithValue("@Images", images);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
