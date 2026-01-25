namespace ExaminationSystem.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Course mappings
        CreateMap<Course, CourseViewModel>()
            .ForMember(dest => dest.TopicsCount, opt => opt.MapFrom(src => src.Topics.Count))
            .ForMember(dest => dest.ExamsCount, opt => opt.MapFrom(src => src.Exams.Count))
            .ForMember(dest => dest.InstructorsCount, opt => opt.MapFrom(src => src.Instructors.Count))
            .ForMember(dest => dest.CanDelete, opt => opt.MapFrom(src => 
                src.Topics.Count == 0 && src.Exams.Count == 0 && src.QuestionPools.Count == 0));

        CreateMap<CourseFormViewModel, Course>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Exams, opt => opt.Ignore())
            .ForMember(dest => dest.QuestionPools, opt => opt.Ignore())
            .ForMember(dest => dest.StudentCourses, opt => opt.Ignore())
            .ForMember(dest => dest.Topics, opt => opt.Ignore())
            .ForMember(dest => dest.Instructors, opt => opt.Ignore());

        CreateMap<Course, CourseFormViewModel>();

        CreateMap<Topic, TopicViewModel>()
            .ForMember(dest => dest.CourseName,
                opt => opt.MapFrom(src => src.Course != null ? src.Course.Name : null));

        CreateMap<TopicFormViewModel, Topic>()
            .ForMember(dest => dest.Course, opt => opt.Ignore());

        CreateMap<Topic, TopicFormViewModel>()
            .ForMember(dest => dest.Courses, opt => opt.Ignore());

        CreateMap<User, UserListViewModel>()
            .ForMember(dest => dest.Role, opt => opt.Ignore());

        CreateMap<CreateUserViewModel, User>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(_ => true))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.NormalizedUserName, opt => opt.Ignore())
            .ForMember(dest => dest.NormalizedEmail, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.SecurityStamp, opt => opt.Ignore())
            .ForMember(dest => dest.ConcurrencyStamp, opt => opt.Ignore())
            .ForMember(dest => dest.PhoneNumber, opt => opt.Ignore())
            .ForMember(dest => dest.PhoneNumberConfirmed, opt => opt.Ignore())
            .ForMember(dest => dest.TwoFactorEnabled, opt => opt.Ignore())
            .ForMember(dest => dest.LockoutEnd, opt => opt.Ignore())
            .ForMember(dest => dest.LockoutEnabled, opt => opt.Ignore())
            .ForMember(dest => dest.AccessFailedCount, opt => opt.Ignore())
            .ForMember(dest => dest.Student, opt => opt.Ignore())
            .ForMember(dest => dest.Instructor, opt => opt.Ignore());

        CreateMap<EditUserViewModel, User>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.NormalizedUserName, opt => opt.Ignore())
            .ForMember(dest => dest.NormalizedEmail, opt => opt.Ignore())
            .ForMember(dest => dest.EmailConfirmed, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.SecurityStamp, opt => opt.Ignore())
            .ForMember(dest => dest.ConcurrencyStamp, opt => opt.Ignore())
            .ForMember(dest => dest.PhoneNumber, opt => opt.Ignore())
            .ForMember(dest => dest.PhoneNumberConfirmed, opt => opt.Ignore())
            .ForMember(dest => dest.TwoFactorEnabled, opt => opt.Ignore())
            .ForMember(dest => dest.LockoutEnd, opt => opt.Ignore())
            .ForMember(dest => dest.LockoutEnabled, opt => opt.Ignore())
            .ForMember(dest => dest.AccessFailedCount, opt => opt.Ignore())
            .ForMember(dest => dest.Student, opt => opt.Ignore())
            .ForMember(dest => dest.Instructor, opt => opt.Ignore());

        CreateMap<User, EditUserViewModel>()
            .ForMember(dest => dest.Role, opt => opt.Ignore())
            .ForMember(dest => dest.CurrentRole, opt => opt.Ignore())
            .ForMember(dest => dest.IntakeNumber, opt => opt.MapFrom(src => src.Student != null ? src.Student.IntakeNumber : (int?)null))
            .ForMember(dest => dest.TrackId, opt => opt.MapFrom(src => src.Student != null ? src.Student.TrackId : (int?)null))
            .ForMember(dest => dest.Salary, opt => opt.MapFrom(src => src.Instructor != null ? src.Instructor.Salary : (decimal?)null));
    }
}
