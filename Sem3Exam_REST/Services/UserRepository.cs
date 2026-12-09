using Sem3Exam_REST.Models;

namespace Sem3Exam_REST.Services
{
    public class UserRepository
    {
        private readonly object _usersLock = new();
        private readonly List<User> _users = new()
        {
            new User
            {
                Profile = new UserProfile
                {
                    Username = "admin",
                    PriceArea = "DK1",
                    PriceThresholds = new UserPriceThresholds { GoodPrice = 0.8, ExpensivePrice = 1.4 }
                }
            }
        };

        public User? GetByUsername(string username)
        {
            lock (_usersLock)
            {
                var user = _users.FirstOrDefault(user => user.Profile.Username == username);
                return user is null ? null : CopyUser(user);
            }
        }

        public User? UpdateProfile(string username, UserProfile profile)
        {
            lock (_usersLock)
            {
                var user = _users.FirstOrDefault(user => user.Profile.Username == username);
                if (user is null)
                {
                    return null;
                }

                user.Profile.PriceArea = profile.PriceArea;
                user.Profile.PriceThresholds.GoodPrice = profile.PriceThresholds.GoodPrice;
                user.Profile.PriceThresholds.ExpensivePrice = profile.PriceThresholds.ExpensivePrice;
                return CopyUser(user);
            }
        }

        private static User CopyUser(User user)
        {
            return new User
            {
                Profile = new UserProfile
                {
                    Username = user.Profile.Username,
                    PriceArea = user.Profile.PriceArea,
                    PriceThresholds = new UserPriceThresholds
                    {
                        GoodPrice = user.Profile.PriceThresholds.GoodPrice,
                        ExpensivePrice = user.Profile.PriceThresholds.ExpensivePrice
                    }
                }
            };
        }
    }
}
