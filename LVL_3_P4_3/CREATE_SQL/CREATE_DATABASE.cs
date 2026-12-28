using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace LVL_3_P4_3.CREATE_SQL
{
    // taskkill /f /im LVL_3_P4_3.exe
    internal class CREATE_DATABASE
    {
        public static SqlConnection conn;
        static SqlCommand cmd;
        public static string new_Db = "";
        public static int Create_New_DataBase(string Server_Name , string db_)
        {
            try
            {
                string m_SQL_DB = @"Server= .\" + Server_Name + " ;Database= master ;User Id= sa ;Password= 123;";
                conn = new SqlConnection(m_SQL_DB);
                conn.Open();
                if (CheckDBIsExists(db_))
                {
                    d(Server_Name, db_);
                    return 0;
                }
                string New_Db = @"CREATE DATABASE " + db_ + " "; // LVL_3_P4_3_Telephone_Directory
                cmd = new SqlCommand(New_Db, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                d(Server_Name , db_);
                Create_Table();
                return 2;
            }
            catch
            {
                return 1;
            }

        }
        public void OpenConn()
        {
            conn = new SqlConnection(new_Db);
            conn.Open();
        }
        public void CloesConn()
        {
            conn.Close();
        }
        private static void d(string Server_Name , string db_)
        {
            new_Db = @"Server= .\" + Server_Name + " ;Database= " + db_ + " ;User Id= sa ;Password= 123;";
            conn = new SqlConnection(new_Db);
        }
        private static bool CheckDBIsExists(string db_)
        {
            string CH = @"IF NOT EXISTS(SELECT NAME FROM SYS.DATABASES WHERE NAME = @db_ )
                            BEGIN 
                             SELECT 0
                            END 
                          ELSE 
                            BEGIN 
                             SELECT 1
                            END";
            cmd = new SqlCommand(CH, conn);
            cmd.Parameters.AddWithValue("@db_", db_);

            int t = Convert.ToInt32(cmd.ExecuteScalar());
            if (t == 1)
            {
                return true;
            }
            return false;
        }

        private static void Create_Table()
        {
            string Create_Table =
                           @"CREATE TABLE telephone_directory
                           (
                           ID_ UNIQUEIDENTIFIER PRIMARY KEY,
                           NAME_ VARCHAR(255),
                           PHONE_ VARCHAR(255)
                           )";
            conn.Open();
            cmd = new SqlCommand(Create_Table, conn);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
