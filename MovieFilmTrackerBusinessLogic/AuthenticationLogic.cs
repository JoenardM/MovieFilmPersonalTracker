using System;
using System.Collections.Generic;
using System.Text;
using MovieFilmTrackerData;

namespace MovieFilmTrackerBusinessLogic
{
    public class AuthenticationLogic
    {
        UserData userData = new UserData();

        public bool IsLoginCorrect(string username, string password)
        {
            for (int i = 0; i < userData.usernames.Count; i++)
            {
                if (userData.usernames[i] == username && userData.passwords[i] == password)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
