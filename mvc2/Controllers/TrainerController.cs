using Microsoft.AspNetCore.Mvc;
using mvc2.Services.Interfaces;
using mvc2.ViewModels.Trainer;

namespace mvc2.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }

        #region Get All Trainers
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await trainerService.GetAllTrainersAsync(ct);
            return View(result);
        }
        #endregion

        #region Get Trainer Details
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        #endregion

        #region Create Trainer
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel newTrainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(newTrainer);

            var result = await trainerService.AddAsync(newTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create trainer. Check that the email and phone are not already used.");
                return View(newTrainer);
            }
            TempData["SuccessMessage"] = "Trainer created successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Update Trainer
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel updateTrainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateTrainer);

            var result = await trainerService.UpdateTrainerAsync(id, updateTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update trainer. Check that the email and phone are not already used.");
                return View(updateTrainer);
            }
            TempData["SuccessMessage"] = "Trainer updated successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Trainer
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            if (await trainerService.DeleteTrainerAsync(id, ct))
                TempData["SuccessMessage"] = "Trainer deleted successfully";
            else
                TempData["ErrorMessage"] = "Cannot delete this trainer";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
