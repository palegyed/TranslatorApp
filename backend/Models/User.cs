namespace Backend.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public required byte[] PasswordHash { get; set; }
        public required byte[] PasswordSalt { get; set; }
        public ICollection<Translation> Translations { get; set; } = new List<Translation>();
        //Szerepkör hozzáadása (pl. "User", "Admin")
        public string Role { get; set; } = "User";
    }
}
