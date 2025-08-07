using TechnicalServiceApp.Models;

namespace TechnicalServiceApp.Services.Contracts
{
    public interface IAiService
    {
        Task<AiAnalysisResult> AnalyzeServiceRequestAsync(string title, string description, string? productService = null);
        Task<int> PredictCategoryAsync(string title, string description);
        Task<int> PredictPriorityAsync(string title, string description);
        Task<int> EstimateResolutionTimeAsync(string title, string description, int categoryId);
        Task<List<string>> GetSolutionSuggestionsAsync(string title, string description, int categoryId);
        Task<string> GenerateResponseTemplateAsync(string customerMessage, int categoryId);
        Task<bool> IsEmergencyRequestAsync(string title, string description);
    }
} 