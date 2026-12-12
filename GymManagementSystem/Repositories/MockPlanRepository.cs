using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories
{
    public class MockPlanRepository : IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllPlanAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
