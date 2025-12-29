namespace WebApplication10.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public ICollection<Note> Notes { get; set; }
    }
}
