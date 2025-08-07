using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechnicalServiceApp.Services.Contracts;
using TechnicalServiceApp.Models;
using TechnicalServiceApp.Repositories;
using TechnicalServiceApp.Entities.Models;

namespace TechnicalServiceApp.Controllers
{
    [Authorize]
    public class ServiceRequestController : Controller
    {
        private readonly IServiceRequestService _serviceRequestService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RepositoryContext _context;
        private readonly IAiService _aiService;

        public ServiceRequestController(
            IServiceRequestService serviceRequestService,
            UserManager<IdentityUser> userManager,
            RepositoryContext context,
            IAiService aiService)
        {
            _serviceRequestService = serviceRequestService;
            _userManager = userManager;
            _context = context;
            _aiService = aiService;
        }

        // GET: ServiceRequest (Rol bazlı yönlendirme)
        public async Task<IActionResult> Index(ServiceRequestSearchModel? searchModel)
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user!);

            if (roles.Contains("Customer"))
            {
                return RedirectToAction(nameof(MyRequests));
            }
            else if (roles.Contains("ServicePersonnel"))
            {
                return RedirectToAction(nameof(MyTasks));
            }
            else if (roles.Contains("Operator") || roles.Contains("Manager") || roles.Contains("Admin"))
            {
                return await AllRequests(searchModel);
            }

            return View("AccessDenied");
        }

        // GET: ServiceRequest/AllRequests (Operator, Manager, Admin)
        [Authorize(Roles = "Operator,Manager,Admin")]
        public async Task<IActionResult> AllRequests(ServiceRequestSearchModel? searchModel)
        {
            IEnumerable<ServiceRequest> serviceRequests;

            if (searchModel != null && !IsEmptySearchModel(searchModel))
            {
                serviceRequests = await _serviceRequestService.SearchServiceRequestsAsync(searchModel);
            }
            else
            {
                serviceRequests = await _serviceRequestService.GetServiceRequestsWithDetailsAsync();
            }

            // Prepare dropdown lists for search
            await PrepareSearchDropdowns(searchModel);

            ViewBag.SearchModel = searchModel ?? new ServiceRequestSearchModel();
            return View(serviceRequests);
        }

        // GET: ServiceRequest/MyRequests (Customer)
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> MyRequests()
        {
            var user = await _userManager.GetUserAsync(User);
            var serviceRequests = await _serviceRequestService.GetServiceRequestsByCustomerAsync(user!.Id);

            return View(serviceRequests);
        }

        // GET: ServiceRequest/MyTasks (ServicePersonnel)
        [Authorize(Roles = "ServicePersonnel")]
        public async Task<IActionResult> MyTasks()
        {
            var user = await _userManager.GetUserAsync(User);
            var serviceRequests = await _serviceRequestService.GetServiceRequestsByAssigneeAsync(user!.Id);

            return View(serviceRequests);
        }

        // GET: ServiceRequest/Create
        public async Task<IActionResult> Create()
        {
            var model = new CreateServiceRequestModel();
            await PrepareCreateDropdowns(model);
            return View(model);
        }

        // POST: ServiceRequest/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateServiceRequestModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                await _serviceRequestService.CreateServiceRequestAsync(model, user!.Id);

                TempData["SuccessMessage"] = "Servis talebiniz başarıyla oluşturuldu!";

                var roles = await _userManager.GetRolesAsync(user!);
                if (roles.Contains("Customer"))
                {
                    return RedirectToAction(nameof(MyRequests));
                }
                else
                {
                    return RedirectToAction(nameof(AllRequests));
                }
            }

            await PrepareCreateDropdowns(model);
            return View(model);
        }

        // GET: ServiceRequest/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var serviceRequest = await _serviceRequestService.GetServiceRequestWithDetailsAsync(id);
            if (serviceRequest == null)
            {
                return NotFound();
            }

            // Check authorization
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user!);

            if (roles.Contains("Customer") && serviceRequest.CustomerId != user.Id)
            {
                return Forbid();
            }

            if (roles.Contains("ServicePersonnel") && serviceRequest.AssignedToId != user.Id)
            {
                return Forbid();
            }

            return View(serviceRequest);
        }

        // GET: ServiceRequest/Edit/5
        [Authorize(Roles = "Operator,Manager,Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var serviceRequest = await _serviceRequestService.GetServiceRequestByIdAsync(id);
            if (serviceRequest == null)
            {
                return NotFound();
            }

            var model = new UpdateServiceRequestModel
            {
                ServiceRequestId = serviceRequest.ServiceRequestId,
                Title = serviceRequest.Title,
                Description = serviceRequest.Description,
                ProductService = serviceRequest.ProductService,
                CategoryId = serviceRequest.CategoryId,
                PriorityId = serviceRequest.PriorityId,
                StatusId = serviceRequest.StatusId,
                CustomerPhone = serviceRequest.CustomerPhone,
                CustomerAddress = serviceRequest.CustomerAddress,
                IsEmergency = serviceRequest.IsEmergency,
                CustomerNotes = serviceRequest.CustomerNotes,
                TechnicianNotes = serviceRequest.TechnicianNotes,
                AssignedToId = serviceRequest.AssignedToId,
                TargetCompletionDate = serviceRequest.TargetCompletionDate
            };

            await PrepareEditDropdowns(model);
            return View(model);
        }

        // POST: ServiceRequest/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Operator,Manager,Admin")]
        public async Task<IActionResult> Edit(int id, UpdateServiceRequestModel model)
        {
            if (id != model.ServiceRequestId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _serviceRequestService.UpdateServiceRequestAsync(id, model);
                TempData["SuccessMessage"] = "Servis talebi başarıyla güncellendi!";
                return RedirectToAction(nameof(Details), new { id });
            }

            await PrepareEditDropdowns(model);
            return View(model);
        }

        // POST: ServiceRequest/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _serviceRequestService.DeleteServiceRequestAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Servis talebi başarıyla silindi!";
            }
            else
            {
                TempData["ErrorMessage"] = "Servis talebi silinirken hata oluştu!";
            }

            return RedirectToAction(nameof(AllRequests));
        }

        // POST: ServiceRequest/Assign/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Operator,Manager,Admin")]
        public async Task<IActionResult> Assign(int id, string assigneeId)
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _serviceRequestService.AssignServiceRequestAsync(id, assigneeId, user!.Id);

            if (result)
            {
                TempData["SuccessMessage"] = "Servis talebi başarıyla atandı!";
            }
            else
            {
                TempData["ErrorMessage"] = "Atama işlemi başarısız!";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: ServiceRequest/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ServicePersonnel,Operator,Manager,Admin")]
        public async Task<IActionResult> UpdateStatus(int id, int statusId, string? notes)
        {
            var result = await _serviceRequestService.UpdateServiceRequestStatusAsync(id, statusId, notes);

            if (result)
            {
                TempData["SuccessMessage"] = "Durum başarıyla güncellendi!";
            }
            else
            {
                TempData["ErrorMessage"] = "Durum güncellenirken hata oluştu!";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: ServiceRequest/Complete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ServicePersonnel,Operator,Manager,Admin")]
        public async Task<IActionResult> Complete(int id, string completionNotes)
        {
            var result = await _serviceRequestService.CompleteServiceRequestAsync(id, completionNotes);

            if (result)
            {
                TempData["SuccessMessage"] = "Servis talebi başarıyla tamamlandı!";
            }
            else
            {
                TempData["ErrorMessage"] = "Tamamlama işlemi başarısız!";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: ServiceRequest/AnalyzeWithAi
        [HttpPost]
        public async Task<IActionResult> AnalyzeWithAi([FromBody] AiAnalysisRequest request)
        {
            try
            {
                var analysis = await _aiService.AnalyzeServiceRequestAsync(request.Title, request.Description, request.ProductService);
                return Json(new { success = true, data = analysis });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        // Helper methods
        private async Task PrepareCreateDropdowns(CreateServiceRequestModel model)
        {
            model.Categories = new SelectList(
                await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.SortOrder).ToListAsync(),
                "CategoryId", "CategoryName");

            model.Priorities = new SelectList(
                await _context.Priorities.Where(p => p.IsActive).OrderBy(p => p.Level).ToListAsync(),
                "PriorityId", "PriorityName");
        }

        private async Task PrepareEditDropdowns(UpdateServiceRequestModel model)
        {
            model.Categories = new SelectList(
                await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.SortOrder).ToListAsync(),
                "CategoryId", "CategoryName", model.CategoryId);

            model.Priorities = new SelectList(
                await _context.Priorities.Where(p => p.IsActive).OrderBy(p => p.Level).ToListAsync(),
                "PriorityId", "PriorityName", model.PriorityId);

            model.Statuses = new SelectList(
                await _context.Statuses.Where(s => s.IsActive).OrderBy(s => s.SortOrder).ToListAsync(),
                "StatusId", "StatusName", model.StatusId);

            var servicePersonnel = await _userManager.GetUsersInRoleAsync("ServicePersonnel");
            model.ServicePersonnel = new SelectList(
                servicePersonnel.Select(u => new { Id = u.Id, Email = u.Email }),
                "Id", "Email", model.AssignedToId);
        }

        private async Task PrepareSearchDropdowns(ServiceRequestSearchModel? searchModel)
        {
            if (searchModel == null) return;

            searchModel.Categories = new SelectList(
                await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.SortOrder).ToListAsync(),
                "CategoryId", "CategoryName");

            searchModel.Priorities = new SelectList(
                await _context.Priorities.Where(p => p.IsActive).OrderBy(p => p.Level).ToListAsync(),
                "PriorityId", "PriorityName");

            searchModel.Statuses = new SelectList(
                await _context.Statuses.Where(s => s.IsActive).OrderBy(s => s.SortOrder).ToListAsync(),
                "StatusId", "StatusName");

            var servicePersonnel = await _userManager.GetUsersInRoleAsync("ServicePersonnel");
            searchModel.ServicePersonnel = new SelectList(
                servicePersonnel.Select(u => new { Id = u.Id, Email = u.Email }),
                "Id", "Email");

            var customers = await _userManager.GetUsersInRoleAsync("Customer");
            searchModel.Customers = new SelectList(
                customers.Select(u => new { Id = u.Id, Email = u.Email }),
                "Id", "Email");
        }

        private static bool IsEmptySearchModel(ServiceRequestSearchModel searchModel)
        {
            return string.IsNullOrEmpty(searchModel.SearchTerm) &&
                   !searchModel.CategoryId.HasValue &&
                   !searchModel.PriorityId.HasValue &&
                   !searchModel.StatusId.HasValue &&
                   string.IsNullOrEmpty(searchModel.AssignedToId) &&
                   string.IsNullOrEmpty(searchModel.CustomerId) &&
                   !searchModel.StartDate.HasValue &&
                   !searchModel.EndDate.HasValue &&
                   !searchModel.OnlyEmergency &&
                   !searchModel.OnlyOverdue;
        }
    }
} 