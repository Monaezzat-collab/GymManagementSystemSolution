using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.IRepositories;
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

       

        public async Task<Plan> GetPlanbyIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Plans.FindAsync([id], ct); //Get it from memory if found not need to get from DB
        }

        public async Task<int> UpdatedAsync(Plan plan, CancellationToken ct = default) //Returns Affected Rows
        {
            ////Connected Senario get plan from DB >> Generate all Column/Object Properties
            //_context.Plans.Update(plan); 
            try
            {
              return  await _context.SaveChangesAsync(ct);

            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
