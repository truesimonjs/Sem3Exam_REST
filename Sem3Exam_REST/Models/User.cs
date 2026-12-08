namespace Sem3Exam_REST.Models
{
    public class User
    {
        public UserProfile Profile { get; set; } = new();
    }

    public class UserProfile
    {
        public string Username { get; set; } = string.Empty;
        public string PriceArea { get; set; } = string.Empty;
        public UserPriceThresholds PriceThresholds { get; set; } = new();
    }

    public class UserPriceThresholds
    {
        public double GoodPrice { get; set; }
        public double ExpensivePrice { get; set; }
    }
}
