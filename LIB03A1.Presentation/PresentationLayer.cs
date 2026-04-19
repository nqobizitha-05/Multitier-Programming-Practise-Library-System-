using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LIB03A1.BusinessLogic;

namespace LIB03A1.Presentation
{
    internal class PresentationLayer
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========== Login ===========\n");
                Console.Write("Email: ");
                string email = Console.ReadLine();
                Console.Write("Password: ");
                string password = Console.ReadLine();

                string roleOrErrormessage = BusinessLogicLayer.Auth(email, password);

                if(roleOrErrormessage == "Member")
                {
                    while (true)
                    {
                        Console.Clear();
                        Console.WriteLine($"=========== Welcome <{BusinessLogicLayer.userName}> ===========\n");
                        Console.Write("1. View available books" +
                            "\n2. Borrow a book" +
                            "\n3. Return a book" +
                            "\n4. View active loans" +
                            "\n5. Logout" +
                            "\nEnter option: ");
                        string option = Console.ReadLine();
                        if(option == "1")
                        {
                            Console.Clear();
                            Console.WriteLine($"=========== Available Books ===========\n");
                            List<string> availableBooks = BusinessLogicLayer.ViewAvailableBooks();
                            foreach(string book in availableBooks)
                            {
                                Console.WriteLine(book);
                            }
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            continue;
                        }
                        else if (option == "2")
                        {
                            Console.Clear();
                            Console.WriteLine($"=========== Borrow a book ===========\n");
                            Console.Write("Enter Book Id: ");
                            string bookId = Console.ReadLine();
                            string message = BusinessLogicLayer.BorrowBook(bookId);
                            Console.WriteLine(message);
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            continue;

                        }
                        else if (option == "3")
                        {
                            Console.Clear();
                            Console.WriteLine($"=========== Return a book ===========\n");
                            Console.Write("Enter Book Id: ");
                            string bookId = Console.ReadLine();
                            string message = BusinessLogicLayer.ReturnBook(bookId);
                            Console.WriteLine(message);
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            continue;
                        }
                        else if (option == "4")
                        {
                            Console.Clear();
                            Console.WriteLine($"=========== Active Loans ===========\n");

                            List<string> activeLoans = BusinessLogicLayer.ViewActiveLoans();
                            foreach(string loan in activeLoans)
                            {
                                Console.WriteLine(loan);
                            }  
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            continue;
                        }
                        else if (option == "5")
                        {
                            Console.Clear();
                            BusinessLogicLayer.Logout();
                            Console.WriteLine("You have successfully logged out");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            break;
                        }
                        continue;
                    }
                    continue;

                }
                else if (roleOrErrormessage == "Librarian")
                {
                    while (true)
                    {
                        Console.Clear();
                        Console.WriteLine($"=========== Welcome <{BusinessLogicLayer.userName}> ===========\n");
                        Console.Write("1. View all books" +
                            "\n2. View all active loans" +
                            "\n3. Reserve a book" +
                            "\n4. Cancel a reservation" +
                            "\n5. Logout" +
                            "\nEnter option: ");
                        string option = Console.ReadLine();
                        if (option == "1")
                        {
                            Console.Clear();
                            Console.WriteLine($"=========== All Books ===========\n");
                            List<string> allBooks = BusinessLogicLayer.ViewAllBooks();
                            foreach (string book in allBooks)
                            {
                                Console.WriteLine(book);
                            }
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            continue;
                        }
                        else if (option == "2")
                        {
                            Console.Clear();
                            Console.WriteLine($"=========== All Active Loans ===========\n");

                            List<string> allLoans = BusinessLogicLayer.ViewAllActiveLoans();
                            foreach (string loan in allLoans)
                            {
                                Console.WriteLine(loan);
                            }
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            continue;

                        }
                        else if (option == "3")
                        {
                            Console.Clear();
                            Console.WriteLine($"=========== Reserve a book ===========\n");
                            Console.Write("Enter Book Id: ");
                            string bookId = Console.ReadLine();
                            string message = BusinessLogicLayer.ReserveBook(bookId);
                            Console.WriteLine(message);
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            continue;
                        }
                        else if (option == "4")
                        {
                            Console.Clear();
                            Console.WriteLine($"=========== Active Loans ===========\n");

                            List<string> activeLoans = BusinessLogicLayer.ViewActiveLoans();
                            foreach (string loan in activeLoans)
                            {
                                Console.WriteLine(loan);
                            }
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            continue;
                        }
                        else if (option == "5")
                        {
                            Console.Clear();
                            BusinessLogicLayer.Logout();
                            Console.WriteLine("You have successfully logged out");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            break;
                        }
                        continue;
                    }
                    continue;
                }
                else if (roleOrErrormessage == "Administrator")
                {
                    while (true)
                    {
                        Console.Clear();
                        Console.WriteLine($"=========== Welcome <{BusinessLogicLayer.userName}> ===========\n");
                        Console.Write("1. " +
                            "\n2. " +
                            "\n3. " +
                            "\n4. ");
                        string option = Console.ReadLine();
                        if (option == "")
                        {

                        }
                        else if (option == "")
                        {

                        }
                        else if (option == "")
                        {

                        }
                        else if (option == "")
                        {

                        }
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        continue;
                    }
                    continue;
                }

                Console.WriteLine(roleOrErrormessage);
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                continue;
            }
        }
    }
}
