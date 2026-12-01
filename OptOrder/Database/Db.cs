using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace OptOrder
{
    public static class Db
    {
        public static SQLiteConnection Open ()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "optorders.db");
            var conn = new SQLiteConnection("Data Source=" + path + ";Version=3;");
            conn.Open();
            return conn;
        }
    }
}
