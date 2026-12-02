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
        ChangeRequestStatusDBAccess csda = new ChangeRequestStatusDBAccess();
        public void execute(string staffId, string date, string startTime, string endTime, int requestId)
        {
            sadba.ShiftAdd(staffId, date, startTime, endTime);

            if (requestId != -1)
            {
                csda.ChangeRequestStatus(requestId, 0);
            }
        }
    }
}
