using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services.Contract
{
    public interface IPlanService 
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct= default);
        Task<bool> UpdatePlanAsync(int PlanId, UpdatePlanViewModel updatedPlan, CancellationToken ct = default);
        Task<bool> ToggleActivationStatusAsync(int id, CancellationToken ct = default);
    }
}
