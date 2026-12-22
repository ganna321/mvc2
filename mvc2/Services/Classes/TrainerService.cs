using AutoMapper;
using mvc2.Entities;
using mvc2.Repositories.Interface;
using mvc2.Services.Interfaces;
using mvc2.ViewModels.Trainer;

namespace mvc2.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepo;
        private readonly IMapper mapper;

        public TrainerService(ITrainerRepository trainerRepo, IMapper mapper)
        {
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(t => t.Id == id, ct);
            return trainer is null ? null : mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if (await trainerRepo.AnyAsync(t => t.Email == createTrainer.Email, ct)) return false;
            if (await trainerRepo.AnyAsync(t => t.Phone == createTrainer.Phone, ct)) return false;

            var trainer = mapper.Map<Trainer>(createTrainer);
            return await trainerRepo.AddAsync(trainer, ct) > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(t => t.Id == id, ct);
            return trainer is null ? null : mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel updateTrainer, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(t => t.Id == id, ct);
            if (trainer is null) return false;
            if (await trainerRepo.AnyAsync(t => t.Email == updateTrainer.Email && t.Id != id, ct)) return false;
            if (await trainerRepo.AnyAsync(t => t.Phone == updateTrainer.Phone && t.Id != id, ct)) return false;

            mapper.Map(updateTrainer, trainer);
            return await trainerRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(t => t.Id == id, ct);
            if (trainer is null) return false;
            // The FK cascades, so this check is what protects the session history.
            if (await trainerRepo.HasSessionsAsync(id, ct)) return false;

            return await trainerRepo.DeleteAsync(trainer, ct) > 0;
        }
    }
}
