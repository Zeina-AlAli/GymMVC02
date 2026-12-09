using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.TrainerViewModels;
using Microsoft.Identity.Client;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            
            CreateMap<Member, MemberViewModel>();
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.Building}--{src.Address.Street}--{src.Address.City}"))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.MemberPlans.Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MemberShipStartDate, opt => opt.MapFrom(src => src.MemberPlans.Any() ? src.MemberPlans.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MemberShipEndDate, opt => opt.MapFrom(src => src.MemberPlans.Any() ? src.MemberPlans.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MemberShipStatus, opt => opt.MapFrom(src => src.MemberPlans.Any() ? src.MemberPlans.First().Status : null));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    Building = src.Building.ToString(),
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest=> dest.Building , opt => opt.MapFrom(src=> src.Address.Building))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
               .AfterMap((src, dest) =>
               {
                   dest.Address.Building = src.Building.ToString();
                   dest.Address.Street = src.Street;
                   dest.Address.City = src.City;
               });

            CreateMap<Trainer, TrainerViewModel>()
                 .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.Building}--{src.Address.Street}--{src.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => $"{src.Address.Building}--{src.Address.Street}--{src.Address.City}"));

            CreateMap<CreateMemberViewModel, Trainer>()
                  .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                  {
                      Building = src.Building.ToString(),
                      Street = src.Street,
                      City = src.City
                  })); ;
        }

    }
}
