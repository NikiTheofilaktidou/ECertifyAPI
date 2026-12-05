using AutoMapper;
using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using ECertifyAPI.Domain.Entities;

namespace ECertifyAPI.Application.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _repository;
        private readonly IMapper _mapper;

        public QuestionService(IQuestionRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<QuestionDTO>> GetAllQuestionsAsync()
        {
            var questions = await _repository.GetAllQuestionsAsync();
            return _mapper.Map<IEnumerable<QuestionDTO>>(questions);
        }

        public async Task<QuestionDTO?> GetQuestionByIdAsync(Guid id)
        {
            var question = await _repository.GetQuestionByIdAsync(id);
            return question == null ? null : _mapper.Map<QuestionDTO>(question);
        }

        public async Task AddQuestionAsync(CreateQuestionDTO dto)
        {
            var question = _mapper.Map<Question>(dto);
            await _repository.AddQuestionAsync(question);
        }

        public async Task UpdateQuestionAsync(Guid id, UpdateQuestionDTO dto)
        {
            var question = await _repository.GetQuestionByIdAsync(id);
            if (question == null)
                throw new KeyNotFoundException("Question not found");

            _mapper.Map(dto, question);
            await _repository.UpdateQuestionAsync(question);
        }

        public async Task DeleteQuestionAsync(Guid id)
        {
            var question = await _repository.GetQuestionByIdAsync(id);
            if (question == null)
                throw new KeyNotFoundException("Question not found");

            await _repository.DeleteQuestionAsync(question);
        }

        public async Task<QuestionDTO> AddQuestionAndChoicesAsync(QuestionDTO dto)
        {
            var question = _mapper.Map<Question>(dto);
            question.Choices = dto.Choices.Select(c => _mapper.Map<Choice>(c)).ToList();

            await _repository.AddQuestionAsync(question);
            _mapper.Map(question, dto);
            return dto;
        }

        public async Task UpdateQuestionAndChoicesAsync(Guid questionId, QuestionDTO dto)
        {
            await _repository.UpdateQuestionAndChoicesAsync(questionId, dto);
        }

    }
}
