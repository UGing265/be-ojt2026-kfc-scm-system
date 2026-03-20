using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Presentation.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [AllowAnonymous]
    public class dashBoardController : ControllerBase
    {


    }
}
