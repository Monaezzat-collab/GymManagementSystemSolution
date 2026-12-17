using GymManagementSystem.Entities;
using GymManagementSystem.IRepositories;

namespace GymManagementSystem.Repositories
{
    public class MockPlanRepository : IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllPlanAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Plan?> GetPlanbyIdAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
