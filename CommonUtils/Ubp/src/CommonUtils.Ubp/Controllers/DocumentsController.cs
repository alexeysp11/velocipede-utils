using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CommonUtils.Ubp.Core.Models.Configurations;
using CommonUtils.Ubp.Core.DbContexts;

namespace CommonUtils.Ubp.Controllers;

public class DocumentsController : Controller
{
    private readonly AppSettings _appSettings;
    private readonly ILogger<DocumentsController> _logger;
    private readonly UbpDbContext _context;

    public DocumentsController(
        AppSettings appSettings,
        ILogger<DocumentsController> logger,
        UbpDbContext context)
    {
        _appSettings = appSettings;
        _logger = logger;
        _context = context;
    }
    
    [Authorize]
    public IActionResult Internal()
    {
        return View();
    }
    
    [Authorize]
    public IActionResult KnowledgeBase()
    {
        return View();
    }
}