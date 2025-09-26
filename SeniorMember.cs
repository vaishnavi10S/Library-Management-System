using System;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Senior member class inheriting from Member
    /// </summary>
    public class SeniorMember : Member
    {
        public DateTime DateOfBirth { get; set; }

        public SeniorMember() : base()
        {
            Type = MembershipType.Senior;
            MaxBooksAllowed = 4;
        }

        public SeniorMember(string id, string name, string email, string phone, DateTime dateOfBirth)
            : base(id, name, email, phone)
        {
            DateOfBirth = dateOfBirth;
            Type = MembershipType.Senior;
            MaxBooksAllowed = 4;
        }

        public override double CalculateFine(DateTime dueDate)
        {
            int daysOverdue = (DateTime.Now - dueDate).Days;
            if (daysOverdue <= 0) return 0;
            return daysOverdue * 0.25; // $0.25 per day for seniors (discounted)
        }

        public override int GetMaxBooks()
        {
            return 4;
        }
    }
}

