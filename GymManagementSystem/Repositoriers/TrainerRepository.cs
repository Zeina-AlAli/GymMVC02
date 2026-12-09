using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositoriers.Repositries.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositoriers
{
    public class TrainerRepository : ITrainerRepository
    {
        public GymContext _dbContext { get; }
        public TrainerRepository(GymContext dbContext)
        {
            _dbContext = dbContext;
        }

      

        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default)
        => await _dbContext.Trainers.AsNoTracking().ToListAsync(ct);

        public async Task<Trainer?> GetTrainerByIdWithCurrentSessionsAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            var result = await _dbContext.Trainers.AddAsync(trainer);
            return await SaveAllAsync(ct);

        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AnyAsync(predicate, ct);
        }



        #region Helper Methods
        private async Task<int> SaveAllAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
                

            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine($"Concurrency error occurred , Please Try again: {ex.Message}");
                return 0;
            }

        }

       
        #endregion
    }
}
