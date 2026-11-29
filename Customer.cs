using MySql.Data.MySqlClient;
namespace CallCenter
{
    public class Customer : User
    {
        private static readonly string MySqlConString = "server=localhost;user id=root;password=josh17rog;database=call_center;";
        protected bool IsRegistered { get; set; }

        public Customer(string email, string userName, string password) : base(email, userName, password)
        {
            this.IsRegistered = false;
        }

        public static async Task<Customer?> GetCustomerAsync(string parName, string parameter)
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = MySqlConString;

            string password, name, email;
            uint id;

            try {
                await sqlCon.OpenAsync();
                cmd.Connection = sqlCon;

                cmd.CommandText = $"SELECT * FROM `call_center`.`customers` WHERE({parName} = @param);";
                cmd.Parameters.AddWithValue("@param", parameter);

                var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                {
                    Console.Error.WriteLine("Failed to find user");
                    return null;
                }

                id = uint.Parse(reader["customerID"].ToString());
                email = reader["customerEmail"].ToString();
                name = reader["customerName"].ToString();
                password = reader["customerPassword"].ToString();

                Customer customer = new Customer(email, name, password);
                customer.Id = id;
                customer.IsRegistered = true;
                return customer;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to read customer: {ex}");
                return null;
            }
        }

        public override async Task<bool> Register()
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = MySqlConString;
            string origPassword = this.Password;
            bool isRegistered = false;

            if (!this.IsRegistered && ValidFields())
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
                    this.IsRegistered = isRegistered;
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
