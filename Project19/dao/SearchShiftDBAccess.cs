using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Project19.dao
{
    internal class SearchShiftDBAccess : SQLServerConnection
    {
        public List<Shift> ShiftSearch(string id, string date)
        {
            List<Shift> shiftList = new List<Shift>();

            SqlConnection con = CreateConnection();
            string sql = "SELECT * FROM Shifts";

            if (!string.IsNullOrEmpty(id))
            {
                sql += " WHERE Attendance.StaffID = @staffId";

            }
            if (!string.IsNullOrEmpty(date))
            {
                if (sql.Contains("WHERE"))
                {
                    sql += " AND Shifts.ShiftDate = @shiftDate";
                }
                else
                {
                    sql += " WHERE Shifts.ShiftDate = @shiftDate";
                }
            }
            Debug.WriteLine("接続成功");
            using (SqlCommand command = new SqlCommand(sql, con))
            {
                try
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        command.Parameters.AddWithValue("@StaffID", int.Parse(id));
                        command.Parameters.AddWithValue("@ShiftDate", date);
                        while (reader.Read())
                        {
                            int shiftId = (int)reader["ShiftID"];
                            int staffId = (int)reader["StaffID"];
                            string shiftDate = (string)reader["ShiftDate"];
                            string startTime = (string)reader["StartTime"];
                            string endTime = (string)reader["EndTime"];
                            string status = (string)reader["Status"];
                            Shift shift = new Shift(shiftId, staffId, shiftDate, startTime, endTime, status);

                            shiftList.Add(shift);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("取得に失敗しました");
                    Debug.WriteLine(ex.Message.ToString());
                    con.Close();
                    return shiftList;
                }
                Debug.WriteLine("取得に成功しました");
            }
            con.Close();
            return shiftList;
        }
    }
}
