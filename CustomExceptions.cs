using System;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Custom exception for invalid member operations
    /// </summary>
    public class InvalidMemberException : Exception
    {
        public InvalidMemberException(string message) : base(message) { }
        public InvalidMemberException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Custom exception for book availability issues
    /// </summary>
    public class BookNotAvailableException : Exception
    {
        public BookNotAvailableException(string message) : base(message) { }
        public BookNotAvailableException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Custom exception for borrowing limit exceeded
    /// </summary>
    public class BorrowingLimitExceededException : Exception
    {
        public BorrowingLimitExceededException(string message) : base(message) { }
        public BorrowingLimitExceededException(string message, Exception innerException) : base(message, innerException) { }
    }
}

