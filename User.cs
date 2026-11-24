using MySql.Data.MySqlClient;

namespace CallCenter
{
    public class User
    {
        public uint? Id { get; set;}
        public string Email { get; set; }
        public string UserName { get; set; }
        public string? Password { get; set; }
        public string? PasswordHash { get; set; }
        // public abstract string SQLTable { get; set;}

        public User(string email, string userName, string password)
        {
            this.Email = email;
            this.UserName = userName;
            this.Password = password;
        }

        public virtual bool CanRegister()
        {
            return !string.IsNullOrWhiteSpace(this.Email) && !string.IsNullOrWhiteSpace(this.UserName) && !string.IsNullOrWhiteSpace(this.Password);
        }

        public async Task<bool> Registration()
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = "server=localhost;user id=root;password=josh17rog;database=csproject;";
            bool isRegistered = false;

            if (CanRegister())
            {
                await sqlCon.OpenAsync();
                cmd.Connection = sqlCon;
                this.PasswordHash = this.Password.GetHashCode().ToString();

                try{
                    cmd.CommandText = $"INSERT INTO `csproject`.`customers` (`customerEmail`, `customerName`, `customerPassword`) VALUES (@a, @b, @c);";
                    cmd.Parameters.AddWithValue("@a", this.Email);
                    cmd.Parameters.AddWithValue("@b", this.UserName);
                    cmd.Parameters.AddWithValue("@c", this.PasswordHash);

                    isRegistered = await cmd.ExecuteNonQueryAsync() > 0;
                    if (isRegistered)
                    {
                        this.Password = null;
                    }
                    else
                    {
                        this.PasswordHash = null;
                    }
                    return isRegistered;
                }
                catch (Exception ex){
                    Console.Error.WriteLine($"\n\nerror: failed to insert the user into the database: {ex}\n\n");
                    return isRegistered;
                }
            }
            Console.WriteLine("Fields are empty");

            return isRegistered;
        }
    }
}
