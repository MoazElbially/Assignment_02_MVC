using GymManagment.Contexts;
using GymManagment.Entities;
using GymManagment.Repositories.Classes;
using GymManagment.Repositories.Interfaces;
using GymManagment.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagment.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanRepositry _planRepo;
        private readonly IMembershipRepository _membershipRepo;

        public PlanController(IPlanRepositry planrepo,
                              IMembershipRepository membershipRepo)
        {
            _planRepo = planrepo;
            _membershipRepo = membershipRepo;
        }
        public IActionResult IndexTest()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllAsync(ct);
           var plansViewModels = plans.Select(p => new PlanViewModel()
           {
               Id = p.Id,
               Name = p.Name,
               Description = p.Description,
               DurationDays = p.DurationDays,
               Price = p.Price,
               IsActive = p.IsActive,
           });

            return View(plansViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {

            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null|| !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can't Be Edited";
                return RedirectToAction(nameof(Index));
            }
              var hasCurrentMembership = await _membershipRepo.AnyAsync(M => M.PlanId == id &&M.EndDate > DateTime.Now, ct);
            if (hasCurrentMembership)
            {
                TempData["ErrorMessage"] = "This Plan Can't Be Edited";
                return RedirectToAction(nameof(Index));

            }
            var viewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(viewModel);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updateplan , CancellationToken ct) 
        {
            if (!ModelState.IsValid)
            {
                return View(updateplan);
            }
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can't Be Edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMembership = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hasCurrentMembership)
            {
                TempData["ErrorMessage"] = "This Plan Can't Be Edited";
                return RedirectToAction(nameof(Index));

            }

            plan.Description = updateplan.Description;
            plan.DurationDays = updateplan.DurationDays;
            plan.Price = updateplan.Price;
            plan.UpdatedAt = DateTime.Now;


            var result = await _planRepo.UpdateAsync(ct);
            if(result > 0)
            {
                TempData["SuccessMessage"] = "Plan Update Successflly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Faild To Update Plan");
                return View(updateplan);
            }
            
        }
    }
}
