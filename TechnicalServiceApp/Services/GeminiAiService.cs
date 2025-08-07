using System.Text;
using System.Text.Json;
using TechnicalServiceApp.Models;
using TechnicalServiceApp.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using TechnicalServiceApp.Repositories;

namespace TechnicalServiceApp.Services
{
    public class GeminiAiService : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly RepositoryContext _context;
        private readonly string _apiKey;
        private readonly string _apiUrl;

        public GeminiAiService(HttpClient httpClient, IConfiguration configuration, RepositoryContext context)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _context = context;
            _apiKey = _configuration["AiSettings:GeminiApiKey"] ?? "";
            _apiUrl = _configuration["AiSettings:GeminiApiUrl"] ?? "";
        }

        public async Task<AiAnalysisResult> AnalyzeServiceRequestAsync(string title, string description, string? productService = null)
        {
            try
            {
                // Get categories and priorities for context
                var categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
                var priorities = await _context.Priorities.Where(p => p.IsActive).ToListAsync();

                var categoriesText = string.Join(", ", categories.Select(c => $"{c.CategoryId}: {c.CategoryName}"));
                var prioritiesText = string.Join(", ", priorities.Select(p => $"{p.PriorityId}: {p.PriorityName} (Seviye: {p.Level})"));

                var prompt = $@"
Sen bir teknik servis AI uzmanısın. Aşağıdaki servis talebini analiz et ve JSON formatında yanıt ver:

TALEP BAŞLIĞI: {title}
TALEP AÇIKLAMASI: {description}
ÜRÜN/HİZMET: {productService ?? "Belirtilmemiş"}

MEVCUT KATEGORİLER:
{categoriesText}

MEVCUT ÖNCELİKLER:
{prioritiesText}

Lütfen şu JSON formatında yanıt ver:
{{
    ""predictedCategoryId"": 1,
    ""categoryConfidence"": 85,
    ""predictedPriorityId"": 2,
    ""priorityConfidence"": 90,
    ""isEmergency"": false,
    ""estimatedResolutionHours"": 4,
    ""summary"": ""AI analiz özeti"",
    ""solutionSuggestions"": [""Öneri 1"", ""Öneri 2"", ""Öneri 3""],
    ""similarCases"": [""Benzer durum 1"", ""Benzer durum 2""],
    ""recommendedTechnicianProfile"": ""Gerekli uzmanlık profili"",
    ""riskFactors"": [""Risk 1"", ""Risk 2""],
    ""processSteps"": [""Adım 1"", ""Adım 2"", ""Adım 3""]
}}

Türkçe analiz yap ve teknik servis deneyimine dayalı gerçekçi öneriler sun.";

                var geminiResponse = await CallGeminiApiAsync(prompt);
                return ParseAiAnalysisResponse(geminiResponse);
            }
            catch (Exception ex)
            {
                // Fallback to basic analysis
                return GetFallbackAnalysis(title, description);
            }
        }

        public async Task<int> PredictCategoryAsync(string title, string description)
        {
            try
            {
                var categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
                var categoriesText = string.Join("\n", categories.Select(c => $"- {c.CategoryId}: {c.CategoryName} - {c.Description}"));

                var prompt = $@"
Aşağıdaki servis talebini analiz et ve hangi kategoriye ait olduğunu belirle:

BAŞLIK: {title}
AÇIKLAMA: {description}

MEVCUT KATEGORİLER:
{categoriesText}

Sadece kategori ID'sini (sayı) yanıtla. En uygun kategoriyi seç.";

                var response = await CallGeminiApiAsync(prompt);
                if (int.TryParse(response.Trim(), out int categoryId))
                {
                    return categoryId;
                }
            }
            catch { }

            return 1; // Default category
        }

        public async Task<int> PredictPriorityAsync(string title, string description)
        {
            try
            {
                var priorities = await _context.Priorities.Where(p => p.IsActive).ToListAsync();
                var prioritiesText = string.Join("\n", priorities.Select(p => $"- {p.PriorityId}: {p.PriorityName} (Seviye: {p.Level}) - {p.Description}"));

                var prompt = $@"
Aşağıdaki servis talebinin önceliğini belirle:

BAŞLIK: {title}
AÇIKLAMA: {description}

MEVCUT ÖNCELİKLER:
{prioritiesText}

Acil kelimeler: çalışmıyor, bozuk, kritik, acil, sistem çöktü
Normal kelimeler: yavaş, sorun, güncelleme
Düşük kelimeler: iyileştirme, öneri, bilgi

Sadece öncelik ID'sini (sayı) yanıtla.";

                var response = await CallGeminiApiAsync(prompt);
                if (int.TryParse(response.Trim(), out int priorityId))
                {
                    return priorityId;
                }
            }
            catch { }

            return 2; // Default normal priority
        }

        public async Task<int> EstimateResolutionTimeAsync(string title, string description, int categoryId)
        {
            try
            {
                var category = await _context.Categories.FindAsync(categoryId);
                
                var prompt = $@"
Aşağıdaki teknik servis talebinin çözüm süresini tahmin et:

BAŞLIK: {title}
AÇIKLAMA: {description}
KATEGORİ: {category?.CategoryName}
ORTALAMA SÜRESİ: {category?.AverageResolutionHours} saat

Bu tür problemlerin tipik çözüm sürelerini göz önünde bulundurarak, saat cinsinden sadece sayı yanıtla.
Basit sorunlar: 1-2 saat
Orta zorluk: 3-6 saat  
Karmaşık sorunlar: 8-24 saat
Kritik sistemler: 1-4 saat (acil)";

                var response = await CallGeminiApiAsync(prompt);
                if (int.TryParse(response.Trim(), out int hours))
                {
                    return Math.Max(1, Math.Min(48, hours)); // 1-48 saat arası
                }
            }
            catch { }

            var fallbackCategory = await _context.Categories.FindAsync(categoryId);
            return fallbackCategory?.AverageResolutionHours ?? 4;
        }

        public async Task<List<string>> GetSolutionSuggestionsAsync(string title, string description, int categoryId)
        {
            try
            {
                var category = await _context.Categories.FindAsync(categoryId);
                
                var prompt = $@"
Aşağıdaki teknik servis problemi için çözüm önerileri sun:

BAŞLIK: {title}
AÇIKLAMA: {description}
KATEGORİ: {category?.CategoryName}

Pratik, uygulanabilir çözüm önerilerini listele. Her öneri bir satırda, tire (-) ile başlasın.
En fazla 5 öneri ver. Türkçe yaz.";

                var response = await CallGeminiApiAsync(prompt);
                return ParseListResponse(response);
            }
            catch { }

            return GetFallbackSolutions(categoryId);
        }

        public async Task<string> GenerateResponseTemplateAsync(string customerMessage, int categoryId)
        {
            try
            {
                var category = await _context.Categories.FindAsync(categoryId);
                
                var prompt = $@"
Müşteriye profesyonel bir yanıt şablonu oluştur:

MÜŞTERİ MESAJI: {customerMessage}
KATEGORİ: {category?.CategoryName}

Nazik, profesyonel ve bilgilendirici bir yanıt yaz. Müşteriyi bilgilendir ve süreç hakkında bilgi ver.
Türkçe yaz, formal ama samimi bir ton kullan.";

                return await CallGeminiApiAsync(prompt);
            }
            catch
            {
                return "Talebiniz alınmıştır. En kısa sürede size dönüş yapacağız.";
            }
        }

        public async Task<bool> IsEmergencyRequestAsync(string title, string description)
        {
            try
            {
                var prompt = $@"
Aşağıdaki servis talebinin acil durum olup olmadığını belirle:

BAŞLIK: {title}
AÇIKLAMA: {description}

Acil durum kriterleri:
- Sistem tamamen çalışmıyor
- İş akışını durduran problemler
- Güvenlik riski
- Kritik verilere erişilememe
- Çok sayıda kullanıcıyı etkileyen sorunlar

Sadece 'true' veya 'false' yanıtla.";

                var response = await CallGeminiApiAsync(prompt);
                return response.Trim().ToLowerInvariant() == "true";
            }
            catch
            {
                // Fallback keyword detection
                var emergencyKeywords = new[] { "çalışmıyor", "bozuk", "kritik", "acil", "sistem çöktü", "hata", "erişemiyor" };
                var combinedText = $"{title} {description}".ToLowerInvariant();
                return emergencyKeywords.Any(keyword => combinedText.Contains(keyword));
            }
        }

        private async Task<string> CallGeminiApiAsync(string prompt)
        {
            // Validate API key and URL
            if (string.IsNullOrEmpty(_apiKey))
            {
                throw new Exception("Gemini API anahtarı bulunamadı. Lütfen appsettings.json dosyasında AiSettings:GeminiApiKey değerini kontrol edin.");
            }

            if (string.IsNullOrEmpty(_apiUrl))
            {
                throw new Exception("Gemini API URL'si bulunamadı. Lütfen appsettings.json dosyasında AiSettings:GeminiApiUrl değerini kontrol edin.");
            }

            try
            {
                var request = new GeminiRequest
                {
                    contents = new[]
                    {
                        new GeminiContent
                        {
                            parts = new[]
                            {
                                new GeminiPart { text = prompt }
                            }
                        }
                    }
                };

                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var requestUrl = $"{_apiUrl}?key={_apiKey}";
                
                _httpClient.Timeout = TimeSpan.FromSeconds(30);
                var response = await _httpClient.PostAsync(requestUrl, content);
                
                var responseContent = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(responseContent);
                    return geminiResponse?.candidates?[0]?.content?.parts?[0]?.text ?? "";
                }
                else
                {
                    // Log detailed error information
                    var errorDetails = $"Status: {response.StatusCode}, Content: {responseContent}";
                    throw new Exception($"Gemini API hatası: {errorDetails}");
                }
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"HTTP bağlantı hatası: {ex.Message}. İnternet bağlantınızı kontrol edin.");
            }
            catch (TaskCanceledException ex)
            {
                throw new Exception($"İstek zaman aşımına uğradı: {ex.Message}. Lütfen tekrar deneyin.");
            }
            catch (JsonException ex)
            {
                throw new Exception($"JSON parse hatası: {ex.Message}");
            }
        }

        private AiAnalysisResult ParseAiAnalysisResponse(string jsonResponse)
        {
            try
            {
                // Extract JSON from response if it contains extra text
                var jsonStart = jsonResponse.IndexOf('{');
                var jsonEnd = jsonResponse.LastIndexOf('}');
                
                if (jsonStart >= 0 && jsonEnd > jsonStart)
                {
                    var jsonPart = jsonResponse.Substring(jsonStart, jsonEnd - jsonStart + 1);
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    
                    var parsed = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonPart, options);
                    
                    return new AiAnalysisResult
                    {
                        PredictedCategoryId = parsed.GetValueOrDefault("predictedCategoryId").GetInt32(),
                        CategoryConfidence = parsed.GetValueOrDefault("categoryConfidence").GetInt32(),
                        PredictedPriorityId = parsed.GetValueOrDefault("predictedPriorityId").GetInt32(),
                        PriorityConfidence = parsed.GetValueOrDefault("priorityConfidence").GetInt32(),
                        IsEmergency = parsed.GetValueOrDefault("isEmergency").GetBoolean(),
                        EstimatedResolutionHours = parsed.GetValueOrDefault("estimatedResolutionHours").GetInt32(),
                        Summary = parsed.GetValueOrDefault("summary").GetString() ?? "",
                        SolutionSuggestions = ParseJsonArray(parsed.GetValueOrDefault("solutionSuggestions")),
                        SimilarCases = ParseJsonArray(parsed.GetValueOrDefault("similarCases")),
                        RecommendedTechnicianProfile = parsed.GetValueOrDefault("recommendedTechnicianProfile").GetString() ?? "",
                        RiskFactors = ParseJsonArray(parsed.GetValueOrDefault("riskFactors")),
                        ProcessSteps = ParseJsonArray(parsed.GetValueOrDefault("processSteps"))
                    };
                }
            }
            catch { }

            return GetFallbackAnalysis("", "");
        }

        private List<string> ParseJsonArray(JsonElement element)
        {
            try
            {
                if (element.ValueKind == JsonValueKind.Array)
                {
                    return element.EnumerateArray()
                        .Select(e => e.GetString() ?? "")
                        .Where(s => !string.IsNullOrEmpty(s))
                        .ToList();
                }
            }
            catch { }
            
            return new List<string>();
        }

        private List<string> ParseListResponse(string response)
        {
            return response.Split('\n')
                .Where(line => line.Trim().StartsWith('-'))
                .Select(line => line.Trim().Substring(1).Trim())
                .Where(line => !string.IsNullOrEmpty(line))
                .Take(5)
                .ToList();
        }

        private AiAnalysisResult GetFallbackAnalysis(string title, string description)
        {
            return new AiAnalysisResult
            {
                PredictedCategoryId = 1,
                CategoryConfidence = 60,
                PredictedPriorityId = 2,
                PriorityConfidence = 70,
                IsEmergency = false,
                EstimatedResolutionHours = 4,
                Summary = "Temel analiz: Teknik destek talebi olarak değerlendirildi.",
                SolutionSuggestions = GetFallbackSolutions(1),
                RecommendedTechnicianProfile = "Genel teknik bilgi"
            };
        }

        private List<string> GetFallbackSolutions(int categoryId)
        {
            return categoryId switch
            {
                1 => new List<string> { "Sistem yeniden başlatmayı deneyin", "Güncellemeleri kontrol edin", "Donanım bağlantılarını kontrol edin" },
                2 => new List<string> { "Yazıcı kuyruğunu temizleyin", "Kağıt sıkışması kontrol edin", "Sürücüleri güncelleyin" },
                3 => new List<string> { "Ağ bağlantısını kontrol edin", "Modem/router'ı yeniden başlatın", "IP ayarlarını kontrol edin" },
                4 => new List<string> { "Yönetici olarak çalıştırın", "Eski sürümü kaldırın", "Uyumluluk modunu deneyin" },
                5 => new List<string> { "Kablo bağlantılarını kontrol edin", "Donanım testleri yapın", "Teknik servise başvurun" },
                _ => new List<string> { "Sistem kontrolü yapın", "Teknik destek alın", "Yeniden denemeyin" }
            };
        }
    }
} 