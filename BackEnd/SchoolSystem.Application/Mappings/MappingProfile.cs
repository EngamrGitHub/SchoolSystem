using AutoMapper;
using SchoolSystem.Application.DTOs;
using SchoolSystem.Core.Entities;

namespace SchoolSystem.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Student, StudentDto>()
            .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.FullName : string.Empty));
        CreateMap<CreateStudentDto, Student>();

        CreateMap<Teacher, TeacherDto>();
        CreateMap<CreateTeacherDto, Teacher>();

        CreateMap<Class, ClassDto>();
        CreateMap<CreateClassDto, Class>();

        CreateMap<Subject, SubjectDto>();
        CreateMap<CreateSubjectDto, Subject>();

        CreateMap<Grade, GradeDto>()
            .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? src.Student.Name : string.Empty))
            .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.Subject != null ? src.Subject.SubjectName : string.Empty));
        CreateMap<CreateGradeDto, Grade>();

        CreateMap<Parent, ParentDto>();
        CreateMap<CreateParentDto, Parent>();

        CreateMap<ExamCommittee, ExamCommitteeDto>()
            .ForMember(dest => dest.SupervisorName, opt => opt.MapFrom(src => src.Supervisor != null ? src.Supervisor.FullName : string.Empty))
            .ForMember(dest => dest.Supervisor2Name, opt => opt.MapFrom(src => src.Supervisor2 != null ? src.Supervisor2.FullName : string.Empty));
        CreateMap<CreateExamCommitteeDto, ExamCommittee>();
    }
}
