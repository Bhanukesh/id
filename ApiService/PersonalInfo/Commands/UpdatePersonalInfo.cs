namespace ApiService.PersonalInfo.Commands;

using MediatR;
using Data;

public record UpdatePersonalInfoCommandDto(string? Name, string? Street, string? City, string? State, string? Country, string? ZipCode, string? PhoneNumber);
public record UpdatePersonalInfoCommand(int Id, UpdatePersonalInfoCommandDto Dto) : IRequest<Unit>;

public class UpdatePersonalInfoCommandHandler(PersonalInfoDbContext context) : IRequestHandler<UpdatePersonalInfoCommand, Unit>
{
    public async Task<Unit> Handle(UpdatePersonalInfoCommand request, CancellationToken cancellationToken)
    {
        var personalInfo = await context.PersonalInfos.FindAsync([request.Id], cancellationToken: cancellationToken);

        if (personalInfo == null)
        {
            // Handle not found
            return Unit.Value;
        }

        personalInfo.Name = request.Dto.Name;
        personalInfo.Street = request.Dto.Street;
        personalInfo.City = request.Dto.City;
        personalInfo.State = request.Dto.State;
        personalInfo.Country = request.Dto.Country;
        personalInfo.ZipCode = request.Dto.ZipCode;
        personalInfo.PhoneNumber = request.Dto.PhoneNumber;

        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

