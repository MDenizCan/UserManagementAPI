using System;
namespace datasoftsunum.Models.DTO;


public class LoginDto
{
    public required string UserMail { get; set; }
    public required string Password { get; set; }
}


