using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.ViewModels;
using GymManagmentSystem.ViewModels.Members;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace GymManagmentSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender,
                options => options.MapFrom(src => src.Gender.ToString()));


            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.PlanName,
                opt => opt.MapFrom(src => src.MemberShipSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate,
                opt => opt.MapFrom(src => src.MemberShipSubscriptions.Any() ? src.MemberShipSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate,
                opt => opt.MapFrom(src => src.MemberShipSubscriptions.Any() ? src.MemberShipSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipStatus,
                opt => opt.Ignore());

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.DateOfBirth,
                opt => opt.MapFrom(src => src.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));


            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.UpdatedAt = DateTime.Now;
                });


        }

    }
}
