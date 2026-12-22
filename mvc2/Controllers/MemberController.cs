using GymManagement.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using mvc2.Services.Interfaces;
using mvc2.ViewModels.Member;

namespace mvc2.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService) {
            this.memberService = memberService;
        }
        #region Get All Members
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMemberAsync(ct);
            return View(result);
        }
        #endregion
        #region Get Member Details
        public async Task<IActionResult> Details(int id, CancellationToken ct = default) {
            var result = await memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        #endregion
        #region Create Member
        [HttpGet]
        public IActionResult Create() {
            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember,CancellationToken ct=default) { 
            if(!ModelState.IsValid) return View(newMember);
            var result=await memberService.AddAsync(newMember,ct);
            if (!result) {
                ModelState.AddModelError(string.Empty, "Failed to create member!");
                return View(newMember);
            }
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));

        }
        #endregion
        #region Update Member
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default) { 
        var member =await memberService.GetMemberToUpdatedAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);        }

        [HttpPost]
        public async Task<IActionResult> Edit( int id,UpdateMemberViewModel updateMember,CancellationToken ct=default)
        {
   if(!ModelState.IsValid)return View(updateMember);
   var result=await memberService.UpdateMemberAsync(id,updateMember,ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Member");
                return View(updateMember) ;
            }
            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region Delete Member
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct =default) {
             var memberVM=await memberService.GetMemberDetailsAsync(id, ct);
            if (memberVM is null) {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof (Index));
            }
            return View(memberVM);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id,CancellationToken ct=default)
        {
            var result=await memberService.DeleteMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Delete This member";
            }
            return RedirectToAction(nameof(Index)); 
        }

        #endregion
    }
}
