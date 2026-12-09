using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositoriers;
using GymManagementSystem.Repositoriers.Repositries.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.TrainerViewModels;


namespace GymManagementSystem.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper  )
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

       

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainersDetailsWithSessionAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerByIdWithCurrentSessionsAsync(id, ct);
            if (trainer == null)
                return null;

            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }
        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (model == null)
                return false;

            if (await _trainerRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;
            if (await _trainerRepository.AnyAsync(m => m.Phone.ToString() == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);
           return await _trainerRepository.AddAsync(trainer, ct)>0;

        }
    }
}
