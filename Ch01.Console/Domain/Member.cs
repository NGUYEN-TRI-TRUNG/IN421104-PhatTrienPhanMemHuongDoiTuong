
namespace Ch01.Console.Domain
{
    /// <summary>
    /// Represents a club member.
    /// </summary>
    public class Member
    {
        /// <summary>Member's unique identifier.</summary>
        public Guid Id { get; private set; }

        /// <summary>Member's display name.</summary>
        public string Name { get; private set; }

        /// <summary>Member's email address.</summary>
        public string Email { get; private set; }

        /// <summary>Member's student code.</summary>
        public string StudentCode { get; private set; }

        /// <summary>Date the member joined.</summary>
        public DateTime JoinedAt { get; private set; }

        /// <summary>Indicates whether the member is active.</summary>
        public bool IsActive { get; private set; }

        // Private constructor: chỉ Create() được phép tạo Member.
        private Member(string name, string email, string studentCode)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            StudentCode = studentCode;
            JoinedAt = DateTime.UtcNow;
            IsActive = true;
        }

        /// <summary>Creates a validated member.</summary>
        public static Member Create(
            string name,
            string email,
            string studentCode)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Tên không được trống", nameof(name));

            if (string.IsNullOrWhiteSpace(studentCode))
                throw new ArgumentException(
                    "Mã sinh viên không được trống", nameof(studentCode));

            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new ArgumentException(
                    "Email không hợp lệ", nameof(email));

            return new Member(
                name.Trim(),
                email.Trim(),
                studentCode.Trim());
        }

        public override string ToString()
        {
            return $"{Name} ({StudentCode})";
        }
    }
}
