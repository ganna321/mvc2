using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mvc2.Context;
using mvc2.Entities;
using mvc2.Repositories.Classes;
using mvc2.Repositories.Interface;
using mvc2.Services.Interfaces;
using mvc2.ViewModels.Plan;

namespace mvc2.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }
        #region Get All Plans

        
        public async Task<IActionResult> Index(CancellationToken ct) {

       var planVM=await planService.GetALLPlansAsync();

            return View(planVM);
        }
        #endregion
        #region Edit Plans
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct=default){
       
       var planVM=await planService.GetPlanToUpdateAsync(id,ct);
            if(planVM == null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Updated";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel  plan, CancellationToken ct)
        {
            if(ModelState.IsValid)return View(plan);
           
            var result=await planService.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Plan , Try Again Later");
                return View(plan);
            }
        
         
        }

        #endregion
        #region Active & Deactive Plan
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default) { 
        var result=await planService.ToggleActivationAsync(id,ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Change Plan Status";
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
