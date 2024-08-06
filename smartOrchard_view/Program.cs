using smartOrchard_view.Settings;
using System;
using System.Collections.Generic;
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
            //InitWindowManager();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormLogin());
        }

        /*static void InitWindowManager()
        {
            WindowManager.RegisterWindow(nameof(FormLogin), () => new FormLogin());
            WindowManager.RegisterWindow(nameof(FormMain), () => new FormMain());
            WindowManager.RegisterWindow(nameof(FormVariableMapping), () => new FormVariableMapping());
            WindowManager.RegisterWindow(nameof(FormLimitSetting), () => new FormLimitSetting());
            WindowManager.RegisterWindow(nameof(FormOpcSetting), () => new FormOpcSetting());
        }*/
    }
}
