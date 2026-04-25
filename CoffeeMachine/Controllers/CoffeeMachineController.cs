using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Net.NetworkInformation;

namespace CoffeeMachine.Controllers
{
    [ApiController]
    [Route("brew-coffee")]
    public class CoffeeMachineController : ControllerBase
    {
        private readonly ICoffeeMachineService coffeeMachineService;

        public CoffeeMachineController(ICoffeeMachineService service)
        {
            coffeeMachineService = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var result = coffeeMachineService.BrewCoffee();

            if (result.Status == BrewCoffeeStatus.TeaPot)
            {
                Response.ContentLength = 0;
                return StatusCode(418);
            }

            if (result.Status == BrewCoffeeStatus.OutOfCoffee)
            {
                Response.ContentLength = 0;
                return StatusCode(503);
            }

            return Ok(new
            {
                message = "Your piping hot coffee is ready",
                prepared = result.PreparedAt!.Value.ToString("yyyy-MM-ddTHH:mm:sszzz")
            });
        }

    }
}
