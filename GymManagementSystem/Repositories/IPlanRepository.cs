using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories
{
    public interface IPlanRepository
    {
        Task <IEnumerable<Plan>> GetAllPlanAsync(CancellationToken ct=default);
    }
}
