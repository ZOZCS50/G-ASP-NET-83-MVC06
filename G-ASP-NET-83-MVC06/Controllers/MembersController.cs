using G_ASP_NET_83_MVC06.Services.Interfaces;
using G_ASP_NET_83_MVC06.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace G_ASP_NET_83_MVC06.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttatchmentService _attatchmentService;

        public MembersController(IMemberService memberService,IAttatchmentService attatchmentService)
        {
            _memberService = memberService;
            _attatchmentService = attatchmentService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _memberService.GetAllMembersAsync(ct);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            else
            {

                return View(result);
            }

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createMember);

            var result = await _memberService.CreateMemberAsync(createMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Email Or Phone Already Exists");

                return View(createMember);
            }
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct=default)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel updateMember,CancellationToken ct=default)
        {
            if (!ModelState.IsValid) return View(updateMember);

            var result =await  _memberService.UpdateMemberAsync(id, updateMember, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Update");
                return View(updateMember);
            }

            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction("Details", new {id=id});



            
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberViewModel = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberViewModel is null)
            {
                TempData["ErrorMessage"] = "Membe Not Found";
                return RedirectToAction("Index");
            }
            return View(memberViewModel);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result=await _memberService.DeleteMemberAsync(id, ct);

            if(result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
                
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Delete Member";
                
            }
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Picture(int id,CancellationToken ct)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
            var file=_attatchmentService.GetFile(photo, "MembersPictures");
            if (file is null) return NotFound();
            return File(file.Value.Stream, file.Value.ContentType);
        }






        
    }
}
