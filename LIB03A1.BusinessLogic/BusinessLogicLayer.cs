using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LIB03A1.DataAccess;

namespace LIB03A1.BusinessLogic
{
    public class Session
    {
        public string email { get; set; }
        public  string role { get; set; }
        public string name { get; set; }

    }
    public class BusinessLogicLayer
    {
        public static List<Session> loggedInUser { get; set; } = new List<Session>();
        public static string userName { get; set; }
        public static string userEmail { get; set; }
        static void Main(string[] args)
        {
        }

        public static string Auth(string email, string password)
        {
            DataAccessLayer.ReadUsers();
            DataAccessLayer.ReadBooks();
            DataAccessLayer.ReadLoans();
            if(string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return "Email or Password cannot be empty";
            }

            email = email.ToLower().Trim();
            password = password.Trim();

            List<User> users = DataAccessLayer.users;
            foreach(User user in users)
            {
                if(email == user.email && password == user.password)
                {
                    loggedInUser.Add(new Session
                    {
                        email = user.email,
                        name = user.name,
                        role = user.role
                    });
                    userName = user.name;
                    userEmail = user.email;
                    return user.role;
                }
            }
            return "Enter valid login details";
        }

        
        public static List<string> ViewAvailableBooks()
        {
            DataAccessLayer.ReadBooks();
            List<Book> availableBooks = new List<Book>();
            List<Book> books = DataAccessLayer.books;
            List<string> booksDisplay = new List<string>();
            foreach(Book book in books)
            {
                if(book.status == "Available")
                {
                    availableBooks.Add(new Book
                    {
                        bookId = book.bookId,
                        title = book.title,
                        author = book.author,
                        status = book.status
                    });
                }
            }

            if (availableBooks == null)
            {
                booksDisplay.Add("There are no available books.");

            }
            else
            {
                foreach (Book book1 in availableBooks)
                {
                    booksDisplay.Add($"{book1.bookId} | {book1.title} | {book1.author}");
                }
            }
            return booksDisplay;
        }

        public static void Logout()
        {
            loggedInUser.Clear();
        }
        public static List<string> ViewAllActiveLoans()
        {
            List<Loan> loans = DataAccessLayer.loans;
            List<string> activeLoans = new List<string>();
            bool anyActiveLoan = false;
            foreach(Loan loan in loans)
            {
                if(loan.status == "Active")
                {
                    anyActiveLoan = true;
                    activeLoans.Add($"{loan.loanId} | {loan.bookId} | {loan.loanDate} | {loan.status}");
                }
            }

            if (anyActiveLoan)
            {
                return activeLoans;
            }
            else
            {
                activeLoans.Add("There are no active loans");
                return activeLoans;
            }
        }
        public static List<string> ViewActiveLoans()
        {
            DataAccessLayer.ReadLoans();
            List<Loan> loans = DataAccessLayer.loans;
            List<Loan> activeLoans = new List<Loan>();
            List<string> loanDisplay = new List<string>();
            bool anyActiveLoans = false;
            foreach(Loan loan in loans)
            {
                if(loan.memberEmail == userEmail && loan.status == "Active")
                {
                    anyActiveLoans = true;
                    activeLoans.Add(loan);
                }
            }

            if (anyActiveLoans)
            {
                foreach (Loan loan1 in activeLoans)
                {
                    loanDisplay.Add($"{loan1.loanId} | {loan1.bookId} | {loan1.loanDate} | {loan1.status}");
                }
                return loanDisplay;
            }
            else
            {
                loanDisplay.Add("You have no active loans");
                return loanDisplay;
            }
        }

        public static List<string> ViewAllBooks()
        {
            DataAccessLayer.ReadBooks();
            List<Book> books = DataAccessLayer.books;
            List<string> booksDisplay = new List<string>();
            foreach(Book book in books)
            {
                booksDisplay.Add($"{book.bookId} | {book.title} | {book.author} | {book.status}");
            }
            return booksDisplay;
        }
        public static string BorrowBook(string bookId)
        {
            if (string.IsNullOrWhiteSpace(bookId)) return "Book Id cannot be empty";

            List<Loan> loans = DataAccessLayer.loans;
            int activeLoans = 0;
            foreach(Loan loan in loans)
            {
                if(loan.memberEmail == userEmail)
                {
                    activeLoans++;
                }
            }
            if(activeLoans > 3)
            {
                return "You cannot have more than 3 active loans at once";
            }

            List<Book> books = DataAccessLayer.books;
            List<Book> updatedBooks = new List<Book>();
            bool updated = false;
            bool bookId_exists = false;
            bookId = bookId.Trim().ToUpper();
            foreach (Book book in books)
            {
                if (bookId == book.bookId)
                {
                    bookId_exists = true;
                    if (book.status == "Available")
                    {
                        updatedBooks.Add(new Book
                        {
                            bookId = book.bookId,
                            title = book.title,
                            author = book.author,
                            status = "Borrowed"
                        });
                        updated = true;
                        continue;
                    }
                    else if(book.status == "Borrowed" || book.status == "Reserved")
                    {
                        return "You cannot borrow this book";
                    }
                }
                updatedBooks.Add(book);

            }
            if (bookId_exists == false)
            {
                return "Invalid bookId";
            }
            else if (updated == false)
            {
                return "Book is not available";
            }
            else
            {
                
                bool success = AddLoan(bookId);
                if (success) {
                    DataAccessLayer.WriteBooks(updatedBooks);
                    return "Book Borrowed successfully";
                }
                else
                {
                    return "Book Borrowed unsuccessfully";
                }
            }

        }

        public static string ReserveBook(string bookId)
        {
            if (string.IsNullOrWhiteSpace(bookId)) return "Book Id cannot be empty";

            List<Book> books = DataAccessLayer.books;
            List<Book> updatedBooks = new List<Book>();
            bool updated = false;
            bool bookId_exists = false;
            bookId = bookId.Trim().ToUpper();
            foreach (Book book in books)
            {
                if (bookId == book.bookId)
                {
                    bookId_exists = true;
                    if (book.status == "Available")
                    {
                        updatedBooks.Add(new Book
                        {
                            bookId = book.bookId,
                            title = book.title,
                            author = book.author,
                            status = "Reserved"
                        });
                        updated = true;
                        continue;
                    }
                    else if (book.status == "Borrowed" || book.status == "Reserved")
                    {
                        return "You cannot reserve this book";
                    }
                }
                updatedBooks.Add(book);

            }
            if (bookId_exists == false)
            {
                return "Invalid bookId";
            }
            else if (updated == false)
            {
                return "Book is not available";
            }
            else
            {
                DataAccessLayer.WriteBooks(updatedBooks);
                return "Book Reserved successfully";
                
            }

        }
        public static bool AddLoan(string bookId)
        {
            DataAccessLayer.ReadLoans();
            List<Loan> loans = DataAccessLayer.loans;
            List<Loan> updatedLoans = new List<Loan>();
            
            int maxId = 0;
            string loanID = "";
            foreach(Loan loan in loans)
            {
                if(int.TryParse(loan.loanId.Substring(1), out int intID))
                {
                    if(intID > maxId)
                    {
                        maxId = intID;
                    }
                }
                updatedLoans.Add(loan);
            }
            maxId = maxId + 1;

            if(maxId < 10)
            {
                loanID = $"L00{maxId}";
            }
            else if(maxId < 100)
            {
                loanID = $"L0{maxId}";
            }
            else
            {
                loanID = $"L{maxId}";
            }

            DateTime today = DateTime.Now.Date;
            string date = today.ToString("yyyy-MM-dd");

            updatedLoans.Add(new Loan
            {
                loanId = loanID,
                bookId = bookId,
                memberEmail = userEmail,
                loanDate = date,
                status = "Active"
            });

            DataAccessLayer.WriteLoans(updatedLoans);
            return true;

        }

        public static string ReturnBook(string bookID)
        {
            if (string.IsNullOrWhiteSpace(bookID))
            {
                return "Book Id cannot be empty";
            }
            bookID = bookID.Trim().ToUpper();
            List<Book> books = DataAccessLayer.books;
            List<Book> updatedBooks = new List<Book>();
            List<Loan> loans = DataAccessLayer.loans;
            List<Loan> updatedLoans = new List<Loan>();
            bool bookID_exists = false;
            bool bookBelongsToMember = false;

            foreach (Loan loan in loans)
            {
                if (bookID == loan.bookId && loan.memberEmail == userEmail)
                {
                    bookID_exists = true;
                    bookBelongsToMember = true;
                    updatedLoans.Add(new Loan
                    {
                        loanId = loan.loanId,
                        bookId = loan.bookId,
                        memberEmail = loan.memberEmail,
                        loanDate = loan.loanDate,
                        status = "Returned"
                    });
                    continue;
                }
                updatedLoans.Add(loan);
            }
            if (bookBelongsToMember)
            {
                foreach (Book book in books)
                {
                    if (book.bookId == bookID)
                    {
                        updatedBooks.Add(new Book
                        {
                            bookId = book.bookId,
                            title = book.title,
                            author = book.author,
                            status = "Available"
                        });
                        continue;
                    }
                    updatedBooks.Add(book);
                }
            }
            else if (bookBelongsToMember == false)
            {
                return "You did not borrow this book";
            }
            else if (bookID_exists == false)
            {
                return "Enter a valid book Id";
            }


            DataAccessLayer.WriteBooks(updatedBooks);
            DataAccessLayer.WriteLoans(updatedLoans);
            return "Book returned successfully";
        }
    }
}
