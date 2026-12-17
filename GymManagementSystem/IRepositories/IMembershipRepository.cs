using GymManagementSystem.Entities;
using System.Linq.Expressions;
using GymManagementSystem.Repositories;
namespace GymManagementSystem.IRepositories
{
    public interface IMembershipRepository
    {
        //check it has membership or not 

        //Is there any planId that MATCH condition ?? //has membership & active
         Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct);
    }
}
