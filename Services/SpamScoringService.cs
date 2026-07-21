using SpamDetectionAPI.Models;

namespace SpamDetectionAPI.Services
{
    public class SpamScoringService
    {
        private readonly ValidationService _validation;

        public SpamScoringService(ValidationService validation)
        {
            _validation = validation;
        }

        public SpamResult CalculateScore(UserRegistration user)
        {
            int score = 0;
            var reasons = new List<string>();
           

            // ================= EMAIL =================

            if (!_validation.IsValidEmailFormat(user.Email))
            {
                score += 30;
                reasons.Add("Invalid email format");
            }

            if (_validation.IsDisposableEmail(user.Email))
            {
                score += 40;
                reasons.Add("Disposable email detected");
            }

            if (_validation.IsSuspiciousEmail(user.Email))
            {
                score += 40;
                reasons.Add("Suspicious email pattern");
            }

            // ================= NAME =================

            if (_validation.IsFakeName(user.Name))
            {
                score += 40;
                reasons.Add("Fake or suspicious name");
            }

            // ================= PHONE =================

            if (_validation.IsInvalidPhone(user.Phone))
            {
                score += 30;
                reasons.Add("Invalid phone number");
            }

            // ================= CLASSIFICATION =================

            string classification;

            if (score < 20)
                classification = "Genuine";
            else if (score < 50)
                classification = "Suspicious";
            else
                classification = "Spam";

            // ================= AI OUTPUT =================

            int probability = Math.Min(score, 100);

            int confidence = score switch
            {
                >= 80 => 98,
                >= 60 => 95,
                >= 40 => 90,
                >= 20 => 85,
                _ => 80
            };

            string recommendation =
     score < 20 ? "Approve" :
     score < 50 ? "Manual Review" :
     "Reject";

            return new SpamResult
            {
                SpamScore = score,
                SpamProbability = probability,
                Classification = classification,
                ConfidenceScore = confidence,
                AiConfidence = Math.Max(0, 100 - score),
                Recommendation = recommendation,
                Reasons = reasons
            };
        }
    }
}