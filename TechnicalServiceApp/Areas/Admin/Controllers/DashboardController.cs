using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechnicalServiceApp.Repositories;
using TechnicalServiceApp.Models;

namespace TechnicalServiceApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class DashboardController : Controller
    {
        private readonly RepositoryContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardController(RepositoryContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var dashboardData = new DashboardViewModel();

            // Genel İstatistikler
            dashboardData.TotalServiceRequests = await _context.ServiceRequests.CountAsync();
            dashboardData.PendingRequests = await _context.ServiceRequests
                .CountAsync(sr => sr.Status.StatusName == "Yeni" || sr.Status.StatusName == "İnceleniyor");
            dashboardData.InProgressRequests = await _context.ServiceRequests
                .CountAsync(sr => sr.Status.StatusName == "İşlemde" || sr.Status.StatusName == "Atandı");
            dashboardData.CompletedRequests = await _context.ServiceRequests
                .CountAsync(sr => sr.Status.IsCompletedStatus);

            // Bu ay oluşturulan talepler
            var thisMonth = DateTime.Now.AddDays(-30);
            dashboardData.RequestsThisMonth = await _context.ServiceRequests
                .CountAsync(sr => sr.CreatedAt >= thisMonth);

            // Kritik öncelik talepler
            dashboardData.CriticalRequests = await _context.ServiceRequests
                .CountAsync(sr => sr.Priority.Level >= 8);

            // Kullanıcı istatistikleri
            dashboardData.TotalUsers = await _userManager.Users.CountAsync();
            dashboardData.TotalCustomers = (await _userManager.GetUsersInRoleAsync("Customer")).Count;
            dashboardData.TotalServicePersonnel = (await _userManager.GetUsersInRoleAsync("ServicePersonnel")).Count;
            dashboardData.TotalOperators = (await _userManager.GetUsersInRoleAsync("Operator")).Count;

            // Son talepler
            dashboardData.RecentRequests = await _context.ServiceRequests
                .Include(sr => sr.Customer)
                .Include(sr => sr.Category)
                .Include(sr => sr.Priority)
                .Include(sr => sr.Status)
                .OrderByDescending(sr => sr.CreatedAt)
                .Take(10)
                .Select(sr => new RecentRequestViewModel
                {
                    Id = sr.ServiceRequestId,
                    Title = sr.Title,
                    CustomerEmail = sr.Customer.Email!,
                    CategoryName = sr.Category.CategoryName,
                    PriorityName = sr.Priority.PriorityName,
                    StatusName = sr.Status.StatusName,
                    CreatedAt = sr.CreatedAt,
                    IsEmergency = sr.IsEmergency
                })
                .ToListAsync();

            // Kategori bazlı dağılım
            dashboardData.CategoryStats = await _context.ServiceRequests
                .Include(sr => sr.Category)
                .GroupBy(sr => sr.Category.CategoryName)
                .Select(g => new CategoryStatsViewModel
                {
                    CategoryName = g.Key,
                    Count = g.Count(),
                    CompletedCount = g.Count(sr => sr.Status.IsCompletedStatus)
                })
                .ToListAsync();

            // Öncelik bazlı dağılım  
            dashboardData.PriorityStats = await _context.ServiceRequests
                .Include(sr => sr.Priority)
                .GroupBy(sr => sr.Priority.PriorityName)
                .Select(g => new PriorityStatsViewModel
                {
                    PriorityName = g.Key,
                    Count = g.Count(),
                    Level = g.First().Priority.Level
                })
                .OrderBy(ps => ps.Level)
                .ToListAsync();

            // Son 7 günlük talep trendi
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Today.AddDays(-i))
                .ToList();

            dashboardData.RequestTrend = new List<RequestTrendViewModel>();
            foreach (var date in last7Days)
            {
                var count = await _context.ServiceRequests
                    .CountAsync(sr => sr.CreatedAt.Date == date.Date);
                
                dashboardData.RequestTrend.Add(new RequestTrendViewModel
                {
                    Date = date,
                    Count = count
                });
            }
            dashboardData.RequestTrend = dashboardData.RequestTrend.OrderBy(rt => rt.Date).ToList();

            return View(dashboardData);
        }

        [HttpGet]
        public async Task<IActionResult> GetQuickStats()
        {
            var stats = new
            {
                totalRequests = await _context.ServiceRequests.CountAsync(),
                pendingRequests = await _context.ServiceRequests
                    .CountAsync(sr => !sr.Status.IsCompletedStatus && !sr.Status.IsCancelledStatus),
                criticalRequests = await _context.ServiceRequests
                    .CountAsync(sr => sr.Priority.Level >= 8),
                overdueRequests = await _context.ServiceRequests
                    .CountAsync(sr => sr.TargetCompletionDate.HasValue && 
                                     sr.TargetCompletionDate < DateTime.Now &&
                                     !sr.Status.IsCompletedStatus)
            };

            return Json(stats);
        }
    }
} 