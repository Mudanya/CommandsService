namespace CommandsService.Profiles;
using AutoMapper;
using CommandsService.Models;
using CommandsService.Dtos;
using PlatformService;

public class CommandsProfile : Profile
{
    public CommandsProfile()
    {
        // Source -> Target
        CreateMap<Platform, PlatformReadDto>();
        CreateMap<Command, CommandReadDto>();
        CreateMap<CommandCreateDto, Command>();
        CreateMap<PlatformPublishDto, Platform>()
            .ForMember(dest => dest.ExternalId, opt => opt.MapFrom(src=>src.Id));
        CreateMap<GrpcPlatformModel,Platform>()
        .ForMember(dest=> dest.ExternalId, opt => opt.MapFrom(src=>src.PlatformId))
        .ForMember(dest => dest.Commands, opt => opt.Ignore());
    }
}