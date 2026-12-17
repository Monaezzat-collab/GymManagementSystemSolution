using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories
{
    
    public class MembershipRepository:IMembershipRepository
    {
        private readonly GymManagementContext _dbContext;

        public MembershipRepository(GymManagementContext dbContext)
        {
            dbContext = _dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct)
        {
          return await  _dbContext.MemberShips.AnyAsync(condition, ct); //returns bool
        }
    }
}
