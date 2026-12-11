using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class clsUserData
    {
        public static bool GetUserInfoByUserID(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Users where UserID =  @UserID";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@UserID", UserID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];

                    IsFound = true;
                }
                reader.Close();

            }

            catch (Exception ex)
            {
                IsFound = false;
            }

            finally
            {
                connection.Close();
            }

            return IsFound;
        }
        public static bool GetUserInfoByPersonID(  int PersonID , ref int UserID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Users where PersonID =  @PersonID";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@PersonID", PersonID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    UserID = (int)reader["UserID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];

                    IsFound = true;
                }
                reader.Close();

            }

            catch (Exception ex)
            {
                IsFound = false;
            }

            finally
            {
                connection.Close();
            }

            return IsFound;
        }
        public static bool IsUserExist(int UserID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select found=1 from Users where UserID =  @UserID";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@UserID", UserID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                IsFound = reader.HasRows;
                reader.Close();

            }

            catch (Exception ex)
            {
                IsFound = false;
            }

            finally
            {
                connection.Close();
            }

            return IsFound;
        }
        public static bool IsUserExist(string UserName)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select found=1 from Users where UserName =  @UserName";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@UserName", UserName);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                IsFound = reader.HasRows;
                reader.Close();

            }

            catch (Exception ex)
            {
                IsFound = false;
            }

            finally
            {
                connection.Close();
            }

            return IsFound;
        }
        public static bool IsUserExistForPersonID(int PersonID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select found=1 from Users where PersonID =  @PersonID";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@PersonID", PersonID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                IsFound = reader.HasRows;
                reader.Close();

            }

            catch (Exception ex)
            {
                IsFound = false;
            }

            finally
            {
                connection.Close();
            }

            return IsFound;
        }
        public static int AddNewUser(int PersonID,  string UserName,  string Password,  bool IsActive)
        {
            int UserID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
INSERT INTO Users (PersonID, UserName, Password, IsActive)
                     VALUES (@PersonID, @UserName, @Password, @IsActive);
                     SELECT SCOPE_IDENTITY();
";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString() , out int InsertedUserID))
                {
                    UserID = InsertedUserID;
                }

            }

            catch (Exception ex)
            {
            }

            finally
            {
                connection.Close();
            }
            return UserID;
        }
        public static bool UpdateUser(int UserID , int PersonID,  string UserName,  string Password, bool IsActive)
        {
            bool isUpdated = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
UPDATE Users 
                     SET PersonID = @PersonID, 
                         UserName = @UserName, 
                         Password = @Password, 
                         IsActive = @IsActive 
                     WHERE UserID = @UserID
";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);


            try
            {
                connection.Open();

                int RowsEffected = command.ExecuteNonQuery();

                if(RowsEffected > 0)
                {
                    isUpdated = true;
                }
            }

            catch (Exception ex)
            {
                isUpdated = false;
            }

            finally
            {
                connection.Close();
            }

            return isUpdated;
        }
        public static bool ChangePassword(int UserID, string NewPassword)
        {
            bool isUpdated = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
UPDATE Users 
                       set  Password = @NewPassword
                     WHERE UserID = @UserID
";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@NewPassword", NewPassword);

            try
            {
                connection.Open();

                int RowsEffected = command.ExecuteNonQuery();

                if (RowsEffected > 0)
                {
                    isUpdated = true;
                }
            }

            catch (Exception ex)
            {
                isUpdated = false;
            }

            finally
            {
                connection.Close();
            }

            return isUpdated;
        }
        public static DataTable GetAllUsers()
        {

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"
SELECT Users.UserID, Users.PersonID,  FullName =  People.FirstName +' ' + People.SecondName + ' '+ ISNULL( People.ThirdName, '') + ' '  + People.LastName , Users.UserName , Users.IsActive
FROM     People INNER JOIN
                  Users ON People.PersonID = Users.PersonID
";

            SqlCommand command = new SqlCommand(query, connection);

            DataTable table = new DataTable();


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    table.Load(reader);
                }
                reader.Close();

            }

            catch (Exception ex)
            {

            }

            finally
            {
                connection.Close();
            }
            return table;
        }
        public static bool DeleteUser(int UserID)
        {
            bool isdeleted = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "delete  from Users Where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                int RowsEffected = command.ExecuteNonQuery();

                if (RowsEffected > 0)
                {
                    isdeleted = true;
                }

            }

            catch (Exception ex)
            {
                isdeleted = false;
            }

            finally
            {
                connection.Close();
            }
            return isdeleted;
        }
        public static bool GetUserInfoByUsernameAndPassword(ref int UserID, ref int PersonID, string UserName, string Password, ref bool IsActive)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Users where UserName = @UserName and Password = @Password";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    IsActive = (bool)reader["IsActive"];

                    IsFound = true;
                }
                reader.Close();

            }

            catch (Exception ex)
            {
                IsFound = false;
            }

            finally
            {
                connection.Close();
            }

            return IsFound;
        }



    }
}
