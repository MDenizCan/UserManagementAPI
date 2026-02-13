using Microsoft.AspNetCore.Mvc;
using datasoftsunum.Data;
using datasoftsunum.Models;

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
        //Any = bu kullanici var mi yok mu diye bakiyoruz o yuzden any kullandik
        if (_db.Users.Any(u => u.UserMail == registerDto.UserMail))
        {
            return BadRequest("There is a user with this Email");
        }

        var user = new User
        {
            UserName = registerDto.UserName,
            UserSurname = registerDto.UserSurname,
            UserMail = registerDto.UserMail,
            UserNickname = registerDto.UserNickname,
            UserPassword = registerDto.UserPassword,
        };
        _db.Users.Add(user);
        _db.SaveChanges();//tembel ef core
        return Ok(user);

    }


    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto loginDto)
    {
        //FirstOrDefault = bu maile sahip ilk kullaniciyi getir zaten ayni mailde baska kullanici olamaz
        var user = _db.Users.FirstOrDefault(u => u.UserMail == loginDto.UserMail);
        if (user == null)
            return BadRequest("Email or password incorrect");

        if (user.UserPassword!= loginDto.UserPassword)
            return BadRequest("Email or password incorrect");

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
    {//dtolar modulerlik sagliyormus her seyi degistirmek istemiyorsak sadece degistirecegimiz kisimlari aliyoruz
        var userEntity = new User()
        {
            UserName = addUserDto.UserName,
            UserSurname = addUserDto.UserSurname,
            UserAge = addUserDto.UserAge,
            UserMail = addUserDto.UserMail,
            UserNickname = addUserDto.UserNickname,
            UserPassword = addUserDto.UserPassword
        };
        _db.Users.Add(userEntity);
        _db.SaveChanges();//ef core tembelmis kendi kaydedemiyor

        return Ok(userEntity);//201 kullaniliyormus
    }


    [HttpPut("{id}")]
    public IActionResult Update(int id, UpdateUserDto updateUserDto)
    {
        var user = _db.Users.Find(id);

        if (user == null) { return NotFound(); }

        user.UserName = updateUserDto.UserName;
        user.UserSurname = updateUserDto.UserSurname;
        user.UserNickname = updateUserDto.UserNickname;
        user.UserPassword = updateUserDto.UserPassword;
        user.UserMail = updateUserDto.UserMail;
        user.UserAge = updateUserDto.UserAge;

        _db.SaveChanges();//TEMBEL EF CORE
        return Ok();

    }
    /*[HttpPatch("{id}")]//calismiyor
    public IActionResult Patch(int id, [FromBody])//[FromBody]'den sonra buraya bir seyler daha gelcek galiba
    {
        var exists = _db.Users.Find(id);

        if (exists == null) { return NotFound("User not found"); }
        //Json Bodysine ne yazilmis ise onu degistiricek
    }*/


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