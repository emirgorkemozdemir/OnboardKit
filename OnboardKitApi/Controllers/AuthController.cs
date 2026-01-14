using Microsoft.AspNetCore.Mvc;
using OnboardKitApi.SqlDb;

namespace OnboardKitApi.Controllers
{
    [ApiController]
    public class AuthController : ControllerBase
    {
        private Db islemler=new Db();

        [HttpPost("Register")]
        public async Task<IActionResult> Register(string mail, string displayname, string password, string provider)
        {
            string sql_create_user = @"INSERT INTO app.[User] (Email,DisplayName,PasswordHash,AuthProvider) OUTPUT INSERTED.UserId values (@email,@displayname,@password,@provider)";

            var result = await islemler.ScalarAsync<Guid>(
                sql_create_user,
                new { email = mail },
                new { displayname = displayname },
                new { password = password },
                new { provider = provider});

            return Ok(result);

        }
    }
}
