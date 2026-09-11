using System.ComponentModel.Design;
using System.Runtime.Serialization;
using System.Transactions;

namespace MovieFilmPersonalTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string moviename = "";
            int moviestatus = 0;
            Console.WriteLine("Welcome to Movie/Film Personal Tracker");
            Console.Write("Selection:\n" +
                "1 - Add Movie Film\n" +
                "2 - Show Movie List\n" +
                "3 - Exit\n " +
                "Input: ");

            int choice = 0;
            choice = Convert.ToInt16(Console.ReadLine());
    
         while(choice != 3)
            {
                switch (choice)
                {

                    case 1:


                        Console.Write("Enter Movie/Film Title: ");
                        moviename = Console.ReadLine();

                        Console.Write("Enter Status:\n" +
                            "1 - Plan to Watch \n" +
                            "2 - Watching \n" +
                            "3 - Completed \n" +
                            "4 - Rewatch \n" +
                            "5 - Paused \n" +
                            "6 - Dropped \n" +
                            "Input: ");

                        moviestatus = Convert.ToInt16(Console.ReadLine());
                       
                        Console.WriteLine("\nDone!");
                        Console.WriteLine("---------------------");
                        break;


                    case 2:
                        if(moviestatus == 1)
                        {
                            Console.WriteLine("Movie List:\n " + moviename + " - Plan to Watch");
                            Console.WriteLine("---------------------");
                        }
                        else if(moviestatus == 2)
                        {
                            Console.WriteLine("Movie List:\n " + moviename + " - Watching");
                            Console.WriteLine("---------------------");  
                        }
                        else if(moviestatus == 3)
                        {
                            Console.WriteLine("Movie List:\n " + moviename + " - Completed");
                            Console.WriteLine("---------------------");
                        }
                        else if(moviestatus == 4)
                        {
                            Console.WriteLine("Movie List:\n " + moviename + " - Rewatch");
                            Console.WriteLine("---------------------");
                        }
                        else if(moviestatus == 5)
                        {
                            Console.WriteLine("Movie List:\n " + moviename + " - Paused");
                            Console.WriteLine("---------------------");
                        }
                        else if(moviestatus == 6)
                        {
                            Console.WriteLine("Movie List:\n " + moviename + " - Dropped");
                            Console.WriteLine("---------------------");
                        }
                        else
                        {
                            Console.WriteLine("none");
                            Console.WriteLine("---------------------");
                        }
                        break;

                    default:

                        Console.WriteLine("Invalid Input");
                        Console.WriteLine("---------------------");
                        break;
                }

                Console.WriteLine("Welcome to Movie/Film Personal Tracker");
                Console.Write("Selection:\n" +
                    "1 - Add Movie Film\n" +
                    "2 - Show Movie List\n" +
                    "3 - Exit\n " +
                    "Input: ");

                choice = Convert.ToInt16(Console.ReadLine());
         }

            Console.WriteLine("Exiting...");
        }
    }
}


