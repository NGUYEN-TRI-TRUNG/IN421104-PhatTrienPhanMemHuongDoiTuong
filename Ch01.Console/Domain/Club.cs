
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ch01.Console.Domain
{
    /// <summary>
    /// Represents a club.
    /// </summary>
    public class Club
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public string Description { get; private set; }

        public DateTime CreatedAt { get; private set; }

        // Danh sách thành viên chỉ được quản lý bên trong Club.
        private readonly List<Member> _members = new List<Member>();

        // Bên ngoài chỉ được xem danh sách.
        public IReadOnlyList<Member> Members => _members.AsReadOnly();

        // Constructor private.
        private Club(string name, string description)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            CreatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Creates a new club.
        /// </summary>
        public static Club Create(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Tên câu lạc bộ không được để trống",
                    nameof(name));
            }

            return new Club(name.Trim(), description?.Trim() ?? string.Empty);
        }

        /// <summary>
        /// Adds a member to the club.
        /// </summary>
        public void AddMember(Member member)
        {
            if (member == null)
            {
                throw new ArgumentNullException(nameof(member));
            }

            if (_members.Any(m => m.Id == member.Id))
            {
                throw new InvalidOperationException(
                    "Thành viên đã tồn tại trong câu lạc bộ.");
            }

            _members.Add(member);
        }

        /// <summary>
        /// Returns the number of members.
        /// </summary>
        public int MemberCount()
        {
            return _members.Count;
        }
    }
}
