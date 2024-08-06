using smartOrchard_BLL;
using smartOrchard_DAL;
using smartOrchard_Model;
using smartOrchard_view.Properties;
using smartOrchard_view.Settings;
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
        /// 数据库
        /// </summary>
        /// 主要功能：
        //从配置中获取数据库名称。
        //构建数据库文件的路径，将其放置在当前应用程序的配置目录下。
        //如果配置目录不存在，则创建该目录。
        //将数据库文件名加入到路径中，形成完整的数据库文件路径。
        //如果数据库文件不存在，则使用文件流创建数据库文件，并写入预设的初始化数据。
        //使用 DalHelper.Init(path) 初始化数据库访问帮助类，指定数据库文件路径。
        static void InitDataBase()
        {
            // 获取数据库名称
            var dbName = ConfigurationManager.AppSettings["data_base"];

            // 构建数据库文件路径，存放在当前应用程序的配置目录下
            var path = Path.Combine(Environment.CurrentDirectory, "config");

            // 如果配置目录不存在，则创建
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            // 将数据库文件名加入路径中
            path = Path.Combine(path, dbName);

            // 如果数据库文件不存在，则创建并初始化
            if (!File.Exists(path))
            {
                // 使用文件流创建数据库文件，并写入初始化数据
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    //fs.Write(Resources., 0, Resources.igss.Length);//这个地方记得加点东西--到时候应该会自动生成那个资源文件，生成之后再解开注释，没有就自己加
                   // fs.Flush(true);
                }
            }

            // 初始化数据库访问帮助类，指定数据库文件路径
            DalHelper.Init(path);
        }

        static void InitWindowManager()
        {
            // 注册登录窗口，当需要时创建新的 FormLogin 实例
            WindowManager.RegisterWindow(nameof(FormLogin), () => new FormLogin());

            // 注册主窗口，当需要时创建新的 FormMain 实例
            WindowManager.RegisterWindow(nameof(FormMain), () => new FormMain());

            // 注册变量映射窗口，当需要时创建新的 FormVariableMapping 实例
            WindowManager.RegisterWindow(nameof(FormVariableMapping), () => new FormVariableMapping());

            // 注册限制设置窗口，当需要时创建新的 FormLimitSetting 实例
            WindowManager.RegisterWindow(nameof(FormLimitSetting), () => new FormLimitSetting());
        }


        static void SendAlarm(AlarmHistory alarmHistory)
        {
            // 创建 AlarmHistoryBll 实例

            AlarmHistoryBll ahb = new AlarmHistoryBll();

            // 调用 Save 方法保存告警历史记录
            ahb.Save(alarmHistory);

            // 将告警历史记录通过 WindowManager 设置为参数，用于在窗口间传递告警信息
            WindowManager.SetParameter("alarm", "addAlarm", alarmHistory);
        }









        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormVariableMapping());
        }
    }
}
