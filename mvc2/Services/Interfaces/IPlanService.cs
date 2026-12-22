using mvc2.ViewModels.Plan;

namespace mvc2.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetALLPlansAsync(CancellationToken cs=default);
        Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct=default);
        Task<bool>UpdatePlanAsync( int id,EditPlanViewModel plan, CancellationToken ct=default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
