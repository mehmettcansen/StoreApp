using System.ComponentModel.DataAnnotations;

namespace TechnicalServiceApp.Models
{
    public class AiAnalysisResult
    {
        [Display(Name = "Kategori Tahmini")]
        public int PredictedCategoryId { get; set; }
        
        [Display(Name = "Kategori Güven Skoru")]
        [Range(0, 100)]
        public int CategoryConfidence { get; set; }
        
        [Display(Name = "Öncelik Tahmini")]  
        public int PredictedPriorityId { get; set; }
        
        [Display(Name = "Öncelik Güven Skoru")]
        [Range(0, 100)]
        public int PriorityConfidence { get; set; }
        
        [Display(Name = "Acil Durum")]
        public bool IsEmergency { get; set; }
        
        [Display(Name = "Tahmini Çözüm Süresi (Saat)")]
        public int EstimatedResolutionHours { get; set; }
        
        [Display(Name = "AI Analiz Özeti")]
        public string Summary { get; set; } = string.Empty;
        
        [Display(Name = "Çözüm Önerileri")]
        public List<string> SolutionSuggestions { get; set; } = new List<string>();
        
        [Display(Name = "Benzer Durumlar")]
        public List<string> SimilarCases { get; set; } = new List<string>();
        
        [Display(Name = "Önerilen Teknisyen Profili")]
        public string RecommendedTechnicianProfile { get; set; } = string.Empty;
        
        [Display(Name = "Risk Faktörleri")]
        public List<string> RiskFactors { get; set; } = new List<string>();
        
        [Display(Name = "İşlem Sürası")]
        public List<string> ProcessSteps { get; set; } = new List<string>();
    }

    public class GeminiRequest
    {
        public GeminiContent[] contents { get; set; } = Array.Empty<GeminiContent>();
    }

    public class GeminiContent
    {
        public GeminiPart[] parts { get; set; } = Array.Empty<GeminiPart>();
    }

    public class GeminiPart
    {
        public string text { get; set; } = string.Empty;
    }

    public class GeminiResponse
    {
        public GeminiCandidate[]? candidates { get; set; }
    }

    public class GeminiCandidate
    {
        public GeminiContent? content { get; set; }
    }

    public class AiCategoryPrediction
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int Confidence { get; set; }
        public string Reasoning { get; set; } = string.Empty;
    }

    public class AiPriorityPrediction
    {
        public int PriorityId { get; set; }
        public string PriorityName { get; set; } = string.Empty;
        public int Level { get; set; }
        public int Confidence { get; set; }
        public string Reasoning { get; set; } = string.Empty;
        public bool IsEmergency { get; set; }
    }

    public class AiSolutionSuggestion
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int EstimatedMinutes { get; set; }
        public string Difficulty { get; set; } = string.Empty; // Easy, Medium, Hard
        public List<string> RequiredTools { get; set; } = new List<string>();
        public List<string> Steps { get; set; } = new List<string>();
    }

    public class AiProcessAnalysis
    {
        public string ProblemType { get; set; } = string.Empty;
        public string RootCause { get; set; } = string.Empty;
        public List<string> PossibleCauses { get; set; } = new List<string>();
        public List<string> DiagnosticSteps { get; set; } = new List<string>();
        public List<string> PreventiveMeasures { get; set; } = new List<string>();
        public string RecommendedApproach { get; set; } = string.Empty;
    }

    public class AiAnalysisRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ProductService { get; set; }
    }
} 