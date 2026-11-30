using GymManagment.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagment.Controllers
{
    public class PlanController : Controller
    {

        private readonly GymDbContext dbContext = new GymDbContext();

        public IActionResult IndexTest()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            
            return View(plans);
        }

    }
}
