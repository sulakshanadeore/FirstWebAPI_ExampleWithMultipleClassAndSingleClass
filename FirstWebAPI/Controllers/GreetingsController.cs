using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GreetingsController : ControllerBase
    {

        private readonly IGreetingService _obj;
      
        //step 4--dependency injection through constructor
        public GreetingsController(IGreetingService service)
        {
           _obj=service;     
        }

        //ContentResult=string
        //ViewREsult=view
        

        //step 5
        [HttpGet]
        public string Get(string name)
        {
            // string s= _obj.Greet(name);
            //return s;

            return _obj.Greet(name);

        }
        
    }
}
