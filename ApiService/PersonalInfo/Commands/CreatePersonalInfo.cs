namespace ApiService.PersonalInfo.Commands;

using MediatR;
using Data;
using Python;
using Python.Models;
using System.Text.Json;

public record CreatePersonalInfoCommand(string InputText) : IRequest<int>;

public class CreatePersonalInfoHandler(PersonalInfoDbContext context, PythonClient pythonClient) : IRequestHandler<CreatePersonalInfoCommand, int>
{
    public async Task<int> Handle(CreatePersonalInfoCommand request, CancellationToken cancellationToken)
    {
        PersonalInfo entity;
        
        try
        {
            if (!string.IsNullOrWhiteSpace(request.InputText))
            {
                var parseResult = await pythonClient.ParsePersonalInfo(request.InputText);
                var parsedInfo = JsonSerializer.Deserialize<PersonalInfoParsed>(parseResult, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                entity = new PersonalInfo
                {
                    Name = parsedInfo?.Name,
                    Street = parsedInfo?.Street,
                    City = parsedInfo?.City,
                    State = parsedInfo?.State,
                    Country = parsedInfo?.Country,
                    ZipCode = parsedInfo?.ZipCode,
                    PhoneNumber = parsedInfo?.PhoneNumber,
                    CreatedAt = DateTime.UtcNow
                };
            }
            else
            {
                entity = new PersonalInfo { CreatedAt = DateTime.UtcNow };
            }
        }
        catch
        {
            // If parsing fails, create empty entity
            entity = new PersonalInfo { CreatedAt = DateTime.UtcNow };
        }

        context.PersonalInfos.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}
