using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using ProdM.Domain.Interface;

namespace ProdM.Api.Controllers.Base;

public class BaseController<T> : ControllerBase where T : class
{
    private readonly IBaseRepository<T> _repositorio;
    private readonly int _accountId;
    private readonly int _userId;

    public BaseController(IBaseRepository<T> repository, HttpContext httpContext)
    {
        _repositorio = repository;

        var tokenString = httpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenValid = tokenHandler.CanReadToken(tokenString);
        if (tokenValid)
        {
            var tokenDecode = tokenHandler.ReadJwtToken(tokenString);
            foreach (var claim in tokenDecode.Claims)
            {
                if (claim.Type == "AccountId")
                    _accountId = Convert.ToInt32(claim.Value);
                if (claim.Type == "UserId")
                    _userId = Convert.ToInt32(claim.Value);
            }
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<T>>> Get()
    {
        try
        {
            return await _repositorio.Get(_accountId);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet]
    [Route("GetById")]
    public async Task<ActionResult<T>> GetById(int id)
    {
        try
        {
            return await _repositorio.GetById(_accountId, id);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet]
    [Route("GetRecords")]
    public async Task<ActionResult<List<T>>> GetRecords(string fieldSearch, string text)
    {
        try
        {
            return await _repositorio.GetRecords(_accountId, fieldSearch, text);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }


    [HttpPost]
    public async Task<ActionResult<T>> Post(T obj)
    {
        try
        {
            return await _repositorio.Post(_accountId, _userId, obj);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPut]
    public async Task<ActionResult<T>> Put(T obj)
    {
        try
        {
            return await _repositorio.Put(_accountId, _userId, obj);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<int>> Delete(int id)
    {
        try
        {
            int r = await _repositorio.Delete(_accountId, id);
            if (r == 0)
                return BadRequest("Não encontrado!");

            return r;
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}