using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace MovieFilmTrackerData
{
    public class UserDBData
    {
        private readonly string connectionString =
            "Data Source=LAPTOP-F6RKQVAO\\SQLEXPRESS; Initial Catalog=mfptDB; Integrated Security=True; TrustServerCertificate=True;";

        public bool IsLoginCorrect(string username, string password)
        {
            string selectStatement = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";

            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            using SqlCommand selectCommand = new SqlCommand(selectStatement, sqlConnection);

            selectCommand.Parameters.AddWithValue("@Username", username);
            selectCommand.Parameters.AddWithValue("@Password", password);

            sqlConnection.Open();
            int count = (int)selectCommand.ExecuteScalar();
            return count > 0;
        }

        public bool AddUser(UserEntry user)
        {
            string checkStatement = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
            string insertStatement = "INSERT INTO Users (Username, Password) VALUES (@Username, @Password)";

            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            using (SqlCommand checkCommand = new SqlCommand(checkStatement, sqlConnection))
            {
                checkCommand.Parameters.AddWithValue("@Username", user.Username);
                int exists = (int)checkCommand.ExecuteScalar();
                if (exists > 0)
                {
                    return false;
                }
            }

            using (SqlCommand insertCommand = new SqlCommand(insertStatement, sqlConnection))
            {
                insertCommand.Parameters.AddWithValue("@Username", user.Username);
                insertCommand.Parameters.AddWithValue("@Password", user.Password);
                int rowsAffected = insertCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}
