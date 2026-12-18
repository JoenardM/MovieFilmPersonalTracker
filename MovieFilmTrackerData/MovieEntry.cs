using System;
using System.Collections.Generic;
using System.Text;

namespace MovieFilmTrackerData
{
    public class MovieEntry
    {
        public int MovieID { get; set; }
        public string Username { get; set; } = "";
        public string Title { get; set; } = "";
        public string Status { get; set; } = "";
    }
}
