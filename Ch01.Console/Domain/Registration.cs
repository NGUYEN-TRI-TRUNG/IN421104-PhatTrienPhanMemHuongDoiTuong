
using System;

namespace Ch01.Console.Domain
{
    /// <summary>
    /// Registration status constants.
    /// </summary>
    public static class RegistrationStatus
    {
        public const string Pending = "Pending";
        public const string Confirmed = "Confirmed";
        public const string Cancelled = "Cancelled";
    }

    /// <summary>
    /// Represents an event registration.
    /// </summary>
    public class Registration
    {
        public Guid Id { get; private set; }

        public Guid MemberId { get; private set; }

        public Guid EventId { get; private set; }

        public DateTime RegisteredAt { get; private set; }

        public string Status { get; private set; }

        // Private constructor
        private Registration(Guid memberId, Guid eventId)
        {
            Id = Guid.NewGuid();
            MemberId = memberId;
            EventId = eventId;
            RegisteredAt = DateTime.UtcNow;
            Status = RegistrationStatus.Pending;
        }

        /// <summary>
        /// Creates a new registration.
        /// </summary>
        public static Registration Create(Guid memberId, Guid eventId)
        {
            if (memberId == Guid.Empty)
            {
                throw new ArgumentException(
                    "MemberId không hợp lệ",
                    nameof(memberId));
            }

            if (eventId == Guid.Empty)
            {
                throw new ArgumentException(
                    "EventId không hợp lệ",
                    nameof(eventId));
            }

            return new Registration(memberId, eventId);
        }

        /// <summary>
        /// Confirms a pending registration.
        /// </summary>
        public void Confirm()
        {
            if (Status != RegistrationStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Chỉ có thể xác nhận phiếu đăng ký đang Pending.");
            }

            Status = RegistrationStatus.Confirmed;
        }

        /// <summary>
        /// Cancels a pending or confirmed registration.
        /// </summary>
        public void Cancel()
        {
            if (Status == RegistrationStatus.Cancelled)
            {
                throw new InvalidOperationException(
                    "Phiếu đăng ký đã bị hủy trước đó.");
            }

            if (Status != RegistrationStatus.Pending &&
                Status != RegistrationStatus.Confirmed)
            {
                throw new InvalidOperationException(
                    "Trạng thái đăng ký không hợp lệ.");
            }

            Status = RegistrationStatus.Cancelled;
        }
    }
}
