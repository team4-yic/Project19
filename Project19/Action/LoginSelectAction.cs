using Project19.dao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project19.Action
{
    internal class LoginSelectAction
    {
        LoginSelectDBAccess lsdba = new LoginSelectDBAccess();
        public string execute(string userName)
        {
            string list = lsdba.PasswordSelect(userName);
            return list;
        }
    }
}
