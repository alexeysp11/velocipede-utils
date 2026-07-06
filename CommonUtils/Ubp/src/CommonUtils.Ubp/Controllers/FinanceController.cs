using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CommonUtils.Ubp.Core.Models.Configurations;
using CommonUtils.Ubp.Core.DbContexts;

namespace CommonUtils.Ubp.Controllers;

public class FinanceController : Controller
{
    private readonly AppSettings _appSettings;
    private readonly ILogger<FinanceController> _logger;
    private readonly UbpDbContext _context;

    public FinanceController(
        AppSettings appSettings,
        ILogger<FinanceController> logger,
        UbpDbContext context)
    {
        _appSettings = appSettings;
        _logger = logger;
        _context = context;
    }
    
    [Authorize]
    public IActionResult Investments()
    {
        return View();
    }
}