using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProdM.Api.Controllers.Base;
using ProdM.Database.Repository;
using ProdM.Domain.Entity.Device;

namespace ProdM.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/Protocol")]
public class ProtocolController : BaseController<Protocol>
{
    public ProtocolController(IHttpContextAccessor httpContextAccessor) : base(new ProtocolRepository(),
        httpContextAccessor.HttpContext)
    {
    }
}