using Microsoft.AspNetCore.Mvc;

namespace FlightBooking.Areas.Admin.Controllers
{
    public class FlightsController : Controller
    {
        [Area("Admin")]
        public IActionResult FlightList()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateFlight()
        {
            return View();
        }
    }
}
