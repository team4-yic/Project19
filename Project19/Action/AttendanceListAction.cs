using Project19.dao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project19.Action
{
    internal class AttendanceListAction
    {
        AttendanceListDBAccess aldba = new AttendanceListDBAccess();
        public List<Attendance> execute()
        {
            List<Attendance> list = aldba.GetAttendancesList();
            return list;
        }
    }
}
