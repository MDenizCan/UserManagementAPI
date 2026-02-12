namespace datasoftsunum.Models;

public class User
{
    public int Id { get; set; }
    public required string UserNickname { get; set; }
    public required string UserMail { get; set; }
    public required string UserPassword { get; set; }
    public required string UserName { get; set; }
    public required string UserSurname { get; set; }
    public int UserAge { get; set; }
}
