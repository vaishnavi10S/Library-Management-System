using System;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Adult member class inheriting from Member
    /// </summary>
    public class AdultMember : Member
    {
        public string Occupation { get; set; }

        public AdultMember() : base()
        {
            Type = MembershipType.Adult;
            MaxBooksAllowed = 5;
        }

        public AdultMember(string id, string name, string email, string phone, string occupation)
            : base(id, name, email, phone)
        {
            Occupation = occupation;
            Type = MembershipType.Adult;
            MaxBooksAllowed = 5;
        }

        public override double CalculateFine(DateTime dueDate)
        {
            int daysOverdue = (DateTime.Now - dueDate).Days;
            if (daysOverdue <= 0) return 0;
            return daysOverdue * 1.00; // $1.00 per day for adults
        }

        public override int GetMaxBooks()
        {
            return 5;
        }
    }
}

