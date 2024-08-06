using smartOrchard_DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smartOrchard_view
{

    internal static class Program
    {
      
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            InitDataBase();
            Application.Run(new FormLogin ());
        }

        static void InitDataBase()
        {
            var dbName = ConfigurationManager.AppSettings["data_base"];
            // AppDomain.CurrentDomain.BaseDirectory => 得到当前应用程序的基目录
            // Environment.CurrentDirectory => 获取或设置当前工作目录的完全限定路径
            var path = Path.Combine(Environment.CurrentDirectory, "config");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            DalHelper.Init(Path.Combine(path, dbName));
        }
    }
}
