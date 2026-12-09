using G_ASP_NET_83_MVC06.Services.Interfaces;
using G_ASP_NET_83_MVC06.ViewModel.Membership;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace G_ASP_NET_83_MVC06.Controllers
{
    public class MembershipsController : Controller
    {
        private readonly IMembershipService _membershipService;
        public MembershipsController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

       
        [HttpGet]

        public async Task<IActionResult> Create(int? memberId,CancellationToken ct)
        {
            ViewBag.Members =new SelectList(await _membershipService.GetMembersForDropDownAsync(ct),"Id","Name");

            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct),"Id","Name");

            return View(new CreateMembershipViewModel() { MemberId = memberId ??0,StartDate=DateTime.Now});
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel createMembership,CancellationToken ct=default)
        {
            if(ModelState.IsValid)
            {
                var result = await _membershipService.CreateMembershipAsync(createMembership, ct);
                if(result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Can't Create This Membership");
            }
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");

            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");

            return View(createMembership);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id,CancellationToken ct=default)
        {
            var result=await _membershipService.CancelMembershipAsync(id, ct);
            if (result) TempData["SuccessMessage"] = "Membership Canceled";
            else TempData["ErrorMessage"] = "Can't Cancel This Membership";

            return RedirectToAction("Index");




        }
    }
}
