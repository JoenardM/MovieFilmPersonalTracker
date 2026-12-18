using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace MovieFilmTrackerData
{
    public class MovieDBData
    {
        private readonly string connectionString =
            "Data Source=LAPTOP-F6RKQVAO\\SQLEXPRESS; Initial Catalog=mfptDB; Integrated Security=True; TrustServerCertificate=True;";

        public List<MovieEntry> GetMoviesByUser(string username)
        {
            var movies = new List<MovieEntry>();
            string selectStatement = "SELECT MovieID, Username, Title, Status FROM Movies WHERE Username = @Username ORDER BY MovieID";

            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            using SqlCommand selectCommand = new SqlCommand(selectStatement, sqlConnection);
            selectCommand.Parameters.AddWithValue("@Username", username);

            sqlConnection.Open();
            using SqlDataReader reader = selectCommand.ExecuteReader();

            while (reader.Read())
            {
                movies.Add(new MovieEntry
                {
                    MovieID = Convert.ToInt32(reader["MovieID"]),
                    Username = reader["Username"].ToString() ?? "",
                    Title = reader["Title"].ToString() ?? "",
                    Status = reader["Status"].ToString() ?? ""
                });
            }

            return movies;
        }

        public bool AddMovie(MovieEntry movie)
        {
            string insertStatement = "INSERT INTO Movies (Username, Title, Status) VALUES (@Username, @Title, @Status)";

            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            using SqlCommand insertCommand = new SqlCommand(insertStatement, sqlConnection);

            insertCommand.Parameters.AddWithValue("@Username", movie.Username);
            insertCommand.Parameters.AddWithValue("@Title", movie.Title);
            insertCommand.Parameters.AddWithValue("@Status", movie.Status);

            sqlConnection.Open();
            int rowsAffected = insertCommand.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        public bool UpdateTitle(int movieId, string newTitle)
        {
            string updateStatement = "UPDATE Movies SET Title = @Title WHERE MovieID = @MovieID";

            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            using SqlCommand updateCommand = new SqlCommand(updateStatement, sqlConnection);

            updateCommand.Parameters.AddWithValue("@Title", newTitle);
            updateCommand.Parameters.AddWithValue("@MovieID", movieId);

            sqlConnection.Open();
            int rowsAffected = updateCommand.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public bool UpdateStatus(int movieId, string newStatus)
        {
            string updateStatement = "UPDATE Movies SET Status = @Status WHERE MovieID = @MovieID";

            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            using SqlCommand updateCommand = new SqlCommand(updateStatement, sqlConnection);

            updateCommand.Parameters.AddWithValue("@Status", newStatus);
            updateCommand.Parameters.AddWithValue("@MovieID", movieId);

            sqlConnection.Open();
            int rowsAffected = updateCommand.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public bool RemoveMovie(int movieId)
        {
            string deleteStatement = "DELETE FROM Movies WHERE MovieID = @MovieID";

            using SqlConnection sqlConnection = new SqlConnection(connectionString);
            using SqlCommand deleteCommand = new SqlCommand(deleteStatement, sqlConnection);
            deleteCommand.Parameters.AddWithValue("@MovieID", movieId);

            sqlConnection.Open();
            int rowsAffected = deleteCommand.ExecuteNonQuery();
            return rowsAffected > 0;
        }
    }
}
