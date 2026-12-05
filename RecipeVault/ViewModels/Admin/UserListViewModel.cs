namespace RecipeVault.ViewModels.Admin
{
    // One row in the Admin user list.
    public class UserListViewModel
    {
        public string Id { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string DisplayName { get; set; } = null!;

        public bool IsAdministrator { get; set; }

        public int RecipeCount { get; set; }

        public int ReviewCount { get; set; }
    }
}
