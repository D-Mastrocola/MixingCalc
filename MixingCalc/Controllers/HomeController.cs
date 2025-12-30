using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MixingCalc.Data;
using MixingCalc.Models;

namespace MixingCalc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly MixingCalcDbContext _context;

        public HomeController(ILogger<HomeController> logger, MixingCalcDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Tanks()
        {
            var allExpenses = _context.Tanks.ToList();
            return View(allExpenses);
        }
        public IActionResult CreateEditTanks(int? id)
        {
            if (id != null)
            {
                //if id exists load tank by id
                var tankInDb = _context.Tanks.SingleOrDefault(tank => tank.Id == id);
                return View(tankInDb);
            }
            return View();
        }

        public IActionResult DeleteTank(int id)
        {
            var tankInDb = _context.Tanks.SingleOrDefault(tank => tank.Id == id);
            _context.Tanks.Remove(tankInDb);
            _context.SaveChanges();
            return RedirectToAction("Tanks");
        }
        public IActionResult CreateEditTanksForm(Tank model)
        {
            if(model.Id == 0)
            {
                //Create if Id doesn't exist
                //Add model from form to db
                _context.Tanks.Add(model);
            }
            else
            {
                _context.Tanks.Update(model);
            }

                //Above only stores locally must commit changes
                _context.SaveChanges();

            //Submits form then redirects to view changes
            return RedirectToAction("Tanks");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
