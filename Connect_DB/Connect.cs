using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppJoud22.Connect_DB
{
    internal class Connect
    {
        static void Main()
        {

        string connectionString = "Server=DESKTOP-S2Q0F3V\\MSSQLSERVERJ;Database=HR;User Id=sa;Password=123;";

        string query = "select Id,FullName,Grade from Students";

        using(SqlConnection conn = new SqlConnection(connectionString))
        {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query,conn);
            SqlDataReader reader=    cmd.ExecuteReader();

                int X = 1;
                while (X <= 3) 

                {
                    reader.Read();

                    int id=Convert.ToInt32(reader["ID"]);
                    string name= reader["last_name"].ToString();
                    double grade = Convert.ToDouble(reader["salary"]);

                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine();
                    X++;
                }


                conn.Close();



        }
        Console.ReadKey();
    }  
}
}



