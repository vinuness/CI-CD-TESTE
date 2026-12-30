using Microsoft.AspNetCore.Mvc;

namespace ci_cd_teste.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TesteController : ControllerBase
    {
        [HttpGet]
        public string Mensagem()
        {
            return "Mensagem";
        }
    }
}
