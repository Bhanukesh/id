namespace ApiService.PersonalInfo.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using Data;
using DTO;

public record GetPersonalInfosQuery : IRequest<IEnumerable<PersonalInfoItem>>;

public class GetPersonalInfosQueryHandler(PersonalInfoDbContext context) : IRequestHandler<GetPersonalInfosQuery, IEnumerable<PersonalInfoItem>>
{
    public async Task<IEnumerable<PersonalInfoItem>> Handle(GetPersonalInfosQuery request, CancellationToken cancellationToken)
    {
        return await context.PersonalInfos
            .Select(x => new PersonalInfoItem { 
                Id = x.Id, 
                Name = x.Name, 
                Street = x.Street,
                City = x.City,
                State = x.State,
                Country = x.Country,
                ZipCode = x.ZipCode,
                PhoneNumber = x.PhoneNumber,
                CreatedAt = x.CreatedAt 
            })
            .ToListAsync(cancellationToken);
    }
}

public record GetPersonalInfoByIdQuery(int Id) : IRequest<PersonalInfoItem?>;

public class GetPersonalInfoByIdQueryHandler(PersonalInfoDbContext context) : IRequestHandler<GetPersonalInfoByIdQuery, PersonalInfoItem?>
{
    public async Task<PersonalInfoItem?> Handle(GetPersonalInfoByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await context.PersonalInfos.FindAsync([request.Id], cancellationToken);
        
        if (entity == null)
            return null;
            
        return new PersonalInfoItem
        {
            Id = entity.Id,
            Name = entity.Name,
            Street = entity.Street,
            City = entity.City,
            State = entity.State,
            Country = entity.Country,
            ZipCode = entity.ZipCode,
            PhoneNumber = entity.PhoneNumber,
            CreatedAt = entity.CreatedAt
        };
    }
}
