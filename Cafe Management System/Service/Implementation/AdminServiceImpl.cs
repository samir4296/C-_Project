using Cafe_Management_System.DB_Connection;
using Cafe_Management_System.Service.Interface;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafe_Management_System.Service.Implementation
{
    internal class AdminServiceImpl:IAdminService
    {
        public bool Login(string userName, string pass)
        {
            try
            {
                if (DbConnection.connection == null || DbConnection.connection.State != System.Data.ConnectionState.Open)
                {
                    DbConnection.connection.Open();
                }

                string query = "SELECT * FROM user_admin";

                MySqlCommand statement = new MySqlCommand(query, DbConnection.connection);

                MySqlDataReader rs = statement.ExecuteReader();

                while (rs.Read())
                {
                    if (userName.Equals(rs.GetString(1)) && pass.Equals(rs.GetString(3)))
                    {
                        rs.Close();
                        return true;
                    }
                    else
                    {
                        rs.Close();
                        return false;
                    }
                }

                rs.Close();
            }
            catch (MySqlException e)
            {
                Console.WriteLine("SQL Exception: " + e.Message);
            }
            return false;
        }
    }
}
