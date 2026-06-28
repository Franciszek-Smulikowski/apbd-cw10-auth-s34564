namespace apbd_cw10_auth_s34564.Models;

public class AppUser
{
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public ICollection<UserNote> Notes { get; set; } = new List<UserNote>();
}
