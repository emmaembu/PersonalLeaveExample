using AutoMapper;
using Microsoft.Data.SqlClient;

namespace PersonalLeave.Models.Map
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<User,  PersonalLeave.DataAccess.Models.User >().ReverseMap();
            CreateMap<Employee, PersonalLeave.DataAccess.Models.Employee>().ReverseMap()
                .ForMember(dest => dest.AnnualLeaveDays, opt => opt.MapFrom(src => 20 +((int)((DateTime.Now - src.HireTime).TotalDays/365)/5)))
                .ForMember(dest => dest.WorkYears, opt => opt.MapFrom(src=> (int)((DateTime.Now - src.HireTime).TotalDays/365)));
        }
    }
}
