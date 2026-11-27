using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MovieFilmTrackerData
{
    public class MovieData
    {
        private readonly string filePath = Path.Combine(AppContext.BaseDirectory, "movies.json");

        public List<MovieEntry> Load()
        {
            if (!File.Exists(filePath))
            {
                return new List<MovieEntry>();
            }

            try
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<MovieEntry>>(json) ?? new List<MovieEntry>();
            }
            catch (JsonException)
            {
                return new List<MovieEntry>();
            }
        }

        public void Save(List<MovieEntry> movies)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(movies, options);
            File.WriteAllText(filePath, json);
        }
    }
}
