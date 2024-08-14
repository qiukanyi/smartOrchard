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
            string dbFilePath = "D:\\2024年上半年作业\\二阶段智慧果园2\\smartOrchard_view\\bin\\Debug\\config\\ssql.db";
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
