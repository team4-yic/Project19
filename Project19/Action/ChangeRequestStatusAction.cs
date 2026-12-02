using Project19.dao;

namespace Project19.Action
{
    internal class ChangeRequestStatusAction
    {
        ChangeRequestStatusDBAccess crsdba = new ChangeRequestStatusDBAccess();

        public void execute(int requestId, int statusType)
        {
            crsdba.ChangeRequestStatus(requestId, statusType);
        }
    }
}