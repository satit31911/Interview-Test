using Interview_Test.Models;
using Interview_Test.Repositories;
using Interview_Test.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Interview_Test.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    public UserController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet("GetUserById/{id}")]
    public ActionResult GetUserById(string id)
    {
        var user = _userRepository.GetUserById(id);

        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        return Ok(user);
    }
    
    [HttpPost("CreateUser")]
    public ActionResult CreateUser()
    {
        var usersFromData = Data.Users;

        foreach (var user in usersFromData)
        {
            _userRepository.CreateUser(user);
        }

        return Ok();
    }

    [HttpGet("GetAllUsers")]
    public IActionResult GetAllUsers()
    {
        try
        {
            var users = _userRepository.GetAll();
            return Ok(users);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}