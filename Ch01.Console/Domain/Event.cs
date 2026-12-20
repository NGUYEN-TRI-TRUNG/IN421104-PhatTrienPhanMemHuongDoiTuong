
using System;

namespace Ch01.Console.Domain
{
    /// <summary>
    /// Represents a club event.
    /// </summary>
    public class Event
    {
        public Guid Id { get; private set; }

        // Foreign key
        public Guid ClubId { get; private set; }

        public string Title { get; private set; }

        public DateTime Date { get; private set; }

        public int Capacity { get; private set; }

        public bool IsOnline { get; private set; }

        // Private constructor
        private Event(
            Guid clubId,
            string title,
            DateTime date,
            int capacity,
            bool isOnline)
        {
            Id = Guid.NewGuid();
            ClubId = clubId;
            Title = title;
            Date = date;
            Capacity = capacity;
            IsOnline = isOnline;
        }

        /// <summary>
        /// Creates a validated event.
        /// </summary>
        public static Event Create(
            Guid clubId,
            string title,
            DateTime date,
            int capacity,
            bool isOnline = false)
        {
            if (clubId == Guid.Empty)
            {
                throw new ArgumentException(
                    "ClubId không hợp lệ",
                    nameof(clubId));
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException(
                    "Tiêu đề sự kiện không được để trống",
                    nameof(title));
            }

            if (capacity <= 0)
            {
                throw new ArgumentException(
                    "Sức chứa phải lớn hơn 0",
                    nameof(capacity));
            }

            return new Event(
                clubId,
                title.Trim(),
                date,
                capacity,
                isOnline);
        }

        /// <summary>
        /// Checks whether the event has available capacity.
        /// </summary>
        public bool HasCapacity(int registeredCount)
        {
            if (registeredCount < 0)
            {
                throw new ArgumentException(
                    "Số lượng đăng ký không được âm",
                    nameof(registeredCount));
            }

            return registeredCount < Capacity;
        }
    }
}
