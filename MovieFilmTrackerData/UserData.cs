using System;
using System.Collections.Generic;
using System.Text.Json;

namespace MovieFilmTrackerData
{
    public class UserData
    {
        private List<UserEntry> users = new List<UserEntry>();
        private readonly string _jsonUserFileName;

        public UserData()
        {
            _jsonUserFileName = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "users.json");

            RetrieveDataFromJsonFile();
        }

        private void SaveDataToJsonFile()
        {
            using (var outputStream = File.OpenWrite(_jsonUserFileName))
            {
                JsonSerializer.Serialize<List<UserEntry>>(
                    new Utf8JsonWriter(outputStream, new JsonWriterOptions
                    { SkipValidation = true, Indented = true })
                    , users);
            }
        }

        private void RetrieveDataFromJsonFile()
        {

            if (!File.Exists(_jsonUserFileName))
            {
                users = new List<UserEntry>();
                return;
            }

            using (var jsonFileReader = File.OpenText(_jsonUserFileName))
            {
                users = JsonSerializer.Deserialize<List<UserEntry>>(
                    jsonFileReader.ReadToEnd(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? new List<UserEntry>();
            }
        }

        public bool IsUserExists(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            string target = username.Trim();

            return users.Any(u =>
                string.Equals(u.Username, target, StringComparison.OrdinalIgnoreCase));
        }

        public bool IsLoginCorrect(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || password == null)
                return false;

            string target = username.Trim();

            return users.Any(u =>
                string.Equals(u.Username, target, StringComparison.OrdinalIgnoreCase)
                && u.Password == password);
        }

        public bool AddUser(UserEntry user)
        {
            if (user == null || string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
                return false;

            if (IsUserExists(user.Username))
                return false;

            users.Add(new UserEntry
            {
                Username = user.Username.Trim(),
                Password = user.Password
            });

            SaveDataToJsonFile();
            return true;
        }

        public List<UserEntry> RetrieveAllUsers()
        {
            return users;
        }
    }
}