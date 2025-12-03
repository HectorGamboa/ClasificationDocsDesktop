namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; } // In a real app, this should be a hash
    public Role Role { get; set; }
}
