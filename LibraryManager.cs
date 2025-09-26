using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Main library management class with file I/O and indexer functionality
    /// </summary>
    public class LibraryManager
    {
        private List<Book> books;
        private List<Member> members;
        private Dictionary<string, DateTime> borrowedBooks; // ISBN -> Due Date

        public LibraryManager()
        {
            books = new List<Book>();
            members = new List<Member>();
            borrowedBooks = new Dictionary<string, DateTime>();
        }

        /// <summary>
        /// Indexer for accessing books by ISBN
        /// </summary>
        public Book this[string isbn]
        {
            get
            {
                return books.FirstOrDefault(b => b.ISBN == isbn);
            }
        }

        // Book Management Methods
        public void AddBook(Book book)
        {
            if (books.Any(b => b.ISBN == book.ISBN))
                throw new ArgumentException("Book with this ISBN already exists");
            
            books.Add(book);
        }

        public void UpdateBook(string isbn, Book updatedBook)
        {
            var book = books.FirstOrDefault(b => b.ISBN == isbn);
            if (book == null)
                throw new ArgumentException("Book not found");

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.PublicationYear = updatedBook.PublicationYear;
            book.Genre = updatedBook.Genre;
        }

        public void DeleteBook(string isbn)
        {
            var book = books.FirstOrDefault(b => b.ISBN == isbn);
            if (book == null)
                throw new ArgumentException("Book not found");

            if (!book.IsAvailable)
                throw new BookNotAvailableException("Cannot delete book that is currently borrowed");

            books.Remove(book);
        }

        public List<Book> SearchBooks(string searchTerm)
        {
            return books.Where(b => 
                b.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                b.ISBN.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        public List<Book> GetBooksByGenre(Genre genre)
        {
            return books.Where(b => b.Genre == genre).ToList();
        }

        // Member Management Methods
        public void AddMember(Member member)
        {
            if (members.Any(m => m.MemberId == member.MemberId))
                throw new InvalidMemberException("Member with this ID already exists");
            
            members.Add(member);
        }

        public Member GetMember(string memberId)
        {
            var member = members.FirstOrDefault(m => m.MemberId == memberId);
            if (member == null)
                throw new InvalidMemberException("Member not found");
            
            return member;
        }

        // Borrowing Methods
        public bool BorrowBook(string isbn, string memberId)
        {
            var book = books.FirstOrDefault(b => b.ISBN == isbn);
            if (book == null)
                throw new ArgumentException("Book not found");

            var member = GetMember(memberId);

            if (!book.IsAvailable)
                throw new BookNotAvailableException("Book is not available");

            if (member.BorrowedBooks.Count >= member.GetMaxBooks())
                throw new BorrowingLimitExceededException("Member has reached borrowing limit");

            book.IsAvailable = false;
            book.BorrowerId = memberId;
            member.BorrowedBooks.Add(isbn);
            borrowedBooks[isbn] = DateTime.Now.AddDays(14); // 14 days loan period

            return true;
        }

        public bool ReturnBook(string isbn, string memberId)
        {
            var book = books.FirstOrDefault(b => b.ISBN == isbn);
            if (book == null)
                throw new ArgumentException("Book not found");

            var member = GetMember(memberId);

            if (book.IsAvailable)
                throw new BookNotAvailableException("Book is not currently borrowed");

            if (book.BorrowerId != memberId)
                throw new InvalidMemberException("This member did not borrow this book");

            book.IsAvailable = true;
            book.BorrowerId = "";
            member.BorrowedBooks.Remove(isbn);
            borrowedBooks.Remove(isbn);

            return true;
        }

        // File I/O Methods
        public void SaveToFile(string booksFile, string membersFile)
        {
            // Save books
            using (StreamWriter writer = new StreamWriter(booksFile))
            {
                foreach (var book in books)
                {
                    writer.WriteLine($"{book.ISBN}|{book.Title}|{book.Author}|{book.PublicationYear}|{book.Genre}|{book.IsAvailable}|{book.BorrowerId}");
                }
            }

            // Save members
            using (StreamWriter writer = new StreamWriter(membersFile))
            {
                foreach (var member in members)
                {
                    string memberType = member.GetType().Name;
                    string additionalInfo = "";
                    
                    if (member is StudentMember student)
                        additionalInfo = $"{student.StudentId}|{student.Institution}";
                    else if (member is AdultMember adult)
                        additionalInfo = adult.Occupation;
                    else if (member is SeniorMember senior)
                        additionalInfo = senior.DateOfBirth.ToString("yyyy-MM-dd");

                    writer.WriteLine($"{member.MemberId}|{member.Name}|{member.Email}|{member.Phone}|{memberType}|{additionalInfo}");
                }
            }
        }

        public void LoadFromFile(string booksFile, string membersFile)
        {
            books.Clear();
            members.Clear();

            // Load books
            if (File.Exists(booksFile))
            {
                string[] lines = File.ReadAllLines(booksFile);
                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 6)
                    {
                        var book = new Book(parts[0], parts[1], parts[2], int.Parse(parts[3]), (Genre)Enum.Parse(typeof(Genre), parts[4]));
                        book.IsAvailable = bool.Parse(parts[5]);
                        if (parts.Length > 6)
                            book.BorrowerId = parts[6];
                        books.Add(book);
                    }
                }
            }

            // Load members
            if (File.Exists(membersFile))
            {
                string[] lines = File.ReadAllLines(membersFile);
                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 5)
                    {
                        Member member = null;
                        string memberType = parts[4];
                        
                        if (memberType == "StudentMember" && parts.Length >= 7)
                        {
                            member = new StudentMember(parts[0], parts[1], parts[2], parts[3], parts[5], parts[6]);
                        }
                        else if (memberType == "AdultMember" && parts.Length >= 6)
                        {
                            member = new AdultMember(parts[0], parts[1], parts[2], parts[3], parts[5]);
                        }
                        else if (memberType == "SeniorMember" && parts.Length >= 6)
                        {
                            member = new SeniorMember(parts[0], parts[1], parts[2], parts[3], DateTime.Parse(parts[5]));
                        }

                        if (member != null)
                            members.Add(member);
                    }
                }
            }
        }

        // Getters
        public List<Book> GetAllBooks() => books;
        public List<Member> GetAllMembers() => members;
        public Dictionary<string, DateTime> GetBorrowedBooks() => borrowedBooks;
    }
}

