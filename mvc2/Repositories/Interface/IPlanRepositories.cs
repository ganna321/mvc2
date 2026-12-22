using mvc2.Entities;

namespace mvc2.Repositories.Interface
{
    public  interface IPlanRepositories
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id,CancellationToken ct =default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
