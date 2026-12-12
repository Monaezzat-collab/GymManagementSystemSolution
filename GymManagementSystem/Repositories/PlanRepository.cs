using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymManagementContext _context;
        public PlanRepository(GymManagementContext Context)
        {
            _context= Context;
        }
        public async Task<IEnumerable<Plan>> GetAllPlanAsync(CancellationToken ct=default)
         =>await _context.Plans.AsNoTracking().ToListAsync();
    }
}
