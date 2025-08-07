using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreApp.Services.Contracts;

namespace StoreApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]

    public class RoleController : Controller
    {
        private readonly IServiceManager _services;

        public RoleController(IServiceManager services)
        {
            _services = services;    
        }
        public IActionResult Index()
        {
            return View(_services.AuthService.Roles);
        }
    }
}
