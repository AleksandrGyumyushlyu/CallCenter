using MySql.Data.MySqlClient;
namespace CallCenter
{
    public class Technician : User
    {
        private static readonly string MySqlConString = "server=localhost;user id=root;password=josh17rog;database=call_center;";
        protected bool IsRegistered { get; set; }
        public string Title { get; protected set; }

        public Technician(string email = "", string name = "", string password = "") : base(email, name, password)
        {
            this.IsRegistered = false;
        }

        /// <summary> Will find and return an user
        /// Either by ID either by email </summary>
        /// <param name="parameter"> Either ID or Email </param>
        /// <param name="searchByID"> True: Search by ID
        /// <para> False: Search by an email (By Default) </para> </param>
        public static async Task<Technician?> GetTechAsync(string parameter, bool searchByID = false)
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = MySqlConString;

            string password, name, email, parName, title;
            uint id;

            if (!searchByID)
            {
                parName = "techEmail";
            }
            else
            {
                parName = "techID";
            }

            try {
                await sqlCon.OpenAsync();
                cmd.Connection = sqlCon;

                cmd.CommandText = $"SELECT * FROM `call_center`.`technicians` WHERE({parName} = @param);";
                cmd.Parameters.AddWithValue("@param", parameter);

                var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                {
                    reader.Close();
                    Console.Error.WriteLine("Failed to find user");
                    return null;
                }

                id = uint.Parse(reader["techID"].ToString());
                email = reader["techEmail"].ToString();
                name = reader["techName"].ToString();
                password = reader["techPassword"].ToString();
                title = reader["techTitle"].ToString();

                Technician Tech = new Technician(email, name, password);
                Tech.ID = id;
                Tech.IsRegistered = true;
                Tech.Title = title;
                reader.Close();
                return Tech;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to read Tech: {ex}");
                return null;
            }
        }

        public static async Task<List<Technician>> GetAllTechnicians()
        {
            List<Technician> technicians = new List<Technician>();

            using var sqlCon = new MySqlConnection(MySqlConString);
            using var cmd = new MySqlCommand("SELECT * FROM `call_center`.`technicians`;", sqlCon);

            try
            {
                await sqlCon.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    uint id = uint.Parse(reader["techID"].ToString()!);
                    string email = reader["techEmail"].ToString() ?? string.Empty;
                    string name = reader["techName"].ToString() ?? string.Empty;
                    string password = reader["techPassword"].ToString() ?? string.Empty;
                    string title = reader["techTitle"]?.ToString() ?? string.Empty;

                    Technician tech = new Technician(email, name, password)
                    {
                        ID = id,
                        IsRegistered = true,
                        Title = title
                    };

                    technicians.Add(tech);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to load technicians: {ex}");
            }

            return technicians;
        }

        public async void RefreshData()
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = MySqlConString;

            try {
                await sqlCon.OpenAsync();
                cmd.Connection = sqlCon;

                cmd.CommandText = $"SELECT * FROM `call_center`.`technicians` WHERE(techID = @id);";
                cmd.Parameters.AddWithValue("@id", this.ID);

                var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                {
                    reader.Close();
                    Console.Error.WriteLine("Failed to find current user");
                    return;
                }

                this.Email = reader["techEmail"].ToString();
                this.UserName = reader["techName"].ToString();
                Password = reader["techPassword"].ToString();
                this.Title = reader["techTitle"].ToString();

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to read Tech: {ex}");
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
                    cmd.CommandText = $"INSERT INTO `technicians` (`techEmail`, `techName`, `techPassword`) VALUES (@Email, @UserName, @Password);";
                    cmd.Parameters.AddWithValue("@Email", this.Email);
                    cmd.Parameters.AddWithValue("@UserName", this.UserName);
                    cmd.Parameters.AddWithValue("@Password", this.Password);

                    isRegistered = await cmd.ExecuteNonQueryAsync() > 0;
                    this.IsRegistered = isRegistered;
                    this.Title = "Intern";


                    cmd.CommandText = $"SELECT * FROM `call_center`.`technicians` WHERE(techEmail = @Email);";
                    var reader = await cmd.ExecuteReaderAsync();
                    if (!await reader.ReadAsync())
                    {
                        reader.Close();
                        Console.Error.WriteLine("Failed to find current user");
                        this.IsRegistered = false;
                        return false;
                    }

                    this.ID = uint.Parse(reader["techID"].ToString());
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
                    Technician login = await GetTechAsync(this.Email);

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
                        this.Title = login.Title;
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

        public override async Task<bool> UpdateData(string email = "", string name = "", string password = "", string title = "")
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = MySqlConString;

            string newEmail = email;
            string newUserName = name;
            string newPassword = password;
            string value = title;

            try {
                await sqlCon.OpenAsync();
                cmd.Connection = sqlCon;

                cmd.CommandText = $"SELECT * FROM `call_center`.`technicians` WHERE(techID = @id);";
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
                if (!string.IsNullOrEmpty(value))
                {
                    this.Title = value;
                }

                reader.Close();

                cmd.CommandText = $"UPDATE `call_center`.`technicians` SET `techEmail` = @Email, `techName` = @UserName, `techPassword` = @Password, `techTitle` = @Title WHERE `techID` = @id;";
                cmd.Parameters.AddWithValue("@Email", this.Email);
                cmd.Parameters.AddWithValue("@UserName", this.UserName);
                cmd.Parameters.AddWithValue("@Password", this.Password);
                cmd.Parameters.AddWithValue("@Title", this.Title);
    
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to update Tech: {ex}");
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

                cmd.CommandText = $"DELETE FROM `call_center`.`technicians` WHERE `techID` = @id;";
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
                Console.WriteLine($"Failed to delete Tech: {ex}");
                return false;
            }

        }
    }
}
