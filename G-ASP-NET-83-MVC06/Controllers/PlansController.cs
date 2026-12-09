using G_ASP_NET_83_MVC06.Services.Interfaces;
using G_ASP_NET_83_MVC06.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace G_ASP_NET_83_MVC06.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;
        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var planViewModels = await _planService.GetAllPlansAsync(ct);

            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {

            var planViewModel = await _planService.GetPlanToUpdateAsync(id, ct);

            if (planViewModel is null)
            {
                TempData["ErrorMessage"] = "This Plan Can't Be Updated";
                return RedirectToAction("Index");
            }
            return View(planViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updatedPlan);

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Failed To Updated!");
                return View(updatedPlan);
            }


        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await _planService.ToggleActivitionAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Change Plan Status!");

            }
            return RedirectToAction("Index");

        }
    }
}
