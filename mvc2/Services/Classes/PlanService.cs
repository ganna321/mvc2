using mvc2.Entities;
using mvc2.Repositories.Interface;
using mvc2.Services.Interfaces;
using mvc2.ViewModels.Plan;

namespace mvc2.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepositories planRepo;
        private readonly IMemberShipRepository memberShipRepo;

        public PlanService(IPlanRepositories planRepo, IMemberShipRepository memberShipRepo) {
            this.planRepo = planRepo;
            this.memberShipRepo = memberShipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetALLPlansAsync(CancellationToken ct = default)
        {
            var Plans = await planRepo.GetAllAsync();
            var planVM = Plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDate = P.DurationDate,
                Price = P.Price,
                IsActive = P.IsActive
            });
            return planVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var Plan = await planRepo.GetByIdAsync(id, ct);
            if (Plan is null || !Plan.IsActive) return null;
           

            var HasMemberShips = await memberShipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShips) return null;
            EditPlanViewModel PlanVm = new EditPlanViewModel()
            {
                Name = Plan.Name,
                Price = Plan.Price,
                Description = Plan.Description,
                DurationDate = Plan.DurationDate
            };
            return PlanVm;
        }

      

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDB = await planRepo.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive) return false;
         

            var HasMemberShips = await memberShipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShips) return false;
            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDate = plan.DurationDate;
            planDB.UpdatedAt = DateTime.Now;
            var result = await planRepo.UpdateAsync(ct);
            if (result > 0)  return true;
            return false;
        }
        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct); 
            if(plan is null) return false;
            var HasMemberShips=await memberShipRepo.AnyAsync(M=>M.PlanId==id&&M.EndDate > DateTime.Now);
            if(HasMemberShips) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt= DateTime.Now;
            return await planRepo.UpdateAsync(ct) > 0;
        }
    }
}
