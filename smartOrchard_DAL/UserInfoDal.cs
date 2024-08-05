using HmExtension.Commons.Extensions;
using smartOrchard_Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartOrchard_DAL
{
    public  class UserInfoDal
    {
        public UserInfo ResultHandler(DataRow row)
        {
            return new UserInfo
            {
                Id = row.Field<long>("id"),
                Username = row.Field<string>("username"),
                Password = row.Field<string>("password"),
                NickName = row.Field<string>("nick_name"),
                Slat = row.Field<string>("slat")
            };
        }

        public long GetUserInfoCount()
        {
            return DalHelper.Helper.ExecuteScalar<long>("select count(1) from user_info");
        }

        public int Save(UserInfo userInfo)
        {
            return DalHelper.Helper.InsertSelective(userInfo);
        }

        public List<UserInfo> ResultHandler(DataTable table)
        {
            var list = new List<UserInfo>();
            foreach (DataRow row in table.Rows)
            {
                list.Add(ResultHandler(row));
            }
            return list;
        }


        public UserInfo Login(UserInfo userInfo)
        {
            var list = DalHelper.Helper.ExecuteQuery("select * from user_info where username = @Username", ResultHandler, userInfo);
            if (list.Count == 1)
            {
                var pwd = (userInfo.Password + list[0].Slat).ToMd5();
                if (pwd == list[0].Password)
                {
                    list[0].Password = "";
                    return list[0];
                }
            }
            return null;
        }

    }
}
