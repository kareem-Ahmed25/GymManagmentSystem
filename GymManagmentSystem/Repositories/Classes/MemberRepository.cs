using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Members.AsNoTracking().ToListAsync(ct);

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMemberShipAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberShipSubscriptions
                .Where(ms => ms.EndDate > now)
                .OrderBy(ms => ms.StartDate)
                .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }
    }
}
