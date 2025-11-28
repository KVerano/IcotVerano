namespace SmartLibrary.Services
{
    public static class LoginService
    {
        public static string GetRole(string email)
        {
            return email.ToLower().Contains("admin") ? "Admin" : "User";
        }
    }
}
