using System;
using System.Drawing;
using System.Windows.Forms;
using AntdUI;
using Message = AntdUI.Message;

namespace smartOrchard_view
{
    public static  class MessageExtension
    {
        public static void ErrorMsg(this Form form, string msg, Font font = null, int? autoClose = null)
        {
            Message.error(form, msg, font, autoClose);
        }

        public static void InfoMsg(this Form form, string msg, Font font = null, int? autoClose = null)
        {
            Message.info(form, msg, font, autoClose);
        }

        public static void SuccessMsg(this Form form, string msg, Font font = null, int? autoClose = null)
        {
            Message.success(form, msg, font, autoClose);
        }

        public static void WarnMsg(this Form form, string msg, Font font = null, int? autoClose = null)
        {
            Message.warn(form, msg, font, autoClose);
        }

        public static void LoadingMsg(this Form form, Action<Message.Config> call, string msg, Font font = null,
            int? autoClose = null)
        {
            Message.loading(form, msg, call, font, autoClose);
        }
    }
}
