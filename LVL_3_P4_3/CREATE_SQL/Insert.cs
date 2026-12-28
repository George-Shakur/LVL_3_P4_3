using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LVL_3_P4_3.CREATE_SQL
{
    internal class Insert
    {
        public CREATE_DATABASE Conne_Plus;
        SqlCommand Command_plus;

        public Insert()
        {
            Conne_Plus = new CREATE_DATABASE();
        }
        public bool InsertName(string Name, string phone)
        {
            try
            {
                Conne_Plus.OpenConn();

                Guid na = Guid.NewGuid();
                string Qur_Insert_name = "INSERT INTO telephone_directory VALUES ('" + na + "','" + Name + "' , '" + phone + "' )";
                Command_plus = new SqlCommand(Qur_Insert_name, CREATE_DATABASE.conn);
                Command_plus.ExecuteNonQuery();

                Conne_Plus.CloesConn();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool deleteName(string Name)
        {
            try
            {
                Conne_Plus.OpenConn();
                string Qur_Insert_name = "DELETE telephone_directory WHERE NAME_ = @Name";

                Command_plus = new SqlCommand(Qur_Insert_name, CREATE_DATABASE.conn);
                Command_plus.Parameters.AddWithValue("@Name", Name);

                Command_plus.ExecuteNonQuery();

                Conne_Plus.CloesConn();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool EdaitName(string Name_old, string phone_old, string Name_new, string phone_new)
        {
            try
            {
                Conne_Plus.OpenConn();
                string Qur_Insert_name = "UPDATE telephone_directory SET NAME_ = @NameNew , PHONE_ = @PhoneNew WHERE NAME_ = @NameOld AND PHONE_ = @PhoneOld ";

                Command_plus = new SqlCommand(Qur_Insert_name, CREATE_DATABASE.conn);
                Command_plus.Parameters.AddWithValue("@NameOld", Name_old);
                Command_plus.Parameters.AddWithValue("@PhoneOld", phone_old);
                Command_plus.Parameters.AddWithValue("@NameNew", Name_new);
                Command_plus.Parameters.AddWithValue("@PhoneNew", phone_new);

                Command_plus.ExecuteNonQuery();

                Conne_Plus.CloesConn();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public SqlDataReader reader;
        public bool researchName(string Name)
        {
            try
            {

                Conne_Plus.OpenConn();
                string Qur_Insert_name = "SELECT NAME_ , PHONE_ FROM telephone_directory WHERE NAME_ = @Name ";

                Command_plus = new SqlCommand(Qur_Insert_name, CREATE_DATABASE.conn);
                Command_plus.Parameters.AddWithValue("@Name", Name);

                Command_plus.ExecuteNonQuery();
                reader = Command_plus.ExecuteReader();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public SqlDataReader readershowall;
        public bool showallName()
        {
            try
            {
                Conne_Plus.OpenConn();
                string Qur_Insert_name = "SELECT * FROM telephone_directory";
                Command_plus = new SqlCommand(Qur_Insert_name, CREATE_DATABASE.conn);

                Command_plus.ExecuteNonQuery();
                readershowall = Command_plus.ExecuteReader();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
