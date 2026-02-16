using System;
namespace datasoftsunum.Models.DTO;


public class AddUserDto
{
    public required string UserNickname { get; set; }
    public required string UserMail { get; set; }
    public required string UserName { get; set; }
    public required string UserSurname { get; set; }
    public required string Password { get; set; }
    public int UserAge { get; set; }
}

