using Project19.dao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;

namespace Project19.Action
{
    internal class GetOrverTimeAction
    {
        SearchStaffDBAccess sstdba = new SearchStaffDBAccess();
        SearchAttendanceDBAccess sadba = new SearchAttendanceDBAccess();
        SearchShiftDBAccess sshdba = new SearchShiftDBAccess();


        //===============================================================
        //　月毎と日付毎を切り替える処理がないので書く
        //===============================================================

        public List<List<string>> execute(string date)
        {
            List<List<string>> list = new List<List<string>>();

            if (string.IsNullOrEmpty(date))
            {
                list = monthSearch();
            }
            else
            {
                list = dateSearch();
            }


            return list;
        }

        public List<List<string>> monthSearch()
        {
            List<List<string>> list = new List<List<string>>();
            return list;
        }

        public List<List<string>> dateSearch()
        {
            List<List<string>> list = new List<List<string>>();

            List<Staff> staffList = sstdba.GetSearchStaffList("", "", "", "");
            foreach (Staff staff in staffList)
            {
                List<List<string>> attendancesList = sadba.SearchAttendance(staff.StaffID.ToString(), "");
                foreach(List<string> attendance in attendancesList)
                {
                    List<Shift> shift = sshdba.ShiftSearch(staff.StaffID.ToString(), attendance[2]);
                    TimeSpan orverTime = new TimeSpan();
                    if (shift.Count > 0) 
                    {
                        orverTime = (TimeOnly.Parse(attendance[4]) - TimeOnly.Parse(attendance[3])) 
                            - (TimeOnly.Parse(shift[0].EndTime) - TimeOnly.Parse(shift[0].StartTime));
                    }
                    else
                    {
                        orverTime = (TimeOnly.Parse(attendance[4]) - TimeOnly.Parse(attendance[3]))
                            - (TimeOnly.Parse("08:00:00") - TimeOnly.Parse("00:00:00"));
                    }
                    List<string> row = new List<string>();
                    row.Add(staff.FullName);
                    // ここから下に overtime を stringにする処理を書いてaddする。
                }
            }


            return list;
        }
    }
}
