namespace datasoftsunum.Models.Entity;

public class User
{
    public int Id { get; set; }
    public required string UserNickname { get; set; }
    public required string UserMail { get; set; }
    public required string PasswordHash { get; set; }
    public required string UserName { get; set; }
    public required string UserSurname { get; set; }
    public int UserAge { get; set; }
}
