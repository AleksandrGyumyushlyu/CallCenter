using MySql.Data.MySqlClient;
namespace CallCenter
{
    public class Customer : User
    {
        private static readonly string MySqlConString = "server=localhost;user id=root;password=josh17rog;database=call_center;";

        public Customer(string email, string userName, string password) : base(email, userName, password) { }

        public override async Task<bool> Register()
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = MySqlConString;
            bool isRegistered = false;
            string origPassword = this.Password;

            if (ValidFields())
            {
                await sqlCon.OpenAsync();
                cmd.Connection = sqlCon;

                this.Password = PasswordHasher.HashPassword(this, this.Password);

                try{ // SQL:
                    cmd.CommandText = $"INSERT INTO `customers` (`customerEmail`, `customerName`, `customerPassword`) VALUES (@Email, @UserName, @Password);";
                    cmd.Parameters.AddWithValue("@Email", this.Email);
                    cmd.Parameters.AddWithValue("@UserName", this.UserName);
                    cmd.Parameters.AddWithValue("@Password", this.Password);

                    isRegistered = await cmd.ExecuteNonQueryAsync() > 0;
                    return isRegistered;
                } // In case of fail
                catch (Exception ex){
                    Console.Error.WriteLine($"\n\nerror: failed to insert the user into the database: {ex}\n\n");
                    this.Password = origPassword;
                    return isRegistered;
                }
            }
            Console.Error.WriteLine("Fields are empty");

            return isRegistered;
        }
    }
}
