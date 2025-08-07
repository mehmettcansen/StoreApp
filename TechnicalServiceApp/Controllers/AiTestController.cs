using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicalServiceApp.Services.Contracts;
using TechnicalServiceApp.Models;

namespace TechnicalServiceApp.Controllers
{
    [Authorize(Roles = "Admin,Manager,Operator")]
    public class AiTestController : Controller
    {
        private readonly IAiService _aiService;

        public AiTestController(IAiService aiService)
        {
            _aiService = aiService;
        }

        // GET: AiTest
        public IActionResult Index()
        {
            return View();
        }

        // POST: AiTest/Analyze
        [HttpPost]
        public async Task<IActionResult> Analyze(string title, string description, string? productService)
        {
            try
            {
                var analysis = await _aiService.AnalyzeServiceRequestAsync(title, description, productService);
                
                ViewBag.AnalysisResult = analysis;
                ViewBag.Title = title;
                ViewBag.Description = description;
                ViewBag.ProductService = productService;
                
                return View("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"AI analizi sırasında hata oluştu: {ex.Message}";
                return View("Index");
            }
        }

        // POST: AiTest/TestAnalysis
        [HttpPost]
        public async Task<IActionResult> TestAnalysis([FromBody] TestAnalysisRequest request)
        {
            try
            {
                var analysis = await _aiService.AnalyzeServiceRequestAsync(
                    request.Title, 
                    request.Description, 
                    request.ProductService
                );
                
                return Json(new { success = true, data = analysis });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        // POST: AiTest/TestCategory
        [HttpPost]
        public async Task<IActionResult> TestCategory(string title, string description)
        {
            try
            {
                var categoryId = await _aiService.PredictCategoryAsync(title, description);
                var priorityId = await _aiService.PredictPriorityAsync(title, description);
                var isEmergency = await _aiService.IsEmergencyRequestAsync(title, description);
                var estimatedHours = await _aiService.EstimateResolutionTimeAsync(title, description, categoryId);
                var solutions = await _aiService.GetSolutionSuggestionsAsync(title, description, categoryId);

                var result = new
                {
                    CategoryId = categoryId,
                    PriorityId = priorityId,
                    IsEmergency = isEmergency,
                    EstimatedHours = estimatedHours,
                    Solutions = solutions
                };

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }
    }

    public class TestAnalysisRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ProductService { get; set; }
    }
} 