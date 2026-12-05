using AutoMapper;
using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using ECertifyAPI.Domain.Entities;

namespace ECertifyAPI.Application.Services
{
    public class ChoiceService : IChoiceService
    {
        private readonly IChoiceRepository _choiceRepository;
        private readonly IMapper _mapper;

        public ChoiceService(IChoiceRepository choiceRepository, IMapper mapper)
        {
            _choiceRepository = choiceRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ChoiceDTO>> GetAllChoicesAsync(Guid questionId)
        {
            var choices = await _choiceRepository.GetAllChoicesAsync(questionId);
            return _mapper.Map<IEnumerable<ChoiceDTO>>(choices);
        }

        public async Task<ChoiceDTO?> GetChoiceByIdAsync(Guid choiceId)
        {
            var choice = await _choiceRepository.GetChoiceByIdAsync(choiceId);
            return choice != null ? _mapper.Map<ChoiceDTO>(choice) : null;
        }

        public async Task AddChoiceAsync(CreateChoiceDTO dto)
        {
            var choice = _mapper.Map<Choice>(dto);
            await _choiceRepository.AddChoiceAsync(choice);
        }

        public async Task UpdateChoiceAsync(Guid choiceId, UpdateChoiceDTO dto)
        {
            var existingChoice = await _choiceRepository.GetChoiceByIdAsync(choiceId);
            if (existingChoice == null)
                throw new KeyNotFoundException($"Choice with ID {choiceId} not found.");

            _mapper.Map(dto, existingChoice);
            await _choiceRepository.UpdateChoiceAsync(existingChoice);
        }

        //public async Task UpdateUserChoiceAsync(Guid choiceId, UpdateUserChoiceDTO dto)
        //{
        //    var existingChoice = await _choiceRepository.GetChoiceByIdAsync(choiceId);
        //    if (existingChoice == null)
        //        throw new KeyNotFoundException($"Choice with ID {choiceId} not found.");

        //    _mapper.Map(dto, existingChoice);
        //    await _choiceRepository.UpdateChoiceAsync(existingChoice);
        //}

        public async Task DeleteChoiceAsync(Guid choiceId)
        {
            var choice = await _choiceRepository.GetChoiceByIdAsync(choiceId);
            if (choice == null)
                throw new KeyNotFoundException($"Choice with ID {choiceId} not found.");

            await _choiceRepository.DeleteChoiceAsync(choice);
        }
    }

}
