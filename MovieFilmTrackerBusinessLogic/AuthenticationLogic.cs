using System;
using System.Collections.Generic;
using System.Text;
using MovieFilmTrackerData;

namespace MovieFilmTrackerBusinessLogic
{
    public class AuthenticationLogic
    {
        private readonly UserDBData userDb = new UserDBData();

        public bool IsLoginCorrect(string username, string password)
        {
            return userDb.IsLoginCorrect(username, password);
        }

        public bool Register(string username, string password)
        {
            return userDb.AddUser(new UserEntry { Username = username, Password = password });
        }
    }
}
