namespace ApiService.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;
using PersonalInfo.Commands;
using PersonalInfo.Queries;
using PersonalInfo.DTO;
using ApiService.Python;
using ApiService.Python.Models;
using System.Text.Json;

[ApiController]
[Route("api/personal-info")]
public class PersonalInfoController(IMediator mediator, PythonClient pythonClient) : ControllerBase
{
    [HttpGet(Name = nameof(GetPersonalInfos))]
    public async Task<IEnumerable<PersonalInfoItem>> GetPersonalInfos()
    {
        return await mediator.Send(new GetPersonalInfosQuery());
    }

    [HttpGet("{id}", Name = nameof(GetPersonalInfoById))]
    public async Task<ActionResult<PersonalInfoItem>> GetPersonalInfoById(int id)
    {
        var result = await mediator.Send(new GetPersonalInfoByIdQuery(id));
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    [HttpPost(Name = nameof(CreatePersonalInfo))]
    public async Task<ActionResult<int>> CreatePersonalInfo(CreatePersonalInfoCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut("{id}", Name = nameof(UpdatePersonalInfo))]
    public async Task<IActionResult> UpdatePersonalInfo(int id, UpdatePersonalInfoCommandDto dto)
    {
        await mediator.Send(new UpdatePersonalInfoCommand(id, dto));
        return NoContent();
    }

    [HttpDelete("{id}", Name = nameof(DeletePersonalInfo))]
    public async Task<IActionResult> DeletePersonalInfo(int id)
    {
        await mediator.Send(new DeletePersonalInfoCommand(id));
        return NoContent();
    }

    [HttpPost("parse", Name = nameof(ParsePersonalInfo))]
    public async Task<IActionResult> ParsePersonalInfo([FromBody] ParsePersonalInfoRequest request)
    {
        var result = await pythonClient.ParsePersonalInfo(request.InputText);
        var parsed = JsonSerializer.Deserialize<PersonalInfoParsed>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        return Ok(parsed);
    }
}

public record ParsePersonalInfoRequest(string InputText);
