using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Permissions = AndrewEhloOrg.TestG.Core.ModuleConstants.Security.Permissions;

namespace AndrewEhloOrg.TestG.Web.Controllers.Api;

[Authorize]
[Route("api/test-g")]
public class TestGController : Controller
{
    // GET: api/test-g
    /// <summary>
    /// Get message
    /// </summary>
    /// <remarks>Return "Hello world!" message</remarks>
    [HttpGet]
    [Route("")]
    [Authorize(Permissions.Read)]
    public ActionResult<string> Get()
    {
        return Ok(new { result = "Hello world!" });
    }
}
