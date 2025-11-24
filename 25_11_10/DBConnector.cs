using Google.Protobuf;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25_11_10
{
    internal class DBConnector
    {
        private string _connectionStr;


        public DBConnector(string host, int port, string database, string username, string password)
        {
            _connectionStr = $"Server={host}; Port={port};Database={database};" +
                $"User Id={username};Password={password};";
        }

        public bool ConectionTest()
        {

            try
            {
                using (var conn = new MySqlConnection(_connectionStr))
                {
                    conn.Open();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public DataTable Query(string sql)
        {
            using (var conn = new MySqlConnection(_connectionStr))
            {
                conn.Open();
                var cmd = new MySqlCommand(sql, conn);
                var reader = cmd.ExecuteReader();

                var table = new DataTable();
                table.Load(reader);
                return table;
            }
        }

        public int InsertMenu(string menu, int price)
        {
            using (var conn = new MySqlConnection(_connectionStr))
            {
                conn.Open();

                var query = "insert into menu_list(menu, price) values (@menu, @price);";

                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@menu", menu);
                cmd.Parameters.AddWithValue("@price", price);
                return cmd.ExecuteNonQuery();

            }
        }
    }
}



