using DemoWebApi_repetition.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebApi_repetition.Controllers
{

    //En routing regel kan sättas upp här. Då gäller den för alla endpoints i controllern
    //[Route("api/[controller]")] innebär att controllerns namn måste vara med i url:en
    //[Route("api/[action]")] innebär att endpointens name måste vara med i url:en
    [Route("api/[action]")]
    
    [ApiController]
    public class UserController : ControllerBase   //Detta är en basklass som gör att controllern kan ta emot anrop via http och skicka svar
    {
        private readonly IUserService _userService;

        //Service objektet allokeras i service containern (i program.cs) och injectas hit
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        //Går även att sätta upp routingregler för varje endpoint. Dessa kommer att overrida de generella reglerna för hela controllern
        //[Route("/getusers")]


        //En metod i en controller kallas för endpoint .Viktigt att den är tunn dvs inte innehåller för mycket kod.
        public IActionResult GetUsers()
        {
            
            
            
            
            return Ok(_userService.GetUsers());
        }



    }
}
