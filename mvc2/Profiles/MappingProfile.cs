using AutoMapper;
using AutoMapper.Execution;
using GymManagement.ViewModels.Members;
using Microsoft.Extensions.Options;
using mvc2.ViewModels.Member;
using mvc2.ViewModels.Trainer;

namespace mvc2.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
        }
        private void MemberMapping()
        {
            CreateMap<mvc2.Entities.Member, MemberViewModel>()
            .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));
            CreateMap<CreateMemberViewModel, mvc2.Entities.Member>()
.ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
{
    BuildingNumber = src.BuildingNumber,
    Country = src.City,
    Street = src.Street
}));
            CreateMap<mvc2.Entities.Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                            .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.Country))
                            .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street));
            CreateMap<UpdateMemberViewModel, mvc2.Entities.Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Country = S.City;
                    D.Address.Street = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });
        }
            private void TrainerMapping()
        {
            CreateMap<mvc2.Entities.Trainer, TrainerViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(S => S.DateOfBirth.ToString("d MMM yyyy")))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.Country}"))
                .ForMember(D => D.Specialties, opt => opt.MapFrom(S => S.Specailty.ToString()))
                .ForMember(D => D.HireDate, opt => opt.MapFrom(S => S.CreatedAt));

            CreateMap<CreateTrainerViewModel, mvc2.Entities.Trainer>()
                .ForMember(D => D.Specailty, opt => opt.MapFrom(S => S.Specialties))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address
                {
                    BuildingNumber = S.BuildingNumber,
                    Country = S.City,
                    Street = S.Street
                }));

            CreateMap<mvc2.Entities.Trainer, TrainerToUpdateViewModel>()
                .ForMember(D => D.Specialties, opt => opt.MapFrom(S => S.Specailty))
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.Country))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street));

            CreateMap<TrainerToUpdateViewModel, mvc2.Entities.Trainer>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .ForMember(D => D.Address, opt => opt.Ignore())
                .ForMember(D => D.Specailty, opt => opt.MapFrom(S => S.Specialties))
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Country = S.City;
                    D.Address.Street = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });
        }

    }
    }

