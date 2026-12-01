using Microsoft.AspNetCore.Mvc;
using MockMe.API.Services;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MockMe.API.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BookOwnersController : ControllerBase
    {
        private readonly IBookOwnerService _bookOwnerService;

        public BookOwnersController(IBookOwnerService bookOwnerService)
        {
            _bookOwnerService = bookOwnerService ?? throw new ArgumentNullException(nameof(bookOwnerService));
        }

        [HttpGet]
        public async Task<IActionResult> All()
        {
            var items = await _bookOwnerService.GetAllAsync();
            var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                Converters = { new JsonStringEnumConverter() }
            };
            return new JsonResult(items, jsonOptions);
        }
    }
}
