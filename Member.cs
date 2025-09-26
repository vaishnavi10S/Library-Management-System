using System;
using System.Collections.Generic;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Base class for all members
    /// </summary>
    public abstract class Member
    {
        public string MemberId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime JoinDate { get; set; }
        public MembershipType Type { get; set; }
        public List<string> BorrowedBooks { get; set; }
        public int MaxBooksAllowed { get; set; }

        public Member()
        {
            BorrowedBooks = new List<string>();
            JoinDate = DateTime.Now;
        }

        public Member(string id, string name, string email, string phone)
        {
            MemberId = id;
            Name = name;
            Email = email;
            Phone = phone;
            BorrowedBooks = new List<string>();
            JoinDate = DateTime.Now;
        }

        public abstract double CalculateFine(DateTime dueDate);
        public abstract int GetMaxBooks();
    }
}

