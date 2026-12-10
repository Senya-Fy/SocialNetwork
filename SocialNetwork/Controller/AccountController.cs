using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.DTOs;
using SocialNetwork.Model;
using SocialNetwork.Repository.Interface;
using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using SocialNetwork.Repository;
using SocialNetwork.Service.Interface;

namespace SocialNetwork.Controller;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAccountRepository _repository;
    private readonly IPasswordHasher _passwordHasher; 
    private readonly JwtService _jwtService;
    
    public AccountController(IAccountRepository repository, IPasswordHasher passwordHasher,
        JwtService jwtService)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    // GET: api/account
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var accounts = await _repository.GetAllAsync();
        return Ok(accounts);
    }

    // GET: api/account/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var account = await _repository.GetByIdAsync(id);

        if (account == null)
            return NotFound();

        return Ok(account);
    }

    // POST: api/account
    [HttpPost]
    public async Task<IActionResult> Create(Account account)
    {
        await _repository.AddAsync(account);
        return Ok(account);
    }

    // POST: api/account/register
    [HttpPost("/api/account/register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        //var userName = registerDto.UserName.Trim();
        var email = registerDto.Email.Trim();

        var users = await _repository.GetAllAsync();
        
        bool isEmailTaken = users.Any(a =>
            a.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        
        if (isEmailTaken)
        {
            return Conflict(new
            {
                message = "Пользователь с таким email уже зарегистрирован."
            });
        }

        var newAccount = new Account
        {
            UserName = registerDto.UserName,
            Email = email,
            Password = _passwordHasher.HashPassword(registerDto.Password),
        };
       
        await _repository.AddAsync(newAccount);
        
        var token = _jwtService.GenerateJwtToken(newAccount);
        
        return Ok(new
        {
            message = "Account created successfully",
            token = token,
            userId = newAccount.Id,
            userName = newAccount.UserName
        });
    }
    
    // PUT: api/account/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Account account)
    {
        if (id != account.Id)
            return BadRequest();

        await _repository.UpdateAsync(account);
        return NoContent();
    }

    // DELETE: api/account/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _repository.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("/api/account/login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var allAccounts = await _repository.GetAllAsync();

        var account = allAccounts.FirstOrDefault(a => a.Email!.Equals(loginDto.Email.Trim(), StringComparison.OrdinalIgnoreCase));

        if (account == null)
        {
            return BadRequest(new
            {
                message = "User not find."
            });
        }
        
        if (!_passwordHasher.VerifyHashedPassword(loginDto.Password, account.Password!))
        {
            return Unauthorized(new { message = "Неверный Email или пароль." });
        }

        var token = _jwtService.GenerateJwtToken(account);
        
        return Ok(new
        {
            message = "Вход выполнен успешно",
            token = token,
            userId = account.Id,
            userName = account.UserName
        });
    }

    [HttpPost("/api/account/reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var allAccounts = await _repository.GetAllAsync();
        var account = allAccounts.FirstOrDefault(a => 
            a.Email.Equals(resetPasswordDto.Email?.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (account == null)
        {
            return BadRequest(new
                {
                    message = "User not find."
                });
        }
        
        if (resetPasswordDto.NewPassword == null)
        {
            return BadRequest(new
            {
                message = "Введите пароль."
            });
        }

        account.Password = _passwordHasher.HashPassword(resetPasswordDto.NewPassword);
        await _repository.UpdateAsync(account);
        var token = _jwtService.GenerateJwtToken(account);
        
        return Ok(new
        {
            message = "Пароль успешно изменен.",
            token = token,
            userId = account.Id,
        });
    }

    [Authorize]
    [HttpGet("/api/account/profile")]
    public async Task<IActionResult> GetProfile()
    {
        var profileId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (profileId == null)
        {
            return Unauthorized();
        }
        
        var accounts = await _repository.GetAllAsync();
        var account = accounts.FirstOrDefault(a => a.Id.ToString() == profileId);
        if (account == null)
        {
            return NotFound(new
            {
                message = "Account not found."
            });
        }
        
        // var friends = await _repository.GetFriendsAsync(account.Id);

        return Ok(new
        {
            userId = account.Id,
            userName = account.UserName,
            email = account.Email,

           /* friends = friends.Select(f => new
            {
                userId = f.Id,
                userName = f.UserName,
                email = f.Email
            })
            */
        });
    }
    
}