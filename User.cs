using Microsoft.AspNetCore.Identity;
using MySql.Data.MySqlClient;

namespace CallCenter
{
    public abstract class User
    {
        protected static readonly PasswordHasher<User> PasswordHasher = new PasswordHasher<User>();

        public uint? ID { get; protected set;}
        public string Email { get; protected set; }
        public string UserName { get; protected set; }
        protected string Password { get;  set; }

        public User(string email, string userName, string password)
        {
            this.ID = null;
            this.Email = email;
            this.UserName = userName;
            this.Password = password;
        }

        public virtual bool ValidFields()
        {
            return !string.IsNullOrWhiteSpace(this.Email) && !string.IsNullOrWhiteSpace(this.UserName) && !string.IsNullOrWhiteSpace(this.Password);
        }

        protected bool IsRightPassword(string inputPassword)
        {
            if (string.IsNullOrWhiteSpace(inputPassword))
            {
                return false;
            }

            var result = PasswordHasher.VerifyHashedPassword(this, this.Password, inputPassword);

            return result is PasswordVerificationResult.Success
                or PasswordVerificationResult.SuccessRehashNeeded;
        }

        public abstract Task<bool> Register();
        public abstract Task<bool> Login();
        public abstract Task<bool> UpdateData(string newEmail = "", string newUserName = "", string newPassword = "", string parameter = "", string value = "");
        public abstract Task<bool> DeleteUser();
    }
}
