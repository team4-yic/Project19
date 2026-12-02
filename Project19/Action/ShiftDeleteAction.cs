using Project19.dao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project19.Action
{
    internal class ShiftDeleteAction
    {
        ShiftDeleteDBAccess sadba = new ShiftDeleteDBAccess();
        public void execute(int id)
        {
            sadba.ShiftDelete(id);
        }
    }
}
