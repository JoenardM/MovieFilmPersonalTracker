using System;
using System.Collections.Generic;
using System.Text;
using MovieFilmTrackerData;

namespace MovieFilmTrackerBusinessLogic
{
    public class MovieLogic
    {
        private MovieData movieData = new MovieData();
        private List<MovieEntry> movies;

        public MovieLogic()
        {
            movies = movieData.Load();
        }

        public void AddMovie(string username, string title, string status)
        {
            movies.Add(new MovieEntry
            {
                Username = username,
                Title = title,
                Status = status
            });
            movieData.Save(movies);
        }

        public List<MovieEntry> GetMovies(string username)
        {
            return movies.Where(m => m.Username == username).ToList();
        }

        public bool UpdateTitle(string username, int number, string newTitle)
        {
            var entry = GetEntry(username, number);
            if (entry == null)
            {
                return false;
            }

            entry.Title = newTitle;
            movieData.Save(movies);
            return true;
        }

        public bool UpdateStatus(string username, int number, string newStatus)
        {
            var entry = GetEntry(username, number);
            if (entry == null)
            {
                return false;
            }

            entry.Status = newStatus;
            movieData.Save(movies);
            return true;
        }

        private MovieEntry? GetEntry(string username, int number)
        {
            var userMovies = movies.Where(m => m.Username == username).ToList();

            if (number < 1 || number > userMovies.Count)
            {
                return null;
            }

            return userMovies[number - 1];
        }
    }
}
