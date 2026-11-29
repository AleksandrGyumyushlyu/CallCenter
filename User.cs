using Microsoft.AspNetCore.Identity;
using MySql.Data.MySqlClient;

namespace CallCenter
{
    public abstract class User
    {
        protected static readonly PasswordHasher<User> PasswordHasher = new PasswordHasher<User>();

        public uint? Id { get; protected set;}
        public string Email { get; protected set; }
        public string UserName { get; protected set; }
        protected string Password { get;  set; }

        public User(string email, string userName, string password)
        {
            this.Id = null;
            this.Email = email;
            this.UserName = userName;
            this.Password = password;
        }

        // TODO: User builder function to read from database (STATIC)

        public virtual bool ValidFields()
        {
            return !string.IsNullOrWhiteSpace(this.Email) && !string.IsNullOrWhiteSpace(this.UserName) && !string.IsNullOrWhiteSpace(this.Password);
        }

        // TODO: ImplementCustom for each inherit:

        public abstract Task<bool> Register();

        // public abstract Task<uint> ReadID();
        // public abstract Task<string> ReadEmail();
        // public abstract Task<string> ReadUserName();
        // public abstract Task<string> ReadPassword();

        // TODO: Get Hash Salt functions to compare hash
    }
}
