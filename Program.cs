    using System.ComponentModel.Design;
    using System.Runtime.Serialization;
    using System.Transactions;
    using MovieFilmTrackerBusinessLogic;

    namespace MovieFilmPersonalTracker
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                AuthenticationLogic authLogic = new AuthenticationLogic();
                MovieLogic movieLogic = new MovieLogic();

                var statusnames = new[] { "Plan to Watch", "Watching", "Completed", "Rewatch", "Paused", "Dropped" };

                string currentuser = "";
                string authchoice = "";
                string choice = "";

                while (authchoice != "X")
                {
                    Console.WriteLine("Welcome to Movie/Film Personal Tracker");
                    Console.Write("Selection:\n" +
                        "1 - Login\n" +
                        "2 - Register\n" +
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

                            if (authLogic.IsLoginCorrect(loginname, loginpassword))
                            {
                                currentuser = loginname;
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
                                        "3 - Edit Movie Film\n" +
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
                                                    movieLogic.AddMovie(currentuser, moviename, statusnames[moviestatus - 1]);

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
                                            var myMovies = movieLogic.GetMovies(currentuser);

                                            for (int i = 0; i < myMovies.Count; i++)
                                            {
                                                Console.WriteLine($" {i + 1}. {myMovies[i].Title} - {myMovies[i].Status}");
                                            }

                                            if (myMovies.Count == 0)
                                            {
                                                Console.WriteLine("none");
                                            }
                                            Console.WriteLine("---------------------");
                                            break;

                                        case "3":
                                            var editList = movieLogic.GetMovies(currentuser);

                                            if (editList.Count == 0)
                                            {
                                                Console.WriteLine("No movies to edit.");
                                                Console.WriteLine("---------------------");
                                                break;
                                            }

                                            Console.WriteLine("Movie List:");
                                            for (int i = 0; i < editList.Count; i++)
                                            {
                                                Console.WriteLine($" {i + 1}. {editList[i].Title} - {editList[i].Status}");
                                            }

                                            Console.Write("Enter the number of the movie to edit (X to cancel): ");
                                            string editInput = Console.ReadLine();

                                            if (editInput.ToUpper() == "X")
                                            {
                                                Console.WriteLine("\nCancelled.");
                                            }
                                            else if (int.TryParse(editInput, out int editNumber) && editNumber >= 1 && editNumber <= editList.Count)
                                            {
                                                Console.Write("What do you want to edit?\n" +
                                                    "1 - Title\n" +
                                                    "2 - Status\n" +
                                                    "X - Cancel\n" +
                                                    "Input: ");
                                                string editChoice = Console.ReadLine().ToUpper();

                                                if (editChoice == "1")
                                                {
                                                    Console.Write("Enter new title: ");
                                                    string newTitle = Console.ReadLine();

                                                    if (string.IsNullOrWhiteSpace(newTitle))
                                                    {
                                                        Console.WriteLine("\nTitle cannot be empty. Nothing changed.");
                                                    }
                                                    else
                                                    {
                                                        movieLogic.UpdateTitle(currentuser, editNumber, newTitle);
                                                        Console.WriteLine("\nTitle updated!");
                                                    }
                                                }
                                                else if (editChoice == "2")
                                                {
                                                    Console.Write("Enter new status:\n" +
                                                        "1 - Plan to Watch \n" +
                                                        "2 - Watching \n" +
                                                        "3 - Completed \n" +
                                                        "4 - Rewatch \n" +
                                                        "5 - Paused \n" +
                                                        "6 - Dropped \n" +
                                                        "Input: ");

                                                    if (int.TryParse(Console.ReadLine(), out int newStatusNumber) && newStatusNumber >= 1 && newStatusNumber <= 6)
                                                    {
                                                        movieLogic.UpdateStatus(currentuser, editNumber, statusnames[newStatusNumber - 1]);
                                                        Console.WriteLine("\nStatus updated!");
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("\nInvalid status. Nothing changed.");
                                                    }
                                                }
                                                else
                                                {
                                                    Console.WriteLine("\nCancelled.");
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine("\nInvalid movie number.");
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

                        case "2":
                            Console.Write("New username: ");
                            string newName = Console.ReadLine();
                            Console.Write("New password: ");
                            string newPass = Console.ReadLine();
                            Console.Write("Confirm password: ");
                            string confirmPass = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newPass))
                            {
                                Console.WriteLine("\nUsername and password cannot be empty.");
                            }
                            else if (newPass != confirmPass)
                            {
                                Console.WriteLine("\nPasswords do not match. Account was not created.");
                            }
                            else if (authLogic.Register(newName, newPass))
                            {
                                Console.WriteLine("\nAccount created! You can now log in.");
                            }
                            else
                            {
                                Console.WriteLine("\nUsername is already taken.");
                            }
                            Console.WriteLine("---------------------");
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