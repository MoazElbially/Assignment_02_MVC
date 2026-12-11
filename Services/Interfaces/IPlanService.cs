using GymManagment.ViewModels.Plans;

namespace GymManagment.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default);
        Task<bool> ToggleAtivationAsync(int id, CancellationToken ct = default);


    }
}
