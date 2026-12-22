
using System;

namespace Ch01.Console.Domain
{
    /// <summary>
    /// Check-in method constants.
    /// </summary>
    public static class CheckInMethod
    {
        public const string Manual = "Manual";
        public const string QrCode = "QrCode";
    }

    /// <summary>
    /// Represents an event check-in.
    /// </summary>
    public class CheckIn
    {
        public Guid Id { get; private set; }

        public Guid RegistrationId { get; private set; }

        public DateTime CheckedInAt { get; private set; }

        public string Method { get; private set; }

        // Private constructor
        private CheckIn(Guid registrationId, string method)
        {
            Id = Guid.NewGuid();
            RegistrationId = registrationId;
            CheckedInAt = DateTime.UtcNow;
            Method = method;
        }

        /// <summary>
        /// Creates a check-in for a confirmed registration.
        /// </summary>
        public static CheckIn Create(
            Registration registration,
            string method)
        {
            if (registration == null)
            {
                throw new ArgumentNullException(
                    nameof(registration));
            }

            if (registration.Status != RegistrationStatus.Confirmed)
            {
                throw new InvalidOperationException(
                    "Chỉ phiếu đăng ký đã Confirmed mới được check-in.");
            }

            if (method != CheckInMethod.Manual &&
                method != CheckInMethod.QrCode)
            {
                throw new ArgumentException(
                    "Hình thức check-in không hợp lệ.",
                    nameof(method));
            }

            return new CheckIn(registration.Id, method);
        }

        /// <summary>
        /// Returns check-in information.
        /// </summary>
        public string Summary()
        {
            return $"Check-in lúc {CheckedInAt:dd/MM/yyyy HH:mm:ss} " +
                   $"bằng hình thức {Method}.";
        }
    }
}
