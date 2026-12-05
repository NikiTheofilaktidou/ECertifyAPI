using AutoMapper;
using ECertifyAPI.Application.DTOs;
using ECertifyAPI.Domain.Entities;

namespace ECertifyAPI.Application
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Course, CourseDTO>().ReverseMap();
            CreateMap<CreateCourseDTO, Course>();
            CreateMap<UpdateCourseDTO, Course>().ForAllMembers(options => options.Condition((src, DestinationMemberNamingConvention, srcMember) => srcMember != null));
            CreateMap<Course, UpdateCourseDTO>().ForAllMembers(options => options.Condition((src, DestinationMemberNamingConvention, srcMember) => srcMember != null));

            CreateMap<Question, QuestionDTO>();
            CreateMap<QuestionDTO, Question>().ForMember(dest => dest.Choices, opt => opt.Ignore());
            CreateMap<CreateQuestionDTO, Question>().ReverseMap();
            CreateMap<Question, UpdateQuestionDTO>().ForAllMembers(options => options.Condition((src, DestinationMemberNamingConvention, srcMember) => srcMember != null));
            // map an incoming dto to a question ignoring choices and null valued properties
            CreateMap<UpdateQuestionDTO, Question>().ForMember(dest => dest.Choices, opt => opt.Ignore()).ForAllMembers(options => options.Condition((src, DestinationMemberNamingConvention, srcMember) => srcMember != null));

            CreateMap<Choice, ChoiceDTO>().ReverseMap();
    //.ForMember(dest => dest.Question, opt => opt.Ignore())
    //.ForMember(dest => dest.QuestionId, opt => opt.Ignore()); CreateMap<CreateChoiceDTO, Choice>().ReverseMap();
            CreateMap<ChoiceDTO, UpdateChoiceDTO>().ForAllMembers(options => options.Condition((src, DestinationMemberNamingConvention, srcMember) => srcMember != null));
            CreateMap<UpdateChoiceDTO, Choice>().ForAllMembers(options => options.Condition((src, DestinationMemberNamingConvention, srcMember) => srcMember != null));
        }
        //.ForMember(dest => dest.Choices, opt => opt.Ignore())
    }
}
