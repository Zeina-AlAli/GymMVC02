using GymManagementSystem.Repositoriers;
using GymManagementSystem.Repositoriers.Repositries.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {

            var plans = await _planRepository.GetPlansAsync(ct);
            var planViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            return planViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
                return null;
            


            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasActiveMemberships)
                return null;
            var planToUpdate = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };
            return planToUpdate;
        }

       

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
                return false;
           



            if (await HasCurrentActiveMembershipsAsync(id, ct))
                return false;
               

            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) > 0;
            return result;
        }

        public async Task<bool> ToggleActivationStatusAsync(int id, CancellationToken ct = default)
        {
          var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || (plan.IsActive && await HasCurrentActiveMembershipsAsync(id, ct)))
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;
           
        }

        #region Helper Methods
        private async Task<bool> HasCurrentActiveMembershipsAsync(int planId, CancellationToken ct)
        {
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
            return hasActiveMemberships;
        }
        #endregion
    }
}
