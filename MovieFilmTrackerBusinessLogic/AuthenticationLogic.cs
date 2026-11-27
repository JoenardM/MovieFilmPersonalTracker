using System;
using System.Collections.Generic;
using System.Text;
using MovieFilmTrackerData;

namespace MovieFilmTrackerBusinessLogic
{
    public class AuthenticationLogic
    {
        UserData userJson;

        public bool IsLoginCorrect(string username, string password)
        {
            userJson = new UserData();
            return userJson.IsLoginCorrect(username, password);
        }

        public bool Register(string username, string password)
        {
            userJson = new UserData();
            return userJson.AddUser(new UserEntry { Username = username, Password = password });
        }
    }
}
