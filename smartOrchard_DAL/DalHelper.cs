using Helper;
using System.Collections;
using System.Data.SQLite;
using System.Globalization;
using smartOrchard_DAL.Properties;
using System;

namespace smartOrchard_DAL
{
    public  class DalHelper
    {
        public static DBHelper Helper { get; private set; }

        public static void InitDataBase()
        {
            var rs = Sqls.ResourceManager.GetResourceSet(CultureInfo.CurrentCulture, true, true);
            if (rs == null)
            {
                return;
            }
            foreach (DictionaryEntry o in rs)
            {
                Console.WriteLine($"key:{o.Key} value:{o.Value}");
            }
        }

        public static void Init(string dataBaseName)
        {
            var connectionString = new SQLiteConnectionStringBuilder()
            {

                DataSource = dataBaseName,   
                
            }.ConnectionString;
            Helper = new DBHelper(() => new SQLiteConnection(connectionString),
                (name, value) => new SQLiteParameter(name, value))
            {
                IsPrintParameters = true,
                IsPrintSql = true,
                IsPrintResult = true
            };

            // 创建数据库表结构
            var rs = Sqls.ResourceManager.GetResourceSet(CultureInfo.CurrentCulture, true, true);
            foreach (DictionaryEntry entry in rs)
            {
                Helper.ExecuteNonQuery(entry.Value.ToString());
            }

        }
    }
}
