using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace LIB03A1.DataAccess
{
    public class User
    {
        public string email { get; set; }
        public string password { get; set; }
        public string name { get; set; }
        public string role { get; set; }
    }

    public class Book
    {
        public string bookId { get; set; }
        public string title { get; set; }
        public string author { get; set; }
        public string status { get; set; }
    }

    public class Loan
    {
        //loanId,bookId,memberEmail,loanDate,status
        public string loanId { get; set; }
        public string bookId { get; set; }
        public string memberEmail { get; set; }
        public string loanDate { get; set; }
        public string status { get; set; }
    }
    public class DataAccessLayer
    {
        public static string usersFilePath = "./users.txt";
        public static string booksFilePath = "./books.txt";
        public static string loansFilePath = "./loans.txt";
        public static List<User> users { get; set; } = new List<User>();
        public static List<Book> books { get; set; } = new List<Book>();
        public static List<Loan> loans { get; set; } = new List<Loan>();

        static void Main(string[] args)
        {
        }

        public static void ReadUsers()
        {
            using(StreamReader reader = new StreamReader(usersFilePath))
            {
                string line;
                bool firstLine = true;
                string[] parts;
                while((line= reader.ReadLine()) != null)
                {
                    if (firstLine)
                    {
                        firstLine = false;
                        continue;
                    }

                    parts = line.Split(',');
                    if(parts.Length != 4)
                    {
                        continue;
                    }
                    
                    users.Add(new User
                    {
                        email = parts[0],
                        password = parts[1],
                        name = parts[2],
                        role = parts[3]
                    });

                }
            }
        }

        public static void ReadBooks()
        {
            books.Clear();
            using(StreamReader reader = new StreamReader(booksFilePath))
            {
                string line;
                string[] parts;
                while((line = reader.ReadLine()) != null)
                {
                    parts = line.Split(',');
                    if (parts.Length != 4) continue;

                    books.Add(new Book
                    {
                        bookId = parts[0],
                        title = parts[1],
                        author = parts[2],
                        status = parts[3]
                    });
                }
            }
        }

        public static void ReadLoans()
        {
            loans.Clear();
            using (StreamReader reader = new StreamReader(loansFilePath))
            {
                string line;
                string[] parts;
                while ((line = reader.ReadLine()) != null)
                {
                    parts = line.Split(',');
                    if (parts.Length != 5) continue;

                    loans.Add(new Loan
                    {
                        
                        loanId = parts[0],
                        bookId = parts[1],
                        memberEmail = parts[2],
                        loanDate = parts[3],
                        status = parts[4]

                    });
                }
            }
        }

        public static void WriteBooks(List<Book> updatedBooks)
        {
            using(StreamWriter writer = new StreamWriter(booksFilePath, false))
            {
                foreach(Book book in updatedBooks)
                {
                    writer.WriteLine($"{book.bookId},{book.title},{book.author},{book.status}");
                }
            } 
        }

        public static void WriteLoans(List<Loan> updatedLoans)
        {
            using(StreamWriter writer = new StreamWriter(loansFilePath, false))
            {
                foreach(Loan loan in updatedLoans)
                {
                    writer.WriteLine($"{loan.loanId},{loan.bookId},{loan.memberEmail},{loan.loanDate},{loan.status}");
                }
            }
        }
    }
}
