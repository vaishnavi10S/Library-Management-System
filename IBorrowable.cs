using System;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Interface for borrowable items
    /// </summary>
    public interface IBorrowable
    {
        bool Borrow(string memberId);
        bool Return(string memberId);
        bool IsAvailable { get; }
    }
}

