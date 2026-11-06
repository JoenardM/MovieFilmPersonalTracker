    using System.ComponentModel.Design;
    using System.Runtime.Serialization;
    using System.Transactions;

    namespace MovieFilmPersonalTracker
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                var usernames = new List<string>() { "admin", "Goreng" };
                var passwords = new List<string>() { "1234", "159357" };



                var user = new List<string>();
                var movienames = new List<string>();
                var moviestatuses = new List<string>();


                var statusnames = new[] { "Plan to Watch", "Watching", "Completed", "Rewatch", "Paused", "Dropped" };


                string currentuser = "";
                string authchoice = "";
                string choice = "";

                while (authchoice != "X")
                {
                    Console.WriteLine("Welcome to Movie/Film Personal Tracker");
                    Console.Write("Selection:\n" +
                        "1 - Login\n" +
                        "X - Exit\n " +
                        "Input: ");

                    authchoice = Console.ReadLine().ToUpper();

                    switch (authchoice)
                    {
                        case "1":
                            Console.Write("Username: ");
                            string loginname = Console.ReadLine();
                            Console.Write("Password: ");
                            string loginpassword = Console.ReadLine();


                            currentuser = "";


                            for (int i = 0; i < usernames.Count; i++)
                            {
                                if (usernames[i] == loginname && passwords[i] == loginpassword)
                                {
                                    currentuser = loginname;
                                }
                            }

                            if (currentuser == "")
                            {
                                Console.WriteLine("\nWrong username or password.");
                                Console.WriteLine("---------------------");
                            }
                            else
                            {
                                Console.WriteLine($"\nWelcome, {currentuser}!");
                                Console.WriteLine("---------------------");

                                choice = "";

                                while (choice != "X")
                                {
                                    Console.Write("Selection:\n" +
                                        "1 - Add Movie Film\n" +
                                        "2 - Show Movie List\n" +
                                        "X - Logout\n " +
                                        "Input: ");

                                    choice = Console.ReadLine().ToUpper();

                                    switch (choice)
                                    {
                                        case "1":
                                            Console.Write("Enter Movie/Film Title: ");
                                            string moviename = Console.ReadLine();

                                            Console.Write("Enter Status:\n" +
                                                "1 - Plan to Watch \n" +
                                                "2 - Watching \n" +
                                                "3 - Completed \n" +
                                                "4 - Rewatch \n" +
                                                "5 - Paused \n" +
                                                "6 - Dropped \n" +
                                                "X - Cancel \n" +
                                                "Input: ");

                                            string statusinput = Console.ReadLine();

                                            if (statusinput.ToUpper() == "X")
                                            {
                                                Console.WriteLine("\nCancelled. Movie was not added.");
                                            }
                                            else
                                            {
                                                int moviestatus = Convert.ToInt16(statusinput);

                                                if (moviestatus >= 1 && moviestatus <= 6)
                                                {
                                                    movienames.Add(moviename);
                                                    moviestatuses.Add(statusnames[moviestatus - 1]);
                                                    user.Add(currentuser);

                                                    Console.WriteLine("\nDone!");
                                                }
                                                else
                                                {
                                                    Console.WriteLine("\nInvalid status. Movie was not added.");
                                                }
                                            }
                                            Console.WriteLine("---------------------");
                                            break;

                                        case "2":
                                            Console.WriteLine("Movie List:");
                                            int number = 0;


                                            for (int i = 0; i < movienames.Count; i++)
                                            {
                                                if (user[i] == currentuser)
                                                {
                                                    number++;
                                                    Console.WriteLine($" {number}. {movienames[i]} - {moviestatuses[i]}");
                                                }
                                            }

                                            if (number == 0)
                                            {
                                                Console.WriteLine("none");
                                            }
                                            Console.WriteLine("---------------------");
                                            break;

                                        case "X":
                                            Console.WriteLine("\nLogged out.");
                                            Console.WriteLine("---------------------");
                                            break;

                                        default:
                                            Console.WriteLine("Invalid Input");
                                            Console.WriteLine("---------------------");
                                            break;
                                    }
                                }

                                currentuser = "";
                            }
                            break;

                        case "X":
                            break;

                        default:
                            Console.WriteLine("Invalid Input");
                            Console.WriteLine("---------------------");
                            break;
                    }
                }
            }
        }
    }