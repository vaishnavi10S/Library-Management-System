using System;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Student member class inheriting from Member
    /// </summary>
    public class StudentMember : Member
    {
        public string StudentId { get; set; }
        public string Institution { get; set; }

        public StudentMember() : base()
        {
            Type = MembershipType.Student;
            MaxBooksAllowed = 3;
        }

        public StudentMember(string id, string name, string email, string phone, string studentId, string institution)
            : base(id, name, email, phone)
        {
            StudentId = studentId;
            Institution = institution;
            Type = MembershipType.Student;
            MaxBooksAllowed = 3;
        }

        public override double CalculateFine(DateTime dueDate)
        {
            int daysOverdue = (DateTime.Now - dueDate).Days;
            if (daysOverdue <= 0) return 0;
            return daysOverdue * 0.50; // $0.50 per day for students
        }

        public override int GetMaxBooks()
        {
            return 3;
        }
    }
}

