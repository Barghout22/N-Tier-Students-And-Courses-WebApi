using Microsoft.AspNetCore.Mvc;
using WebApi.BLL.JwtHandler;

namespace WebApi.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtHandlerClass jwtHandler;

       
         public AuthController(JwtHandlerClass jwtHandler)
        {
            this.jwtHandler = jwtHandler;
        }

        [HttpGet("Token")]
        public IActionResult GetToken()
        {
            string token = jwtHandler.GetToken("Admin");
            return Ok(token);
        }


    }
}
