namespace FitNance.Authorization
{
    // Admins are listed in configuration (Admin:Usernames). An empty or missing list means no admins.
    public static class AdminUsers
    {
        public const string Policy = "Admin";

        public static bool IsAdmin(IConfiguration configuration, string? username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            var admins = configuration.GetSection("Admin:Usernames").Get<string[]>() ?? [];

            return admins.Any(admin => !string.IsNullOrWhiteSpace(admin)
                && string.Equals(admin.Trim(), username.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}
