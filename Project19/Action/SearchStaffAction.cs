using Project19.dao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project19.Action
{
    internal class SearchStaffAction
    {
        SearchStaffDBAccess ssdba = new SearchStaffDBAccess();
        public List<Staff> execute(string userName, string fullName, string email, string phoneNumber)
        {
            List<Staff> list = ssdba.GetSearchStaffList(userName, fullName, email, phoneNumber);
            return list;
        }
    }
}
