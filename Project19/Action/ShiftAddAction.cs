using Project19.dao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project19.Action
{
    internal class ShiftAddAction
    {
        ShiftAddDBAccess sadba = new ShiftAddDBAccess();
        public void execute(string staffId, string date, string startTime, string endTime)
        {
            sadba.ShiftAdd(staffId, date, startTime, endTime);
        }
    }
}
