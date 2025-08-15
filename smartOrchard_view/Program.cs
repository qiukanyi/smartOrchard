using OpcDemo;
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
using HmExtension.Commons.Extensions;
using smartOrchard_view.UserManual;
namespace smartOrchard_view
{

    internal static class Program
    {
        //还没用上
        static void CreatDB()
        {
            var dbName = "sqq1.db";//ConfigurationManager.AppSettings["data_base"];

            // AppDomain.CurrentDomain.BaseDirectory => 得到当前应用程序的基目录
            // Environment.CurrentDirectory => 获取或设置当前工作目录的完全限定路径

            var path = Path.Combine(Environment.CurrentDirectory, "config");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            path = Path.Combine(path, dbName);

            DalHelper.Init(path);

        }

        /// <summary>
        /// 初始化数据库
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
                using(FileStream fs = new FileStream(path, FileMode.Create))
                { 
                    fs.Write(Resources.ssql, 0, Resources.ssql.Length);//这个地方记得加点东西--到时候应该会自动生成那个资源文件，生成之后再解开注释，没有就自己加
                    fs.Flush(true);
                }
            }

            // 初始化数据库访问帮助类，指定数据库文件路径
            DalHelper.Init(path);
        }
 

        /// <summary>
        /// 用来注册窗口
        /// </summary>
        static void InitWindowManager()
        {
            // 注册登录窗口，当需要时创建新的 FormLogin 实例
            WindowManager.RegisterWindow(nameof(FormLogin), () => new FormLogin());

            //注册人脸识别登录界面
            WindowManager.RegisterWindow(nameof(FormFace), () => new FormFace());

            // 注册主窗口，当需要时创建新的 FormMain 实例
            WindowManager.RegisterWindow(nameof(FormMain), () => new FormMain());

            // 注册变量映射窗口，当需要时创建新的 FormVariableMapping 实例
            WindowManager.RegisterWindow(nameof(FormVariableMapping), () => new FormVariableMapping());

            // 注册限制设置窗口，当需要时创建新的 FormLimitSetting 实例
            WindowManager.RegisterWindow(nameof(FormLimitSetting), () => new FormLimitSetting());

            //注册大棚界面
            WindowManager.RegisterWindow(nameof(FormGreenhouse), () => new FormGreenhouse());

            //注册数据报表界面
            WindowManager.RegisterWindow(nameof(FormDataReport), () => new FormDataReport());

            //注册登录视频界面
            //WindowManager.RegisterWindow(nameof(FormMP4Play), () => new FormMP4Play());

            //注册面部识别注册界面
            WindowManager.RegisterWindow(nameof(FormFaceRegiest), () => new FormFaceRegiest());

            //注册用户手册界面
            WindowManager.RegisterWindow(nameof(FormUserManual), () => new FormUserManual());

            //注册用户登录帮助界面
            WindowManager.RegisterWindow(nameof(LoginProblem), () => new LoginProblem());

            //注册组态界面帮助类
            WindowManager.RegisterWindow(nameof(CombinedProblem), () => new CombinedProblem());

            //注册其他注意事项界面
            WindowManager.RegisterWindow(nameof(Othernotes), () => new Othernotes());

            //注册关于我们界面
            WindowManager.RegisterWindow(nameof(AboutUs), () => new AboutUs());
            
            //注册问题反馈界面
            WindowManager.RegisterWindow(nameof(FormFeedback), () => new FormFeedback());

            ////注册温度调节界面
            //WindowManager.RegisterWindow(nameof(FormTemSetting), () => new FormTemSetting());
            ////注册湿度调节界面
            //WindowManager.RegisterWindow(nameof(FormHumSetting), () => new FormHumSetting());
            ////注册二氧化碳调节界面
            //WindowManager.RegisterWindow(nameof(FormCO2Setting), () => new FormCO2Setting());
            ////注册光照调节界面
            //WindowManager.RegisterWindow(nameof(FormLightSetting), () => new FormLightSetting());
            ////注册大棚界面
            //WindowManager.RegisterWindow(nameof(FormGreenhouse), () => new FormGreenhouse());
        }

        /// <summary>
        /// 显示报警历史记录
        /// </summary>
        /// <param name="alarmHistory"></param>
        static void SendAlarm(AlarmHistory alarmHistory)
        {
            // 创建 AlarmHistoryBll 实例

            AlarmHistoryBll ahb = new AlarmHistoryBll();

            // 调用 Save 方法保存告警历史记录
            ahb.Save(alarmHistory);

            if (alarmHistory != null)
            {
                // 将告警历史记录通过 WindowManager 设置为参数，用于在窗口间传递告警信息
                WindowManager.SetParameter("alarm", "addAlarm", alarmHistory);
            }
        }

        /// <summary>
        /// 通过监听 OPC 数据变化事件，
        /// 记录变量的历史数据，
        /// 并根据设定的阈值判断和处理变量的变化趋势，
        /// 实现了对变量状态变化的监控和报警功能。
        /// </summary>
        private static void InitVariableHistory()
        {
            // 实例化业务逻辑类
            VariableTagsMappingBll vtmb = new VariableTagsMappingBll();
            VariableHistoryBll vhb = new VariableHistoryBll();
            VariableInfoBll vib = new VariableInfoBll();

            // 获取所有变量标签映射关系
            var variableTagsMappings = vtmb.FindAll();

            // 创建变量标签与变量代码的映射字典
            var propertyItemMapping = new Dictionary<string, string>();

            foreach (var vtm in variableTagsMappings)
            {
                propertyItemMapping[vtm.TagId] = vtm.VariableCode;
            }

            // 监听 OPC 数据变化事件
            OpcHelper.OnDataChanged += item =>
            {
                // 根据变量名查找对应的变量代码
                if (propertyItemMapping.TryGetValue(item.ItemName, out var variableCode))
                {
                    // 插入变量历史记录
                    vhb.Insert(variableCode, $"{item.OldValue?.Value}", $"{item.Value?.Value}");

                    // 解析旧值和新值
                    double.TryParse($"{item.OldValue?.Value}", out var oldValue);
                    double.TryParse($"{item.Value?.Value}", out var newValue);

                    // 如果旧值和新值都为零，则不处理
                    if (oldValue == 0 && newValue == 0)
                    {
                        return;
                    }

                    // 获取变量信息
                    var variableInfo = vib.Get(variableCode);
                    if (variableInfo == null) return;

                    // 判断变化趋势，并触发相应的报警
                    if (oldValue == 0 || oldValue < newValue)
                    {
                        // 上升趋势
                        if (newValue > variableInfo.HighHighLimit)
                        {
                            // 触发高高限报警
                            SendAlarm(new AlarmHistory()
                            {
                                VariableCode = variableCode,
                                AlarmValue = newValue,
                                AlarmType = AlarmType.HighHighLimit,
                                AlarmTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                        }
                        else if (newValue > variableInfo.HighLimit)
                        {
                            // 触发高限报警
                            SendAlarm(new AlarmHistory()
                            {
                                VariableCode = variableCode,
                                AlarmValue = newValue,
                                AlarmType = AlarmType.HighLimit,
                                AlarmTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                        }
                    }
                    else if (oldValue > newValue)
                    {
                        // 下降趋势
                        if (newValue < variableInfo.LowLowLimit)
                        {
                            // 触发低低限报警
                            SendAlarm(new AlarmHistory()
                            {
                                VariableCode = variableCode,
                                AlarmValue = newValue,
                                AlarmType = AlarmType.LowLowLimit,
                                AlarmTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                        }
                        else if (newValue < variableInfo.LowLimit)
                        {
                            // 触发低限报警
                            SendAlarm(new AlarmHistory()
                            {
                                VariableCode = variableCode,
                                AlarmValue = newValue,
                                AlarmType = AlarmType.LowLimit,
                                AlarmTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                        }
                    }
                }
            };
        }
        /// <summary>
        /// 初始化OPC
        /// </summary>
        public static void InitOpc()
        {
            // 检查必要的配置项是否存在(主机,服务名,组名,标记名)
            if (string.IsNullOrWhiteSpace(Properties.Settings.Default.OPC_HOST))
            {
                return; // 如果主机名为空或空白，直接返回，不执行后续操作
            }

            if (string.IsNullOrWhiteSpace(Properties.Settings.Default.OPC_PROGID))
            {
                return; // 如果服务名为空或空白，直接返回，不执行后续操作
            }

            // 当连接状态改变时的回调函数
            OpcHelper.OnConnectedChange += conn =>
            {
                if (conn)
                {
                    // 获取所有的属性项
                    var propertyItems = OpcHelper.GetNodes();

                    // 获取配置文件中的标记列表并转换为列表
                    var tags = Properties.Settings.Default.OPC_TAGS.Split(',').ToList();

                    // 遍历所有的属性项
                    foreach (var item in propertyItems)
                    {
                        // 如果标记列表包含当前项的名称，则订阅该项
                        item.IsSubscribed = tags.Contains(item.ItemName);
                    }
                }
            };

            // 使用配置文件中的主机和服务名进行连接
            OpcHelper.Connected(Properties.Settings.Default.OPC_HOST, Properties.Settings.Default.OPC_PROGID);
        }


        ///<summary>
        /// 变量那个Resoyrces写好就可以解开
        /// </summary>
        private static void InitVariable()
        {
            var variableInfos = Resources.VARIABLE_INFOS.FromJson<VariableInfo[]>();
            var variableInfoBll = new VariableInfoBll();
            foreach (var variableInfo in variableInfos)
            {
                variableInfoBll.Save(variableInfo);
            }
        }






        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {

            //自己写了哪个方法，自己解封
            InitDataBase();
            InitWindowManager();
            InitVariable();
            InitVariableHistory();
            InitOpc();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormLogin());
        }

    }
}
