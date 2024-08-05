using HmExtension.Commons.Extensions;
using smartOrchard_DAL;
using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_BLL
{
    public  class UserInfoBll
    {

        public static readonly UserInfoDal dal = new();

        public UserInfo Login(string username, string password)
        {
            var userInfoCount = dal.GetUserInfoCount();
            if (userInfoCount == 0)
            {
                var userInfo = new UserInfo()
                {
                    Username = "admin",
                    NickName = "管理员",
                    Slat = Guid.NewGuid().ToString().Substring(0, 6)
                };
                userInfo.Password = (password + userInfo.Slat).ToMd5();
                dal.Save(userInfo);
            }

            return dal.Login(new UserInfo()
            {
                Username = username,
                Password = password
            });
        }
    }
}
