using Microsoft.AspNetCore.Mvc;
using datasoftsunum.Data;
using datasoftsunum.Models;

namespace datasoftsunum.Controllers;

[Route("api/[controller]")]   
[ApiController]
public class UsersController : ControllerBase
{
    
    private readonly ApplicationDbContext _db;

    public UsersController(ApplicationDbContext db)
    {
        _db = db;
    }

    
    [HttpGet]
    public IActionResult GetAll()
    {
        var users = _db.Users.ToList();
        return Ok(users);
    }

    
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var user = _db.Users.Find(id);

        return user != null ? Ok(user) : NotFound("User not found");
    }

    
    [HttpPost]
    public IActionResult Create(User user)
    {
        _db.Users.Add(user);
        _db.SaveChanges();

        return Ok(user);
    }

    
    [HttpPut("{id}")]
    public IActionResult Update(int id, User user)
    {
        var existing = _db.Users.Find(id);

        if (existing == null)
            return NotFound("User not found");

        
        existing.UserNickname = user.UserNickname;
        existing.UserName = user.UserName;
        existing.UserSurname = user.UserSurname;
        existing.UserAge = user.UserAge;
        existing.UserMail = user.UserMail;
        existing.UserPassword = user.UserPassword;

        _db.SaveChanges();

        return Ok(existing);
    }

    
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = _db.Users.Find(id);

        if (user == null)
            return NotFound("User not found");

        _db.Users.Remove(user);
        _db.SaveChanges();

        return Ok("User deleted");
    }
}