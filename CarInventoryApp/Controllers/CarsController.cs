using CarInventoryApp.Data.Services;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace CarInventoryApp.Controllers
{
    public class CarsController : Controller
    {
        private readonly ICarService _carService;
        public CarsController(ICarService carService)
        {
            _carService = carService;
        }
        public async Task<IActionResult> Index()
        {
            var cars = await _carService.GetCars();
            return View(cars);
        }
    }
}
