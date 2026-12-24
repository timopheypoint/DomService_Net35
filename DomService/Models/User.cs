namespace DomService.Models
{
    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }
        public bool IsBlocked { get; set; }
        /// <summary>
        /// Лицевой счёт плательщика (для Operator/Admin = null).
        /// </summary>
        public string AccountNumber { get; set; }

        public User(string login, string password, string fullName, UserRole role)
        {
            Login = login;
            Password = password;
            FullName = fullName;
            Role = role;
            IsBlocked = false;
            AccountNumber = null;
        }

        public User(string login, string password, string fullName, UserRole role, string accountNumber)
        {
            Login = login;
            Password = password;
            FullName = fullName;
            Role = role;
            IsBlocked = false;
            AccountNumber = accountNumber;
        }
    }
}
