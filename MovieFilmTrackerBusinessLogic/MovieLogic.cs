using System;
using System.Collections.Generic;
using System.Text;
using MovieFilmTrackerData;

namespace MovieFilmTrackerBusinessLogic
{
    public class MovieLogic
    {
        private readonly MovieDBData movieData = new MovieDBData();


        public void AddMovie(string username, string title, string status)
        {
            movieData.AddMovie(new MovieEntry
            {
                Username = username,
                Title = title,
                Status = status
            });
        }

        public List<MovieEntry> GetMovies(string username)
        {
            return movieData.GetMoviesByUser(username);
        }

        public bool UpdateTitle(string username, int number, string newTitle)
        {
            var entry = GetEntry(username, number);
            if (entry == null)
            {
                return false;
            }

            return movieData.UpdateTitle(entry.MovieID, newTitle);
        }

        public bool UpdateStatus(string username, int number, string newStatus)
        {
            var entry = GetEntry(username, number);
            if (entry == null)
            {
                return false;
            }

            return movieData.UpdateStatus(entry.MovieID, newStatus);
        }

        private MovieEntry? GetEntry(string username, int number)
        {
            var userMovies = movieData.GetMoviesByUser(username);

            if (number < 1 || number > userMovies.Count)
            {
                return null;
            }

            return userMovies[number - 1];
        }
        public bool DeleteMovie(int movieId)
        {
            return movieData.RemoveMovie(movieId);
        }
    }
}
