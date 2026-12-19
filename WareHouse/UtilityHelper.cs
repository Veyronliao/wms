using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WareHouseManagerSystem
{
    public static class UtilityHelper
    {
        public static string GenerateInstoreNo()
        {
            var date = DateTime.Now.ToString("yyyyMMdd");
            var seq = DateTime.Now.ToString("HHmmssfff"); // 时分秒毫秒
            return $"RK{date}{seq}";
        }
    }
}
