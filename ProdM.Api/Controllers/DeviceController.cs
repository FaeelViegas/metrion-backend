using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProdM.Api.Controllers.Base;
using ProdM.Database.Repository;
using ProdM.Domain.Entity.Device;

namespace ProdM.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/Device")]
public class DeviceController : BaseController<Device>
{
    public DeviceController(IHttpContextAccessor httpContextAccessor) : base(new DeviceRepository(),
        httpContextAccessor.HttpContext)
    {
    }
}