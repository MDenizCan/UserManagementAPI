using Microsoft.AspNetCore.Mvc;
using datasoftsunum.Data;
using datasoftsunum.Models.Entity;
using datasoftsunum.Models.DTO;
using System.Numerics;

namespace datasoftsunum.Controllers;

//localhost:5033/api/users
[Route("api/[controller]")]//[controller] users'a isaret ediyor
[ApiController]
public class UsersController : ControllerBase
{
    
    //programa enjekte edilen dbcontext her yerde kullanilabiliyor onuda burda db ye baglanmak icin kullaniyoruz
    private readonly ApplicationDbContext _db;

    public UsersController(ApplicationDbContext db)//db verilen isim
    {
        _db = db;
    }


    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterDto registerDto)
    {
        //sarti saglayan en az bir kayit var mi? boolean doner
        if (_db.Users.Any(u => u.UserMail == registerDto.UserMail))
            return BadRequest("There is a user with this Email");

        var user = new User
        {
            UserName = registerDto.UserName,
            UserSurname = registerDto.UserSurname,
            UserMail = registerDto.UserMail,
            UserNickname = registerDto.UserNickname,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password)
        };

        _db.Users.Add(user);
        _db.SaveChanges();//tembel ef core

        return Ok(user);
    }



    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto loginDto)
    {
        //kendimi deniyorum
        //db de tum user mailleri tarayip loginDto'daki mail ile karsilastiriyor
        //FirstOrDefault sarti saglayan ilk kaydi getir, yoksa null dondur
        var user = _db.Users.FirstOrDefault(u => u.UserMail == loginDto.UserMail);

        //eger bulamadiysa null doner o zaman boyle bir mail kayitli olmadigi anlasiliyor
        if (user == null)
            return BadRequest("Email or password is incorrect");

        //eger mail kayitli ise ama parola yanlis ise: parola karsilastirmasini biraz daha arastirmam lazim 
        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            return BadRequest("Email or password is incorrect");

        return Ok("Successful");
    }



    [HttpGet]
    public IActionResult GetAll()
    {
        var users = _db.Users.ToList();
        return Ok(users);//Ok-> 200 response veriyor
        //alternatif olarak
        //return Ok(_db.Users.ToList());
    }


    [HttpGet("{id}")]
    public IActionResult GetById(int id)//id'ye ihtiyaci oldugu icin id verdik 
    {
        var user = _db.Users.Find(id);

        return user != null ? Ok(user) : NotFound("User not found");
    }


    [HttpPost]
    public IActionResult Create(AddUserDto addUserDto)
    {
        var userEntity = new User
        {
            UserName = addUserDto.UserName,
            UserSurname = addUserDto.UserSurname,
            UserAge = addUserDto.UserAge,
            UserMail = addUserDto.UserMail,
            UserNickname = addUserDto.UserNickname,

            PasswordHash = BCrypt.Net.BCrypt.HashPassword(addUserDto.Password)
        };

        _db.Users.Add(userEntity);
        _db.SaveChanges();//tembel ef core

        return Ok(userEntity);
    }




    [HttpPut("{id}")]
    public IActionResult Update(int id, UpdateUserDto updateUserDto)
    {
        var user = _db.Users.Find(id);

        if (user == null)
            return NotFound("User Not Found!");

        user.UserName = updateUserDto.UserName;
        user.UserSurname = updateUserDto.UserSurname;
        user.UserNickname = updateUserDto.UserNickname;
        user.UserMail = updateUserDto.UserMail;
        user.UserAge = updateUserDto.UserAge;

        if (!string.IsNullOrEmpty(updateUserDto.Password))
        {
            user.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(updateUserDto.Password);
        }

        _db.SaveChanges();//tembel ef core

        return Ok(user);
    }

    //[HttpPatch("{id}")]//calismiyor
    //public IActionResult Patch(int id, [FromBody])//[FromBody]'den sonra buraya bir seyler daha gelcek galiba
    //{
    //    var user = _db.Users.Find(id);

    //    if (user == null) { return NotFound("User Not Found!"); }
    //    //Json Bodysine ne yazilmis ise onu degistiricek
    //}


    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = _db.Users.Find(id);

        if (user == null){ return NotFound("User not found"); }
        _db.Users.Remove(user);
        _db.SaveChanges();//tembel ef core

        return Ok("User deleted");
    }
}