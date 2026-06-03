using AutoSchedule.Api.Application.Common;
using AutoSchedule.Api.Application.DTOs;
using AutoSchedule.Api.Application.Services;
using AutoSchedule.Api.Domain.Entities;
using AutoSchedule.Api.Infrastructure.Auth;
using AutoSchedule.Api.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;

namespace AutoSchedule.Api.Pages;

public class IndexModel : PageModel
{
    private readonly IScheduleService _scheduleService;
    private readonly IRepository<TimeSlot> _timeSlotRepository;
    private readonly IRepository<Room> _roomRepository;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(
        IScheduleService scheduleService,
        IRepository<TimeSlot> timeSlotRepository,
        IRepository<Room> roomRepository,
        SignInManager<ApplicationUser> signInManager,
        ILogger<IndexModel> logger)
    {
        _scheduleService = scheduleService;
        _timeSlotRepository = timeSlotRepository;
        _roomRepository = roomRepository;
        _signInManager = signInManager;
        _logger = logger;
    }

    [BindProperty]
    public int EditEntryId { get; set; }

    [BindProperty]
    public int SelectedTimeSlotId { get; set; }

    [BindProperty]
    public int SelectedRoomId { get; set; }

    public bool IsAdmin { get; private set; }
    public List<ScheduleEntryDto> Entries { get; private set; } = [];
    public List<TimeSlot> TimeSlots { get; private set; } = [];
    public List<Room> Rooms { get; private set; } = [];
    public string? ErrorMessage { get; private set; }
    public string? SuccessMessage { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadPageDataAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostGenerateAsync(CancellationToken cancellationToken)
    {
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return RedirectToPage("/Account/Login", new { ReturnUrl = "/Index" });
        }

        if (!User.IsInRole("Admin"))
        {
            return Forbid();
        }

        try
        {
            var response = await _scheduleService.GenerateAsync(cancellationToken);
            SuccessMessage = response.Message;
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Schedule generation validation error.");
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during schedule generation.");
            ErrorMessage = "Unexpected error while generating schedule.";
        }

        await LoadPageDataAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostEditEntryAsync(CancellationToken cancellationToken)
    {
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return RedirectToPage("/Account/Login", new { ReturnUrl = "/Index" });
        }

        if (!User.IsInRole("Admin"))
        {
            return Forbid();
        }

        try
        {
            await _scheduleService.UpdateEntryAsync(EditEntryId, SelectedTimeSlotId, SelectedRoomId, cancellationToken);
            SuccessMessage = $"Schedule entry {EditEntryId} updated.";
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Schedule entry update validation error.");
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during schedule entry update.");
            ErrorMessage = "Unexpected error while updating schedule entry.";
        }

        await LoadPageDataAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await _signInManager.SignOutAsync();
        return RedirectToPage("/Account/Login");
    }

    private async Task LoadPageDataAsync(CancellationToken cancellationToken)
    {
        IsAdmin = User.IsInRole("Admin");
        Entries = await _scheduleService.GetAllAsync(cancellationToken);
        TimeSlots = (await _timeSlotRepository.GetAllAsync(cancellationToken))
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.LessonNumber)
            .ToList();
        Rooms = (await _roomRepository.GetAllAsync(cancellationToken))
            .OrderBy(x => x.Id)
            .ToList();
    }
}
