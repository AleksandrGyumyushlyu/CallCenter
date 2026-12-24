using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace CallCenter
{
    public class SessionService
    {
        private readonly ProtectedSessionStorage _sessionStorage;

        public SessionService(ProtectedSessionStorage sessionStorage)
        {
            _sessionStorage = sessionStorage;
        }

        public async Task SetUserAsync(uint id, string role) // role: "Customer" или "Technician"
        {
            await _sessionStorage.SetAsync("UserId", id);
            await _sessionStorage.SetAsync("UserRole", role);
        }

        public async Task<(uint? Id, string? Role)> GetUserAsync()
        {
            try
            {
                var idResult = await _sessionStorage.GetAsync<uint>("UserId");
                var roleResult = await _sessionStorage.GetAsync<string>("UserRole");

                if (idResult.Success && roleResult.Success)
                {
                    return (idResult.Value, roleResult.Value);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return (null, null);
        }

        public async Task LogoutAsync()
        {
            await _sessionStorage.DeleteAsync("UserId");
            await _sessionStorage.DeleteAsync("UserRole");
        }
    }
}
