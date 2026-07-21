using System.Text.RegularExpressions;

namespace SpamDetectionAPI.Services
{
    public class ValidationService
    {
        // ================= EMAIL VALIDATION =================
        public bool IsValidEmailFormat(string email)
        {
            if (string.IsNullOrEmpty(email))
                return false;

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        public bool IsDisposableEmail(string email)
        {
            string[] disposableDomains =
            {
                "tempmail.com",
                "mailinator.com",
                "trashmail.com",
                "10minutemail.com",
                ""
            };

            string domain = email.Split('@').Last();
            return disposableDomains.Contains(domain);
        }

        public bool IsSuspiciousEmail(string email)
        {
            string prefix = email.Split('@')[0];
            if (prefix.Contains("spam") ||
    prefix.Contains("fake") ||
    prefix.Contains("test"))
                return true;

            // too many numbers or random pattern
            return Regex.IsMatch(prefix, @"[0-9]{5,}")
                || Regex.IsMatch(prefix, @"(.)\1{3,}");
        }

        // ================= NAME VALIDATION =================
        public bool IsFakeName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return true;

            string lower = name.ToLower();

            string[] fakeNames =
            {
                "test user",
                "admin admin",
                "qwerty asdf",
                "xyz",
                "sample user",
                "spam",
                "fake",
                "unknown",
                "anonymous"
            };

            if (fakeNames.Contains(lower))
                return true;

            // numbers in name
            if (Regex.IsMatch(name, @"[0-9]"))
                return true;
            if (Regex.IsMatch(lower, @"(.)\1{2,}"))
                return true;

            return false;
        }

        // ================= PHONE VALIDATION =================
        public bool IsInvalidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return true;

            // Remove spaces and hyphens
            phone = phone.Replace(" ", "").Replace("-", "");

            // Only digits allowed
            if (!Regex.IsMatch(phone, @"^\d+$"))
                return true;

            // Length must be between 10 and 15
            if (phone.Length < 10 || phone.Length > 15)
                return true;

            // All digits the same (1111111111, 9999999999)
            if (Regex.IsMatch(phone, @"^(.)\1+$"))
                return true;
            if (Regex.IsMatch(phone, @"(.)\1{3,}"))
                return true;

            // Obvious fake numbers
            if (phone == "1234567890" ||
                phone == "0123456789" ||
                phone == "9876543210")
                return true;

            return false;
        }
    }
}