using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ekz13
{
    internal class DB
    {
        private static DB instance = null;

        MySqlConnection connection = new MySqlConnection("server=127.0.0.1; port=3306; username=root; password=qwert0707; database=my_localhost_ekz");

        public static DB GetInstance() 
        {
            if (instance != null) 
            { return instance; }

            else
            {
                instance = new DB();
                instance.OpenConnection();
                return instance;
            }
        }

        private void OpenConnection()
        {
            if (connection.State == System.Data.ConnectionState.Closed)
            connection.Open();
        }
        public MySqlConnection GetConnection() { return connection; }
    }
}
