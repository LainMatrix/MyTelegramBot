using Microsoft.AspNetCore.Mvc;
using MyTelegramBot.Services;
using System.Threading.Tasks;
using Telegram.Bot.Types;


namespace MyTelegramBot.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WebhookController : ControllerBase
    {
        private readonly UpdateHandler _updateHandler;

        public WebhookController(UpdateHandler updateHandler)
        {
            _updateHandler = updateHandler;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Update update)
        {
            if (update == null)
            {
                return BadRequest("Invalid update received.");
            }

            await _updateHandler.HandleUpdateAsync(update);
            return Ok();
        }
    }
}