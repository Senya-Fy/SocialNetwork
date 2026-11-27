using Microsoft.AspNetCore.Mvc;
using SocialNetwork.DTOs;
using SocialNetwork.Model;
using SocialNetwork.Repository.Interface;
using BCrypt.Net;
using SocialNetwork.Service.Interface;

namespace SocialNetwork.Controller;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    
    private readonly IAccountRepository _repository;
    private readonly IPasswordHasher _passwordHasher; 
    public AccountController(IAccountRepository repository, IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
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
        
        // Получаем всех пользователей из базы через метод GetAllAsync()
        var allAccounts = await _repository.GetAllAsync();
    
        // Проверяем, есть ли уже в базе пользователь с таким же именем (игнорируя регистр букв)
        bool isUsernameTaken = allAccounts.Any(a => a.UserName.Equals(registerDto.UserName, StringComparison.OrdinalIgnoreCase));
        
        if (isUsernameTaken)
        {
            return BadRequest(new { message = "Пользователь с таким именем уже зарегистрирован." });
        }

        var newAccount = new Account
        {
            UserName = registerDto.UserName,
            Email = registerDto.Email.Trim(),
            Password = _passwordHasher.HashPassword(registerDto.Password),
        };
        await _repository.AddAsync(newAccount);
        
        return Ok(new { message = "Account created successfully" ,
            userId = newAccount.Id });
        
        // todo от нескольких нажатий создается несколько дублированных аккаунтов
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
    
    // todo добавить логирование процессов при запуске и выполнении команд

    [HttpPost("/api/account/login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var allAccounts = await _repository.GetAllAsync();

        var account = allAccounts.FirstOrDefault(a => a.Email.Equals(loginDto.Email.Trim(), StringComparison.OrdinalIgnoreCase));

        if (account == null || !_passwordHasher.VerifyHashedPassword(loginDto.Password, account.Password))
        {
            return Unauthorized(new { message = "Неверный Email или пароль." });
        }
        
        return Ok(new
        {
            message = "Вход выполнен успешно",
            userId = account.Id,
            userName = account.UserName
        });
    }
}