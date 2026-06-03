using AutoSchedule.Api.Application.DTOs;
using AutoSchedule.Api.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoSchedule.Api.Api.Controllers;

[ApiController]
[Route("api/schedule")]
[Authorize]
public class ScheduleController : ControllerBase
{
    private readonly IScheduleService _service;

    public ScheduleController(IScheduleService service)
    {
        _service = service;
    }

    [HttpPost("generate")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<GenerateScheduleResponseDto>> Generate(CancellationToken cancellationToken)
        => Ok(await _service.GenerateAsync(cancellationToken));

    [HttpGet]
    public async Task<ActionResult<List<ScheduleEntryDto>>> Get(CancellationToken cancellationToken)
        => Ok(await _service.GetAllAsync(cancellationToken));

    [HttpGet("teacher/{id:int}")]
    public async Task<ActionResult<List<ScheduleEntryDto>>> GetByTeacher(int id, CancellationToken cancellationToken)
        => Ok(await _service.GetByTeacherAsync(id, cancellationToken));

    [HttpGet("group/{id:int}")]
    public async Task<ActionResult<List<ScheduleEntryDto>>> GetByGroup(int id, CancellationToken cancellationToken)
        => Ok(await _service.GetByGroupAsync(id, cancellationToken));
}
