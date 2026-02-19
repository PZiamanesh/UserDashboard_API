namespace UserDashboard.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime Lastlogin { get; set; }
    public bool IsActive { get; set; }
}
