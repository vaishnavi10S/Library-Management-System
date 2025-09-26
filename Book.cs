using System;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Book class with operator overloading and indexer functionality
    /// </summary>
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublicationYear { get; set; }
        public Genre Genre { get; set; }
        public bool IsAvailable { get; set; }
        public string BorrowerId { get; set; }

        public Book()
        {
            IsAvailable = true;
            BorrowerId = "";
        }

        public Book(string isbn, string title, string author, int year, Genre genre)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            PublicationYear = year;
            Genre = genre;
            IsAvailable = true;
            BorrowerId = "";
        }

        /// <summary>
        /// Operator overloading for comparing books by publication year
        /// </summary>
        public static bool operator >(Book book1, Book book2)
        {
            return book1.PublicationYear > book2.PublicationYear;
        }

        public static bool operator <(Book book1, Book book2)
        {
            return book1.PublicationYear < book2.PublicationYear;
        }

        public static bool operator ==(Book book1, Book book2)
        {
            return book1.PublicationYear == book2.PublicationYear;
        }

        public static bool operator !=(Book book1, Book book2)
        {
            return book1.PublicationYear != book2.PublicationYear;
        }

        public override string ToString()
        {
            return $"{Title} by {Author} ({PublicationYear})";
        }
    }
}

