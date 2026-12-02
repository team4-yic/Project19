using Project19.dao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project19.Action
{
    internal class ShiftListAction
    {
        ShiftListDBAccess sldba = new ShiftListDBAccess();
        public List<Shift> execute()
        {
            List<Shift> list = sldba.GetShiftList();
            return list;
        }
    }
}
