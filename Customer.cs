using MySql.Data.MySqlClient;
namespace CallCenter
{
    public class Customer : User
    {
        private static readonly string MySqlConString = "server=localhost;user id=root;password=josh17rog;database=call_center;";
        protected bool IsRegistered { get; set; }
        public long AssignedTechnichian { get; protected set; }

        public Customer(string email = "", string name = "", string password = "") : base(email, name, password)
        {
            this.IsRegistered = false;
        }

        /// <summary> Will find and return an user
        /// Either by ID either by email </summary>
        /// <param name="parameter"> Either ID or Email </param>
        /// <param name="searchByID"> True: Search by ID
        /// <para> False: Search by an email (By Default) </para> </param>
        public static async Task<Customer?> GetCustomerAsync(string parameter, bool searchByID = false)
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = MySqlConString;

            string password, name, email, parName;
            long assignedTechnichian;
            uint id;

            if (!searchByID)
            {
                parName = "customerEmail";
            }
            else
            {
                parName = "customerID";
            }

            try {
                await sqlCon.OpenAsync();
                cmd.Connection = sqlCon;

                cmd.CommandText = $"SELECT * FROM `call_center`.`customers` WHERE({parName} = @param);";
                cmd.Parameters.AddWithValue("@param", parameter);

                var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                {
                    reader.Close();
                    Console.Error.WriteLine("Failed to find user");
                    return null;
                }

                id = uint.Parse(reader["customerID"].ToString());
                email = reader["customerEmail"].ToString();
                name = reader["customerName"].ToString();
                password = reader["customerPassword"].ToString();
                if (long.TryParse(reader["assignedTechnichian"].ToString(), out _))
                {
                    assignedTechnichian = long.Parse(reader["assignedTechnichian"].ToString());
                }
                else
                {
                    assignedTechnichian = -1;
                }

                Customer customer = new Customer(email, name, password);
                customer.ID = id;
                customer.IsRegistered = true;
                customer.AssignedTechnichian = assignedTechnichian;
                reader.Close();
                return customer;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to read customer: {ex}");
                return null;
            }
        }

        public static async Task<List<Customer>> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            using var sqlCon = new MySqlConnection(MySqlConString);
            using var cmd = new MySqlCommand("SELECT * FROM `call_center`.`customers`;", sqlCon);

            try
            {
                await sqlCon.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    uint id = uint.Parse(reader["customerID"].ToString()!);
                    string email = reader["customerEmail"].ToString() ?? string.Empty;
                    string name = reader["customerName"].ToString() ?? string.Empty;
                    string password = reader["customerPassword"].ToString() ?? string.Empty;

                    long assignedTechnichian = long.TryParse(reader["assignedTechnichian"]?.ToString(), out long techId)
                        ? techId
                        : -1;

                    Customer customer = new Customer(email, name, password)
                    {
                        ID = id,
                        IsRegistered = true,
                        AssignedTechnichian = assignedTechnichian
                    };

                    customers.Add(customer);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to load customers: {ex}");
            }

            return customers;
        }

        public static async Task<List<Customer>> GetCustomersWithTechnician()
        {
            List<Customer> allCustomers = await GetAllCustomers();
            return allCustomers
                .Where(customer => customer.AssignedTechnichian != -1)
                .ToList();
        }

        public static List<Customer> GetUnassignedCustomers(IEnumerable<Customer> customers)
        {
            if (customers == null)
            {
                return new List<Customer>();
            }

            return customers
                .Where(customer => customer.AssignedTechnichian == -1)
                .ToList();
        }

        public async void RefreshData()
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = MySqlConString;

            try {
                await sqlCon.OpenAsync();
                cmd.Connection = sqlCon;

                cmd.CommandText = $"SELECT * FROM `call_center`.`customers` WHERE(customerID = @id);";
                cmd.Parameters.AddWithValue("@id", this.ID);

                var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                {
                    reader.Close();
                    Console.Error.WriteLine("Failed to find current user");
                    return;
                }

                this.Email = reader["customerEmail"].ToString();
                this.UserName = reader["customerName"].ToString();
                Password = reader["customerPassword"].ToString();

                if (long.TryParse(reader["assignedTechnichian"].ToString(), out _))
                {
                    this.AssignedTechnichian = long.Parse(reader["assignedTechnichian"].ToString());
                }
                else
                {
                    this.AssignedTechnichian = -1;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to read customer: {ex}");
                return;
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
                    this.AssignedTechnichian = -1;


                    cmd.CommandText = $"SELECT * FROM `call_center`.`customers` WHERE(customerEmail = @Email);";
                    var reader = await cmd.ExecuteReaderAsync();
                    if (!await reader.ReadAsync())
                    {
                        reader.Close();
                        Console.Error.WriteLine("Failed to find current user");
                        this.IsRegistered = false;
                        return false;
                    }

                    this.ID = uint.Parse(reader["customerID"].ToString());
                    reader.Close();
                    return isRegistered;
                } // In case of fail
                catch (Exception ex){
                    Console.Error.WriteLine($"\n\nerror: failed to insert the user into the database: {ex}\n\n");
                    this.Password = origPassword;
                    return isRegistered;
                }
            }
            if (!this.IsRegistered)
            {
                Console.Error.WriteLine("error: fields are empty");
            }
            else
            {
                Console.Error.WriteLine("error: user is already registered");
            }

            return isRegistered;
        }

        public override async Task<bool> Login()
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = MySqlConString;

            if (!string.IsNullOrWhiteSpace(this.Email) && !string.IsNullOrWhiteSpace(this.Password))
            {
                try {
                    Customer login = await GetCustomerAsync(this.Email);

                    if (login == null || !login.IsRightPassword(this.Password))
                    {
                        login = null;
                        return false;
                    }
                    else
                    {
                        this.IsRegistered = true;
                        this.Password = login.Password;
                        this.UserName = login.UserName;
                        this.ID = login.ID;
                        this.AssignedTechnichian = login.AssignedTechnichian;
                    }

                    return true;
                }
                catch (Exception ex) {
                    Console.Error.WriteLine($"error: failed to login: {ex}");
                    return false;
                }
            }
            else
            {
                Console.Error.WriteLine("error: fields are empty");
                return false;
            }
        }

        public override async Task<bool> UpdateData(string email = "", string name = "", string password = "", string techID = "")
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = MySqlConString;

            string newEmail = email;
            string newUserName = name;
            string newPassword = password;
            string value = techID;

            try {
                await sqlCon.OpenAsync();
                cmd.Connection = sqlCon;

                cmd.CommandText = $"SELECT * FROM `call_center`.`customers` WHERE(customerID = @id);";
                cmd.Parameters.AddWithValue("@id", this.ID);

                var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                {
                    reader.Close();
                    Console.Error.WriteLine("Failed to find current user");
                    return false;
                }

                if (!string.IsNullOrEmpty(newEmail)) { this.Email = newEmail; }
                if (!string.IsNullOrEmpty(newUserName)) { this.UserName = newUserName;}
                if (!string.IsNullOrEmpty(newPassword))
                {
                    this.Password = newPassword;
                    this.Password = PasswordHasher.HashPassword(this, this.Password);;
                }
                if (long.TryParse(value, out _))
                {
                    this.AssignedTechnichian = long.Parse(value);
                }

                reader.Close();

                cmd.CommandText = $"UPDATE `call_center`.`customers` SET `customerEmail` = @Email, `customerName` = @UserName, `customerPassword` = @Password, `assignedTechnichian` = @Tech WHERE `customerID` = @id;";
                cmd.Parameters.AddWithValue("@Email", this.Email);
                cmd.Parameters.AddWithValue("@UserName", this.UserName);
                cmd.Parameters.AddWithValue("@Password", this.Password);
                cmd.Parameters.AddWithValue("@Tech", this.AssignedTechnichian);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to update customer: {ex}");
                return false;
            }
        }

        public override async Task<bool> DeleteUser()
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = MySqlConString;
            bool isDeleted = false;

            try {
                await sqlCon.OpenAsync();
                cmd.Connection = sqlCon;

                cmd.CommandText = $"DELETE FROM `call_center`.`customers` WHERE `customerID` = @id;";
                cmd.Parameters.AddWithValue("@id", this.ID);

                isDeleted = await cmd.ExecuteNonQueryAsync() > 0;
                if (isDeleted)
                {
                    this.Email = "";
                    this.UserName = "";
                    this.IsRegistered = false;
                    this.ID = null;
                    this.Password = "";
                }

                return isDeleted;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to delete customer: {ex}");
                return false;
            }

        }
    }
}
