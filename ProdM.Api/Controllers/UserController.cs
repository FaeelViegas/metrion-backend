using Microsoft.AspNetCore.Mvc;
using ProdM.Api.Auth;
using ProdM.Database.Repository;
using ProdM.Domain.Entity.Auth;
using ProdM.Domain.Entity.User;

namespace ProdM.Api.Controllers;

[ApiController]
[Route("api/user")]
public class UserController : ControllerBase
{
    private readonly UserRepository _repository;
    private readonly AccountRepository _accountRepository;

    public UserController(UserRepository repository, AccountRepository accountRepository)
    {
        _repository = repository;
        _accountRepository = accountRepository;
    }

    [HttpPost]
    [Route("register")]
    public async Task<ActionResult<AuthResponse>> Register(Users users)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState.Values.SelectMany(e => e.Errors));

            if (await _repository.MailAlreadyExists(users.Mail))
                return BadRequest("E-mail já cadastrado!");

            if (users.AccountId <= 0)
            {
                Account account = new()
                {
                    Name = users.Name
                };
                account = await _accountRepository.Post(0, 1, account);
                if (account.AccountId > 0)
                {
                    users.AccountId = account.AccountId;
                    await _accountRepository.Put(0, 1, account);
                }
            }

            users.Master = 0;
            users.Active = 1;
            users = await _repository.Post(users.AccountId, 1, users);

            users.Pwd = null;

            return Ok(users);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    
    [HttpPost]
    [Route("authenticate")]
    public async Task<ActionResult<AuthResponse>> Authenticate(Users user)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState.Values.SelectMany(e => e.Errors));

            user = await _repository.GetUser(user);

            if (user != null)
            {
                AuthResponse authResponse = new AuthResponse();
                authResponse.Authenticated = 1;
                authResponse.Token = AuthToken.GetToken(user);
                authResponse.UserId = user.UserId;
                authResponse.Name = user.Name;

                return Ok(authResponse);
            }

            return BadRequest("Usuário ou senha inválidos.");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}