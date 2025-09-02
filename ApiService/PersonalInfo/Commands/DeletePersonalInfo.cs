namespace ApiService.PersonalInfo.Commands;

using MediatR;
using Data;

public record DeletePersonalInfoCommand(int Id) : IRequest<Unit>;

public class DeletePersonalInfoCommandHandler(PersonalInfoDbContext context) : IRequestHandler<DeletePersonalInfoCommand, Unit>
{
    public async Task<Unit> Handle(DeletePersonalInfoCommand request, CancellationToken cancellationToken)
    {
        var personalInfo = await context.PersonalInfos.FindAsync([request.Id], cancellationToken: cancellationToken);

        if (personalInfo == null)
        {
            // Handle not found
            return Unit.Value;
        }

        context.PersonalInfos.Remove(personalInfo);

        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
