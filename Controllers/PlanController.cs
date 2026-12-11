using GymManagment.Contexts;
using GymManagment.Entities;
using GymManagment.Repositories.Classes;
using GymManagment.Repositories.Interfaces;
using GymManagment.Services.Interfaces;
using GymManagment.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagment.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public IActionResult IndexTest()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);

            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var result = await _planService.GetPlanToUpdateAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMassage"]= "This Plan Can't Be Edited";
                return RedirectToAction(nameof(Index));
            }
            return View(result);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updateplan , CancellationToken ct) 
        {
            if (!ModelState.IsValid)
            {
                return View(updateplan);
            }
            
            var result = await _planService.UpdatePlanAsync(id, updateplan, ct);
            if (!result)
            {
                ModelState.AddModelError("","Failed to Update Plan");
                return View(updateplan);
            }
            TempData["SuccessMessage"] = "Plan Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]

        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleAtivationAsync(id, ct);
            if(result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed to Change Plan ";
            return RedirectToAction(nameof(Index));
        }
    }
}
