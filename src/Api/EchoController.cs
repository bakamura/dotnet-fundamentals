using Microsoft.AspNetCore.Mvc;

namespace Api;

[ApiController]
[Route("ctl/echo")]
public class EchoController : ControllerBase
{
    private readonly Guid _id = Guid.NewGuid();

    [HttpPost]
    public ActionResult<EchoRequest> Echo(EchoRequest echoRequest) => Ok(echoRequest);

    [HttpGet("constrained/{id:int}")]
    public ActionResult<int> Constrained(int id) => Ok(id);

    [HttpGet("unconstrained/{id}")]
    public ActionResult<int> Unconstrained(int id) => Ok(id);

    [HttpGet("instance")]
    public ActionResult<string> Instance() => _id.ToString();
}
