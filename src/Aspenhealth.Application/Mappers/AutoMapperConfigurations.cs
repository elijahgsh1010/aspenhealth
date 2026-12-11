using AutoMapper;

namespace Aspenhealth.Application.Mappers;

public static class MappingProfile
{
    public static MapperConfiguration InitializeAutoMapper()
    {
        MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile(new CustomMappingProfile());
        });

        return config;
    }
}