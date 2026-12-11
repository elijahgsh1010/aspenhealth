using Aspenhealth.Application.Contract.Samples;
using Aspenhealth.Domain.Samples;
using AutoMapper;

namespace Aspenhealth.Application.Mappers;

public class CustomMappingProfile : Profile
{
    public CustomMappingProfile()
    {
        CreateMap<CreateSampleInput, Sample>();
    }
    
}