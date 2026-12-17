using GymManagementSystem.Entities;

namespace GymManagementSystem.IRepositories
{
    public interface IPlanRepository
    {
        Task <IEnumerable<Plan>> GetAllPlanAsync(CancellationToken ct=default);

        Task<Plan?> GetPlanbyIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdatedAsync(Plan plan, CancellationToken ct = default);
    }
}
