using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using shop_api.Utility;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace shop_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthTestController : ControllerBase
    {
        // GET: api/<AuthTestController>
        [HttpGet]
        [Authorize]
        public ActionResult<string> GetSomething()
        {
            return "您是已授權用戶";
        }

        // GET api/<AuthTestController>/5
        [HttpGet("{someValue:int}")]
        [Authorize(Roles = SD.Role_Admin)]
        public string GetSomething(int someValue)
        {
            return "您是已授權用戶，身份是Admin";
        }

        // POST api/<AuthTestController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<AuthTestController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<AuthTestController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
