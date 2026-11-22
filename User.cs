using MySql.Data.MySqlClient;

namespace CallCenter
{
    public abstract class User
    {
        public uint? Id { get; set;}
        public string Email { get; set; }
        public string UserName { get; set; }
        public string? Password { get; set; }
        public string? PasswordHash { get; set; }
        public abstract string SQLTable { get; set;}

        public virtual bool IsNullOrWhiteSpaceFields()
        {
            return !string.IsNullOrWhiteSpace(this.Email) && !string.IsNullOrWhiteSpace(this.UserName) && !string.IsNullOrWhiteSpace(this.Password);
        }

        public async Task<bool> Registration(string Email, string UserName, string Password)
        {
            MySqlConnection sqlCon = new MySqlConnection();
            MySqlCommand cmd = new MySqlCommand();
            sqlCon.ConnectionString = "server=localhost;user id=root;password=josh17rog;database=csproject;";

            if (User.IsNullOrWhiteSpaceFields())
            {
                await sqlCon.OpenAsync();
                cmd.Connection = sqlCon;

                try{

                    cmd.CommandText = $"INSERT INTO `csproject`.`customers` (`customerEmail`, `customerName`, `customerPassword`) VALUES ('@a', '@b', '@c');";
                    cmd.Parameters.AddWithValue("@a", Email);
                    cmd.Parameters.AddWithValue("@b", UserName);
                    cmd.Parameters.AddWithValue("@c", Password);

                    await cmd.ExecuteNonQueryAsync();
                    return true;
                }
                catch (Exception ex){
                    Console.Error.WriteLine($"\n\nerror: failed to insert the user into the database: {ex}\n\n");
                    return false;
                }
            }

            return false;
        }
    }
}
